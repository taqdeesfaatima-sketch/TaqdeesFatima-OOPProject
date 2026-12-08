using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project.Customer
{
    public class CustomerRepository
    {
        private readonly string _connectionstring = @"Data Source=DESKTOP-BOAT55Q\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True";

        public bool Save(Product product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = @"insert into products(Id , productName, category, quantity, sellPrice)
                                 values(@Id , @productName, @category, @quantity, @sellPrice)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", product.Id);
                    cmd.Parameters.AddWithValue("@productName", product.productname);
                    cmd.Parameters.AddWithValue("@category", product.category);
                    cmd.Parameters.AddWithValue("@quantity", product.quantity);
                    cmd.Parameters.AddWithValue("@sellPrice", product.sellPrice);
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public void SaveAll(List<Product> products)
        {
            foreach (Product product in products)
            {
                Save(product);
            }
        }

        public List<Product> GetAll()
        {
            List<Product> products = new List<Product>();
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = "select  Id , productName, category, quantity, sellPrice from products";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product p = new Product();
                            p.Id= reader.GetInt32(0);
                            p.productname = reader["productName"].ToString();
                            p.category = reader["category"].ToString();
                            p.quantity = Convert.ToInt32(reader["quantity"]);
                            p.sellPrice = Convert.ToSingle(reader["sellPrice"]);
                            products.Add(p);
                        }
                    }
                }
            }
            return products;
        }
        public bool DeleteByName(string name)
        {
            using(SqlConnection conn=new SqlConnection(_connectionstring))
            {
                string query = "delete from products where productname=@productname";
                using(SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@productname", name);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows> 0;
                }
            }
        }

        public void ClearAll()
        {
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                using (SqlCommand cmd = new SqlCommand("delete from products", conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}