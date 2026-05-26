using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace APPROJECT
{
    public partial class UpdateProduct : Form
    {
        private string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

        public UpdateProduct()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
            LoadCategories();
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private byte[] ImageToByteArray(Image image)
        {
            if (image == null)
                return null;

            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }

        private void UpdateProduct_Load(object sender, EventArgs e)
        {
            // Load categories when the form is loaded
            LoadCategories();
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            string productCode = tbProductCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(productCode))
            {
                MessageBox.Show("Please enter a Product Code to search.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM Products WHERE ProductCode = @ProductCode";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ProductCode", productCode);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                tbProductName.Text = reader["ProductName"].ToString();
                                tbdes.Text = reader["Description"].ToString();
                                tbPrice.Text = reader["Price"].ToString();
                                tbQuantity.Text = reader["productQuantity"].ToString();

                                // Set Category
                                var categoryId = reader["CategoryId"];
                                comboBoxCategory.SelectedValue = categoryId != DBNull.Value ? categoryId : DBNull.Value;

                                // Load Subcategories based on selected category
                                LoadSubcategories(categoryId != DBNull.Value ? (int?)categoryId : null);

                                // Set Subcategory
                                var subcategoryId = reader["SubcategoryId"];
                                comboBoxSubcategory.SelectedValue = subcategoryId != DBNull.Value ? subcategoryId : DBNull.Value;

                                // Set image if available
                                if (reader["ProductImage"] != DBNull.Value)
                                {
                                    byte[] imageBytes = (byte[])reader["ProductImage"];
                                    using (MemoryStream ms = new MemoryStream(imageBytes))
                                    {
                                        pictureBox1.Image = Image.FromStream(ms);
                                    }
                                }
                                else
                                {
                                    pictureBox1.Image = null;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Product not found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error searching product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Reset the subcategory combo box to the default option when category is changed
            comboBoxSubcategory.SelectedIndex = 0;

            // Check if a valid category is selected
            if (comboBoxCategory.SelectedValue == null || comboBoxCategory.SelectedValue is DBNull)
            {
                LoadSubcategories(); // Load default subcategories if no category is selected
            }
            else
            {
                if (int.TryParse(comboBoxCategory.SelectedValue.ToString(), out int categoryId))
                {
                    LoadSubcategories(categoryId); // Load subcategories based on selected category
                }
                else
                {
                    MessageBox.Show("Invalid category selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBrowseImage_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT CategoryId, CategoryName FROM Categories";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable categories = new DataTable();
                        adapter.Fill(categories);

                        DataRow defaultRow = categories.NewRow();
                        defaultRow["CategoryId"] = DBNull.Value;
                        defaultRow["CategoryName"] = "Select Category";
                        categories.Rows.InsertAt(defaultRow, 0);

                        comboBoxCategory.DisplayMember = "CategoryName";
                        comboBoxCategory.ValueMember = "CategoryId";
                        comboBoxCategory.DataSource = categories;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading categories: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadSubcategories(int? categoryId = null)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    // Check if a category ID is selected; if yes, filter by categoryId, otherwise fetch all subcategories
                    string query = categoryId.HasValue
                        ? "SELECT SubcategoryId, SubcategoryName FROM Subcategories WHERE CategoryId = @CategoryId"
                        : "SELECT SubcategoryId, SubcategoryName FROM Subcategories";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Add categoryId parameter if it's provided
                        if (categoryId.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@CategoryId", categoryId.Value);
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable subcategories = new DataTable();
                        adapter.Fill(subcategories);

                        // Clear previous subcategories
                        comboBoxSubcategory.DataSource = null;

                        // Add a default "Select Subcategory" row
                        DataRow defaultRow = subcategories.NewRow();
                        defaultRow["SubcategoryId"] = DBNull.Value;
                        defaultRow["SubcategoryName"] = "Select Subcategory";
                        subcategories.Rows.InsertAt(defaultRow, 0);

                        // Set the combo box display and value members
                        comboBoxSubcategory.DisplayMember = "SubcategoryName";
                        comboBoxSubcategory.ValueMember = "SubcategoryId";
                        comboBoxSubcategory.DataSource = subcategories;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading subcategories: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


       
        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            string productCode = tbProductCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(productCode))
            {
                MessageBox.Show("Please search for a product before updating.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = @"
                    UPDATE Products 
                    SET ProductName = @ProductName, 
                        Description = @Description, 
                        Price = @Price, 
                        productQuantity = @Quantity, 
                        CategoryId = @CategoryId, 
                        SubcategoryId = @SubcategoryId, 
                        ProductImage = @ProductImage 
                    WHERE ProductCode = @ProductCode";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ProductCode", productCode);
                        cmd.Parameters.AddWithValue("@ProductName", tbProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Description", tbdes.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price", decimal.Parse(tbPrice.Text.Trim()));
                        cmd.Parameters.AddWithValue("@Quantity", int.Parse(tbQuantity.Text.Trim()));
                        cmd.Parameters.AddWithValue("@CategoryId", comboBoxCategory.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@SubcategoryId", comboBoxSubcategory.SelectedValue ?? DBNull.Value);

                        byte[] updatedImage = pictureBox1.Image != null ? ImageToByteArray(pictureBox1.Image) : null;
                        cmd.Parameters.Add("@ProductImage", SqlDbType.VarBinary).Value = updatedImage ?? (object)DBNull.Value;

                        int rowsAffected = cmd.ExecuteNonQuery();
                        MessageBox.Show($"{rowsAffected} product(s) updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
