namespace APPROJECT
{
    partial class CheckOrders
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckOrders));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            label1 = new Label();
            label2 = new Label();
            rbPending = new RadioButton();
            rbShipped = new RadioButton();
            rbDelivered = new RadioButton();
            rbCancelled = new RadioButton();
            btnShowOrders = new Button();
            dataGridViewCheckOrders = new DataGridView();
            pannelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCheckOrders).BeginInit();
            SuspendLayout();
            // 
            // pannelHeader
            // 
            pannelHeader.Controls.Add(pbHome);
            pannelHeader.Controls.Add(lbAccessories);
            pannelHeader.Controls.Add(lbTreadNest);
            pannelHeader.Location = new Point(0, 1);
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
            label1.Location = new Point(293, 128);
            label1.Name = "label1";
            label1.Size = new Size(149, 28);
            label1.TabIndex = 9;
            label1.Text = "Check Orders ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label2.Location = new Point(178, 180);
            label2.Name = "label2";
            label2.Size = new Size(353, 18);
            label2.TabIndex = 21;
            label2.Text = "Choose which type of Orders you want to check?";
            // 
            // rbPending
            // 
            rbPending.AutoSize = true;
            rbPending.Location = new Point(103, 223);
            rbPending.Name = "rbPending";
            rbPending.Size = new Size(83, 24);
            rbPending.TabIndex = 22;
            rbPending.TabStop = true;
            rbPending.Text = "Pending";
            rbPending.UseVisualStyleBackColor = true;
            // 
            // rbShipped
            // 
            rbShipped.AutoSize = true;
            rbShipped.Location = new Point(240, 223);
            rbShipped.Name = "rbShipped";
            rbShipped.Size = new Size(85, 24);
            rbShipped.TabIndex = 23;
            rbShipped.TabStop = true;
            rbShipped.Text = "Shipped";
            rbShipped.UseVisualStyleBackColor = true;
            // 
            // rbDelivered
            // 
            rbDelivered.AutoSize = true;
            rbDelivered.Location = new Point(381, 223);
            rbDelivered.Name = "rbDelivered";
            rbDelivered.Size = new Size(94, 24);
            rbDelivered.TabIndex = 24;
            rbDelivered.TabStop = true;
            rbDelivered.Text = "Delivered";
            rbDelivered.UseVisualStyleBackColor = true;
            // 
            // rbCancelled
            // 
            rbCancelled.AutoSize = true;
            rbCancelled.Location = new Point(514, 223);
            rbCancelled.Name = "rbCancelled";
            rbCancelled.Size = new Size(95, 24);
            rbCancelled.TabIndex = 25;
            rbCancelled.TabStop = true;
            rbCancelled.Text = "Cancelled";
            rbCancelled.UseVisualStyleBackColor = true;
            // 
            // btnShowOrders
            // 
            btnShowOrders.Location = new Point(293, 273);
            btnShowOrders.Name = "btnShowOrders";
            btnShowOrders.Size = new Size(143, 29);
            btnShowOrders.TabIndex = 26;
            btnShowOrders.Text = "Show Orders";
            btnShowOrders.UseVisualStyleBackColor = true;
            btnShowOrders.Click += btnShowOrders_Click;
            // 
            // dataGridViewCheckOrders
            // 
            dataGridViewCheckOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCheckOrders.Location = new Point(15, 327);
            dataGridViewCheckOrders.Name = "dataGridViewCheckOrders";
            dataGridViewCheckOrders.RowHeadersWidth = 51;
            dataGridViewCheckOrders.Size = new Size(764, 618);
            dataGridViewCheckOrders.TabIndex = 27;
            // 
            // CheckOrders
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 1038);
            Controls.Add(dataGridViewCheckOrders);
            Controls.Add(btnShowOrders);
            Controls.Add(rbCancelled);
            Controls.Add(rbDelivered);
            Controls.Add(rbShipped);
            Controls.Add(rbPending);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pannelHeader);
            Name = "CheckOrders";
            Text = "CheckOrders";
            pannelHeader.ResumeLayout(false);
            pannelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCheckOrders).EndInit();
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
        private RadioButton rbPending;
        private RadioButton rbShipped;
        private RadioButton rbDelivered;
        private RadioButton rbCancelled;
        private Button btnShowOrders;
        private DataGridView dataGridViewCheckOrders;
    }
}