using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Business_Project.Model
{
    public class ApparelModel : ProductModel
    {
        public string Size;
        public string Material;
        public ApparelModel() { }
        public ApparelModel(string productId, string productName, int productPrice, int productQuantity, string apparelSize, string apparelmaterial) : base(productId, productName, productPrice, productQuantity)
        {
            Size = apparelSize;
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
            return ProductId + ProductName + Price.ToString() + Quantity.ToString() + Size + Material;
        }
    }
}
