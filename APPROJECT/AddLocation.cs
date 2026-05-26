using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Net.Mail;

namespace APPROJECT
{

    public partial class AddLocation : Form
    {
        int id;
        public AddLocation()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void AddLocation_Load(object sender, EventArgs e)
        {

        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void tbLongitude_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddLocation_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(tbName.Text) || string.IsNullOrWhiteSpace(tbAddress.Text) ||
                string.IsNullOrWhiteSpace(tbPhoneNo.Text) || string.IsNullOrWhiteSpace(tbEmail.Text) ||
                string.IsNullOrWhiteSpace(tbLatitude.Text) || string.IsNullOrWhiteSpace(tbLongitude.Text))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            // Validate Latitude
            if (!float.TryParse(tbLatitude.Text, out float latitude))
            {
                MessageBox.Show("Invalid Latitude value.");
                return;
            }

            // Validate Longitude
            if (!float.TryParse(tbLongitude.Text, out float longitude))
            {
                MessageBox.Show("Invalid Longitude value.");
                return;
            }

            // Validate Phone Number
            if (!long.TryParse(tbPhoneNo.Text.Trim(), out _))
            {
                MessageBox.Show("Invalid Phone Number. Please enter numeric values only.");
                return;
            }

            // Validate Email Address
            if (!IsValidEmail(tbEmail.Text.Trim()))
            {
                MessageBox.Show("Invalid Email Address.");
                return;
            }

            // Database connection string
            string conString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            // SQL Insert Query
            string insertQuery = @"
        INSERT INTO StoreLocations 
        (LocationName, LocationAddress, LocationPhone, LocationEmail, LocationLatitude, LocationLongitude) 
        OUTPUT INSERTED.LocationId
        VALUES 
        (@LocationName, @LocationAddress, @LocationPhone, @LocationEmail, @LocationLatitude, @LocationLongitude)";

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand cmdInsert = new SqlCommand(insertQuery, con))
                    {
                        // Add parameters
                        cmdInsert.Parameters.AddWithValue("@LocationName", tbName.Text.Trim());
                        cmdInsert.Parameters.AddWithValue("@LocationAddress", tbAddress.Text.Trim());
                        cmdInsert.Parameters.AddWithValue("@LocationPhone", tbPhoneNo.Text.Trim());
                        cmdInsert.Parameters.AddWithValue("@LocationEmail", tbEmail.Text.Trim());
                        cmdInsert.Parameters.AddWithValue("@LocationLatitude", latitude);
                        cmdInsert.Parameters.AddWithValue("@LocationLongitude", longitude);

                        // Open connection
                        con.Open();

                        // Execute query and get the newly inserted LocationId
                        object result = cmdInsert.ExecuteScalar();

                        if (result != null)
                        {
                            id = Convert.ToInt32(result);


                            MessageBox.Show($"Location added successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to retrieve the Location ID.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or show the exception
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }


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







        private void btnAddTime_Click(object sender, EventArgs e)
        {
            // Get LocationId (this should be passed or retrieved from your form or database)
            int locationId = id;  // Example: tbLocationId should contain the LocationId

            // Weekdays for each row in the table
            string[] weekdays = { "Mon_Thu", "Friday", "Saturday", "Sunday" };

            string conString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";
            string insertQuery = @"
        INSERT INTO StoreTimings (LocationId, DayOfWeek, OpeningTime, ClosingTime)
        VALUES (@LocationId, @DayOfWeek, @OpeningTime, @ClosingTime)";

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Loop through each weekday and get the corresponding Opening and Closing Times
                            foreach (var weekday in weekdays)
                            {
                                // Find the TextBoxes by their unique names
                                var tbOpening = tableLayoutPanel1.Controls.Find($"tbOpening_{weekday}", true).FirstOrDefault() as TextBox;
                                var tbClosing = tableLayoutPanel1.Controls.Find($"tbClosing_{weekday}", true).FirstOrDefault() as TextBox;

                                // Ensure the textboxes aren't empty
                                if (tbOpening == null || tbClosing == null ||
                                    string.IsNullOrWhiteSpace(tbOpening.Text) || string.IsNullOrWhiteSpace(tbClosing.Text))
                                {
                                    MessageBox.Show($"Please fill all box.");
                                    return;
                                }

                                // Parse the times (assuming the format is correct)
                                if (TimeSpan.TryParse(tbOpening.Text, out TimeSpan openingTime) &&
                                    TimeSpan.TryParse(tbClosing.Text, out TimeSpan closingTime))
                                {
                                    // Prepare the SQL command
                                    using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@LocationId", locationId);
                                        cmd.Parameters.AddWithValue("@DayOfWeek", weekday);
                                        cmd.Parameters.AddWithValue("@OpeningTime", openingTime);
                                        cmd.Parameters.AddWithValue("@ClosingTime", closingTime);

                                        // Execute the query
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show($"Invalid time format for {weekday}. Please use a valid time format (HH:mm).");
                                    return;
                                }
                            }

                            // Commit the transaction
                            transaction.Commit();
                            MessageBox.Show("Timings saved successfully.");
                        }
                        catch (Exception ex)
                        {
                            // Rollback the transaction if an error occurs
                            transaction.Rollback();
                            MessageBox.Show($"An error occurred while saving timings: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void pannelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
