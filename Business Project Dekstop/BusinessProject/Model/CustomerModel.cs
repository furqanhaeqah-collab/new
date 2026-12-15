using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Model
{
    public class CustomerModel
    {
        public string CustomerId;
        public string CustomerName;
        public string Password;
        public CustomerModel() { }
        public CustomerModel(string customerId, string customerName, string password)
        {
            CustomerId = customerId;
            CustomerName = customerName;
            Password = password;
        }
        public override string ToString()
        {
            return $"CustomerId: {CustomerId}, CustomerName: {CustomerName}, Password: {Password}";
        }
    }
}
