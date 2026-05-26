using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace APPROJECT
{
    public partial class DeleteLocation : Form
    {
        public DeleteLocation()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void DeleteLocation_Load(object sender, EventArgs e)
        {

        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string deleteQuery = "";
            string criteria = "";
            int criteriaId = 0;

            // Check which radio button is selected
            if (rbId.Checked)
            {
                // Get the ID value (assuming it's entered in tbDelete TextBox)
                if (!int.TryParse(tbDelete.Text.Trim(), out criteriaId))
                {
                    MessageBox.Show("Please enter a valid ID.");
                    return;
                }

                // Delete query for deletion by ID
                deleteQuery = @"
        DELETE FROM StoreLocations
        WHERE LocationId = @LocationId";
            }
            else if (rbName.Checked)
            {
                // Get the name value (assuming it's entered in tbDelete TextBox)
                criteria = tbDelete.Text.Trim();

                if (string.IsNullOrEmpty(criteria))
                {
                    MessageBox.Show("Please enter a valid Name.");
                    return;
                }

                // Delete query for deletion by Name
                deleteQuery = @"
        DELETE FROM StoreLocations
        WHERE LocationName = @LocationName";
            }
            else if (rbAddress.Checked)
            {
                // Get the address value (assuming it's entered in tbDelete TextBox)
                criteria = tbDelete.Text.Trim();

                if (string.IsNullOrEmpty(criteria))
                {
                    MessageBox.Show("Please enter a valid Address.");
                    return;
                }

                // Delete query for deletion by Address
                deleteQuery = @"
        DELETE FROM StoreLocations
        WHERE LocationAddress = @LocationAddress";
            }
            else
            {
                // No radio button selected
                MessageBox.Show("Please select a criteria (ID, Name, or Address).");
                return;
            }

            // Database connection string
            string conString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand cmdDelete = new SqlCommand(deleteQuery, con))
                    {
                        // Add parameters based on the selected criteria
                        if (rbId.Checked)
                            cmdDelete.Parameters.AddWithValue("@LocationId", criteriaId);
                        else if (rbName.Checked)
                            cmdDelete.Parameters.AddWithValue("@LocationName", criteria);
                        else if (rbAddress.Checked)
                            cmdDelete.Parameters.AddWithValue("@LocationAddress", criteria);

                        // Open connection and execute delete query
                        con.Open();
                        int rowsAffected = cmdDelete.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Location deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No matching location found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception or show it to the user
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void pannelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
