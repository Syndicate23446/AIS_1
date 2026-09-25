using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.Properties;

namespace WindowsFormsApp
{
    public partial class ShopForm : Form
    {
        protected Logic logic;
        public event Action OnChanged;
        public ShopForm(Logic logic)
        {
            InitializeComponent();
            this.logic = logic;

            for (int i = 0; i < EntityPropNames.Count; i++)
            {
                comboBox_SortBy.Items.Add(EntityPropNames[i]);
            }

            for (int i = 0; i < GroupByNames.Count; i++)
            {
                comboBox_GroupBy.Items.Add(GroupByNames[i]);
            }

            foreach (string name in Enum.GetNames(typeof(Race)))
            {
                comboBox_AddRandom.Items.Add(name);
            }
            RedrawForm();
            logic.SubscribeToStateChanged(RedrawForm);
            logic.SubscribeToGoldChanged(RedrawGold);
        }

        internal IReadOnlyList<Entity> ShownEntities;
        protected Action ListViewOut;
        protected List<string> EntityPropNames = new List<string>() { "Name", "Level", "Yield", "Price" };
        protected List<string> GroupByNames = new List<string>() { "Race", "Rank" };
        /// <summary>
        /// Обновляет форму
        /// </summary>
        internal void RedrawForm()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(RedrawForm));
                return;
            }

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
            button_AddRandom.Text = $"Add Random\n({logic.RandomUnitCost})";
        }
        
        /// <summary>
        /// Обновляет ListView в зависимости от выбранных сортировки и группировки
        /// </summary>
        public void RedrawListView()
        {
            IReadOnlyList<Entity> entities = logic.GetUnitCatalog();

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
            listView_main.Groups.Clear();
            listView_main.Items.Clear();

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
                item.SubItems.Add(unit.Price.ToString());
                listView_main.Items.Add(item);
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
                listView_main.Groups.Add(listGroup);

                foreach (var unit in group)
                {
                    var item = new ListViewItem(unit.Name, listGroup);
                    item.SubItems.Add(unit.Level.ToString());
                    item.SubItems.Add(unit.Yield.ToString());
                    item.SubItems.Add(unit.Price.ToString());
                    listView_main.Items.Add(item);
                }
            }
        }

        protected void listView_base(List<Entity> entities)
        {
            foreach (var entity in entities)
            {
                var item = new ListViewItem(entity.Name);
                item.SubItems.Add(entity.GetType().Name);
                listView_main.Items.Add(item);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void button_Info_Click(object sender, EventArgs e)
        {
            var SelectedItems = listView_main.SelectedItems;
            if (SelectedItems.Count == 0) return;
            if (SelectedItems.Count > 1)
            {
                MessageBox.Show("Выберите в списке одну сущность.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int SelectedIndex = SelectedItems[0].Index;

            Entity selectedEntity = ShownEntities[SelectedIndex];

            using (EditForm form = new EditForm(logic, selectedEntity))
            {
                form.ShowDialog();
            }
        }

        #region funcbutton
        //private void Func_Button_Click(object sender, EventArgs e)
        //{
        //    var SelectedItems = listView_main.SelectedItems;
        //    if (SelectedItems.Count == 0) return;
        //    if (SelectedItems.Count > 1)
        //    {
        //        MessageBox.Show("Выберите в списке одну сущность.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        return;
        //    }
        //    int SelectedIndex = SelectedItems[0].Index;

        //    Entity selectedEntity = ShownEntities[SelectedIndex];
        //    if (logic.GetEntityMethodNames(logic.GetEntityIndex(selectedEntity)).Any())
        //    {
        //        using (FuncForm form = new FuncForm(logic, selectedEntity))
        //        {
        //            form.ShowDialog();
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Для выбранной сущности нет доступных функций.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //}
        #endregion

        private void button_Remove_Click(object sender, EventArgs e)
        {
            var SelectedItems = listView_main.SelectedItems;
            if (SelectedItems.Count == 0) return;
            if (SelectedItems.Count != 1)
            {
                MessageBox.Show("Выберите в списке одну сущность.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Entity selectedEntity = ShownEntities[SelectedItems[0].Index];

            logic.RemoveCatalogUnit(selectedEntity.id);

            RedrawForm();
        }

        private void comboBox_FilterValue_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void comboBox_FilteredBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void checkBox_Filter_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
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

        private void comboBox_SortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void button_Buy_Click(object sender, EventArgs e)
        {
            var selectedItems = listView_main.SelectedItems;

            if (selectedItems.Count > 1)
            {
                MessageBox.Show("Выберите в списке одну сущность.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (selectedItems.Count == 0)
            {
                return;
            }
            new SoundPlayer(Properties.Resources.buy_1).Play();
            logic.BuyUnit(ShownEntities[selectedItems[0].Index].id);
        }

        private void button_AddRandom_Click(object sender, EventArgs e)
        {
            if (comboBox_AddRandom.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите расу в списке.", "Раса не выбрана",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Enum.TryParse<Race>(comboBox_AddRandom.SelectedItem.ToString(), out Race race))
            {
                MessageBox.Show("Не удалось распознать выбранную расу.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = logic.AddRandomUnitToCatalog(race);
            switch (result)
            {
                case AddRandomResult.NotEnoughGold:
                    MessageBox.Show(
                        $"Недостаточно золота. Нужно {logic.RandomUnitCost}, у вас {logic.Gold}.",
                        "Мало золота", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;

                case AddRandomResult.NoMoreUnits:
                    MessageBox.Show(
                        "Больше нельзя сгенерировать юнитов этой расы — все возможные варианты уже есть в каталоге.",
                        "Больше вариантов нет", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                case AddRandomResult.Success:
                    break;
            }

            RedrawForm();
        }
    }
}
