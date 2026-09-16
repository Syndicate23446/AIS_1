namespace WindowsFormsApp
{
    partial class MainForm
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
            this.button_Shop = new System.Windows.Forms.Button();
            this.listView_PlayerUnits = new System.Windows.Forms.ListView();
            this.column_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Level = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Health = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Damage = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Defense = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listBox_GroupBy = new System.Windows.Forms.ListBox();
            this.checkBox_Group = new System.Windows.Forms.CheckBox();
            this.listBox_SortBy = new System.Windows.Forms.ListBox();
            this.checkBox_Sort = new System.Windows.Forms.CheckBox();
            this.button_Sell = new System.Windows.Forms.Button();
            this.label_Gold = new System.Windows.Forms.Label();
            this.checkBox_Filter = new System.Windows.Forms.CheckBox();
            this.listBox_FilterValue = new System.Windows.Forms.ListBox();
            this.listBox_FilteredBy = new System.Windows.Forms.ListBox();
            this.checkBox_SortedInverse = new System.Windows.Forms.CheckBox();
            this.column_Price = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // button_Shop
            // 
            this.button_Shop.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Shop.Location = new System.Drawing.Point(315, 39);
            this.button_Shop.Name = "button_Shop";
            this.button_Shop.Size = new System.Drawing.Size(75, 34);
            this.button_Shop.TabIndex = 0;
            this.button_Shop.Text = "Shop";
            this.button_Shop.UseVisualStyleBackColor = true;
            this.button_Shop.Click += new System.EventHandler(this.button_Shop_Click);
            // 
            // listView_PlayerUnits
            // 
            this.listView_PlayerUnits.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_Name,
            this.column_Level,
            this.column_Health,
            this.column_Damage,
            this.column_Defense,
            this.column_Price});
            this.listView_PlayerUnits.HideSelection = false;
            this.listView_PlayerUnits.Location = new System.Drawing.Point(42, 88);
            this.listView_PlayerUnits.Name = "listView_PlayerUnits";
            this.listView_PlayerUnits.Size = new System.Drawing.Size(398, 324);
            this.listView_PlayerUnits.TabIndex = 1;
            this.listView_PlayerUnits.UseCompatibleStateImageBehavior = false;
            this.listView_PlayerUnits.View = System.Windows.Forms.View.Details;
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
            // listBox_GroupBy
            // 
            this.listBox_GroupBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.listBox_GroupBy.FormattingEnabled = true;
            this.listBox_GroupBy.ItemHeight = 16;
            this.listBox_GroupBy.Location = new System.Drawing.Point(133, 483);
            this.listBox_GroupBy.Name = "listBox_GroupBy";
            this.listBox_GroupBy.Size = new System.Drawing.Size(89, 20);
            this.listBox_GroupBy.TabIndex = 16;
            this.listBox_GroupBy.SelectedIndexChanged += new System.EventHandler(this.listBox_GroupBy_SelectedIndexChanged);
            // 
            // checkBox_Group
            // 
            this.checkBox_Group.AutoSize = true;
            this.checkBox_Group.Location = new System.Drawing.Point(57, 486);
            this.checkBox_Group.Name = "checkBox_Group";
            this.checkBox_Group.Size = new System.Drawing.Size(69, 17);
            this.checkBox_Group.TabIndex = 15;
            this.checkBox_Group.Text = "Group by";
            this.checkBox_Group.UseVisualStyleBackColor = true;
            this.checkBox_Group.CheckedChanged += new System.EventHandler(this.checkBox_Group_CheckedChanged);
            // 
            // listBox_SortBy
            // 
            this.listBox_SortBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.listBox_SortBy.FormattingEnabled = true;
            this.listBox_SortBy.ItemHeight = 16;
            this.listBox_SortBy.Location = new System.Drawing.Point(133, 429);
            this.listBox_SortBy.Name = "listBox_SortBy";
            this.listBox_SortBy.Size = new System.Drawing.Size(89, 20);
            this.listBox_SortBy.TabIndex = 14;
            this.listBox_SortBy.SelectedIndexChanged += new System.EventHandler(this.listBox_SortBy_SelectedIndexChanged);
            // 
            // checkBox_Sort
            // 
            this.checkBox_Sort.AutoSize = true;
            this.checkBox_Sort.Location = new System.Drawing.Point(57, 432);
            this.checkBox_Sort.Name = "checkBox_Sort";
            this.checkBox_Sort.Size = new System.Drawing.Size(59, 17);
            this.checkBox_Sort.TabIndex = 13;
            this.checkBox_Sort.Text = "Sort by";
            this.checkBox_Sort.UseVisualStyleBackColor = true;
            this.checkBox_Sort.CheckedChanged += new System.EventHandler(this.checkBox_Sort_CheckedChanged);
            // 
            // button_Sell
            // 
            this.button_Sell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Sell.Location = new System.Drawing.Point(42, 39);
            this.button_Sell.Name = "button_Sell";
            this.button_Sell.Size = new System.Drawing.Size(75, 34);
            this.button_Sell.TabIndex = 18;
            this.button_Sell.Text = "Sell";
            this.button_Sell.UseVisualStyleBackColor = true;
            this.button_Sell.Click += new System.EventHandler(this.button_Sell_Click);
            // 
            // label_Gold
            // 
            this.label_Gold.AutoSize = true;
            this.label_Gold.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label_Gold.Location = new System.Drawing.Point(142, 45);
            this.label_Gold.Name = "label_Gold";
            this.label_Gold.Size = new System.Drawing.Size(43, 20);
            this.label_Gold.TabIndex = 19;
            this.label_Gold.Text = "Gold";
            // 
            // checkBox_Filter
            // 
            this.checkBox_Filter.AutoSize = true;
            this.checkBox_Filter.Location = new System.Drawing.Point(250, 432);
            this.checkBox_Filter.Name = "checkBox_Filter";
            this.checkBox_Filter.Size = new System.Drawing.Size(60, 17);
            this.checkBox_Filter.TabIndex = 22;
            this.checkBox_Filter.Text = "Filtered";
            this.checkBox_Filter.UseVisualStyleBackColor = true;
            // 
            // listBox_FilterValue
            // 
            this.listBox_FilterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.listBox_FilterValue.FormattingEnabled = true;
            this.listBox_FilterValue.ItemHeight = 16;
            this.listBox_FilterValue.Location = new System.Drawing.Point(315, 455);
            this.listBox_FilterValue.Name = "listBox_FilterValue";
            this.listBox_FilterValue.Size = new System.Drawing.Size(89, 20);
            this.listBox_FilterValue.TabIndex = 21;
            // 
            // listBox_FilteredBy
            // 
            this.listBox_FilteredBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.listBox_FilteredBy.FormattingEnabled = true;
            this.listBox_FilteredBy.ItemHeight = 16;
            this.listBox_FilteredBy.Location = new System.Drawing.Point(315, 429);
            this.listBox_FilteredBy.Name = "listBox_FilteredBy";
            this.listBox_FilteredBy.Size = new System.Drawing.Size(89, 20);
            this.listBox_FilteredBy.TabIndex = 20;
            this.listBox_FilteredBy.SelectedIndexChanged += new System.EventHandler(this.listBox_FilteredBy_SelectedIndexChanged);
            // 
            // checkBox_SortedInverse
            // 
            this.checkBox_SortedInverse.AutoSize = true;
            this.checkBox_SortedInverse.Location = new System.Drawing.Point(57, 455);
            this.checkBox_SortedInverse.Name = "checkBox_SortedInverse";
            this.checkBox_SortedInverse.Size = new System.Drawing.Size(76, 17);
            this.checkBox_SortedInverse.TabIndex = 23;
            this.checkBox_SortedInverse.Text = "Ascending";
            this.checkBox_SortedInverse.UseVisualStyleBackColor = true;
            this.checkBox_SortedInverse.CheckedChanged += new System.EventHandler(this.checkBox_SortedInverse_CheckedChanged);
            // 
            // column_Price
            // 
            this.column_Price.Text = "Sell Price";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(484, 531);
            this.Controls.Add(this.checkBox_SortedInverse);
            this.Controls.Add(this.checkBox_Filter);
            this.Controls.Add(this.listBox_FilterValue);
            this.Controls.Add(this.listBox_FilteredBy);
            this.Controls.Add(this.label_Gold);
            this.Controls.Add(this.button_Sell);
            this.Controls.Add(this.listBox_GroupBy);
            this.Controls.Add(this.checkBox_Group);
            this.Controls.Add(this.listBox_SortBy);
            this.Controls.Add(this.checkBox_Sort);
            this.Controls.Add(this.listView_PlayerUnits);
            this.Controls.Add(this.button_Shop);
            this.MaximumSize = new System.Drawing.Size(500, 570);
            this.MinimumSize = new System.Drawing.Size(500, 570);
            this.Name = "MainForm";
            this.Text = "Menu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_Shop;
        private System.Windows.Forms.ListView listView_PlayerUnits;
        private System.Windows.Forms.ListBox listBox_GroupBy;
        private System.Windows.Forms.CheckBox checkBox_Group;
        private System.Windows.Forms.ListBox listBox_SortBy;
        private System.Windows.Forms.CheckBox checkBox_Sort;
        private System.Windows.Forms.ColumnHeader column_Name;
        private System.Windows.Forms.ColumnHeader column_Level;
        private System.Windows.Forms.Button button_Sell;
        private System.Windows.Forms.ColumnHeader column_Health;
        private System.Windows.Forms.ColumnHeader column_Damage;
        private System.Windows.Forms.ColumnHeader column_Defense;
        private System.Windows.Forms.Label label_Gold;
        private System.Windows.Forms.CheckBox checkBox_Filter;
        private System.Windows.Forms.ListBox listBox_FilterValue;
        private System.Windows.Forms.ListBox listBox_FilteredBy;
        private System.Windows.Forms.CheckBox checkBox_SortedInverse;
        private System.Windows.Forms.ColumnHeader column_Price;
    }
}