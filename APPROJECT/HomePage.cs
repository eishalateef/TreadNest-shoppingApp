using System.Data.SqlClient;
using System.Drawing;

namespace APPROJECT
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();

            this.Size = new Size(820, 1100);


            LoadProducts();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Draw a horizontal line
            // (x1, y1, x2, y2)
            g.DrawLine(Pens.Black, 0, 60, this.ClientSize.Width, 60); // (x1, y1, x2, y2)

            g.DrawLine(Pens.Black, 0, 100, this.ClientSize.Width, 100); // (x1, y1, x2, y2)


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


        private Image ConvertToImage(byte[] imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0) return null;
            using (var ms = new MemoryStream(imageBytes))
            {
                return Image.FromStream(ms);
            }
        }




        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Men");
            searchForm.ShowDialog();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Draw a horizontal line
            // (x1, y1, x2, y2)
            g.DrawLine(Pens.Black, 0, 3, this.ClientSize.Width, 3); // (x1, y1, x2, y2)

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
            TermsConditions tc = new TermsConditions();
            tc.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lbContactUS_Click(object sender, EventArgs e)
        {
            ContactUs cu = new ContactUs();
            cu.ShowDialog();
        }

        private void lbPrivacyPolicy_Click(object sender, EventArgs e)
        {
            PrivacyPolicy pp = new PrivacyPolicy();

            pp.ShowDialog();
        }

        private void lbAboutUS_Click(object sender, EventArgs e)
        {
            AboutUs au = new AboutUs();

            au.ShowDialog();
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

        private void pbUser_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.ShowDialog();
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            HomePage h = new HomePage();
            h.ShowDialog();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btNext_Click(object sender, EventArgs e)
        {
            LoadProducts();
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

        private void pbSearch_Click(object sender, EventArgs e)
        {
            Search s = new Search();
            s.ShowDialog();
        }

        private void lbWomen_Click(object sender, EventArgs e)
        {
          
        }

        private void lbAccessories_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Accessories");
            searchForm.ShowDialog();
        }

        private void lbWomen_Click_1(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Women");
            searchForm.ShowDialog();
        }
    }
}
