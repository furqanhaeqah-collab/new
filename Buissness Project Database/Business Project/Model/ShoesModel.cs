using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Model
{
    public class ShoesModel : ProductModel
    {
        public string Size;
        public string Material;
        public ShoesModel() { }
        public ShoesModel(string ProductId, string ProductName, int Price, int Quantity, string shoesSize, string shoesMaterial) : base(ProductId, ProductName, Price, Quantity)
        {
            Size = shoesSize;
            Material = shoesMaterial;
        }
        public override string ToString()
        {
            return ProductId + ProductName + Price.ToString() + Quantity.ToString() + Size + Material;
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
