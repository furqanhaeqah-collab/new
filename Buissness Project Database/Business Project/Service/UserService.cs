using Business_Project.Model;
using Business_Project.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Service
{
    public class UserService
    {
        private readonly UserRepo _repositry;
        private List<UserModel> UserList;
        public UserService()
        {
            _repositry = new UserRepo();
            UserList = _repositry.GetAll();
        }
        public List<UserModel> GetAll()
        {
            return UserList = _repositry.GetAll();
        }
        public bool Add(UserModel user)
        {
            bool check = _repositry.Create(user);
            if (check == true) 
            {
                return true;
            }
            return false;
        }
        public bool Update(UserModel user)
        {
            bool check = _repositry.Update(user);
            if (check == true)
            {
                return true;
            }
            return false;
        }
        public bool Delete(string userId)
        {
            bool check = _repositry.Delete(userId);
            if (check == true)
            {
                return true;
            }
            return false;
        }
        public UserModel Find(string userId)
        {
            UserModel user = _repositry.Find(userId);
            return user;
        }
        public string CheckCredentials(string userId, string Password)
        {
            string role = _repositry.CheckCredentials(userId, Password);
            return role;
        }
    }
}
