namespace APPROJECT
{
    partial class UpdateLocation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateLocation));
            pannelHeader = new Panel();
            pbHome = new PictureBox();
            lbAccessories = new Label();
            lbTreadNest = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            tbName = new TextBox();
            tbAddress = new TextBox();
            tbPhone = new TextBox();
            tbEmail = new TextBox();
            tbLatitude = new TextBox();
            tbLongitude = new TextBox();
            btnUpdate = new Button();
            rbAddress = new RadioButton();
            rbName = new RadioButton();
            rbId = new RadioButton();
            label8 = new Label();
            label9 = new Label();
            tbSelectValue = new TextBox();
            label10 = new Label();
            btnGetSelectedLocation = new Button();
            pannelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbHome).BeginInit();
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
            label1.Location = new Point(293, 131);
            label1.Name = "label1";
            label1.Size = new Size(174, 28);
            label1.TabIndex = 9;
            label1.Text = "Update Location";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 178);
            label2.Location = new Point(126, 489);
            label2.Name = "label2";
            label2.Size = new Size(53, 19);
            label2.TabIndex = 10;
            label2.Text = "Name";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 178);
            label3.Location = new Point(126, 557);
            label3.Name = "label3";
            label3.Size = new Size(74, 19);
            label3.TabIndex = 11;
            label3.Text = "Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 178);
            label4.Location = new Point(129, 690);
            label4.Name = "label4";
            label4.Size = new Size(56, 19);
            label4.TabIndex = 12;
            label4.Text = "Email ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 178);
            label5.Location = new Point(126, 761);
            label5.Name = "label5";
            label5.Size = new Size(78, 19);
            label5.TabIndex = 13;
            label5.Text = "Latitude ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 178);
            label6.Location = new Point(126, 819);
            label6.Name = "label6";
            label6.Size = new Size(88, 19);
            label6.TabIndex = 14;
            label6.Text = "Longitude";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 178);
            label7.Location = new Point(126, 618);
            label7.Name = "label7";
            label7.Size = new Size(59, 19);
            label7.TabIndex = 15;
            label7.Text = "Phone";
            // 
            // tbName
            // 
            tbName.Location = new Point(266, 481);
            tbName.Name = "tbName";
            tbName.Size = new Size(250, 27);
            tbName.TabIndex = 16;
            // 
            // tbAddress
            // 
            tbAddress.Location = new Point(266, 553);
            tbAddress.Name = "tbAddress";
            tbAddress.Size = new Size(250, 27);
            tbAddress.TabIndex = 17;
            // 
            // tbPhone
            // 
            tbPhone.Location = new Point(266, 618);
            tbPhone.Name = "tbPhone";
            tbPhone.Size = new Size(250, 27);
            tbPhone.TabIndex = 18;
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(266, 690);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(250, 27);
            tbEmail.TabIndex = 19;
            // 
            // tbLatitude
            // 
            tbLatitude.Location = new Point(266, 753);
            tbLatitude.Name = "tbLatitude";
            tbLatitude.Size = new Size(250, 27);
            tbLatitude.TabIndex = 20;
            // 
            // tbLongitude
            // 
            tbLongitude.Location = new Point(266, 815);
            tbLongitude.Name = "tbLongitude";
            tbLongitude.Size = new Size(250, 27);
            tbLongitude.TabIndex = 21;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(337, 885);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 22;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // rbAddress
            // 
            rbAddress.AutoSize = true;
            rbAddress.Location = new Point(514, 255);
            rbAddress.Name = "rbAddress";
            rbAddress.Size = new Size(83, 24);
            rbAddress.TabIndex = 26;
            rbAddress.TabStop = true;
            rbAddress.Text = "Address";
            rbAddress.UseVisualStyleBackColor = true;
            // 
            // rbName
            // 
            rbName.AutoSize = true;
            rbName.Location = new Point(337, 255);
            rbName.Name = "rbName";
            rbName.Size = new Size(70, 24);
            rbName.TabIndex = 25;
            rbName.TabStop = true;
            rbName.Text = "Name";
            rbName.UseVisualStyleBackColor = true;
            // 
            // rbId
            // 
            rbId.AutoSize = true;
            rbId.Location = new Point(150, 255);
            rbId.Name = "rbId";
            rbId.Size = new Size(43, 24);
            rbId.TabIndex = 24;
            rbId.TabStop = true;
            rbId.Text = "Id";
            rbId.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label8.Location = new Point(190, 202);
            label8.Name = "label8";
            label8.Size = new Size(360, 18);
            label8.TabIndex = 23;
            label8.Text = "On what basis do we need to update the location?";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial Black", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(318, 316);
            label9.Name = "label9";
            label9.Size = new Size(65, 24);
            label9.TabIndex = 27;
            label9.Text = "enter ";
            // 
            // tbSelectValue
            // 
            tbSelectValue.Location = new Point(217, 356);
            tbSelectValue.Name = "tbSelectValue";
            tbSelectValue.Size = new Size(250, 27);
            tbSelectValue.TabIndex = 28;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label10.Location = new Point(293, 421);
            label10.Name = "label10";
            label10.Size = new Size(151, 18);
            label10.TabIndex = 31;
            label10.Text = "Update the Location";
            // 
            // btnGetSelectedLocation
            // 
            btnGetSelectedLocation.Location = new Point(492, 356);
            btnGetSelectedLocation.Name = "btnGetSelectedLocation";
            btnGetSelectedLocation.Size = new Size(94, 29);
            btnGetSelectedLocation.TabIndex = 32;
            btnGetSelectedLocation.Text = "Enter";
            btnGetSelectedLocation.UseVisualStyleBackColor = true;
            btnGetSelectedLocation.Click += btnGetSelectedLocation_Click;
            // 
            // UpdateLocation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 937);
            Controls.Add(btnGetSelectedLocation);
            Controls.Add(label10);
            Controls.Add(tbSelectValue);
            Controls.Add(label9);
            Controls.Add(rbAddress);
            Controls.Add(rbName);
            Controls.Add(rbId);
            Controls.Add(label8);
            Controls.Add(btnUpdate);
            Controls.Add(tbLongitude);
            Controls.Add(tbLatitude);
            Controls.Add(tbEmail);
            Controls.Add(tbPhone);
            Controls.Add(tbAddress);
            Controls.Add(tbName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pannelHeader);
            Name = "UpdateLocation";
            Text = "UpdateLocation";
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
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox tbName;
        private TextBox tbAddress;
        private TextBox tbPhone;
        private TextBox tbEmail;
        private TextBox tbLatitude;
        private TextBox tbLongitude;
        private Button btnUpdate;
        private RadioButton rbAddress;
        private RadioButton rbName;
        private RadioButton rbId;
        private Label label8;
        private Label label9;
        private TextBox tbSelectValue;
        private Label label10;
        private Button btnGetSelectedLocation;
    }
}