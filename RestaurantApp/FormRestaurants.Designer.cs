namespace RestaurantApp
{
    partial class FormRestaurants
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lvRestaurants = new System.Windows.Forms.ListView();
            this.Restaurant = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnManageMenus = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(285, 77);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 22);
            this.txtName.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(285, 151);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Ajouter";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lvRestaurants
            // 
            this.lvRestaurants.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Restaurant});
            this.lvRestaurants.FullRowSelect = true;
            this.lvRestaurants.GridLines = true;
            this.lvRestaurants.HideSelection = false;
            this.lvRestaurants.Location = new System.Drawing.Point(12, 42);
            this.lvRestaurants.Name = "lvRestaurants";
            this.lvRestaurants.Size = new System.Drawing.Size(267, 166);
            this.lvRestaurants.TabIndex = 2;
            this.lvRestaurants.UseCompatibleStateImageBehavior = false;
            this.lvRestaurants.View = System.Windows.Forms.View.Details;
            this.lvRestaurants.SelectedIndexChanged += new System.EventHandler(this.lvRestaurants_SelectedIndexChanged);
            // 
            // Restaurant
            // 
            this.Restaurant.Text = "Restaurant";
            this.Restaurant.Width = 200;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(285, 200);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(285, 229);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnManageMenus
            // 
            this.btnManageMenus.Location = new System.Drawing.Point(445, 150);
            this.btnManageMenus.Name = "btnManageMenus";
            this.btnManageMenus.Size = new System.Drawing.Size(162, 38);
            this.btnManageMenus.TabIndex = 5;
            this.btnManageMenus.Text = "ManageMenus";
            this.btnManageMenus.UseVisualStyleBackColor = true;
            this.btnManageMenus.Click += new System.EventHandler(this.btnManageMenus_Click);
            // 
            // FormRestaurants
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnManageMenus);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.lvRestaurants);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtName);
            this.Name = "FormRestaurants";
            this.Text = "FormRestaurants";
            this.Load += new System.EventHandler(this.FormRestaurants_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ListView lvRestaurants;
        private System.Windows.Forms.ColumnHeader Restaurant;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnManageMenus;
    }
}