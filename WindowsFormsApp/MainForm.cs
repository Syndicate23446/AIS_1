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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp
{
    public partial class MainForm : Form
    {
        static Logic logic = new Logic();
        public MainForm()
        {
            InitializeComponent();
            logic.SubscribeToStateChanged(RedrawForm);
            logic.BuyUnit(logic.GetUnitCatalog().First().id);
            RedrawForm();
        }

        internal IReadOnlyList<Entity> ShownEntities;
        protected Action ListViewOut;
        protected List<string> EntityPropNames = new List<string>() { "Name", "Level", "Health", "Damage", "Defense", "Price" };
        protected List<string> GroupByNames = new List<string>() { "Race", "Rank" };

        public void RedrawForm()
        {
            label_Gold.Text = $"Gold: {logic.Gold}";

            for (int i = 0; i < EntityPropNames.Count; i++)
            {
                listBox_SortBy.Items.Add(EntityPropNames[i]);
                listBox_FilteredBy.Items.Add(EntityPropNames[i]);
            }

            for (int i = 0; i < GroupByNames.Count; i++)
            {
                listBox_GroupBy.Items.Add(GroupByNames[i]);
            }

            RedrawListView();
        }

        public void RedrawListView()
        {
            IReadOnlyList<Entity> entities;
            if (checkBox_Sort.Checked)
            {
                switch(listBox_SortBy.SelectedItem)
                {
                    case "Name":
                        entities = logic.GetUnitCatalog().OrderBy(e => e.Name).ToList();
                        break;
                    case "Level":
                        entities = logic.GetUnitCatalog().OrderBy(e => e.Level).ToList();
                        break;
                    case "Health":
                        entities = logic.GetUnitCatalog().OrderBy(e => e.Health).ToList();
                        break;
                    case "Damage":
                        entities = logic.GetUnitCatalog().OrderBy(e => e.Damage).ToList();
                        break;
                    case "Defense":
                        entities = logic.GetUnitCatalog().OrderBy(e => e.Defense).ToList();
                        break;
                    case "Price":
                        entities = logic.GetUnitCatalog().OrderBy(e => e.Price).ToList();
                        break;
                    default:
                        entities = logic.GetUnitCatalog();
                        break;
                }
                if (checkBox_SortedInverse.Checked)
                {
                    entities = entities.Reverse().ToList();
                }
            }
            else
            {
                entities = logic.GetUnitCatalog();
            }

            ShownEntities = entities;
            listView_PlayerUnits.Groups.Clear();
            listView_PlayerUnits.Items.Clear();

            if (checkBox_Group.Checked && listBox_GroupBy.SelectedItem != null)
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
                listView_PlayerUnits.Items.Add(item);
            }
        }

        protected void ShowListViewGrouped()
        {
            IEnumerable<IGrouping<string, Entity>> grouped;
            if (listBox_GroupBy.SelectedItem.ToString() == "Race")
            {
                grouped = ShownEntities.GroupBy(p => p.Race.ToString());
            }
            else if (listBox_GroupBy.SelectedItem.ToString() == "Rank")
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
                    item.SubItems.Add(unit.Health.ToString());
                    item.SubItems.Add(unit.Damage.ToString());
                    item.SubItems.Add(unit.Defense.ToString());
                    item.SubItems.Add(unit.Price.ToString());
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
                    logic.SellPlayerUnit(unitToSell.id);
                    RedrawForm();
                }
            }
        }

        private void checkBox_Sort_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }
        private void listBox_SortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void checkBox_Group_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }
        private void listBox_GroupBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void listBox_FilteredBy_SelectedIndexChanged(object sender, EventArgs e)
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
    }
}
