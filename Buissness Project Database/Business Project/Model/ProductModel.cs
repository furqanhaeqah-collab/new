using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Model
{
    public class ProductModel
    {
        public string ProductId;
        public string ProductName;
        public decimal Price;
        public int Quantity;
        public ProductModel() {}
        public ProductModel(string productId, string productName, decimal productPrice, int productQuantity)
        {
            ProductId = productId;
            ProductName = productName;
            Price = productPrice;
            Quantity = productQuantity;
        }
        public override string ToString()
        {
            return ProductId + ProductName + Price.ToString() + Quantity.ToString();
        }
        public string CategoryName()
        {
            return "";
        }
        public decimal CalculateDiscount()
        {
            return 0;
        }
        public decimal FinalPrice() 
        {
            return Price - CalculateDiscount();
        }
    }
}
