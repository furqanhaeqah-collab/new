using Business_Project.Model;
using Business_Project.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.UI
{
    public class UserUI
    {
        private readonly UserService _service;
        private List<UserModel> UserList;
        public UserUI()
        {
            _service = new UserService();
            UserList = _service.GetAll();
        }
        public string CheckCredentials()
        {
            Console.Write("Enter username: ");
            string u = Console.ReadLine();
            Console.Write("Enter password: ");
            string p = Console.ReadLine();
            string role = _service.CheckCredentials(u, p);
            if (role != null)
            {
                return role;
            }
            else
            {
                return "Invalid Credentials";
            }
        }
        public void Add(UserModel user)
        {
            Console.WriteLine("---Add a new User---");
            Console.Write("Enter user id: ");
            user.UserId = Console.ReadLine();
            Console.Write("Enter username: ");
            user.UserName = Console.ReadLine();
            Console.Write("Enter password: ");
            user.Password = Console.ReadLine();
            Console.Write("Enter role: ");
            user.Role = Console.ReadLine();
            bool result = _service.Add(user);
            if (result)
            {
                Console.WriteLine("User entered successfully in the system");
            }
            else
            {
                Console.WriteLine("Error occurred while adding the user");
            }
            Console.ReadKey();
        }
        public void Update(UserModel user)
        {
            Console.WriteLine("---Update User---");
            Console.Write("Enter user id: ");
            user.UserId = Console.ReadLine();
            Console.Write("Enter username: ");
            user.UserName = Console.ReadLine();
            Console.Write("Enter password: ");
            user.Password = Console.ReadLine();
            Console.Write("Enter role: ");
            user.Role = Console.ReadLine();
            bool result = _service.Update(user);
            if (result)
            {
                Console.WriteLine("User updated successfully in the system");
            }
            else
            {
                Console.WriteLine("Error occurred while updating the user");
            }
            Console.ReadKey();
        }
        public void Delete()
        {
            Console.WriteLine("---Delete User---");
            Console.Write("Enter user id: ");
            string userId = Console.ReadLine();
            bool result = _service.Delete(userId);
            if (result)
            {
                Console.WriteLine("User deleted successfully from the system");
            }
            else
            {
                Console.WriteLine("Error occurred while deleting the user");
            }
            Console.ReadKey();
        }
        public void Find()
        {
            Console.WriteLine("---Find User---");
            Console.Write("Enter user id: ");
            string userId = Console.ReadLine();
            UserModel user = _service.Find(userId);
            if (user != null)
            {
                Console.WriteLine("User found in the system");
                Console.WriteLine("UserId: " + user.UserId);
                Console.WriteLine("Username: " + user.UserName);
                Console.WriteLine("Password: " + user.Password);
                Console.WriteLine("Role: " + user.Role);
            }
            else
            {
                Console.WriteLine("User not found in the system");
            }
            Console.ReadKey();
        }
        public void View()
        {
            Console.WriteLine("UserId\tUsername\tPassword\tRole");
            for (int i = 0; i < UserList.Count; i++)
            {
                Console.WriteLine(UserList[i].UserId + "\t" + UserList[i].UserName + "\t" + UserList[i].Password + "\t" + UserList[i].Role);
            }
            Console.ReadKey();
        }
    }
}
