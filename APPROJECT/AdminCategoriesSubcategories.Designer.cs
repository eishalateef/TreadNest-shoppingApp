namespace APPROJECT
{
    partial class AdminCategoriesSubcategories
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminCategoriesSubcategories));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            label1 = new Label();
            btnAdd = new Button();
            btnDelete = new Button();
            pannelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).BeginInit();
            SuspendLayout();
            // 
            // pannelHeader
            // 
            pannelHeader.Controls.Add(pbHome);
            pannelHeader.Controls.Add(lbAccessories);
            pannelHeader.Controls.Add(lbTreadNest);
            pannelHeader.Location = new Point(0, 0);
            pannelHeader.Name = "pannelHeader";
            pannelHeader.Size = new Size(801, 107);
            pannelHeader.TabIndex = 4;
            pannelHeader.Paint += pannelHeader_Paint;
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
            label1.Location = new Point(244, 141);
            label1.Name = "label1";
            label1.Size = new Size(283, 28);
            label1.TabIndex = 6;
            label1.Text = "Categories && Subcategories";
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(210, 251);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(343, 106);
            btnAdd.TabIndex = 8;
            btnAdd.Text = " Add\r\n Categories && Subcategories";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(210, 418);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(343, 106);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete\r\n Categories && Subcategories";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // AdminCategoriesSubcategories
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 765);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(label1);
            Controls.Add(pannelHeader);
            Name = "AdminCategoriesSubcategories";
            Text = "AdminCategoriesSubcategories";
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
        private Button btnAdd;
        private Button btnDelete;
    }
}