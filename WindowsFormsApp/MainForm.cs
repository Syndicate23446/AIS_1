using Shared;
using Shared.DTO;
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

namespace WindowsFormsApp
{
    public partial class MainForm : Form, IMainView
    {
        private readonly Timer _uiAnimationTimer = new Timer();
        private readonly SoundPlayer _buySound = new SoundPlayer(Properties.Resources.buy_1);
        /// <summary>
        /// Инициализирует новый экземпляр формы <see cref="MainForm"/> и подписывается на события игровой логики.
        /// </summary>
        public MainForm()
        {
            MessageBox.Show("Your task is to assemble the strongest army of creatures in your world! Collect all 250 units to win.", "Start", MessageBoxButtons.OK, MessageBoxIcon.Information);
            InitializeComponent();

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
        }
        private IReadOnlyList<ArmyUnitDto> army = Array.Empty<ArmyUnitDto>();
        internal IReadOnlyList<ArmyUnitDto> ShownEntities;
        protected Action ListViewOut;
        public event Action OpenShopRequest;
        public event Action<Guid> SellRequest;
        public event Action PrestigeRequest;
        public event Action TickProgressRequest;
        protected List<string> EntityPropNames = new List<string>() { "Name", "Level", "Yield", "Price" };
        protected List<string> GroupByNames = new List<string>() { "Race", "Rank" };

        public void SellSuccess()
        {
            _buySound.Play();
        }
        /// <summary>
        /// Обновляет форму
        /// </summary>
        public void ShowStats(MainStatsDto stats)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<MainStatsDto>(ShowStats), stats);
                return;
            }

            label_TotalYield.Text = stats.TotalYield.ToString();
            label_PrestigeLvl.Text = stats.PrestigeLevel.ToString();
            label_YieldMultiplier.Text = "x" + stats.IncomeMultiplier;
        }
        /// <summary>
        /// Обновляет Label с монетками
        /// </summary>
        public void ShowGold(long gold)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<long>(ShowGold), gold);
                return;
            }

            label_Gold.Text = gold.ToString();
        }
        private void UpdateProgressBar(object sender, EventArgs e)
        {
            TickProgressRequest?.Invoke();
            //if (logic == null) return;
            //if (logic.GoldPerTick == 0)
            //{
            //    progressBar_Earn.Value = 0;
            //    return;
            //}

            //double progress = logic.GetProgressFraction();
            //int targetValue = (int)(progress * progressBar_Earn.Maximum);

            //targetValue = Math.Max(0, Math.Min(targetValue, progressBar_Earn.Maximum));

            //if (targetValue < progressBar_Earn.Maximum)
            //{
            //    progressBar_Earn.Value = targetValue + 1;
            //    progressBar_Earn.Value = targetValue;
            //}
            //else
            //{
            //    progressBar_Earn.Value = targetValue;
            //}
        }

        public void ShowTickProgress(double progress)
        {
            if (progress <= 0)
            {
                progressBar_Earn.Value = 0;
                return;
            }

            int maximum = progressBar_Earn.Maximum;
            int value = Math.Min((int)(progress * maximum), maximum);

            if (value < maximum)
                progressBar_Earn.Value = value + 1;

            progressBar_Earn.Value = value;
        }
        /// <summary>
        /// Обновляет ListView с юнитами игрока
        /// </summary>
        public void RedrawListView()
        {
            IReadOnlyList<ArmyUnitDto> entities = army;

            switch (comboBox_SortBy.SelectedItem)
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

        public void ShowArmy(IReadOnlyList<ArmyUnitDto> units)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<IReadOnlyList<ArmyUnitDto>>(ShowArmy), units);
                return;
            }

            army = units;
            RedrawListView();
        }

        protected void ShowListView()
        {
            foreach (var unit in ShownEntities)
            {
                var item = new ListViewItem(unit.Name) { Tag = unit.Id };
                item.SubItems.Add(unit.Level.ToString());
                item.SubItems.Add(unit.Yield.ToString());
                item.SubItems.Add(unit.SalePrice.ToString());
                listView_PlayerUnits.Items.Add(item);
            }
        }

        protected void ShowListViewGrouped()
        {
            IEnumerable<IGrouping<string, ArmyUnitDto>> grouped;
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
                    var item = new ListViewItem(unit.Name, listGroup) { Tag = unit.Id };
                    item.SubItems.Add(unit.Level.ToString());
                    item.SubItems.Add(unit.Yield.ToString());
                    item.SubItems.Add(unit.SalePrice.ToString());
                    listView_PlayerUnits.Items.Add(item);
                }
            }
        }

        private void button_Shop_Click(object sender, EventArgs e)
        {
            OpenShopRequest?.Invoke();
        }

        private void button_Sell_Click(object sender, EventArgs e)
        {
            var selectedItems = listView_PlayerUnits.SelectedItems;

            if (selectedItems.Count == 0)
                return;

            if (selectedItems.Count > 1)
            {
                MessageBox.Show("Please select only one unit to sell.");
                return;
            }

            Guid unitId = (Guid)selectedItems[0].Tag;
            SellRequest?.Invoke(unitId);
        }

        private void checkBox_Sort_CheckedChanged(object sender, EventArgs e)
        {
            RedrawListView();
        }

        private void checkBox_Group_CheckedChanged(object sender, EventArgs e)
        {
            RedrawListView();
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
            RedrawListView();
        }
        
        private void comboBox_GroupBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawListView();
        }

        private void comboBox_SortedBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawListView();
        }
        /// <summary>
        /// Реакция на проигрыш: показать сообщение и закрыть приложение.
        /// Событие может прийти из таймерного потока, поэтому Invoke.
        /// </summary>
        public void OnGameOver()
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
        public void OnWinGame()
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
            PrestigeRequest?.Invoke();
        }
        public bool ConfirmPrestige()
        {
            var answer = MessageBox.Show(this, "Prestige will reset your army and catalog. Continue?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            return answer == DialogResult.Yes;
        }

        public void ShowError(string message)
        {
            MessageBox.Show(this, message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }
}
