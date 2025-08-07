using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class PolicyNode
    {
        public string id { get; set; }
        public string parent { get; set; }
        public string text { get; set; }
    }

    public class AadharValidateBasic
    {
        public string Name { get; set; }
        public string DOB { get; set; }
        public string DOBSHOW { get; set; }
        public string RollNo { get; set; }
        public string StudentId { get; set; }
        public string Gender { get; set; }
        public string AadharNo { get; set; }
    }
    public class AadharValidate
    {
       public string AadharNo { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
    }
    public class AadharValidateResponse
    {
        public string ret { get; set; }
        public string code { get; set; }
        public string txn { get; set; }
        public string ts { get; set; }
        public string err { get; set; }
        public string errdesc { get; set; }
        public string rrn { get; set; }
        public string REF { get; set; }
        public string responseXML { get; set; }
    }
}