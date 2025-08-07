using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class NotesProgres
    {
        public long Id { get; set; }
        public string referenceID { get; set; }
        public string pauseTime { get; set; }
        public string pptTime { get; set; }
        public string pdfTime { get; set; }
        public string subjectCode { get; set; }
        public string topicCode { get; set; }
        public string University_roll_no { get; set; }
        public string total_pdf_page { get; set; }
        public string total_ppt_page { get; set; }
    }
}