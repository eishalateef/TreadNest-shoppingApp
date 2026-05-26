using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPROJECT
{
    public partial class ProductCard : UserControl
    {
        public ProductCard()
        {
            InitializeComponent();

        }

        private void ProductCard_Load(object sender, EventArgs e)
        {

        }



        private void ProductCard_MouseClick(object sender, MouseEventArgs e)
        {
            string ProductCode = this.lbProductCode.Text.Trim();


            var productDetailForm = new ProductDetailForm(ProductCode);
            productDetailForm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string ProductCode = this.lbProductCode.Text.Trim();

         
            var productDetailForm = new ProductDetailForm(ProductCode);
            productDetailForm.ShowDialog();  
        }





        // Property for the Product Name
        public string ProductName
        {
            get => lbProductName.Text;
            set => lbProductName.Text = value;
        }

        public string ProductCode
        {
            get => lbProductCode.Text;
            set => lbProductCode.Text = value;
        }
        // Property for the Product Price
        public string ProductPrice
        {
            get => lbPrice.Text;
            set => lbPrice.Text = "PKR " + value.ToString();
        }

        // Property for the Product Image
        public Image ProductImage
        {
            get => pictureBox1.Image;
            set => pictureBox1.Image = value;
        }



    }
}
