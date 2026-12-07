using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Model
{
    public class UserModel
    {
        public string UserName;
        public string Password;
        public string Role;
        public UserModel() { }
        public UserModel( string userName, string password, string role)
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
