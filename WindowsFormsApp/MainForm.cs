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

        public void RedrawForm()
        {
            label_Gold.Text = $"Gold: {logic.Gold}";
            RedrawListView();
        }

        public void RedrawListView()
        {
            IReadOnlyList<Entity> entities;
            if (checkBox_Sort.Checked)
            {
                entities = logic.GetUnitCatalog().OrderBy(e => e.Name).ToList();
            }
            else
            {
                entities = logic.GetUnitCatalog();
            }

            ShownEntities = entities;
            listView_PlayerUnits.Items.Clear();
            foreach (var unit in ShownEntities)
            {
                var item = new ListViewItem(unit.Name);
                item.SubItems.Add(unit.Level.ToString());
                item.SubItems.Add(unit.Health.ToString());
                item.SubItems.Add(unit.Damage.ToString());
                item.SubItems.Add(unit.Defense.ToString());
                listView_PlayerUnits.Items.Add(item);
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
    }
}
