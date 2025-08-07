using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class TimeTable
    {
        public string EmpName { get; set; }
        public string ClassType { get; set; }
        public string RoomNo { get; set; }
        public string Building { get; set; }
        public string LecNo { get; set; }
        public string LecDate { get; set; }
        public string LecStatus { get; set; }
        public string SuCode { get; set; }
        public string SuName { get; set; }
        public string LecType { get; set; }
        public string LecTime { get; set; }
        public string Combine { get; set; }
        public string InLec{ get; set; }
        public string LecDay { get; set; }
        public string HiglightDay { get; set; }
        public string Mode { get; set; }
    }
    public class TimeTableNew
    {
        public string[] EmpName { get; set; }
        public string[] ClassType { get; set; }
        public string[] RoomNo { get; set; }
        public string[] Building { get; set; }
        public string[] LecNo { get; set; }
        public string[] LecDate { get; set; }
        public string[] LecStatus { get; set; }
        public string[] SuCode { get; set; }
        public string[] SuName { get; set; }
        public string[] LecType { get; set; }
        public string[] LecTime { get; set; }
        public string[] Combine { get; set; }
        public string InLec { get; set; }
        public string LecDay { get; set; }
    }
}