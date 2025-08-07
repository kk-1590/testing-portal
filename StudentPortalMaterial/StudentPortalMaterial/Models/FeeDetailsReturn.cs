using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    [Serializable]
    public class FeeDetailsReturn
    {
        public string FeeType { get; set; }
        public string FeeSession { get; set; }
        public string FeeMode { get; set; }
        public string Paymode { get; set; }
        public string Category { get; set; }
        public string FeeAmmount { get; set; }
        public string PrevBal { get; set; }
        public string Security { get; set; }
        public string AlumniFee { get; set; }
        public string ExamSummer { get; set; }
        public string Misc { get; set; }
        public string AnyOther { get; set; }
        public string Fine { get; set; }
        public string TotalAmount { get; set; }
        public string MinAmount { get; set; }
        public string Message { get; set; }
        public string Settle { get; set; }
        public string RefNo { get; set; }
        public string  OprType { get; set; }
        public string FinalStatus { get; set; }
        public string IsFullFeeZeroInTable { get; set; }
    }

    public class OtherDues
    {
         
        public string Session { get; set; }
        public string Category { get; set; }
        public string Remark { get; set; }
        public string Comment { get; set; }
        public string AddOn { get; set; }
        public string Status { get; set; }
        public string Balance { get; set; }
        public string PaidOn { get; set; }
        public string AddOn1 { get; set; }
        public string AddBy { get; set; }
        public string TID { get; set; }
        public string Cat { get; set; }

    }
}