using BusinessProject.Model;
using BusinessProject.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Service
{
    public class OrderService
    {
        private readonly OrderRepo _repositry;
        private List<OrderModel> OrderList;
        public OrderService()
        {
            _repositry = new OrderRepo();
            OrderList = _repositry.GetAll();
        }
        public List<OrderModel> GetAll()
        {
            return OrderList = _repositry.GetAll();
        }
        public bool Add(OrderModel order)
        {
            bool check = _repositry.Create(order);
            if (check == true)
            {
                return true;
            }
            return false;
        }
        public bool Delete(string orderId)
        {
            bool check = _repositry.Delete(orderId);
            if (check == true)
            {
                return true;
            }
            return false;
        }
        public bool Find(string orderId)
        {
            OrderModel order = _repositry.Find(orderId);
            if (order != null)
            {
                return true;
            }
            return false;
        }
        public string GenerateNextOrderId()
        {
            string orderId = _repositry.GenerateNextOrderId();
            return orderId;
        }
    }
}
