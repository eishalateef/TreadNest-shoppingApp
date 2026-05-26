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
    public partial class Search : Form
    {
        public Search()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
            LoadProducts();

        }

        private void LoadProducts()
        {
            // Clear any existing cards
            flowLayoutPanel1.Controls.Clear();

            // Fetch product data from the database
            var products = FetchProductsFromDatabase();

            foreach (var product in products)
            {
                // Create a new ProductCard for each product
                var card = new ProductCard
                {
                    ProductName = product.ProductName,

                    ProductCode = product.ProductCode,
                    ProductPrice = $"{product.Price}",
                    ProductImage = ConvertToImage(product.ProductImage) // Convert binary to Image
                };

                // Add the card to the FlowLayoutPanel
                flowLayoutPanel1.Controls.Add(card);
            }


        }
        private void LoadSearch()
        {
            var products = new List<Product>();


            string searchText = tbSearch.Text?.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                products = FetchProductsFromDatabase();
            }
            else
            {
                products = SearchProducts(searchText);

            }


            // Clear any existing cards
            flowLayoutPanel1.Controls.Clear();


            // Fetch product data from the database


            foreach (var product in products)
            {
                // Create a new ProductCard for each product
                var card = new ProductCard
                {
                    ProductName = product.ProductName,

                    ProductCode = product.ProductCode,
                    ProductPrice = $"{product.Price}",
                    ProductImage = ConvertToImage(product.ProductImage) // Convert binary to Image
                };

                // Add the card to the FlowLayoutPanel
                flowLayoutPanel1.Controls.Add(card);
            }


        }




        private List<Product> FetchProductsFromDatabase()
        {
            var products = new List<Product>();
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true"; // Replace with your connection string
            string query = "SELECT TOP 6 ProductName,ProductCode, Price, ProductImage FROM Products ORDER BY NEWID()";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new Product
                        {
                            ProductName = reader["ProductName"].ToString(),
                            ProductCode = reader["ProductCode"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            ProductImage = reader["ProductImage"] as byte[]

                        };
                        products.Add(product);
                    }
                }
            }

            return products;
        }




        public void PerformSearch(string searchTerm)
        {

            tbSearch.Text = searchTerm; // Update the search box with the provided term
            LoadSearch(); // Trigger the search logic


        }



        private List<Product> SearchProducts(string searchTerm)
        {
            var products = new List<Product>();
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            // Query to fetch products based on CategoryName, SubcategoryName, or ProductName match
            string query = @"
        SELECT TOP 6 
            p.ProductName,
            p.ProductCode,
            p.Price,
            p.ProductImage
        FROM Products p
        INNER JOIN Categories c ON p.CategoryId = c.CategoryId
        INNER JOIN Subcategories s ON p.SubcategoryId = s.SubcategoryId
        WHERE 
            c.CategoryName LIKE @SearchTerm OR 
            s.SubcategoryName LIKE @SearchTerm OR 
            p.ProductName LIKE @SearchTerm
        ORDER BY NEWID()";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for search term
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var product = new Product
                            {
                                ProductName = reader["ProductName"].ToString(),
                                ProductCode = reader["ProductCode"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                ProductImage = reader["ProductImage"] as byte[]
                            };
                            products.Add(product);
                        }
                    }
                }
            }

            return products;
        }

        private Image ConvertToImage(byte[] imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0) return null;
            using (var ms = new MemoryStream(imageBytes))
            {
                return Image.FromStream(ms);
            }
        }

        private void Search_Load(object sender, EventArgs e)
        {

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

        private void pbHome_Click(object sender, EventArgs e)
        {

            HomePage h = new HomePage();
            h.ShowDialog();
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

        private void pbUser_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.ShowDialog();
        }

        private void pbSearch_Click(object sender, EventArgs e)
        {
            Search s = new Search();
            s.ShowDialog();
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


        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {


        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            LoadSearch();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {


            flowLayoutPanel1.Controls.Clear();

            // Fetch product data from the database
            var products = SearchProducts(tbSearch.Text);

            foreach (var product in products)
            {
                // Create a new ProductCard for each product
                var card = new ProductCard
                {
                    ProductName = product.ProductName,

                    ProductCode = product.ProductCode,
                    ProductPrice = $"{product.Price}",
                    ProductImage = ConvertToImage(product.ProductImage) // Convert binary to Image
                };

                // Add the card to the FlowLayoutPanel
                flowLayoutPanel1.Controls.Add(card);
            }

        }

        private void lbMen_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Men");
            searchForm.ShowDialog();
        }

        private void lbWomen_Click(object sender, EventArgs e)
        {

            Search searchForm = new Search();
            searchForm.PerformSearch("Women");
            searchForm.ShowDialog();
        }

        private void lbAccessories_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Accessories");
            searchForm.ShowDialog();
        }
    }
}
