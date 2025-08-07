using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class FeeStructureAndStatus
    {
        public string CanBalanceAllowed { get; set; }
        public string FeeType { get; set; }
        public string FeeMode { get; set; }
        public string Required { get; set; }
        public string Deposite { get; set; }
        public string Balance { get; set; }
        public string Status { get; set; }

        public string OpenBal { get; set; }
        public string OpenDue { get; set; }
        public string Scholership { get; set; }
        public string CanDues { get; set; }
        public string Dues { get; set; }

        public string SemBalance { get; set; }
        public string SemStatus { get; set; }


        public string CanDuesFromFull { get; set; }
    }
}