using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace APPROJECT
{
    public partial class AddNewProducts : Form
    {

        private string connectionString = @"data source=EISHALATEEF03;initial Catalog=TreadNest;Integrated Security=true";

        public AddNewProducts()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);

            LoadCategories();
            LoadAllSubcategories();
            comboBoxCategory.SelectedIndexChanged += ComboBoxCategory_SelectedIndexChanged;



            // Add columns
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductCode",
                HeaderText = "Product Code",
                DataPropertyName = "ProductCode",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Product Name",
                DataPropertyName = "ProductName",
                Width = 150
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "Description",
                DataPropertyName = "Description",
                Width = 200
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "Price",
                DataPropertyName = "Price",
                Width = 100
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText = "Quantity",
                DataPropertyName = "Quantity",
                Width = 100
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryName",
                HeaderText = "Category",
                DataPropertyName = "CategoryName",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SubcategoryName",
                HeaderText = "Subcategory",
                DataPropertyName = "SubcategoryName",
                Width = 120
            });

            // Hide these columns; they are for reference only
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryId",
                HeaderText = "CategoryId",
                DataPropertyName = "CategoryId",
                Visible = false
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SubcategoryId",
                HeaderText = "SubcategoryId",
                DataPropertyName = "SubcategoryId",
                Visible = false
            });


            dataGridView1.Columns.Add(new DataGridViewImageColumn
            {
                Name = "ProductImage",
                HeaderText = "Product Image",
                DataPropertyName = "ProductImage",
                Width = 150
            });

            // Set other properties
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;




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
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable categories = new DataTable();
                            adapter.Fill(categories);

                            // Add default "All Categories" row
                            DataRow allRow = categories.NewRow();
                            allRow["CategoryId"] = DBNull.Value;
                            allRow["CategoryName"] = "All Categories";
                            categories.Rows.InsertAt(allRow, 0);

                            comboBoxCategory.DisplayMember = "CategoryName";
                            comboBoxCategory.ValueMember = "CategoryId";
                            comboBoxCategory.DataSource = categories;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading categories: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void LoadAllSubcategories()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT SubcategoryId, SubcategoryName FROM Subcategories";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable subcategories = new DataTable();
                            adapter.Fill(subcategories);

                            comboBoxSubcategory.DisplayMember = "SubcategoryName";
                            comboBoxSubcategory.ValueMember = "SubcategoryId";
                            comboBoxSubcategory.DataSource = subcategories;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading subcategories: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }




        private void LoadSubcategories(int? categoryId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = categoryId.HasValue ?
                        "SELECT SubcategoryId, SubcategoryName FROM Subcategories WHERE CategoryId = @CategoryId" :
                        "SELECT SubcategoryId, SubcategoryName FROM Subcategories";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (categoryId.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@CategoryId", categoryId.Value);
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable subcategories = new DataTable();
                            adapter.Fill(subcategories);

                            comboBoxSubcategory.DisplayMember = "SubcategoryName";
                            comboBoxSubcategory.ValueMember = "SubcategoryId";
                            comboBoxSubcategory.DataSource = subcategories;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading subcategories: {ex.Message}");
                }
            }
        }

        private void ComboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxCategory.SelectedValue == null || comboBoxCategory.SelectedValue is DBNull)
            {
                LoadAllSubcategories();
            }
            else if (comboBoxCategory.SelectedValue is int categoryId)
            {
                LoadSubcategories(categoryId);
            }
        }





















        private void AddNewProducts_Load(object sender, EventArgs e)
        {

        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    int rowsInserted = 0; // Track the number of rows inserted

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue; // Skip the last empty row

                        string productCode = row.Cells["ProductCode"].Value?.ToString();
                        string productName = row.Cells["ProductName"].Value?.ToString();
                        string description = row.Cells["Description"].Value?.ToString() ?? "";
                        if (!decimal.TryParse(row.Cells["Price"].Value?.ToString(), out decimal price)) price = 0;
                        if (!int.TryParse(row.Cells["Quantity"].Value?.ToString(), out int quantity)) quantity = 0;
                        if (!int.TryParse(row.Cells["CategoryId"].Value?.ToString(), out int categoryId)) categoryId = 0;
                        if (!int.TryParse(row.Cells["SubcategoryId"].Value?.ToString(), out int subcategoryId)) subcategoryId = 0;
                        byte[] productImage = row.Cells["ProductImage"].Value as byte[];  // Get image bytes

                        // Validate required fields
                        if (string.IsNullOrWhiteSpace(productCode) || string.IsNullOrWhiteSpace(productName))
                        {
                            MessageBox.Show($"Row {row.Index + 1}: Product Code and Product Name are required.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            continue;
                        }

                        // Insert query with image
                        string query = @"
                    INSERT INTO Products 
                        (ProductCode, ProductName, Description, Price, productQuantity, SubcategoryId, CategoryId, ProductImage)
                    VALUES 
                        (@ProductCode, @ProductName, @Description, @Price, @Quantity, @SubcategoryId, @CategoryId, @ProductImage)";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ProductCode", productCode);
                            cmd.Parameters.AddWithValue("@ProductName", productName);
                            cmd.Parameters.AddWithValue("@Description", description);
                            cmd.Parameters.AddWithValue("@Price", price);
                            cmd.Parameters.AddWithValue("@Quantity", quantity);
                            cmd.Parameters.AddWithValue("@SubcategoryId", subcategoryId);
                            cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                            cmd.Parameters.AddWithValue("@ProductImage", productImage); // Add image parameter

                            try
                            {
                                rowsInserted += cmd.ExecuteNonQuery();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Row {row.Index + 1}: Error saving product to database: {ex.Message}",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }

                    MessageBox.Show($"{rowsInserted} products saved to the database successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving products to database: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }










        private void btnAdd_Click(object sender, EventArgs e)
        {

            string productCode = tbProductCode.Text.Trim();
            string productName = tbProductName.Text.Trim();
            string description = tbdes.Text.Trim();
            string priceText = tbPrice.Text.Trim();
            string quantityText = tbQuantity.Text.Trim();
            int? categoryId = comboBoxCategory.SelectedValue is DBNull ? null : (int?)comboBoxCategory.SelectedValue;
            int? subcategoryId = comboBoxSubcategory.SelectedValue is DBNull ? null : (int?)comboBoxSubcategory.SelectedValue;

            if (string.IsNullOrEmpty(productCode) || string.IsNullOrEmpty(productName) ||
                string.IsNullOrEmpty(priceText) || string.IsNullOrEmpty(quantityText) ||
                !decimal.TryParse(priceText, out decimal price) || !int.TryParse(quantityText, out int quantity) ||
                !categoryId.HasValue || !subcategoryId.HasValue)
            {
                MessageBox.Show("Please fill all required fields and provide valid inputs.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Please select an image for the product.", "Image Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Convert image to byte array
            byte[] imageBytes = ImageToByteArray(pictureBox1.Image);

            string categoryName = comboBoxCategory.Text;
            string subcategoryName = comboBoxSubcategory.Text;

            // Add product data with image to DataGridView
            dataGridView1.Rows.Add(productCode, productName, description, price, quantity, categoryName, subcategoryName, categoryId, subcategoryId, imageBytes);



        }



        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }

        private void btnAddPicture_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new Bitmap(openFileDialog.FileName);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

