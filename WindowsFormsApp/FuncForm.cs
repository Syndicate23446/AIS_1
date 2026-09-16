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
    public partial class FuncForm : Form
    {
        protected Logic logic;
        protected Entity entity;
        public FuncForm(Logic logic, Entity entity)
        {
            this.logic = logic;
            this.entity = entity;
            InitializeComponent();
            logic.SubscribeToStateChanged(RedrawForm);
            RedrawForm();
        }

        internal void RedrawForm()
        {
            
        }

        private void Button_ExecuteFunc_Click(object sender, EventArgs e)
        {
            
        }
    }
}
