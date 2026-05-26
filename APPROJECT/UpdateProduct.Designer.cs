namespace APPROJECT
{
    partial class UpdateProduct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateProduct));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            label1 = new Label();
            btnBrowseImage = new Button();
            pictureBox1 = new PictureBox();
            tbdes = new TextBox();
            btnUpdate = new Button();
            comboBoxSubcategory = new ComboBox();
            comboBoxCategory = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            tbQuantity = new TextBox();
            label4 = new Label();
            tbDescription = new Label();
            label3 = new Label();
            tbPrice = new TextBox();
            tbProductName = new TextBox();
            label8 = new Label();
            tbProductCode = new TextBox();
            btnSearch = new Button();
            pannelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pannelHeader
            // 
            pannelHeader.Controls.Add(pbHome);
            pannelHeader.Controls.Add(lbAccessories);
            pannelHeader.Controls.Add(lbTreadNest);
            pannelHeader.Location = new Point(0, 2);
            pannelHeader.Name = "pannelHeader";
            pannelHeader.Size = new Size(801, 107);
            pannelHeader.TabIndex = 6;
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
            label1.Location = new Point(293, 112);
            label1.Name = "label1";
            label1.Size = new Size(178, 28);
            label1.TabIndex = 11;
            label1.Text = "Update Products";
            // 
            // btnBrowseImage
            // 
            btnBrowseImage.Location = new Point(576, 517);
            btnBrowseImage.Name = "btnBrowseImage";
            btnBrowseImage.Size = new Size(130, 40);
            btnBrowseImage.TabIndex = 47;
            btnBrowseImage.Text = "ADD pic";
            btnBrowseImage.UseVisualStyleBackColor = true;
            btnBrowseImage.Click += btnBrowseImage_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(563, 341);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(156, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 46;
            pictureBox1.TabStop = false;
            // 
            // tbdes
            // 
            tbdes.Location = new Point(241, 393);
            tbdes.Name = "tbdes";
            tbdes.Size = new Size(276, 27);
            tbdes.TabIndex = 45;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(534, 647);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(172, 50);
            btnUpdate.TabIndex = 44;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // comboBoxSubcategory
            // 
            comboBoxSubcategory.FormattingEnabled = true;
            comboBoxSubcategory.Location = new Point(241, 584);
            comboBoxSubcategory.Name = "comboBoxSubcategory";
            comboBoxSubcategory.Size = new Size(275, 28);
            comboBoxSubcategory.TabIndex = 43;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(239, 537);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(275, 28);
            comboBoxCategory.TabIndex = 42;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(90, 540);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 41;
            label7.Text = "Category";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(88, 587);
            label6.Name = "label6";
            label6.Size = new Size(96, 20);
            label6.TabIndex = 40;
            label6.Text = " Subcategory";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(88, 487);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 39;
            label5.Text = "Quantity";
            // 
            // tbQuantity
            // 
            tbQuantity.Location = new Point(240, 484);
            tbQuantity.Name = "tbQuantity";
            tbQuantity.Size = new Size(276, 27);
            tbQuantity.TabIndex = 38;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(90, 444);
            label4.Name = "label4";
            label4.Size = new Size(45, 20);
            label4.TabIndex = 37;
            label4.Text = " Price";
            // 
            // tbDescription
            // 
            tbDescription.AutoSize = true;
            tbDescription.Location = new Point(90, 396);
            tbDescription.Name = "tbDescription";
            tbDescription.Size = new Size(85, 20);
            tbDescription.TabIndex = 36;
            tbDescription.Text = "Description";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(88, 344);
            label3.Name = "label3";
            label3.Size = new Size(108, 20);
            label3.TabIndex = 35;
            label3.Text = " Product Name";
            // 
            // tbPrice
            // 
            tbPrice.Location = new Point(239, 437);
            tbPrice.Name = "tbPrice";
            tbPrice.Size = new Size(276, 27);
            tbPrice.TabIndex = 33;
            // 
            // tbProductName
            // 
            tbProductName.Location = new Point(240, 341);
            tbProductName.Name = "tbProductName";
            tbProductName.Size = new Size(276, 27);
            tbProductName.TabIndex = 32;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(148, 189);
            label8.Name = "label8";
            label8.Size = new Size(99, 20);
            label8.TabIndex = 49;
            label8.Text = "Product Code";
            // 
            // tbProductCode
            // 
            tbProductCode.Location = new Point(299, 186);
            tbProductCode.Name = "tbProductCode";
            tbProductCode.Size = new Size(276, 27);
            tbProductCode.TabIndex = 48;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(599, 174);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(172, 50);
            btnSearch.TabIndex = 50;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // UpdateProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 742);
            Controls.Add(btnSearch);
            Controls.Add(label8);
            Controls.Add(tbProductCode);
            Controls.Add(btnBrowseImage);
            Controls.Add(pictureBox1);
            Controls.Add(tbdes);
            Controls.Add(btnUpdate);
            Controls.Add(comboBoxSubcategory);
            Controls.Add(comboBoxCategory);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(tbQuantity);
            Controls.Add(label4);
            Controls.Add(tbDescription);
            Controls.Add(label3);
            Controls.Add(tbPrice);
            Controls.Add(tbProductName);
            Controls.Add(label1);
            Controls.Add(pannelHeader);
            Name = "UpdateProduct";
            Text = "UpdateProduct";
            Load += UpdateProduct_Load;
            pannelHeader.ResumeLayout(false);
            pannelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pannelHeader;
        private PictureBox pbHome;
        private Label lbAccessories;
        private Label lbTreadNest;
        private Label label1;
        private Button btnBrowseImage;
        private PictureBox pictureBox1;
        private TextBox tbdes;
        private Button btnUpdate;
        private ComboBox comboBoxSubcategory;
        private ComboBox comboBoxCategory;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox tbQuantity;
        private Label label4;
        private Label tbDescription;
        private Label label3;
        private TextBox tbPrice;
        private TextBox tbProductName;
        private Label label8;
        private TextBox tbProductCode;
        private Button btnSearch;
    }
}