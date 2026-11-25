using Model;
using Model.Interfaces;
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
    public partial class EditForm : Form
    {
        protected ILogic logic;
        protected Entity entity;
        public EditForm(ILogic logic, Entity entity)
        {
            this.logic = logic;
            this.entity = entity;

            InitializeComponent();
            textBox_BaseYieldInput.Text = entity.GetBaseYield().ToString();
            textBox_PriceInput.Text = entity.Price.ToString();


            logic.SubscribeToStateChanged();
        }

        private void textBox_PriceInput_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox_PriceInput.Text, out int value) && textBox_PriceInput.Text != null)
            {
                textBox_PriceInput.Text = null;
                MessageBox.Show("Not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (value < 1)
            {
                textBox_PriceInput.Text = null;
                MessageBox.Show("Price must be >= 1", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else 
            {
                textBox_PriceInput.Text = value.ToString();
            }
              
        }
        private void textBox_BaseYieldInput_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_BaseYieldInput.Text, out int value))
            {
                textBox_BaseYieldInput.Text = value.ToString();
            }
            else if (value < 0)
            {
                MessageBox.Show("Base Yield must be >= 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox_BaseYieldInput.Text = null;
            }
        }

        private void button_Apply_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_PriceInput.Text))
            {
                MessageBox.Show("Price cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox_BaseYieldInput.Text))
            {
                MessageBox.Show("Yeild cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //entity = new Entity(
            //    textBox_NameInput.Text,
            //    (Race)Enum.Parse(typeof(Race), comboBox_RaceInput.SelectedItem.ToString()),
            //    (Rank)Enum.Parse(typeof(Rank), comboBox_RankInput.SelectedItem.ToString()),
            //    int.Parse(textBox_DamageInput.Text),
            //    int.Parse(textBox_HealthInput.Text),
            //    int.Parse(textBox_PriceInput.Text),
            //    int.Parse(textBox_DefenseInput.Text)
            //);
            entity.Yield = int.Parse(textBox_BaseYieldInput.Text);
            entity.Price = int.Parse(textBox_PriceInput.Text);

            logic.EditCatalogUnit(entity.Id, entity.GetBaseYield(), entity.Price);
        }
    }
}
