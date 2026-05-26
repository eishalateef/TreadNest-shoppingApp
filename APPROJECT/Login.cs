using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace APPROJECT
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            this.Size = new Size(820, 1100);
            lbNewAccCreate.Font = new Font(lbNewAccCreate.Font, FontStyle.Underline);
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void lbNewAccCreate_Click(object sender, EventArgs e)
        {
            NewCustomer nc = new NewCustomer();
            nc.ShowDialog();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string con = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            using (SqlConnection constr = new SqlConnection(con))
            {
                try
                {
                    // Open the connection
                    constr.Open();

                    // SQL query to get user role and ID based on username and password
                    string qry = "SELECT UserRole, UserId FROM Users WHERE Username = @Username AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(qry, constr))
                    {
                        // Adding parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@Username", textBoxUsername.Text);
                        cmd.Parameters.AddWithValue("@Password", textBoxPassword.Text); // Password should be hashed in a real-world app

                        // Execute the query and get the result using SqlDataReader
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Check if there is any matching user
                            {
                                string userRole = reader["UserRole"].ToString();
                                int userId = Convert.ToInt32(reader["UserId"]);

                                // Store the user ID in the session
                                UserSession.LoggedInUserId = userId;

                                // Redirect to the appropriate page based on the user role
                                if (userRole == "Customer")
                                {
                                    // Redirect to HomePage for Customer
                                    HomePage h = new HomePage();
                                    h.ShowDialog();
                                }
                                else if (userRole == "Admin")
                                {
                                    // Redirect to AdminPage for Admin
                                    AdminPage a = new AdminPage();
                                    a.ShowDialog();
                                }
                                else
                                {
                                    // Handle unexpected roles
                                    MessageBox.Show("Invalid role.");
                                }
                            }
                            else
                            {
                                // Invalid login attempt
                                MessageBox.Show("Invalid Username or Password");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }



    }
}
