using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Model
{
    public class OrderModel
    {
        public string OrderId;
        public string ProductId;
        public string CustomerId;
        public int Quantity;
        public float TotalPrice;
        public override string ToString()
        {
            return OrderId + ProductId + CustomerId + Quantity.ToString() + TotalPrice.ToString();
        }
    }
}
