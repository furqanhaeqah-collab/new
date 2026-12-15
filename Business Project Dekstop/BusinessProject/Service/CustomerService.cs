using BusinessProject.Model;
using BusinessProject.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Service
{
    public class CustomerService
    {
        private readonly CustomerRepo _repositry;
        public CustomerService()
        {
            _repositry = new CustomerRepo();
        }
        public bool Add(CustomerModel customer)
        {
            return _repositry.Create(customer);
        }
        public bool Find(string customerId, string password)
        {
            return _repositry.Find(customerId, password);
        }
    }
}
