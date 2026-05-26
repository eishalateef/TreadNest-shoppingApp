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
    public partial class CheckOrders : Form
    {
        public CheckOrders()
        {
            InitializeComponent();
            this.dataGridViewCheckOrders.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCheckOrders_CellClick);

            this.Size = new Size(820, 1100);
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void btnShowOrders_Click(object sender, EventArgs e)
        {
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            string selectedStatus = string.Empty;

            if (rbPending.Checked)
            {
                selectedStatus = "Pending";
            }
            else if (rbShipped.Checked)
            {
                selectedStatus = "Shipped";
            }
            else if (rbDelivered.Checked)
            {
                selectedStatus = "Delivered";
            }
            else if (rbCancelled.Checked)
            {
                selectedStatus = "Cancelled";
            }
            else
            {
                MessageBox.Show("Please select an order status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT OrderId, UserId, OrderDate, TotalAmount,ShippingAddress FROM Orders WHERE OrderStatus = @OrderStatus";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@OrderStatus", selectedStatus);

                        DataTable ordersTable = new DataTable();
                        adapter.Fill(ordersTable);

                        dataGridViewCheckOrders.DataSource = ordersTable;

                        // Add "Check User Info" button column if not already added
                        if (!dataGridViewCheckOrders.Columns.Contains("btnCheckUserInfo"))
                        {
                            DataGridViewButtonColumn buttonColumn = new DataGridViewButtonColumn
                            {
                                Name = "btnCheckUserInfo",
                                HeaderText = "Action",
                                Text = "Check User Info",
                                UseColumnTextForButtonValue = true
                            };
                            dataGridViewCheckOrders.Columns.Add(buttonColumn);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void dataGridViewCheckOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure that the button column is clicked and the row index is valid
            if (e.ColumnIndex == dataGridViewCheckOrders.Columns["btnCheckUserInfo"].Index && e.RowIndex >= 0)
            {
                // Get the UserId from the selected row
                try
                {
                    int userId = Convert.ToInt32(dataGridViewCheckOrders.Rows[e.RowIndex].Cells["UserId"].Value);
                    ShowUserDetails(userId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while retrieving the UserId: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ShowUserDetails(int userId)
        {
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";
            string query = "SELECT Username, Email, FullName FROM Users WHERE UserId = @UserId";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Create a string with the retrieved information
                                string userInfo = $"Username: {reader["Username"]}\n" +
                                                  $"Email: {reader["Email"]}\n" +
                                                  $"Full Name: {reader["FullName"]}";

                                // Show the information in a message box
                                MessageBox.Show(userInfo, "User Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





    }
}
