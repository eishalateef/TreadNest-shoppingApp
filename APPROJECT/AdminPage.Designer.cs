namespace APPROJECT
{
    partial class AdminPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminPage));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            btnStoreLocations = new Button();
            btnCategoriesSubcategories = new Button();
            btnOrders = new Button();
            btnProducts = new Button();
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
            pannelHeader.TabIndex = 3;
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
            // btnStoreLocations
            // 
            btnStoreLocations.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStoreLocations.Location = new Point(217, 166);
            btnStoreLocations.Name = "btnStoreLocations";
            btnStoreLocations.Size = new Size(343, 106);
            btnStoreLocations.TabIndex = 4;
            btnStoreLocations.Text = " Store Locations ";
            btnStoreLocations.UseVisualStyleBackColor = true;
            btnStoreLocations.Click += btnStoreLocations_Click;
            // 
            // btnCategoriesSubcategories
            // 
            btnCategoriesSubcategories.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCategoriesSubcategories.Location = new Point(217, 319);
            btnCategoriesSubcategories.Name = "btnCategoriesSubcategories";
            btnCategoriesSubcategories.Size = new Size(343, 106);
            btnCategoriesSubcategories.TabIndex = 5;
            btnCategoriesSubcategories.Text = "Categories && Subcategories";
            btnCategoriesSubcategories.UseVisualStyleBackColor = true;
            btnCategoriesSubcategories.Click += btnCategoriesSubcategories_Click;
            // 
            // btnOrders
            // 
            btnOrders.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOrders.Location = new Point(217, 486);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(343, 106);
            btnOrders.TabIndex = 6;
            btnOrders.Text = "Orders";
            btnOrders.UseVisualStyleBackColor = true;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnProducts
            // 
            btnProducts.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProducts.Location = new Point(217, 649);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(343, 106);
            btnProducts.TabIndex = 7;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = true;
            // 
            // AdminPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 767);
            Controls.Add(btnProducts);
            Controls.Add(btnOrders);
            Controls.Add(btnCategoriesSubcategories);
            Controls.Add(btnStoreLocations);
            Controls.Add(pannelHeader);
            Name = "AdminPage";
            Text = "AdminPage";
            Load += AdminPage_Load;
            pannelHeader.ResumeLayout(false);
            pannelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pannelHeader;
        private PictureBox pbHome;
        private Label lbAccessories;
        private Label lbTreadNest;
        private Button btnStoreLocations;
        private Button btnCategoriesSubcategories;
        private Button btnOrders;
        private Button btnProducts;
    }
}