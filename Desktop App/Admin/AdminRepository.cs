using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project.Admin
{
    public class AdminRepository

    {
        private readonly string _connectionstring = @"Data Source=DESKTOP-BOAT55Q\SQLEXPRESS;Initial Catalog=ShopDB;Integrated Security=True;TrustServerCertificate=True";
        public bool Save(Product Product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = @"insert into products(Id , productName,category,supplierName,expiryDate,status,quantity,soldQty,buyPrice,sellPrice,totalSale)values
               (@Id ,@productName,@category,@supplierName,@expiryDate,@status,@quantity,@soldQty,@buyPrice,@sellPrice,@totalSale)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", Product.Id);
                    cmd.Parameters.AddWithValue("@productName", Product.productName);
                    cmd.Parameters.AddWithValue("@category", Product.category);
                    cmd.Parameters.AddWithValue("@suppliername", Product.supplierName);
                    cmd.Parameters.AddWithValue("@expiryDate", Product.expiryDate);
                    cmd.Parameters.AddWithValue("@status", Product.status);
                    cmd.Parameters.AddWithValue("@quantity", Product.quantity);
                    cmd.Parameters.AddWithValue("@soldQty", Product.soldQty);
                    cmd.Parameters.AddWithValue("@buyPrice", Product.buyPrice);
                    cmd.Parameters.AddWithValue("@sellPrice", Product.sellPrice);
                    cmd.Parameters.AddWithValue("@totalSale", Product.totalSale);
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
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
                string query = @"select Id, productName , category , supplierName , expiryDate , status , quantity from products";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read())
                        {
                            Product product = new Product();
                            product.Id = reader.GetInt32(0);
                            product.productName = reader["productName"].ToString();
                            product.category = reader["category"].ToString();
                            product.supplierName = reader["suppliername"].ToString();
                            product.expiryDate = reader["expiryDate"].ToString();
                            product.status = reader["status"].ToString();
                            product.quantity = Convert.ToInt32(reader["quantity"]);
                            products.Add(product);
                        }
                }
            }
            return products;
        }
        public bool Update(string oldProductName, Product product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = @"Update Products
                               SET Id=@Id, 
                                   productname=@productname, 
                                   category=@category,
                                   suppliername=@suppliername,
                                   expiryDate=@expiryDate,
                                   status=@status,
                                   Quantity=@quantity
                                  where productname=@oldProductName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", product.Id);
                    cmd.Parameters.AddWithValue("@productName", product.productName);
                    cmd.Parameters.AddWithValue("@category", product.category);
                    cmd.Parameters.AddWithValue("@suppliername", product.supplierName);
                    cmd.Parameters.AddWithValue("@expiryDate", product.expiryDate);
                    cmd.Parameters.AddWithValue("@status", product.status);
                    cmd.Parameters.AddWithValue("@quantity", product.quantity);
                    cmd.Parameters.AddWithValue("@oldProductName", oldProductName);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }
        public bool delete(int productId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = "delete from products where Id=@Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", productId);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }
                     
            public void ClearAll()
            {
               using(SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = "delete from products";
                using(SqlCommand cmd=new SqlCommand(query , conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
               }
            }
    }
 }

