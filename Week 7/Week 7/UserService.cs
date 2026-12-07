using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_7
{
    public class UserService
    {
        private readonly UserRepo _repositry;
        public UserService()
        {
            _repositry = new UserRepo();
        }
        public void CreateUser(UserModel user)
        {
            _repositry.CreateUser(user);
        }
        public UserModel getObject()
        {
            return _repositry.GetObject();
        }
    }
}
