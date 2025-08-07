using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class PhdMarksheet
    {
        public string EncId { get; set; }
        public string Id { get; set; }
        public string Year { get; set; }
        public string UploadedOn { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }
        public string ActionOn { get; set; }
    }
    public class BackSummerPbUfm
    {
        public int PB { get; set; }
        public int UFM { get; set; }
        public int Summer { get; set; }
        public int BackLock { get; set; }
        public int YB { get; set; }
    }
    public class covid
    {
        public string Id { get; set; }
        public string Dose { get; set; }
        public string DoseDate { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }
        public string VerifyStatus { get; set; }
    }
    public class NoticeP
    {
        public string NotiType { get; set; }
        public string Caption { get; set; }
        public string Message { get; set; }
        public string MessageOn { get; set; }
        public string Session { get; set; }
    }
    public class forumList
    {
        public string category { get; set; }
        public string subjectName { get; set; }
        public string title { get; set; }
        public string postedOn { get; set; }
        public string postedBy { get; set; }
        public string endDate { get; set; }
        public string status1 { get; set; }
        public string discription { get; set; }
    }
}