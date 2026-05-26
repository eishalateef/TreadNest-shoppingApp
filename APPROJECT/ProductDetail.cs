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
    public partial class ProductDetail : UserControl
    {
        public ProductDetail()
        {
            InitializeComponent();
        }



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
            set => lbPrice.Text = value;
        }

        // Property for the Product Image
        public Image ProductImage
        {
            get => pictureBox1.Image;
            set => pictureBox1.Image = value;
        }



        public string Description
        {
            get => lbDescription.Text;
            set => lbDescription.Text = value;
        }


        public string Available
        {
            get => lbAvailable.Text;
            set => lbAvailable.Text = value;
        }



        private void lbAvailable_Click(object sender, EventArgs e)
        {

        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true"; // Your connection string

            string query = "SELECT ProductId FROM Products WHERE ProductCode = @ProductCode";
            int productId = -1; // Default value, in case the product isn't found
            int loggedInUserId = UserSession.LoggedInUserId; // Method to retrieve logged-in user ID

            if (loggedInUserId == 0)
            {
                MessageBox.Show("User is not logged in.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Get the ProductId based on ProductCode
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductCode", ProductCode);

                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            productId = (int)reader["ProductId"];
                        }
                        else
                        {
                            MessageBox.Show("Product not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (productId != -1)
            {
                // Check if the product already exists in the cart
                string checkQuery = "SELECT Quantity FROM Carts WHERE UserId = @UserId AND ProductId = @ProductId";
                int existingQuantity = 0;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(checkQuery, conn);
                    cmd.Parameters.AddWithValue("@UserId", loggedInUserId);
                    cmd.Parameters.AddWithValue("@ProductId", productId);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                existingQuantity = (int)reader["Quantity"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (existingQuantity > 0)
                {
                    // Update the quantity if the product already exists
                    string updateQuery = "UPDATE Carts SET Quantity = Quantity + 1 WHERE UserId = @UserId AND ProductId = @ProductId";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(updateQuery, conn);
                        cmd.Parameters.AddWithValue("@UserId", loggedInUserId);
                        cmd.Parameters.AddWithValue("@ProductId", productId);

                        try
                        {
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Product quantity updated in the cart!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Failed to update product quantity in the cart.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    // Insert a new entry if the product doesn't exist in the cart
                    string insertQuery = "INSERT INTO Carts (UserId, ProductId, Quantity, AddedDate) VALUES (@UserId, @ProductId, @Quantity, @AddedDate)";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(insertQuery, conn);
                        cmd.Parameters.AddWithValue("@UserId", loggedInUserId);
                        cmd.Parameters.AddWithValue("@ProductId", productId);
                        cmd.Parameters.AddWithValue("@Quantity", 1); // Default quantity is 1
                        cmd.Parameters.AddWithValue("@AddedDate", DateTime.Now);

                        try
                        {
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Product added to the cart!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Failed to add product to the cart.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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


        private void lbDescription_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
