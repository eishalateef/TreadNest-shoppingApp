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
    public partial class CheckOrderDetail : Form
    {
        public CheckOrderDetail()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void CheckOrderDetail_Load(object sender, EventArgs e)
        {

        }

        private void pbHome_Click(object sender, EventArgs e)
        {

            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }


        // Event handler for button click to show order details
        private void btnShowDetail_Click(object sender, EventArgs e)
        {
            int orderId;
            // Validate the input OrderId
            if (int.TryParse(tbOrderId.Text, out orderId))
            {
                // Fetch and display order details
                FetchOrderDetails(orderId);
            }
            else
            {
                // Show warning for invalid input
                MessageBox.Show("Please enter a valid OrderId.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Method to fetch and display order details
        private void FetchOrderDetails(int orderId)
        {
            // Database connection string
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            // SQL query to fetch order details
            string query = @"
    SELECT 
        o.OrderId, o.OrderDate, o.TotalAmount, o.ShippingAddress, 
        u.Username, u.Email, u.FullName, 
        od.Quantity, od.Price AS OrderDetailPrice, 
        p.ProductName, p.ProductCode, p.Description AS ProductDescription, p.Price AS ProductPrice
    FROM Orders o
    INNER JOIN Users u ON o.UserId = u.UserId
    INNER JOIN OrderDetails od ON o.OrderId = od.OrderId
    INNER JOIN Products p ON od.ProductId = p.ProductId
    WHERE o.OrderId = @OrderId";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Prepare SQL command
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open(); // Open the connection
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            // Clear previous data
                            panelOrderDetails.Controls.Clear();

                            // Create and configure FlowLayoutPanel
                            FlowLayoutPanel flowPanel = new FlowLayoutPanel
                            {
                                FlowDirection = FlowDirection.TopDown,
                                AutoSize = true,
                                Dock = DockStyle.Fill,
                                Padding = new Padding(10),
                                BackColor = Color.FromArgb(245, 245, 245) // Light gray background
                            };
                            panelOrderDetails.Controls.Add(flowPanel);

                            // Add order details to the FlowLayoutPanel
                            if (reader.Read())
                            {
                                AddLabelToFlowPanel(flowPanel, $"Order ID: {reader["OrderId"]}");
                                AddLabelToFlowPanel(flowPanel, $"Order Date: {Convert.ToDateTime(reader["OrderDate"]).ToString("yyyy-MM-dd")}");
                                AddLabelToFlowPanel(flowPanel, $"Shipping Address: {reader["ShippingAddress"]}");
                                AddLabelToFlowPanel(flowPanel, $"Username: {reader["Username"]}");
                                AddLabelToFlowPanel(flowPanel, $"Email: {reader["Email"]}");
                                AddLabelToFlowPanel(flowPanel, $"Full Name: {reader["FullName"]}");
                                AddLabelToFlowPanel(flowPanel, "Products:");
                            }

                            // Add product details
                            do
                            {
                                AddLabelToFlowPanel(flowPanel, $" - Product Name: {reader["ProductName"]}");
                                AddLabelToFlowPanel(flowPanel, $"   Product Code: {reader["ProductCode"]}");
                                AddLabelToFlowPanel(flowPanel, $"   Description: {reader["ProductDescription"]}");
                                AddLabelToFlowPanel(flowPanel, $"   Price: {reader["ProductPrice"]}");
                                AddLabelToFlowPanel(flowPanel, $"   Quantity: {reader["Quantity"]}");
                                decimal totalPrice = Convert.ToDecimal(reader["OrderDetailPrice"]) * Convert.ToInt32(reader["Quantity"]);
                                AddLabelToFlowPanel(flowPanel, $"   Total Price: {totalPrice:F2}");
                                AddLabelToFlowPanel(flowPanel, "---------------------------------------");
                            } while (reader.Read());
                        }
                        else
                        {
                            // Show warning for missing order
                            MessageBox.Show("Order not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions and display error message
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper method to add a label to the FlowLayoutPanel
        private void AddLabelToFlowPanel(FlowLayoutPanel flowPanel, string text)
        {
            Label label = new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                Margin = new Padding(0, 5, 0, 5)
            };
            flowPanel.Controls.Add(label);
        }

    }
}
