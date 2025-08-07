using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class CourseContentLink
    {
        public CourseContentLink(string assignmentId, string link, string caption, string isNew, string type)
        {
            AssignmentId = assignmentId;
            Link = link;
            Caption = caption;
            IsNew = isNew;
            Type = type;
        }
        public CourseContentLink()
        {
            
        }
        public string AssignmentId { get; set; }
        public string Link { get; set; }
        public string Caption { get; set; }
        public string IsNew { get; set; }
        public string Type { get; set; }
    }
}