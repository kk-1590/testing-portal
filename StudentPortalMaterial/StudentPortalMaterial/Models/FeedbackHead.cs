using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class FeedbackHead
    {
        public string Session { get; set; }
        public string FeedbackId { get; set; }
        public string FeedbackName { get; set; }
        public string Addon { get; set; }
        public string Done { get; set; }
        public string Doneon { get; set; }
    }
}