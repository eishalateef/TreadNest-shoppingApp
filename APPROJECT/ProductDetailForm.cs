using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPROJECT
{
    public partial class ProductDetailForm : Form
    {

        private string ProductCode;

        public ProductDetailForm(string productCode)
        {
            InitializeComponent();
            ProductCode = productCode;
            this.Size = new Size(820, 1100);
            DisplayProductDetails();
        }







        public void DisplayProductDetails()
        {



            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true"; // Your connection string
            string query = "SELECT ProductCode, ProductName, Description, Price, ProductQuantity,ProductImage FROM Products WHERE ProductCode = @ProductCode"; // SQL query to get product by ProductCode

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductCode", ProductCode); // Use parameterized query to prevent SQL injection

                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Fetch product data

                            string productName = reader["ProductName"].ToString();
                            string description = reader["Description"].ToString();
                            decimal price = (decimal)reader["Price"];
                            int productQuantity = (int)reader["ProductQuantity"];
                            byte[] ProductImage = reader["ProductImage"] as byte[];
                            string ProductDescription = reader["Description"].ToString();

                            string available = "Available";
                            if (productQuantity == 0)
                            {
                                available = " NOT Available";
                            }
                            var card = new ProductDetail
                            {
                                ProductName = productName,
                                Description = ProductDescription,
                                Available = available,
                                ProductCode = ProductCode,
                                ProductPrice = $"PKR {price}",
                                ProductImage = ConvertToImage(ProductImage) // Convert binary to Image
                            };

                            card.Location = new Point(180, 170); // Set position on the form
                            this.Controls.Add(card);

                        }
                        else
                        {
                            MessageBox.Show("Product not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private Image ConvertToImage(byte[] imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0) return null;
            using (var ms = new MemoryStream(imageBytes))
            {
                return Image.FromStream(ms);
            }
        }



        private void ProductDetailForm_Load(object sender, EventArgs e)
        {

        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            HomePage h = new HomePage();
            h.ShowDialog();
        }

        private void pbUser_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.ShowDialog();
        }

        private void lbContactUS_Click(object sender, EventArgs e)
        {
            ContactUs cu = new ContactUs();
            cu.ShowDialog();
        }

        private void lbReturnExchangePolicy_Click(object sender, EventArgs e)
        {
            ReturnExchangePolicy rep = new ReturnExchangePolicy();
            rep.ShowDialog();
        }

        private void lbStoreLocator_Click(object sender, EventArgs e)
        {
            StoreLocator sl = new StoreLocator();
            sl.ShowDialog();
        }

        private void lbAboutUS_Click(object sender, EventArgs e)
        {

            AboutUs au = new AboutUs();

            au.ShowDialog();
        }

        private void lbPrivacyPolicy_Click(object sender, EventArgs e)
        {

            PrivacyPolicy pp = new PrivacyPolicy();

            pp.ShowDialog();
        }

        private void lbTermsConditions_Click(object sender, EventArgs e)
        {
            TermsConditions tc = new TermsConditions();
            tc.ShowDialog();
        }

        private void pbTrolley_Click(object sender, EventArgs e)
        {
            int loggedInUserId = UserSession.LoggedInUserId;
            if (loggedInUserId == 0)
            {
                MessageBox.Show("Please sign in to continue.", "Sign In Required", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            Cart c = new Cart();
            c.ShowDialog();
        }

        private void pannelHeader_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Draw a horizontal line
            // (x1, y1, x2, y2)
            g.DrawLine(Pens.Black, 0, 60, this.ClientSize.Width, 60); // (x1, y1, x2, y2)

            g.DrawLine(Pens.Black, 0, 100, this.ClientSize.Width, 100); // (x1, y1, x2, y2)


        }

        private void pannelFooter_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Draw a horizontal line
            // (x1, y1, x2, y2)
            g.DrawLine(Pens.Black, 0, 3, this.ClientSize.Width, 3); // (x1, y1, x2, y2)
        }

        private void pbSearch_Click(object sender, EventArgs e)
        {
            Search s = new Search();
            s.ShowDialog();
        }

        private void lbMen_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Men");
            searchForm.ShowDialog();
        }

        private void lbAccessories_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Accessories");
            searchForm.ShowDialog();
        }

        private void lbWomen_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Women");
            searchForm.ShowDialog();
        }
    }
}
