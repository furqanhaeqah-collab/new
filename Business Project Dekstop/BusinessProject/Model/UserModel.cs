using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Model
{
    public class UserModel
    {
        public string UserName;
        public string Password;
        public string Role;
        public UserModel() { }
        public UserModel(string userName, string password, string role)
        {
            UserName = userName;
            Password = password;
            Role = role;
        }
        public override string ToString()
        {
            return UserName + Password + Role;
        }
    }
}
