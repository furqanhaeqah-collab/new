using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Model
{
    public class ApparelModel : ProductModel
    {
        public string Material;
        public ApparelModel() { }
        public ApparelModel(string productId, string productName, int productPrice, int productQuantity, string apparelmaterial) : base(productId, productName, productPrice, productQuantity)
        {
            Material = apparelmaterial;
        }
        public new string CategoryName()
        {
            return "Apparel";
        }
        public new decimal CalculateDiscount()
        {
            return Price * 0.1m;
        }
        public override string ToString()
        {
            return ProductId + ProductName + Price.ToString() + Quantity.ToString() + Material;
        }
    }
}
