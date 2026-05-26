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
    public partial class DeleteCategoriesSubcategories : Form
    {
        public DeleteCategoriesSubcategories()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void pannelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSelected_Click(object sender, EventArgs e)
        {
            if (rbCategory.Checked)
            {
                panelShowTB.Controls.Clear();
                int panelCenterX = panelShowTB.Width / 2;

                // Label for Category Name
                Label lbCategoryName = new Label
                {
                    Text = "Category Name:",
                    AutoSize = true,
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    Location = new Point(panelCenterX - 150, 50)
                };

                // TextBox for Category Name
                TextBox txtCategoryName = new TextBox
                {
                    Name = "txtCategoryName",
                    PlaceholderText = "Enter Category Name",
                    Width = 300,
                    Location = new Point(panelCenterX - 150, 90)
                };

                // Delete Button
                Button btnDeleteCategory = new Button
                {
                    Text = "Delete Category",
                    Width = 140,
                    Height = 60,
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    Location = new Point(panelCenterX - 75, 140)
                };
                btnDeleteCategory.Click += (s, args) =>
                {
                    string categoryName = txtCategoryName.Text.Trim();
                    if (!string.IsNullOrEmpty(categoryName))
                    {
                        DeleteCategory(categoryName);
                    }
                    else
                    {
                        MessageBox.Show("Please enter a category name.");
                    }
                };

                panelShowTB.Controls.Add(lbCategoryName);
                panelShowTB.Controls.Add(txtCategoryName);
                panelShowTB.Controls.Add(btnDeleteCategory);
            }
            else if (rbSubcategory.Checked)
            {
                panelShowTB.Controls.Clear();
                int panelCenterX = panelShowTB.Width / 2;

                // Label for Subcategory Name
                Label lbSubcategoryName = new Label
                {
                    Text = "Subcategory Name:",
                    AutoSize = true,
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    Location = new Point(panelCenterX - 150, 50)
                };

                // TextBox for Subcategory Name
                TextBox txtSubcategoryName = new TextBox
                {
                    Name = "txtSubcategoryName",
                    PlaceholderText = "Enter Subcategory Name",
                    Width = 300,
                    Location = new Point(panelCenterX - 150, 90)
                };

                // Delete Button
                Button btnDeleteSubcategory = new Button
                {
                    Text = "Delete Subcategory",
                    Width = 150,
                    Height = 60,
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    Location = new Point(panelCenterX - 75, 140)
                };
                btnDeleteSubcategory.Click += (s, args) =>
                {
                    string subcategoryName = txtSubcategoryName.Text.Trim();
                    if (!string.IsNullOrEmpty(subcategoryName))
                    {
                        DeleteSubcategory(subcategoryName);
                    }
                    else
                    {
                        MessageBox.Show("Please enter a subcategory name.");
                    }
                };

                panelShowTB.Controls.Add(lbSubcategoryName);
                panelShowTB.Controls.Add(txtSubcategoryName);
                panelShowTB.Controls.Add(btnDeleteSubcategory);

            }

        }

        private void DeleteCategory(string categoryName)
        {
            string conString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";
            string deleteQuery = "DELETE FROM Categories WHERE CategoryName = @CategoryName";

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand cmdDelete = new SqlCommand(deleteQuery, con))
                    {
                        cmdDelete.Parameters.AddWithValue("@CategoryName", categoryName);
                        con.Open();

                        int rowsAffected = cmdDelete.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Category deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Category not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void DeleteSubcategory(string subcategoryName)
        {
            string conString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";
            string deleteQuery = "DELETE FROM Subcategories WHERE SubcategoryName = @SubcategoryName";

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand cmdDelete = new SqlCommand(deleteQuery, con))
                    {
                        cmdDelete.Parameters.AddWithValue("@SubcategoryName", subcategoryName);
                        con.Open();

                        int rowsAffected = cmdDelete.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Subcategory deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Subcategory not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }




    }
}
