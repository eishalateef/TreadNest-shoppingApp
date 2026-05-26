namespace APPROJECT
{
    partial class CheckOrderDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckOrderDetail));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            label1 = new Label();
            tbOrderId = new TextBox();
            label2 = new Label();
            btnShowDetail = new Button();
            panelOrderDetails = new Panel();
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
            label1.Location = new Point(317, 123);
            label1.Name = "label1";
            label1.Size = new Size(138, 28);
            label1.TabIndex = 9;
            label1.Text = "Order Detail ";
            // 
            // tbOrderId
            // 
            tbOrderId.Location = new Point(317, 189);
            tbOrderId.Name = "tbOrderId";
            tbOrderId.Size = new Size(151, 27);
            tbOrderId.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(192, 192);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 11;
            label2.Text = "Order Id";
            // 
            // btnShowDetail
            // 
            btnShowDetail.Location = new Point(513, 189);
            btnShowDetail.Name = "btnShowDetail";
            btnShowDetail.Size = new Size(94, 29);
            btnShowDetail.TabIndex = 12;
            btnShowDetail.Text = "ShowDetail";
            btnShowDetail.UseVisualStyleBackColor = true;
            btnShowDetail.Click += btnShowDetail_Click;
            // 
            // panelOrderDetails
            // 
            panelOrderDetails.Location = new Point(3, 264);
            panelOrderDetails.Name = "panelOrderDetails";
            panelOrderDetails.Size = new Size(798, 479);
            panelOrderDetails.TabIndex = 13;
            // 
            // CheckOrderDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 756);
            Controls.Add(panelOrderDetails);
            Controls.Add(btnShowDetail);
            Controls.Add(label2);
            Controls.Add(tbOrderId);
            Controls.Add(label1);
            Controls.Add(pannelHeader);
            Name = "CheckOrderDetail";
            Text = "CheckOrderDetail";
            Load += CheckOrderDetail_Load;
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
        private TextBox tbOrderId;
        private Label label2;
        private Button btnShowDetail;
        private Panel panelOrderDetails;
    }
}