using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class EventCalender
    {
        public string Caption { get; set; }
        public string Message { get; set; }
        public string Department { get; set; }
        public string Venue { get; set; }
        public string EventType { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public string RelatedPN { get; set; }
        public string RelatedPE { get; set; }
    }
}