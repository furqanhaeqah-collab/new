using Business_Project.Model;
using Business_Project.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.UI
{
    public class OrderUI
    {
        private readonly OrderService _service;
        private List<OrderModel> OrderList;
        public OrderUI()
        {
            _service = new OrderService();
            OrderList = _service.GetAll();
        }
        public void Add(OrderModel order)
        {
            Console.WriteLine("---Add a new Order---");
            Console.Write("Enter order id: ");
            order.OrderId = Console.ReadLine();
            Console.Write("Enter product id: ");
            order.ProductId = Console.ReadLine();
            Console.Write("Enter customer id: ");
            order.CustomerId = Console.ReadLine();
            Console.Write("Enter quantity: ");
            order.Quantity = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter total price: ");
            order.TotalPrice = float.Parse(Console.ReadLine());
            bool result = _service.Add(order);
            if (result)
            {
                Console.WriteLine("Order entered successfully in the system");
            }
            else
            {
                Console.WriteLine("Failed to add the order. Please try again.");
            }
            Console.ReadKey();
        }
        public void Update(OrderModel order)
        {
            Console.WriteLine("---Update Order---");
            Console.Write("Enter order id: ");
            order.OrderId = Console.ReadLine();
            Console.Write("Enter product id: ");
            order.ProductId = Console.ReadLine();
            Console.Write("Enter customer id: ");
            order.CustomerId = Console.ReadLine();
            Console.Write("Enter quantity: ");
            order.Quantity = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter total price: ");
            order.TotalPrice = float.Parse(Console.ReadLine());
            bool result = _service.Update(order);
            if (result)
            {
                Console.WriteLine("Order updated successfully in the system");
            }
            else
            {
                Console.WriteLine("Failed to update the order. Please try again.");
            }
            Console.ReadKey();
        }
        public void Delete()
        {
            Console.WriteLine("---Delete Order---");
            Console.Write("Enter order id: ");
            string orderId = Console.ReadLine();
            bool result = _service.Delete(orderId);
            if (result)
            {
                Console.WriteLine("Order deleted successfully from the system");
            }
            else
            {
                Console.WriteLine("Failed to delete the order. Please try again.");
            }
            Console.ReadKey();
        }
        public void Find()
        {
            Console.WriteLine("---Find Order---");
            Console.Write("Enter order id: ");
            string orderId = Console.ReadLine();
            bool result = _service.Find(orderId);
            if (result)
            {
                Console.WriteLine("Order found in the system");
            }
            else
            {
                Console.WriteLine("Order not found in the system");
            }
            Console.ReadKey();
        }
    }
}
