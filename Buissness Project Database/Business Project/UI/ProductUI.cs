using Business_Project.Model;
using Business_Project.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.UI
{
    public class ProductUI
    {
        private readonly ProductService _service;
        private List<ProductModel> productlist;
        public ProductUI()
        {
            _service = new ProductService();
            productlist = _service.GetAll();
        }
        public void Add(ProductModel product)
        {
            Console.WriteLine("\nSelect Product Type:");
            Console.WriteLine("1. Accessory");
            Console.WriteLine("2. Apparel");
            Console.WriteLine("3. Shoe");
            Console.Write("Enter type: ");
            int type = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Product ID: ");
            string id = Console.ReadLine();
            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());
            Console.Write("Enter Stock Quantity: ");
            int stock = Convert.ToInt32(Console.ReadLine());
            if (type == 1)
            {
                AccessoriesModel a = new AccessoriesModel();
                Console.Write("Enter Material: ");
                a.Material = Console.ReadLine();
                Console.Write("Enter Brand: ");
                a.Karat = Console.ReadLine();
                product = a;
            }
            else if (type == 2)
            {
                ApparelModel ap = new ApparelModel();
                Console.Write("Enter Size: ");
                ap.Size = Console.ReadLine();
                Console.Write("Enter Brand: ");
                ap.Material = Console.ReadLine();
                product = ap;
            }
            else if (type == 3)
            {
                ShoesModel s = new ShoesModel();
                Console.Write("Enter Size: ");
                s.Size = Console.ReadLine();
                Console.Write("Enter Brand: ");
                s.Material = Console.ReadLine();
                product = s;
            }
            bool result = _service.Add(product);
            if (result)
            {
                Console.WriteLine("Product added successfully.");
            }
            else
            {
                Console.WriteLine("Failed to add product.");
            }
            Console.ReadKey();
        }
        public void Update(ProductModel product)
        {
            Console.Write("Enter the product code: ");
            string code = Console.ReadLine();
            product = _service.Find(code);
            if (product == null)
            {
                Console.WriteLine("No product found");
                Console.WriteLine("Invalid product code");
            }
            else
            {
                Console.WriteLine("\nSelect Product Type:");
                Console.WriteLine("1. Accessory");
                Console.WriteLine("2. Apparel");
                Console.WriteLine("3. Shoe");
                Console.Write("Enter type: ");
                int type = Convert.ToInt32(Console.ReadLine());
                Console.Write("Enter Product Name: ");
                string name = Console.ReadLine();
                Console.Write("Enter Price: ");
                decimal price = Convert.ToDecimal(Console.ReadLine());
                Console.Write("Enter Stock Quantity: ");
                int stock = Convert.ToInt32(Console.ReadLine());
                if (type == 1)
                {
                    AccessoriesModel a = new AccessoriesModel();
                    Console.Write("Enter Material: ");
                    a.Material = Console.ReadLine();
                    Console.Write("Enter Brand: ");
                    a.Karat = Console.ReadLine();
                    product = a;
                }
                else if (type == 2)
                {
                    ApparelModel ap = new ApparelModel();
                    Console.Write("Enter Size: ");
                    ap.Size = Console.ReadLine();
                    Console.Write("Enter Brand: ");
                    ap.Material = Console.ReadLine();
                    product = ap;
                }
                else if (type == 3)
                {
                    ShoesModel s = new ShoesModel();
                    Console.Write("Enter Size: ");
                    s.Size = Console.ReadLine();
                    Console.Write("Enter Brand: ");
                    s.Material = Console.ReadLine();
                    product = s;
                }
                bool result = _service.Update(product);
                if (result)
                {
                    Console.WriteLine("Product updated successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to update product.");
                }
                Console.ReadKey();
            }
        }
        public void Delete(string name)
        {
            ProductModel p = new ProductModel();
            Console.Write("Enter the product code: ");
            string code = Console.ReadLine();
            p = _service.Find(code);
            if (p == null)
            {
                Console.WriteLine("No product found");
                Console.WriteLine("Invalid product code");
            }
            else
            {
                bool result = _service.Delete(name);
                if (result)
                {
                    Console.WriteLine("Product deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to delete product.");
                }
                Console.ReadKey();
            }
        }
        public void DisplayAllProducts()
        {
            List<ProductModel> products = _service.GetAll();
            Console.WriteLine("Product List:");
            foreach (var product in products)
            {
                Console.WriteLine(DisplayProduct(product));
            }
        }
        public void OrderByAscending()
        {
            List<ProductModel> products = _service.OrderByAscending();
            Console.WriteLine("Products ordered by ascending price:");
            foreach (var product in products)
            {
                Console.WriteLine(DisplayProduct(product));
            }
        }
        public void OrderByDescending()
        {
            List<ProductModel> products = _service.OrderByDescending();
            Console.WriteLine("Products ordered by descending price:");
            foreach (var product in products)
            {
                Console.WriteLine(DisplayProduct(product));
            }
        }
        public string DisplayProduct(ProductModel p)
        {
            string details = "\n------------------------------\n";
            details += "Product ID: " + p.ProductId + "\n";
            details += "Name: " + p.ProductName + "\n";
            details += "Price: " + p.Price + "\n";
            details += "Stock: " + p.Quantity + "\n";

            if (p is AccessoriesModel a)
            {
                details += "Type: Accessory\n";
                details += "Material: " + a.Material + "\n";
                details += "Brand: " + a.Karat + "\n";
            }
            else if (p is ApparelModel ap)
            {
                details += "Type: Apparel\n";
                details += "Size: " + ap.Size + "\n";
                details += "Brand: " + ap.Material + "\n";
            }
            else if (p is ShoesModel s)
            {
                details += "Type: Shoe\n";
                details += "Size: " + s.Size + "\n";
                details += "Brand: " + s.Material + "\n";
            }

            details += "------------------------------\n";
            return details;
        }
    }
}           