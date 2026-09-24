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

        private void textBox_YieldInput_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_YieldInput.Text, out int value))
            {
                textBox_YieldInput.Text = value.ToString();
            }
            else if (value < 0)
            {
                MessageBox.Show("Damage must be >= 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Not a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox_YieldInput.Text = null;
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
            if (string.IsNullOrWhiteSpace(textBox_YieldInput.Text))
            {
                MessageBox.Show("Damage cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                int.Parse(textBox_YieldInput.Text),
                int.Parse(textBox_PriceInput.Text)
            );

            logic.AddUnitToCatalog(entity.Name, entity.Race, entity.Rank, entity.GetBaseYield(), entity.Price);
            
        }
    }
}
