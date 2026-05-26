namespace APPROJECT
{
    partial class AddCategoriesSubcategories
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddCategoriesSubcategories));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            label1 = new Label();
            rbSubcategory = new RadioButton();
            rbCategory = new RadioButton();
            label2 = new Label();
            btnSelected = new Button();
            panelShowTB = new Panel();
            pannelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).BeginInit();
            SuspendLayout();
            // 
            // pannelHeader
            // 
            pannelHeader.Controls.Add(pbHome);
            pannelHeader.Controls.Add(lbAccessories);
            pannelHeader.Controls.Add(lbTreadNest);
            pannelHeader.Location = new Point(1, 2);
            pannelHeader.Name = "pannelHeader";
            pannelHeader.Size = new Size(801, 107);
            pannelHeader.TabIndex = 5;
            // 
            // pbHome
            // 
            pbHome.Image = (Image)resources.GetObject("pbHome.Image");
            pbHome.Location = new Point(730, 9);
            pbHome.Name = "pbHome";
            pbHome.Size = new Size(41, 30);
            pbHome.SizeMode = PictureBoxSizeMode.Zoom;
            pbHome.TabIndex = 7;
            pbHome.TabStop = false;
            pbHome.Click += pbHome_Click;
            // 
            // lbAccessories
            // 
            lbAccessories.AutoSize = true;
            lbAccessories.Location = new Point(299, 77);
            lbAccessories.Name = "lbAccessories";
            lbAccessories.Size = new Size(152, 20);
            lbAccessories.TabIndex = 5;
            lbAccessories.Text = "ADMIN DASHBOARD";
            // 
            // lbTreadNest
            // 
            lbTreadNest.AutoSize = true;
            lbTreadNest.Font = new Font("Pristina", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTreadNest.Location = new Point(293, 9);
            lbTreadNest.Name = "lbTreadNest";
            lbTreadNest.Size = new Size(158, 49);
            lbTreadNest.TabIndex = 0;
            lbTreadNest.Text = "TrendNest";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(241, 121);
            label1.Name = "label1";
            label1.Size = new Size(283, 56);
            label1.TabIndex = 7;
            label1.Text = "                 ADD\r\nCategories && Subcategories";
            // 
            // rbSubcategory
            // 
            rbSubcategory.AutoSize = true;
            rbSubcategory.Location = new Point(397, 262);
            rbSubcategory.Name = "rbSubcategory";
            rbSubcategory.Size = new Size(113, 24);
            rbSubcategory.TabIndex = 13;
            rbSubcategory.TabStop = true;
            rbSubcategory.Text = "Subcategory";
            rbSubcategory.UseVisualStyleBackColor = true;
            // 
            // rbCategory
            // 
            rbCategory.AutoSize = true;
            rbCategory.Location = new Point(256, 262);
            rbCategory.Name = "rbCategory";
            rbCategory.Size = new Size(90, 24);
            rbCategory.TabIndex = 12;
            rbCategory.TabStop = true;
            rbCategory.Text = "Category";
            rbCategory.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label2.Location = new Point(198, 226);
            label2.Name = "label2";
            label2.Size = new Size(368, 18);
            label2.TabIndex = 14;
            label2.Text = "Choose What You Need: Category or Subcategory?";
            // 
            // btnSelected
            // 
            btnSelected.Location = new Point(294, 315);
            btnSelected.Name = "btnSelected";
            btnSelected.Size = new Size(151, 29);
            btnSelected.TabIndex = 16;
            btnSelected.Text = "Selection Done";
            btnSelected.UseVisualStyleBackColor = true;
            btnSelected.Click += btnSelected_Click;
            // 
            // panelShowTB
            // 
            panelShowTB.Location = new Point(1, 350);
            panelShowTB.Name = "panelShowTB";
            panelShowTB.Size = new Size(801, 415);
            panelShowTB.TabIndex = 8;
            panelShowTB.Paint += panelShowTB_Paint;
            // 
            // AddCategoriesSubcategories
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 764);
            Controls.Add(panelShowTB);
            Controls.Add(btnSelected);
            Controls.Add(label2);
            Controls.Add(rbSubcategory);
            Controls.Add(rbCategory);
            Controls.Add(label1);
            Controls.Add(pannelHeader);
            Name = "AddCategoriesSubcategories";
            Text = "AddCategoriesSubcategories";
            Load += AddCategoriesSubcategories_Load;
            pannelHeader.ResumeLayout(false);
            pannelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pannelHeader;
        private PictureBox pbHome;
        private Label lbAccessories;
        private Label lbTreadNest;
        private Label label1;
        private RadioButton rbSubcategory;
        private RadioButton rbCategory;
        private Label label2;
        private Button btnSelected;
        private Panel panelShowTB;
    }
}