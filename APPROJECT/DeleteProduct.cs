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
    public partial class DeleteProduct : Form
    {
        private string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

        public DeleteProduct()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            string productCode = tbProductCode.Text.Trim();

            // Validate if the product code is entered
            if (string.IsNullOrWhiteSpace(productCode))
            {
                MessageBox.Show("Please enter a Product Code to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ask for confirmation before deletion
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        string query = "DELETE FROM Products WHERE ProductCode = @ProductCode";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ProductCode", productCode);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                lblMessage.Text = "Product deleted successfully!";
                                lblMessage.ForeColor = System.Drawing.Color.Green;

                                // Optionally, clear the textbox after successful deletion
                                tbProductCode.Clear();
                            }
                            else
                            {
                                lblMessage.Text = "Product not found or could not be deleted.";
                                lblMessage.ForeColor = System.Drawing.Color.Red;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
    }

