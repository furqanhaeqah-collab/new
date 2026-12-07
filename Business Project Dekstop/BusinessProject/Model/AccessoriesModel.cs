using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Model
{
    public class AccessoriesModel : ProductModel
    {
        public string Material;
        public string Karat;
        public AccessoriesModel() { }
        public AccessoriesModel(string productId, string productName, int productPrice, int productQuantity, string accessoriesMaterial, string Karat) : base(productId, productName, productPrice, productQuantity)
        {
            Material = accessoriesMaterial;
            this.Karat = Karat;
        }
        public override string ToString()
        {
            return ProductId + ProductName + Price.ToString() + Quantity.ToString() + Material + Karat;
        }
        public new string CategoryName()
        {
            return "Accessories";
        }
        public new decimal CalculateDiscount()
        {
            return Price * 0.2m;
        }
    }
}
