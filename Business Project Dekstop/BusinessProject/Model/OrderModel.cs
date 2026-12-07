using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Model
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
