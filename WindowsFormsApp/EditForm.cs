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
    public partial class EditForm : Form
    {
        protected Logic logic;
        protected Entity entity;
        public EditForm(Logic logic, Entity entity)
        {
            this.logic = logic;
            this.entity = entity;

            InitializeComponent();
            textBox_DamageInput.Text = entity.Damage.ToString();
            textBox_HealthInput.Text = entity.Health.ToString();
            textBox_PriceInput.Text = entity.Price.ToString();
            textBox_DefenseInput.Text = entity.Defense.ToString();


            logic.SubscribeToStateChanged();
        }

        private void textBox_PriceInput_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_PriceInput.Text, out int value))
            {
                textBox_PriceInput.Text = value.ToString();
            }
            else if (value < 1)
            {
                MessageBox.Show("Price must be >= 1", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox_PriceInput.Text = null;
            }
        }

        private void textBox_DefenseInput_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_DefenseInput.Text, out int value))
            {
                textBox_DefenseInput.Text = value.ToString();
            }
            else if (value < 0)
            {
                MessageBox.Show("Defense must be >= 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox_DefenseInput.Text = null;
            }
        }

        private void textBox_DamageInput_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_DamageInput.Text, out int value))
            {
                textBox_DamageInput.Text = value.ToString();
            }
            else if (value < 0)
            {
                MessageBox.Show("Damage must be >= 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox_DamageInput.Text = null;
            }
        }

        private void textBox_HealthInput_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_HealthInput.Text, out int value))
            {
                textBox_HealthInput.Text = value.ToString();
            }
            else if (value < 1)
            {
                MessageBox.Show("Health must be >= 1", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox_HealthInput.Text = null;
            }
        }

        private void button_Apply_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_PriceInput.Text))
            {
                MessageBox.Show("Price cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox_DefenseInput.Text))
            {
                MessageBox.Show("Defense cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox_DamageInput.Text))
            {
                MessageBox.Show("Damage cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox_HealthInput.Text))
            {
                MessageBox.Show("Health cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            entity.Health = int.Parse(textBox_HealthInput.Text);
            entity.Damage = int.Parse(textBox_DamageInput.Text);
            entity.Defense = int.Parse(textBox_DefenseInput.Text);
            entity.Price = int.Parse(textBox_PriceInput.Text);

            logic.EditCatalogUnit(entity.id, entity.Health, entity.Damage, entity.Defense, entity.Price);
        }
    }
}
