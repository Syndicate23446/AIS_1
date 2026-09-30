using Model;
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
            textBox_BaseYieldInput.Text = entity.GetBaseYield().ToString();
            textBox_PriceInput.Text = entity.Price.ToString();


            logic.SubscribeToStateChanged();
        }


        private void button_Apply_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_PriceInput.Text))
            {
                MessageBox.Show("Заполните цену", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(textBox_BaseYieldInput.Text, out int value))
            {
                MessageBox.Show("Цена не число", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (value < 0)
            {
                MessageBox.Show("Базовый доход >= 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox_BaseYieldInput.Text))
            {
                MessageBox.Show("Заполните доход", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(textBox_BaseYieldInput.Text, out value)) 
            {
                MessageBox.Show("Не число", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox_BaseYieldInput.Text = null;
            }
            else if (value < 0)
            {
                MessageBox.Show("Базовый доход >= 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            entity.Yield = int.Parse(textBox_BaseYieldInput.Text);
            entity.Price = int.Parse(textBox_PriceInput.Text);

            logic.EditCatalogUnit(entity.id, entity.GetBaseYield(), entity.Price);
            SystemSounds.A.Play();
        }
    }
}
