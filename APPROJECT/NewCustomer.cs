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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace APPROJECT
{
    public partial class NewCustomer : Form
    {
        public NewCustomer()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
            lbAlreadyAcc.Font = new Font(lbAlreadyAcc.Font, FontStyle.Underline);
        }

        private void NewCustomer_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.ShowDialog();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) ||
        string.IsNullOrWhiteSpace(textBoxLastName.Text) ||
        string.IsNullOrWhiteSpace(textBoxUsername.Text) ||
        string.IsNullOrWhiteSpace(textBoxEmail.Text) ||
        string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Please fill out all fields.");
                return;
            }


            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(textBoxEmail.Text, emailPattern))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }


            string fullName = textBoxFirstName.Text + " " + textBoxLastName.Text;  // Ensure LastName TextBox is accessed correctly
            string con = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            using (SqlConnection constr = new SqlConnection(con))
            {
                try
                {
                    constr.Open();

                    // Check if the username already exists
                    string checkUsernameQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                    using (SqlCommand cmdCheckUsername = new SqlCommand(checkUsernameQuery, constr))
                    {
                        cmdCheckUsername.Parameters.AddWithValue("@Username", textBoxUsername.Text);

                        int usernameExists = Convert.ToInt32(cmdCheckUsername.ExecuteScalar());

                        if (usernameExists > 0)
                        {
                            MessageBox.Show("Username already exists");
                            return;
                        }
                    }

                    // Check if the email already exists
                    string checkEmailQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                    using (SqlCommand cmdCheckEmail = new SqlCommand(checkEmailQuery, constr))
                    {
                        cmdCheckEmail.Parameters.AddWithValue("@Email", textBoxEmail.Text);

                        int emailExists = Convert.ToInt32(cmdCheckEmail.ExecuteScalar());

                        if (emailExists > 0)
                        {
                            MessageBox.Show("Email already exists");
                            return;
                        }
                    }

                    // Insert the new user into the Users table
                    string insertQuery = "INSERT INTO Users (Username, Email, Password, FullName) VALUES (@Username, @Email, @Password, @FullName)";
                    using (SqlCommand cmdInsert = new SqlCommand(insertQuery, constr))
                    {
                        cmdInsert.Parameters.AddWithValue("@Username", textBoxUsername.Text);
                        cmdInsert.Parameters.AddWithValue("@Email", textBoxEmail.Text);
                        cmdInsert.Parameters.AddWithValue("@Password", textBoxPassword.Text); // Ideally hash this password
                        cmdInsert.Parameters.AddWithValue("@FullName", fullName);

                        int rowsAffected = cmdInsert.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Registration successful!");
                            // You can navigate to the login page or perform other actions here
                        }
                        else
                        {
                            MessageBox.Show("Registration failed.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }















    }
}
