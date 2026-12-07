using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Model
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