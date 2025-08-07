using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class FormRequestStatus
    {
        public string Download { get; set; }
        public string Id { get; set; }
        public string Purpose { get; set; }
        public string DocType { get; set; }
        public string Type { get; set; }
        public string SubType { get; set; }
        public string Status { get; set; }
        public string ApplyOn { get; set; }
        public string DoneOn { get; set; }
        public string Remark { get; set; }
        public string Reason { get; set; }
        public string PaymentStatus { get; set; }
        public string Amount { get; set; }
        public string Mode { get; set; }
        public List<object> Details { get; set; }
        public List<object> personalDetailsUpdate { get; set; }
    }
}