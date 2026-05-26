using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class Cart : Form
    {

        public Cart()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
            LoadCartProducts();

            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Width = 780;

        }


        private void LoadCartProducts()
        {

            try
            {
                // Clear the FlowLayoutPanel to avoid duplicate controls
                flowLayoutPanel1.Controls.Clear();

                // Fetch products
                var cartProducts = DisplayCartProduct();

                if (cartProducts == null || !cartProducts.Any())
                {
                    MessageBox.Show("No products found in the cart.");
                    return;
                }

                decimal grandTotal = 0;

                foreach (var product in cartProducts)
                {
                    decimal Producttotal = product.Price * product.ProductQuantity;
                    // Create a new CartProduct control for each product
                    var cartProductControl = new CartProduct
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        ProductQuantity = product.ProductQuantity,
                        ProductPrice = product.Price,
                        ProductTotal = Producttotal,
                        ProductImage = ConvertToImage(product.ProductImage),
                    };

                    // Add the control to the FlowLayoutPanel
                    flowLayoutPanel1.Controls.Add(cartProductControl);

                    // Calculate the total
                    grandTotal += Producttotal;
                }


                // Update the grand total label
                GrandTotal.Text = $"Subtotal: PKR {grandTotal.ToString("0.00")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading the cart: {ex.Message}");
            }
        }

        public static void DeleteCartProduct(CartProduct cartProductControl, int productId)
        {
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            // Query to get the current quantity of the product
            string quantityQuery = "SELECT Quantity FROM Carts WHERE ProductId = @ProductId AND UserId = @UserId";
            string deleteQuery = "DELETE FROM Carts WHERE ProductId = @ProductId AND UserId = @UserId";
            string updateQuantityQuery = "UPDATE Carts SET Quantity = Quantity - 1 WHERE ProductId = @ProductId AND UserId = @UserId";

            //     MessageBox.Show($"UserId: {UserSession.LoggedInUserId}, ProductId: {productId}");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(quantityQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductId", productId);
                        cmd.Parameters.AddWithValue("@UserId", UserSession.LoggedInUserId);

                        object result = cmd.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int quantity))
                        {
                            if (quantity > 1)
                            {
                                // Reduce the quantity by 1
                                using (SqlCommand updateCmd = new SqlCommand(updateQuantityQuery, conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@ProductId", productId);
                                    updateCmd.Parameters.AddWithValue("@UserId", UserSession.LoggedInUserId);

                                    int rowsAffected = updateCmd.ExecuteNonQuery();
                                    if (rowsAffected > 0)
                                    {
                                        MessageBox.Show("Product quantity reduced by 1.");
                                    }
                                    else
                                    {
                                        MessageBox.Show("Failed to update product quantity. Please try again.");
                                    }
                                }
                            }
                            else
                            {
                                // Delete the product
                                using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                                {
                                    deleteCmd.Parameters.AddWithValue("@ProductId", productId);
                                    deleteCmd.Parameters.AddWithValue("@UserId", UserSession.LoggedInUserId);

                                    int rowsAffected = deleteCmd.ExecuteNonQuery();
                                    if (rowsAffected > 0)
                                    {
                                        MessageBox.Show("Product deleted successfully.");

                                        // Remove the CartProduct control from the parent FlowLayoutPanel
                                        if (cartProductControl.Parent is FlowLayoutPanel parentPanel)
                                        {
                                            parentPanel.Controls.Remove(cartProductControl);
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("Failed to delete the product. Please try again.");
                                    }
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Product not found in the cart.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while updating the cart: {ex.Message}");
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

        private List<ProductCart> DisplayCartProduct()
        {
            List<ProductCart> products = new List<ProductCart>();

            int loggedInUserId = UserSession.LoggedInUserId;
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";
            string query = @"
        SELECT 
            P.ProductName, 
            P.ProductId, 
            C.Quantity, 
            P.Price, 
            P.ProductImage 
        FROM 
            Carts C
        JOIN 
            Products P 
        ON 
            C.ProductId = P.ProductId
        WHERE 
            C.UserId = @UserId;
    ";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", loggedInUserId);
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Retrieve product details
                                var productImageBytes = reader["ProductImage"] as byte[]; // Get the image data
                                decimal price = (decimal)reader["Price"];
                                int productQuantity = (int)reader["Quantity"];
                                int productId = (int)reader["ProductId"];

                                // Create a new CartProduct object
                                var product = new ProductCart
                                {
                                    ProductName = reader["ProductName"].ToString(),
                                    ProductId = productId,
                                    ProductQuantity = productQuantity,
                                    Price = price,
                                    ProductTotal = price * productQuantity, // Calculate total price
                                    ProductImage = productImageBytes // Store the byte array as product image
                                };

                                // Add the product to the list
                                products.Add(product);


                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching cart products: {ex.Message}");
            }

            return products;
        }



        private void Cart_Load(object sender, EventArgs e)
        {

        }

        private void pbSearch_Click(object sender, EventArgs e)
        {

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

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            CheckOutForm co = new CheckOutForm();
            co.ShowDialog();
        }

        private void GrandTotal_Click(object sender, EventArgs e)
        {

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