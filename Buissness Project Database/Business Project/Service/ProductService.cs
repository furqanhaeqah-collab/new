using Business_Project.Model;
using Business_Project.Repo;
using Business_Project.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Service
{
    public class ProductService
    {
        private readonly ProductRepo _repositry;
        private List<ProductModel> ProductList;
        public ProductService()
        {
            _repositry = new ProductRepo();
            ProductList = _repositry.GetAll();
        }
        public List<ProductModel> GetAll()
        {
            return ProductList;
        }
        public ProductModel Find(string id)
        {
            return _repositry.Find(id);
        }
        public bool Add(ProductModel product)
        {
            bool result = _repositry.Create(product);
            if (result)
            {
                return true;
            }
            return false;
        }
        public bool Update(ProductModel product)
        {
            bool result = _repositry.Update(product);
            if (result)
            {
                return true;
            }
            return false;
        }
        public bool Delete(string name)
        {
            bool result = _repositry.Delete(name);
            if (result)
            {
                return true;
            }
            return false;
        }
        public List<ProductModel> OrderByAscending()
        {
            return _repositry.OrderByAscending();
        }
        public List<ProductModel> OrderByDescending()
        {
            return _repositry.OrderByDescending();
        }
    }
}
