using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortal.Models
{
    public class Authenticate
    {
        public string Username { set; get; }
        public string Password { set; get; }
        public string LoginType { set; get; }
        public string UserType { get; set; }
        public string Image { get; set; }
        public string RedirectParam { get; set; }

    }
}