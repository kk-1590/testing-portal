using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class HostelAttendance
    {
        public string Hostel { get; set; }
        public string Floor { get; set; }
        public string RoomNo { get; set; }
        public string RoomType { get; set; }
        public string  Name{ get; set; }
        public string Date { get; set; }
        public string Status { get; set; }
    }
}