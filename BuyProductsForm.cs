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
    public partial class BuyProductsForm : Form
    {
        string connectionString =
            @"Data Source=DESKTOP-BOAT55Q\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True;";

        public BuyProductsForm()
        {
            InitializeComponent();

            btnSearch.Click += btnSearch_Click;
            btnBuy.Click += btnBuy_Click;
            btnShowAll.Click += btnShowAll_Click;
            btnBack.Click += btnBack_Click;

            LoadAllProducts();
        }

        private void LoadAllProducts()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT id, productName, category,
                                 quantity, sellPrice, status
                                 FROM dbo.products";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProducts.DataSource = dt;
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadAllProducts();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int productID;

            if (!int.TryParse(txtProductID.Text, out productID))
            {
                MessageBox.Show("Please enter a valid Product ID.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT id, productName, category,
                                 quantity, sellPrice, status
                                 FROM dbo.products
                                 WHERE id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", productID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProducts.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Product not found.");
                }
            }
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            int productID;
            int buyQuantity;

            if (!int.TryParse(txtProductID.Text, out productID))
            {
                MessageBox.Show("Please enter a valid Product ID.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out buyQuantity) ||
                buyQuantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                    UPDATE dbo.products
                    SET quantity = quantity - @qty,
                        soldQty = ISNULL(soldQty, 0) + @qty,
                        totalSale = ISNULL(totalSale, 0)
                                     + (@qty * sellPrice)
                    WHERE id = @id
                    AND quantity >= @qty";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", productID);
                cmd.Parameters.AddWithValue("@qty", buyQuantity);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Product purchased successfully!");

                    txtQuantity.Clear();
                    LoadAllProducts();
                }
                else
                {
                    MessageBox.Show(
                        "Product not found or insufficient stock.");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

