namespace WindowsFormsApp
{
    partial class FuncForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listView_Funcs = new System.Windows.Forms.ListView();
            this.Function = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Button_ExecuteFunc = new System.Windows.Forms.Button();
            this.TextBox_FuncOut = new System.Windows.Forms.TextBox();
            this.textBox_Info = new System.Windows.Forms.TextBox();
            this.Description = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // listView_Funcs
            // 
            this.listView_Funcs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Function,
            this.Description});
            this.listView_Funcs.HideSelection = false;
            this.listView_Funcs.Location = new System.Drawing.Point(37, 60);
            this.listView_Funcs.Name = "listView_Funcs";
            this.listView_Funcs.Size = new System.Drawing.Size(335, 351);
            this.listView_Funcs.TabIndex = 0;
            this.listView_Funcs.UseCompatibleStateImageBehavior = false;
            this.listView_Funcs.View = System.Windows.Forms.View.Details;
            // 
            // Function
            // 
            this.Function.Text = "Function";
            this.Function.Width = 165;
            // 
            // Button_ExecuteFunc
            // 
            this.Button_ExecuteFunc.Location = new System.Drawing.Point(290, 25);
            this.Button_ExecuteFunc.Name = "Button_ExecuteFunc";
            this.Button_ExecuteFunc.Size = new System.Drawing.Size(82, 29);
            this.Button_ExecuteFunc.TabIndex = 1;
            this.Button_ExecuteFunc.Text = "Execute";
            this.Button_ExecuteFunc.UseVisualStyleBackColor = true;
            this.Button_ExecuteFunc.Click += new System.EventHandler(this.Button_ExecuteFunc_Click);
            // 
            // TextBox_FuncOut
            // 
            this.TextBox_FuncOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.TextBox_FuncOut.Location = new System.Drawing.Point(37, 431);
            this.TextBox_FuncOut.Name = "TextBox_FuncOut";
            this.TextBox_FuncOut.ReadOnly = true;
            this.TextBox_FuncOut.Size = new System.Drawing.Size(335, 29);
            this.TextBox_FuncOut.TabIndex = 3;
            // 
            // textBox_Info
            // 
            this.textBox_Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_Info.Location = new System.Drawing.Point(37, 28);
            this.textBox_Info.Name = "textBox_Info";
            this.textBox_Info.ReadOnly = true;
            this.textBox_Info.Size = new System.Drawing.Size(247, 26);
            this.textBox_Info.TabIndex = 4;
            // 
            // Description
            // 
            this.Description.Text = "Description";
            this.Description.Width = 165;
            // 
            // FuncForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(414, 491);
            this.Controls.Add(this.textBox_Info);
            this.Controls.Add(this.TextBox_FuncOut);
            this.Controls.Add(this.Button_ExecuteFunc);
            this.Controls.Add(this.listView_Funcs);
            this.MaximumSize = new System.Drawing.Size(430, 530);
            this.MinimumSize = new System.Drawing.Size(430, 530);
            this.Name = "FuncForm";
            this.Text = "Functions";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView_Funcs;
        private System.Windows.Forms.Button Button_ExecuteFunc;
        private System.Windows.Forms.TextBox TextBox_FuncOut;
        private System.Windows.Forms.TextBox textBox_Info;
        private System.Windows.Forms.ColumnHeader Function;
        private System.Windows.Forms.ColumnHeader Description;
    }
}