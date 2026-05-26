using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPROJECT
{
    public partial class UpdateLocation : Form
    {
        public UpdateLocation()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Ensure a search criterion is selected
            if (!rbId.Checked && !rbName.Checked && !rbAddress.Checked)
            {
                MessageBox.Show("Please select a search criterion (ID, Name, or Address).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Ensure the search textbox is not empty
            if (string.IsNullOrWhiteSpace(tbSelectValue.Text))
            {
                MessageBox.Show("Please enter a value to search.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate input values for update
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Location Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbAddress.Text))
            {
                MessageBox.Show("Location Address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbPhone.Text))
            {
                MessageBox.Show("Phone Number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbEmail.Text))
            {
                MessageBox.Show("Email Address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbLatitude.Text))
            {
                MessageBox.Show("Latitude is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbLongitude.Text))
            {
                MessageBox.Show("Longitude is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Latitude
            if (!float.TryParse(tbLatitude.Text, out float latitude))
            {
                MessageBox.Show("Invalid Latitude value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Longitude
            if (!float.TryParse(tbLongitude.Text, out float longitude))
            {
                MessageBox.Show("Invalid Longitude value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (!long.TryParse(tbPhone.Text.Trim(), out _))
            {
                MessageBox.Show("Invalid Phone Number. Please enter numeric values only.");
                return;
            }

            // Validate Email Address
            if (!IsValidEmail(tbEmail.Text.Trim()))
            {
                MessageBox.Show("Invalid Email Address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Database connection string
            string conString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            // Determine search column based on selected radio button
            string searchColumn = rbId.Checked ? "LocationID" : rbName.Checked ? "LocationName" : "LocationAddress";

            // Update query
            string updateQuery = $@"
        UPDATE StoreLocations
        SET LocationName = @LocationName,
            LocationAddress = @LocationAddress,
            LocationPhone = @LocationPhone,
            LocationEmail = @LocationEmail,
            LocationLatitude = @LocationLatitude,
            LocationLongitude = @LocationLongitude
        WHERE {searchColumn} = @SearchValue";

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand cmdUpdate = new SqlCommand(updateQuery, con))
                    {
                        // Add parameters for the query
                        cmdUpdate.Parameters.AddWithValue("@SearchValue", tbSelectValue.Text.Trim());
                        cmdUpdate.Parameters.AddWithValue("@LocationName", tbName.Text.Trim());
                        cmdUpdate.Parameters.AddWithValue("@LocationAddress", tbAddress.Text.Trim());
                        cmdUpdate.Parameters.AddWithValue("@LocationPhone", tbPhone.Text.Trim());
                        cmdUpdate.Parameters.AddWithValue("@LocationEmail", tbEmail.Text.Trim());
                        cmdUpdate.Parameters.AddWithValue("@LocationLatitude", latitude);
                        cmdUpdate.Parameters.AddWithValue("@LocationLongitude", longitude);

                        // Open the connection
                        con.Open();

                        // Execute the update query
                        int rowsAffected = cmdUpdate.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Location updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No matching location found to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Helper method to validate email
        private bool IsValidEmail(string email)
        {
            // Define a stricter regex pattern for email validation
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                return false; // Fail if regex doesn't match
            }

            try
            {
                // Use MailAddress for additional validation
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false; // Fail if MailAddress throws an exception
            }
        }























        private void btnGetSelectedLocation_Click(object sender, EventArgs e)
        {
            string selectQuery = "";
            string criteria = "";
            int criteriaId = 0;

            // Check which radio button is selected
            if (rbId.Checked)
            {
                // Get the ID value
                if (!int.TryParse(tbSelectValue.Text.Trim(), out criteriaId))
                {
                    MessageBox.Show("Please enter a valid ID.");
                    return;
                }

                // Query for selection by ID
                selectQuery = @"
        SELECT LocationName, LocationAddress, LocationPhone, LocationEmail, 
               LocationLatitude, LocationLongitude 
        FROM StoreLocations
        WHERE LocationId = @LocationId";
            }
            else if (rbName.Checked)
            {
                // Get the name value
                criteria = tbSelectValue.Text.Trim();

                if (string.IsNullOrEmpty(criteria))
                {
                    MessageBox.Show("Please enter a valid Name.");
                    return;
                }

                // Query for selection by Name
                selectQuery = @"
        SELECT LocationName, LocationAddress, LocationPhone, LocationEmail, 
               LocationLatitude, LocationLongitude 
        FROM StoreLocations
        WHERE LocationName = @LocationName";
            }
            else if (rbAddress.Checked)
            {
                // Get the address value
                criteria = tbSelectValue.Text.Trim();

                if (string.IsNullOrEmpty(criteria))
                {
                    MessageBox.Show("Please enter a valid Address.");
                    return;
                }

                // Query for selection by Address
                selectQuery = @"
        SELECT LocationName, LocationAddress, LocationPhone, LocationEmail, 
               LocationLatitude, LocationLongitude 
        FROM StoreLocations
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
                    using (SqlCommand cmdSelect = new SqlCommand(selectQuery, con))
                    {
                        // Add parameters based on the selected criteria
                        if (rbId.Checked)
                            cmdSelect.Parameters.AddWithValue("@LocationId", criteriaId);
                        else if (rbName.Checked)
                            cmdSelect.Parameters.AddWithValue("@LocationName", criteria);
                        else if (rbAddress.Checked)
                            cmdSelect.Parameters.AddWithValue("@LocationAddress", criteria);

                        // Open connection
                        con.Open();

                        // Execute the query and read the data
                        using (SqlDataReader reader = cmdSelect.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Populate the TextBoxes with the retrieved data
                                tbName.Text = reader["LocationName"].ToString();
                                tbAddress.Text = reader["LocationAddress"].ToString();
                                tbPhone.Text = reader["LocationPhone"].ToString();
                                tbEmail.Text = reader["LocationEmail"].ToString();
                                tbLatitude.Text = reader["LocationLatitude"].ToString();
                                tbLongitude.Text = reader["LocationLongitude"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No matching location found.");
                            }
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
















    }
}
