namespace APPROJECT
{
    partial class CartProduct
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            lbProductName = new Label();
            lbPrice = new Label();
            lbQuantity = new Label();
            lbTotal = new Label();
            lbId = new Label();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(20, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(161, 160);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lbProductName
            // 
            lbProductName.AutoSize = true;
            lbProductName.Location = new Point(53, 191);
            lbProductName.Name = "lbProductName";
            lbProductName.Size = new Size(104, 20);
            lbProductName.TabIndex = 1;
            lbProductName.Text = "Product Name";
            // 
            // lbPrice
            // 
            lbPrice.AutoSize = true;
            lbPrice.Location = new Point(244, 96);
            lbPrice.Name = "lbPrice";
            lbPrice.Size = new Size(41, 20);
            lbPrice.TabIndex = 2;
            lbPrice.Text = "Price";
            // 
            // lbQuantity
            // 
            lbQuantity.AutoSize = true;
            lbQuantity.Location = new Point(389, 96);
            lbQuantity.Name = "lbQuantity";
            lbQuantity.Size = new Size(65, 20);
            lbQuantity.TabIndex = 3;
            lbQuantity.Text = "Quantity";
            // 
            // lbTotal
            // 
            lbTotal.AutoSize = true;
            lbTotal.Location = new Point(557, 96);
            lbTotal.Name = "lbTotal";
            lbTotal.Size = new Size(42, 20);
            lbTotal.TabIndex = 4;
            lbTotal.Text = "Total";
            // 
            // lbId
            // 
            lbId.AutoSize = true;
            lbId.Location = new Point(20, 18);
            lbId.Name = "lbId";
            lbId.Size = new Size(77, 20);
            lbId.TabIndex = 5;
            lbId.Text = "Product Id";
            lbId.Visible = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.delete;
            pictureBox2.Location = new Point(657, 82);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(36, 49);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // CartProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pictureBox2);
            Controls.Add(lbId);
            Controls.Add(lbTotal);
            Controls.Add(lbQuantity);
            Controls.Add(lbPrice);
            Controls.Add(lbProductName);
            Controls.Add(pictureBox1);
            Name = "CartProduct";
            Size = new Size(728, 222);
            Load += CartProduct_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lbProductName;
        private Label lbPrice;
        private Label lbQuantity;
        private Label lbTotal;
        private Label lbId;
        private PictureBox pictureBox2;
    }
}
