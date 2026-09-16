namespace WindowsFormsApp
{
    partial class AddForm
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
            this.listView_AddProperty = new System.Windows.Forms.ListView();
            this.Property = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Value = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listBox_EntityTypes = new System.Windows.Forms.ListBox();
            this.Button_Add = new System.Windows.Forms.Button();
            this.Button_Change = new System.Windows.Forms.Button();
            this.Select = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label_Input = new System.Windows.Forms.Label();
            this.label_Types = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listView_AddProperty
            // 
            this.listView_AddProperty.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Property,
            this.Value});
            this.listView_AddProperty.HideSelection = false;
            this.listView_AddProperty.Location = new System.Drawing.Point(40, 130);
            this.listView_AddProperty.Name = "listView_AddProperty";
            this.listView_AddProperty.Size = new System.Drawing.Size(335, 298);
            this.listView_AddProperty.TabIndex = 0;
            this.listView_AddProperty.UseCompatibleStateImageBehavior = false;
            this.listView_AddProperty.View = System.Windows.Forms.View.Details;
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
            // listBox_EntityTypes
            // 
            this.listBox_EntityTypes.FormattingEnabled = true;
            this.listBox_EntityTypes.Location = new System.Drawing.Point(40, 35);
            this.listBox_EntityTypes.Name = "listBox_EntityTypes";
            this.listBox_EntityTypes.Size = new System.Drawing.Size(254, 30);
            this.listBox_EntityTypes.TabIndex = 1;
            // 
            // Button_Add
            // 
            this.Button_Add.BackColor = System.Drawing.Color.LemonChiffon;
            this.Button_Add.Location = new System.Drawing.Point(300, 434);
            this.Button_Add.Name = "Button_Add";
            this.Button_Add.Size = new System.Drawing.Size(75, 31);
            this.Button_Add.TabIndex = 2;
            this.Button_Add.Text = "Add";
            this.Button_Add.UseVisualStyleBackColor = false;
            // 
            // Button_Change
            // 
            this.Button_Change.Location = new System.Drawing.Point(300, 93);
            this.Button_Change.Name = "Button_Change";
            this.Button_Change.Size = new System.Drawing.Size(75, 31);
            this.Button_Change.TabIndex = 3;
            this.Button_Change.Text = "Change";
            this.Button_Change.UseVisualStyleBackColor = true;
            // 
            // Select
            // 
            this.Select.Location = new System.Drawing.Point(300, 34);
            this.Select.Name = "Select";
            this.Select.Size = new System.Drawing.Size(75, 31);
            this.Select.TabIndex = 4;
            this.Select.Text = "Select";
            this.Select.UseVisualStyleBackColor = true;
            this.Select.Click += new System.EventHandler(this.Select_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox1.Location = new System.Drawing.Point(40, 98);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(254, 26);
            this.textBox1.TabIndex = 5;
            // 
            // label_Input
            // 
            this.label_Input.AutoSize = true;
            this.label_Input.Location = new System.Drawing.Point(40, 79);
            this.label_Input.Name = "label_Input";
            this.label_Input.Size = new System.Drawing.Size(34, 13);
            this.label_Input.TabIndex = 6;
            this.label_Input.Text = "Input:";
            // 
            // label_Types
            // 
            this.label_Types.AutoSize = true;
            this.label_Types.Location = new System.Drawing.Point(37, 17);
            this.label_Types.Name = "label_Types";
            this.label_Types.Size = new System.Drawing.Size(39, 13);
            this.label_Types.TabIndex = 7;
            this.label_Types.Text = "Types:";
            // 
            // AddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(414, 491);
            this.Controls.Add(this.label_Types);
            this.Controls.Add(this.label_Input);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.Select);
            this.Controls.Add(this.Button_Change);
            this.Controls.Add(this.Button_Add);
            this.Controls.Add(this.listBox_EntityTypes);
            this.Controls.Add(this.listView_AddProperty);
            this.Name = "AddForm";
            this.Text = "AddForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView_AddProperty;
        private System.Windows.Forms.ListBox listBox_EntityTypes;
        private System.Windows.Forms.Button Button_Add;
        private System.Windows.Forms.Button Button_Change;
        private System.Windows.Forms.Button Select;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label_Input;
        private System.Windows.Forms.Label label_Types;
        private System.Windows.Forms.ColumnHeader Property;
        private System.Windows.Forms.ColumnHeader Value;
    }
}