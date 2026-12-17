namespace RestaurantApp
{
    partial class FormComposeDish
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
            this.cbDishes = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.clbIngredients = new System.Windows.Forms.CheckedListBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnAddIngredient = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cbDishes
            // 
            this.cbDishes.FormattingEnabled = true;
            this.cbDishes.Location = new System.Drawing.Point(186, 153);
            this.cbDishes.Name = "cbDishes";
            this.cbDishes.Size = new System.Drawing.Size(121, 24);
            this.cbDishes.TabIndex = 0;
            this.cbDishes.SelectedIndexChanged += new System.EventHandler(this.cbDishes_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 156);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Choisir un plat";
            // 
            // clbIngredients
            // 
            this.clbIngredients.FormattingEnabled = true;
            this.clbIngredients.Location = new System.Drawing.Point(186, 203);
            this.clbIngredients.Name = "clbIngredients";
            this.clbIngredients.Size = new System.Drawing.Size(316, 140);
            this.clbIngredients.TabIndex = 2;
            this.clbIngredients.SelectedIndexChanged += new System.EventHandler(this.clbIngredients_SelectedIndexChanged);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(521, 306);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Valider";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnAddIngredient
            // 
            this.btnAddIngredient.Location = new System.Drawing.Point(255, 361);
            this.btnAddIngredient.Name = "btnAddIngredient";
            this.btnAddIngredient.Size = new System.Drawing.Size(145, 35);
            this.btnAddIngredient.TabIndex = 4;
            this.btnAddIngredient.Text = "AddIngredient";
            this.btnAddIngredient.UseVisualStyleBackColor = true;
            this.btnAddIngredient.Click += new System.EventHandler(this.btnAddIngredient_Click);
            // 
            // FormComposeDish
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAddIngredient);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.clbIngredients);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbDishes);
            this.Name = "FormComposeDish";
            this.Text = "FormComposeDish";
            this.Load += new System.EventHandler(this.FormComposeDish_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbDishes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox clbIngredients;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnAddIngredient;
    }
}