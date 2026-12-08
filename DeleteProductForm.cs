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
    public partial class DeleteProductForm : Form
    {
        string connectionString =
            @"Data Source=DESKTOP-BOAT55Q\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True;";

        public DeleteProductForm()
        {
            InitializeComponent();

            btnSearch.Click += btnSearch_Click;
            btnDelete.Click += btnDelete_Click;
            btnShowAll.Click += btnShowAll_Click;
            btnBack.Click += btnBack_Click;

            LoadAllProducts();
        }

        // LOAD ALL PRODUCTS
        private void LoadAllProducts()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Products";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dgvProducts.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading products: " + ex.Message);
            }
        }

        // SEARCH PRODUCT BY ID
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!int.TryParse(txtid.Text, out id))
                {
                    MessageBox.Show("Please enter a valid Product ID.");
                    return;
                }

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        "SELECT * FROM Products WHERE id = @id";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con);

                    adapter.SelectCommand.Parameters.AddWithValue(
                        "@id", id);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dgvProducts.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("Product found successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Product not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching product: " + ex.Message);
            }
        }

        // DELETE PRODUCT
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!int.TryParse(txtid.Text, out id))
                {
                    MessageBox.Show("Please enter a valid Product ID.");
                    return;
                }

                if (dgvProducts.Rows.Count == 0 ||
                    dgvProducts.Rows[0].IsNewRow ||
                    dgvProducts.Rows[0].Cells["id"].Value == null ||
                    Convert.ToInt32(
                        dgvProducts.Rows[0].Cells["id"].Value
                    ) != id)
                {
                    MessageBox.Show("Please search for this product first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this product?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con =
                        new SqlConnection(connectionString))
                    {
                        string query =
                            "DELETE FROM Products WHERE id = @id";

                        SqlCommand cmd =
                            new SqlCommand(query, con);

                        cmd.Parameters.AddWithValue(
                            "@id", id);

                        con.Open();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show(
                                "Product deleted successfully!");

                            txtid.Clear();

                            LoadAllProducts();
                        }
                        else
                        {
                            MessageBox.Show("Product not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting product: " + ex.Message);
            }
        }

        // SHOW ALL PRODUCTS
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            LoadAllProducts();
        }

        // BACK BUTTON
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


