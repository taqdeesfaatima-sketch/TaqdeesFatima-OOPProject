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
    public partial class SearchProductForm : Form
    {
        string connectionString =
            @"Data Source=DESKTOP-BOAT55Q\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True;";

        public SearchProductForm()
        {
            InitializeComponent();

            cmbSearchBy.SelectedIndex = 0;

            btnShowAll.Click += btnShowAll_Click;
            btnBack.Click += btnBack_Click;
            btnSearch.Click += btnSearchProduct_Click;

            LoadAllProducts();
        }

        // LOAD ALL PRODUCTS
        private void LoadAllProducts()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Products";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvProducts.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        // SEARCH PRODUCT
        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    MessageBox.Show("Please enter something to search.");
                    return;
                }

                string query = "";
                object searchValue;

                if (cmbSearchBy.Text == "Product ID")
                {
                    int id;

                    if (!int.TryParse(txtSearch.Text.Trim(), out id))
                    {
                        MessageBox.Show("Please enter a valid Product ID.");
                        return;
                    }

                    query = "SELECT * FROM Products WHERE Id = @Value";
                    searchValue = id;   // یہاں % بالکل نہیں، سیدھا number
                }
                else if (cmbSearchBy.Text == "Product Name")
                {
                    query = "SELECT * FROM Products WHERE ProductName LIKE @Value";
                    searchValue = "%" + txtSearch.Text.Trim() + "%";
                }
                else if (cmbSearchBy.Text == "Category")
                {
                    query = "SELECT * FROM Products WHERE Category LIKE @Value";
                    searchValue = "%" + txtSearch.Text.Trim() + "%";
                }
                else
                {
                    MessageBox.Show("Please select a search option.");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    adapter.SelectCommand.Parameters.AddWithValue("@Value", searchValue);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvProducts.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show(dt.Rows.Count + " product(s) found!");
                    }
                    else
                    {
                        MessageBox.Show("No product found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching product: " + ex.Message);
            }
        }

        // SHOW ALL PRODUCTS
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAllProducts();
        }

        // BACK BUTTON
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}