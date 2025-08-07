using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class HostelLeave
    {
        public string Id { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string Place { get; set; }
        public string Purpose { get; set; }
        public string LeaveType { get; set; }
        public string ApplyOn { get; set; }
        public string Warden { get; set; }
        public string WardenOn { get; set; }
        public string WardenSt { get; set; }
        public string WardenRemark { get; set; }
        public string Hostel { get; set; }
        public string HostelSt { get; set; }
        public string HostelOn { get; set; }
        public string HostelR { get; set; }
        public string HostelROn { get; set; }
        public string HostelRSt { get; set; }
        public string MainGate { get; set; }
        public string MainGateOn { get; set; }
        public string MainGateSt { get; set; }
        public string MainGateR { get; set; }
        public string MainGateROn { get; set; }
        public string MainGateRSt { get; set; }
        public string Application { get; set; }
        public string LocalGNo { get; set; }
        public string LocalGAdd { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
    }
}