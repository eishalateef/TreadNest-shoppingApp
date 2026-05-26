using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace APPROJECT
{
    public partial class CartProduct : UserControl
    {

        public CartProduct()
        {
            InitializeComponent();
        }

        // Properties
        public int ProductId
        {
            get => int.TryParse(lbId.Text, out var value) ? value : 0;
            set => lbId.Text = value.ToString();
        }

        public string ProductName
        {
            get => lbProductName.Text;
            set => lbProductName.Text = value;
        }

        public int ProductQuantity
        {
            get => int.TryParse(lbQuantity.Text, out var value) ? value : 0;
            set => lbQuantity.Text = value.ToString();
        }

        public decimal ProductPrice
        {
            get => decimal.TryParse(lbPrice.Text, out var value) ? value : 0m;
            set => lbPrice.Text = "PKR " + value.ToString(); // Format as currency
        }

        public decimal ProductTotal
        {
            get => decimal.TryParse(lbTotal.Text, out var value) ? value : 0m;
            set => lbTotal.Text = "PKR " + value.ToString(); // Format as currency
        }

        public Image ProductImage
        {
            get => pictureBox1.Image;
            set => pictureBox1.Image = value;
        }

        private void CartProduct_Load(object sender, EventArgs e)
        {
            // Optional: Add any initialization logic here
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            

            Cart.DeleteCartProduct(this, ProductId);
        }
    }
}