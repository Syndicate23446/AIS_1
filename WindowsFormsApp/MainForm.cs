using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Model;

namespace WindowsFormsApp
{
    /// <summary>
    /// Отображает состояние игры и предоставляет управление армией, магазином и престижем.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly Logic logic;
        private readonly Timer _uiAnimationTimer = new Timer();
        private readonly SoundPlayer _buySound = new SoundPlayer(Properties.Resources.buy_1);
        /// <summary>
        /// Создаёт главную форму, подписывается на события игры и запускает обновление индикатора дохода.
        /// </summary>
        /// <param name="logic">Объект игровой логики типа <see cref="Logic"/>.</param>
        public MainForm(Logic logic)
        {
            this.logic = logic;
            MessageBox.Show("Your task is to assemble the strongest army of creatures in your world! Collect all 250 units to win.", "Start", MessageBoxButtons.OK, MessageBoxIcon.Information);
            InitializeComponent();
            logic.SubscribeToStateChanged(RedrawForm);
            logic.SubscribeToGoldChanged(RedrawGold);
            logic.LoseGame += OnGameOver;
            logic.WinGame += OnWinGame;

            for (int i = 0; i < EntityPropNames.Count; i++)
            {
                comboBox_SortBy.Items.Add(EntityPropNames[i]);
            }

            for (int i = 0; i < GroupByNames.Count; i++)
            {
                comboBox_GroupBy.Items.Add(GroupByNames[i]);
            }

            _uiAnimationTimer.Interval = 33;
            _uiAnimationTimer.Tick += UpdateProgressBar;
            _uiAnimationTimer.Start();

            RedrawForm();
        }

        internal IReadOnlyList<Entity> ShownEntities;
        protected Action ListViewOut;
        protected List<string> EntityPropNames = new List<string>() { "Name", "Level", "Yield", "Price" };
        protected List<string> GroupByNames = new List<string>() { "Race", "Rank" };


        /// <summary>
        /// Обновляет показатели дохода, престижа, золота и список юнитов игрока.
        /// При необходимости выполняет обновление в потоке интерфейса.
        /// </summary>
        public void RedrawForm()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(RedrawForm));
                return;
            }

            label_TotalYield.Text = logic.GetTotalYield().ToString();
            label_PrestigeLvl.Text = logic.PrestigeLevel.ToString();
            label_YieldMultiplier.Text = "x" + logic.IncomeMultiplier.ToString();

            RedrawGold();
            RedrawListView();
        }
        /// <summary>
        /// Обновляет Label с монетками
        /// </summary>
        public void RedrawGold()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(RedrawGold));
                return;
            }

            label_Gold.Text = $"{logic.Gold}";
        }
        private void UpdateProgressBar(object sender, EventArgs e)
        {
            if (logic == null || logic.TickTimer == null) return;
            if (logic.GoldPerTick == 0)
            {
                progressBar_Earn.Value = 0;
                return;
            }

            double progress = logic.TickTimer.GetProgressFraction();
            int targetValue = (int)(progress * progressBar_Earn.Maximum);

            targetValue = Math.Max(0, Math.Min(targetValue, progressBar_Earn.Maximum));

            if (targetValue < progressBar_Earn.Maximum)
            {
                progressBar_Earn.Value = targetValue + 1;
                progressBar_Earn.Value = targetValue;
            }
            else
            {
                progressBar_Earn.Value = targetValue;
            }
        }
        /// <summary>
        /// Обновляет ListView с юнитами игрока
        /// </summary>
        public void RedrawListView()
        {
            IReadOnlyList<Entity> entities = logic.GetPlayerUnits();

            switch(comboBox_SortBy.SelectedItem)
            {
                case "Name":
                    entities = entities.OrderBy(e => e.Name).ToList();
                    break;
                case "Level":
                    entities = entities.OrderBy(e => e.Level).ToList();
                    break;
                case "Yield":
                    entities = entities.OrderBy(e => e.Yield).ToList();
                    break;
                case "Price":
                    entities = entities.OrderBy(e => e.Price).ToList();
                    break;
                default:
                    break;
            }
            if (checkBox_SortedInverse.Checked)
            {
                entities = entities.Reverse().ToList();
            }
            ShownEntities = entities;
            listView_PlayerUnits.Groups.Clear();
            listView_PlayerUnits.Items.Clear();

            if (checkBox_Group.Checked && comboBox_GroupBy.SelectedItem != null)
            {
                ListViewOut = ShowListViewGrouped;
            }
            else
            {
                ListViewOut = ShowListView;
            }

            ListViewOut();
        }

        protected void ShowListView()
        {
            foreach (var unit in ShownEntities)
            {
                var item = new ListViewItem(unit.Name);
                item.SubItems.Add(unit.Level.ToString());
                item.SubItems.Add(unit.Yield.ToString());
                item.SubItems.Add((unit.Price / 2).ToString());
                listView_PlayerUnits.Items.Add(item);
            }
        }

        protected void ShowListViewGrouped()
        {
            IEnumerable<IGrouping<string, Entity>> grouped;
            if (comboBox_GroupBy.SelectedItem.ToString() == "Race")
            {
                grouped = ShownEntities.GroupBy(p => p.Race.ToString());
            }
            else if (comboBox_GroupBy.SelectedItem.ToString() == "Rank")
            {
                grouped = ShownEntities.GroupBy(p => p.Rank.ToString());
            }
            else
            {
                return;
            }

            foreach (var group in grouped)
            {
                var listGroup = new ListViewGroup(group.Key, HorizontalAlignment.Left);
                listView_PlayerUnits.Groups.Add(listGroup);

                foreach (var unit in group)
                {
                    var item = new ListViewItem(unit.Name, listGroup);
                    item.SubItems.Add(unit.Level.ToString());
                    item.SubItems.Add(unit.Yield.ToString());
                    item.SubItems.Add((unit.Price / 2).ToString());
                    listView_PlayerUnits.Items.Add(item);
                }
            }
        }

        private void button_Shop_Click(object sender, EventArgs e)
        {
            using (ShopForm form = new ShopForm(logic))
            {
                form.ShowDialog();
            }
        }

        private void button_Sell_Click(object sender, EventArgs e)
        {
            var selectedItems = listView_PlayerUnits.SelectedItems;
            if (selectedItems.Count > 0)
            {
                if (selectedItems.Count > 1)
                {
                    MessageBox.Show("Please select only one unit to sell.");
                    return;
                }
                var selectedItem = selectedItems[0];
                var unitName = selectedItem.Text;
                var unitToSell = logic.GetPlayerUnits().FirstOrDefault(u => u.Name == unitName);
                if (unitToSell != null)
                {
                    if (logic.SellPlayerUnit(unitToSell.Id))
                    {
                        _buySound.Play();
                    }
                    RedrawForm();
                }
            }
        }

        private void checkBox_Sort_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void checkBox_Group_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void checkBox_SortedInverse_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox_SortedInverse.Checked)
            {
                checkBox_SortedInverse.Text = "Ascending";
            }
            else
            {
                checkBox_SortedInverse.Text = "Descending";
            }
            RedrawForm();
        }
        
        private void comboBox_GroupBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void comboBox_SortedBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }
        /// <summary>
        /// Реакция на проигрыш: показать сообщение и закрыть приложение.
        /// Событие может прийти из таймерного потока, поэтому Invoke.
        /// </summary>
        private void OnGameOver()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OnGameOver));
                return;
            }

            MessageBox.Show(
                "You lose!\nYou have run out of gold, and there is no income from the army. \nHow did you even manage to get here?!",
                "Game Over",
                MessageBoxButtons.OK,
                MessageBoxIcon.Stop);

            Close();
        }

        /// <summary>
        /// Реакция на победу: отображает сообщение о победе и закрывает приложение.
        /// Вызывается с помощью Invoke при получении события из таймерного потока.
        /// </summary>
        private void OnWinGame()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OnWinGame));
                return;
            }

            MessageBox.Show(
                "Congratulations! You have successfully collected 250 units and won the game!",
                "Victory!",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Close();
        }

        private void button_Prestige_Click(object sender, EventArgs e)
        {
            if (logic.IsMaxPrestige)
            {
                MessageBox.Show("You reached max prestige level", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (!logic.CanPrestige)
            {
                MessageBox.Show($"You need ({logic.GetTotalYield()} / {logic.PrestigeIncomeRequirement}) TotalYield to Prestige", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else 
            {
                DialogResult result = MessageBox.Show
                (
                    "Do you want to Prestige?", "Сonfirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    logic.Prestige();
                    SystemSounds.Beep.Play();
                    RedrawForm();
                }
            }
        }
    }
}
