using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project.Customer
{
        public class CustomerService
        {
            private readonly CustomerRepository _repository;
            public CustomerService()
            {
                _repository = new CustomerRepository();
            }
            public void addproduct(Product product)
            {
                _repository.Save(product);
            }

            public Product FindProductbyName(string name)
            {
                var products = _repository.GetAll();
                foreach (var product in products)
                {
                    if (product.productname == name)
                    {
                        return product;
                    }
                }
                return null;
            }
        public bool DeleteProductbyName(string name)
        {
            return _repository.DeleteByName(name);
        }
            public List<Product> GetAllProducts()
            {
                return _repository.GetAll();
            }
            public void Clearallproducts()
            {
                _repository.ClearAll();
            }
        }
    }
