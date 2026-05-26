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
using System.Xml.Linq;

namespace APPROJECT
{
    public partial class CheckOutForm : Form
    {
        

        // Constructor should match visibility of the class
        public CheckOutForm()
        {
         
           
            InitializeComponent();
            this.Size = new Size(820, 600);

        }

        private void CheckOutForm_Load(object sender, EventArgs e)
        {
            List<string> cities = new List<string>
    {
        "Karachi", "Lahore", "Islamabad", "Rawalpindi", "Faisalabad",
        "Sialkot", "Multan", "Peshawar", "Quetta", "Gujranwala",
        "Mardan", "Sargodha", "Bahawalpur", "Mianwali", "Hyderabad",
        "Murree", "Swat", "Chitral", "Gilgit", "Skardu"
    };
            comboBoxCities.Items.Add("Select a City");
            comboBoxCities.SelectedIndex = 0;

            // Add cities to the ComboBox (make sure they can't be edited or added)
            foreach (var city in cities)
            {
                comboBoxCities.Items.Add(city);
            }

            // Make the ComboBox non-editable (prevents typing new cities)
            comboBoxCities.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            PlaceOrder();
        }

        private void PlaceOrder()
        {
            int loggedInUserId = UserSession.LoggedInUserId;
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true"; // Your connection string

            if (loggedInUserId == 0)
            {
                MessageBox.Show("Please log in to place an order.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            List<ProductCart> cartProducts = new List<ProductCart>();

            // Fetch cart items
            string fetchCartQuery = @"
        SELECT c.ProductId, c.Quantity, p.Price, p.productQuantity
        FROM Carts c
        INNER JOIN Products p ON c.ProductId = p.ProductId
        WHERE c.UserId = @UserId";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand fetchCartCmd = new SqlCommand(fetchCartQuery, conn);
                fetchCartCmd.Parameters.AddWithValue("@UserId", loggedInUserId);

                try
                {
                    conn.Open();
                    SqlDataReader reader = fetchCartCmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int availableStock = reader.GetInt32(3); // productQuantity in DB
                        int requestedQuantity = reader.GetInt32(1);

                        if (requestedQuantity > availableStock)
                        {
                            MessageBox.Show($"Not enough stock for product ID {reader.GetInt32(0)}. Available: {availableStock}, Requested: {requestedQuantity}.",
                                            "Stock Issue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; // Stop execution if stock is insufficient
                        }

                        cartProducts.Add(new ProductCart
                        {
                            ProductId = reader.GetInt32(0),
                            ProductQuantity = requestedQuantity,
                            Price = reader.GetDecimal(2)
                        });
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error fetching cart: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (cartProducts.Count == 0)
            {
                MessageBox.Show("Your cart is empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal totalAmount = cartProducts.Sum(p => p.Price * p.ProductQuantity);

            // Insert order and get OrderId
            string insertOrderQuery = "INSERT INTO Orders (UserId, TotalAmount, ShippingAddress, OrderStatus) " +
                                      "VALUES (@UserId, @TotalAmount, @ShippingAddress, 'Pending'); " +
                                      "SELECT SCOPE_IDENTITY();";

            int orderId;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(insertOrderQuery, conn);
                cmd.Parameters.AddWithValue("@UserId", loggedInUserId);
                cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                cmd.Parameters.AddWithValue("@ShippingAddress", tbAddress.Text);

                try
                {
                    conn.Open();
                    orderId = Convert.ToInt32(cmd.ExecuteScalar());

                    if (orderId > 0)
                    {
                        SqlTransaction transaction = conn.BeginTransaction();

                        try
                        {
                            // Insert into OrderDetails
                            foreach (var product in cartProducts)
                            {
                                string insertOrderDetailQuery = "INSERT INTO OrderDetails (OrderId, ProductId, Quantity, Price) " +
                                                                "VALUES (@OrderId, @ProductId, @Quantity, @Price)";
                                SqlCommand orderDetailCmd = new SqlCommand(insertOrderDetailQuery, conn, transaction);
                                orderDetailCmd.Parameters.AddWithValue("@OrderId", orderId);
                                orderDetailCmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                                orderDetailCmd.Parameters.AddWithValue("@Quantity", product.ProductQuantity);
                                orderDetailCmd.Parameters.AddWithValue("@Price", product.Price);
                                orderDetailCmd.ExecuteNonQuery();
                            }

                            // Update stock levels
                            foreach (var product in cartProducts)
                            {
                                string updateStockQuery = "UPDATE Products SET productQuantity = productQuantity - @Quantity WHERE ProductId = @ProductId";
                                SqlCommand updateStockCmd = new SqlCommand(updateStockQuery, conn, transaction);
                                updateStockCmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                                updateStockCmd.Parameters.AddWithValue("@Quantity", product.ProductQuantity);
                                updateStockCmd.ExecuteNonQuery();
                            }

                            // Clear cart
                            string clearCartQuery = "DELETE FROM Carts WHERE UserId = @UserId";
                            SqlCommand clearCartCmd = new SqlCommand(clearCartQuery, conn, transaction);
                            clearCartCmd.Parameters.AddWithValue("@UserId", loggedInUserId);
                            clearCartCmd.ExecuteNonQuery();

                            transaction.Commit();
                            MessageBox.Show("Order placed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Order placement failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Failed to place the order.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



    }
}
