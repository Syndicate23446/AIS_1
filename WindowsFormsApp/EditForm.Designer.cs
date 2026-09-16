namespace WindowsFormsApp
{
    partial class EditForm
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
            this.textBox_Info = new System.Windows.Forms.TextBox();
            this.Button_Edit = new System.Windows.Forms.Button();
            this.listView_Info = new System.Windows.Forms.ListView();
            this.Property = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Value = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.textBox_Input = new System.Windows.Forms.TextBox();
            this.Label_Input = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox_Info
            // 
            this.textBox_Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_Info.Location = new System.Drawing.Point(41, 32);
            this.textBox_Info.Name = "textBox_Info";
            this.textBox_Info.ReadOnly = true;
            this.textBox_Info.Size = new System.Drawing.Size(109, 26);
            this.textBox_Info.TabIndex = 8;
            // 
            // Button_Edit
            // 
            this.Button_Edit.Location = new System.Drawing.Point(294, 29);
            this.Button_Edit.Name = "Button_Edit";
            this.Button_Edit.Size = new System.Drawing.Size(82, 29);
            this.Button_Edit.TabIndex = 6;
            this.Button_Edit.Text = "Edit";
            this.Button_Edit.UseVisualStyleBackColor = true;
            // 
            // listView_Info
            // 
            this.listView_Info.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Property,
            this.Value});
            this.listView_Info.HideSelection = false;
            this.listView_Info.Location = new System.Drawing.Point(41, 64);
            this.listView_Info.Name = "listView_Info";
            this.listView_Info.Size = new System.Drawing.Size(335, 393);
            this.listView_Info.TabIndex = 5;
            this.listView_Info.UseCompatibleStateImageBehavior = false;
            this.listView_Info.View = System.Windows.Forms.View.Details;
            // 
            // Property
            // 
            this.Property.Text = "Property";
            this.Property.Width = 165;
            // 
            // Value
            // 
            this.Value.Text = "Value";
            this.Value.Width = 165;
            // 
            // textBox_Input
            // 
            this.textBox_Input.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_Input.Location = new System.Drawing.Point(156, 32);
            this.textBox_Input.Name = "textBox_Input";
            this.textBox_Input.Size = new System.Drawing.Size(132, 26);
            this.textBox_Input.TabIndex = 9;
            // 
            // Label_Input
            // 
            this.Label_Input.AutoSize = true;
            this.Label_Input.Location = new System.Drawing.Point(153, 16);
            this.Label_Input.Name = "Label_Input";
            this.Label_Input.Size = new System.Drawing.Size(34, 13);
            this.Label_Input.TabIndex = 10;
            this.Label_Input.Text = "Input:";
            // 
            // EditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(414, 491);
            this.Controls.Add(this.Label_Input);
            this.Controls.Add(this.textBox_Input);
            this.Controls.Add(this.textBox_Info);
            this.Controls.Add(this.Button_Edit);
            this.Controls.Add(this.listView_Info);
            this.MaximumSize = new System.Drawing.Size(430, 530);
            this.MinimumSize = new System.Drawing.Size(430, 530);
            this.Name = "EditForm";
            this.Text = "Info";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_Info;
        private System.Windows.Forms.Button Button_Edit;
        private System.Windows.Forms.ListView listView_Info;
        private System.Windows.Forms.ColumnHeader Value;
        private System.Windows.Forms.ColumnHeader Property;
        private System.Windows.Forms.TextBox textBox_Input;
        private System.Windows.Forms.Label Label_Input;
    }
}