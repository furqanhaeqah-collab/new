using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_7
{
    public class UserModel
    {
        public string Name;
        public int Age;
        public int Contact;
        public string FavoriteColor;
        public string FavoriteMovie;

        public override string ToString()
        {
            return Name + Age.ToString() + Contact.ToString() + FavoriteColor + FavoriteMovie;
        }
    }
}
