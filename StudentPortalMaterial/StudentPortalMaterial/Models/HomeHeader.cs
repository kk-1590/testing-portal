using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class HomeHeader
    {
        public string AdvisorName { get; set; }
        public string AdvisorCode { get; set; }
        public string AdvironContact { get; set; }
        public string AdvisorEmail { get; set; }
        public string CPI { get; set; }
        public int BackLock { get; set; }
        public int Summer { get; set; }
        public int UFM { get; set; }
        public int AssignmentTotal { get; set; }
        public int AssignmentSubmited { get; set; }
        public double AssignmentPer { get; set; }
        public int ExperimentsToatl { get; set; }
        public int ExperimentsSubmited { get; set; }
        public double ExperimentsPer { get; set; }
        public int PB { get; set; }
        public string FID { get; set; }
        public string FPASS { get; set; }
        public string Email { get; set; }
        public string EmailPass { get; set; }
    }
}