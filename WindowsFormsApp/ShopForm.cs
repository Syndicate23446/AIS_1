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
        public ShopForm(Logic logic)
        {
            InitializeComponent();
            this.logic = logic;
            RedrawForm();
            logic.SubscribeToStateChanged(RedrawForm);
        }

        internal IReadOnlyList<Entity> ShownEntities;
        protected Action ListViewOut;
        internal void RedrawForm()
        {
            label_Gold.Text = $"Gold: {logic.Gold}";
            listView_main.Items.Clear();

            IReadOnlyList<Entity> entities;
            if (checkBox_Sort.Checked)
            {
                //entities = logic.SortByName();
                entities = logic.GetUnitCatalog().OrderBy(e => e.Name).ToList();
            }
            else
            {
                entities = logic.GetUnitCatalog();
            }

            ShownEntities = entities;

            //ListViewOut();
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
            //logic
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
