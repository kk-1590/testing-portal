using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using StudentPortalMaterial.MyClass;
using System.Web.Services;
using System.Web.Script.Services;

namespace StudentPortalMaterial.ASP
{
    public partial class PhdScholarPrint : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["Reason"] = "No";
           
            if (Request.QueryString["ReqData"] != null && Request.QueryString["ReqData"].ToString().Length > 0)
            {
                try
                {
                    string ss = Export.DecryptWithoutHour(Request.QueryString["ReqData"].ToString()); //Export.DecryptWithoutHour(Request.QueryString["ReqData"].ToString());
                    HttpContext.Current.Session["FormDetails"] = ss;
                   
                }
                catch (Exception E)
                {
                    Response.Redirect("../Main/Index");
                }
            }
            else
            {
                Response.Redirect("../Main/Index");
            }
        }

      

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static object GetRecord()
        {
            string RMsg = "Sorry! Invalid Operation Call Received";
            string RStatus = "Error";

            object O = new object();
            if (true)
            {
                if (HttpContext.Current.Session["FormDetails"] == null )
                {
                    RStatus = "Error";
                    RMsg = "Sorry! Invalid Data Received During Process.";
                }
                else
                {
                    DataTable dtAuth = ExecuteMe.Select("SELECT AppRole,AuthorityId,`Status`,AppCode,AppName,IFNULL(DATE_FORMAT(AppOn,'%d.%m.%Y %h:%i %p'),'Not Yet') 'Dates',CancelReason,AppType from phd_scholar_authority where ReferenceNo=" + HttpContext.Current.Session["FormDetails"] + " ORDER BY AppLevel,AuthorityId", "Student");
                    List<object> listAuth = new List<object>();
                    foreach (DataRow ARow in dtAuth.Rows)
                    {
                        listAuth.Add(new {
                            EVId = ARow["AuthorityId"].ToString(),
                            Status = ARow["Status"].ToString(),
                            Code = ARow["AppCode"].ToString(),
                            Name = ARow["AppName"].ToString(),
                            On = ARow["Dates"].ToString(),
                            AppType = ARow["AppType"].ToString(),
                            CancelledReason = ARow["CancelReason"].ToString(),
                            AppRole = ARow["AppRole"].ToString(),
                        });
                    }

                    DataTable dt = ExecuteMe.Select("SELECT TotalActualDays,TotalDays,ActualSalary,TotalDeduct,TotalPayable,Designation,TotalWorkingDays,TotalSalary,DATE_FORMAT(UploadedOn,'%d.%m.%Y') 'UOn',A.`Name`,A.ForMonthName,A.ForYear,A.`Status`,A.Department,B.RNo,B.MobS,B.MEmail,A.Type,A.ExperimentPerformed,A.Progress FROM phd_scholar_progress A,registrations B WHERE A.StudentID=B.ID AND A.Id=" + HttpContext.Current.Session["FormDetails"] + "", "Student");
                    List<object> list = new List<object>();
                    list.Add(new {
                        Days = Convert.ToInt32(dt.Rows[0]["TotalWorkingDays"].ToString()),
                        Salary = dt.Rows[0]["TotalSalary"],
                        Name =dt.Rows[0]["Name"],
                        ForMonthName = dt.Rows[0]["ForMonthName"],
                        ForYear = dt.Rows[0]["ForYear"],
                        Status = dt.Rows[0]["Status"],
                        Department = dt.Rows[0]["Department"],
                        Designation = dt.Rows[0]["Designation"],
                        RNo = dt.Rows[0]["RNo"],
                        MobS = dt.Rows[0]["MobS"],
                        MEmail = dt.Rows[0]["MEmail"],
                        Type = dt.Rows[0]["Type"],
                        ExperimentPerformed = dt.Rows[0]["ExperimentPerformed"],
                        Progress = dt.Rows[0]["Progress"]  ,
                        UOn = dt.Rows[0]["UOn"],
                        TotalDays = Convert.ToInt32(dt.Rows[0]["TotalDays"].ToString()),
                        ActualSalary = dt.Rows[0]["ActualSalary"],
                        TotalDeduct = dt.Rows[0]["TotalDeduct"],
                        TotalPayable = dt.Rows[0]["TotalPayable"] ,
                        TotalActualDays =Convert.ToInt32(dt.Rows[0]["TotalActualDays"].ToString()),
                        Authority = listAuth,
                    });

                    dt = ExecuteMe.Select("SELECT EntryType,Module,Description,Title,ModuleSt,Session,Taken,LecType,Subject FROM phd_scholar_progress_details WHERE MasterId=" + HttpContext.Current.Session["FormDetails"] + "", "Student");
                    List<object> listRes = new List<object>();
                    foreach (DataRow item in dt.Rows)
                    {
                        listRes.Add(new {
                            EntryType=item["EntryType"],
                            Module = item["Module"],
                            Description = item["Description"],
                            Title = item["Title"],
                            ModuleSt = item["ModuleSt"],
                            Session= item["Session"],
                            Taken = item["Taken"],
                            LecType = item["LecType"],
                            Subject = item["Subject"],
                        });
                    }


                    return (new { RStatus = "Success", RMsg = "Success", Basic = list,Research=listRes });
                }
            }
            else
            {
                RStatus = "Error";
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Continue.";
            }

            return (new { RStatus = RStatus, RMsg = RMsg });
        }
    }
}