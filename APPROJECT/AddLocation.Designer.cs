namespace APPROJECT
{
    partial class AddLocation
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddLocation));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            label1 = new Label();
            label2 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            tbName = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            tbAddress = new TextBox();
            tbPhoneNo = new TextBox();
            tbEmail = new TextBox();
            tbLatitude = new TextBox();
            label7 = new Label();
            tbLongitude = new TextBox();
            btnAddLocation = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            tbClosing_Sunday = new TextBox();
            tbOpening_Sunday = new TextBox();
            tbClosing_Saturday = new TextBox();
            tbOpening_Saturday = new TextBox();
            tbClosing_Friday = new TextBox();
            tbOpening_Friday = new TextBox();
            tbClosing_Mon_Thu = new TextBox();
            label13 = new Label();
            label10 = new Label();
            label8 = new Label();
            label9 = new Label();
            label11 = new Label();
            label14 = new Label();
            tbOpening_Mon_Thu = new TextBox();
            label12 = new Label();
            label15 = new Label();
            btnAddTime = new Button();
            pannelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).BeginInit();
            tableLayoutPanel1.SuspendLayout();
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
            label1.Location = new Point(300, 121);
            label1.Name = "label1";
            label1.Size = new Size(154, 28);
            label1.TabIndex = 5;
            label1.Text = "ADD Location ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(120, 184);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 6;
            label2.Text = "Location Name";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // tbName
            // 
            tbName.Location = new Point(267, 184);
            tbName.Name = "tbName";
            tbName.Size = new Size(282, 27);
            tbName.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(120, 254);
            label3.Name = "label3";
            label3.Size = new Size(123, 20);
            label3.TabIndex = 9;
            label3.Text = "Location Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(120, 328);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 10;
            label4.Text = "Phone No";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(120, 396);
            label5.Name = "label5";
            label5.Size = new Size(46, 20);
            label5.TabIndex = 11;
            label5.Text = "Email";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(120, 464);
            label6.Name = "label6";
            label6.Size = new Size(124, 20);
            label6.TabIndex = 12;
            label6.Text = "Location Latitude";
            // 
            // tbAddress
            // 
            tbAddress.Location = new Point(267, 251);
            tbAddress.Name = "tbAddress";
            tbAddress.Size = new Size(282, 27);
            tbAddress.TabIndex = 13;
            // 
            // tbPhoneNo
            // 
            tbPhoneNo.Location = new Point(267, 328);
            tbPhoneNo.Name = "tbPhoneNo";
            tbPhoneNo.Size = new Size(282, 27);
            tbPhoneNo.TabIndex = 14;
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(267, 389);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(282, 27);
            tbEmail.TabIndex = 15;
            // 
            // tbLatitude
            // 
            tbLatitude.Location = new Point(267, 457);
            tbLatitude.Name = "tbLatitude";
            tbLatitude.Size = new Size(282, 27);
            tbLatitude.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(120, 524);
            label7.Name = "label7";
            label7.Size = new Size(137, 20);
            label7.TabIndex = 17;
            label7.Text = "Location Longitude";
            // 
            // tbLongitude
            // 
            tbLongitude.Location = new Point(267, 524);
            tbLongitude.Name = "tbLongitude";
            tbLongitude.Size = new Size(282, 27);
            tbLongitude.TabIndex = 18;
            tbLongitude.TextChanged += tbLongitude_TextChanged;
            // 
            // btnAddLocation
            // 
            btnAddLocation.Location = new Point(294, 566);
            btnAddLocation.Name = "btnAddLocation";
            btnAddLocation.Size = new Size(178, 38);
            btnAddLocation.TabIndex = 19;
            btnAddLocation.Text = "ADD Location";
            btnAddLocation.UseVisualStyleBackColor = true;
            btnAddLocation.Click += btnAddLocation_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = SystemColors.ActiveCaption;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 208F));
            tableLayoutPanel1.Controls.Add(tbClosing_Sunday, 2, 4);
            tableLayoutPanel1.Controls.Add(tbOpening_Sunday, 1, 4);
            tableLayoutPanel1.Controls.Add(tbClosing_Saturday, 2, 3);
            tableLayoutPanel1.Controls.Add(tbOpening_Saturday, 1, 3);
            tableLayoutPanel1.Controls.Add(tbClosing_Friday, 2, 2);
            tableLayoutPanel1.Controls.Add(tbOpening_Friday, 1, 2);
            tableLayoutPanel1.Controls.Add(tbClosing_Mon_Thu, 2, 1);
            tableLayoutPanel1.Controls.Add(label13, 0, 4);
            tableLayoutPanel1.Controls.Add(label10, 0, 3);
            tableLayoutPanel1.Controls.Add(label8, 0, 2);
            tableLayoutPanel1.Controls.Add(label9, 0, 1);
            tableLayoutPanel1.Controls.Add(label11, 2, 0);
            tableLayoutPanel1.Controls.Add(label14, 0, 0);
            tableLayoutPanel1.Controls.Add(tbOpening_Mon_Thu, 1, 1);
            tableLayoutPanel1.Controls.Add(label12, 1, 0);
            tableLayoutPanel1.Location = new Point(65, 649);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 60.550457F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 39.449543F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(629, 237);
            tableLayoutPanel1.TabIndex = 20;
            // 
            // tbClosing_Sunday
            // 
            tbClosing_Sunday.Location = new Point(423, 201);
            tbClosing_Sunday.Name = "tbClosing_Sunday";
            tbClosing_Sunday.Size = new Size(203, 27);
            tbClosing_Sunday.TabIndex = 20;
            // 
            // tbOpening_Sunday
            // 
            tbOpening_Sunday.Location = new Point(213, 201);
            tbOpening_Sunday.Name = "tbOpening_Sunday";
            tbOpening_Sunday.Size = new Size(204, 27);
            tbOpening_Sunday.TabIndex = 19;
            // 
            // tbClosing_Saturday
            // 
            tbClosing_Saturday.Location = new Point(423, 156);
            tbClosing_Saturday.Name = "tbClosing_Saturday";
            tbClosing_Saturday.Size = new Size(203, 27);
            tbClosing_Saturday.TabIndex = 18;
            // 
            // tbOpening_Saturday
            // 
            tbOpening_Saturday.Location = new Point(213, 156);
            tbOpening_Saturday.Name = "tbOpening_Saturday";
            tbOpening_Saturday.Size = new Size(204, 27);
            tbOpening_Saturday.TabIndex = 17;
            // 
            // tbClosing_Friday
            // 
            tbClosing_Friday.Location = new Point(423, 112);
            tbClosing_Friday.Name = "tbClosing_Friday";
            tbClosing_Friday.Size = new Size(203, 27);
            tbClosing_Friday.TabIndex = 16;
            // 
            // tbOpening_Friday
            // 
            tbOpening_Friday.Location = new Point(213, 112);
            tbOpening_Friday.Name = "tbOpening_Friday";
            tbOpening_Friday.Size = new Size(204, 27);
            tbOpening_Friday.TabIndex = 15;
            // 
            // tbClosing_Mon_Thu
            // 
            tbClosing_Mon_Thu.Location = new Point(423, 69);
            tbClosing_Mon_Thu.Name = "tbClosing_Mon_Thu";
            tbClosing_Mon_Thu.Size = new Size(203, 27);
            tbClosing_Mon_Thu.TabIndex = 14;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label13.Location = new Point(3, 198);
            label13.Name = "label13";
            label13.Size = new Size(68, 23);
            label13.TabIndex = 12;
            label13.Text = "Sunday";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.Location = new Point(3, 153);
            label10.Name = "label10";
            label10.Size = new Size(80, 23);
            label10.TabIndex = 9;
            label10.Text = "Saturday";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(3, 109);
            label8.Name = "label8";
            label8.Size = new Size(59, 23);
            label8.TabIndex = 6;
            label8.Text = "Friday";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label9.Location = new Point(3, 66);
            label9.Name = "label9";
            label9.Size = new Size(79, 23);
            label9.TabIndex = 3;
            label9.Text = "Mon-Thu";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label11.Location = new Point(423, 0);
            label11.Name = "label11";
            label11.Size = new Size(141, 23);
            label11.TabIndex = 2;
            label11.Text = "Closing Timming";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label14.Location = new Point(3, 0);
            label14.Name = "label14";
            label14.Size = new Size(113, 23);
            label14.TabIndex = 0;
            label14.Text = "Day Of Week";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tbOpening_Mon_Thu
            // 
            tbOpening_Mon_Thu.Location = new Point(213, 69);
            tbOpening_Mon_Thu.Name = "tbOpening_Mon_Thu";
            tbOpening_Mon_Thu.Size = new Size(204, 27);
            tbOpening_Mon_Thu.TabIndex = 13;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.Location = new Point(213, 0);
            label12.Name = "label12";
            label12.Size = new Size(151, 23);
            label12.TabIndex = 1;
            label12.Text = "Opening Timming";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(318, 607);
            label15.Name = "label15";
            label15.Size = new Size(112, 28);
            label15.TabIndex = 21;
            label15.Text = "ADD Time";
            // 
            // btnAddTime
            // 
            btnAddTime.Location = new Point(278, 892);
            btnAddTime.Name = "btnAddTime";
            btnAddTime.Size = new Size(162, 42);
            btnAddTime.TabIndex = 22;
            btnAddTime.Text = "ADD Time";
            btnAddTime.UseVisualStyleBackColor = true;
            btnAddTime.Click += btnAddTime_Click;
            // 
            // AddLocation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 1055);
            Controls.Add(btnAddTime);
            Controls.Add(label15);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(btnAddLocation);
            Controls.Add(tbLongitude);
            Controls.Add(label7);
            Controls.Add(tbLatitude);
            Controls.Add(tbEmail);
            Controls.Add(tbPhoneNo);
            Controls.Add(tbAddress);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(tbName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pannelHeader);
            Name = "AddLocation";
            Text = "AddLocation";
            Load += AddLocation_Load;
            pannelHeader.ResumeLayout(false);
            pannelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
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
        private ContextMenuStrip contextMenuStrip1;
        private TextBox tbName;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox tbAddress;
        private TextBox tbPhoneNo;
        private TextBox tbEmail;
        private TextBox tbLatitude;
        private Label label7;
        private TextBox tbLongitude;
        private Button btnAddLocation;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox tbClosing_Sunday;
        private TextBox tbOpening_Sunday;
        private TextBox tbClosing_Saturday;
        private TextBox tbOpening_Saturday;
        private TextBox tbClosing_Friday;
        private TextBox tbOpening_Friday;
        private TextBox tbClosing_Mon_Thu;
        private Label label13;
        private Label label10;
        private Label label8;
        private Label label9;
        private Label label11;
        private Label label12;
        private Label label14;
        private TextBox tbOpening_Mon_Thu;
        private Label label15;
        private Button btnAddTime;
    }
}