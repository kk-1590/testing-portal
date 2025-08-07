using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using StudentPortalMaterial.MyClass;

namespace StudentPortalMaterial
{
    public class ApplicationSession
    {
        public Application ApplicationCode { get; private set; }
        public int CampusCode { get; private set; }
        public DateTime FromDate { get; private set; }
        public DateTime ToDate { get; private set; }
        public string CurrentSession { get; private set; }
        public bool IsActive { get; private set; }
        public string AdmissionSubSessionM { get; set; }

        public ApplicationSession(Application ApplicationCode, int CampusCode, DateTime FromDate, DateTime ToDate, string CurrentSession, bool IsActive,string admissionSubSession)
        {
            this.ApplicationCode = ApplicationCode;
            this.CampusCode = CampusCode;
            this.FromDate = FromDate;
            this.ToDate = ToDate;
            this.CurrentSession = CurrentSession;
            this.IsActive = IsActive;
            this.AdmissionSubSessionM = admissionSubSession;
        }
    }

    public class MetaData
    {
        protected static List<ApplicationSession> ApplicationSessions { get; private set; }

        public MetaData()
        {
            InitApplicationSessions();
        }

        private static void InitApplicationSessions()
        {
            ApplicationSessions = new List<ApplicationSession>();

            var dataTable = ExecuteMe.Select(SQL.SQL_APPLICATION_SESSION, Connection.Attendance.ToString());

            foreach (DataRow row in dataTable.Rows)
            {
                var applicationCode = Application.AMS;

                Enum.TryParse(row["ApplicationCode"].ToString(), out applicationCode);

                var isActive = ConvertData.ToBool(row["IsActive"]);

                ApplicationSessions.Add(
                    new ApplicationSession(applicationCode, ConvertData.ToInt(row["CampusCode"]), DateTime.MinValue, DateTime.MinValue, row["CurrentSession"].ToString(), isActive, row["AdmissionSubSession"].ToString())
                    );
            }
        }
    }

    public class MetaDataExtensions : MetaData
    {
        public static string GetCurrentSession(Application application, int campusCode,string admissionSubSession)
        {
            var applicationSession = ApplicationSessions.Where(r => r.ApplicationCode == application && r.IsActive && r.CampusCode == campusCode && r.AdmissionSubSessionM==admissionSubSession).LastOrDefault();

            return applicationSession != null ? applicationSession.CurrentSession.ToString() : string.Empty;
        }

        public static List<ApplicationSession> GetCurrentSession(int campusCode)
        {
            var applicationSession = ApplicationSessions.Where(r => r.IsActive && r.CampusCode == campusCode).Select(x => x).ToList();

            return applicationSession.Count > 0 ? applicationSession : null;
        }

        public void InitStudentSessions()
        {
            var campusCode = 0;

            if (!(HttpContext.Current.Session["Campus"] == null || string.IsNullOrWhiteSpace(HttpContext.Current.Session["Campus"].ToString()) || HttpContext.Current.Session["Campus"].ToString().Split('#').Length != 2))
                campusCode = ConvertData.ToInt(HttpContext.Current.Session["Campus"].ToString().Split('#')[1]);

            if (campusCode <= 0)
            {
                return;
            }

            if (HttpContext.Current.Session["AdmissionSubSession"]==null || string.IsNullOrEmpty(HttpContext.Current.Session["AdmissionSubSession"].ToString()))
            {
                return;
            }


            foreach (var row in ApplicationSessions.Where(p => p.CampusCode == campusCode && p.IsActive && p.AdmissionSubSessionM== HttpContext.Current.Session["AdmissionSubSession"].ToString()))
                HttpContext.Current.Session[row.ApplicationCode.ToString()] = row.CurrentSession;
        }
    }
}