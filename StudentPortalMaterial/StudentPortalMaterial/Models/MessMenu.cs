using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class MessMenu
    {
        public string Mess { get; set; }
        public string Date { get; set; }
        public string DayName { get; set; }
        public List<MessMenuSub> Items {get;set;}
    }
}