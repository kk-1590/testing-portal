using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class BookMeetingDetails
    {
        public string Reason { get; set; }
        public string MeetId { get; set; }
        public string RefId { get; set; }
        public string MeetingOn { get; set; }
        public string MeetingTime { get; set; }
        public string Purpose { get; set; }
        public string InitBy { get; set; }
        public string InitOn { get; set; }
        public string CntPerName { get; set; }
        public string CntPerCnt { get; set; }
        public string MeetWith { get; set; }
        public string MeetWithDesg { get; set; }
        public string Status { get; set; }
        public string RecBy { get; set; }
        public string RecStatus { get; set; }
        public string RecOn { get; set; }
        public string CntPerId { get; set; }
        public string AppBy { get; set; }
        public string AppStatus { get; set; }
        public string AppOn { get; set; }
        public string AC { get; set; }
    }
}