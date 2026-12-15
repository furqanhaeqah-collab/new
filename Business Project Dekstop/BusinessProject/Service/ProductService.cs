using BusinessProject.Model;
using BusinessProject.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Service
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
        public decimal GetProductPrice(string productId)
        {
            return _repositry.GetProductPrice(productId);
        }
    }
}
