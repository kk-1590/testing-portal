using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.ModelParam
{
    public class LeaveApply
    {
        public string LeaveCat { get; set; }
        public string LeaveType { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string Remark { get; set; }
        public string DocExt { get; set; }
        public string ErrorMessage { get; set; }
        public string ADetailsStr { get; set; }
        public string APerStr { get; set; }
        
    }
    public class HostelFilter {
        public string Hostel { get; set; }
        public string HostelType { get; set; }
        public string Floor { get; set; }
        public string Seater { get; set; }
        public string RoomNo { get; set; }
        public string SeatNo { get; set; }
        public string hid { get; set; }
    }
    public class HostelDetails
    {
        public string Hostel { get; set; }
        public string HostelType { get; set; }
        public string Floor { get; set; }
        public string Seater { get; set; }
        public string RoomNo { get; set; }
        public List<RoomDetails> RoomDetails { get; set; }
    }
    public class RoomDetails {
        public string RoomNo { get; set; }
        public string SeatNo { get; set; }
        public string StudentName { get; set; }
        public string Course { get; set; }
        public string City { get; set; }
        public string Status { get; set; }
        public string Year { get; set; }
        public string hid { get; set; }
    }
    public class PayWait {
        public string hostel { get; set; }
        public string floor { get; set; }
        public string type { get; set; }
        public string seater { get; set; }
        public string price { get; set; }
        public string flag { get; set; }
    }
}