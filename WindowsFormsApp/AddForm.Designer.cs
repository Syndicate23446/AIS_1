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
            this.textBox_NameInput = new System.Windows.Forms.TextBox();
            this.textBox_YieldInput = new System.Windows.Forms.TextBox();
            this.textBox_PriceInput = new System.Windows.Forms.TextBox();
            this.label_Name = new System.Windows.Forms.Label();
            this.label_Race = new System.Windows.Forms.Label();
            this.label_Rank = new System.Windows.Forms.Label();
            this.label_Damage = new System.Windows.Forms.Label();
            this.label_Price = new System.Windows.Forms.Label();
            this.comboBox_RaceInput = new System.Windows.Forms.ComboBox();
            this.comboBox_RankInput = new System.Windows.Forms.ComboBox();
            this.button_Apply = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox_NameInput
            // 
            this.textBox_NameInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_NameInput.Location = new System.Drawing.Point(137, 57);
            this.textBox_NameInput.Name = "textBox_NameInput";
            this.textBox_NameInput.Size = new System.Drawing.Size(131, 26);
            this.textBox_NameInput.TabIndex = 0;
            // 
            // textBox_YieldInput
            // 
            this.textBox_YieldInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_YieldInput.Location = new System.Drawing.Point(137, 151);
            this.textBox_YieldInput.Name = "textBox_YieldInput";
            this.textBox_YieldInput.Size = new System.Drawing.Size(131, 26);
            this.textBox_YieldInput.TabIndex = 4;
            this.textBox_YieldInput.TextChanged += new System.EventHandler(this.textBox_YieldInput_TextChanged);
            // 
            // textBox_PriceInput
            // 
            this.textBox_PriceInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_PriceInput.Location = new System.Drawing.Point(137, 183);
            this.textBox_PriceInput.Name = "textBox_PriceInput";
            this.textBox_PriceInput.Size = new System.Drawing.Size(131, 26);
            this.textBox_PriceInput.TabIndex = 6;
            this.textBox_PriceInput.TextChanged += new System.EventHandler(this.textBox_PriceInput_TextChanged);
            // 
            // label_Name
            // 
            this.label_Name.AutoSize = true;
            this.label_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Name.Location = new System.Drawing.Point(40, 57);
            this.label_Name.Name = "label_Name";
            this.label_Name.Size = new System.Drawing.Size(49, 17);
            this.label_Name.TabIndex = 7;
            this.label_Name.Text = "Name:";
            // 
            // label_Race
            // 
            this.label_Race.AutoSize = true;
            this.label_Race.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Race.Location = new System.Drawing.Point(40, 89);
            this.label_Race.Name = "label_Race";
            this.label_Race.Size = new System.Drawing.Size(45, 17);
            this.label_Race.TabIndex = 8;
            this.label_Race.Text = "Race:";
            // 
            // label_Rank
            // 
            this.label_Rank.AutoSize = true;
            this.label_Rank.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Rank.Location = new System.Drawing.Point(40, 121);
            this.label_Rank.Name = "label_Rank";
            this.label_Rank.Size = new System.Drawing.Size(45, 17);
            this.label_Rank.TabIndex = 9;
            this.label_Rank.Text = "Rank:";
            // 
            // label_Damage
            // 
            this.label_Damage.AutoSize = true;
            this.label_Damage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Damage.Location = new System.Drawing.Point(39, 151);
            this.label_Damage.Name = "label_Damage";
            this.label_Damage.Size = new System.Drawing.Size(43, 17);
            this.label_Damage.TabIndex = 11;
            this.label_Damage.Text = "Yield:";
            // 
            // label_Price
            // 
            this.label_Price.AutoSize = true;
            this.label_Price.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Price.Location = new System.Drawing.Point(39, 183);
            this.label_Price.Name = "label_Price";
            this.label_Price.Size = new System.Drawing.Size(44, 17);
            this.label_Price.TabIndex = 13;
            this.label_Price.Text = "Price:";
            // 
            // comboBox_RaceInput
            // 
            this.comboBox_RaceInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.comboBox_RaceInput.FormattingEnabled = true;
            this.comboBox_RaceInput.Location = new System.Drawing.Point(137, 89);
            this.comboBox_RaceInput.Name = "comboBox_RaceInput";
            this.comboBox_RaceInput.Size = new System.Drawing.Size(131, 24);
            this.comboBox_RaceInput.TabIndex = 14;
            // 
            // comboBox_RankInput
            // 
            this.comboBox_RankInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.comboBox_RankInput.FormattingEnabled = true;
            this.comboBox_RankInput.Location = new System.Drawing.Point(137, 121);
            this.comboBox_RankInput.Name = "comboBox_RankInput";
            this.comboBox_RankInput.Size = new System.Drawing.Size(131, 24);
            this.comboBox_RankInput.TabIndex = 15;
            // 
            // button_Apply
            // 
            this.button_Apply.Location = new System.Drawing.Point(307, 49);
            this.button_Apply.Name = "button_Apply";
            this.button_Apply.Size = new System.Drawing.Size(75, 34);
            this.button_Apply.TabIndex = 16;
            this.button_Apply.Text = "Add";
            this.button_Apply.UseVisualStyleBackColor = true;
            this.button_Apply.Click += new System.EventHandler(this.button_Apply_Click);
            // 
            // AddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(414, 261);
            this.Controls.Add(this.button_Apply);
            this.Controls.Add(this.comboBox_RankInput);
            this.Controls.Add(this.comboBox_RaceInput);
            this.Controls.Add(this.label_Price);
            this.Controls.Add(this.label_Damage);
            this.Controls.Add(this.label_Rank);
            this.Controls.Add(this.label_Race);
            this.Controls.Add(this.label_Name);
            this.Controls.Add(this.textBox_PriceInput);
            this.Controls.Add(this.textBox_YieldInput);
            this.Controls.Add(this.textBox_NameInput);
            this.MaximumSize = new System.Drawing.Size(430, 300);
            this.MinimumSize = new System.Drawing.Size(430, 300);
            this.Name = "AddForm";
            this.Text = "Add Unit";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_NameInput;
        private System.Windows.Forms.TextBox textBox_YieldInput;
        private System.Windows.Forms.TextBox textBox_PriceInput;
        private System.Windows.Forms.Label label_Name;
        private System.Windows.Forms.Label label_Race;
        private System.Windows.Forms.Label label_Rank;
        private System.Windows.Forms.Label label_Damage;
        private System.Windows.Forms.Label label_Price;
        private System.Windows.Forms.ComboBox comboBox_RaceInput;
        private System.Windows.Forms.ComboBox comboBox_RankInput;
        private System.Windows.Forms.Button button_Apply;
    }
}