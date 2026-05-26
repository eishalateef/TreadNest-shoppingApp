namespace APPROJECT
{
    partial class DeleteLocation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeleteLocation));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            label1 = new Label();
            label2 = new Label();
            rbId = new RadioButton();
            rbName = new RadioButton();
            rbAddress = new RadioButton();
            label3 = new Label();
            tbDelete = new TextBox();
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
            pannelHeader.Location = new Point(1, 1);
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
            label1.Location = new Point(287, 133);
            label1.Name = "label1";
            label1.Size = new Size(165, 28);
            label1.TabIndex = 8;
            label1.Text = "Delete Location";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label2.Location = new Point(176, 196);
            label2.Name = "label2";
            label2.Size = new Size(356, 18);
            label2.TabIndex = 9;
            label2.Text = "On what basis do we need to delete the location?";
            // 
            // rbId
            // 
            rbId.AutoSize = true;
            rbId.Location = new Point(136, 249);
            rbId.Name = "rbId";
            rbId.Size = new Size(43, 24);
            rbId.TabIndex = 10;
            rbId.TabStop = true;
            rbId.Text = "Id";
            rbId.UseVisualStyleBackColor = true;
            // 
            // rbName
            // 
            rbName.AutoSize = true;
            rbName.Location = new Point(323, 249);
            rbName.Name = "rbName";
            rbName.Size = new Size(70, 24);
            rbName.TabIndex = 11;
            rbName.TabStop = true;
            rbName.Text = "Name";
            rbName.UseVisualStyleBackColor = true;
            // 
            // rbAddress
            // 
            rbAddress.AutoSize = true;
            rbAddress.Location = new Point(500, 249);
            rbAddress.Name = "rbAddress";
            rbAddress.Size = new Size(83, 24);
            rbAddress.TabIndex = 12;
            rbAddress.TabStop = true;
            rbAddress.Text = "Address";
            rbAddress.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Black", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(340, 321);
            label3.Name = "label3";
            label3.Size = new Size(65, 24);
            label3.TabIndex = 13;
            label3.Text = "enter ";
            // 
            // tbDelete
            // 
            tbDelete.Location = new Point(250, 378);
            tbDelete.Name = "tbDelete";
            tbDelete.Size = new Size(250, 27);
            tbDelete.TabIndex = 14;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(326, 457);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // DeleteLocation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 533);
            Controls.Add(btnDelete);
            Controls.Add(tbDelete);
            Controls.Add(label3);
            Controls.Add(rbAddress);
            Controls.Add(rbName);
            Controls.Add(rbId);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pannelHeader);
            Name = "DeleteLocation";
            Text = "DeleteLocation";
            Load += DeleteLocation_Load;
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
        private Label label2;
        private RadioButton rbId;
        private RadioButton rbName;
        private RadioButton rbAddress;
        private Label label3;
        private TextBox tbDelete;
        private Button btnDelete;
    }
}