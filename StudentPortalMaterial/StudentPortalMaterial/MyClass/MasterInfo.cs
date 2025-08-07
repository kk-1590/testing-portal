using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial
{
    internal class MasterInfo
    {
        public UserInfo User { get; set; }

        public MasterInfo(string studentId)
        {
            User = Export.GetUserDetails(studentId);

            if (User == null)
                Export.RedirectToHome();

            InitSession(User);
        }

        public void UpdateSessions()
        {
            InitSession(this.User);
        }

        private void InitSession(UserInfo user)
        {
            SetSessionValue("StudentSessionMapping", user);
        }

        private string GetSessionValue(string propertyName)
        {
            if (HttpContext.Current.Session != null && HttpContext.Current.Session[propertyName] != null)
                return HttpContext.Current.Session[propertyName].ToString();

            return string.Empty;
        }
        private bool SetSessionValue(string propertyName, object value)
        {
            if (HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session[propertyName] = value;

                return true;
            }

            return false;
        }
    }
    public class UserInfo {
        public string Name { get; private set; }
        public string StudentID { get; private set; }
        public string NewStudentID { get; private set; }
        public string UniversityRollNo { get; private set; }
        public string GLARegNo { get; private set; }
        public string FatherName { get; private set; }
        public string Course { get; private set; }
        public string Branch { get; private set; }
        public string Tag { get; private set; }
        public string CourseCode { get; private set; }
        public string CampusName { get; private set; }
        public string CampusCode { get; private set; }
        public string Semester { get; private set; }
        public string Section { get; private set; } = string.Empty;
        public string SemType { get; private set; }
        public string AdmitMode { get; private set; }
        public string LibCode { get; private set; }
        public string LoginType { get; private set; }
        public string AdmissionSession { get; private set; }
        public string AdmissionOffice { get; private set; }
        public string PhotoUrl { get; private set; }
        public string Details { get; set; }
        public string LockMe { get; set; }
        public string RegirectTo { get; set; }
        public List<SiteUrl> SiteUrls { get; set; }
    }
    public class SiteUrl
    {
        public string Tag { get; set; }
        public string Site { get; set; }

        SiteUrl(string  tag,string  site) {
            this.Tag = tag;
            this.Site = site;
        }
    }
}