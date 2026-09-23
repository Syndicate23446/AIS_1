namespace WindowsFormsApp
{
    partial class ShopForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.listView_main = new System.Windows.Forms.ListView();
            this.column_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Level = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Health = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Damage = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Defense = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Price = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.button_Info = new System.Windows.Forms.Button();
            this.button_Add = new System.Windows.Forms.Button();
            this.button_Remove = new System.Windows.Forms.Button();
            this.label_Gold = new System.Windows.Forms.Label();
            this.button_Buy = new System.Windows.Forms.Button();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.comboBox_GroupBy = new System.Windows.Forms.ComboBox();
            this.comboBox_SortBy = new System.Windows.Forms.ComboBox();
            this.checkBox_SortedInverse = new System.Windows.Forms.CheckBox();
            this.checkBox_Group = new System.Windows.Forms.CheckBox();
            this.checkBox_Sort = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // listView_main
            // 
            this.listView_main.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_Name,
            this.column_Level,
            this.column_Health,
            this.column_Damage,
            this.column_Defense,
            this.column_Price});
            this.listView_main.HideSelection = false;
            this.listView_main.Location = new System.Drawing.Point(42, 88);
            this.listView_main.Name = "listView_main";
            this.listView_main.Size = new System.Drawing.Size(379, 324);
            this.listView_main.TabIndex = 0;
            this.listView_main.UseCompatibleStateImageBehavior = false;
            this.listView_main.View = System.Windows.Forms.View.Details;
            // 
            // column_Name
            // 
            this.column_Name.Text = "Name";
            // 
            // column_Level
            // 
            this.column_Level.Text = "Level";
            // 
            // column_Health
            // 
            this.column_Health.Text = "Health";
            // 
            // column_Damage
            // 
            this.column_Damage.Text = "Damage";
            // 
            // column_Defense
            // 
            this.column_Defense.Text = "Defense";
            // 
            // column_Price
            // 
            this.column_Price.Text = "Price";
            // 
            // button_Info
            // 
            this.button_Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Info.Location = new System.Drawing.Point(427, 128);
            this.button_Info.Name = "button_Info";
            this.button_Info.Size = new System.Drawing.Size(50, 34);
            this.button_Info.TabIndex = 1;
            this.button_Info.Text = "Info";
            this.button_Info.UseVisualStyleBackColor = true;
            this.button_Info.Click += new System.EventHandler(this.button_Info_Click);
            // 
            // button_Add
            // 
            this.button_Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Add.Location = new System.Drawing.Point(427, 88);
            this.button_Add.Name = "button_Add";
            this.button_Add.Size = new System.Drawing.Size(50, 34);
            this.button_Add.TabIndex = 2;
            this.button_Add.Text = "Add";
            this.button_Add.UseVisualStyleBackColor = true;
            this.button_Add.Click += new System.EventHandler(this.button_Add_Click);
            // 
            // button_Remove
            // 
            this.button_Remove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Remove.Location = new System.Drawing.Point(427, 168);
            this.button_Remove.Name = "button_Remove";
            this.button_Remove.Size = new System.Drawing.Size(50, 34);
            this.button_Remove.TabIndex = 3;
            this.button_Remove.Text = "Del";
            this.button_Remove.UseVisualStyleBackColor = true;
            this.button_Remove.Click += new System.EventHandler(this.button_Remove_Click);
            // 
            // label_Gold
            // 
            this.label_Gold.AutoSize = true;
            this.label_Gold.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label_Gold.Location = new System.Drawing.Point(167, 40);
            this.label_Gold.Name = "label_Gold";
            this.label_Gold.Size = new System.Drawing.Size(43, 20);
            this.label_Gold.TabIndex = 8;
            this.label_Gold.Text = "Gold";
            // 
            // button_Buy
            // 
            this.button_Buy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Buy.Location = new System.Drawing.Point(43, 34);
            this.button_Buy.Name = "button_Buy";
            this.button_Buy.Size = new System.Drawing.Size(75, 34);
            this.button_Buy.TabIndex = 9;
            this.button_Buy.Text = "Buy";
            this.button_Buy.UseVisualStyleBackColor = true;
            this.button_Buy.Click += new System.EventHandler(this.button_Buy_Click);
            // 
            // comboBox_GroupBy
            // 
            this.comboBox_GroupBy.FormattingEnabled = true;
            this.comboBox_GroupBy.Location = new System.Drawing.Point(110, 488);
            this.comboBox_GroupBy.Name = "comboBox_GroupBy";
            this.comboBox_GroupBy.Size = new System.Drawing.Size(97, 21);
            this.comboBox_GroupBy.TabIndex = 33;
            this.comboBox_GroupBy.SelectedIndexChanged += new System.EventHandler(this.comboBox_GroupBy_SelectedIndexChanged);
            // 
            // comboBox_SortBy
            // 
            this.comboBox_SortBy.FormattingEnabled = true;
            this.comboBox_SortBy.Location = new System.Drawing.Point(110, 434);
            this.comboBox_SortBy.Name = "comboBox_SortBy";
            this.comboBox_SortBy.Size = new System.Drawing.Size(97, 21);
            this.comboBox_SortBy.TabIndex = 32;
            this.comboBox_SortBy.SelectedIndexChanged += new System.EventHandler(this.comboBox_SortBy_SelectedIndexChanged);
            // 
            // checkBox_SortedInverse
            // 
            this.checkBox_SortedInverse.AutoSize = true;
            this.checkBox_SortedInverse.Location = new System.Drawing.Point(28, 461);
            this.checkBox_SortedInverse.Name = "checkBox_SortedInverse";
            this.checkBox_SortedInverse.Size = new System.Drawing.Size(76, 17);
            this.checkBox_SortedInverse.TabIndex = 31;
            this.checkBox_SortedInverse.Text = "Ascending";
            this.checkBox_SortedInverse.UseVisualStyleBackColor = true;
            this.checkBox_SortedInverse.CheckedChanged += new System.EventHandler(this.checkBox_SortedInverse_CheckedChanged);
            // 
            // checkBox_Group
            // 
            this.checkBox_Group.AutoSize = true;
            this.checkBox_Group.Location = new System.Drawing.Point(28, 492);
            this.checkBox_Group.Name = "checkBox_Group";
            this.checkBox_Group.Size = new System.Drawing.Size(69, 17);
            this.checkBox_Group.TabIndex = 29;
            this.checkBox_Group.Text = "Group by";
            this.checkBox_Group.UseVisualStyleBackColor = true;
            this.checkBox_Group.CheckedChanged += new System.EventHandler(this.checkBox_Group_CheckedChanged);
            // 
            // checkBox_Sort
            // 
            this.checkBox_Sort.AutoSize = true;
            this.checkBox_Sort.Location = new System.Drawing.Point(28, 438);
            this.checkBox_Sort.Name = "checkBox_Sort";
            this.checkBox_Sort.Size = new System.Drawing.Size(59, 17);
            this.checkBox_Sort.TabIndex = 28;
            this.checkBox_Sort.Text = "Sort by";
            this.checkBox_Sort.UseVisualStyleBackColor = true;
            this.checkBox_Sort.CheckedChanged += new System.EventHandler(this.checkBox_Sort_CheckedChanged);
            // 
            // ShopForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(504, 531);
            this.Controls.Add(this.comboBox_GroupBy);
            this.Controls.Add(this.comboBox_SortBy);
            this.Controls.Add(this.checkBox_SortedInverse);
            this.Controls.Add(this.checkBox_Group);
            this.Controls.Add(this.checkBox_Sort);
            this.Controls.Add(this.button_Buy);
            this.Controls.Add(this.label_Gold);
            this.Controls.Add(this.button_Remove);
            this.Controls.Add(this.button_Add);
            this.Controls.Add(this.button_Info);
            this.Controls.Add(this.listView_main);
            this.MaximumSize = new System.Drawing.Size(520, 570);
            this.MinimumSize = new System.Drawing.Size(520, 570);
            this.Name = "ShopForm";
            this.Text = "Selector";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView_main;
        private System.Windows.Forms.ColumnHeader column_Name;
        private System.Windows.Forms.Button button_Info;
        private System.Windows.Forms.Button button_Add;
        private System.Windows.Forms.Button button_Remove;
        private System.Windows.Forms.Label label_Gold;
        private System.Windows.Forms.Button button_Buy;
        private System.Windows.Forms.ColumnHeader column_Level;
        private System.Windows.Forms.ColumnHeader column_Health;
        private System.Windows.Forms.ColumnHeader column_Damage;
        private System.Windows.Forms.ColumnHeader column_Defense;
        private System.Windows.Forms.HelpProvider helpProvider1;
        private System.Windows.Forms.ComboBox comboBox_GroupBy;
        private System.Windows.Forms.ComboBox comboBox_SortBy;
        private System.Windows.Forms.CheckBox checkBox_SortedInverse;
        private System.Windows.Forms.CheckBox checkBox_Group;
        private System.Windows.Forms.CheckBox checkBox_Sort;
        private System.Windows.Forms.ColumnHeader column_Price;
    }
}

