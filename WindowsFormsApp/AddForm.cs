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
    public partial class AddForm : Form
    {
        protected Logic logic;
        protected Entity entity;
        public AddForm(Logic logic)
        {
            this.logic = logic;
            InitializeComponent();
            for (int i = 0; i < RaceNames.Count; i++)
            {
                comboBox_RaceInput.Items.Add(RaceNames[i]);
            }
            for (int i = 0; i < RankNames.Count; i++)
            {
                comboBox_RankInput.Items.Add(RankNames[i]);
            }
            logic.SubscribeToStateChanged();
        }
        protected List<string> RaceNames = new List<string>() { "Человек", "Эльф", "Нежить", "Небожитель", "Демон" };
        protected List<string> RankNames = new List<string>() { "Обычный", "Опытный", "Ветеран" };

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
            if (string.IsNullOrWhiteSpace(textBox_NameInput.Text))
            {
                MessageBox.Show("Name cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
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
            if (comboBox_RaceInput.SelectedItem == null)
            {
                MessageBox.Show("Race cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (comboBox_RankInput.SelectedItem == null)
            {
                MessageBox.Show("Rank cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            entity = new Entity(
                textBox_NameInput.Text,
                (Race)Enum.Parse(typeof(Race), comboBox_RaceInput.SelectedItem.ToString()),
                (Rank)Enum.Parse(typeof(Rank), comboBox_RankInput.SelectedItem.ToString()),
                int.Parse(textBox_DamageInput.Text),
                int.Parse(textBox_HealthInput.Text),
                int.Parse(textBox_PriceInput.Text),
                int.Parse(textBox_DefenseInput.Text)
            );

            logic.AddUnitToCatalog(entity.Name, entity.Race, entity.Rank, entity.Health, entity.Damage, entity.Defense, entity.Price);
            
        }
    }
}
