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
            logic.SubscribeToStateChanged();
            RedrawForm();
        }

        internal void RedrawForm()
        {
            textBox_Info.Text = $"{entity.Name} ({entity.GetType().Name})";

        }
    }
}
