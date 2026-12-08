using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project.Customer
{
        public class Product
        {
            public int Id { get; set; }
            public string productname { get; set; }
            public string category { get; set; }
            public int quantity { get; set; }
            public float sellPrice { get; set; }
            public string expirydate { get; set; }
            public string status { get; set; }

            public Product()
            {
                Id=0; 
                productname = "";
                category = "";
                quantity = 0;
                sellPrice = 0;
                expirydate = "";
                status = "Available";
            }

            public Product( int Id ,string name, string category, int qty, float sprice, string expirydate, string status)
            {
                this.Id = Id;
                productname = name;
                this.category = category;
                quantity = qty;
                sellPrice = sprice;
                this.expirydate = expirydate;
                this.status = status;
            }

            public override string ToString()
            {
                return $"{Id} , {productname},{category},{quantity},{sellPrice},{expirydate},{status}";
            }
        }
    }


