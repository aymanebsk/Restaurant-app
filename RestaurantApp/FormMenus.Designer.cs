namespace RestaurantApp
{
    partial class FormMenus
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
            this.lvMenus = new System.Windows.Forms.ListView();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.btnAddMenu = new System.Windows.Forms.Button();
            this.btnUpdateMenu = new System.Windows.Forms.Button();
            this.btnDeleteMenu = new System.Windows.Forms.Button();
            this.btnManageDishes = new System.Windows.Forms.Button();
            this.btnCompose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lvMenus
            // 
            this.lvMenus.HideSelection = false;
            this.lvMenus.Location = new System.Drawing.Point(47, 55);
            this.lvMenus.Name = "lvMenus";
            this.lvMenus.Size = new System.Drawing.Size(398, 119);
            this.lvMenus.TabIndex = 0;
            this.lvMenus.UseCompatibleStateImageBehavior = false;
            this.lvMenus.SelectedIndexChanged += new System.EventHandler(this.lvMenus_SelectedIndexChanged);
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(47, 227);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(100, 22);
            this.txtTitle.TabIndex = 1;
            // 
            // btnAddMenu
            // 
            this.btnAddMenu.Location = new System.Drawing.Point(193, 227);
            this.btnAddMenu.Name = "btnAddMenu";
            this.btnAddMenu.Size = new System.Drawing.Size(75, 23);
            this.btnAddMenu.TabIndex = 2;
            this.btnAddMenu.Text = "AddMenu";
            this.btnAddMenu.UseVisualStyleBackColor = true;
            this.btnAddMenu.Click += new System.EventHandler(this.btnAddMenu_Click);
            // 
            // btnUpdateMenu
            // 
            this.btnUpdateMenu.Location = new System.Drawing.Point(312, 226);
            this.btnUpdateMenu.Name = "btnUpdateMenu";
            this.btnUpdateMenu.Size = new System.Drawing.Size(75, 23);
            this.btnUpdateMenu.TabIndex = 3;
            this.btnUpdateMenu.Text = "UpdateMenu";
            this.btnUpdateMenu.UseVisualStyleBackColor = true;
            this.btnUpdateMenu.Click += new System.EventHandler(this.btnUpdateMenu_Click);
            // 
            // btnDeleteMenu
            // 
            this.btnDeleteMenu.Location = new System.Drawing.Point(542, 226);
            this.btnDeleteMenu.Name = "btnDeleteMenu";
            this.btnDeleteMenu.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteMenu.TabIndex = 4;
            this.btnDeleteMenu.Text = "DeleteMenu";
            this.btnDeleteMenu.UseVisualStyleBackColor = true;
            this.btnDeleteMenu.Click += new System.EventHandler(this.btnDeleteMenu_Click);
            // 
            // btnManageDishes
            // 
            this.btnManageDishes.Location = new System.Drawing.Point(114, 297);
            this.btnManageDishes.Name = "btnManageDishes";
            this.btnManageDishes.Size = new System.Drawing.Size(140, 33);
            this.btnManageDishes.TabIndex = 5;
            this.btnManageDishes.Text = "ManageDishes";
            this.btnManageDishes.UseVisualStyleBackColor = true;
            this.btnManageDishes.Click += new System.EventHandler(this.btnManageDishes_Click);
            // 
            // btnCompose
            // 
            this.btnCompose.Location = new System.Drawing.Point(312, 297);
            this.btnCompose.Name = "btnCompose";
            this.btnCompose.Size = new System.Drawing.Size(170, 33);
            this.btnCompose.TabIndex = 6;
            this.btnCompose.Text = "Compos";
            this.btnCompose.UseVisualStyleBackColor = true;
            this.btnCompose.Click += new System.EventHandler(this.btnCompose_Click);
            // 
            // FormMenus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCompose);
            this.Controls.Add(this.btnManageDishes);
            this.Controls.Add(this.btnDeleteMenu);
            this.Controls.Add(this.btnUpdateMenu);
            this.Controls.Add(this.btnAddMenu);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lvMenus);
            this.Name = "FormMenus";
            this.Text = "FormMenus";
            this.Load += new System.EventHandler(this.FormMenus_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvMenus;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Button btnAddMenu;
        private System.Windows.Forms.Button btnUpdateMenu;
        private System.Windows.Forms.Button btnDeleteMenu;
        private System.Windows.Forms.Button btnManageDishes;
        private System.Windows.Forms.Button btnCompose;
    }
}