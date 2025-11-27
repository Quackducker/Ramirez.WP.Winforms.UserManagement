using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ramirez.WP.Winforms.UserManager
{
    public class User
    {

       /* public User(string fullname, string username, string password)
        {
            this.FullName = fullname;
            this.UserName = username;
            this.Password = password;
        }*/

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

    }
}
