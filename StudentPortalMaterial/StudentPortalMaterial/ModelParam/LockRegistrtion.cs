using StudentPortalMaterial.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.ModelParam
{
    public class LockRegistrtion
    {
        public string fileValue { get; set; }
        public string Id { get; set; }
        public string SpelizationText { get; set; }
        public string SpelizationValue { get; set; }
        public string ProjectTitle { get; set; }
        public string CompanyDomain { get; set; }
        public string TFrom { get; set; }
        public string TTo { get; set; }
        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string ContactPerson { get; set; }
        public string ContactEmail { get; set; }
        public string ContactNumber { get; set; }
        public string FileFound { get; set; }

        public string AntiRaggingRefNo { get; set; }
        public List<FeedbackStudentM> feedbackStudents { get; set; }
        public string PlacementConsent { get; set; }=string.Empty;
        public string IsDisability { get; set; }
        public string EFile_No { get; set; }
        public string ABCID { get; set; }
    }
    public class UpdateStudentDetails
    {
        public string sContact { get; set; }
        public string sEmail { get; set; }
        public string sReg { get; set; }
        public string sCat { get; set; }
        public string sPWD { get; set; }
        public string fEmail { get; set; }
        public string fIncome { get; set; }
        public string fPan { get; set; }
        public string mEmail { get; set; }
        public string mIncome { get; set; }
        public string mPan { get; set; }
        public string fContact { get; set; }
        public string mContact { get; set; }

    }
}