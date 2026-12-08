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

namespace Desktop_App
{
    public partial class UpdateProductForm : Form
    {
        string connectionString =
            @"Data Source=DESKTOP-BOAT55Q\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True;";

        public UpdateProductForm()
        {
            InitializeComponent();

            btnSearch.Click += btnSearch_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnBack.Click += btnBack_Click;

            ClearFields();
            btnUpdate.Enabled = true;
            
        }

        // SEARCH PRODUCT
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!int.TryParse(txtid.Text.Trim(), out id))
                {
                    MessageBox.Show("Please enter a valid Product ID.");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Products WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtProductName.Text = reader["ProductName"].ToString();
                                txtCategory.Text = reader["Category"].ToString();
                                txtQuantity.Text = reader["Quantity"].ToString();
                                txtBuyPrice.Text = reader["BuyPrice"].ToString();
                                txtSellPrice.Text = reader["SellPrice"].ToString();
                                txtSupplierName.Text = reader["SupplierName"].ToString();
                                txtStatus.Text = reader["Status"].ToString();

                                DateTime expiry;
                                if (DateTime.TryParse(reader["ExpiryDate"].ToString(), out expiry))
                                {
                                    dtpExpiryDate.Value = expiry;
                                }
                                else
                                {
                                    dtpExpiryDate.Value = DateTime.Today;
                                }

                                MessageBox.Show("Product found successfully!");
                            }
                            else
                            {
                                MessageBox.Show("Product not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // UPDATE PRODUCT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id;
                int quantity;
                decimal buyPrice;
                decimal sellPrice;

                if (!int.TryParse(txtid.Text.Trim(), out id))
                {
                    MessageBox.Show("Enter a valid Product ID.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
                    string.IsNullOrWhiteSpace(txtCategory.Text) ||
                    string.IsNullOrWhiteSpace(txtSupplierName.Text) ||
                    string.IsNullOrWhiteSpace(txtStatus.Text))
                {
                    MessageBox.Show("Please fill all product details.");
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
                {
                    MessageBox.Show("Enter a valid quantity.");
                    return;
                }

                if (!decimal.TryParse(txtBuyPrice.Text, out buyPrice) || buyPrice < 0)
                {
                    MessageBox.Show("Enter a valid buy price.");
                    return;
                }

                if (!decimal.TryParse(txtSellPrice.Text, out sellPrice) || sellPrice < 0)
                {
                    MessageBox.Show("Enter a valid sell price.");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        UPDATE Products
                        SET ProductName = @ProductName,
                            Category = @Category,
                            Quantity = @Quantity,
                            BuyPrice = @BuyPrice,
                            SellPrice = @SellPrice,
                            SupplierName = @SupplierName,
                            ExpiryDate = @ExpiryDate,
                            Status = @Status
                        WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", txtCategory.Text.Trim());
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@BuyPrice", buyPrice);
                        cmd.Parameters.AddWithValue("@SellPrice", sellPrice);
                        cmd.Parameters.AddWithValue("@SupplierName", txtSupplierName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ExpiryDate", dtpExpiryDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Status", txtStatus.Text.Trim());

                        con.Open();

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Product updated successfully!");
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Product not found. Update failed.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message);
            }
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txtid.Clear();
            txtProductName.Clear();
            txtCategory.Clear();
            txtQuantity.Clear();
            txtBuyPrice.Clear();
            txtSellPrice.Clear();
            txtSupplierName.Clear();
            txtStatus.Clear();

            dtpExpiryDate.Value = DateTime.Today;
        }

        // BACK BUTTON
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}