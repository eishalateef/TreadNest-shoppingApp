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
    public partial class AddCategoriesSubcategories : Form
    {
        public AddCategoriesSubcategories()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void btnSelected_Click(object sender, EventArgs e)
        {
            if (rbCategory.Checked)
            {
                // Clear existing controls in the panel
                panelShowTB.Controls.Clear();

                // Panel dimensions for centering elements
                int panelCenterX = panelShowTB.Width / 2;

                // Add Label for Category Name
                Label lbCategoryName = new Label
                {
                    Name = "lbCategoryName",
                    Text = "Category Name:",
                    AutoSize = true,
                    Font = new Font("Arial", 12, FontStyle.Bold),

                    Location = new Point(panelCenterX - 150, 50)
                };

                // Create TextBox for Category Name
                TextBox txtCategoryName = new TextBox
                {
                    Name = "txtCategoryName",
                    PlaceholderText = "Enter Category Name",
                    Width = 300,
                    Location = new Point(panelCenterX - 150, 90) // Align under label
                };

                // Add Save Button
                Button btnSaveCategory = new Button
                {
                    Text = "Save Category",
                    Width = 150,
                    Height = 40,
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    Location = new Point(panelCenterX - 75, 140) // Center below text box
                };
                btnSaveCategory.Click += (s, args) =>
                {
                    string categoryName = txtCategoryName.Text.Trim();
                    if (!string.IsNullOrEmpty(categoryName))
                    {
                        // Call function to insert category into the database
                        AddCategory(categoryName);

                    }
                    else
                    {
                        MessageBox.Show("Please enter a category name.");
                    }
                };

                // Add controls to panel
                panelShowTB.Controls.Add(lbCategoryName);
                panelShowTB.Controls.Add(txtCategoryName);
                panelShowTB.Controls.Add(btnSaveCategory);
            }
            else if (rbSubcategory.Checked)
            {
                // Clear existing controls in the panel
                panelShowTB.Controls.Clear();

                // Panel dimensions for centering elements
                int panelCenterX = panelShowTB.Width / 2;

                // Add Label for Category Selection
                Label lbSelectCategory = new Label
                {
                    Name = "lbSelectCategory",
                    Text = "Select Category:",
                    AutoSize = true,
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    Location = new Point(panelCenterX - 150, 50) // Center horizontally
                };

                // Create ComboBox for Category Selection
                ComboBox cmbCategories = new ComboBox
                {
                    Name = "cmbCategories",
                    Width = 300,
                    Location = new Point(panelCenterX - 150, 90) // Align under label
                };

                // Populate ComboBox with Categories from the database
                LoadCategories(cmbCategories);

                // Add Label for Subcategory Name
                Label lbSubcategoryName = new Label
                {
                    Name = "lbSubcategoryName",
                    Text = "Subcategory Name:",
                    AutoSize = true,
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    Location = new Point(panelCenterX - 150, 140) // Center horizontally
                };

                // Create TextBox for Subcategory Name
                TextBox txtSubcategoryName = new TextBox
                {
                    Name = "txtSubcategoryName",
                    PlaceholderText = "Enter Subcategory Name",
                    Width = 300,
                    Location = new Point(panelCenterX - 150, 180) // Align under label
                };

                // Add Save Button
                Button btnSaveSubcategory = new Button
                {
                    Text = "Save Subcategory",
                    Width = 150,
                    Height = 50,
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    Location = new Point(panelCenterX - 75, 230) // Center below text box
                };
                btnSaveSubcategory.Click += (s, args) =>
                {
                    string subcategoryName = txtSubcategoryName.Text.Trim();
                    if (cmbCategories.SelectedItem is string selectedCategory && !string.IsNullOrEmpty(subcategoryName))
                    {
                        // Call function to insert subcategory into the database
                        AddSubcategory(subcategoryName, selectedCategory);

                    }
                    else
                    {
                        MessageBox.Show("Please select a category and enter a subcategory name.");
                    }
                };

                // Add controls to panel
                panelShowTB.Controls.Add(lbSelectCategory);
                panelShowTB.Controls.Add(cmbCategories);
                panelShowTB.Controls.Add(lbSubcategoryName);
                panelShowTB.Controls.Add(txtSubcategoryName);
                panelShowTB.Controls.Add(btnSaveSubcategory);
            }


        }


        private void AddCategory(string categoryName)
        {
            string conString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            string insertQuery = @"
        INSERT INTO Categories (CategoryName) 
        OUTPUT INSERTED.CategoryId 
        VALUES (@CategoryName)";

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand cmdInsert = new SqlCommand(insertQuery, con))
                    {
                        // Add parameter
                        cmdInsert.Parameters.AddWithValue("@CategoryName", categoryName);

                        // Open connection
                        con.Open();

                        // Execute query and get the newly inserted CategoryId
                        object result = cmdInsert.ExecuteScalar();

                        if (result != null)
                        {
                            int categoryId = Convert.ToInt32(result);
                            MessageBox.Show($"Category added successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to add the category.");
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


        private void AddSubcategory(string subcategoryName, string categoryName)
        {
            // SQL Connection String
            string conString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            // Query to get the CategoryId from the CategoryName
            string selectCategoryIdQuery = "SELECT CategoryId FROM Categories WHERE CategoryName = @CategoryName";

            // SQL Query to insert the new subcategory into the Subcategories table
            string insertSubcategoryQuery = @"
    INSERT INTO Subcategories (SubcategoryName, CategoryId)
    VALUES (@SubcategoryName, @CategoryId)";

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    // Open connection
                    con.Open();

                    // Get the CategoryId based on the CategoryName
                    int categoryId = -1;
                    using (SqlCommand cmdSelect = new SqlCommand(selectCategoryIdQuery, con))
                    {
                        cmdSelect.Parameters.AddWithValue("@CategoryName", categoryName);
                        object result = cmdSelect.ExecuteScalar();
                        if (result != null)
                        {
                            categoryId = Convert.ToInt32(result);
                        }
                        else
                        {
                            MessageBox.Show($"Category '{categoryName}' not found.");
                            return;
                        }
                    }

                    // Insert the subcategory if categoryId was found
                    if (categoryId != -1)
                    {
                        using (SqlCommand cmdInsert = new SqlCommand(insertSubcategoryQuery, con))
                        {
                            // Add parameters for the insert query
                            cmdInsert.Parameters.AddWithValue("@SubcategoryName", subcategoryName);
                            cmdInsert.Parameters.AddWithValue("@CategoryId", categoryId);

                            // Execute the insert query
                            int rowsAffected = cmdInsert.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Subcategory added successfully!");
                            }
                            else
                            {
                                MessageBox.Show("Failed to add the subcategory.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (database or other)
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }


        private void LoadCategories(ComboBox comboBox)
        {

            List<string> categories = GetCategoriesFromDatabase();
            comboBox.Items.AddRange(categories.ToArray());
        }

        // Function to get categories from the database
        private List<string> GetCategoriesFromDatabase()
        {
            // SQL Connection String
            string conString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

            // SQL Query to fetch all category names
            string selectQuery = "SELECT CategoryName FROM Categories";

            List<string> categories = new List<string>();

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand cmdSelect = new SqlCommand(selectQuery, con))
                    {
                        // Open connection
                        con.Open();

                        // Execute the query
                        using (SqlDataReader reader = cmdSelect.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Add each category name to the list
                                categories.Add(reader["CategoryName"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or show the exception
                MessageBox.Show($"An error occurred while retrieving categories: {ex.Message}");
            }

            return categories;
        }

        private void panelShowTB_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AddCategoriesSubcategories_Load(object sender, EventArgs e)
        {

        }
    }
}
