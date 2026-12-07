using BusinessProject.Model;
using BusinessProject.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Service
{
    public class UserService
    {
        private readonly UserRepo _repositry;
        private List<UserModel> UserList;
        public UserService()
        {
            _repositry = new UserRepo();
        }
        public List<UserModel> GetAll()
        {
            UserList = _repositry.GetAll();
            return UserList;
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
        public bool Delete(string userId)
        {
            bool check = _repositry.Delete(userId);
            if (check == true)
            {
                return true;
            }
            return false;
        }
        public string CheckCredentials(string userId, string Password)
        {
            string role = _repositry.CheckCredentials(userId, Password);
            return role;
        }
    }
}
