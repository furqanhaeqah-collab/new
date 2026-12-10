using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Model
{
    public class ShoesModel : ProductModel
    {
        public string Size;
        public ShoesModel() { }
        public ShoesModel(string ProductId, string ProductName, int Price, int Quantity, string shoesSize) : base(ProductId, ProductName, Price, Quantity)
        {
            Size = shoesSize;
        }
        public override string ToString()
        {
            return ProductId + ProductName + Price.ToString() + Quantity.ToString() + Size;
        }
        public new string CategoryName()
        {
            return "Shoes";
        }
        public new decimal CalculateDiscount()
        {
            return Price * 0.3m;
        }
    }
}
