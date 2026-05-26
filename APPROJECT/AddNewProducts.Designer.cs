namespace APPROJECT
{
    partial class AddNewProducts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddNewProducts));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            label1 = new Label();
            tbProductCode = new TextBox();
            tbProductName = new TextBox();
            tbPrice = new TextBox();
            label2 = new Label();
            label3 = new Label();
            tbDescription = new Label();
            label4 = new Label();
            tbQuantity = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            comboBoxCategory = new ComboBox();
            comboBoxSubcategory = new ComboBox();
            btnAdd = new Button();
            dataGridView1 = new DataGridView();
            btnSave = new Button();
            tbdes = new TextBox();
            pictureBox1 = new PictureBox();
            btnAddPicture = new Button();
            pannelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            label1.Location = new Point(273, 122);
            label1.Name = "label1";
            label1.Size = new Size(198, 28);
            label1.TabIndex = 10;
            label1.Text = "Add New Products";
            // 
            // tbProductCode
            // 
            tbProductCode.Location = new Point(300, 188);
            tbProductCode.Name = "tbProductCode";
            tbProductCode.Size = new Size(276, 27);
            tbProductCode.TabIndex = 11;
            // 
            // tbProductName
            // 
            tbProductName.Location = new Point(301, 241);
            tbProductName.Name = "tbProductName";
            tbProductName.Size = new Size(276, 27);
            tbProductName.TabIndex = 12;
            // 
            // tbPrice
            // 
            tbPrice.Location = new Point(300, 337);
            tbPrice.Name = "tbPrice";
            tbPrice.Size = new Size(276, 27);
            tbPrice.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(149, 191);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 15;
            label2.Text = "Product Code";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(149, 244);
            label3.Name = "label3";
            label3.Size = new Size(108, 20);
            label3.TabIndex = 16;
            label3.Text = " Product Name";
            // 
            // tbDescription
            // 
            tbDescription.AutoSize = true;
            tbDescription.Location = new Point(151, 296);
            tbDescription.Name = "tbDescription";
            tbDescription.Size = new Size(85, 20);
            tbDescription.TabIndex = 17;
            tbDescription.Text = "Description";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(151, 344);
            label4.Name = "label4";
            label4.Size = new Size(45, 20);
            label4.TabIndex = 18;
            label4.Text = " Price";
            // 
            // tbQuantity
            // 
            tbQuantity.Location = new Point(301, 384);
            tbQuantity.Name = "tbQuantity";
            tbQuantity.Size = new Size(276, 27);
            tbQuantity.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(149, 387);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 20;
            label5.Text = "Quantity";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(149, 487);
            label6.Name = "label6";
            label6.Size = new Size(96, 20);
            label6.TabIndex = 21;
            label6.Text = " Subcategory";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(151, 440);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 22;
            label7.Text = "Category";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(300, 437);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(275, 28);
            comboBoxCategory.TabIndex = 23;
            // 
            // comboBoxSubcategory
            // 
            comboBoxSubcategory.FormattingEnabled = true;
            comboBoxSubcategory.Location = new Point(302, 484);
            comboBoxSubcategory.Name = "comboBoxSubcategory";
            comboBoxSubcategory.Size = new Size(275, 28);
            comboBoxSubcategory.TabIndex = 24;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(599, 462);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(172, 50);
            btnAdd.TabIndex = 25;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(18, 542);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(769, 379);
            dataGridView1.TabIndex = 26;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(319, 927);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 50);
            btnSave.TabIndex = 27;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // tbdes
            // 
            tbdes.Location = new Point(302, 293);
            tbdes.Name = "tbdes";
            tbdes.Size = new Size(276, 27);
            tbdes.TabIndex = 28;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(632, 156);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(156, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 29;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnAddPicture
            // 
            btnAddPicture.Location = new Point(641, 332);
            btnAddPicture.Name = "btnAddPicture";
            btnAddPicture.Size = new Size(130, 40);
            btnAddPicture.TabIndex = 30;
            btnAddPicture.Text = "ADD pic";
            btnAddPicture.UseVisualStyleBackColor = true;
            btnAddPicture.Click += btnAddPicture_Click;
            // 
            // AddNewProducts
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 989);
            Controls.Add(btnAddPicture);
            Controls.Add(pictureBox1);
            Controls.Add(tbdes);
            Controls.Add(btnSave);
            Controls.Add(dataGridView1);
            Controls.Add(btnAdd);
            Controls.Add(comboBoxSubcategory);
            Controls.Add(comboBoxCategory);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(tbQuantity);
            Controls.Add(label4);
            Controls.Add(tbDescription);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(tbPrice);
            Controls.Add(tbProductName);
            Controls.Add(tbProductCode);
            Controls.Add(label1);
            Controls.Add(pannelHeader);
            Name = "AddNewProducts";
            Text = "AddNewProducts";
            Load += AddNewProducts_Load;
            pannelHeader.ResumeLayout(false);
            pannelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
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
        private TextBox tbProductCode;
        private TextBox tbProductName;
        private TextBox tbPrice;
        private Label label2;
        private Label label3;
        private Label tbDescription;
        private Label label4;
        private TextBox tbQuantity;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox comboBoxCategory;
        private ComboBox comboBoxSubcategory;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private Button btnSave;
        private TextBox tbdes;
        private PictureBox pictureBox1;
        private Button btnAddPicture;
    }
}