using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class NewAdmissionM
    {
    }
    public class GetBasicPaymentM
    {
        public int DisAmt { get; set; }
        public string DisAmtFlag { get; set; }
        public string AppLink { get; set; }
        public string NoPaymentAllowed { get; set; }
        public string LabelInstructution { get; set; }
        public int ExamFee { get; set; }
        public string Sub { get; set; }
        public string Aptech { get; set; }
        public string ExamNegetive { get; set; }
        public string ExamDuration { get; set; }
        public string PaymentEnable { get; set; }
    }
    public class PaymentDetails
    {
        public string Mode { get; set; }
        public string Bank { get; set; }
        public string Amt { get; set; }
        public string PayClass { get; set; }
        public string PayOn { get; set; }
        public string PayTooltip { get; set; }
        public string PayStatus { get; set; }
        public string ExamCity { get; set; }
        public string ExamAt { get; set; }
        public string ExamStatus { get; set; }
        public string ExamClass { get; set; }
        public string ExamAlertText { get; set; }
        public string BookExam { get; set; }
        public string Print { get; set; }
        public string RefNo { get; set; }
        public string Enc { get; set; }


        public string BookedOn { get; set; }
        public string ExamDate { get; set; }
        public string ExamTime { get; set; }
        public string FeedbackTill { get; set; }
        public string ActualExamDistrictType { get; set; }
        public string MyCategory { get; set; }
        public string AttemptUrl { get; set; }
    }
}