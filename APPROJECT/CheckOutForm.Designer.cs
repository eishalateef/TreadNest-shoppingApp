namespace APPROJECT
{
    partial class CheckOutForm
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
            lbTreadNest = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            comboBoxCities = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            tbAddress = new TextBox();
            btnOrder = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lbTreadNest
            // 
            lbTreadNest.AutoSize = true;
            lbTreadNest.Font = new Font("Pristina", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTreadNest.Location = new Point(294, 9);
            lbTreadNest.Name = "lbTreadNest";
            lbTreadNest.Size = new Size(158, 49);
            lbTreadNest.TabIndex = 1;
            lbTreadNest.Text = "TrendNest";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.bag;
            pictureBox1.Location = new Point(722, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(43, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(143, 98);
            label1.Name = "label1";
            label1.Size = new Size(83, 25);
            label1.TabIndex = 3;
            label1.Text = "Delivery";
            // 
            // comboBoxCities
            // 
            comboBoxCities.FormattingEnabled = true;
            comboBoxCities.Location = new Point(143, 184);
            comboBoxCities.Name = "comboBoxCities";
            comboBoxCities.Size = new Size(330, 28);
            comboBoxCities.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(143, 151);
            label2.Name = "label2";
            label2.Size = new Size(92, 20);
            label2.TabIndex = 5;
            label2.Text = "Enter an City";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(143, 238);
            label3.Name = "label3";
            label3.Size = new Size(120, 20);
            label3.TabIndex = 6;
            label3.Text = "Enter an Address";
            // 
            // tbAddress
            // 
            tbAddress.Location = new Point(143, 280);
            tbAddress.Name = "tbAddress";
            tbAddress.Size = new Size(330, 27);
            tbAddress.TabIndex = 7;
            tbAddress.Text = "Address";
            // 
            // btnOrder
            // 
            btnOrder.Location = new Point(143, 347);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(336, 57);
            btnOrder.TabIndex = 8;
            btnOrder.Text = "Complete Order";
            btnOrder.UseVisualStyleBackColor = true;
            btnOrder.Click += btnOrder_Click;
            // 
            // CheckOutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 466);
            Controls.Add(btnOrder);
            Controls.Add(tbAddress);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(comboBoxCities);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(lbTreadNest);
            Name = "CheckOutForm";
            Text = "CheckOutForm";
            Load += CheckOutForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTreadNest;
        private PictureBox pictureBox1;
        private Label label1;
        private ComboBox comboBoxCities;
        private Label label2;
        private Label label3;
        private TextBox tbAddress;
        private Button btnOrder;
    }
}