using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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

            RedrawForm();
            logic.SubscribeToStateChanged(RedrawForm);
        }

        internal IReadOnlyList<Entity> ShownEntities;
        protected Action ListViewOut;
        protected List<string> EntityPropNames = new List<string>() { "Name", "Level", "Health", "Damage", "Defense", "Price" };
        protected List<string> GroupByNames = new List<string>() { "Race", "Rank" };
        /// <summary>
        /// Обновляет форму
        /// </summary>
        internal void RedrawForm()
        {
            label_Gold.Text = $"Gold: {logic.Gold}";
            RedrawListView();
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
                case "Health":
                    entities = entities.OrderBy(e => e.Health).ToList();
                    break;
                case "Damage":
                    entities = entities.OrderBy(e => e.Damage).ToList();
                    break;
                case "Defense":
                    entities = entities.OrderBy(e => e.Defense).ToList();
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
                item.SubItems.Add(unit.Health.ToString());
                item.SubItems.Add(unit.Damage.ToString());
                item.SubItems.Add(unit.Defense.ToString());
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
                    item.SubItems.Add(unit.Health.ToString());
                    item.SubItems.Add(unit.Damage.ToString());
                    item.SubItems.Add(unit.Defense.ToString());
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

        private void button_Add_Click(object sender, EventArgs e)
        {
            using (AddForm form = new AddForm(logic))
            {
                form.ShowDialog();
            }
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
            logic.BuyUnit(ShownEntities[selectedItems[0].Index].id);
        }
    }
}
