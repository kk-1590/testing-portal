using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class FormRequestM
    {
        public string Ins { get; set; }
        public int ID { get; set; }
        public string RequestType { get; set; }
        public string SubType { get; set; }
        public string openingdate { get; set; }
        public string Closingdate { get; set; }
        public string PreparedBy { get; set; }
        public string PerformBy { get; set; }
        public string DocumentRequired { get; set; }
        public string Reason { get; set; }
        public string OTPRequired { get; set; }
        public string PaymentRequired { get; set; }
        public string PayAmount { get; set; }
    }
}