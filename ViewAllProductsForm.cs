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
using DataBase_Project.Admin;

namespace Desktop_App
{
    public partial class ViewAllProductsForm : Form
    {
        string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True";

        public ViewAllProductsForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM dbo.products";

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
    }
}