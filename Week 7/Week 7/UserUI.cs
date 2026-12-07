using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_7
{
    public class UserUI
    {
        private readonly UserService _service;
        public UserUI()
        {
            _service = new UserService();
        }
        public void UserMenu()
        {
            Console.WriteLine("User Menu:");
            Console.WriteLine("1. Create User");
            Console.WriteLine("2. View User");
            Console.WriteLine("3. Update User");
            Console.WriteLine("4. Delete User");
            Console.WriteLine("5. Exit");
            while (true)
            {
                Console.Write("Enter your choice: ");
                int choice = int.Parse(Console.ReadLine());
                if (choice == 1)
                {
                    AddUser();
                }
                else if (choice == 2)
                {
                    ViewUser();
                }
                else if (choice == 3)
                {
                    // UpdateUser();
                }
                else if (choice == 4)
                {
                    // DeleteUser();
                }
                else if (choice == 5)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Choice");
                }
            }
        }
        public void AddUser()
        {
            Console.WriteLine("Enter User Information:");
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Age: ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Contact Number: ");
            int contact_no = Convert.ToInt32(Console.ReadLine());
            Console.Write("Favorite Color: ");
            string favorite_color = Console.ReadLine();
            Console.Write("Favorite Movie: ");
            string favorite_movie = Console.ReadLine();
            UserModel user = new UserModel
            {
                Name = name,
                Age = age,
                Contact = contact_no,
                FavoriteColor = favorite_color,
                FavoriteMovie = favorite_movie
            };
            _service.CreateUser(user);
        }
        public void ViewUser()
        {
            UserModel user = _service.getObject();
            if (user != null)
            {
                Console.WriteLine("User Information:");
                Console.WriteLine($"Name: {user.Name}");
                Console.WriteLine($"Age: {user.Age}");
                Console.WriteLine($"Contact Number: {user.Contact}");
                Console.WriteLine($"Favorite Color: {user.FavoriteColor}");
                Console.WriteLine($"Favorite Movie: {user.FavoriteMovie}");
            }
            else
            {
                Console.WriteLine("No user found.");
            }
        }
    }
}
