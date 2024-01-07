using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportProject.DAL.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string UserLevel { get; set; }
        public bool Deleted { get; set; }

        public Account()
        {
            Id = 0;
            UserName = "NotDefined";
            Password = "NotDefined";
            UserLevel = "user";
            Deleted = false;
        }

        public override string ToString()
        {
            return Id + "," + UserName +  "," + Password + "," + UserLevel + "," + Deleted;
        }
    }
}