namespace APPROJECT
{
    partial class ProductDetail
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
            components = new System.ComponentModel.Container();
            pictureBox1 = new PictureBox();
            lbProductName = new Label();
            lbProductCode = new Label();
            lbPrice = new Label();
            lbAvailable = new Label();
            btnAddToCart = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            lbDescription = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(22, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(336, 460);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lbProductName
            // 
            lbProductName.AutoSize = true;
            lbProductName.Location = new Point(376, 34);
            lbProductName.Name = "lbProductName";
            lbProductName.Size = new Size(104, 20);
            lbProductName.TabIndex = 1;
            lbProductName.Text = "Product Name";
            // 
            // lbProductCode
            // 
            lbProductCode.AutoSize = true;
            lbProductCode.Location = new Point(381, 103);
            lbProductCode.Name = "lbProductCode";
            lbProductCode.Size = new Size(99, 20);
            lbProductCode.TabIndex = 2;
            lbProductCode.Text = "Product Code";
            // 
            // lbPrice
            // 
            lbPrice.AutoSize = true;
            lbPrice.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbPrice.Location = new Point(376, 66);
            lbPrice.Name = "lbPrice";
            lbPrice.Size = new Size(52, 25);
            lbPrice.TabIndex = 3;
            lbPrice.Text = "Price";
            // 
            // lbAvailable
            // 
            lbAvailable.AutoSize = true;
            lbAvailable.Location = new Point(381, 138);
            lbAvailable.Name = "lbAvailable";
            lbAvailable.Size = new Size(71, 20);
            lbAvailable.TabIndex = 4;
            lbAvailable.Text = "Available";
            lbAvailable.Click += lbAvailable_Click;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(381, 196);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(113, 50);
            btnAddToCart.TabIndex = 5;
            btnAddToCart.Text = "ADD TO CART";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // lbDescription
            // 
            lbDescription.BackColor = SystemColors.Menu;
            lbDescription.BorderStyle = BorderStyle.None;
            lbDescription.Location = new Point(376, 300);
            lbDescription.Multiline = true;
            lbDescription.Name = "lbDescription";
            lbDescription.Size = new Size(182, 194);
            lbDescription.TabIndex = 8;
            lbDescription.TextChanged += lbDescription_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(376, 277);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 9;
            label1.Text = "Description";
            // 
            // ProductDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(lbDescription);
            Controls.Add(btnAddToCart);
            Controls.Add(lbAvailable);
            Controls.Add(lbPrice);
            Controls.Add(lbProductCode);
            Controls.Add(lbProductName);
            Controls.Add(pictureBox1);
            Name = "ProductDetail";
            Size = new Size(567, 524);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lbProductName;
        private Label lbProductCode;
        private Label lbPrice;
        private Label lbAvailable;
        private Button btnAddToCart;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox lbDescription;
        private Label label1;
    }
}
