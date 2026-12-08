using DataBase_Project.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project.Admin
{
        public class AdminService
        {
            private readonly AdminRepository _repository;
            public AdminService()
            {
                _repository = new AdminRepository();

            }
            public void addproduct(Product product)
            {
                _repository.Save(product);
            }
            public Product findproductbyname(string name)
            {
                var products = _repository.GetAll();
                foreach (var product in products)
                {
                    if (product.productName == name)
                    {
                        return product;
                    }
                }
                return null;
            }
            public bool deleteproductbyname(string name)
            {
                var products = _repository.GetAll();
            Product producttodelete = null;
                foreach (var product in products)
                {
                    if (product.productName == name)
                    {
                        producttodelete = product;
                        break;
                    }
                }
                if (producttodelete != null)
                {
                    products.Remove(producttodelete);
                    _repository.SaveAll(products);
                    return true;
                }
                return false;
            }

            public List<Product> getallproducts()
            {
                return _repository.GetAll();
            }
            public void clearallproducts()
            {
                _repository.ClearAll();
            }
            public List<Product> CorrectProductPlace(string Correctplace)
            {
                var Products = _repository.GetAll();
                List<Product> products = new List<Product>();
                foreach (var product in Products)
                {

                    if (product.productName == Correctplace)
                    {
                        product.productName = Correctplace;
                    }
                    return products;
                }
                return null;
            }

            public List<Product> filterProductCategory(string category)
            {
                var Products = _repository.GetAll();
                List<Product> filteredproducts = new List<Product>();
                foreach (var product in Products)
                {
                    if (product.category == category)
                    {
                        product.category = category;
                    }
                    return filteredproducts;
                }
                return null;
            }
        }
    }


