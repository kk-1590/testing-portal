using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.ModelParam
{
    public class ChangePass
    {
        public string userid { get; set; }
        public string oldpass { get; set; }
        public string newpass { get; set; }
        public string conpass { get; set; }
    }
    public class OtherState
    {
        public string state { get; set; }
        public string district { get; set; }
        public string person { get; set; }
        public string contact { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
    }
    public class scholar {
        public string session { get; set; }
        public string category { get; set; }
        public string form { get; set; }
        public string regno { get; set; }
        public string stage { get; set; }
        public string prebAmount { get; set; }
        public string bankName { get; set; }
        public string accNo { get; set; }
        public string ifsc { get; set; }
        public string branch { get; set; }
        public string remark { get; set; }
    }
    public class MyParameter {
        public string P1 { get; set; }
        public string P2 { get; set; }
        public string P3 { get; set; }
        public string P4 { get; set; }
        public string P5 { get; set; }


    }
    public class SportIndent {
        public string item { get; set; }
        public string issued { get; set; }
        public string id { get; set; }
        public string code { get; set; }
        public string category { get; set; }
        public string name { get; set; }
        public string unit { get; set; }
    } 
}