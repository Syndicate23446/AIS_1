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
            this.textBox_HealthInput = new System.Windows.Forms.TextBox();
            this.textBox_DefenseInput = new System.Windows.Forms.TextBox();
            this.textBox_DamageInput = new System.Windows.Forms.TextBox();
            this.textBox_PriceInput = new System.Windows.Forms.TextBox();
            this.labelHealth = new System.Windows.Forms.Label();
            this.label_Defense = new System.Windows.Forms.Label();
            this.label_Damage = new System.Windows.Forms.Label();
            this.label_Price = new System.Windows.Forms.Label();
            this.button_Apply = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox_HealthInput
            // 
            this.textBox_HealthInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_HealthInput.Location = new System.Drawing.Point(129, 54);
            this.textBox_HealthInput.Name = "textBox_HealthInput";
            this.textBox_HealthInput.Size = new System.Drawing.Size(131, 26);
            this.textBox_HealthInput.TabIndex = 3;
            this.textBox_HealthInput.TextChanged += new System.EventHandler(this.textBox_HealthInput_TextChanged);
            // 
            // textBox_DefenseInput
            // 
            this.textBox_DefenseInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_DefenseInput.Location = new System.Drawing.Point(129, 118);
            this.textBox_DefenseInput.Name = "textBox_DefenseInput";
            this.textBox_DefenseInput.Size = new System.Drawing.Size(131, 26);
            this.textBox_DefenseInput.TabIndex = 5;
            this.textBox_DefenseInput.TextChanged += new System.EventHandler(this.textBox_DefenseInput_TextChanged);
            // 
            // textBox_DamageInput
            // 
            this.textBox_DamageInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_DamageInput.Location = new System.Drawing.Point(129, 86);
            this.textBox_DamageInput.Name = "textBox_DamageInput";
            this.textBox_DamageInput.Size = new System.Drawing.Size(131, 26);
            this.textBox_DamageInput.TabIndex = 4;
            this.textBox_DamageInput.TextChanged += new System.EventHandler(this.textBox_DamageInput_TextChanged);
            // 
            // textBox_PriceInput
            // 
            this.textBox_PriceInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_PriceInput.Location = new System.Drawing.Point(129, 150);
            this.textBox_PriceInput.Name = "textBox_PriceInput";
            this.textBox_PriceInput.Size = new System.Drawing.Size(131, 26);
            this.textBox_PriceInput.TabIndex = 6;
            this.textBox_PriceInput.TextChanged += new System.EventHandler(this.textBox_PriceInput_TextChanged);
            // 
            // labelHealth
            // 
            this.labelHealth.AutoSize = true;
            this.labelHealth.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelHealth.Location = new System.Drawing.Point(32, 54);
            this.labelHealth.Name = "labelHealth";
            this.labelHealth.Size = new System.Drawing.Size(53, 17);
            this.labelHealth.TabIndex = 10;
            this.labelHealth.Text = "Health:";
            // 
            // label_Defense
            // 
            this.label_Defense.AutoSize = true;
            this.label_Defense.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Defense.Location = new System.Drawing.Point(31, 118);
            this.label_Defense.Name = "label_Defense";
            this.label_Defense.Size = new System.Drawing.Size(65, 17);
            this.label_Defense.TabIndex = 12;
            this.label_Defense.Text = "Defense:";
            // 
            // label_Damage
            // 
            this.label_Damage.AutoSize = true;
            this.label_Damage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Damage.Location = new System.Drawing.Point(31, 86);
            this.label_Damage.Name = "label_Damage";
            this.label_Damage.Size = new System.Drawing.Size(65, 17);
            this.label_Damage.TabIndex = 11;
            this.label_Damage.Text = "Damage:";
            // 
            // label_Price
            // 
            this.label_Price.AutoSize = true;
            this.label_Price.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Price.Location = new System.Drawing.Point(31, 150);
            this.label_Price.Name = "label_Price";
            this.label_Price.Size = new System.Drawing.Size(44, 17);
            this.label_Price.TabIndex = 13;
            this.label_Price.Text = "Price:";
            // 
            // button_Apply
            // 
            this.button_Apply.Location = new System.Drawing.Point(306, 22);
            this.button_Apply.Name = "button_Apply";
            this.button_Apply.Size = new System.Drawing.Size(75, 34);
            this.button_Apply.TabIndex = 16;
            this.button_Apply.Text = "Apply";
            this.button_Apply.UseVisualStyleBackColor = true;
            this.button_Apply.Click += new System.EventHandler(this.button_Apply_Click);
            // 
            // EditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(414, 211);
            this.Controls.Add(this.button_Apply);
            this.Controls.Add(this.label_Price);
            this.Controls.Add(this.label_Defense);
            this.Controls.Add(this.label_Damage);
            this.Controls.Add(this.labelHealth);
            this.Controls.Add(this.textBox_PriceInput);
            this.Controls.Add(this.textBox_DefenseInput);
            this.Controls.Add(this.textBox_DamageInput);
            this.Controls.Add(this.textBox_HealthInput);
            this.MaximumSize = new System.Drawing.Size(430, 250);
            this.MinimumSize = new System.Drawing.Size(430, 250);
            this.Name = "EditForm";
            this.Text = "Info";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBox_HealthInput;
        private System.Windows.Forms.TextBox textBox_DefenseInput;
        private System.Windows.Forms.TextBox textBox_DamageInput;
        private System.Windows.Forms.TextBox textBox_PriceInput;
        private System.Windows.Forms.Label labelHealth;
        private System.Windows.Forms.Label label_Defense;
        private System.Windows.Forms.Label label_Damage;
        private System.Windows.Forms.Label label_Price;
        private System.Windows.Forms.Button button_Apply;
    }
}