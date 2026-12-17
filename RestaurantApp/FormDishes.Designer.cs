namespace RestaurantApp
{
    partial class FormDishes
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
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("Dish");
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("Price");
            this.lvDishes = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtDishName = new System.Windows.Forms.TextBox();
            this.btnAddDish = new System.Windows.Forms.Button();
            this.btnUpdateDish = new System.Windows.Forms.Button();
            this.btnDeleteDish = new System.Windows.Forms.Button();
            this.cbMenus = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbRestaurants = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lvDishes
            // 
            this.lvDishes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.lvDishes.FullRowSelect = true;
            this.lvDishes.GridLines = true;
            this.lvDishes.HideSelection = false;
            listViewItem1.UseItemStyleForSubItems = false;
            this.lvDishes.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2});
            this.lvDishes.Location = new System.Drawing.Point(13, 13);
            this.lvDishes.MultiSelect = false;
            this.lvDishes.Name = "lvDishes";
            this.lvDishes.Size = new System.Drawing.Size(363, 145);
            this.lvDishes.TabIndex = 0;
            this.lvDishes.UseCompatibleStateImageBehavior = false;
            this.lvDishes.View = System.Windows.Forms.View.Details;
            this.lvDishes.SelectedIndexChanged += new System.EventHandler(this.lvDishes_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Dish";
            this.columnHeader1.Width = 200;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Price";
            this.columnHeader2.Width = 80;
            // 
            // txtDishName
            // 
            this.txtDishName.Location = new System.Drawing.Point(143, 185);
            this.txtDishName.Name = "txtDishName";
            this.txtDishName.Size = new System.Drawing.Size(100, 22);
            this.txtDishName.TabIndex = 1;
            // 
            // btnAddDish
            // 
            this.btnAddDish.Location = new System.Drawing.Point(59, 252);
            this.btnAddDish.Name = "btnAddDish";
            this.btnAddDish.Size = new System.Drawing.Size(75, 23);
            this.btnAddDish.TabIndex = 3;
            this.btnAddDish.Text = "Add";
            this.btnAddDish.UseVisualStyleBackColor = true;
            this.btnAddDish.Click += new System.EventHandler(this.btnAddDish_Click);
            // 
            // btnUpdateDish
            // 
            this.btnUpdateDish.Location = new System.Drawing.Point(168, 262);
            this.btnUpdateDish.Name = "btnUpdateDish";
            this.btnUpdateDish.Size = new System.Drawing.Size(75, 23);
            this.btnUpdateDish.TabIndex = 4;
            this.btnUpdateDish.Text = "Update";
            this.btnUpdateDish.UseVisualStyleBackColor = true;
            this.btnUpdateDish.Click += new System.EventHandler(this.btnUpdateDish_Click);
            // 
            // btnDeleteDish
            // 
            this.btnDeleteDish.Location = new System.Drawing.Point(301, 252);
            this.btnDeleteDish.Name = "btnDeleteDish";
            this.btnDeleteDish.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteDish.TabIndex = 5;
            this.btnDeleteDish.Text = "Delete";
            this.btnDeleteDish.UseVisualStyleBackColor = true;
            this.btnDeleteDish.Click += new System.EventHandler(this.btnDeleteDish_Click);
            // 
            // cbMenus
            // 
            this.cbMenus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMenus.FormattingEnabled = true;
            this.cbMenus.Location = new System.Drawing.Point(568, 185);
            this.cbMenus.Name = "cbMenus";
            this.cbMenus.Size = new System.Drawing.Size(121, 24);
            this.cbMenus.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 191);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Nom du plat:";
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(339, 191);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(100, 22);
            this.txtPrice.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(279, 197);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Prix:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(511, 188);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Menu:";
            // 
            // cbRestaurants
            // 
            this.cbRestaurants.FormattingEnabled = true;
            this.cbRestaurants.Location = new System.Drawing.Point(143, 333);
            this.cbRestaurants.Name = "cbRestaurants";
            this.cbRestaurants.Size = new System.Drawing.Size(121, 24);
            this.cbRestaurants.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(31, 340);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 16);
            this.label4.TabIndex = 12;
            this.label4.Text = "Restaurant :";
            // 
            // FormDishes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbRestaurants);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbMenus);
            this.Controls.Add(this.btnDeleteDish);
            this.Controls.Add(this.btnUpdateDish);
            this.Controls.Add(this.btnAddDish);
            this.Controls.Add(this.txtDishName);
            this.Controls.Add(this.lvDishes);
            this.Name = "FormDishes";
            this.Text = "FormDishes";
            this.Load += new System.EventHandler(this.FormDishes_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvDishes;
        private System.Windows.Forms.TextBox txtDishName;
        private System.Windows.Forms.Button btnAddDish;
        private System.Windows.Forms.Button btnUpdateDish;
        private System.Windows.Forms.Button btnDeleteDish;
        private System.Windows.Forms.ComboBox cbMenus;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbRestaurants;
        private System.Windows.Forms.Label label4;
    }
}