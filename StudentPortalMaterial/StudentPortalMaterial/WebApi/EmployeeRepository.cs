using AjaxControlToolkit;
using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using DocumentFormat.OpenXml.Spreadsheet;
using iTextSharp.text;
using Microsoft.Owin;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Ocsp;
using StudentPortalMaterial.Controllers;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.DynamicData;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using static Antlr.Runtime.Tree.TreeWizard;

namespace StudentPortalMaterial.WebApi
{
    public class EmployeeRepository
    {
        public static GridView GridView1 = new GridView();

        public static DateTime TermLock()
        {
            DataTable dtrule = ExecuteMe.Select("Select DATE_FORMAT(LockDate,'%m/%d/%Y') from term_lock where status='Activated'", Connection.Attendance.ToString());
            return Convert.ToDateTime(dtrule.Rows[0][0].ToString(), new CultureInfo("en-US"));
        }

        public static bool OverallLock()
        {
            DataTable dtrule = ExecuteMe.Select("Select attendancemodify from barriers where attendancemodify='Activated'", Connection.Attendance.ToString());
            if (dtrule.Rows.Count <= 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static DateTime gapdays()
        {
            int cnt = 0;
            string yx = DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-" + DateTime.Now.Day.ToString().PadLeft(2, '0');
            int extra = 0;
            while (true)
            {
                DataTable dth1 = ExecuteMe.Select("Select distinct `Date` from holiday_calender where Date=DATE(SUBDATE('" + yx + "',INTERVAL " + (cnt + 1) + " DAY))", Connection.Attendance.ToString());
                if (dth1.Rows.Count <= 0)
                {
                    break;
                }
                else
                {
                    extra++;
                }
                cnt++;
            }

            string y2 = DateTime.Now.AddDays(-extra - 1).Year.ToString(), m2 = DateTime.Now.AddDays(-extra - 1).Month.ToString(), d2 = DateTime.Now.AddDays(-extra - 1).Day.ToString();

            DataTable dtdys = ExecuteMe.Select("Select * from gap_days ", Connection.Attendance.ToString());

            DateTime DatePicker1 = DateTime.Now.AddDays(-(Convert.ToInt32(dtdys.Rows[0][0].ToString())) + extra - 1);
            string y = DatePicker1.Year.ToString(), m = DatePicker1.Month.ToString(), d = DatePicker1.Day.ToString();


            DataTable dth = ExecuteMe.Select("Select distinct `Date` from holiday_calender where Date>= '" + y + "-" + m + "-" + d + "' And Date<= '" + y2 + "-" + m2 + "-" + d2 + "'", Connection.Attendance.ToString());

            DateTime ExtraDtm = DateTime.Now.Date.AddDays(-(Convert.ToInt32(dtdys.Rows[0][0].ToString()) + extra - 1 + dth.Rows.Count));

            cnt = 0;
            string yx2 = ExtraDtm.Year.ToString() + "-" + ExtraDtm.Month.ToString().PadLeft(2, '0') + "-" + ExtraDtm.Day.ToString().PadLeft(2, '0');
            int extra2 = 0;
            while (true)
            {
                DataTable dth1 = ExecuteMe.Select("Select distinct `Date` from holiday_calender where Date=DATE(SUBDATE('" + yx2 + "',INTERVAL " + (cnt) + " DAY))", Connection.Attendance.ToString());

                if (dth1.Rows.Count <= 0)
                {
                    break;
                }
                else
                {
                    extra2++;
                }
                cnt++;
            }

            return DateTime.Now.Date.AddDays(-(Convert.ToInt32(dtdys.Rows[0][0].ToString()) + extra2 + extra - 1 + dth.Rows.Count));
        }
        protected int howmanydays(DateTime fromdate)
        {
            DataTable dtdys = ExecuteMe.Select("Select * from gap_days ", Connection.Attendance.ToString());

            DateTime DatePicker1 = fromdate.AddDays(-(Convert.ToInt32(dtdys.Rows[0][0].ToString()) - 1));
            string y = DatePicker1.Year.ToString(), m = DatePicker1.Month.ToString(), d = DatePicker1.Day.ToString();
            string y2 = fromdate.Year.ToString(), m2 = fromdate.Month.ToString(), d2 = fromdate.Day.ToString();
            DataTable dth = ExecuteMe.Select("Select distinct `Date` from holiday_calender where Date>= '" + y + "-" + m + "-" + d + "' And Date<= '" + y2 + "-" + m2 + "-" + d2 + "'", Connection.Attendance.ToString());

            int extra = 0;
            int cnt = 0;

            while (true)
            {
                DataTable dth1 = ExecuteMe.Select("Select distinct `Date` from holiday_calender where `Date`=DATE(SUBDATE('" + y + "-" + m + "-" + d + "',INTERVAL " + (cnt + 1) + " DAY))", Connection.Attendance.ToString());

                if (dth1.Rows.Count <= 0)
                {
                    break;
                }
                else
                {
                    extra++;
                }
                cnt++;
            }

            return (Convert.ToInt32(dtdys.Rows[0][0].ToString()) - 1 + extra + dth.Rows.Count);
        }

        public static string checktiming(string date, string category, string secid, string batch_id, string lecno, out string details, out bool nextcheck, out string nextchecktype, out string MinCheck)
        {
            MinCheck = "-1";
            string msg = "", q = "";
            details = "";
            DataTable dthrchk = ExecuteMe.Select("Select CAST(DATE_FORMAT(UpdatedOn,'%d %b, %Y %h:%i %p') as CHAR) 'LastUpdate',Lecture_ID from lecture_master where Batch_ID='" + batch_id + "' And Lecture_Date=DATE('" + date + "') and Lecture_No=" + lecno, Connection.Attendance.ToString());

            if (dthrchk.Rows.Count > 0)
            {
                details = "Last Updated : " + dthrchk.Rows[0][0].ToString();
                nextcheck = false;
                nextchecktype = "N";
                msg = "U";
            }
            else
            {
                q = "Select DISTINCT IF('" + date + "'>now(),'F','N') 'Status' from timetableinfobase";
                DataTable dt_11 = ExecuteMe.Select(q, Connection.Attendance.ToString());

                if (dt_11.Rows.Count > 0 && dt_11.Rows[0][0].ToString() == "F")
                {
                    nextcheck = false;
                    nextchecktype = "F";
                    msg = "F";
                }
                else
                {
                    q = "Select  IF(DATE_ADD('" + date + "',INTERVAL -1 MINUTE)>now(),'F',IF(TIMEDIFF(now(),DATE_ADD('" + date + "',INTERVAL -1 MINUTE))<=AllowedTill,'O','E')) 'Status',AllowedTill from timetableinfobase where Type='" + category + "' And `Status`='Active';";
                    DataTable dt = ExecuteMe.Select(q, Connection.Attendance.ToString());

                    if (dt.Rows.Count > 0)
                    {
                        MinCheck = dt.Rows[0]["AllowedTill"].ToString().ToUpper();
                        msg = dt.Rows[0]["Status"].ToString().ToUpper();
                        if (dt.Rows[0]["Status"].ToString().ToUpper() == "E")
                        {
                            string[] splt = batch_id.Split('#');
                            string conds = "";
                            {
                                conds = "Status='Open' And (CourseId='" + splt[0] + "' OR CourseId='" + splt[0] + "#" + splt[1] + "' OR CourseId='" + splt[0] + "#" + splt[1] + "#" + splt[2] + "' OR CourseId = '" + splt[0] + "#" + splt[1] + "#" + splt[2] + "#" + splt[3] + "' OR CourseId = '" + batch_id + "')";
                            }
                            q = "Select * from time_locks where  " + conds;
                            DataTable dt1 = ExecuteMe.Select(q, Connection.Attendance.ToString());

                            if (dt1.Rows.Count > 0)
                            {
                                MinCheck = "-1";
                                nextcheck = true;
                                nextchecktype = "F";
                            }
                            else
                            {
                                nextcheck = true;
                                nextchecktype = "P";
                            }
                        }
                        else
                        {
                            nextcheck = false;
                            nextchecktype = "F";
                        }
                    }
                    else
                    {
                        nextcheck = true;
                        nextchecktype = "F";
                        msg = "O";
                    }
                }
            }
            return msg;
        }
        public static string allowedtill(string empcode, string batchid, string sqldate, string lecno, out string details1, string nextchecktype, string overlock, DateTime termlock, string allowtillParam)
        {
            string[] dats = sqldate.Split('-');
            DateTime dtm = new DateTime(Convert.ToInt32(dats[0]), Convert.ToInt32(dats[1]), Convert.ToInt32(dats[2]));

            string[] allowTillDats = allowtillParam.Split('-');
            DateTime allowTillDT= new DateTime(Convert.ToInt32(allowTillDats[0]), Convert.ToInt32(allowTillDats[1]), Convert.ToInt32(allowTillDats[2]));
            details1 = "";

            if (nextchecktype == "F")
            {
                if (dtm > DateTime.Now.Date)
                {
                    return "Future";
                }

                if (overlock == "Y")
                {
                    return "Lock";
                }
                if (dtm < Convert.ToDateTime(termlock))
                {
                    return "Lock";
                }
                if (dtm < allowTillDT)
                {
                    string[] splt = batchid.Split('#');
                    string conds = "";
                    if (splt[4] == "All")
                    {
                        conds = "And (Course_Code='" + splt[0] + "' OR Course_Code='" + splt[0] + "#" + splt[1] + "#" + splt[2] + "$Section" + "' OR Course_Code = '" + batchid.Replace("#All", "") + "$Register'  OR Course_Code = '" + batchid + "$Batch')";
                    }
                    else
                    {
                        conds = "And (Course_Code='" + splt[0] + "' OR Course_Code='" + splt[0] + "#" + splt[1] + "#" + splt[2] + "$Section" + "' OR Course_Code = '" + splt[0] + "#" + splt[1] + "#" + splt[2] + "#" + splt[3] + "$Register'  OR Course_Code = '" + batchid + "$Batch')";
                    }

                    DataTable dthrchk = ExecuteMe.Select("Select * from rule where Status='Deactivated' " + conds, Connection.Attendance.ToString());

                    if (dthrchk.Rows.Count > 0)
                    {
                        return "Lock Open";
                    }
                    else
                    {
                        string tmp = "Select * from employee_token_for_attendance where Batch_ID = '" + batchid + "' And Employee_ID = '" + empcode + "' And Lecture_Date = '" + sqldate + "' And Status = 'N' And Date_of_token=DATE(now())  And Category='Upload Attendance By Faculty'";
                        DataTable dtcnt = ExecuteMe.Select(tmp, Connection.Attendance.ToString());
                        if (dtcnt.Rows.Count > 0)
                        {
                            return "Token Open";
                        }
                    }
                }
                else
                {
                    return "Fine";
                }
                {

                }
                return "Lock";
            }
            else
            {
                if (overlock == "Y")
                {
                    return "Lock";
                }
                if (dtm < Convert.ToDateTime(termlock))
                {
                    return "Lock";
                }
                {
                    string[] splt = batchid.Split('#');
                    string conds = "";
                    if (splt[4] == "All")
                    {
                        conds = "And (Course_Code='" + splt[0] + "' OR Course_Code='" + splt[0] + "#" + splt[1] + "#" + splt[2] + "$Section" + "' OR Course_Code = '" + batchid.Replace("#All", "") + "$Register'  OR Course_Code = '" + batchid + "$Batch')";
                    }
                    else
                    {
                        conds = "And (Course_Code='" + splt[0] + "' OR Course_Code='" + splt[0] + "#" + splt[1] + "#" + splt[2] + "$Section" + "' OR Course_Code = '" + splt[0] + "#" + splt[1] + "#" + splt[2] + "#" + splt[3] + "$Register'  OR Course_Code = '" + batchid + "$Batch')";
                    }

                    DataTable dthrchk = ExecuteMe.Select("Select * from rule where Status='Deactivated' " + conds, Connection.Attendance.ToString());

                    if (dthrchk.Rows.Count > 0)
                    {
                        return "Lock Open";
                    }
                    else
                    {
                        string tmp = "Select * from employee_token_for_attendance where Batch_ID = '" + batchid + "' And Employee_ID = '" + empcode + "' And Lecture_Date = '" + sqldate + "' And Status = 'N' And Date_of_token=DATE(now())  And Category='Upload Attendance By Faculty'";
                        DataTable dtcnt = ExecuteMe.Select(tmp, Connection.Attendance.ToString());
                        if (dtcnt.Rows.Count > 0)
                        {
                            return "Token Open";
                        }
                    }
                }
                return "Lock";
            }
        }
        public static bool CheckDOJLeaveEtc(string empcode, string dt, out string msg)
        {
            DataTable DOJCheck = ExecuteMe.Select("Select checkempdoj,checkempleave from barriers", Connection.Attendance.ToString());

            msg = "";
            //DOJ & Left
            if (DOJCheck.Rows[0]["checkempdoj"].ToString().ToUpper() != "NO")
            {
                DataTable D = ExecuteMe.Select("Select IF(doj>'" + dt + "',CONCAT('Joined On ',CAST(DATE_FORMAT(doj,'%d.%m.%Y')  as CHAR)),IF(`status`='INACTIVE' And enddate is not NULL And enddate<'" + dt + "',CONCAT('Left On ',CAST(DATE_FORMAT(enddate,'%d.%m.%Y') as CHAR)),'')) 'Remark' from salary_management.emp_master where employee_code='" + empcode + "'", Connection.Salary.ToString());
                if (D.Rows.Count > 0 && D.Rows[0][0].ToString().Length > 0)
                {
                    msg = D.Rows[0][0].ToString();
                    return true;
                }
            }


            //Leave Pending & Approved
            if (DOJCheck.Rows[0]["checkempleave"].ToString().ToUpper() != "NO")
            {
                DataTable D = ExecuteMe.Select("Select CAST(CONCAT('On ',LeaveType,' : ',CAST(DATE_FORMAT(LeaveFrom,'%d.%m.%Y')  as CHAR),' - ',CAST(DATE_FORMAT(LeaveTo,'%d.%m.%Y')  as CHAR)) as CHAR) 'Msg' from salary_management.leaveentries_approval where Employee_Code = '" + empcode + "' And LeaveFrom<= '" + dt + "' And '" + dt + "' <= LeaveTo And LeaveStatus = 'FullDay' And `Status` in ('Pending','Approved') And LeaveTypeId!= 18;", Connection.Salary.ToString());
                if (D.Rows.Count > 0)
                {
                    msg = D.Rows[0][0].ToString();
                    return true;
                }
                else
                {
                    //Leave Direct Entry
                    D = ExecuteMe.Select("Select CAST(CONCAT('On ',LeaveType,' : ',CAST(DATE_FORMAT(LeaveFrom,'%d.%m.%Y')  as CHAR),' - ',CAST(DATE_FORMAT(LeaveTo,'%d.%m.%Y')  as CHAR)) as CHAR) 'Msg' from salary_management.leaveentries where Employee_Code = '" + empcode + "' And LeaveFrom<= '" + dt + "' And '" + dt + "' <= LeaveTo And LeaveStatus = 'FullDay' And LeaveType!= 'SRL';", Connection.Salary.ToString());
                    if (D.Rows.Count > 0)
                    {
                        msg = D.Rows[0][0].ToString();
                        return true;
                    }
                }
            }
            return false;
        }
        public static List<EmployeeTimeTable> FacultyTimeTable(string FacultyCode, string DateFrom, string DateTo)
        {
            FacultyCode = FacultyCode.Trim().ToUpper();
            List<EmployeeTimeTable> employeeTimeTable = new List<EmployeeTimeTable>();

            if (string.IsNullOrEmpty(FacultyCode) || string.IsNullOrEmpty(DateFrom))
            {
                return employeeTimeTable;
            }
            else
            {
                if (FacultyCode.Trim().Length < 4 && DateFrom.ToString().Length != 10)
                {
                    return employeeTimeTable;
                }

                try
                {
                    string[] dd = DateFrom.Split('-');
                    DateTime ddtm = new DateTime(Convert.ToInt32(dd[0]), Convert.ToInt32(dd[1]), Convert.ToInt32(dd[2]));
                }
                catch (Exception E)
                {
                    return employeeTimeTable;
                }

                string query = "Select * from employee_master A, user_login B where Employee_ID=B.User_Id And A.Employee_ID='" + FacultyCode + "' And `Status`='Activated'";
                DataTable dt11 = ExecuteMe.Select(query, Connection.Attendance.ToString());
                if (dt11.Rows.Count <= 0)
                {
                    return employeeTimeTable;
                }
            }

            string overlock = OverallLock() ? "Y" : "N";
            DateTime termlock = TermLock();
            DateTime lastdate = gapdays();
            string AllowedTillDate = lastdate.Year + "-" + lastdate.Month + "-" + lastdate.Day;

            string[] Status = { "Lock", "Uploaded", "Lock Open", "Token Open", "Fine", "Future", "Leave" };
            string[] colors = { "#fcf8e3", "#fcf8e3", "#fcf8e3", "#fcf8e3", "#fcf8e3", "#fcf8e3", "#fcf8e3" };
            string[] forecolors = { "#f56954", "#00a65a", "#f39c12", "#00c0ef", "#8a6d3b", "#BB8FCE", "#FF1493" };

            bool AllowOfflineUpload = Export.BarrierStatus("allowofflineupload");
            bool AllowOfflineUploadZoom = Export.BarrierStatus("allowofflineuploadzoom");
            DataTable dtl = new DataTable();
            dtl.Columns.Add("Id");
            dtl.Columns.Add("SubCode");
            dtl.Columns.Add("Type");
            dtl.Columns.Add("BatchId");
            dtl.Columns.Add("LectureNo");

            dtl.Columns.Add("LectureDate");
            dtl.Columns.Add("LectureTime");
            dtl.Columns.Add("UploadStatus");
            dtl.Columns.Add("LockStatus");
            dtl.Columns.Add("Color");
            dtl.Columns.Add("Disp");
            dtl.Columns.Add("Engaged");
            dtl.Columns.Add("Building");
            dtl.Columns.Add("RoomNo");
            dtl.Columns.Add("ClassType");
            dtl.Columns.Add("Course");

            string q = "Select id,DATE_FORMAT(start_date,'%b %d, %Y %h:%i %p') 'mystart',sectionid,extra2 as 'course',task,extra6 as 'batch',batchid,extra3 as 'subcode',extra4 as 'subname',batchid,CAST(DAYNAME(start_date) as CHAR) 'thisday',employeename,buildingname,roomno,DATE_FORMAT(start_date,'%Y-%m-%d %H:%i:%s') 'LecTime',IF(extra5='Lec','Lecture',IF(extra5='Tut','Tutorial','Laboratory')) as 'classtype',lectureno,TRIM(SUBSTRING_INDEX(extra1,' - ',1)) 'StartTime',TRIM(SUBSTRING_INDEX(extra1,' - ',-1)) 'EndTime',CAST(DATE_FORMAT(start_date,'%Y-%m-%d') as CHAR) 'ForDate',CONCAT(extra2,'(',SUBSTRING_INDEX(sectionid,'#',-1),') at ',TRIM(SUBSTRING_INDEX(extra1,'-',1)),' / ',classmode ) 'Disp',IFNULL(extra7,'No') 'Engaged',CAST(DATE_FORMAT(start_date,'%Y-%m-%d %H:%i:%s') as CHAR) 'LecTime',extra1,ZoomMeetingId,IF(DATE(start_date)<DATE(now()),'Y','N') 'IsPast' from mytimetable where employeeid='" + FacultyCode.ToString() + "' And end_date>='" + DateFrom + "' and end_date<='" + DateTo + "' And batchid like '%#%' Order by start_date,batchid;";
            DataTable dt = ExecuteMe.Select(q, Connection.Attendance.ToString());

            DataTable dtTopic = ExecuteMe.Select("Select DISTINCT Module,Topics,Course_Code,Semester,Subject_Code,Subtopics from section_ldp A,campus_session_mapping B where A.CampusCode=B.CampusCode AND A.`Session`=B.CurrentSession AND B.IsActive=1 AND B.ApplicationCode=0 and B.AdmissionSubSession='Summer' AND Parentkey = '-1'  order by Module,MyOrder,UpdatedOn;", Connection.Attendance.ToString());

            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    DataRow DR = dtl.NewRow();
                    DR[0] = dt.Rows[k]["id"].ToString();
                    DR[1] = dt.Rows[k]["subcode"].ToString();
                    DR[2] = dt.Rows[k]["batch"].ToString();
                    DR[3] = dt.Rows[k]["batchid"].ToString();
                    DR[4] = dt.Rows[k]["lectureno"].ToString();

                    DR[5] = dt.Rows[k]["ForDate"].ToString();
                    DR[6] = dt.Rows[k]["extra1"].ToString();
                    DR[10] = dt.Rows[k]["Disp"].ToString();
                    DR[11] = dt.Rows[k]["Engaged"].ToString();
                    DR[12] = dt.Rows[k]["buildingname"].ToString();
                    DR[13] = dt.Rows[k]["roomno"].ToString();
                    DR[14] = dt.Rows[k]["classtype"].ToString();
                    DR[15] = dt.Rows[k]["course"].ToString();

                    string MinCheck = "-1";
                    string det = "";
                    bool nextcheck = true;
                    string nextchecktype = "F";
                    string stat = checktiming(dt.Rows[k]["LecTime"].ToString(), dt.Rows[k]["classtype"].ToString(), dt.Rows[k]["sectionid"].ToString(), dt.Rows[k]["batchid"].ToString(), dt.Rows[k]["lectureno"].ToString(), out det, out nextcheck, out nextchecktype, out MinCheck);

                    //msg= U,O,F,E
                    if (nextcheck == true)
                    {
                        // 15-Min Case Disabled 
                        stat = allowedtill(FacultyCode, dt.Rows[k]["batchid"].ToString(), dt.Rows[k]["ForDate"].ToString(), dt.Rows[k]["lectureno"].ToString(), out det, nextchecktype, overlock, termlock, AllowedTillDate);
                    }
                    else
                    {
                        // Future, 15-Min OK, Uploaded
                        if (stat == "U")
                        {
                            stat = "Uploaded";
                            DR[7] = "Uploaded";
                            DR[8] = "Locked";
                            DR[9] = "Green";
                        }
                        if (stat == "O")
                        {
                            stat = "Fine";
                            DR[7] = "Not Uploaded";
                            DR[8] = "UnLocked";
                            DR[9] = "Red";
                        }
                        if (stat == "F")
                        {
                            stat = "Future";
                            DR[7] = "Future";
                            DR[8] = "Locked";
                            DR[9] = "Purple";
                        }
                    }

                    string lvmsg = "";

                    if (stat == "Fine" || stat == "Token Open" || stat == "Lock Open" || stat == "Future")
                    {
                        if (stat == "Fine" || stat == "Token Open" || stat == "Lock Open")
                        {
                            bool OnLeave = CheckDOJLeaveEtc(FacultyCode, DateFrom, out lvmsg);
                            if (OnLeave)
                            {
                                stat = "Leave";
                                DR[7] = stat;
                                DR[8] = "Locked";
                                DR[9] = "Red";
                            }
                            else
                            {
                                dt.Rows[k]["id"].ToString();
                                if (dt.Rows[k]["IsPast"].ToString() != "Y" && dt.Rows[k]["ZoomMeetingId"].ToString() != "-1" && dt.Rows[k]["ZoomMeetingId"].ToString() != "")
                                {
                                    DR[7] = "Upload By Zoom (If Class Taken)";
                                    DR[8] = "Locked";
                                    DR[9] = "Red";
                                }
                                else
                                {
                                    if (AllowOfflineUpload == false)
                                    {
                                        DR[7] = "Offline Attendance Mode (Disabled)";
                                        DR[8] = "Locked";
                                        DR[9] = "Red";
                                    }
                                    else
                                    {

                                        if (dt.Rows[k]["ZoomMeetingId"].ToString() != "-1" && dt.Rows[k]["ZoomMeetingId"].ToString() != "" && AllowOfflineUploadZoom == false)
                                        {
                                            DR[7] = "Upload By Zoom (If Class Taken)";
                                            DR[8] = "Locked";
                                            DR[9] = "Red";
                                        }
                                        else
                                        {

                                            if (stat == "Fine" && Export.CheckPrepTableStatus("EnableExact15MinLock") && MinCheck != "-1")
                                            {
                                                DR[0] = DR[0] + "$" + dt.Rows[k]["LecTime"].ToString() + "$" + MinCheck;
                                            }
                                            else
                                            {
                                                DR[0] = DR[0] + "$-1";
                                            }

                                            DR[7] = stat;
                                            DR[8] = "UnLocked";
                                            DR[9] = "Red";
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            DR[7] = "Future";
                            DR[8] = "Locked";
                            DR[9] = "Purple";
                        }
                    }
                    else
                    {
                        if (stat == "Uploaded")
                        {
                            DR[7] = "Uploaded";
                            DR[8] = "Locked";
                            DR[9] = "Green";
                        }
                        else
                        {
                            DR[7] = "Locked";
                            DR[8] = "Locked";
                            DR[9] = "Red";
                        }

                    }

                    DR[9] = forecolors[Array.IndexOf(Status, stat)];
                    if (lvmsg != "")
                    {
                        DR[7] = lvmsg;
                    }
                    dtl.Rows.Add(DR);
                }

                employeeTimeTable = dtl.AsEnumerable().Select(x => new EmployeeTimeTable(x["Id"].ToString(), x["SubCode"].ToString(), x["Type"].ToString(), x["BatchId"].ToString(), x["LectureNo"].ToString(), x["LectureDate"].ToString(), x["LectureTime"].ToString(), x["UploadStatus"].ToString(), x["LockStatus"].ToString(), x["Color"].ToString(), x["Disp"].ToString(), x["Engaged"].ToString(), x["Building"].ToString(), x["RoomNo"].ToString(), x["ClassType"].ToString(), GetTopic(dtTopic, x["BatchId"].ToString()), x["Course"].ToString()) ).ToList();
            }
            return employeeTimeTable;
        }

        public static List<TopicSubTopic> GetTopic(DataTable dt, string batchId)
        {
            List<TopicSubTopic> topicSubTopics = new List<TopicSubTopic>();
            string[] splt = batchId.Split('#');
            if (splt[4] == "All" || splt[4].Contains("T"))
            {
                topicSubTopics = dt.AsEnumerable().Where(x => x["Subject_Code"].ToString() == splt[3] && x["Semester"].ToString() == splt[1] && x["Course_Code"].ToString() == splt[0]).Select(x => new TopicSubTopic(x["Module"].ToString(), x["Topics"].ToString(), x["Subtopics"].ToString())).ToList();
                topicSubTopics.Insert(0, new TopicSubTopic("No Module", "No Topic", "No SubTopic"));
            }
            else
            {
                topicSubTopics.Add(new TopicSubTopic("Laboratory", "Laboratory", "Laboratory"));
            }
            return topicSubTopics;
        }

        #region get time table students
        public static List<LectureWithStudents> GetStudentsByTimeTableId(string empCode,string timeTableId, string batchId)
        {
            List<LectureWithStudents> lectureWithStudents = new List<LectureWithStudents>();
            if (string.IsNullOrEmpty(timeTableId) || string.IsNullOrEmpty(timeTableId))
            {
                return lectureWithStudents;
            }
            else
            {
                string query = "Select * from employee_master A, user_login B where Employee_ID=B.User_Id And A.Employee_ID='" + empCode + "' And `Status`='Activated'";
                DataTable dtCheck = ExecuteMe.Select(query,Connection.Attendance.ToString());
                if(dtCheck.Rows.Count<=0)
                    return lectureWithStudents;

                timeTableId = timeTableId.Split('$')[0];
               
                DataTable BatchList = ExecuteMe.Select("Select id,batchid,task,extra2 'Course',semester,extra1 'Time',DATE_FORMAT(A.start_date,'%d %b,%Y') 'LecDate',CAST(DATE_FORMAT(A.start_date,'%Y-%m-%d') as CHAR) 'ForDate',A.lectureno,A.CampusCode from mytimetable A, (SELECT employeeid, start_date,temp_end from mytimetable where id= '" + timeTableId + "') B where A.start_date = B.start_date And A.employeeid = B.employeeid And `status`='Pending'  And A.temp_end=B.temp_end ORDER BY batchid ;", Connection.Attendance.ToString());
                foreach (DataRow dr in BatchList.Rows)
                {
                    string MyDate = dr["ForDate"].ToString();

                    string[] dd = MyDate.Split('-');
                    DateTime AtDate = new DateTime(Convert.ToInt32(dd[0]), Convert.ToInt32(dd[1]), Convert.ToInt32(dd[2]));

                    var campusCode = 0;
                    var campusName = string.Empty;
                    string[] splt = dr["batchid"].ToString().Split('#');
                    GetSectionCampusCodeAndName((splt[0] + "#" + splt[1] + "#" + splt[2]), out campusCode, out campusName);
                    List<StudentList> students = new List<StudentList>();

                    string q = "Select A.Student_ID,A.Roll_No,Student_FName,SUBSTRING_INDEX(SUBSTRING_INDEX(Batch_ID,'#',3),'#',-1) 'Sec',MRollNo,C.AdmissionSubSession from student_batch A, student_master B, student_semester C where A.Batch_ID='" + dr["batchid"] + "' And A.Student_ID=B.Student_ID And A.Student_ID=C.Student_ID And `Status` in ('Y') ORDER BY Roll_No";
                    DataTable dtStu = ExecuteMe.Select(q, Connection.Attendance.ToString());
                    foreach (DataRow drStu in dtStu.Rows)
                    {
                        string status = GetStudentAdmitType(drStu["Student_ID"].ToString(), MyDate);
                        string colorCode = string.Empty;

                        double att = GetAttendance(dr["batchid"].ToString(), drStu["Student_ID"].ToString(), out colorCode);
                        students.Add(new StudentList
                        {
                            ClassRollNo = drStu["Roll_No"].ToString(),
                            UniRollNo = drStu["MRollNo"].ToString(),
                            Section = drStu["Sec"].ToString(),
                            StudentId = drStu["Student_ID"].ToString(),
                            Name = Export.ToTitle(drStu["Student_FName"].ToString()),
                            Attendance = att,
                            Color= colorCode,
                            RegLock = GetRegStatusOfNotAssignRollNumber(AtDate, drStu["Student_ID"].ToString(), splt[1], splt[0], campusCode.ToString(), drStu["AdmissionSubSession"].ToString()),
                            Status = status.Split('#')[0],
                            EJCompany=(status.Contains("#")? status.Split('#')[1]:string.Empty)
                        });
                    }
                    lectureWithStudents.Add(new LectureWithStudents(dr["task"].ToString(), dr["semester"].ToString(), dr["Course"].ToString(), dr["Time"].ToString(), splt[2], dr["LecDate"].ToString(), dr["ForDate"].ToString(), dr["id"].ToString(), dr["batchid"].ToString(), dr["lectureno"].ToString(), students));
                }
            }
            return lectureWithStudents;
        }

        public static void GetSectionCampusCodeAndName(string sectionID, out int CampusCode, out string CampusName)
        {
            CampusCode = 0;
            CampusName = string.Empty;

            if (string.IsNullOrWhiteSpace(sectionID)) return;

            var dataTable = ExecuteMe.Select("Select B.CampusCode,B.CampusName from classadvisor_section A, campus_master B where A.CampusCode=B.CampusCode and Section_ID ='"+sectionID+"'",Connection.Attendance.ToString());

            if (dataTable.Rows.Count > 0)
            {
                CampusCode = Convert.ToInt32(dataTable.Rows[0]["CampusCode"].ToString());
                CampusName = dataTable.Rows[0]["CampusName"].ToString();
            }
        }
        public static double GetAttendance(string batchId,string studentId,out string colorCode)
        {
           string q = "Select SUM(if(`Status`!='L',`Status`,0)) 'Att',SUM(if(`Status`!='L',Weight,0)) 'Held',ROUND(SUM(if(`Status`!='L',`Status`,0))/SUM(if(`Status`!='L',Weight,0))*100,2) 'Per' from lecture_master A, lecture_attendance B where A.Batch_ID = '" + batchId + "' And A.Lecture_ID=B.Lecture_ID And B.Student_ID='" + studentId + "' ";
            DataTable dtsub = ExecuteMe.Select(q, Connection.Attendance.ToString());
            double attendance = 0.00;
            colorCode = string.Empty;
            if (dtsub.Rows.Count > 0)
            {
                double val = 0.00;
                if (dtsub.Rows[0][1].ToString().Length > 0)
                {
                    double.TryParse(dtsub.Rows[0][2].ToString(), out val);
                    {
                        attendance = val;
                    }
                }
                if (val < 60)
                {
                    colorCode = ColorNameToHtml.GetColorHtmlCode(color.pink.ToString());
                }
                else
                {
                    if (val < 75)
                    {
                        colorCode = ColorNameToHtml.GetColorHtmlCode(color.yellow.ToString());
                    }
                    else
                    {
                        colorCode = ColorNameToHtml.GetColorHtmlCode(color.green.ToString());
                    }
                }
            }

            return attendance;
        }

        public static string GetRegStatusOfNotAssignRollNumber(DateTime AtDate, string studentId,string sem, string courseCode, string campusCode,string admissionSubSession)
        {
            DataTable dtrule = ExecuteMe.Select("Select Registration_Date_Apply from rule where Course_Code='" + courseCode + "' and CampusCode='" + campusCode + "'", Connection.Attendance.ToString());

            if (dtrule.Rows.Count > 0)
            {
                if (dtrule.Rows[0][0].ToString() == "Activated")
                {
                    //Only When Roll No Assigned
                    DataTable RNo = ExecuteMe.Select("SELECT * from glauexam.student_master_exam where Student_ID='" + studentId + "'", Connection.Attendance.ToString());
                    if (RNo.Rows.Count > 0)
                    {
                        
                        DataTable dtsub21 = ExecuteMe.Select("Select DATE_FORMAT(ApprovedOn,'%m/%d/%Y') from student_payment_details A,student_semester B where A.Student_ID=B.Student_ID AND A.Student_ID='"+studentId+"' And ApprovedOn is not NULL And Session=(SELECT CurrentSession FROM gla_student_management.campus_session_mapping WHERE CampusCode="+campusCode+" AND IsActive=1 AND ApplicationCode=0 AND AdmissionSubSession=B.AdmissionSubSession) And A.Semester = '"+sem+"'", Connection.Attendance.ToString());

                        if (dtsub21.Rows.Count > 0)
                        {
                            if (AtDate < Convert.ToDateTime(dtsub21.Rows[0][0].ToString(),new CultureInfo("en-US")))
                            {
                                return "Y";
                            }
                        }
                        else
                        {
                            return "Y";
                        }
                    }
                }
            }

            return "N";
        }

        public static string GetStudentAdmitType(string studentId,string myDate)
        {
            string status=string .Empty;
            
            DataTable dt = ExecuteMe.Select("Select RNo,'--' as 'High','--' as 'Inter','--' as 'Grad','--' as 'Cur','--' as 'MobS','--' as 'MobF',AdmitType from registrations where ID='" + studentId + "'",Connection.Attendance.ToString());
            if (dt.Rows.Count > 0)
            {
                status = dt.Rows[0]["AdmitType"].ToString();
                if (dt.Rows[0]["AdmitType"].ToString()=="New")
                {
                    status = "New Add.";
                }
            }
            if (Export.CheckPrepTableStatus("DisableEJInAttendance"))
            {
                DataTable D = ExecuteMe.Select("SELECT CompanyName as 'Company',IF(FinalStatus='Approved',CONCAT('Early Joining @ From : ',DATE_FORMAT(ExpectedJoiningDate,'%d.%m.%Y')),CONCAT('Early Joining @ From : ',DATE_FORMAT(ExpectedJoiningDate,'%d.%m.%Y'),' - Till : ',DATE_FORMAT(ReturnedOn,'%d.%m.%Y'))) 'Reason' from placement_management.student_earlyjoining where ((FinalStatus ='Approved' And ExpectedJoiningDate<='" + myDate + "' And ReturnedStatus!='Approved') Or (FinalStatus ='Approved' And ReturnedStatus ='Approved'  And ReturnedOn is not NULL And ExpectedJoiningDate<='" + myDate + "' And ReturnedOn>='" + myDate + "')) And Student_ID='" + studentId + "' Order By Id Desc Limit 1", "Attendance");
                if (D.Rows.Count > 0)
                {
                    status = "EJ#"+ D.Rows[0]["Company"].ToString() + " / " + D.Rows[0]["Reason"].ToString();
                }
            }
            return status;
        }
        #endregion

        #region upload attendance
        public static ApiResponse UploadAttendance(string empCode,UploadAttendanceParam uploadAttParam)
        {
            ApiResponse apiResponse = new ApiResponse();
            
            if (uploadAttParam.lectureLists.Count <= 0)
            {
                apiResponse.Status = "Error";
                apiResponse.Message = "Sorry! No Lecture Details Found";
                return apiResponse;
            }
            else
            {
                DataTable dtCheckEnableAttendanceUpload=ExecuteMe.Select("SELECT EnableAttendanceUpload FROM barriers", Connection.Attendance.ToString());
                if(dtCheckEnableAttendanceUpload.Rows.Count > 0 && dtCheckEnableAttendanceUpload.Rows[0][0].ToString() == "0")
                {
                    apiResponse.Status = "Error";
                    apiResponse.Message = "Sorry! Attendance Uploading Disabled, Wait ....";
                    return apiResponse;
                }
                string MasterLecTime = "";
                string MasterValidLimit = "";
                string[] MasArr = uploadAttParam.LectureId.Split('$');
                if (MasArr.Length == 3)
                {
                    MasterLecTime = MasArr[1];
                    MasterValidLimit = MasArr[2];

                    if (MasterLecTime != "" && MasterLecTime != "-1" && MasterValidLimit != "" && MasterValidLimit != "-1")
                    {
                        DataTable D = ExecuteMe.Select("Select now()>ADDTIME('" + MasterLecTime + "','" + MasterValidLimit + "') 'Status',DATE_FORMAT(ADDTIME('" + MasterLecTime + "','" + MasterValidLimit + "'),'%h:%i:%s %p') 'Upload Till'", "Attendance");
                        if (D.Rows.Count > 0 && D.Rows[0][0].ToString() == "1")
                        {
                            apiResponse.Status = "Error";
                            apiResponse.Message = "Sorry! Your Attendance Upload Time Was Valid Till " + D.Rows[0][1].ToString() + ". Now You Can Not Upload This Attendance."; 
                            return apiResponse;
                        }
                    }
                }

                string MasterBatchId = uploadAttParam.lectureLists[0].BatchIdParam;
                string MasterLecNo = uploadAttParam.lectureLists[0].LecNoParam;
                string MasterLecDate = uploadAttParam.lectureLists[0].LecDateParam;
                string MasterLecId = uploadAttParam.lectureLists[0].LecIdParam;
                string MasterLecTimeSlot = uploadAttParam.lectureLists[0].LecTime;
                if (!AllowAttendanceUpload(MasterLecId, MasterBatchId, MasterLecNo, MasterLecDate))
                {
                    apiResponse.Status = "Error";
                    apiResponse.Message = "Sorry! Your Attendance Request Is Invalid....";
                    return apiResponse;
                }
                string Topic = uploadAttParam.Module + "@" + uploadAttParam.Topic;
                string SubTopic = uploadAttParam.SubTopic;

                //For Consicutive Attendance Upload Flag
                DataTable UplContinue = ExecuteMe.Select("Select ShortName from timetableinfobase where EnableContinueUpload='Yes'", Connection.Attendance.ToString());
                int markcount = 0, error = 0;

                foreach (LectureWithStudents item in uploadAttParam.lectureLists)
                {
                    string[] spt = item.BatchIdParam.Split('#');
                    string lecType = "Lecture";
                    if (spt[4].Contains("T"))
                    {
                        lecType = "Tutorial";
                    }
                    else if (spt[4].Contains("L"))
                    {
                        lecType = "Lab";
                    }

                    string lecMasterQuery=string.Empty;
                    lecMasterQuery = lecMasterQuery + "((Select IFNULL(MAX(A.Lecture_ID)+1,1) from lecture_master A),'" + MasterLecDate + "','" + item.LecNoParam + "','" + item.BatchIdParam + "','" + lecType + "','1','" + Topic.Trim().Replace("\"", "\\\"").Replace("'", "''") + "','" + SubTopic.Trim().Replace("\"", "\\\"").Replace("'", "''") + "','" + empCode + "',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "-App','" + empCode + "',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "-App','Regular','" + MasterLecTimeSlot + "'),";
                    int EjFound = 0;
                    string lecAttendanceQuery = string.Empty;
                    foreach (StudentList stu in item.students)
                    {
                        if (stu.Status != "EJ")
                        {
                            int attStatus=stu.Selected?1:0;

                            lecAttendanceQuery = lecAttendanceQuery + "('LID','" + stu.StudentId + "'," + stu.ClassRollNo + ",'" + (stu.RegLock=="N"? attStatus.ToString() : "0") + "','" + attStatus + "',-1,NULL,NULL,'" + empCode + "',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "'),";
                            markcount++;
                        }
                        else
                        {
                            if (stu.Status == "EJ")
                                EjFound++;
                        }
                    }

                    if (markcount > 0)
                    {
                        //Lecture Master Insert
                        ExecuteMe.DeleteInsertUpdate("Insert Into lecture_master  Values " + lecMasterQuery.Substring(0, lecMasterQuery.Length - 1), Connection.Attendance.ToString());
                        DataTable LIds = ExecuteMe.Select("Select MAX(Lecture_ID) from lecture_master  where UploadedBy='" + empCode + "';", Connection.Attendance.ToString());
                        if (LIds.Rows.Count > 0 && LIds.Rows[0][0].ToString().Length > 0)
                        {
                            //Lecture Attendance Insert
                            if (EjFound != item.students.Count)
                            {
                                ExecuteMe.DeleteInsertUpdate("insert into lecture_attendance (Lecture_ID,Student_ID,Roll_No,Status,StatusOther,Rate,RateOn,Comment,LastUpdatedBy,LastUpdatedOn,LastUpdatedFrom) values " + lecAttendanceQuery.Substring(0, lecAttendanceQuery.Length - 1).Replace("LID", LIds.Rows[0][0].ToString()), Connection.Attendance.ToString());
                            }
                            //Token Update
                            ExecuteMe.DeleteInsertUpdate("update employee_token_for_attendance set `Status` = 'Y',DoneOn=now(),DoneFrom='" + HttpContext.Current.Request.UserHostAddress + "' where Batch_ID = '" + item.BatchIdParam + "' And Employee_ID = '" + empCode + "' And Lecture_Date = '" + MasterLecDate + "' And Status = 'N' And Date_of_token=DATE(now()) And Category='Upload Attendance By Faculty'", Connection.Attendance.ToString());

                            //Update Time Table
                            if (item.LecIdParam != "-1")
                            {
                                ExecuteMe.DeleteInsertUpdate("update mytimetable set `status` = 'Completed' where id =" + item.LecIdParam, Connection.Attendance.ToString());
                            }
                            InsertAbsentStudentLog(LIds.Rows[0][0].ToString());
                            ExecuteMe.DeleteInsertUpdate("insert into android_service_call(CallerId,CallerType,CallOn,ServiceName,ServicePage,OtherText) values('" + empCode + "','E',now(),'UploadAttendance','API','" + "Time Table Id:"+item.LecIdParam +"$BatchId:" + item.BatchIdParam + "$Lecture No:" + item.LecNoParam+"$Slot:"+item.LecTime + "')", Connection.Attendance.ToString());

                            if (UplContinue.Select("ShortName='" + lecType + "'").Length > 0)
                            {
                                //Update Continuous Lecture If Applicable
                                UploadContinuousLectures(item.BatchIdParam, MasterLecDate, Convert.ToInt32(item.LecNoParam), MasterLecTimeSlot, empCode, LIds.Rows[0][0].ToString());
                            }
                        }
                    }
                    else
                    {
                        if (item.students.Count != EjFound)
                        {
                            error++;
                        }
                    }
                }

                if (error > 0)
                {
                    apiResponse.Status = "Error";
                    apiResponse.Message = "Error! During Upload Attendance";
                    return apiResponse;
                }
                else
                {
                    apiResponse.Status = "Success";
                    apiResponse.Message = "Attendance Successfully Uploaded";
                    return apiResponse;
                }
            }
           
        }
        public static bool AllowAttendanceUpload(string MasterLecId, string MasterBatchId, string MasterLecNo, string MasterLecDate)
        {
            var dtTimeTable = ExecuteMe.Select("SELECT IFNULL(LecId,-1) FROM mytimetable WHERE id=" + MasterLecId + " AND end_date='" + MasterLecDate + "' and batchid='" + MasterBatchId + "' AND lectureno=" + MasterLecNo + "", Connection.Attendance.ToString());

            if (dtTimeTable.Rows.Count <= 0 || string.IsNullOrWhiteSpace(dtTimeTable.Rows[0][0].ToString()) || ConvertData.ToInt(dtTimeTable.Rows[0][0].ToString()) > 0)
                return false;

            dtTimeTable = ExecuteMe.Select("SELECT Lecture_ID FROM lecture_master WHERE Lecture_Date='" + MasterLecDate + "' AND Batch_ID='" + MasterBatchId + "' AND Lecture_No=" + MasterLecNo + "", Connection.Attendance.ToString());

            return dtTimeTable.Rows.Count <= 0;
        }
        public static void UploadContinuousLectures(string batchid, string lecdat, int lecno, string lectime, string uploadedby, string lecid)
        {
            //And employeeid='"+uploadedby+"'
            DataTable M = ExecuteMe.Select("Select id,lectureno,extra1 from mytimetable where batchid='" + batchid + "' And end_date='" + lecdat + "'  And lectureno=" + (lecno + 1) + " And SUBSTRING_INDEX(extra1,' - ',1)= SUBSTRING_INDEX('" + lectime + "',' - ',-1) And `status`='Pending'  And employeeid='" + uploadedby + "';", Connection.Attendance.ToString());
            if (M.Rows.Count > 0)
            {
                ExecuteMe.DeleteInsertUpdate("insert into lecture_master (Lecture_ID,Lecture_Date,Lecture_No,Batch_ID,Type,Weight,Topics,Subtopics,UploadedBy,UploadedOn,UploadedFrom,UpdatedBy,UpdatedOn,UpdatedFrom,LectureType,LectureTime) Select (Select IFNULL(MAX(A.Lecture_ID)+1,1) from lecture_master A),Lecture_Date,'" + (lecno + 1) + "',Batch_ID,Type,Weight,Topics,Subtopics,UploadedBy,now() as 'UploadedOn',UploadedFrom,UpdatedBy,now() as 'UpdatedOn',UpdatedFrom,LectureType,'" + M.Rows[0]["extra1"].ToString() + "' from lecture_master where Lecture_ID ='" + lecid + "';", Connection.Attendance.ToString());
                DataTable LIds = MyConnections.Select("Select MAX(Lecture_ID) from lecture_master  where UploadedBy='" + uploadedby + "' And Lecture_ID>" + lecid + ";", Connection.Attendance.ToString());
                if (LIds.Rows.Count > 0 && LIds.Rows[0][0].ToString().Length > 0)
                {
                    ExecuteMe.DeleteInsertUpdate("insert into lecture_attendance (Lecture_ID,Student_ID,Roll_No,`Status`,StatusOther,Rate,RateOn,`Comment`,LastUpdatedBy,LastUpdatedOn,LastUpdatedFrom) Select '" + LIds.Rows[0][0].ToString() + "',Student_ID,Roll_No,`Status`,StatusOther,Rate,RateOn,`Comment`,LastUpdatedBy,now() as 'LastUpdatedOn',LastUpdatedFrom from lecture_attendance where Lecture_ID ='" + lecid + "'; ", Connection.Attendance.ToString());
                    ExecuteMe.DeleteInsertUpdate("update mytimetable set `status` = 'Completed' where id=" + M.Rows[0][0].ToString(), Connection.Attendance.ToString());
                    InsertAbsentStudentLog(LIds.Rows[0][0].ToString());
                    UploadContinuousLectures(batchid, lecdat, lecno + 1, M.Rows[0]["extra1"].ToString(), uploadedby, LIds.Rows[0][0].ToString());
                }
            }
        }
        public static void InsertAbsentStudentLog(string lecId)
        {
            ExecuteMe.DeleteInsertUpdate("insert into notice_logs_external (`Session`,ServerId,UniversityRollNo,ComeFrom,Type,Caption,Message,MessageOn,UpdatedOn) SELECT D.MySes,A.Lecture_ID,IF(MRollNo IS NULL,E.Mode_GLAU_Rgno,MRollNo),'Academic','Absent in lecture','Absent in lecture',CONCAT('Dear,<br/> You are absent in <b>',Subject_Code,' # ',Subject_Name,' @ ',B.Type,'</b> on <b>',DATE_FORMAT(Lecture_Date,'%d.%m.%Y'),' ',LectureTime,'<b/>'),NOW(),NOW() FROM lecture_attendance A,lecture_master B,subject_master C,student_semester D,student_master E WHERE A.Lecture_ID=B.Lecture_ID AND C.Subject_Code=SUBSTRING_INDEX(SUBSTRING_INDEX(Batch_ID,'#',-2),'#',1) AND A.Student_ID=D.Student_ID AND D.Student_ID=E.Student_ID AND A.Lecture_ID='"+lecId+"' AND A.`Status`=0", Connection.Attendance.ToString());
        }
        #endregion

        #region Rearch Employee
        public static List<EmployeeSearchParam>  GetDepartment(string CampusCode)
        {
            string query = "SELECT `name` FROM `emp_department` WHERE FIND_IN_SET("+CampusCode+",CampusCodes) ORDER BY `name`;";
            DataTable dt=ExecuteMe.Select(query,Connection.Salary.ToString());
            List<EmployeeSearchParam > list = dt.AsEnumerable().Select(x=> new EmployeeSearchParam(x["name"].ToString(),string.Empty)).ToList();
            return list;
        }
        public static List<EmployeeSearchParam> GetDesignation()
        {
            string query = "SELECT designation FROM emp_designation ORDER BY designation";
            DataTable dt = ExecuteMe.Select(query, Connection.Salary.ToString());
            List<EmployeeSearchParam> list = dt.AsEnumerable().Select(x => new EmployeeSearchParam(string.Empty, x["designation"].ToString())).ToList();
            return list;
        }
        public static List<EmployeeSearch> SearchEmployee(EmployeeSearchParam param,string campusCode,string empCode)
        {
            
            string query = "", cond = "";
            List<EmployeeSearch> list = new List<EmployeeSearch>();
            if (Export.CheckAccess(empCode, "AppSalary"))
            {
                if (!string.IsNullOrEmpty(param.Department))
                {
                    cond = "And santioneddeptt='" + param.Department.Trim() + "'";
                }
                if (!string.IsNullOrEmpty(param.Designation))
                {
                    cond = cond + "And deisgnation='" + param.Designation.Trim() + "'";
                }
                if (!string.IsNullOrEmpty(param.ContactNo))
                {
                    cond = cond + "And contactno='" + param.ContactNo.Trim() + "'";
                }
                if (!string.IsNullOrEmpty(param.Name))
                {
                    cond = cond + "And first_name like '" + param.Name.Trim() + "%'";
                }
                if (!string.IsNullOrEmpty(param.EmployeeCode))
                {
                    cond = cond + " And employee_code = '" + param.EmployeeCode.Trim() + "'";
                }
                //cond = cond + " and CampusCode='" + campusCode + "'";

                query = "select first_name,santioneddeptt,deisgnation,staff_type,contactno,emailid,employee_code from emp_master where `status`!='INACTIVE'  And !FIND_IN_SET(employee_code,IFNULL((SELECT `Value` from rule_values where Type='Hide Emp Search'),'')) " + cond + " ORDER BY employee_code";
                DataTable dataTable = ExecuteMe.Select(query, Connection.Salary.ToString());

                list = dataTable.AsEnumerable().Select(x => new EmployeeSearch(x["first_name"].ToString(), x["contactno"].ToString(), x["santioneddeptt"].ToString(), x["deisgnation"].ToString(), x["employee_code"].ToString(), x["emailid"].ToString())).ToList();

                return list;
            }
            else
            {
                return list;
            }
        }
        #endregion

        #region Student Search
        public static List<CourseList> GetCourses(string campusCode)
        {
            DataTable dataTable=ExecuteMe.Select("SELECT `Code`,Tag,GROUP_CONCAT(B.Semester ORDER BY B.MySemNum) Semester FROM gla_student_management.course A,semtocourse B WHERE A.`Code`=B.Course_Code AND FIND_IN_SET('" + campusCode+"',CampusCodes) GROUP BY `Code` ORDER BY Tag", Connection.Attendance.ToString());
            List<CourseList> courseLists = dataTable.AsEnumerable().Select(x=>new CourseList(Convert.ToInt32(x["Code"].ToString()), x["Tag"].ToString(), x["Semester"].ToString())).ToList();
            return courseLists;
        }
        public static List<SearchStudent> SearchStudents(SearchStudentParam param, string campusCode,string empCode)
        {
            List<SearchStudent> students = new List<SearchStudent>();
            if (Export.CheckAccess(empCode, "AppStudentSearch"))
            {
                string condition = "";
                if (param.Name.Trim().Length > 0)
                    condition = " And A.Student_FName Like '%" + param.Name.Trim() + "%' ";

                if (param.FatherName.Trim().Length > 0)
                    condition = condition + " And A.Father_Name Like '%" + param.FatherName.Trim() + "%' ";

                if (param.ContactNo.Trim().Length > 0)
                    condition = condition + " And A.Corr_Mob_Student Like '%" + param.ContactNo.Trim() + "%' ";

                if (param.FatherContactNo.Trim().Length > 0)
                    condition = condition + " And A.Corr_Mob_Father Like '%" + param.FatherContactNo.Trim() + "%' ";

                if (param.FileNo.Trim().Length > 0)
                    condition = condition + " And A.File_No Like '%" + param.FileNo.Trim() + "%' ";

                if (param.RegistrationNumber.Trim().Length > 0)
                    condition = condition + " And A.Mode_GLAU_Rgno Like '%" + param.RegistrationNumber.Trim() + "%' ";

                if (param.LibraryCode.Trim().Length > 0)
                    condition = condition + " And A.Lib_Code Like '%" + param.LibraryCode.Trim() + "%' ";

                if (param.Semester.Trim().Length > 0)
                    condition = condition + " And B.Semester ='" + param.Semester.Trim() + "' ";

                if (param.Course.Length > 0)
                {
                    condition = condition + " And C.Tag='" + param.Course + "' ";
                }

                if (param.Status != "")
                {
                    string extracond = "";
                    string[] sst = param.Status.Split('#');
                    for (int ss = 0; ss < sst.Length; ss++)
                    {
                        if (sst[ss] == "I" || sst[ss] == "LT")
                        {
                            extracond = extracond + "OR B.`Status`='" + sst[ss] + "'";
                        }
                        else
                        {
                            if (sst[ss] == "PO")
                            {
                                extracond = extracond + "OR B.`Semester`='" + sst[ss] + "'";
                            }
                            else
                            {
                                if (sst[ss] == "R")
                                {
                                    extracond = extracond + "OR (B.`Semester`!='PO' And B.`Status` in ('Y','N'))";
                                }
                                else
                                {

                                }
                            }
                        }
                    }
                    if (extracond.Length > 0)
                    {
                        extracond = " And (" + extracond.Substring(2, extracond.Length - 2) + " )";
                    }

                    condition = condition + extracond;
                }

                if (param.RollNumber.Trim().Length > 0)
                {
                    condition = condition + " And A.Student_ID=(Select Student_ID from glauexam.student_master_exam where University_Roll_No='" + param.RollNumber + "')";
                }
               // condition += " and B.CampusCode=" + campusCode;

                string q = "Select A.Student_ID 'ID','RollNo','CPI',A.Student_FName 'Name',A.Father_Name 'FathersName',B.Semester 'Sem',C.Tag 'Course','Day Scholar' as 'ResStatus',if(B.Status='Y','Active',if(B.Status='N',if(B.Semester='PO','Pass Out','Not In Section'),if(B.Status='LT','Left','In-Active'))) as 'Status','---' as 'Section',Trim(Concat(if(Corr_HNO !='',Corr_HNO,''),if(Corr_Area!='',CONCAT(', ',Corr_Area),''),if(Corr_Post!='',CONCAT(', ',Corr_Post),''),if(Corr_District!='',CONCAT(', ',Corr_District),''),if(Corr_State!='',CONCAT(', ',Corr_State),''),if(Corr_Pin!='',CONCAT('-',Corr_Pin),''),if(Corr_Country!='',CONCAT(', ',Corr_Country),''))) 'Address',IFNULL(Corr_Mob_Student,'N/A') 'MobS',IFNULL(Corr_Mob_Father,'N/A') 'MobF',IFNULL(IF(Sub_Category='',NULL,Sub_Category),'N/A') 'EmailS',CAST(if(B.Status='LT',CAST(Concat('Left in Session - ',MySes) as CHAR),if(B.Status='I',CAST(Concat('In-Active in Session - ',MySes) as CHAR),if(B.Semester='PO',CAST(Concat('Passout in Session - ',MySes) as CHAR),if(B.MySes<(Select CurrentSession from campus_session_mapping D WHERE D.IsActive=1 AND ApplicationCode=0 AND D.CampusCode=B.CampusCode AND B.AdmissionSubSession=D.AdmissionSubSession),'Not Applicable','Pending')))) as CHAR) 'RegStatus' from student_master A, student_semester B, course C where A.Student_ID=B.Student_ID And B.Course_Code = C.Code " + condition + " Order By A.Student_FName Limit 500";

                DataTable dataTable = ExecuteMe.Select(q, Connection.Attendance.ToString());

                foreach (DataRow dr in dataTable.Rows)
                {
                    if (dr["RegStatus"].ToString() == "Pending")
                    {
                        DataTable dt = ExecuteMe.Select("Select IF(MAX(ApprovedOn) is not NULL,'2',IF(MAX(RegisterOn) is not NULL,'1','0')) 'Status',DATE_FORMAT(MAX(ApprovedOn),'%d.%m.%y %h:%i %p') 'On' from student_payment_details A, student_semester B where A.Student_ID=B.Student_ID And A.`Session`=B.MySes And MySes>=(Select CurrentSession from campus_session_mapping D WHERE D.IsActive=1 and D.ApplicationCode=0 and D.CampusCode=B.CampusCode and B.AdmissionSubSession=D.AdmissionSubSession) And A.Semester=B.Semester And A.Student_ID='" + dr["ID"] + "'", Connection.Attendance.ToString());

                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows[0][0].ToString() == "1")
                            {
                                dr["RegStatus"] = "Approval Pending";
                            }
                            if (dt.Rows[0][0].ToString() == "2")
                            {
                                dr["RegStatus"] = "Completed";
                            }
                        }
                    }

                    DataTable dt3 = ExecuteMe.Select("Select University_Roll_No,Col1 from glauexam.student_master_exam where Student_ID = '" + dr["ID"] + "'", Connection.Attendance.ToString());
                    if (dt3.Rows.Count > 0)
                    {
                        dr["RollNo"] = dt3.Rows[0][0].ToString();
                        DataTable DD = ExecuteMe.Select("Select ROUND(CGP/CCredit,2) from semsequence A, glauexam.result_cpi B where A.Sem=B.Semester And B.University_Roll_No=" + dt3.Rows[0][0].ToString() + " ORDER BY MyOrder DESC LIMIT 1", Connection.Attendance.ToString());
                        if (DD.Rows.Count > 0 && DD.Rows[0][0].ToString().Length > 0)
                        {
                            dr["CPI"] = DD.Rows[0][0].ToString() + " CPI";
                            if (dt3.Rows[0][1].ToString() != "" && dt3.Rows[0][1].ToString() != "0")
                            {
                                dr["CPI"] = dr["CPI"] + " (" + dt3.Rows[0][1].ToString() + " Backlogs)";
                            }
                        }
                    }
                    else
                    {
                        dr["RollNo"] = "Not Found";
                    }

                    {
                        DataTable dt2 = ExecuteMe.Select("Select Hostel_Name,Room_No from student_hostel A, student_semester B where A.Student_ID=B.Student_ID And HostelSession=MySes And MySes>=(Select CurrentSession from campus_session_mapping C WHERE C.IsActive=1 AND ApplicationCode=0 AND C.CampusCode=B.CampusCode and C.AdmissionSubSession=B.AdmissionSubSession) And  A.Student_ID = '" + dr["ID"] + "'", Connection.Attendance.ToString());
                        if (dt2.Rows.Count > 0)
                        {
                            dr["ResStatus"] = dt2.Rows[0][0].ToString() + "( " + dt2.Rows[0][1].ToString() + " )";
                        }
                    }
                    {
                        if (dr["Status"].ToString() == "Active")
                        {
                            DataTable dt31 = ExecuteMe.Select("Select SUBSTRING_INDEX(Section_ID,'#',-1) 'Sec',Roll_NO from section_master where Student_ID = '" + dr["ID"] + "'", Connection.Attendance.ToString());
                            if (dt31.Rows.Count > 0)
                            {
                                dr["Section"] = dt31.Rows[0][0].ToString() + "( " + dt31.Rows[0][1].ToString() + " )";
                            }
                        }
                    }
                }

                students = dataTable.AsEnumerable().Select(x => new SearchStudent(x["ID"].ToString(), x["RollNo"].ToString(), x["Name"].ToString(), x["Course"].ToString(), x["MobS"].ToString(), x["Section"].ToString(), x["Sem"].ToString(), x["RegStatus"].ToString(), x["CPI"].ToString(), x["ResStatus"].ToString(), x["FathersName"].ToString(), x["MobF"].ToString(), x["Address"].ToString(), x["EmailS"].ToString(), x["Status"].ToString())).ToList();

                return students;
            }
            else
            {
                return students;
            }
        }
        #endregion

        #region Employee Attendance
        public static List<EmpAttendance> GetAttendance(string empCode,EmpAttendanceParam param)
        {
            List<EmpAttendance> empAttendances = new List<EmpAttendance>();
            DateTime mydate = new DateTime(Convert.ToInt32(param.Year), Convert.ToInt32(param.Month), 1);
            string head = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(mydate.Month) + ", " + mydate.Year + "#Final Attendance Statement";
            string select = "All#All#All#All";
            string[] arr= loadback(select, head, "10", empCode);
            for (int i = 0; i < arr.Length/8; i++)
            {
                empAttendances.Add(new EmpAttendance(arr[8 * i + 0], arr[8 * i + 1], arr[8 * i + 2], arr[8 * i + 3], arr[8 * i + 4], arr[8 * i + 5], arr[8 * i + 6], arr[8 * i + 7]));
            }
           return empAttendances;
        }
        public static string[] loadback(string selection, string heads, string limit, string empid)
        {

            {
                {
                    string[] splt_selection = selection.Split('#');
                    string[] splt_Head = heads.Split('#');
                    string[] splt = splt_Head[0].Split(',');

                    string qry_cond = "";

                    DateTime dtm_in = new DateTime(1991, 01, 01, 09, 00, 00);
                    DateTime dtm_in_b = new DateTime(1991, 01, 01, 09, 00, 00);
                    dtm_in = dtm_in.AddMinutes(Convert.ToInt32(limit));
                    DateTime dtm_exit = new DateTime(1991, 01, 01, 17, 00, 00);
                    DateTime dtm_exit_b = new DateTime(1991, 01, 01, 17, 00, 00);
                    dtm_exit = dtm_exit.AddMinutes(-Convert.ToInt32(limit));
                    qry_cond = " And A.employee_code = '" + empid + "'";

                    string qry = qry_cond;

                    string s = "";


                    DataTable dt = new DataTable();
                    {
                        MySqlDataAdapter da = new MySqlDataAdapter("Select 'S.NO.',A.employee_code \"EMPLOYEE CODE\",UPPER(A.first_name) \"NAME\",A.santioneddeptt \"DEPARTMENT\",A.deisgnation \"DESIGNATION\",B.attendance_employee_code,A.staff_type from emp_master A,salary_attendance_mapping  B where A.employee_code=B.employee_code " + qry + " And A.currentstatus!='INACTIVE' order by A.santioneddeptt,A.staff_type,A.employee_code", ExecuteMe.MyConnectionString("Salary"));
                        da.Fill(dt);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        DateTime now1 = new DateTime(Convert.ToInt32(splt[1].Trim()), month_number(splt[0].Trim()), 1);
                        DateTime now = new DateTime(Convert.ToInt32(splt[1].Trim()), month_number(splt[0].Trim()), 1);
                        for (int i = 1; i <= DateTime.DaysInMonth(Convert.ToInt32(splt[1].Trim()), month_number(splt[0].Trim())); i++)
                        {
                            dt.Columns.Add(now.ToString("dd MMMM - dddd").Substring(0, 2));
                            now = now.AddDays(1);
                        }


                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            now = now1;
                            for (int c = 1; c <= DateTime.DaysInMonth(Convert.ToInt32(splt[1].Trim()), month_number(splt[0].Trim())); c++)
                            {
                                DataTable dtchk1 = ExecuteMe.Select("Select * from emp_master where employee_code='" + dt.Rows[i][1].ToString() + "' And enddate is not NULL And enddate<'" + now.Year + "-" + now.Month + "-" + now.Day + "'", Connection.Salary.ToString());
                                
                                if (dtchk1.Rows.Count > 0)
                                {
                                    dt.Rows[i][6 + c] = "###";
                                }
                                else
                                {
                                    using (SqlConnection sc = ExecuteMe.SQLConnectionString("EmployeeAttendance"))
                                    
                                    using (SqlCommand cmd = new SqlCommand("Select StatusCode,FORMAT(CAST(InTime AS DATETIME),'hh:mm tt') as 'my',FORMAT(CAST(OutTime AS DATETIME),'hh:mm tt'),CONVERT(CHAR(5), DATEADD(MINUTE , 1, CAST(CONVERT(varchar(23),OutTime,120) AS DATETIME)-CAST(CONVERT(varchar(23),InTime,120)AS DATETIME)),8) AS TimeDiff,LateInStatus=(CASE WHEN LateBy >" + limit + " THEN CAST(LateBy as CHAR) ELSE NULL END),EarlyOutStatus=(CASE WHEN EarlyBy >" + limit + " THEN CAST(EarlyBy as CHAR) ELSE NULL END),OutDeviceId from AttendanceLogs where EmployeeId='" + dt.Rows[i][5].ToString() + "' And AttendanceDate='" + now.Year + "-" + now.Month + "-" + now.Day + "'", sc))
                                    {
                                        SqlDataAdapter sdatt = new SqlDataAdapter(cmd);
                                        DataTable dt1 = new DataTable();
                                        sdatt.Fill(dt1);

                                        string cmop = now.Year + "-" + now.Month.ToString().PadLeft(2, '0') + "-" + now.Day.ToString().PadLeft(2, '0');
                                        if (dt1.Rows.Count > 0)
                                        {
                                            if (dt1.Rows[0]["LateInStatus"].ToString().Length > 0)
                                            {
                                                int hrs = Convert.ToInt32(dt1.Rows[0]["LateInStatus"].ToString()) / 60;
                                                int over = Convert.ToInt32(dt1.Rows[0]["LateInStatus"].ToString());
                                                dt1.Rows[0]["LateInStatus"] = "Late In : " + (hrs).ToString().PadLeft(2, '0') + " Hours & " + (over - (hrs * 60)).ToString().PadLeft(2, '0') + " Min.";
                                            }
                                            if (dt1.Rows[0]["EarlyOutStatus"].ToString().Length > 0)
                                            {
                                                int hrs = Convert.ToInt32(dt1.Rows[0]["EarlyOutStatus"].ToString()) / 60;
                                                int over = Convert.ToInt32(dt1.Rows[0]["EarlyOutStatus"].ToString());
                                                //dt1.Rows[0]["EarlyOutStatus"] = (hrs).ToString().PadLeft(2, '0') + ":" + (over - (hrs * 60)).ToString().PadLeft(2, '0');
                                                dt1.Rows[0]["EarlyOutStatus"] = "Early Out : " + (hrs).ToString().PadLeft(2, '0') + " Hours & " + (over - (hrs * 60)).ToString().PadLeft(2, '0') + " Min.";
                                            }

                                            DataTable dtinside = ExecuteMe.Select("Select AttendanceType,IF((`Status` is NULL and StartFrom<='" + cmop + "') or (`Status` is not NULL and (StartFrom<='" + cmop + "' And '" + cmop + "'<=`Status` )),'N','Y') 'Stat',MapType from AttendanceDefaultPresent where Employee_Code='" + dt.Rows[i][1].ToString() + "' And IF((`Status` is NULL and StartFrom<='" + cmop + "') or (`Status` is not NULL and (StartFrom<='" + cmop + "' And '" + cmop + "'<=`Status` )),true,false)", Connection.Salary.ToString());
                                            
                                            if (dtinside.Rows.Count > 0)
                                            {
                                                if (dtinside.Rows[0]["stat"].ToString() == "N")
                                                {
                                                    if (dtinside.Rows[0][0].ToString() == "Present")
                                                    {
                                                        if (dt1.Rows[0]["StatusCode"].ToString() == "A")
                                                        {
                                                            string TagCode = dtinside.Rows[0]["MapType"].ToString();
                                                            dt.Rows[i][6 + c] = GetDefaultPresentStatus(TagCode);
                                                        }
                                                        else
                                                        {
                                                            if (dt1.Rows[0]["my"].ToString().Trim() == "12:00 AM")
                                                            {
                                                                dt1.Rows[0]["my"] = "";
                                                            }
                                                            if (dt1.Rows[0][2].ToString().Trim() == "12:00 AM")
                                                            {
                                                                dt1.Rows[0][2] = "";
                                                            }
                                                            if (dt1.Rows[0][3].ToString().Trim() == "00:01")
                                                            {
                                                                dt1.Rows[0][3] = "";
                                                            }
                                                            if (dt1.Rows[0][1].ToString().Trim() == "12:00 AM")
                                                            {
                                                                dt1.Rows[0][4] = "";
                                                            }
                                                            if (dt1.Rows[0][2].ToString().Trim() == "")
                                                            {
                                                                dt1.Rows[0][5] = "";
                                                            }
                                                            if (dt1.Rows[0]["OutDeviceId"].ToString() == "SE")
                                                            {
                                                                if (now == DateTime.Now.Date)
                                                                {
                                                                    dt1.Rows[0][2] = "Wait";
                                                                }
                                                                else
                                                                {
                                                                    dt1.Rows[0][2] = "";
                                                                }
                                                                dt1.Rows[0][3] = "";
                                                                dt1.Rows[0][5] = "";
                                                            }
                                                            {
                                                                dt.Rows[i][6 + c] = dt1.Rows[0][0].ToString() + "#" + dt1.Rows[0][1].ToString() + "#" + dt1.Rows[0][2].ToString() + "#" + dt1.Rows[0][3].ToString() + "#" + dt1.Rows[0][4].ToString() + "#" + dt1.Rows[0][5].ToString();
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (dt1.Rows[0]["StatusCode"].ToString() == "A")
                                                        {
                                                            dt.Rows[i][6 + c] = "A#####";
                                                        }
                                                        else
                                                        {
                                                            if (dt1.Rows[0]["my"].ToString().Trim() == "12:00 AM")
                                                            {
                                                                dt1.Rows[0]["my"] = "";
                                                            }
                                                            if (dt1.Rows[0][2].ToString().Trim() == "12:00 AM")
                                                            {
                                                                dt1.Rows[0][2] = "";
                                                            }
                                                            if (dt1.Rows[0][3].ToString().Trim() == "00:01")
                                                            {
                                                                dt1.Rows[0][3] = "";
                                                            }
                                                            if (dt1.Rows[0][1].ToString().Trim() == "12:00 AM")
                                                            {
                                                                dt1.Rows[0][4] = "";
                                                            }
                                                            if (dt1.Rows[0][2].ToString().Trim() == "")
                                                            {
                                                                dt1.Rows[0][5] = "";
                                                            }
                                                            if (dt1.Rows[0]["OutDeviceId"].ToString() == "SE")
                                                            {
                                                                if (now == DateTime.Now.Date)
                                                                {
                                                                    dt1.Rows[0][2] = "Wait";
                                                                }
                                                                else
                                                                {
                                                                    dt1.Rows[0][2] = "";
                                                                }
                                                                dt1.Rows[0][3] = "";
                                                                dt1.Rows[0][5] = "";
                                                            }
                                                            {
                                                                dt.Rows[i][6 + c] = dt1.Rows[0][0].ToString() + "#" + dt1.Rows[0][1].ToString() + "#" + dt1.Rows[0][2].ToString() + "#" + dt1.Rows[0][3].ToString() + "#" + dt1.Rows[0][4].ToString() + "#" + dt1.Rows[0][5].ToString();
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToDateTime(new DateTime(Convert.ToInt32(splt[1].Trim()), month_number(splt[0].Trim()), c)) <= DateTime.Now.Date)
                                                    {
                                                        dt.Rows[i][6 + c] = "N/A#N/A#N/A#N/A#N/A#N/A";
                                                    }
                                                    else
                                                    {
                                                        dt.Rows[i][6 + c] = "#####";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                if (dt1.Rows[0]["my"].ToString().Trim() == "12:00 AM")
                                                {
                                                    dt1.Rows[0]["my"] = "";
                                                }
                                                if (dt1.Rows[0][2].ToString().Trim() == "12:00 AM")
                                                {
                                                    dt1.Rows[0][2] = "";
                                                }
                                                if (dt1.Rows[0][3].ToString().Trim() == "00:01")
                                                {
                                                    dt1.Rows[0][3] = "";
                                                }
                                                if (dt1.Rows[0][1].ToString().Trim() == "12:00 AM")
                                                {
                                                    dt1.Rows[0][4] = "";
                                                }
                                                if (dt1.Rows[0][2].ToString().Trim() == "")
                                                {
                                                    dt1.Rows[0][5] = "";
                                                }
                                                if (dt1.Rows[0]["OutDeviceId"].ToString() == "SE")
                                                {
                                                    if (now == DateTime.Now.Date)
                                                    {
                                                        dt1.Rows[0][2] = "Wait";
                                                    }
                                                    else
                                                    {
                                                        dt1.Rows[0][2] = "";
                                                    }
                                                    dt1.Rows[0][3] = "";
                                                    dt1.Rows[0][5] = "";
                                                }
                                                {
                                                    dt.Rows[i][6 + c] = dt1.Rows[0][0].ToString() + "#" + dt1.Rows[0][1].ToString() + "#" + dt1.Rows[0][2].ToString() + "#" + dt1.Rows[0][3].ToString() + "#" + dt1.Rows[0][4].ToString() + "#" + dt1.Rows[0][5].ToString();
                                                }
                                            }
                                        }
                                        else
                                        {
                                            DataTable dtinside = ExecuteMe.Select("Select AttendanceType,IF((`Status` is NULL and StartFrom<='" + cmop + "') or (`Status` is not NULL and (StartFrom<='" + cmop + "' And '" + cmop + "'<=`Status` )),'N','Y') 'Stat',MapType  from AttendanceDefaultPresent where Employee_Code='" + dt.Rows[i][1].ToString() + "' And ('" + now.Year + "-" + now.Month + "-" + now.Day + "' <= DATE(NOW())) And IF((`Status` is NULL and StartFrom<='" + cmop + "') or (`Status` is not NULL and (StartFrom<='" + cmop + "' And '" + cmop + "'<=`Status` )),true,false)", Connection.Salary.ToString());
                                            
                                            if (dtinside.Rows.Count > 0)
                                            {
                                                if (dtinside.Rows[0]["stat"].ToString() == "N")
                                                {
                                                    if (dtinside.Rows[0][0].ToString() == "Present")
                                                    {
                                                        string TagCode = dtinside.Rows[0]["MapType"].ToString();
                                                        dt.Rows[i][6 + c] = GetDefaultPresentStatus(TagCode);
                                                    }
                                                    else
                                                    {
                                                        dt.Rows[i][6 + c] = "A#####";
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToDateTime(new DateTime(Convert.ToInt32(splt[1].Trim()), month_number(splt[0].Trim()), c)) <= DateTime.Now.Date)
                                                    {
                                                        dt.Rows[i][6 + c] = "N/A#N/A#N/A#N/A#N/A#N/A";
                                                    }
                                                    else
                                                    {
                                                        dt.Rows[i][6 + c] = "#####";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToDateTime(new DateTime(Convert.ToInt32(splt[1].Trim()), month_number(splt[0].Trim()), c)) <= DateTime.Now.Date)
                                                {
                                                    dt.Rows[i][6 + c] = "N/A#N/A#N/A#N/A#N/A#N/A";
                                                }
                                                else
                                                {
                                                    dt.Rows[i][6 + c] = "#####";
                                                }
                                            }
                                        }

                                        if (dt.Rows[i][6 + c].ToString().Split('#')[0] == "A")
                                        {
                                            if (IsWorkFromHome(dt.Rows[i][1].ToString(), cmop))
                                            {
                                                dt.Rows[i][6 + c] = GetDefaultPresentStatus("WFH");
                                            }
                                        }
                                    }
                                }
                                now = now.AddDays(1);
                            }
                        }
                    }
                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    return load_report_other(selection, heads, dt, empid); ;
                }
            }
        }
        public static string[] load_report_other(string selection, string heads, DataTable dtl, string empid)
        {
            string[] myatt = null;
            if (dtl.Rows.Count > 0)
            {
                myatt = new string[(GridView1.HeaderRow.Cells.Count - 7) * 8];
                for (int k = 0; k < myatt.Length; k++)
                    myatt[k] = "NO";

                string[] splt_selection = selection.Split('#');
                string[] splt_Head = heads.Split('#');

                string[] mnth = splt_Head[0].Split(',');
                int no = month_number(mnth[0].Trim());

                for (int i = 0; i < 1; i++)
                {
                    int lt = 0;
                    int ear = 0;
                    int cnntt = 0;
                    //string[] stats = { "Status", "In", "Out", "Duration", "LateIn", "EarlyOut" };
                    for (int c = 7; c <= GridView1.HeaderRow.Cells.Count - 1; c++)
                    {
                        string[] slt = HttpUtility.HtmlDecode(GridView1.Rows[i].Cells[c].Text).Split('#');
                        myatt[cnntt] = GridView1.HeaderRow.Cells[c].Text;
                        cnntt++;
                        string prob = "NO";
                        bool PR = false;
                        for (int R = 0; R < 6; R++)
                        {
                            if (slt[0] == "P")
                            {
                                if (R == 2 && slt[R] == "")
                                {
                                    //prob = slt[R];
                                    prob = "MP";
                                    DataTable MPTab = ExecuteMe.Select("Select * from salary_management.employeepunchrelaxation where Employee_Code='" + empid.Trim().ToUpper() + "' And ForDate='" + mnth[1] + "-" + no.ToString().PadLeft(2, '0') + "-" + GridView1.HeaderRow.Cells[c].Text.PadLeft(2, '0') + "'", Connection.Salary.ToString());
                                    if (MPTab.Rows.Count > 0)
                                    {
                                        PR = true;
                                    }
                                }
                                if (R == 4 && slt[R] != "")
                                {
                                    prob = "LI";
                                }
                                if (R == 5 && slt[R] != "")
                                {
                                    prob = "EO";
                                }
                            }
                            {
                                myatt[cnntt] = slt[R];
                                if (myatt[cnntt] == "")
                                {
                                    if (R == 2 && prob == "MP")
                                    {
                                        if (PR)
                                        {
                                            myatt[cnntt] = "PR";
                                        }
                                        else
                                        {
                                            myatt[cnntt] = "MP";
                                        }
                                    }
                                    else
                                    {
                                        myatt[cnntt] = "NO";
                                    }
                                }
                                cnntt++;
                            }
                        }
                        if (prob != "MP")
                        {
                            myatt[cnntt] = prob;
                        }
                        else
                        {
                            if (prob == "MP" && PR)
                            {
                                myatt[cnntt] = "PR";
                            }
                            else
                            {
                                myatt[cnntt] = "NO";
                            }
                        }
                        cnntt++;
                    }
                }
            }
            else
            {
                myatt = new string[8];
                for (int k = 0; k < 8; k++)
                    myatt[k] = "NO";
            }
            return myatt;
        }
        public static string GetDefaultPresentStatus(string MapType)
        {
            if (MapType == "WFH")
                return "WFH#####";
            else
            {
                return "P#09:00 AM#05:00 PM#08:00##";
            }
        }
        public static bool IsWorkFromHome(string EmpCode, string OnDate)
        {
            DataTable WFH = ExecuteMe.Select("SELECT * from lwpentries_approval where LeaveType='WFH' And Extension='Y' And LeaveMonth='" + OnDate + "' And `Status`='Approved' And Employee_Code='" + EmpCode + "'", Connection.Salary.ToString());
            if (WFH.Rows.Count > 0) return true;
            return false;
        }
        public static int month_number(string month)
        {
            return Array.IndexOf(CultureInfo.CurrentCulture.DateTimeFormat.MonthNames, month) + 1;
        }
        #endregion

        #region Employee Leave
        public static int GetLimit()
        {
            DataTable dt = MyConnections.Select("select mylimit from barrier",Connection.Salary.ToString());
            
            if (dt.Rows.Count > 0)
            {
                return (GetSundays(Convert.ToInt32(dt.Rows[0][0].ToString())) + Convert.ToInt32(dt.Rows[0][0].ToString()));
            }

            return 0;
        }
        public static int GetSundays(int limit)
        {
            int cnt = 0;
            int extra = 0;
            for (DateTime frm = DateTime.Now.Date; ; frm = frm.AddDays(-1))
            {
                using (SqlConnection sc = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLServer"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand("select * from Holidays where HolidayDate='" + frm.Year + "-" + frm.Month.ToString().PadLeft(2, '0') + "-" + frm.Day.ToString().PadLeft(2, '0') + "'", sc))
                {
                    SqlDataAdapter sdatt = new SqlDataAdapter(cmd);
                    DataTable dt1 = new DataTable();
                    sdatt.Fill(dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        extra++;
                    }
                    else
                    {
                        if (frm.DayOfWeek == DayOfWeek.Sunday)
                        {
                            extra++;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }
            limit = limit + extra;

            for (DateTime frm = DateTime.Now.Date.AddDays(-limit).Date; frm <= DateTime.Now.Date; frm = frm.AddDays(1))
            {
                using (SqlConnection sc = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLServer"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand("select * from Holidays where HolidayDate='" + frm.Year + "-" + frm.Month.ToString().PadLeft(2, '0') + "-" + frm.Day.ToString().PadLeft(2, '0') + "'", sc))
                {
                    SqlDataAdapter sdatt = new SqlDataAdapter(cmd);
                    DataTable dt1 = new DataTable();
                    sdatt.Fill(dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        cnt++;
                    }
                    else
                    {
                        if (frm.DayOfWeek == DayOfWeek.Sunday)
                        {
                            cnt++;
                        }
                    }
                }
            }
            return cnt;
        }
        public static List<EmployeeLeave> GetLeave(string empCode)
        {
            List<EmployeeLeave> employeeLeaves = new List<EmployeeLeave>();
            string[] array = new string[] { "NO", "NO", "NO", "NO", "NO", "NO" };
            string id = string.Empty;
            string query = "Select attendance_employee_code from salary_attendance_mapping where employee_code='" + empCode + "'";
            DataTable dtID = ExecuteMe.Select(query,Connection.Salary.ToString());
            if (dtID.Rows.Count <= 0)
            {
                return employeeLeaves;
            }
            else
            {
                id = dtID.Rows[0][0].ToString();
            }

            string q = "";
            DataTable dtl = new DataTable();
            dtl.Columns.Add("SNO");
            dtl.Columns.Add("Name");
            dtl.Columns.Add("Allowed");
            dtl.Columns.Add("Availed");
            dtl.Columns.Add("Balance");
            dtl.Columns.Add("TypeId");


            using (SqlConnection sc = ExecuteMe.SQLConnectionString("EmployeeAttendance"))
            using (SqlCommand cmd = new SqlCommand("select * from ((select DISTINCT '' as 'SNO',B.LeaveTypeFName,CAST(ROUND(A.AllowedLeaves ,3,0) AS DECIMAL (6,2)) AllowedLeaves,'0.00' as 'Availed',CAST(ROUND(A.AllowedLeaves ,3,0) AS DECIMAL (6,2)) as 'Balance',A.LeaveTypeId from EmployeeLeaves A,LeaveTypes B  where EmployeeId='" + id + "'  And A.LeaveTypeId=B.LeaveTypeId And A.AllowedLeaves>=0 And LeaveYear=" + get_year(DateTime.Now, false) + " and A.LeaveTypeId!=12) UNION (select DISTINCT '' as 'SNO',B.LeaveTypeFName,CAST(ROUND(A.AllowedLeaves ,3,0) AS DECIMAL (6,2)) AllowedLeaves,'0.00' as 'Availed',CAST(ROUND(A.AllowedLeaves ,3,0) AS DECIMAL (6,2)) as 'Balance',A.LeaveTypeId from EmployeeLeaves A,LeaveTypes B  where EmployeeId='" + id + "'  And A.LeaveTypeId=B.LeaveTypeId And A.AllowedLeaves>=0 And LeaveYear=" + get_year(DateTime.Now, true) + " and A.LeaveTypeId=12)) AA ORDER BY AA.LeaveTypeId", sc))
            {
                SqlDataAdapter sdatt = new SqlDataAdapter(cmd);
                DataTable dt1 = new DataTable();
                sdatt.Fill(dt1);
                if (dt1.Rows.Count > 0)
                {
                    array = new string[6 * dt1.Rows.Count];
                    int cnt = 0;
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        DataRow DR = dtl.NewRow();
                        DR[0] = (i + 1) + ".";
                        array[cnt] = (i + 1) + ".";
                        cnt++;
                        for (int c = 1; c < dt1.Columns.Count; c++)
                        {
                            DR[c] = dt1.Rows[i][c].ToString();
                            array[cnt] = dt1.Rows[i][c].ToString();
                            cnt++;
                        }
                        dtl.Rows.Add(DR);
                    }


                    for (int k = 0; k < dt1.Rows.Count; k++)
                    {
                        string frmdt = "";
                        string todt = "";
                        if (dt1.Rows[k]["LeaveTypeId"].ToString() != "12" && dt1.Rows[k]["LeaveTypeId"].ToString() != "13")
                        {
                            frmdt = get_financial_dates(get_year(DateTime.Now.Date, false), Convert.ToInt32(dt1.Rows[k]["LeaveTypeId"].ToString()), "From");
                            todt = get_financial_dates(get_year(DateTime.Now.Date, false), Convert.ToInt32(dt1.Rows[k]["LeaveTypeId"].ToString()), "To");
                        }
                        else
                        {
                            frmdt = get_financial_dates(get_year(DateTime.Now.Date, true), Convert.ToInt32(dt1.Rows[k]["LeaveTypeId"].ToString()), "From");
                            todt = get_financial_dates(get_year(DateTime.Now.Date, true), Convert.ToInt32(dt1.Rows[k]["LeaveTypeId"].ToString()), "To");
                        }
                        using (SqlCommand cmd1 = new SqlCommand("dbo.getLeaveRecords", sc))
                        {
                            cmd1.CommandType = CommandType.StoredProcedure;
                            cmd1.Parameters.AddWithValue("@EmployeeCode", id);
                            cmd1.Parameters.AddWithValue("@LeaveID", dt1.Rows[k]["LeaveTypeId"].ToString());
                            {
                                cmd1.Parameters.AddWithValue("@FromDate", frmdt);
                                cmd1.Parameters.AddWithValue("@ToDate", todt);
                            }

                            DataSet dtatt1 = new DataSet();
                            SqlDataAdapter sdatt1 = new SqlDataAdapter(cmd1);
                            sdatt1.Fill(dtatt1);
                            if (dtatt1.Tables[0].Rows.Count > 0)
                            {
                                if (dtatt1.Tables[0].Rows[0][0].ToString() != "")
                                {
                                    if (dt1.Rows[k]["LeaveTypeId"].ToString() == "10")
                                    {
                                        DataTable dt11 = ExecuteMe.Select("SELECT distinct LeaveFrom  FROM workingentries where Employee_Code='" + empCode + "' AND UsedStatus!='Expired'  order by LeaveFrom desc", Connection.Salary.ToString());
                                        {
                                            dtl.Rows[k][2] = dt11.Rows.Count.ToString();
                                            array[k * 6 + 2] = dt11.Rows.Count.ToString();
                                        }
                                        dtl.Rows[k][3] = dtatt1.Tables[0].Rows[0][0].ToString();
                                        array[k * 6 + 3] = dtatt1.Tables[0].Rows[0][0].ToString();
                                        array[k * 6 + 4] = (Convert.ToDouble(dtl.Rows[k][2].ToString()) - Convert.ToDouble(dtatt1.Tables[0].Rows[0][0].ToString())).ToString(".00");
                                        dtl.Rows[k][4] = (Convert.ToDouble(dtl.Rows[k][2].ToString()) - Convert.ToDouble(dtatt1.Tables[0].Rows[0][0].ToString())).ToString(".00");

                                    }
                                    else
                                    {
                                        dtl.Rows[k][3] = dtatt1.Tables[0].Rows[0][0].ToString();
                                        array[k * 6 + 3] = dtatt1.Tables[0].Rows[0][0].ToString();
                                        array[k * 6 + 4] = (Convert.ToDouble(dtl.Rows[k][4]) - Convert.ToDouble(dtatt1.Tables[0].Rows[0][0].ToString())).ToString(".00");
                                        dtl.Rows[k][4] = (Convert.ToDouble(dtl.Rows[k][4]) - Convert.ToDouble(dtatt1.Tables[0].Rows[0][0].ToString())).ToString(".00");
                                    }
                                }
                            }
                        }
                    }
                }
            }
            for (int i = 0; i < array.Length / 6; i++)
            {
                employeeLeaves.Add(new EmployeeLeave(array[6 * i + 0], array[6 * i + 1], array[6 * i + 2], array[6 * i + 3], array[6 * i + 4], array[6 * i + 5]));
            }

            return employeeLeaves;
        }
        public static List<LeaveDetails> GetLeaveDetailed(string empCode,string leaveId)
        {
            List<LeaveDetails> leaveDetails = new List<LeaveDetails>();
            string id=string.Empty; 
            string query = "Select attendance_employee_code from salary_attendance_mapping where employee_code='" + empCode + "'";
            DataTable dtId = ExecuteMe.Select(query, Connection.Salary.ToString());
            if (dtId.Rows.Count <= 0)
            {
                return leaveDetails;
            }
            else
            {
                id = dtId.Rows[0][0].ToString();
            }

            string[] array = new string[] { "NO", "NO", "NO", "NO", "NO" };

            using (SqlConnection sc = ExecuteMe.SQLConnectionString("EmployeeAttendance"))
            using (SqlCommand cmd = new SqlCommand("Select * from EmployeeLeaves where AllowedLeaves>=0 And LeaveYear=" + get_year(DateTime.Now, false) + " And EmployeeId='" + id + "' And LeaveTypeId=" + leaveId, sc))
            {
                SqlDataAdapter sdatt = new SqlDataAdapter(cmd);
                DataTable dt1 = new DataTable();
                sdatt.Fill(dt1);
                if (dt1.Rows.Count > 0)
                {
                    string frmdt = "";
                    string todt = "";
                    if (leaveId != "12" && leaveId != "13")
                    {
                        frmdt = get_financial_dates(get_year(DateTime.Now.Date, false), Convert.ToInt32(leaveId), "From");
                        todt = get_financial_dates(get_year(DateTime.Now.Date, false), Convert.ToInt32(leaveId), "To");
                    }
                    else
                    {
                        frmdt = get_financial_dates(get_year(DateTime.Now.Date, true), Convert.ToInt32(leaveId), "From");
                        todt = get_financial_dates(get_year(DateTime.Now.Date, true), Convert.ToInt32(leaveId), "To");
                    }

                    //Previous
                    SqlCommand cmd1_P = new SqlCommand("select '' as 'SNO', CONVERT(VARCHAR(25), '" + frmdt + "', 4) as 'FromDate' ,CONVERT(VARCHAR(25), ToDate, 4) as 'ToDate' ,(DATEDIFF(DAY, '" + frmdt + "', ToDate)+1) as 'NOD',UPPER(ApprovedBy) as 'ApprovedBy',UPPER(Remarks) as 'Remark',LeaveStatus as 'Type',FromDate 'SortDate'  from LeaveEntries where EmployeeId=" + id + "  And LeaveTypeId=" + leaveId + "  And (FromDate<'" + frmdt + "' And ToDate>='" + frmdt + "') order by FromDate,LeaveStatus", sc);
                    SqlDataAdapter sdatt1_P = new SqlDataAdapter(cmd1_P);
                    DataTable dt11_P = new DataTable();
                    sdatt1_P.Fill(dt11_P);


                    //Middle
                    SqlCommand cmd1 = new SqlCommand("select '' as 'SNO', CONVERT(VARCHAR(25), FromDate, 4) as 'FromDate' ,CONVERT(VARCHAR(25), ToDate, 4) as 'ToDate' ,(DATEDIFF(DAY, FromDate, ToDate)+1) as 'NOD',UPPER(ApprovedBy) as 'ApprovedBy',UPPER(Remarks) as 'Remark',LeaveStatus as 'Type',FromDate 'SortDate'  from LeaveEntries where EmployeeId=" + id + "  And LeaveTypeId=" + leaveId + "  And (FromDate>='" + frmdt + "' And ToDate<='" + todt + "') order by FromDate,LeaveStatus", sc);
                    SqlDataAdapter sdatt1 = new SqlDataAdapter(cmd1);
                    DataTable dt11 = new DataTable();
                    sdatt1.Fill(dt11);
                    if (dt11.Rows.Count > 0)
                    {
                        dt11_P.Merge(dt11);
                    }


                    //AtLast
                    SqlCommand cmd1_L = new SqlCommand("select '' as 'SNO', CONVERT(VARCHAR(25), FromDate, 4) as 'FromDate' ,CONVERT(VARCHAR(25), '" + todt + "', 4) as 'ToDate' ,(DATEDIFF(DAY, FromDate, '" + todt + "')+1) as 'NOD',UPPER(ApprovedBy) as 'ApprovedBy',UPPER(Remarks) as 'Remark',LeaveStatus as 'Type',FromDate 'SortDate'  from LeaveEntries where EmployeeId=" + id + "  And LeaveTypeId=" + leaveId + "  And (FromDate<='" + todt + "' And ToDate>'" + todt + "') order by FromDate,LeaveStatus", sc);
                    SqlDataAdapter sdatt1_L = new SqlDataAdapter(cmd1_L);
                    DataTable dt11_L = new DataTable();
                    sdatt1_L.Fill(dt11_L);
                    if (dt11_L.Rows.Count > 0)
                    {
                        dt11_P.Merge(dt11_L);
                    }

                    if (dt11_P.Rows.Count > 0)
                    {
                        DataView dv = dt11_P.DefaultView;
                        dv.Sort = "SortDate Desc";
                        DataTable sortedDT = dv.ToTable();
                        sortedDT.Columns.Remove("SortDate");


                        array = new string[sortedDT.Rows.Count * 5];
                        int cnt = 0;
                        for (int kkk = 0; kkk < sortedDT.Rows.Count; kkk++)
                        {
                            array[cnt] = (kkk + 1) + ".";
                            cnt++;
                            array[cnt] = sortedDT.Rows[kkk]["FromDate"].ToString();
                            cnt++;
                            array[cnt] = sortedDT.Rows[kkk]["ToDate"].ToString();
                            cnt++;

                            if (sortedDT.Rows[kkk]["Type"].ToString() == "HalfDay")
                            {
                                array[cnt] = "Half Day";
                                cnt++;
                                array[cnt] = "1/2";
                                cnt++;
                            }
                            else
                            {
                                array[cnt] = "Full Day";
                                cnt++;
                                array[cnt] = sortedDT.Rows[kkk]["NOD"].ToString();
                                cnt++;
                            }
                        }
                    }
                }
            }
            int dateCalenderMinDate = GetLimit();
            for (int i = 0; i < array.Length / 5; i++)
            {
                leaveDetails.Add(new LeaveDetails(array[5 * i + 0], array[5 * i + 1], array[5 * i + 2], array[5 * i + 3], array[5 * i + 4],dateCalenderMinDate));
            }
            return leaveDetails;
        }
        protected static string get_financial_dates(int foryear, int leaveid, string type)
        {
            if (type == "From")
            {
                if (leaveid == 12 || leaveid == 13)
                {
                    if (foryear > 2014)
                        return foryear + "-09-01";// Original 08 replace to 09
                    else
                    {
                        return foryear + "-07-01";
                    }
                }
                if (leaveid == 10)
                    return "2014-01-01";
                {
                    return foryear + "-07-01";
                }
            }
            else
            {
                if (leaveid == 12 || leaveid == 13)
                    return foryear + 1 + "-08-31"; // Original 07 replace to 08
                {
                    return foryear + 1 + "-06-30";
                }
            }
        }

        protected static string set_financial_year(DateTime dateTime)
        {
            return (dateTime.Month >= 4 ? dateTime.Year.ToString() + "-" + (dateTime.Year + 1).ToString().Substring(2, 2) : (dateTime.Year - 1).ToString() + "-" + (dateTime.Year).ToString().Substring(2, 2));
        }

        protected static int get_year(DateTime dateTime, bool isvl)
        {
            if (isvl == true)
            {
                return (dateTime.Month >= 8 ? dateTime.Year : (dateTime.Year - 1));
            }
            else
            {
                return (dateTime.Month >= 7 ? dateTime.Year : (dateTime.Year - 1));
            }
        }
        #endregion

        public static EmployeeProfile GetProfile(string empCode) 
        {

            DataTable dt = ExecuteMe.Select("SELECT employee_code,first_name,deisgnation,santioneddeptt,panno,myudi,category,permanent_add,resident_add,contactno,emailid,blood_group,DATE_FORMAT(doj,'%d %b, %Y') 'DOJ',DATE_FORMAT(dob,'%d %b, %Y') 'DOB',DATE_FORMAT(celebrationdob,'%d %b, %Y') 'CELDOB',marital_status,State,District,fatherhusbandname,mothers_name FROM salary_management.emp_master WHERE employee_code='" + empCode+"'",Connection.Salary.ToString());
            EmployeeProfile profile = null;
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                profile= new EmployeeProfile(dr["first_name"].ToString(), dr["santioneddeptt"].ToString(), dr["deisgnation"].ToString(), dr["DOJ"].ToString(), dr["contactno"].ToString(), dr["blood_group"].ToString(), dr["employee_code"].ToString(), dr["emailid"].ToString(), dr["DOB"].ToString(), dr["CELDOB"].ToString(), dr["panno"].ToString(), dr["marital_status"].ToString(), dr["category"].ToString(), dr["resident_add"].ToString(), dr["permanent_add"].ToString(), dr["myudi"].ToString(), dr["State"].ToString(), dr["District"].ToString(), dr["fatherhusbandname"].ToString(), dr["mothers_name"].ToString(),GetEmpExperiences(empCode),GetEmpEducations(empCode));
                return profile;
            }
            else
            {
                return profile;
            }
        }
        public static List<EmpEducation> GetEmpEducations(string empCode)
        {
            List<EmpEducation> empEducations = new List<EmpEducation>();
            DataTable dataTable = ExecuteMe.Select("SELECT qualification,degree,board,specialization,`year`,type,percentage,DATE_FORMAT(updated_on,'%d.%m.%Y %r') 'LastUpdatedOn' FROM `emp_qualification` WHERE employee_code='"+empCode+"' AND degree is not NULL AND `year` is not NULL ORDER BY qual_order;", Connection.Salary.ToString());
            if (dataTable.Rows.Count > 0)
            {
                empEducations = dataTable.AsEnumerable().Select(x=>new EmpEducation(x["qualification"].ToString(), x["board"].ToString(), x["degree"].ToString(), x["specialization"].ToString(), x["year"].ToString(), x["type"].ToString(), x["percentage"].ToString(), x["LastUpdatedOn"].ToString())).ToList();
            }
            return empEducations;
        }
        public static List<EmpExperience> GetEmpExperiences(string empCode)
        {
            List<EmpExperience> empExperiences = new List<EmpExperience>();
            DataTable dataTable = ExecuteMe.Select("SELECT exp_area,employer,designation,DATE_FORMAT(doj,'%d.%m.%Y') 'DOJ',IFNULL(DATE_FORMAT(dor,'%d.%m.%Y'),'No') 'DOR',salary,DATE_FORMAT(updated_on,'%d.%m.%Y %r') 'LastUpdatedOn' FROM emp_experience WHERE employee_code='"+empCode+"';", Connection.Salary.ToString());
            if (dataTable.Rows.Count > 0)
            {
                empExperiences = dataTable.AsEnumerable().Select(x => new EmpExperience(x["exp_area"].ToString(), x["employer"].ToString(), x["designation"].ToString(), x["DOJ"].ToString(), x["DOR"].ToString(), x["salary"].ToString(), x["LastUpdatedOn"].ToString())).ToList();
            }
            return empExperiences;
        }

        public static bool IsWarden(string employeeCode)
        {
            DataTable dataTable = ExecuteMe.Select("SELECT * FROM hostel_attendaance.`employee` WHERE type IN ('Warden','Incharge','Admin','ChiefWarden') and id='"+employeeCode+"'", Connection.HostelR.ToString());
            if(dataTable.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsPermitedToDeleteToBeWatch(string empCode)
        {
            DataTable dt = ExecuteMe.Select("SELECT * FROM `othervalues` WHERE Type='To Be Watch Delete Permission' AND FIND_IN_SET('"+empCode+"',Text);",Connection.Attendance.ToString());
            return dt.Rows.Count > 0?true:false;
        }
        public static SetupHome GetSetupHome(string empCode) { 
           
            SetupHome home = new SetupHome();

            DataTable dtBasic = ExecuteMe.Select("SELECT first_name,deisgnation,santioneddeptt,A.employee_code,AppActive,AppLogout,AppStudentSearch,AppFacultySearch,AppToBeWatch,AppSalary,ForceChangePassword FROM emp_master A,user_login B WHERE A.employee_code=B.Employee_Code AND A.`status`='Active' AND A.employee_code='" + empCode + "'",Connection.Salary.ToString());
            if (dtBasic.Rows.Count > 0)
            {
                home.Dp = "https://glauniversity.in:8088//assets/profiles/" + dtBasic.Rows[0]["employee_code"] + ".jpg"; 
                home.Name=Export.ToTitle(dtBasic.Rows[0]["first_name"].ToString());
                home.Designation=Export.ToTitle(dtBasic.Rows[0]["deisgnation"].ToString());
                home.Department = dtBasic.Rows[0]["santioneddeptt"].ToString();
                home.EmpCode = dtBasic.Rows[0]["employee_code"].ToString();
                home.IsChangePassword = Convert.ToInt32(dtBasic.Rows[0]["ForceChangePassword"].ToString());
                home.IsShowSalary = Convert.ToInt32(dtBasic.Rows[0]["AppSalary"].ToString());
                home.IsToBeWatch = Convert.ToInt32(dtBasic.Rows[0]["AppToBeWatch"].ToString());
                home.IsStaffSearch = Convert.ToInt32(dtBasic.Rows[0]["AppFacultySearch"].ToString());
                home.IsStudentSearch = Convert.ToInt32(dtBasic.Rows[0]["AppStudentSearch"].ToString());
                home.IsLogout = Convert.ToInt32(dtBasic.Rows[0]["AppLogout"].ToString());
                home.IsAppActive = Convert.ToInt32(dtBasic.Rows[0]["AppActive"].ToString());
                home.IsToBeWatchDelete = IsPermitedToDeleteToBeWatch(empCode) == true ? 1 : 0;
                home.IsWarden = IsWarden(empCode) ? "Yes" : "No";

                home.TextSlider= Export.GetPostersForApp("App. Poster - Text Slide", true);
                home.ImageSlider= Export.GetPostersForApp("App. Poster - Events", false);

                string attendance=string.Empty;
                DataTable D = ExecuteMe.Select("Select attendance_employee_code from salary_management.salary_attendance_mapping where employee_code='" + empCode + "';", Connection.Salary.ToString());
                if (D.Rows.Count > 0)
                {
                    using (SqlConnection sc = ExecuteMe.SQLConnectionString("EmployeeAttendance"))
                    using (SqlCommand cmd = new SqlCommand("Select FORMAT(CAST(InTime AS DATETIME),'hh:mm tt') 'In',FORMAT(CAST(OutTime AS DATETIME),'hh:mm tt') 'Out',CASE WHEN StatusCode='A' THEN 'Absent' WHEN StatusCode='P' THEN 'Present' ELSE StatusCode END as 'Status',OutDeviceId,InDeviceId,EarlyBy,LateBy from AttendanceLogs where EmployeeId='" + D.Rows[0][0].ToString() + "' And AttendanceDate='" + DateTime.Now.Date.ToString("yyyy-MM-dd") + "'", sc))
                    {
                        SqlDataAdapter sdatt = new SqlDataAdapter(cmd);
                        DataTable D1 = new DataTable();
                        sdatt.Fill(D1);

                        if (D1.Rows.Count > 0)
                        {
                            string ss = "";
                            if (D1.Rows[0]["LateBy"].ToString() != "" && D1.Rows[0]["LateBy"].ToString() != "0")
                            {
                                int v = Convert.ToInt32(D1.Rows[0]["LateBy"].ToString());
                                int h = (v / 60);
                                string vs = h + " Hours";
                                if ((v - (h * 60)) > 0)
                                {
                                    vs = vs + " & " + (v - (h * 60)) + " Min.";
                                }
                                ss = "Late In : " + vs;
                            }
                            if (D1.Rows[0]["EarlyBy"].ToString() != "" && D1.Rows[0]["EarlyBy"].ToString() != "0")
                            {
                                int v = Convert.ToInt32(D1.Rows[0]["EarlyBy"].ToString());
                                int h = (v / 60);
                                string vs = h + " Hours";
                                if ((v - (h * 60)) > 0)
                                {
                                    vs = vs + " & " + (v - (h * 60)) + " Min.";
                                }

                                if (ss.Length > 0)
                                {
                                    ss = ss + ", ";
                                }
                                ss = ss + "Early Out : " + vs;
                            }
                            if (ss == "" || ss == ", ")
                            {
                                ss = "NO";
                            }
                            attendance = ((D1.Rows[0]["InDeviceId"].ToString() == "SE" || D1.Rows[0]["InDeviceId"].ToString() == "") ? "Wait" : D1.Rows[0]["In"].ToString()) + "$" + ((D1.Rows[0]["OutDeviceId"].ToString() == "SE" || D1.Rows[0]["OutDeviceId"].ToString() == "") ? "Wait" : D1.Rows[0]["Out"].ToString()) + "$" + D1.Rows[0]["Status"].ToString() + "$" + ss;
                        }
                        else
                        {
                            attendance = "N.A.$N.A.$Not Available$NO";
                        }
                    }
                }
                else
                {
                    attendance = "N.A.$N.A.$Not Available$NO";
                }
                string[] aa=attendance.Split('$');
                home.empAttendance.InTime = aa[0];
                home.empAttendance.OutTime = aa[1];
                home.empAttendance.PresentStatus = aa[2];
                home.empAttendance.LiEoStatus = aa[3];
                return home;
            }
            else
            {
                return home;
            }
        }

        public static List<Salary> GetSalary(string empCode,int salYear)
        { 
            List<Salary> list = new List<Salary>();

            if (Export.CheckAccess(empCode, "AppSalary"))
            {
                DataTable dt = ExecuteMe.Select("Select SALMONTH 'Month',WORKDAYS,TOT_ER,TOT_DUD,NET_PAY,GRS_SAL from salary_management.monthlysalarydescription where `EMPLOYEE CODE`='" + empCode + "' And RIGHT(SALMONTH,4)='" + salYear + "' ORDER BY FIELD(SUBSTRING_INDEX(SALMONTH,', ',1),'January','February','March','April','May','June','July','August','September','October','November','December')  DESC", Connection.Salary.ToString());

                list = dt.AsEnumerable().Select(x => new Salary(x["Month"].ToString(), x["WORKDAYS"].ToString(), x["GRS_SAL"].ToString(), x["TOT_DUD"].ToString(), x["NET_PAY"].ToString(), x["TOT_ER"].ToString(),empCode)).ToList();
            }
            else
            {
                return list;
            }

            return list;
        }

        public static List<EventCalender> GetEventCalenders(string dateTill)
        {
            List < EventCalender > list = new List<EventCalender>();
            string q = "Select Caption,Department,Venue,EventType,DATE_FORMAT(StartOn,'%d %b, %Y') 'Start',DATE_FORMAT(ExpireOn,'%d %b, %Y') 'End',Message  from event_calendar where `Status`!='Deleted' And ExpireOn>='" + dateTill + "' ORDER BY StartOn DESC,EventType";
            DataTable dataTable = ExecuteMe.Select(q,Connection.Attendance.ToString());
            if (dataTable.Rows.Count > 0)
            {
                list = dataTable.AsEnumerable().Select(x => new EventCalender(x["Caption"].ToString(), x["Message"].ToString(), x["EventType"].ToString(), x["Department"].ToString(), x["Start"].ToString(), x["End"].ToString(), x["Venue"].ToString())).ToList();
            }
            return list;
        }

        public static List<Notification> GetNotifications(string empId,string UserType)
        {
            List<Notification> list = new List<Notification>();
            DataTable QChk = ExecuteMe.Select("Select * from prepfeedbacktypes where Notices='Yes'", Connection.Attendance.ToString());
            if (QChk.Rows.Count <= 0)
            {
                return list;
            }

            DataTable baseurltab = ExecuteMe.Select("Select Tag,Site from siteurls where Type='Tags'", Connection.Attendance.ToString());

            string[] array = new string[1] { "No" };

            string empl = "select employee_code FROM salary_management.emp_master where employee_code='" + empId + "' and STATUS='Active'";
            DataTable employee = ExecuteMe.Select(empl, Connection.Attendance.ToString());
            DataTable empOrStu = new DataTable();
            // if employee
            if (employee.Rows.Count > 0)
            {
                DataTable getbasic = ExecuteMe.Select("select santioneddeptt,gender from salary_management.emp_master where employee_code='" + empId + "'", Connection.Attendance.ToString());

                empOrStu = ExecuteMe.Select("select DISTINCT A.ReferenceNoForFile from (select DISTINCT A.ReferenceNoForFile from event_calendar A where A.STATUS!='Deleted' and A.session=(select CurrentSession from campus_session_mapping where CampusCode='101' and ApplicationCode='0' and IsActive='1' and AdmissionSubSession='Summer') and  A.ComeFrom='Advertisement Data' and A.Department in ('" + getbasic.Rows[0]["santioneddeptt"].ToString() + "','All') and A.Gender IN ('" + getbasic.Rows[0]["gender"].ToString() + "','All')) A LEFT JOIN (select DISTINCT ReferenceNoForFile from notice_logs_external where  UniversityRollNo='" + empId + "') B ON A.ReferenceNoForFile=B.ReferenceNoForFile where B.ReferenceNoForFile is NULL and A.ReferenceNoForFile is NOT NULL;", Connection.Attendance.ToString());
            }
            // if student
            DataTable stud = ExecuteMe.Select("select MRollNo from student_semester where MRollNo='" + empId + "'", Connection.Attendance.ToString());
            if (stud.Rows.Count > 0)
            {
                DataTable getbasic = ExecuteMe.Select("select Gender from gla_student_management.student_semester A,gla_student_management.student_master B where  A.Student_ID=B.Student_ID and MRollNo='" + empId + "'", Connection.Attendance.ToString());
                empOrStu = ExecuteMe.Select("select DISTINCT A.ReferenceNoForFile from (select DISTINCT A.ReferenceNoForFile from event_calendar A,event_calendar_courses B,student_semester C,student_master D where A.STATUS!='Deleted' and A.Gender in ('" + getbasic.Rows[0][0].ToString() + "','All') and A.session=(select CurrentSession from campus_session_mapping where CampusCode=C.CampusCode AND AdmissionSubSession=C.AdmissionSubSession and ApplicationCode='0' and IsActive='1') and A.TransactionID=B.MainID  and B.PcourseCode=C.Course_Code and C.student_ID=D.Student_ID and C.MRollNo='" + empId + "' ) A LEFT JOIN (select DISTINCT ReferenceNoForFile from notice_logs_external where  UniversityRollNo='" + empId + "') B ON A.ReferenceNoForFile=B.ReferenceNoForFile where B.ReferenceNoForFile is NULL and A.ReferenceNoForFile is NOT NULL", Connection.Attendance.ToString());
            }
            //// if employee
            //if (employee.Rows.Count > 0)
            //{
            //    empOrStu = ExecuteMe.Select("select DISTINCT A.ReferenceNoForFile from (select DISTINCT A.ReferenceNoForFile from event_calendar A where A.STATUS!='Deleted' and A.session=(select CurrentSession from campus_session_mapping where CampusCode='101' and ApplicationCode='0' and IsActive='1') and  A.ComeFrom='Advertisement Data') A LEFT JOIN (select DISTINCT ReferenceNoForFile from notice_logs_external where  UniversityRollNo='" + empId + "') B ON A.ReferenceNoForFile=B.ReferenceNoForFile where B.ReferenceNoForFile is NULL and A.ReferenceNoForFile is NOT NULL;", Connection.Attendance.ToString());
            //}
            //// if student
            //DataTable stud = ExecuteMe.Select("select MRollNo from student_semester where MRollNo='" + empId + "'", Connection.Attendance.ToString());
            //if (stud.Rows.Count > 0)
            //{
            //    empOrStu = ExecuteMe.Select("select DISTINCT A.ReferenceNoForFile from (select DISTINCT A.ReferenceNoForFile from event_calendar A,event_calendar_courses B,student_semester C,student_master D where A.STATUS!='Deleted' and A.session=(select CurrentSession from campus_session_mapping where CampusCode='101' and ApplicationCode='0' and IsActive='1') and A.TransactionID=B.MainID  and B.PcourseCode=C.Course_Code and C.student_ID=D.Student_ID and C.MRollNo='" + empId + "' ) A LEFT JOIN (select DISTINCT ReferenceNoForFile from notice_logs_external where  UniversityRollNo='" + empId + "') B ON A.ReferenceNoForFile=B.ReferenceNoForFile where B.ReferenceNoForFile is NULL and A.ReferenceNoForFile is NOT NULL", Connection.Attendance.ToString());
            //}

            //  DataTable ref1= ExecuteMe.Select("select DISTINCT A.ReferenceNoForFile from (select DISTINCT A.ReferenceNoForFile from event_calendar A,event_calendar_courses B,student_semester C,student_master D where A.STATUS!='Deleted' and A.session=(select * from current_session) and A.TransactionID=B.MainID  and B.PcourseCode=C.Course_Code and C.student_ID=D.Student_ID and C.MRollNo='"+empId+"' ) A LEFT JOIN (select DISTINCT ReferenceNoForFile from notice_logs_external where  UniversityRollNo='"+empId+"') B ON A.ReferenceNoForFile=B.ReferenceNoForFile where B.ReferenceNoForFile is NULL and A.ReferenceNoForFile is NOT NULL",Connection.Attendance.ToString());
            for (int i = 0; i < empOrStu.Rows.Count; i++)
            {
                string q = "INSERT INTO notice_logs_external(Session,Attachment,EventCalendarId,UniversityRollNo,ComeFrom,Type,Caption,Message,MessageOn,UploadedBy,UploadedFrom,ReferenceNoForFile,VideoLink,AttachmentType,FileName)  (select (select CurrentSession from campus_session_mapping where CampusCode='101' and ApplicationCode='0' and IsActive='1' and AdmissionSubSession='Summer'),Attachment,TransactionID,'" + empId + "',ComeFrom,'Advertisement',Caption,Message,UploadedOn,UploadedByName,UploadFrom,ReferenceNoForFile,VideoLink,AttachmentType,FileName from event_calendar where ReferenceNoForFile='" + empOrStu.Rows[i][0] + "' )";
                ExecuteMe.DeleteInsertUpdate(q, Connection.Attendance.ToString());
            }


            DataTable D = ExecuteMe.Select("Select DISTINCT TransactionID,A.UploadedByName 'By',A.`Start`,A.End,A.Caption,A.Message,CAST(A.Image as CHAR) 'Image',Video,CAST(UploadedOn as CHAR) 'UploadedOn',SeenStatus,AttachmentType from ((Select DISTINCT TransactionID,UploadedByID,UploadedByName,DATE_FORMAT(StartOn,'%d %b') 'Start',DATE_FORMAT(ExpireOn,'%d %b') 'End',Caption,Message,IF(IsContainImage='No','',CAST(CONCAT('http://glauniversity.in/Students/Notices/',CAST(GroupNo as CHAR) ,IsContainImage) as CHAR)) 'Image',StartOn,DATE_FORMAT(UploadedOn,'%d.%m.%Y') 'UploadedOn','' as Video,1 as SeenStatus,IF(C.IsContainImage='No','',C.IsContainImage) 'AttachmentType' from glauexam.student_master_exam A, section_master B , notice C where A.University_Roll_No='"+empId+ "' And C.`Session`=(Select CurrentSession from gla_student_management.campus_session_mapping D WHERE D.IsActive=1 AND D.ApplicationCode=0 AND D.CampusCode=C.CampusCode and AdmissionSubSession='Summer') And A.Student_ID=B.Student_ID And B.Section_ID=C.Section And C.`Status`!='Deleted' And (DATE(now())>=C.StartOn) ORDER BY StartOn DESC,UploadedOn Desc) UNION (Select TransactionID,UploadedByID,UploadedByName,DATE_FORMAT(StartOn,'%d %b') 'Start',DATE_FORMAT(ExpireOn,'%d %b') 'End',Caption,Message,IF(IsContainImage='No','',CONCAT('http://glauniversity.in/Students/Notices/',GroupNo,IsContainImage)) 'Image',StartOn,DATE_FORMAT(UploadedOn,'%d.%m.%Y') 'UploadedOn','' as Video,1 as SeenStatus,IF(D.IsContainImage='No','',D.IsContainImage) 'AttachmentType' from glauexam.student_master_exam A, student_semester B, course C, notice D where A.University_Roll_No='" + empId+ "' And A.Student_ID=B.Student_ID And B.Course_Code=C.`Code` And C.Main=D.Course And C.Tag=D.Branch And B.Semester=D.Semester And D.Section='All' And D.`Session`=(Select CurrentSession from gla_student_management.campus_session_mapping E WHERE E.IsActive=1 AND E.ApplicationCode=0 AND E.CampusCode=B.CampusCode and AdmissionSubSession='Summer') And D.`Status`!='Deleted' And (DATE(now())>=D.StartOn) ORDER BY D.StartOn DESC,D.UploadedOn Desc) UNION (Select TransactionID, ComeFrom as  'UploadedByID', CONCAT(CAST(ComeFrom as CHAR),IF(SeenStatus=0,'@','@@')) as 'UploadedByName', DATE_FORMAT(MessageOn,'%d %b') 'Start',DATE_FORMAT(MessageOn,'%d %b') 'End',Caption,Message,IF(Attachment=0,'No',CONCAT('http://glauniversity.in/Students/EventCalendar/Advertisement/',FileName,AttachmentType)) as 'Image',MessageOn as 'StartOn',DATE_FORMAT(MessageOn,'%d.%m.%Y') as 'UploadedOn',IF((VideoLink is NULL or VideoLink=''),'No',VideoLink) 'Video',SeenStatus,AttachmentType from notice_logs_external where UniversityRollNo='" + empId+ "' And VisibleTo IN ('All','"+UserType+"')  ORDER BY MessageOn DESC, UpdatedOn Desc limit 200) UNION (Select Id as 'TransactionID', 'GLA University' as  'UploadedByID', 'GLA University$$' as 'UploadedByName', DATE_FORMAT(AddedOn,'%d %b') 'Start',DATE_FORMAT(EventDate,'%d %b') 'End','Highlights' as 'Caption',Title as 'Message',CAST(CONCAT('http://glauniversity.in/res/',CAST(ReferenceNo as CHAR) ,'.jpg') as CHAR) as 'Image',DATE(AddedOn) as 'StartOn',DATE(AddedOn) as 'UploadedOn','' as Video,1 as SeenStatus ,'.jpg' as AttachmentType  from wall_summary where `Status`='Active' And Type='Poster') UNION (Select TransactionID, ComeFrom as  'UploadedByID', CONCAT(CAST(ComeFrom as CHAR),IF(SeenStatus=0,'@','@@')) as 'UploadedByName', DATE_FORMAT(MessageOn,'%d %b') 'Start',DATE_FORMAT(MessageOn,'%d %b') 'End',Caption,Message,IF(Attachment=0,'No',CONCAT('http://glauniversity.in/Students/EventCalendar/Advertisement/',FileName,AttachmentType)) as 'Image',MessageOn as 'StartOn',DATE_FORMAT(MessageOn,'%d.%m.%Y') as 'UploadedOn',IF((VideoLink is NULL or VideoLink=''),'No',VideoLink) 'Video',SeenStatus,AttachmentType from lms.notification_new_admission where UniversityRollNo='" + empId + "'  ORDER BY MessageOn DESC, UpdatedOn Desc limit 200)) A ORDER BY A.StartOn DESC,A.UploadedOn Desc;", Connection.Attendance.ToString());
            if (D.Rows.Count > 0)
            {
                string mainins = "insert into notice_logs (`Session`,UniversityRollNo,NoticeId,SeenOn,SeenFrom,NoticeType) values ";
                string ins = "";

                string[] Pre = new string[] { "-1" };
                string[] Pre_W = new string[] { "-1" };
                DataTable D_A = ExecuteMe.Select("(Select GROUP_CONCAT(CAST(NoticeId as CHAR)) 'Not' from notice_logs where `Session`='"+Export.GetDefaultCurrentSession()+"' And UniversityRollNo = '" + empId + "' And NoticeType='Notice')", Connection.Attendance.ToString());
                if (D_A.Rows.Count > 0 && D_A.Rows[0][0].ToString().Length > 0)
                {
                    Pre = D_A.Rows[0][0].ToString().Split(',');
                }
                DataTable D_W = ExecuteMe.Select("(Select GROUP_CONCAT(CAST(NoticeId as CHAR)) 'Not' from notice_logs where `Session`='"+Export.GetDefaultCurrentSession()+"' And UniversityRollNo = '" + empId + "' And NoticeType='Highlight')", Connection.Attendance.ToString()); // current session UniversityRollNo contain rollno + employee code so campus_session_mapping is not possible
                if (D_W.Rows.Count > 0 && D_W.Rows[0][0].ToString().Length > 0)
                {
                    Pre_W = D_W.Rows[0][0].ToString().Split(',');
                }
                array = new string[D.Rows.Count * (D.Columns.Count + 1)];
                for (int i = 0; i < array.Length; i++)
                {
                    array[i] = "No";
                }

                int cnt = 0;
                for (int i = 0; i < D.Rows.Count; i++)
                {
                    if (D.Rows[i]["Image"].ToString().StartsWith("Found#"))
                    {
                        string[] splt = D.Rows[i]["Image"].ToString().Split('#');
                        if (splt.Length == 3)
                        {
                            string baseurl = "";
                            DataRow[] DR = baseurltab.Select("Tag = '" + splt[1] + "'");
                            if (DR.Length > 0)
                            {
                                D.Rows[i]["Image"] = DR[0][1].ToString() + "/" + splt[2];
                            }
                            else
                            {
                                D.Rows[i]["Image"] = "No";
                            }
                        }
                        else
                        {
                            D.Rows[i]["Image"] = "No";
                        }
                    }



                    string Cat = "Old";
                    if (D.Rows[i]["By"].ToString().Contains("@"))
                    {
                        if (D.Rows[i]["By"].ToString().Contains("@@"))
                        {

                        }
                        else
                        {
                            Cat = "New";
                        }
                        D.Rows[i]["By"] = D.Rows[i]["By"].ToString().Replace("@", "");
                    }
                    else
                    {
                        if (D.Rows[i]["By"].ToString().Contains("$$"))
                        {
                            D.Rows[i]["By"] = D.Rows[i]["By"].ToString().Replace("$$", "");
                            if (Array.IndexOf(Pre_W, D.Rows[i][0].ToString()) < 0)
                            {
                                Cat = "New";
                                ins = ins + " ('"+Export.GetDefaultCurrentSession()+"','" + empId + "','" + D.Rows[i][0].ToString() + "',now(),'" + HttpContext.Current.Request.UserHostAddress + "','Highlight'),";
                            }
                        }
                        else
                        {
                            if (Array.IndexOf(Pre, D.Rows[i][0].ToString()) < 0)
                            {
                                Cat = "New";
                                ins = ins + " ('"+Export.GetDefaultCurrentSession()+"','" + empId + "','" + D.Rows[i][0].ToString() + "',now(),'" + HttpContext.Current.Request.UserHostAddress + "','Notice'),";
                            }
                        }
                    }
                    for (int j = 0; j < D.Columns.Count; j++)
                    {
                        array[cnt] = D.Rows[i][j].ToString();
                        cnt++;
                    }
                    array[cnt] = Cat;
                    cnt++;
                }

                for (int i = 0; i < array.Length / 12; i++)
                {
                    list.Add(new Notification(Convert.ToInt32(array[12 * i + 0]), array[12 * i + 1],Convert.ToInt32(array[12 * i + 9]), array[12 * i + 2], array[12 * i + 3], array[12 * i + 4], array[12 * i + 5], array[12 * i + 6],"", array[12 * i + 7],"", array[12 * i + 8], array[12 * i + 10]));
                }

                if (ins.Length > 0)
                {
                    ExecuteMe.DeleteInsertUpdate(mainins + ins.Substring(0, ins.Length - 1), Connection.Attendance.ToString());
                }

                if (empId.Contains("-"))
                {
                    ExecuteMe.DeleteInsertUpdate("update lms.notification_new_admission set SeenStatus=1,SeenOn=now(),SeenFrom='" + HttpContext.Current.Request.UserHostAddress + "' where UniversityRollNo='" + empId + "' And SeenStatus=0;", Connection.Attendance.ToString());
                }
                else
                {
                    ExecuteMe.DeleteInsertUpdate("update notice_logs_external set SeenStatus=1,SeenOn=now(),SeenFrom='" + HttpContext.Current.Request.UserHostAddress + "' where UniversityRollNo='" + empId + "' And SeenStatus=0;", Connection.Attendance.ToString());
                }

            }
            return list;
        }

        #region Hostel Details
        public static List<string> GetAllHostels()
        {
            var list = new List<string>();
            DataTable dataTable = ExecuteMe.Select("SELECT DISTINCT hname FROM hostel.hostelmaster where `session`=(SELECT CurSession FROM `current_session`) ORDER BY htype,hname", Connection.Hostel.ToString());
            if (dataTable.Rows.Count>0)
            {
                list=dataTable.AsEnumerable().Select(x=> x["hname"].ToString()).ToList();
            }
            return list;
        }
        public static List<Hierarchy> GetHostelHierarchy(string hname)
        {
            List<Hierarchy> list = new List<Hierarchy>();
            DataTable dataTable=ExecuteMe.Select("Select Tag,A.Employee_Code,PostName,Employee_Name,LOWER(emailid) 'Email',IF(ForLevel > 2, contactno, '---') 'Cnt' from myhierarchy A, salary_management.emp_master B where A.Employee_Code = B.employee_code AND HierarchyType='Hostel' And Tag='"+hname+ "' And Course_Code!= 'Employee' And ForLevel>2 and B.`status`='Active' ORDER BY Course_Code,Semester,ForLevel;", Connection.Attendance.ToString());
            if(dataTable.Rows.Count>0)
            {
                list=dataTable.AsEnumerable().Select(x=> new Hierarchy(x["Tag"].ToString(), x["PostName"].ToString(),Export.ToTitle(x["Employee_Name"].ToString()), x["Employee_Code"].ToString(), x["Email"].ToString(), x["Cnt"].ToString())).ToList();
            }
            return list;
        }

        public static List<string> GetEligibleHostels(string empCode)
        {
            var list = new List<string>();
            DataTable dataTable = ExecuteMe.Select("SELECT DISTINCT hostel FROM  hostel_attendaance.`employee_login_permission` WHERE userid='"+empCode+"' AND `status`='Approved' ORDER BY hostel", Connection.HostelR.ToString());
            if (dataTable.Rows.Count > 0)
            {
                list = dataTable.AsEnumerable().Select(x => x["hostel"].ToString()).ToList();
            }
            return list;
        }

        public static List<StudentLeaveDetails> StudentLeaveDetails(string hostelName,string status,string leaveType)
        {
            List<StudentLeaveDetails> studentLeaveDetails = new List<StudentLeaveDetails>();
            DataTable dataTable = ExecuteMe.Select("SELECT id,CONCAT(name,'(',univroll,')') 'Name',DATE_FORMAT(datefrom,'%d-%b-%Y') 'DateFrom',DATE_FORMAT(dateto,'%d-%b-%Y') 'DateTo',`status`,emp_remark,purpose,place,district,CONCAT(course,'-',branch) 'Course',hostelname,roomno,remark FROM studentleave where leavetype='"+leaveType+"' and status='"+status+"' and hostelname='"+hostelName+"' and datefrom >='"+DateTime.Now.ToString("yyyy-MM-dd")+"'", Connection.HostelR.ToString());
            if (dataTable.Rows.Count > 0)
            {
                studentLeaveDetails = dataTable.AsEnumerable().Select(x => new StudentLeaveDetails(Convert.ToInt32(x["id"].ToString()), x["Name"].ToString(), x["DateFrom"].ToString(), x["DateTo"].ToString(), x["status"].ToString(), x["emp_remark"].ToString(), x["purpose"].ToString(), x["place"].ToString(), x["district"].ToString(), x["Course"].ToString(), x["hostelname"].ToString(), x["roomno"].ToString(), x["remark"].ToString())).ToList();
            }
            return studentLeaveDetails;
        }

        public static ApiResponse ApprovedHostelLeave(string id, string employeeid, string employeeremark,string operation)
        {
            string status = "Permitted", employeename=string.Empty;
            ApiResponse apiResponse = new ApiResponse();
            DataTable dtEmp = ExecuteMe.Select("SELECT first_name FROM salary_management.emp_master WHERE employee_code='"+ employeeid + "'", Connection.Salary.ToString());
            if (dtEmp.Rows.Count > 0)
            {
                employeename = dtEmp.Rows[0][0].ToString();
            }

            string query;
            query = "select count(*),leavetype,gender,univroll,datefrom,librarycode,status,mbno from studentleave where id='" + id + "'";
            DataTable dt2 = ExecuteMe.Select(query,Connection.HostelR.ToString());
            string leavecount = dt2.Rows[0][0].ToString();
            status = dt2.Rows[0][6].ToString();
            if (Convert.ToInt32(leavecount) != 0)
            {
                if (operation == "Approved")
                {
                    if (dt2.Rows[0][1].ToString().Equals("Leave") && status.ToString().Equals("Request") && dt2.Rows[0][2].ToString().Equals("M"))
                    {
                        // Approved leave
                        ExecuteMe.DeleteInsertUpdate("update studentleave set status='Permitted',hostel_security_status='Permitted',maingate_security_status='Request',emp_remark='" + employeeremark.Replace("'", "") + "',authorized_by='" + employeename + "',authorized_date=now(),essl_leave_id='na',msg_status='0' where id='" + id + "'", Connection.HostelR.ToString());

                        apiResponse.Status = "Success";
                        apiResponse.Message = "Assigned leave successfully for boys.";
                    }
                    else if (dt2.Rows[0][1].ToString().Equals("Leave") && status.ToString().Equals("Request") && dt2.Rows[0][2].ToString().Equals("F"))
                    {
                        // Approved leave

                        ExecuteMe.Select("update studentleave set status='Permitted',hostel_security_status='Request',msg_status='0',emp_remark='" + employeeremark.Replace("'", "") + "',authorized_by='" + employeename + "',authorized_date=now(),essl_leave_id='na',leavetype='" + dt2.Rows[0]["leavetype"].ToString() + "' where id='" + id + "'", Connection.HostelR.ToString());


                        ExecuteMe.Select("update daily_in_out set hostel_security_status_intime='Permitted',maingate_security_outing_status=null where univroll='" + dt2.Rows[0][3].ToString() + "' and security_location='warden' and maingate_security_outing_status='Request'", Connection.HostelR.ToString());
                        apiResponse.Status = "Success";
                        apiResponse.Message = "Assigned leave successfully for girls.";

                    }
                    else if (dt2.Rows[0][0].ToString().Equals("Outing") && status.ToString().Equals("Permitted") && dt2.Rows[0][2].ToString().Equals("M"))
                    {
                        apiResponse.Status = "Success";
                        // Approved outing
                        apiResponse.Message = "Outing is not permitted for boys.";
                    }
                    else if (dt2.Rows[0][0].ToString().Equals("Outing") && status.ToString().Equals("Request") && dt2.Rows[0][2].ToString().Equals("F"))
                    {
                        // Approved outing
                        query = "select name,course,branch,hname,roomno,mbnos,year,mbnoh,attendace,cpi,barcode,gender,district from hostelmaster where regno='" + dt2.Rows[0][3].ToString() + "'";
                        DataTable dt3 = ExecuteMe.Select(query, Connection.HostelR.ToString());

                        if (dt3.Rows.Count > 0)
                        {

                            string name = dt3.Rows[0][0].ToString();
                            string course = dt3.Rows[0][1].ToString();
                            string branch = dt3.Rows[0][2].ToString();
                            string hname = dt3.Rows[0][3].ToString();
                            string roomno = dt3.Rows[0][4].ToString();

                            string mbno = dt3.Rows[0][5].ToString();

                            string year = dt3.Rows[0][6].ToString();
                            string mbnoh = dt3.Rows[0][7].ToString();

                            string attendance = dt3.Rows[0][8].ToString();
                            string cpi = dt3.Rows[0][9].ToString();

                            string librarycode = dt3.Rows[0][10].ToString();
                            string district1 = dt3.Rows[0][12].ToString();
                            string gender2 = dt3.Rows[0][11].ToString();

                            ExecuteMe.DeleteInsertUpdate("insert into daily_in_out(id,univroll,name,course,semester,hostelname,roomno,mbno,mbnoh,hostel_security_status_outime,maingate_security_outing_status,hostel_security_name_outime,hostel_security_approval_outime,outingplace,librarycode,city,security_location,gender,outingtype,approvaldate,leaveid) values('0','" + dt2.Rows[0][3].ToString() + "','" + name + "','" + course + "','" + year + "','" + hname + "','" + roomno + "','" + mbno + "','" + mbnoh + "','Permitted','Request','" + employeename + "','" + dt2.Rows[0][4].ToString() + "','Mathura','" + dt2.Rows[0][5].ToString() + "','" + district1 + "','warden','F','Special','" + dt2.Rows[0][4].ToString() + "','" + id + "')", Connection.HostelR.ToString());

                            // updating in leave tabel

                            ExecuteMe.DeleteInsertUpdate("update studentleave set status='Permitted',emp_remark='" + employeeremark + "',msg_status='0',authorized_by='" + employeename + "',authorized_date=now(),essl_leave_id='no',msg_status='1' where id='" + id + "'", Connection.HostelR.ToString());

                            apiResponse.Status = "Success";
                            apiResponse.Message = "Approved outing successfully.";
                        }


                    }
                    else
                    {
                        apiResponse.Status = "Error";
                        apiResponse.Message = "Hostel Booking details are not available";

                    }
                }
                else if (operation == "Cancelled")
                {
                    if (dt2.Rows[0][2].ToString().Equals("F"))
                    {
                        ExecuteMe.DeleteInsertUpdate("update studentleave set status='Not-Permitted',hostel_security_status=null,emp_remark='" + employeeremark.Replace("'","") + "',authorized_by='" + employeename + "',authorized_date=now(),essl_leave_id='0' where id='" + id + "'",Connection.HostelR.ToString());
                    }
                    else if (dt2.Rows[0][2].ToString().Equals("M"))
                    {
                        ExecuteMe.DeleteInsertUpdate("update studentleave set status='Not-Permitted',hostel_security_status=null,maingate_security_status=null,emp_remark='" + employeeremark.Replace("'", "") + "',authorized_by='" + employeename + "',authorized_date=now(),essl_leave_id='0' where id='" + id + "'",Connection.HostelR.ToString());
                    }
                    string message = "Dear Student, Your Leave - Outing - Relaxation request has been cancelled by Hostel Authority kindly visit hostel portal for more details. Regards GLAU";
                    
                    ExecuteMe.DeleteInsertUpdate("insert into boyshostelattendance.messagerepository(Heading,Type,SendingDate,remarks,Createdfrom,createdon,sendstatus,message,sendingto,sendingtype,mobilemessage,mbno,email,detailupdate) select 'Leave / Outing Cancelled By Warden','Message',now(),'Message','Assign Leave Outing Page from Hostel Portal.',now(),'Pending','" + message + "',regno,'Student','" + message + "',mbnos,email,'1' from hostel_attendaance.hostelmaster WHERE (regno='" + dt2.Rows[0]["univroll"].ToString() + "' or barcode='" + dt2.Rows[0]["univroll"].ToString() + "') and (mbnos <> ' ' or mbnos <>NULL )and `Status`='Reported';",Connection.HostelR.ToString());

                    apiResponse.Status = "Success";
                    apiResponse.Message = "Student Leave Successfully Cancelled";
                }
                else
                {
                    apiResponse.Status = "Error";
                    apiResponse.Message = "Sorry,Leave operation details are not valid.";
                }
            }
            else
            {
                apiResponse.Status = "Error";
                apiResponse.Message = "Sorry,Leave details are not available.";
            }

            return apiResponse;
        }

        public static List<HostelerSearch> HostelSearch(HostelerSearch hosteler)
        {
            string query6 = "";

            List<HostelerSearch> hostelerSearches= new List<HostelerSearch>();
            query6 = "select regno,name,CONCAT(course,'-',branch) as course,year,mbnos,fname,mbnoh,hname,floor,roomno  from hostel_attendaance.hostelmaster where status='Reported' ";

            if (!string.IsNullOrEmpty(hosteler.HostelName))
            {
                query6 += " and  hname='" + hosteler.HostelName + "'";
            }

            if (!string.IsNullOrEmpty(hosteler.UniversityRollNo))
            {
                query6 += " and regno='" + hosteler.UniversityRollNo + "'";
            }

            if (!string.IsNullOrEmpty(hosteler.StudentName))
            {
                query6 += " and name LIKE '" + hosteler.StudentName + "%'";
            }
            if (!string.IsNullOrEmpty(hosteler.Course))
            {
                query6 += "and CONCAT(course,'-',branch)='" + hosteler.Course + "%'";
            }

            if (!string.IsNullOrEmpty(hosteler.Floor))
            {
                query6 += " and  floor='" + hosteler.Floor + "'";
            }
            if (!string.IsNullOrEmpty(hosteler.RoomNo))
            {
                query6 += " and roomno='" + hosteler.RoomNo + "'";
            }
            if (!string.IsNullOrEmpty(hosteler.Year))
            {
                query6 += " and roomno='" + hosteler.Year + "'";
            }

            DataTable dt=ExecuteMe.Select(query6,Connection.HostelR.ToString());
            if (dt.Rows.Count > 0)
            {
               hostelerSearches= dt.AsEnumerable().Select(x => new HostelerSearch(x["hname"].ToString(), x["regno"].ToString(),Export.ToTitle(x["name"].ToString()), x["course"].ToString(), x["year"].ToString(), x["floor"].ToString(), x["roomno"].ToString(), x["mbnos"].ToString(), Export.ToTitle(x["fname"].ToString()), x["mbnoh"].ToString())).ToList();
            }
            return  hostelerSearches;
        }

        public static List<AbsentHosteler> AbsentHostelers(AbsentHostelerParam absent)
        {
            string query6 = "";
            if (absent.Status.ToString().Equals("Absent Student"))
            {
                query6 = "SELECT regno,`name`,CONCAT(course,'-',branch,'-',`year`) as course,mbnos,mbnoh,hname,floor,roomno,Attendance, IF(WardenStatus='Approved',Remarks,'NO') 'Remarks' FROM boyshostelattendance.boyshostelabsentlist WHERE hname='" + absent.HostelName + "' and DATE(date)='" + absent.Date + "' and lastattendance='A'  ORDER BY hname,floor";
            }
            else
            {
                query6 = "SELECT regno,`name`,CONCAT(course,'-',branch,'-',`year`) as course,mbnos,mbnoh,hname,floor,roomno,Attendance,Remarks FROM boyshostelattendance.boyshostelabsentlist WHERE hname='" + absent.HostelName + "' and DATE(date)='" + absent.Date + "' and WardenStatus='Approved'  ORDER BY hname,floor";
            }

            DataTable dt = ExecuteMe.Select(query6, Connection.HostelR.ToString());
            List<AbsentHosteler> absentHostelers = new List<AbsentHosteler>();
            if (dt.Rows.Count > 0)
            {
                absentHostelers = dt.AsEnumerable().Select(x => new AbsentHosteler(x["hname"].ToString(), x["regno"].ToString(), x["name"].ToString(), x["course"].ToString(),"", x["floor"].ToString(), x["roomno"].ToString(), x["mbnos"].ToString(),"", x["mbnoh"].ToString(), x["Remarks"].ToString(), x["Attendance"].ToString())).ToList();
            }
            return absentHostelers;
        }

        public static ApiResponse AbsentHostelersApproval(AbsentHostelerApprovalParam absent,string empCode)
        {
            ApiResponse apiResponse = new ApiResponse();
            string employeename = "";
            try
            {
                DataTable dtEmp = ExecuteMe.Select("SELECT first_name FROM salary_management.emp_master WHERE employee_code='" + empCode + "'", Connection.Salary.ToString());
                if (dtEmp.Rows.Count > 0)
                {
                    employeename = dtEmp.Rows[0][0].ToString();
                }

                ExecuteMe.DeleteInsertUpdate("update boyshostelattendance.boyshostelabsentlist set WardenStatus='Approved',remarks='" + absent.Remarks.Replace("'", "").Trim() + "',UpdateBy='" + empCode + "#" + employeename + "',UpdatedOn=now(),UpdatedIp='Android' where regno='" + absent.UniversityRollNo + "' and  DATE(date)=DATE('" + absent.Date + "')", Connection.HostelR.ToString());
                apiResponse.Status = "Success";
                apiResponse.Message = "You remarks is successfully saved.";

            }
            catch(Exception ex)
            {
                apiResponse.Status = "Error";
                apiResponse.Message = "Sorry,Your remarks are not saved due to some error";
            }   
            return apiResponse;
        }
        #endregion

        public static List<ToBeWatchHead> GetToBeWatchHeads()
        {
            List<ToBeWatchHead> toBeWatchHeads = new List<ToBeWatchHead>();
            DataTable dataTable = ExecuteMe.Select("SELECT Type,Text FROM `othervalues` WHERE Type IN ('To Be Watched Heading','Star Performer Heading');", Connection.Attendance.ToString());
            if(dataTable.Rows.Count> 0)
            {
                toBeWatchHeads=dataTable.AsEnumerable().Select(x=> new ToBeWatchHead(x["Type"].ToString().Replace(" Heading", ""),x["Text"].ToString().Split('#'))).ToList();
            }

            return toBeWatchHeads;
        }

        public static List<ToBeWatch> GetToBeWatches(ToBeWatchedParam param,string empCode)
        {
            List<ToBeWatch> toBeWatches = new List<ToBeWatch>();

            string condition1 = "", condition = "";

            if (param.Type == "To Be Watched") param.Type = "Watch Guard";

            if (param.Name.Trim().Length > 0)
                condition = " And A.Student_FName Like '%" + param.Name.Trim() + "%' ";

            if (param.Course.Trim().Length > 0)
            {
                condition = condition + " And C.Tag='" + param.Course + "' ";
            }

            if (param.RollNo.Trim().Length > 0)
            {
                condition = condition + " And A.Student_ID=(Select Student_ID from glauexam.student_master_exam where University_Roll_No='" + param.RollNo + "')";
            }
            
            string res = "";
            DataTable dt = ExecuteMe.Select("Select A.Student_ID 'ID','CPI','RollNo',A.Student_FName 'Name',A.Father_Name 'FathersName',B.Semester 'Sem',C.Tag 'Course','Resident : Day Scholar' as 'ResStatus',if(B.Status='Y','Active',if(B.Status='N',if(B.Semester='PO','Pass Out','Not In Section'),if(B.Status='LT','Left','In-Active'))) as 'Status','---' as 'Section',Trim(Concat(if(Corr_HNO !='',Corr_HNO,''),if(Corr_Area!='',CONCAT(', ',Corr_Area),''),if(Corr_Post!='',CONCAT(', ',Corr_Post),''),if(Corr_District!='',CONCAT(', ',Corr_District),''),if(Corr_State!='',CONCAT(', ',Corr_State),''),if(Corr_Pin!='',CONCAT('-',Corr_Pin),''),if(Corr_Country!='',CONCAT(', ',Corr_Country),''))) 'Address',IFNULL(Corr_Mob_Student,'N/A') 'MobS',IFNULL(Corr_Mob_Father,'N/A') 'MobF',IFNULL(IF(Sub_Category='',NULL,Sub_Category),'N/A') 'EmailS',CAST(if(B.Status='LT',CAST(Concat('Left in Session - ',MySes) as CHAR),if(B.Status='I',CAST(Concat('In-Active in Session - ',MySes) as CHAR),if(B.Semester='PO',CAST(Concat('Passout in Session - ',MySes) as CHAR),if(B.MySes<(Select CurrentSession from campus_session_mapping D WHERE D.IsActive=1 AND ApplicationCode=0 AND D.CampusCode=B.CampusCode and D.AdmissionSubSession='Summer'),'Not Applicable','Pending')))) as CHAR) 'RegStatus',D.Caption,D.Message,D.On,D.AddedByName,D.TransactionID from student_master A, student_semester B, course C,(Select DISTINCT StudentId,Caption,Message,DATE_FORMAT(AddedOn,'%d.%m.%Y %h:%i %p') 'On',AddedOn,AddedByName,TransactionID from  other_logs_external  where Type='" + param.Type + "' " + (param.Status != "2" ? "And `LogStatus`='" + param.Status + "'" : "")+ (param.SubType.Length >0 ? "And Caption='" + param.SubType + "'" : "") + "  ORDER BY AddedOn DESC ) D where A.Student_ID=B.Student_ID And A.Student_ID=D.StudentId And B.Course_Code = C.Code and B.`Status` in ('Y','N') and B.Semester!='PO' " + condition + " order  by D.AddedOn desc", Connection.Attendance.ToString());
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["MobS"].ToString().Length <= 0)
                    {
                        dt.Rows[i]["MobS"] = "Not Found";
                    }
                    if (dt.Rows[i]["MobF"].ToString().Length <= 0)
                    {
                        dt.Rows[i]["MobF"] = "Not Found";
                    }
                    if (dt.Rows[i]["EmailS"].ToString().Length <= 0)
                    {
                        dt.Rows[i]["EmailS"] = "Not Found";
                    }
                    if (dt.Rows[i]["RegStatus"].ToString() == "Pending")
                    {
                        MySqlDataAdapter da3 = new MySqlDataAdapter("Select IF(MAX(ApprovedOn) is not NULL,'2',IF(MAX(RegisterOn) is not NULL,'1','0')) 'Status' from student_payment_details A, student_semester B where A.Student_ID=B.Student_ID And A.`Session`=B.MySes And MySes>=(Select CurrentSession from campus_session_mapping D WHERE D.IsActive=1 and D.ApplicationCode=0 and D.CampusCode=B.CampusCode and B.AdmissionSubSession=D.AdmissionSubSession) And A.Semester=B.Semester And A.Student_ID='" + dt.Rows[i]["ID"].ToString() + "'", ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                        DataTable dt3 = new DataTable();
                        da3.Fill(dt3);

                        if (dt3.Rows.Count > 0)
                        {
                            if (dt3.Rows[0][0].ToString() == "1")
                            {
                                dt.Rows[i]["RegStatus"] = "Approval Pending";
                            }
                            if (dt3.Rows[0][0].ToString() == "2")
                            {
                                dt.Rows[i]["RegStatus"] = "Completed";
                            }
                        }

                    }
                    {
                        MySqlDataAdapter da3 = new MySqlDataAdapter("Select University_Roll_No,Col1 from glauexam.student_master_exam where Student_ID = '" + dt.Rows[i]["ID"].ToString() + "'", ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                        DataTable dt3 = new DataTable();
                        da3.Fill(dt3);
                        if (dt3.Rows.Count > 0)
                        {
                            dt.Rows[i]["RollNo"] = dt3.Rows[0][0].ToString();
                            DataTable DD = ExecuteMe.Select("Select ROUND(CGP/CCredit,2) from semsequence A, glauexam.result_cpi B where A.Sem=B.Semester And B.University_Roll_No=" + dt3.Rows[0][0].ToString() + " ORDER BY MyOrder DESC LIMIT 1", "Attendance");
                            if (DD.Rows.Count > 0)
                            {
                                dt.Rows[i]["CPI"] = DD.Rows[0][0].ToString() + " CPI";
                                if (dt3.Rows[0][1].ToString() != "" && dt3.Rows[0][1].ToString() != "0")
                                {
                                    dt.Rows[i]["CPI"] = dt.Rows[i]["CPI"] + " (" + dt3.Rows[0][1].ToString() + " Backlogs)";
                                }
                            }
                        }
                        else
                        {
                            dt.Rows[i]["RollNo"] = "Not Found";
                        }
                    }
                    {
                        MySqlDataAdapter da31 = new MySqlDataAdapter("Select Hostel_Name,Room_No from student_hostel A, student_semester B where A.Student_ID=B.Student_ID And HostelSession=MySes And MySes>=(Select CurrentSession from campus_session_mapping C WHERE C.IsActive=1 AND ApplicationCode=0 AND C.CampusCode=B.CampusCode and B.AdmissionSubSession=C.AdmissionSubSession) And  A.Student_ID = '" + dt.Rows[i]["ID"].ToString() + "'", ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                        DataTable dt31 = new DataTable();
                        da31.Fill(dt31);
                        if (dt31.Rows.Count > 0)
                        {
                            dt.Rows[i]["ResStatus"] = "Resident : " + dt31.Rows[0][0].ToString() + "( " + dt31.Rows[0][1].ToString() + " )";
                        }
                    }
                    if (dt.Rows[i]["Status"].ToString() == "Active")
                    {
                        MySqlDataAdapter da31 = new MySqlDataAdapter("Select RIGHT(Section_ID,1) 'Sec',Roll_NO from section_master where Student_ID = '" + dt.Rows[i]["ID"].ToString() + "'", ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                        DataTable dt31 = new DataTable();
                        da31.Fill(dt31);
                        if (dt31.Rows.Count > 0)
                        {
                            dt.Rows[i]["Section"] = dt31.Rows[0][0].ToString() + "( " + dt31.Rows[0][1].ToString() + " )";
                        }
                    }

                    dt.Rows[i]["Status"] = dt.Rows[i]["Status"] + res;
                    //res
                }

                toBeWatches = dt.AsEnumerable().Select(x => new ToBeWatch(x["ID"].ToString(), x["RollNo"].ToString(),Export.ToTitle(x["Name"].ToString()), x["Course"].ToString(), x["MobS"].ToString(), x["Section"].ToString(), x["Sem"].ToString(), x["RegStatus"].ToString(), x["CPI"].ToString(), x["ResStatus"].ToString(),Export.ToTitle(x["FathersName"].ToString()), x["MobF"].ToString(), Export.ToTitle(x["Address"].ToString()), x["EmailS"].ToString(), x["Status"].ToString(), x["Caption"].ToString(), x["Message"].ToString(), x["AddedByName"].ToString(), x["On"].ToString(), Convert.ToInt32(x["TransactionID"].ToString()))).ToList();
            }
            return toBeWatches;
        }
        public static string GetEmpNameByEmpCode(string empCode)
        {
            DataTable dataTable = ExecuteMe.Select("SELECT first_name FROM salary_management.emp_master WHERE employee_code='"+empCode+"' AND `status`='Active'", Connection.Salary.ToString());
            if (dataTable.Rows.Count > 0)
            {
                return dataTable.Rows[0][0].ToString();
            }
            else
            {
                return string.Empty;
            }
        }
        public static ApiResponse SubmitToBeWatch(ToBeWatchEntryParam param,string empCode)
        {
            ApiResponse apiResponse = new ApiResponse();

            string studentId=StudentRepository.GetStudentIdByRollNo(param.UniversityRollNo.Trim());
            DataTable dt11 = ExecuteMe.Select("SELECT Student_ID,Course_Code from glauexam.student_master_exam where University_Roll_No='" + param.UniversityRollNo.Trim() + "'", Connection.Attendance.ToString());
            if (string.IsNullOrEmpty(studentId))
            {
                apiResponse.Status = "Error";
                apiResponse.Message = "Sorry! Invalid University Roll Number";
                return apiResponse;
            }
            if (param.Type.ToUpper() == "TO BE WATCHED")
                param.Type = "Watch Guard";

            if (param.Operation.ToUpper()=="ADD")
            {
                DataTable D = ExecuteMe.Select("Select DATE_FORMAT(AddedOn,'%d.%m.%Y') from other_logs_external where LogStatus=1 And StudentId='" + studentId + "' And Type='" + param.Type + "'", Connection.Attendance.ToString());
                if (D.Rows.Count > 0)
                {
                    apiResponse.Status = "Error";
                    apiResponse.Message = "Sorry! " + param.Type + " Already Added On " + D.Rows[0][0].ToString() + " For This Student";
                    return apiResponse;
                }
                else
                {
                    if (Export.CheckAccess(empCode, "AppToBeWatch")==false)
                    {
                        apiResponse.Status = "Error";
                        apiResponse.Message = "You Are Not Authorized Person To Perform This Action ...";
                        return apiResponse;
                    }
                    else
                    {
                        ExecuteMe.DeleteInsertUpdate("insert into other_logs_external (`Session`,ServerId,StudentId,UniversityRollNo,ComeFrom,Type,Caption,Message,MessageOn,UpdatedOn,AddedBy,AddedOn,AddedFrom,AddedByName) values ('"+Export.GetDefaultCurrentSession()+"',0,'" + studentId + "','" + param.UniversityRollNo + "','" + param.ComeFrom + "','" + Export.ToTitle(param.Type) + "','" + param.Category + "','" + param.Remark.Trim().Replace("'", "").Replace("\"", "").Trim() + "',now(),now(),'" + empCode.Trim().ToUpper() + "',now(),'" + HttpContext.Current.Request.UserHostAddress + "','" + Export.ToTitle(GetEmpNameByEmpCode(empCode)) + "')", "Attendance");

                        ExecuteMe.DeleteInsertUpdate("insert into notice_logs_external (`Session`,ServerId,UniversityRollNo,ComeFrom,Type,Caption,Message,MessageOn,UpdatedOn) Select '"+Export.GetDefaultCurrentSession()+"',0 as 'ServerId',A.Employee_Code,'" + Export.ToTitle(param.ComeFrom) + "' as ComeFrom,'" + Export.ToTitle(param.Type) + "' as Type,'" + param.Category.Trim() + "' as Caption,'" + param.Remark.Trim().Replace("'", "").Replace("\"", "").Trim() + "' as Message,now(),now() from ((Select Employee_Code from student_semester A, myhierarchy B where Student_ID=" + studentId + " And A.Course_Code=B.Course_Code And A.Semester=B.Semester And A.CampusCode=B.CampusCode And HierarchyType='Academic') UNION (Select Employee_ID from classadvisor_section A, section_master B where Student_ID=" + studentId + " And A.Section_ID=B.Section_ID) UNION (Select Employee_ID from employee_section_subject_mapping A, student_batch B where Student_ID=" + studentId + " And A.Batch_ID=B.Batch_ID) UNION (Select Employee_Code from student_hostel A, myhierarchy B,student_semester C where A.Student_ID=C.Student_ID And C.CampusCode=B.CampusCode And A.Student_ID=" + studentId + " And HostelSession=MySes And MySes>=(Select CurrentSession from campus_session_mapping E WHERE E.IsActive=1 AND ApplicationCode=0 AND E.CampusCode=C.CampusCode and C.AdmissionSubSession=E.AdmissionSubSession) And A.Hostel_Name=B.Tag And HierarchyType='Hostel') UNION (SELECT  Text from gla_student_management.othervalues where Type='" + param.Type + "')) A ", "Attendance");

                        apiResponse.Status = "Success";
                        apiResponse.Message = "" + param.Type + " Status Added Successfully To Student Account & Would Be Informed To Concerned Person Soon...";
                        return apiResponse;
                    }
                }
            }
            if (param.Operation.ToUpper() == "DELETE")
            {
                DataTable D = ExecuteMe.Select("Select TransactionID,DATE_FORMAT(AddedOn,'%d.%m.%Y') from other_logs_external where LogStatus=1 And StudentId='" + studentId + "' And Type='" + param.Type + "'", "Attendance");
                if (D.Rows.Count <= 0)
                {
                    apiResponse.Status = "Error";
                    apiResponse.Message = "Sorry! " + param.Type + " Not Added For This Student Till Now";
                    return apiResponse;
                }
                else
                {
                    ExecuteMe.DeleteInsertUpdate("update other_logs_external set  DeletedByName='" + Export.ToTitle(GetEmpNameByEmpCode(empCode)) + "',DeletedBy='" + empCode.Trim().ToUpper() + "',DeletedOn=now(),DeletedFrom='" + HttpContext.Current.Request.UserHostAddress + "',DeletedReason='" + Export.ToTitle(param
                        .Remark.Trim().Replace("'", "").Replace("\"", "").Trim()) + "',LogStatus=0 where TransactionID=" + D.Rows[0][0].ToString(), Connection.Attendance.ToString());

                    apiResponse.Status = "Success";
                    apiResponse.Message = "" + param.Type + " Status Removed Successfully From Student Account & Would Be Informed To Concerned Person Soon...";
                    return apiResponse;
                }
            }
            return apiResponse;
        }

        public static ApiResponse ForgotPassword(ForgotPasswordParam param)
        {
            ApiResponse apiResponse = new ApiResponse();

            if(param.UserId.Contains("GLA") && param.UserId.Contains("-"))
            {
                apiResponse.Status = "Error";
                apiResponse.Message = "Sorry! This Service Not Available";
                return apiResponse;
            }
            else if(param.UserId.ToUpper().Contains("GLA") || param.UserId.ToUpper().Contains("GAL"))
            {
                string query = "select first_name,`Password`,AppActive,WebActive,AppLogout from emp_master A, user_login B where A.employee_code=B.Employee_Code And A.employee_code='" + param.UserId.ToUpper() + "' And A.`Status`!='INACTIVE' And LOWER(A.emailid)='" + param.OfficialEmail.ToLower() + "'";

                DataTable dt1 = ExecuteMe.Select(query, Connection.Salary.ToString());

                if (dt1.Rows.Count > 0)
                {
                    if ((param.UserId.ToUpper() == "".ToUpper() && dt1.Rows[0]["WebActive"].ToString() != "1") || (dt1.Rows[0]["WebActive"].ToString() != "1") || (dt1.Rows[0]["AppActive"].ToString() != "1"))
                    {
                        apiResponse.Status = "Error";
                        apiResponse.Message = "Sorry! Your Login Has Been Disabled";
                        return apiResponse;
                    }

                    try
                    {
                        var fromAddress = "glausoftwaresupport@gla.ac.in";
                        var toAddress = param.OfficialEmail.Trim().ToLower();
                        const string fromPassword = "glausoftwaresupport@1234";
                        string subject = "GLA University Employee Payroll Password Recovery Information";
                        string body = "<table width='580'  cellspacing='0' cellpadding='10' border='0' bgcolor='#F2FFE6'><tbody><tr><td align='left'  valign='top' ><center><p style='font-family:Times New Roman;font-size:20px;color:#55aadd;font-weight:normal;margin:5px;color:#339933'>Getting Started With GLA University Student Corner</p><b><p style='font-family:Monotype Corsiva;font-size:20px;color:#55aadd;margin:5px;color:#339933'>Feel The Difference With The GLA University</p></b></center><p>Hi Dear " + dt1.Rows[0][0].ToString() + ",</p><p style='text-align:justify;'>Welcome and thank-you for using automated gla university account password recovery service.</p><p style='text-align:justify;'>To start locating, please go to the home page and enter your login details, shown below:</p><b><p> Username: " + param.UserId.ToUpper() + "</p> <p> <span class='il'>Password</span>: " + EncryptOrDecrypt(dt1.Rows[0][1].ToString()) + "</p></b><p>Click http://glau.com:8088 to go to the Gla University Human Resource And Payroll System Home Page</p><p>Gla University, Mathura<br/>GLA University MIS Administrator</p></td></tr></tbody></table>";
                        var smtp = new System.Net.Mail.SmtpClient();
                        {
                            smtp.Host = "smtp.gmail.com";
                            smtp.Port = 25;
                            smtp.EnableSsl = true;
                            smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
                            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        }
                        MailMessage mailmsg = new MailMessage(fromAddress, toAddress, subject, body);
                        mailmsg.IsBodyHtml = true;
                        smtp.Send(mailmsg);

                        apiResponse.Status = "Success";
                        apiResponse.Message = "Password Emailed Successfully";
                        return apiResponse;
                    }
                    catch
                    {
                        apiResponse.Status = "Error";
                        apiResponse.Message = "Sorry! Some Error Occured During Recover Password";
                        return apiResponse;
                    }
                }
                else
                {
                    apiResponse.Status = "Error";
                    apiResponse.Message = "Sorry! Invalid UserId Or Registered Email";
                    return apiResponse;
                }
            }
            else
            {
                string query1 = "select B.Student_Name,CAST(`Password` as CHAR),WebActive,AppActive,AppLogout from gla_student_management.student_login A,glauexam.student_master_exam B,gla_student_management.student_master C where A.User_ID=B.University_Roll_No And B.Student_ID=C.Student_ID And B.University_Roll_No = '" + param.UserId.Trim() + "' and Sub_Category='" + param.OfficialEmail.Trim() + "' and B.Status = 'Regular'";
                DataTable dt1 = ExecuteMe.Select(query1, Connection.Attendance.ToString());
                
                if (dt1.Rows.Count > 0)
                {
                    if (dt1.Rows[0]["WebActive"].ToString() != "1" || dt1.Rows[0]["WebActive"].ToString() != "1" || dt1.Rows[0]["AppActive"].ToString() != "1")
                    {
                        apiResponse.Status = "Error";
                        apiResponse.Message= "Sorry! Your Login Has Been Disabled";
                        return apiResponse;
                    }

                    try
                    {
                        var fromAddress = "glausoftwaresupport@gla.ac.in";
                        var toAddress = param.OfficialEmail.Trim().ToLower();
                        const string fromPassword = "glausoftwaresupport@1234";
                        string subject = "GLA University Student Corner Password Recovery Information";
                        string body = "<table width='580'  cellspacing='0' cellpadding='10' border='0' bgcolor='#F2FFE6'><tbody><tr><td align='left'  valign='top' ><center><p style='font-family:Times New Roman;font-size:20px;color:#55aadd;font-weight:normal;margin:5px;color:#339933'>Getting Started With GLA University Student Corner</p><b><p style='font-family:Monotype Corsiva;font-size:20px;color:#55aadd;margin:5px;color:#339933'>Feel The Difference With The GLA University</p></b></center><p>Hi Dear " + dt1.Rows[0][0].ToString() + ",</p><p style='text-align:justify;'>Welcome and thank-you for using automated gla university account password recovery service.</p><p style='text-align:justify;'>To start locating, please go to the home page and enter your login details, shown below:</p><b><p> Username: " + dt1.Rows[0][0].ToString() + "</p> <p> <span class='il'>Password</span>: " + Export.EncryptOrDecrypt(dt1.Rows[0][1].ToString()) + "</p></b><p>Click http://glau.com to go to the Gla University Student Corner Home Page</p><p>Gla University, Mathura<br/>GLA University MIS Administrator</p></td></tr></tbody></table>";
                        var smtp = new System.Net.Mail.SmtpClient();
                        {
                            smtp.Host = "smtp.gmail.com";
                            smtp.Port = 25;
                            smtp.EnableSsl = true;
                            smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
                            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        }
                        MailMessage mailmsg = new MailMessage(fromAddress, toAddress, subject, body);
                        mailmsg.IsBodyHtml = true;
                        smtp.Send(mailmsg);
                        apiResponse.Status = "Success";
                        apiResponse.Message= "Password Emailed To You Successfully";
                        return apiResponse;
                    }
                    catch
                    {
                        apiResponse.Status = "Error";
                        apiResponse.Message= "Sorry! Error Occured During Password Recovery. Please Try Later";
                        return apiResponse;
                    }
                }
                else
                {
                    apiResponse.Status = "Error";
                    apiResponse.Message= "Sorry! Account Not Exist / Credentials Mismatched";
                    return apiResponse;
                }
            }
        }

        public static List<PendencyHead> GetMyPendancy(string empCode)
        {
            bool IsAdmin = false;
            string AnyFilter = "0";

            DataTable dataTable = ExecuteMe.Select("SELECT role FROM advances.userroles WHERE employee_code='"+empCode+"'",Connection.Attendance.ToString());
            if (dataTable.Rows[0][0].ToString() == "MANAGEMENT")
            {
                IsAdmin = true;
                AnyFilter = "-1";
            }
            else
            {
                DataTable R = ExecuteMe.Select("SELECT * from advances.othervalues where Type='Target Admin' And `Value`='" + empCode + "'", Connection.Attendance.ToString());
                if (R.Rows.Count > 0) IsAdmin = true;
            }
               
            List<PendencyHead> PendencyHead = new List<PendencyHead>();   
            DataSet MD = new DataSet();
            DataTable D = new DataTable();
            {
                MySqlCommand mc = new MySqlCommand("advances.AccountPendingOther", ExecuteMe.MyConnectionString("Attendance"));
                mc.CommandTimeout = 120000;
                mc.CommandType = CommandType.StoredProcedure;
                mc.Parameters.AddWithValue("ForType", "All");
                mc.Parameters.AddWithValue("ForCode", (IsAdmin ? "All" : empCode));
                mc.Parameters.AddWithValue("AnyFilter", AnyFilter);

                MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                dauu1.Fill(MD);
                D = MD.Tables[0];

                if (D.Rows.Count > 0)
                {
                    List<MyPendency> myPendencyList = new List<MyPendency>();
                    myPendencyList = D.AsEnumerable().Select(x=> new MyPendency(x["StaffCode"].ToString(), x["ReferenceNo"].ToString(), x["Session"].ToString(), x["MyType"].ToString(), x["SubType"].ToString(), x["FirmName"].ToString(), x["RelativePersonName"].ToString(), x["ForDepartment"].ToString(), x["TotalAmount"].ToString(), x["ForDate"].ToString(), x["Remark"].ToString())).ToList();
                    PendencyHead.Add(new PendencyHead("Finance Pendencies", myPendencyList));
                }
                
                D = MD.Tables[1];
                if(D.Rows.Count > 0)
                {
                    List<MyPendency> myPendencyList = new List<MyPendency>();
                    myPendencyList = D.AsEnumerable().Select(x => new MyPendency(x["StaffCode"].ToString(), x["ReferenceNo"].ToString(), x["Session"].ToString(), x["MyType"].ToString(), x["SubType"].ToString(), "", x["StaffName"].ToString(), x["StaffDept"].ToString(), "", x["ForDate"].ToString(), "")).ToList();
                    PendencyHead.Add(new PendencyHead("Payroll Pendencies", myPendencyList));
                }
            }
            return PendencyHead;
        }

        public static List<HelpAndSupportHeading> GetHelpAndSupport()
        {
            List<HelpAndSupportHeading> helpAndSupportHeadingList = new List<HelpAndSupportHeading>();

            DataTable datatable = ExecuteMe.Select("SELECT A.Category,B.first_name,B.emailid,IFNULL(A.ContactNo, B.contactno) 'contactno',A.EmployeeCode,A.Role FROM help_and_support A,emp_master B WHERE A.EmployeeCode=B.employee_code AND A.IsActive=1 ORDER BY A.Category,B.first_name", Connection.Salary.ToString()); 
            if(datatable.Rows.Count > 0)
            {
                helpAndSupportHeadingList = datatable.AsEnumerable().GroupBy(x => x["Category"].ToString()).Select(x => new HelpAndSupportHeading(x.Key, x.Select(y => new HelpAndSupport(y["first_name"].ToString(), y["emailid"].ToString(), y["contactno"].ToString(), y["Role"].ToString(), y["EmployeeCode"].ToString())).ToList())).ToList();
            }
            return helpAndSupportHeadingList;
        }

        public static List<PurchaseApproval> purchaseApprovals(string MyStatus,string empCode)
        {
            string cond=string.Empty;
            cond= " And `Session`='" + set_financial_year(DateTime.Now) + "' And ( App1ID='" + empCode + "' || App2ID='" + empCode + "'  || App3ID='" + empCode + "'  || App4ID='" + empCode + "' || App1ID='" + empCode + "' || App2ID='" + empCode + "'  || App3ID='" + empCode + "'  || App4ID='" + empCode + "' )";

            switch (MyStatus)
            {
                case "Pending My":
                    cond = cond + " And `Status`='Pending' And ( (App1ID='" + empCode + "' And App1Status='Pending') || (App2ID='" + empCode + "' And App2Status='Pending')  || (App3ID='" + empCode + "' And App3Status='Pending')  || (App4ID='" + empCode + "' And App4Status='Pending') || (App1ID='" + empCode + "' And App1Status='Pending') || (App2ID='" + empCode + "' And App2Status='Pending')  || (App3ID='" + empCode + "' And App3Status='Pending')  || (App4ID='" + empCode + "' And App4Status='Pending') )";
                    break;
                case "Pending All":
                    cond = cond + " And `Status`='Pending'";
                    break;
                default:
                    cond = cond + " And `Status`='" + MyStatus + "'";
                    break;
            }
            string empCode_Add = string.Empty;
            DataTable AddRole = ExecuteMe.Select("Select UserFrom from advances.user_roles_delegate where UserTo='" + empCode + "' And `Status`='Active' And DateFrom is not NULL And DateFrom<=DATE(now()) And DATE(now())<=IFNULL(DateTill,now())", Connection.Advance.ToString());
            if (AddRole.Rows.Count > 0)
            {
                empCode_Add = AddRole.Rows[0][0].ToString();
            }

            DataTable dt = ExecuteMe.Select("Select VendorID,ForDepartment,FirmName,IF(`Status`='Rejected',CONCAT('Rejected By : ',IF(App1Status='Rejected',App1Name,IF(App2Status='Rejected',App2Name,IF(App3Status='Rejected',App3Name,App4Name))),', Reason : ',IFNULL(RejectionReason,'N/A')),'') 'RejectedReason',RelativePersonID,RelativePersonName,ReferenceNo,`Session`,MyType,Purpose,TotalItem,TotalAmount,`Status`,DATE_FORMAT(ExtendedBillDate,'%d %b, %y') 'BillDate',IniName,DATE_FORMAT(AppDate,'%d %b, %y') 'AppDate',DATE_FORMAT(IniOn,'%d %b, %y') 'IniOn',App1Name,CampusName,App2Name,App3Name,App4Name,App1Status,App2Status,App3Status,App4Status,IFNULL(DATE_FORMAT(App1DoneOn,'%d %b, %y'),'NA') 'App1On',IFNULL(DATE_FORMAT(App2DoneOn,'%d %b, %y'),'NA') 'App2On',IFNULL(DATE_FORMAT(App3DoneOn,'%d %b, %y'),'NA') 'App3On',IFNULL(DATE_FORMAT(App4DoneOn,'%d %b, %y'),'NA') 'App4On',App1ID,App2ID,App3ID,App4ID,ByPass,BillId,CancelledReason,DATE_FORMAT(CancelledOn,'%d %b, %y') 'CancelledOn',CancelledBy,CloseReason,DATE_FORMAT(CloseOn,'%d %b, %y') 'CloseOn',CloseBy,IF(`Status`='Pending' And HOUR(TIMEDIFF(now(),IniOn))>=0,'Y','N') 'FinalStat',BudgetRequired,BudgetAmount,PreviousTaken,CurStatus,BudgetStatus from purchaseapprovalsummary WHERE TRUE " + cond+ " ORDER BY IniOn,`Status` limit 200", Connection.Advance.ToString());
            List<PurchaseApproval> purchaseApprovalList = new List<PurchaseApproval>();
            if (dt.Rows.Count > 0)
            {
                purchaseApprovalList = dt.AsEnumerable().Select(x => new PurchaseApproval(x["CampusName"].ToString(),x["ForDepartment"].ToString(), x["FirmName"].ToString(), x["VendorID"].ToString(), x["RejectedReason"].ToString(), x["RelativePersonID"].ToString(), x["RelativePersonName"].ToString(), x["ReferenceNo"].ToString(), x["Session"].ToString(), x["MyType"].ToString(), x["Purpose"].ToString(), x["TotalItem"].ToString(), x["TotalAmount"].ToString(), x["Status"].ToString(), x["BillDate"].ToString(), x["IniName"].ToString(), x["AppDate"].ToString(), x["IniOn"].ToString(), x["App1Name"].ToString(), x["App2Name"].ToString(), x["App3Name"].ToString(), x["App4Name"].ToString(), x["App1Status"].ToString(), x["App2Status"].ToString(), x["App3Status"].ToString(), x["App4Status"].ToString(), x["App1On"].ToString(), x["App2On"].ToString(), x["App3On"].ToString(), x["App4On"].ToString(), x["App1ID"].ToString(), x["App2ID"].ToString(), x["App3ID"].ToString(), x["App4ID"].ToString(), x["ByPass"].ToString(), x["BillId"].ToString(), x["CancelledReason"].ToString(), x["CancelledOn"].ToString(), x["CancelledBy"].ToString(), x["CloseReason"].ToString(), x["CloseOn"].ToString(), x["CloseBy"].ToString(), x["FinalStat"].ToString(), x["BudgetRequired"].ToString(), x["BudgetAmount"].ToString(), x["PreviousTaken"].ToString(), x["CurStatus"].ToString(), x["BudgetStatus"].ToString(),empCode,empCode_Add)).ToList();
            }
            return purchaseApprovalList;
        }
        
        private static string EncryptOrDecrypt(string text)
        {
            string newText = "";
            int key = 7;
            for (int i = 0; i < text.Length; i++)
            {
                int charValue = Convert.ToInt32(text[i]); //get the ASCII value of the character
                charValue ^= key; //xor the value

                newText += char.ConvertFromUtf32(charValue); //convert back to string
            }

            return newText;
        }

        public static List<Campus> get_campus_byemployee(string empCode)
        {
            List<Campus> campuses = new List<Campus>();
            DataTable campus = ExecuteMe.Select("select A.CampusCode,B.CampusName from employee_campus_master A,campus_master B where A.CampusCode=B.CampusCode AND employeecode='"+ empCode + "' and applicationtype='FINANCE' and STATUS=1 ORDER BY A.CampusCode;", Connection.Attendance.ToString());
            if (campus.Rows.Count > 0)
            {

                campuses = campus.AsEnumerable().Select(x => new Campus(x["CampusCode"].ToString(), x["CampusName"].ToString())).ToList();
            }
            return campuses;
        }

        public static List<Depart> get_advance_department()
        {
            List<Depart> department = new List<Depart>();
            DataTable d = ExecuteMe.Select("select DISTINCT(fordepartment) from purchaseapprovalsummary where ForDepartment is not null ORDER BY ForDepartment;", Connection.Advance.ToString());
            if (d.Rows.Count > 0)
            {
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    department.Add(new Depart
                    {
                        department = d.Rows[i]["fordepartment"].ToString(),
                    });
                }
            }
            return department;
        }

        public static List<ApprovalList> getapurchaseppr(Appro appro,string user_id)
        {
            DataTable ses = ExecuteMe.Select("SELECT MAX(`Session`) 'Session' FROM advances.purchaseapprovalsummary", Connection.Advance.ToString());
            string session = ses.Rows[0]["Session"].ToString();

            List<ApprovalList> pending = new List<ApprovalList>();
            if (appro.call_for == "Get_pending")
            {
                string condition = "";
                
                switch (appro.status)
                {
                    case "Pending My":
                        condition = "  And `Session`='" + session + "' And ( App1ID='" + user_id + "' || App2ID='" + user_id + "'  || App3ID='" + user_id + "'  || App4ID='" + user_id + "'  )  AND CampusCode='" + appro.campus + "' And `Status`='Pending' And ( (App1ID='GLA108510' And App1Status='Pending') || (App2ID='" + user_id + "' And App2Status='Pending')  || (App3ID='" + user_id + "' And App3Status='Pending')  || (App4ID='" + user_id + "' And App4Status='Pending') || (App1ID='" + user_id + "' And App1Status='Pending') || (App2ID='" + user_id + "' And App2Status='Pending')  ||(App3ID='" + user_id + "' And App3Status='Pending')  || (App4ID='" + user_id + "' And App4Status='Pending') )  ";
                        break;
                    case "Pending All":
                        condition = "And `Session`='" + session + "' And ( App1ID='" + user_id + "' || App2ID='" + user_id + "'  || App3ID='" + user_id + "'  || App4ID='" + user_id + "'  )  AND CampusCode='" + appro.campus + "' And `Status`='Pending'  ";
                        break;
                    case "Approved":
                        condition = " and `Session`='" + session + "' And ( App1ID='" + user_id + "' || App2ID='" + user_id + "'  || App3ID='" + user_id + "'  || App4ID='" + user_id + "'  )  AND CampusCode='" + appro.campus + "' And `Status`='Approved' And ( (App1ID='" + user_id + "' And App1Status='Approved') || (App2ID='" + user_id + "' And App2Status='Approved')  || (App3ID='" + user_id + "' And App3Status='Approved')  || (App4ID='" + user_id + "' And App4Status='Approved') || (App1ID='" + user_id + "' And App1Status='Approved') || (App2ID='" + user_id + "' And App2Status='Approved')  ||(App3ID='" + user_id + "' And App3Status='Approved')  || (App4ID='" + user_id + "' And App4Status='Approved') ) ";
                        break;
                    case "Rejected":
                        condition = "and `Session`='" + session + "' And ( App1ID='" + user_id + "' || App2ID='" + user_id + "'  || App3ID='" + user_id + "'  || App4ID='" + user_id + "'  )  AND CampusCode='" + appro.campus + "' And `Status`='Rejected' And ( (App1ID='" + user_id + "' And App1Status='Rejected') || (App2ID='" + user_id + "' And App2Status='Rejected')  || (App3ID='" + user_id + "' And App3Status='Rejected')  || (App4ID='" + user_id + "' And App4Status='Rejected') || (App1ID='" + user_id + "' And App1Status='Rejected') || (App2ID='" + user_id + "' And App2Status='Rejected')  ||(App3ID='" + user_id + "' And App3Status='Rejected')  || (App4ID='" + user_id + "' And App4Status='Rejected') ) ";
                        break;
                    default:

                        break;
                }
                if (appro.department != "" && appro.department != null)
                {
                    condition = condition + " And ForDepartment='" + appro.department + "'";
                }


                string query = "Select PreviousCancelRemark,CAST(CONCAT(AdditionalName,'#',ForDepartment,'#',CAST(VendorID as CHAR),'#',FirmName,'#',RelativePersonID,'#',RelativePersonName)  as CHAR) as 'Test',IF(`Status`='Rejected',CONCAT('Rejected By : ',IF(App1Status='Rejected',App1Name,IF(App2Status='Rejected',App2Name,IF(App3Status='Rejected',App3Name,App4Name))),'<br/>Reason : ',IFNULL(RejectionReason,'N/A')),'') 'RejectedReason',RelativePersonID,RelativePersonName,ReferenceNo,`Session`,MyType,Purpose,TotalItem,TotalAmount,`Status`,DATE_FORMAT(ExtendedBillDate,'%d %b, %y') 'ExeOn',IniName,DATE_FORMAT(AppDate,'%d %b, %y') 'AppDate',DATE_FORMAT(IniOn,'%d %b, %y') 'IniOn',App1Name,CampusName,App2Name,App3Name,App4Name,App1Status,App2Status,App3Status,App1Designation,App2Designation,App3Designation,App4Designation,App4Status,IFNULL(DATE_FORMAT(App1DoneOn,'%d %b, %y'),'NA') 'App1On',IFNULL(DATE_FORMAT(App2DoneOn,'%d %b, %y'),'NA') 'App2On',IFNULL(DATE_FORMAT(App3DoneOn,'%d %b, %y'),'NA') 'App3On',IFNULL(DATE_FORMAT(App4DoneOn,'%d %b, %y'),'NA') 'App4On',App1ID,App2ID,App3ID,App4ID,ByPass,BillId,CancelledReason,DATE_FORMAT(CancelledOn,'%d %b, %y') 'CancelledOn',CancelledBy,CloseReason,DATE_FORMAT(CloseOn,'%d %b, %y') 'CloseOn',CloseBy,IF(`Status`='Pending' And HOUR(TIMEDIFF(now(),IniOn))>=0,'Y','N') 'FinalStat',BudgetRequired,BudgetAmount,PreviousTaken,CurStatus,BudgetStatus,BudgetReferenceNo from purchaseapprovalsummary where true " + condition + " ORDER BY IniOn Limit 200";
                DataTable dr = ExecuteMe.Select(query, Connection.Advance.ToString());

                
                if (dr.Rows.Count > 0)
                {

                    for (int i = 0; i < dr.Rows.Count; i++)
                    {
                        string IsRejectable = "Yes";
                        if (dr.Rows[i]["App4ID"].ToString() == "GLAVIVEK" && dr.Rows[i]["App4Status"].ToString() == "Approved") // If Vivek sir approved then no body can reject this approval
                        {
                            IsRejectable = "No";
                        }
                        bool button = false;
                        string seq_no = "";
                        if ((dr.Rows[i]["App1ID"].ToString() == user_id && dr.Rows[i]["App1Status"].ToString() == "Pending" || dr.Rows[i]["App2ID"].ToString() == user_id && dr.Rows[i]["App2Status"].ToString() == "Pending" || dr.Rows[i]["App3ID"].ToString() == user_id && dr.Rows[i]["App3Status"].ToString() == "Pending" || dr.Rows[i]["App4ID"].ToString() == user_id && dr.Rows[i]["App4Status"].ToString() == "Pending") && dr.Rows[i]["Session"].ToString() == "2025-26")
                        {
                            button = true;
                            if (dr.Rows[i]["App1ID"].ToString() == user_id)
                                seq_no = "1";
                            if (dr.Rows[i]["App2ID"].ToString() == user_id)
                                seq_no = "2";
                            if (dr.Rows[i]["App3ID"].ToString() == user_id)
                                seq_no = "3";
                            if (dr.Rows[i]["App4ID"].ToString() == user_id)
                                seq_no = "4";

                        }

                        pending.Add(new ApprovalList
                        {
                            seq_no = seq_no,
                            show_button = button,
                            IsRejectable = IsRejectable,
                            PreviousCancelRemark = dr.Rows[i]["PreviousCancelRemark"].ToString(),
                            Test = Export.ToTitle(dr.Rows[i]["Test"].ToString()),
                            RejectedReason = Export.ToTitle(dr.Rows[i]["RejectedReason"].ToString()),
                            RelativePersonID = dr.Rows[i]["RelativePersonID"].ToString(),
                            RelativePersonName = Export.ToTitle(dr.Rows[i]["RelativePersonName"].ToString()),
                            ReferenceNo = dr.Rows[i]["ReferenceNo"].ToString(),
                            Session = dr.Rows[i]["Session"].ToString(),
                            MyType = dr.Rows[i]["MyType"].ToString(),
                            Purpose = Export.ToTitle(dr.Rows[i]["Purpose"].ToString()),
                            TotalItem = dr.Rows[i]["TotalItem"].ToString(),
                            TotalAmount = dr.Rows[i]["TotalAmount"].ToString(),
                            Status = dr.Rows[i]["Status"].ToString(),
                            ExeOn = dr.Rows[i]["ExeOn"].ToString(),
                            IniName = Export.ToTitle(dr.Rows[i]["IniName"].ToString()),
                            AppDate = dr.Rows[i]["AppDate"].ToString(),
                            IniOn = dr.Rows[i]["IniOn"].ToString(),
                            CampusName = dr.Rows[i]["CampusName"].ToString(),
                            App1Name = Export.ToTitle(dr.Rows[i]["App1Name"].ToString()),
                            App2Name = Export.ToTitle(dr.Rows[i]["App2Name"].ToString()),
                            App3Name = Export.ToTitle(dr.Rows[i]["App3Name"].ToString()),
                            App4Name = Export.ToTitle(dr.Rows[i]["App4Name"].ToString()),
                            App1Status = dr.Rows[i]["App1Status"].ToString(),
                            App2Status = dr.Rows[i]["App2Status"].ToString(),
                            App3Status = dr.Rows[i]["App3Status"].ToString(),
                            App4Status = dr.Rows[i]["App4Status"].ToString(),
                            App1On = dr.Rows[i]["App1On"].ToString(),
                            App2On = dr.Rows[i]["App2On"].ToString(),
                            App3On = dr.Rows[i]["App3On"].ToString(),
                            App4On = dr.Rows[i]["App4On"].ToString(),
                            App1ID = dr.Rows[i]["App1ID"].ToString(),
                            App2ID = dr.Rows[i]["App2ID"].ToString(),
                            App3ID = dr.Rows[i]["App3ID"].ToString(),
                            App4ID = dr.Rows[i]["App4ID"].ToString(),
                            ByPass = dr.Rows[i]["ByPass"].ToString(),
                            BillId = dr.Rows[i]["BillId"].ToString(),
                            CancelledReason = dr.Rows[i]["CancelledReason"].ToString(),
                            CancelledOn = dr.Rows[i]["CancelledOn"].ToString(),
                            CancelledBy = dr.Rows[i]["CancelledBy"].ToString(),
                            CloseReason = dr.Rows[i]["CloseReason"].ToString(),
                            CloseOn = dr.Rows[i]["CloseOn"].ToString(),
                            CloseBy = dr.Rows[i]["CloseBy"].ToString(),
                            FinalStat = dr.Rows[i]["FinalStat"].ToString(),
                            BudgetRequired = dr.Rows[i]["BudgetRequired"].ToString(),
                            BudgetAmount = dr.Rows[i]["BudgetAmount"].ToString(),
                            PreviousTaken = dr.Rows[i]["PreviousTaken"].ToString(),
                            CurStatus = dr.Rows[i]["CurStatus"].ToString(),
                            BudgetStatus = dr.Rows[i]["BudgetStatus"].ToString(),
                            BudgetReferenceNo = dr.Rows[i]["BudgetReferenceNo"].ToString(),
                            app1deg = dr.Rows[i]["App1Designation"].ToString(),
                            app2deg = dr.Rows[i]["App2Designation"].ToString(),
                            app3deg = dr.Rows[i]["App3Designation"].ToString(),
                            app4deg = dr.Rows[i]["App4Designation"].ToString(),
                        });
                    }
                    return pending;
                }
                else
                {
                  return  pending;
                }
            }

            if (appro.call_for == "Accept")
            {
                try
                {
                    string get_empdetail = "";
                    if (appro.member_sequence == "1")
                    {
                        get_empdetail = "select App1Name as name,App1Designation as des,App1ID as id from purchaseapprovalsummary where ReferenceNo='" + appro.refno + "'";
                    }
                    if (appro.member_sequence == "2")
                    {
                        get_empdetail = "select App2Name as name,App2Designation as des,App2ID as id from purchaseapprovalsummary where ReferenceNo='" + appro.refno + "'";
                    }
                    if (appro.member_sequence == "3")
                    {
                        get_empdetail = "select App3Name as name,App3Designation as des,App3ID as id from purchaseapprovalsummary where ReferenceNo='" + appro.refno + "'";
                    }
                    if (appro.member_sequence == "4")
                    {
                        get_empdetail = "select App4Name as name,App4Designation as des,App4ID as id from purchaseapprovalsummary where ReferenceNo='" + appro.refno + "'";
                    }
                    DataTable d = ExecuteMe.Select(get_empdetail, Connection.Advance.ToString());
                    string name = "", id = "", designation = "";
                    if (d.Rows.Count > 0)
                    {
                        name = d.Rows[0]["name"].ToString();
                        id = d.Rows[0]["id"].ToString();
                        designation = d.Rows[0]["des"].ToString();
                    }

                    if (appro.reason == "" || appro.reason == null)
                        appro.reason = "No";
                    else
                        appro.reason = appro.reason.Replace("'", "");

                    string uptype = "Status";
                    if (appro.member_sequence == "1")
                    {

                        uptype = "IniFrom=IF(IniFrom is NULL,'App-1 : " + appro.reason + "',CONCAT(IniFrom,'|','App-1 : " + appro.reason + "')),App1Status='Approved',App1DoneOn=now(),App1ID='" + id + "',App1Name='" + name + "',App1Designation='" + designation + "'";
                    }
                    if (appro.member_sequence == "2")
                    {
                        uptype = "IniFrom=IF(IniFrom is NULL,'App-2 : " + appro.reason + "',CONCAT(IniFrom,'|','App-2 : " + appro.reason + "')),App2Status='Approved',App2DoneOn=now(),App2ID='" + id + "',App2Name='" + name + "',App2Designation='" + designation + "'";
                    }
                    if (appro.member_sequence == "3")
                    {
                        uptype = "IniFrom=IF(IniFrom is NULL,'App-3 : " + appro.reason + "',CONCAT(IniFrom,'|','App-3 : " + appro.reason + "')),App3Status='Approved',App3DoneOn=now(),App3ID='" + id + "',App3Name='" + name + "',App3Designation='" + designation + "'";
                    }
                    if (appro.member_sequence == "4")
                    {
                        uptype = "IniFrom=IF(IniFrom is NULL,'App-4 : " + appro.reason + "',CONCAT(IniFrom,'|','App-4 : " + appro.reason + "')),App4Status='Approved',App4DoneOn=now(),App4ID='" + id + "',App4Name='" + name + "',App4Designation='" + designation + "'";
                    }

                    string query = "update purchaseapprovalsummary set " + uptype + " where  ReferenceNo='" + appro.refno + "'";
                    ExecuteMe.DeleteInsertUpdate(query, Connection.Advance.ToString());
                    string query1 = "Select if(App1ID is not NULL And App1Status='Pending','Pending',if(App2ID is not NULL And App2Status='Pending','Pending',if(App3ID is not NULL And App3Status='Pending','Pending',if(App4ID is not NULL And App4Status='Pending','Pending','Approved')))) As 'FinalStatus' from purchaseapprovalsummary where ReferenceNo='" + appro.refno + "'";
                    DataTable dt = ExecuteMe.Select(query1, Connection.Advance.ToString());
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["FinalStatus"].ToString() == "Approved")
                        {
                            string set_summary = "update purchaseapprovalsummary set `Status`='Approved'  where `Status`='Pending' And ReferenceNo='" + appro.refno + "'";
                            string set_detail = "update purchaseapprovaldetail set `Status`='Approved'  where `Status`='Pending' And ReferenceNo='" + appro.refno + "'";
                            ExecuteMe.DeleteInsertUpdate(set_summary, Connection.Advance.ToString());
                            ExecuteMe.DeleteInsertUpdate(set_detail, Connection.Advance.ToString());

                        }
                    }
                    pending[0].CloseReason = "Success";
                }
                catch(Exception ex)
                {
                    pending[0].CloseReason = "Error";
                }
                
                
            }

            if (appro.call_for == "Reject")
            {
                try
                {
                    string get_empdetail = "";
                    if (appro.member_sequence == "1")
                    {
                        get_empdetail = "select App1Name as name,App1Designation as des,App1ID as id from purchaseapprovalsummary where ReferenceNo='" + appro.refno + "'";
                    }
                    if (appro.member_sequence == "2")
                    {
                        get_empdetail = "select App2Name as name,App2Designation as des,App2ID as id from purchaseapprovalsummary where ReferenceNo='" + appro.refno + "'";
                    }
                    if (appro.member_sequence == "3")
                    {
                        get_empdetail = "select App3Name as name,App3Designation as des,App3ID as id from purchaseapprovalsummary where ReferenceNo='" + appro.refno + "'";
                    }
                    if (appro.member_sequence == "4")
                    {
                        get_empdetail = "select App4Name as name,App4Designation as des,App4ID as id from purchaseapprovalsummary where ReferenceNo='" + appro.refno + "'";
                    }
                    DataTable d = ExecuteMe.Select(get_empdetail, Connection.Advance.ToString());
                    string name = "", id = "", designation = "";
                    if (d.Rows.Count > 0)
                    {
                        name = d.Rows[0]["name"].ToString();
                        id = d.Rows[0]["id"].ToString();
                        designation = d.Rows[0]["des"].ToString();
                    }

                    if (appro.reason == "" || appro.reason == null)
                        appro.reason = "No";
                    else
                        appro.reason = appro.reason.Replace("'", "");

                    string uptype = "Status";
                    if (appro.member_sequence == "1")
                    {
                        uptype = "App1Status='Rejected',App1DoneOn=now(),App1ID='" + id + "',App1Name='" + name + "',App1Designation='" + designation + "'";
                    }
                    if (appro.member_sequence == "2")
                    {
                        uptype = "App2Status='Rejected',App2DoneOn=now(),App2ID='" + id + "',App2Name='" + name + "',App2Designation='" + designation + "'";
                    }
                    if (appro.member_sequence == "3")
                    {
                        uptype = "App3Status='Rejected',App3DoneOn=now(),App3ID='" + id + "',App3Name='" + name + "',App3Designation='" + designation + "'";
                    }
                    if (appro.member_sequence == "4")
                    {
                        uptype = "App4Status='Rejected',App4DoneOn=now(),App4ID='" + id + "',App4Name='" + name + "',App4Designation='" + designation + "'";
                    }

                    string query = "update purchaseapprovalsummary set " + uptype + " ,`Status`='Rejected',RejectionReason='" + appro.reject_reason + "' where  ReferenceNo='" + appro.refno + "'";
                    ExecuteMe.DeleteInsertUpdate(query, Connection.Advance.ToString());

                    string set_detail = "update purchaseapprovaldetail set `Status`='Rejected'  where `Status`='Pending' And ReferenceNo='" + appro.refno + "'";
                    ExecuteMe.DeleteInsertUpdate(set_detail, Connection.Advance.ToString());

                    pending[0].CloseReason = "Success";
                }
                catch (Exception ex)
                {
                    pending[0].CloseReason = "Error";
                }
                
            }
            return pending;
        }

        #region validate login otp
        public static string SendLoginOTP(string loginType, string userId, string LoginMember)
        {

            string Email = string.Empty;
            string mob_no = string.Empty;
            string Name = string.Empty;
            if (userId.Contains("-"))
            {
                DataTable dataTable = ExecuteMe.Select($"SELECT Corr_Mob_Student,Corr_Mob_Father,Father_Name,Student_FName FROM lms.signup_student_master_temp WHERE New_Student_ID is NULL and Mode_GLAU_Rgno='{userId}';", Connection.Attendance.ToString());

                if (dataTable.Rows.Count > 0)
                {
                    mob_no = (LoginMember == "P" ? dataTable.Rows[0]["Corr_Mob_Father"].ToString() : dataTable.Rows[0]["Corr_Mob_Student"].ToString());
                    Name = (LoginMember == "P" ? dataTable.Rows[0]["Father_Name"].ToString() : dataTable.Rows[0]["Student_FName"].ToString());
                }
                else
                {
                    dataTable = ExecuteMe.Select("SELECT Corr_Mob_Student,Corr_Mob_Father,Father_Name,Student_FName FROM gla_student_management.student_master WHERE Mode_GLAU_Rgno='" + userId + "';", Connection.Attendance.ToString());
                    if (dataTable.Rows.Count > 0)
                    {
                        mob_no = (LoginMember == "P" ? dataTable.Rows[0]["Corr_Mob_Father"].ToString() : dataTable.Rows[0]["Corr_Mob_Student"].ToString());
                        Name = (LoginMember == "P" ? dataTable.Rows[0]["Father_Name"].ToString() : dataTable.Rows[0]["Student_FName"].ToString());
                    }
                }
            }
            else
            {
                if (loginType == "Student")
                {
                    //get student mobile no
                    DataTable dataTable = ExecuteMe.Select("SELECT Corr_Mob_Student,Corr_Mob_Father,B.Email,Father_Name,Student_FName FROM student_semester A,student_master B WHERE A.Student_ID=B.Student_ID AND A.MRollNo='" + userId + "'", Connection.Attendance.ToString());
                    if (dataTable.Rows.Count > 0)
                    {
                        mob_no = (LoginMember == "P" ? dataTable.Rows[0]["Corr_Mob_Father"].ToString() : dataTable.Rows[0]["Corr_Mob_Student"].ToString());
                        Name = (LoginMember == "P" ? dataTable.Rows[0]["Father_Name"].ToString() : dataTable.Rows[0]["Student_FName"].ToString());
                        Email = dataTable.Rows[0]["Email"].ToString();
                    }
                }
                else
                {
                    //get employee mobile no
                    DataTable dataTable = ExecuteMe.Select("SELECT contactno,emailid,first_name FROM salary_management.emp_master WHERE employee_code='" + userId + "'", Connection.Attendance.ToString());
                    if (dataTable.Rows.Count > 0)
                    {
                        mob_no = dataTable.Rows[0][0].ToString();
                        Email = dataTable.Rows[0][1].ToString();
                        Name = dataTable.Rows[0][2].ToString();
                    }
                }
            }
            //mob_no = "7454915503"; //for testing purpose
            DataTable dt = ExecuteMe.Select("select Userid from app_login_otp_sender WHERE Userid='" + userId + "'  and DATE(updated_on) = DATE(NOW()) ", Connection.Attendance.ToString());
            DataTable dt1 = ExecuteMe.Select("select Text from othervalues where Type='App Login Max OTP Allow'", Connection.Attendance.ToString());

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count < int.Parse(dt1.Rows[0][0].ToString()))
                {
                    var otp = new Random().Next(100000, 999999).ToString();
                    var result = Export.messagesendersApp(mob_no, "Dear, Your Login OTP- " + otp + " For your GLAMS APP Valid For next 2 minutes. GLAU -GLA University");

                    if (!string.IsNullOrWhiteSpace(Email))
                    {
                        var r = SendEmailOtp("", "", otp, Email);
                    }
                    if (result.Contains("Success"))
                    {
                        ExecuteMe.DeleteInsertUpdate("insert into app_login_otp_sender(userid,otp,updated_on,update_from,phone_no) VALUES('" + userId + "','" + otp + "',NOW(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + mob_no + "');", Connection.Attendance.ToString());
                        return "We have sent a One-Time Password (OTP) to your mobile number ending in " + MaskMobileNumber(mob_no) + " " + (Email != "" ? " And official email (gla.ac.in)" : "") + ". The OTP is valid for 2 minutes.#" + Name + "";
                    }
                    return "";
                }
                else
                {
                    return "Sorry! OTP Limit Exceeded For Today\nPlease Try Again Later.#" + Name;
                }
            }
            else
            {
                try
                {
                    var otp = new Random().Next(100000, 999999).ToString();
                    var result = Export.messagesendersApp(mob_no, "Dear, Your Login OTP- " + otp + " For your GLAMS APP Valid For next 2 minutes. GLAU -GLA University");
                    var r = SendEmailOtp("", "", otp, Email);
                    if (result.Contains("Success"))
                    {
                        ExecuteMe.DeleteInsertUpdate("insert into app_login_otp_sender(userid,otp,updated_on,update_from,phone_no) VALUES('" + userId + "','" + otp + "',NOW(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + mob_no + "');", Connection.Attendance.ToString());
                        return "We have sent a One-Time Password (OTP) to your mobile number ending in " + MaskMobileNumber(mob_no) + ". The OTP is valid for 2 minutes.#" + Name;
                    }
                    return "";
                }
                catch (Exception ex)
                {
                    return ex.StackTrace.ToString();
                }

            }
        }
        public static string MaskMobileNumber(string mobileNumber)
        {
            if (string.IsNullOrEmpty(mobileNumber) || mobileNumber.Length <= 4)
            {
                return mobileNumber;
            }

            string lastFourDigits = mobileNumber.Substring(mobileNumber.Length - 4);
            return lastFourDigits.PadLeft(mobileNumber.Length, 'x');
        }
        public static string SendEmailOtp(string mytype, string Name, string OTP, string ToEmail)
        {
            if (!string.IsNullOrEmpty(ToEmail))
            {
                string msg = "<div style=\"width: 720px; font-family:Trebuchet MS; font-size:11px;\"><table width=\"100%\"><tr><td><table width=\"100%\" ><tr><td style=\"text-align: left; width:150px\"><div style=\"background-image:url(cid:Logo); height:60px; width:141px; background-size:141px 60px; \" /></td><td class=\"style2\"><span class=\"style5\">17km Stone, NH-2, Mathura-Delhi Road<br />P.O. Chaumuhan, Mathura-281 406 (U.P.) INDIA</span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Tel.: </span></strong><span class=\"style4\">+91-5662-250900, 250909</span></span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Fax: </span></strong><span class=\"style4\">+91-5662-241687</span></span></td></tr></table></td></tr></table><hr size=\"1\" /><table width=\"100%\"><tr><td class=\"style16\"><br/><p style='font-size:12px' align=\"center\" class=\"MsoNormal\"><strong><u>GLA University Mobile App Login OTP</u></strong></p></td></tr><tr><td class=\"style14\"><p class=\"MsoNormal\"><br/>Hi <strong style='line-height:1.6;'></b>" + ",</strong></p></td></tr><tr><td class=\"style6\"><p class=\"MsoNormal\" style=\"text-align: justify;line-height: 150%; \"><br/><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; \">Your privacy and security are important to us. We've recently received your request for GLAMS App Login OTP. Please use this <b>OTP : `" + OTP + "` </b> Valid for 2 min. only.</p><br /><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; \">Please Don't share your OTP with anyone. This can lead to misuse of your credentials<br/><br/>Best Regards,</p></td></tr><tr><td align=\"center\" class=\"style6\"><table cellspacing=\"0\" cellpadding=\"0\" class=\"style1\" width=\"100%\"><tr><td style=\"text-align: left\"><strong>GLA University, Mathura</span></strong></td></tr><tr><td style=\"text-align: left\">&nbsp;</td></tr><tr><td style=\"text-align: left\">&nbsp;<br/><br/></td></tr><tr><td style=\"padding: 10px; text-align: center; background-color: #1a5448; color: #FFFFFF;\">*** This is an automatically generated email, please do not reply ***<br/>Website : <a href=\"https://glauniversity.in\"><span style=\"color:white\" >https://glauniversity.in</span></a></td></tr></table></td></tr></table></div>";
                string title = "GLA University Moblie App Login OTP";
                string status = "Success";

                string FromEmail = "", FromPass = "";
                bool Find = Export.GetEMailDetails("Regular Student Password Recovery", out FromEmail, out FromPass);
                if (Find)
                {
                    //status = Export.SendEmailWithLogo("hemanta.kuiry@gla.ac.in", FromEmail, FromPass, title, msg, true);
                    status = Export.SendEmailWithLogo(ToEmail, FromEmail, FromPass, title, msg, true);
                    return (status);
                }
                else
                {
                    return ("Sorry!  " + mytype + " Password Recovery Service is Under Maintenance. Please Try Later.");
                }
            }
            else
            {
                return ("Sorry!  " + mytype + " Password Recovery Service is Under Maintenance. Please Try Later.");
            }
        }
        public static string ValidateLoginOtp(string userId, string otp, string macId, string UserType)
        {
            DataTable dt = ExecuteMe.Select("SELECT otp from app_login_otp_sender where seq_no in(select MAX(seq_no) from app_login_otp_sender where  Userid='" + userId + "' and updated_on>DATE_SUB(NOW(), INTERVAL 2 MINUTE));", Connection.Attendance.ToString());
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == otp)
                {
                    if (!string.IsNullOrEmpty(macId))
                    {
                        if (userId.Contains("GLA") && userId.Contains("-"))
                        {

                        }
                        else if (userId.Contains("GLA"))
                        {
                            ExecuteMe.DeleteInsertUpdate("UPDATE user_login SET AppIP='" + macId + "' WHERE Employee_Code='" + userId.Trim() + "'", Connection.Salary.ToString());
                        }
                        else
                        {
                            if (UserType == "Student")
                                ExecuteMe.DeleteInsertUpdate("UPDATE student_login SET AppID='" + macId + "' WHERE User_ID='" + userId.Trim() + "'", Connection.Attendance.ToString());
                            else if (UserType == "Parent")
                                ExecuteMe.DeleteInsertUpdate("UPDATE student_login SET ParentAppId='" + macId + "' WHERE User_ID='" + userId.Trim() + "'", Connection.Attendance.ToString());
                        }
                    }
                    return "Verified";
                }
                else
                {
                    return "Invalid OTP";
                }
            }
            else
            {
                return "Request TimeOut Plaese Login Again";
            }
        }

        #endregion

        #region apply leave
        public static long GetNoOfMonthsExperience(string empCode, string leavedate)
        {
            DataTable dt = ExecuteMe.Select("SELECT TIMESTAMPDIFF(MONTH, doj, '" + leavedate + "')  FROM `emp_master` WHERE employee_code='" + empCode + "';", Connection.Salary.ToString());
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0] == null || string.IsNullOrWhiteSpace(dt.Rows[0][0].ToString()) ? 0 : long.Parse(dt.Rows[0][0].ToString());
            }
            return 0;
        }

        public static long GetNoOfLeavesUsed(string empCode, string year, string month)
        {
            DataTable dt = ExecuteMe.Select("SELECT SUM(IF( LeaveStatus='FullDay',DATEDIFF(LeaveTo,LeaveFrom)+1,(DATEDIFF(LeaveTo,LeaveFrom)+1)/2)) as sum_l FROM `leaveentries_approval` WHERE Employee_Code='" + empCode + "' AND LeaveTypeId=1 AND ((YEAR(leaveFrom)<='" + year + "' AND MONTH(LeaveFrom)<='" + month + "') OR (YEAR(LeaveTo)<='" + year + "' AND MONTH(LeaveTo)<='" + month + "')) AND `Status` IN ('Approved','Pending');", Connection.Salary.ToString());

            if (dt.Rows.Count > 0 && dt.Rows[0]["sum_l"].ToString() != "")
            {
                TypeConverter converter = TypeDescriptor.GetConverter(typeof(long));


                string s = dt.Rows[0]["sum_l"].ToString();

                double doubleNumber = double.Parse(s);

                long l1 = Convert.ToInt64(doubleNumber);

                return dt.Rows[0][0] == null || string.IsNullOrWhiteSpace(dt.Rows[0][0].ToString()) ? 0 : l1;
            }
            return 0;
        }
        public static int get_financial_year(int leaveid)
        {
            if (leaveid != 12 && leaveid != 13)
                return (DateTime.Now.Month >= 7 ? (DateTime.Now.Year) : DateTime.Now.Year - 1);
            else
            {
                //Original code 9 replace to 8
                return (DateTime.Now.Month >= 8 ? (DateTime.Now.Year) : DateTime.Now.Year - 1); //un-comment After Anshy sir order
            }
        }
        #endregion
        public static object getSectionAndSubject(string emp_code)
        {
            DataTable dt = ExecuteMe.Select("select Type from user_login where User_Id='" + emp_code + "' and `Status`='Activated'", Connection.Attendance.ToString());
            List<get_section> course_name = new List<get_section>();
            List<string> subject_name = new List<string>();
            if (dt.Rows.Count > 0)
            {
                string condition = "And Employee_ID='" + emp_code + "'";
                if (dt.Rows[0][0].ToString() == "Class Advisor")
                {
                    DataTable dt1 = ExecuteMe.Select("SELECT Section_ID FROM `classadvisor_section` where Employee_ID='" + emp_code + "'", Connection.Attendance.ToString());
                    condition = condition + " or Batch_ID LIKE '" + dt1.Rows[0][0] + "%'";
                }
                DataTable dt2 = ExecuteMe.Select("SELECT DISTINCT SUBSTRING_INDEX(Batch_ID,'#',1) as section1,SUBSTRING_INDEX(SUBSTRING_INDEX(Batch_ID,'#',3),'#',-1) as section,Batch_ID FROM `employee_section_subject_mapping` where true  " + condition + " order by section", Connection.Attendance.ToString());

                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    DataTable get_course = ExecuteMe.Select("select Tag  from course where `Code`='" + dt2.Rows[i][0] + "'", Connection.Attendance.ToString());
                    course_name.Add(new get_section
                    {
                        course = get_course.Rows[0][0].ToString(),
                        section_ = dt2.Rows[i][1].ToString(),
                        Batch_id = dt2.Rows[i][2].ToString(),
                    });

                }
            }
            return new { coursewithsection = course_name, subjectName = subject_name };
        }
        public static object get_subject(string emp_code, string batch)
        {
            DataTable dt = ExecuteMe.Select("select Type from user_login where User_Id='" + emp_code + "' and `Status`='Activated'", Connection.Attendance.ToString());
            List<get_section> course_name = new List<get_section>();
            List<subject> subject_name = new List<subject>();
            string condition = "";
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "Class Advisor")
                {
                    DataTable d = ExecuteMe.Select("select Section_ID from classadvisor_section where Employee_ID='" + emp_code + "'", Connection.Attendance.ToString());

                    DataTable d1 = new DataTable();
                    if (d.Rows[0][0].ToString() == batch)
                    {
                        d1 = ExecuteMe.Select("SELECT Batch_ID,CONCAT(Subject_Name,' # ',Subject_Code ) as sub FROM `employee_section_subject_mapping` where Employee_ID='" + emp_code + "' or Batch_ID LIKE '" + batch + "#%' ", Connection.Attendance.ToString());

                    }
                    else
                    {
                        d1 = ExecuteMe.Select("SELECT Batch_ID,CONCAT(Subject_Name,' # ',Subject_Code ) as sub FROM `employee_section_subject_mapping` where  Employee_ID='" + emp_code + "'  and Batch_ID LIKE '%#" + batch.Split('#')[2] + "#%'", Connection.Attendance.ToString());
                    }



                    for (int i = 0; i < d1.Rows.Count; i++)
                    {
                        subject_name.Add(new subject
                        {
                            batch_id = d1.Rows[i]["Batch_ID"].ToString(),
                            subject_name = d1.Rows[i]["sub"].ToString(),
                        });
                    }
                }
                else
                {
                    DataTable d = ExecuteMe.Select("SELECT Batch_ID,CONCAT(Subject_Name,' # ',Subject_Code ) as sub FROM `employee_section_subject_mapping` where  Employee_ID='" + emp_code + "' and Batch_ID LIKE '%#" + batch.Split('#')[2] + "#%' ", Connection.Attendance.ToString());
                    for (int i = 0; i < d.Rows.Count; i++)
                    {
                        subject_name.Add(new subject
                        {
                            batch_id = d.Rows[i]["Batch_ID"].ToString(),
                            subject_name = d.Rows[i]["sub"].ToString(),
                        });
                    }
                }
            }


            return subject_name;
        }
        public static object get_student(string batch_id)
        {
            try
            {
                List<student_record> students = new List<student_record>();
                DataTable dt = ExecuteMe.Select("select Roll_No,lecture_attendance.Student_ID,MRollNo,Student_FName,SUM(IF(`StatusOther` != 'L' And lecture_attendance.`Status` = '1',1,0)) 'P',SUM(IF(`StatusOther` != 'L' And lecture_attendance.`Status` = '0',1,0)) 'AB',SUM(IF(`StatusOther` != 'L',1,0)) 'Held', (SUM(IF(`StatusOther` != 'L' And lecture_attendance.`Status` = '1',1,0))/SUM(IF(`StatusOther` != 'L',1,0)))*100 as per from lecture_attendance,student_master,student_semester where lecture_attendance.Student_ID=student_master.Student_ID and student_semester.Student_ID=lecture_attendance.Student_ID and Lecture_ID in (select Lecture_ID from lecture_master WHERE Batch_ID='" + batch_id + "') GROUP BY Student_ID order by Roll_No", Connection.Attendance.ToString());
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    students.Add(new student_record
                    {
                        sr_no = dt.Rows[i]["Roll_No"].ToString(),
                        university_roll = dt.Rows[i]["MRollNo"].ToString(),
                        name = dt.Rows[i]["Student_FName"].ToString(),
                        total_attend = dt.Rows[i]["P"].ToString(),
                        total_absent = dt.Rows[i]["AB"].ToString(),
                        total_held = dt.Rows[i]["Held"].ToString(),
                        percentage = dt.Rows[i]["per"].ToString()
                    });
                }
                return students;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        #region Club Registration
        public static object getClubStudent(string emp_id, string status)
        {
            List<getStudent> students = new List<getStudent>();
            string type = "";
            DataTable dtl1 = ExecuteMe.Select("select count(*) from hostel_attendaance.employee_login_permission where userid='" + emp_id + "'", "HostelR");
            DataTable dtl2 = ExecuteMe.Select("select count(*) from boyshostelattendance.clubdetails where Authority='" + emp_id + "'", "HostelR");
            if (Convert.ToInt32(dtl1.Rows[0][0].ToString()) > 0)
            {
                type = "Warden";
            }
            else if (Convert.ToInt32(dtl2.Rows[0][0].ToString()) > 0)
            {
                type = "Authority";
            }
            else
            {
                return students;
            }


            //Fetch details
            if (!String.IsNullOrEmpty(emp_id))
            {
                string query6 = "";
                if (type.ToString().ToUpper().Equals("WARDEN"))
                {
                    if (status.ToString().Equals("All"))
                    {
                        query6 = "SELECT c1.Univroll,CONCAT(c1.ClubName,'-',cd.StartTime,'-',cd.ClosedTime) as clubnameandtime,c1.Name,CONCAT(c1.Course,'-',c1.Branch,'-',c1.`Year`) as course,CONCAT(c1.hname,'-',c1.roomno) as hostel,c1.Mbnos,if(wstatus='Pending',wstatus,CONCAT(WardenPermission,'-',DATE_FORMAT(WardenPermittedOn,'%d %b %y'))),if(Authstatus='Pending',Authstatus,CONCAT(cd.AuthorityName,'-',cd.MobileNo,'-',DATE_FORMAT(AuthorityPermittedOn,'%d %b %y'))),'" + type + "',Wstatus,Authstatus  FROM boyshostelattendance.clubmaster c1,hostel_attendaance.employee_login_permission e1,boyshostelattendance.clubdetails cd where cd.Clubname=c1.ClubName and c1.hname=e1.hostel and e1.userid='" + emp_id + "'";
                    }
                    else
                    {
                        query6 = "SELECT c1.Univroll,CONCAT(c1.ClubName,' (',cd.StartTime,' To ',cd.ClosedTime,' )') as clubnameandtime,c1.Name,CONCAT(c1.Course,'-',c1.Branch,'-',c1.`Year`) as course,CONCAT(c1.hname,'-',c1.roomno) as hostel,c1.Mbnos,if(wstatus='Pending',wstatus,CONCAT(WardenPermission,'-',DATE_FORMAT(WardenPermittedOn,'%d %b %y'))),if(Authstatus='Pending',Authstatus,CONCAT(cd.AuthorityName,'-',cd.MobileNo,'-',DATE_FORMAT(AuthorityPermittedOn,'%d %b %y'))),'" + type + "',Wstatus,Authstatus  FROM boyshostelattendance.clubmaster c1,hostel_attendaance.employee_login_permission e1,boyshostelattendance.clubdetails cd where cd.Clubname=c1.ClubName and c1.hname=e1.hostel and e1.userid='" + emp_id + "' and c1.Wstatus='" + status + "'";
                    }
                    DataTable dt = ExecuteMe.Select(query6, "HostelR");
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            students.Add(new getStudent
                            {
                                Univroll = dt.Rows[i]["Univroll"].ToString(),
                                clubnameandtime = dt.Rows[i]["clubnameandtime"].ToString(),
                                Name = dt.Rows[i]["Name"].ToString(),
                                course = dt.Rows[i]["course"].ToString(),
                                hostel = dt.Rows[i]["hostel"].ToString(),
                                Mbnos = dt.Rows[i]["Mbnos"].ToString(),
                                Wstatus = dt.Rows[i]["Wstatus"].ToString(),
                                Authstatus = dt.Rows[i]["Authstatus"].ToString()

                            });
                        }


                    }
                    return students;
                }
                else
                {
                    if (status.ToString().Equals("All"))
                    {
                        query6 = "SELECT c1.Univroll,c1.ClubName,c1.Name,CONCAT(c1.Course,'-',c1.Branch,'-',c1.`Year`) as course,CONCAT(c1.hname,'-',c1.roomno) as hostel,c1.Mbnos,if(wstatus='Pending',wstatus,CONCAT(WardenPermission,'-',DATE_FORMAT(WardenPermittedOn,'%d %b %y'))),if(Authstatus='Pending',Authstatus,CONCAT(AuthorityPermission,'-',DATE_FORMAT(AuthorityPermittedOn,'%d %b %y'))),'" + type + "',Wstatus,Authstatus FROM boyshostelattendance.clubmaster c1,boyshostelattendance.clubdetails e1 where c1.ClubName=e1.Clubname and e1.Authority='" + emp_id + "'";
                    }
                    else
                    {
                        query6 = "SELECT c1.Univroll,c1.ClubName,c1.Name,CONCAT(c1.Course,'-',c1.Branch,'-',c1.`Year`) as course,CONCAT(c1.hname,'-',c1.roomno) as hostel,c1.Mbnos,if(wstatus='Pending',wstatus,CONCAT(WardenPermission,'-',DATE_FORMAT(WardenPermittedOn,'%d %b %y'))),if(Authstatus='Pending',Authstatus,CONCAT(AuthorityPermission,'-',DATE_FORMAT(AuthorityPermittedOn,'%d %b %y'))),'" + type + "',Wstatus,Authstatus FROM boyshostelattendance.clubmaster c1,boyshostelattendance.clubdetails e1 where c1.ClubName=e1.Clubname and e1.Authority='" + emp_id + "' and c1.Authstatus='" + status + "'";
                    }
                    DataTable dt = ExecuteMe.Select(query6, "HostelR");
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            students.Add(new getStudent
                            {
                                Univroll = dt.Rows[i]["Univroll"].ToString(),
                                ClubName = dt.Rows[i]["ClubName"].ToString(),
                                Name = dt.Rows[i]["Name"].ToString(),
                                course = dt.Rows[i]["course"].ToString(),
                                hostel = dt.Rows[i]["hostel"].ToString(),
                                Mbnos = dt.Rows[i]["Mbnos"].ToString(),
                                Wstatus = dt.Rows[i]["Wstatus"].ToString(),
                                Authstatus = dt.Rows[i]["Authstatus"].ToString()

                            });
                        }


                    }
                    return students;

                }

            }
            else
            {
                return students;
            }
        }


        public static string clubStudentApproveorReject(string univroll, string empId, string clubname, string employeedetails, string Opr)
        {
            string status = "Sorry ? Record not found for approval.";


            //Check Warden or coach
            string emptype = "";
            DataTable dtl1 = ExecuteMe.Select("select count(*) from hostel_attendaance.employee_login_permission where userid='" + empId + "'", "HostelR");
            DataTable dtl2 = ExecuteMe.Select("select count(*) from boyshostelattendance.clubdetails where Authority='" + empId + "'", "HostelR");
            if (Convert.ToInt32(dtl1.Rows[0][0].ToString()) > 0)
            {
                emptype = "Warden";
            }
            else if (Convert.ToInt32(dtl2.Rows[0][0].ToString()) > 0)
            {
                emptype = "Authority";
            }
            else
            {
                status = "Sorry, Please select valid type.";
                return status;
            }

            if (Opr.ToLower() == "reject" && emptype == "Authority")
            {
                ExecuteMe.DeleteInsertUpdate("update boyshostelattendance.clubmaster set Authstatus='Cancel',status='Cancel',AuthorityPermission='" + employeedetails + "',AuthorityPermittedOn=now() where Univroll='" + univroll + "' and ClubName='" + clubname + "' and (Authstatus='Pending' or wstatus='Pending') ", "HostelR");

                status = "You have successfully Reject club request.";
                return status;
            }
            else if (Opr.ToLower() == "reject" && emptype == "Warden")
            {
                status = "Sorry! You Cannot Cancel This Request";
                return status;
            }



            DataTable dt1 = ExecuteMe.Select("select count(*),Authstatus,wstatus from boyshostelattendance.clubmaster where Univroll='" + univroll + "' and ClubName='" + clubname + "' and (Authstatus='Pending' or wstatus='Pending') ", "HostelR");

            if (Convert.ToInt32(dt1.Rows[0][0].ToString()) > 0)
            {
                if (dt1.Rows[0]["Authstatus"].ToString().Equals("Pending") && emptype.ToString().ToUpper().Equals("AUTHORITY"))
                {
                    //Update Authority details
                    ExecuteMe.DeleteInsertUpdate("update boyshostelattendance.clubmaster set Authstatus='Approved',AuthorityPermission='" + employeedetails + "',AuthorityPermittedOn=now() where Univroll='" + univroll + "' and ClubName='" + clubname + "' and (Authstatus='Pending' or wstatus='Pending') ", "HostelR");

                    status = "You have successfully approved club request.";
                    return status;
                }
                else
                {
                    status = "Sorry, No Any records pending for approval.";

                }

                if (dt1.Rows[0]["Authstatus"].ToString().Equals("Approved") && dt1.Rows[0]["wstatus"].ToString().Equals("Pending") && emptype.ToString().ToUpper().Equals("WARDEN"))
                {
                    //Update warden details
                    ExecuteMe.DeleteInsertUpdate("update boyshostelattendance.clubmaster set status='Active',wstatus='Approved',WardenPermission='" + employeedetails + "',WardenPermittedOn=now() where Univroll='" + univroll + "' and ClubName='" + clubname + "' and (Authstatus='Pending' or wstatus='Pending') ", "HostelR");

                    status = "You have successfully approved club request.";
                    return status;
                }
                else
                {
                    status = "Sorry detail is not approved by Club Auhtority.";
                }
            }

            return status;
        }
        public static List<clubs> clubdetails(string empid)
        {
            List<clubs> list = new List<clubs>();

            string q1 = "select Clubname from boyshostelattendance.clubdetails where Authority='" + empid + "' ";
            DataTable dt = ExecuteMe.Select(q1,"HostelR");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new clubs
                {
                    club_name = dt.Rows[i]["Clubname"].ToString(),
                });
            }

            return list;
        }

        public static List<getClubAttendanceStudence> ClubAttendance(string ClubName, string attendance, string date)
        {
            //Absent Student,Remarkable Student

            int k = 0;
            string query6 = "";

            List<getClubAttendanceStudence> list = new List<getClubAttendanceStudence>();
            genrate_club_attendnace(date);

            if (!string.IsNullOrEmpty(ClubName))
            {
                if (attendance.ToString().ToUpper().Equals("ALL"))
                {
                    query6 = "SELECT Univroll,ClubName,Name,CONCAT(Course,'-',Branch,'-',`Year`) as course,CONCAT(hname,'-',roomno) as hostel,Mbnos,IF(Attendance='A','False','True') as status,IF(InTime is NULL,'00:00:000',TIME_FORMAT(InTime,'%h:%i %p')) as intime,IF(OutTime is NULL,'00:00:000',TIME_FORMAT(OutTime,'%h:%i %p')) as outtime FROM boyshostelattendance.clubattendance WHERE ClubName='" + ClubName + "' and DATE(AttendanceDate)=DATE('" + date + "')  ORDER BY Name";
                }
                else if (attendance.ToString().ToUpper().Equals("A") || attendance.ToString().ToUpper().Equals("P"))
                {
                    query6 = "SELECT Univroll,ClubName,Name,CONCAT(Course,'-',Branch,'-',`Year`) as course,CONCAT(hname,'-',roomno) as hostel,Mbnos,IF(Attendance='A','False','True') as status,IF(InTime is NULL,'00:00:000',TIME_FORMAT(InTime,'%h:%i %p')) as intime,IF(OutTime is NULL,'00:00:000',TIME_FORMAT(OutTime,'%h:%i %p')) as outtime  FROM boyshostelattendance.clubattendance WHERE ClubName='" + ClubName + "' and DATE(AttendanceDate)=DATE('" + date + "') and Attendance='" + attendance + "'  ORDER BY Name";
                }
                else
                {
                    string query = "select count(*) FROM boyshostelattendance.clubattendance where DATE(AttendanceDate)=DATE('" + date + "')";
                    DataTable dt3 = ExecuteMe.Select(query, "HostelR");
                    if (dt3.Rows.Count > 0)
                    {
                        query6 = "SELECT Univroll,ClubName,Name,CONCAT(Course,'-',Branch,'-',`Year`) as course,CONCAT(hname,'-',roomno) as hostel,Mbnos,IF(Attendance='A','False','True') as status,IF(InTime is NULL,'00:00:000',TIME_FORMAT(InTime,'%h:%i %p')) as intime,IF(OutTime is NULL,'00:00:000',TIME_FORMAT(OutTime,'%h:%i %p')) as outtime FROM boyshostelattendance.clubattendance WHERE ClubName='" + ClubName + "' and DATE(AttendanceDate)=DATE('" + date + "')  ORDER BY Name";


                        DataTable dt4 = ExecuteMe.Select(query6, "HostelR");
                        if (dt4.Rows.Count > 0)
                        {

                            for (int i = 0; i < dt4.Rows.Count; i++)
                            {
                                list.Add(new getClubAttendanceStudence
                                {
                                    Univroll = dt4.Rows[i]["Univroll"].ToString(),
                                    ClubName = dt4.Rows[i]["ClubName"].ToString(),
                                    Name = dt4.Rows[i]["Name"].ToString(),
                                    course = dt4.Rows[i]["course"].ToString(),
                                    hostel = dt4.Rows[i]["hostel"].ToString(),
                                    Mbnos = dt4.Rows[i]["Mbnos"].ToString(),
                                    status = dt4.Rows[i]["status"].ToString(),
                                    intime = dt4.Rows[i]["intime"].ToString(),
                                    outtime = dt4.Rows[i]["outtime"].ToString()
                                });
                            }

                        }
                        return list;

                    }

                }

                DataTable dt = ExecuteMe.Select(query6, "HostelR");
                if (dt.Rows.Count > 0)
                {

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(new getClubAttendanceStudence
                        {
                            Univroll = dt.Rows[i]["Univroll"].ToString(),
                            ClubName = dt.Rows[i]["ClubName"].ToString(),
                            Name = dt.Rows[i]["Name"].ToString(),
                            course = dt.Rows[i]["course"].ToString(),
                            hostel = dt.Rows[i]["hostel"].ToString(),
                            Mbnos = dt.Rows[i]["Mbnos"].ToString(),
                            status = dt.Rows[i]["status"].ToString(),
                            intime = dt.Rows[i]["intime"].ToString(),
                            outtime = dt.Rows[i]["outtime"].ToString()
                        });
                    }

                }


                return list;
            }
            else
            {
                return list;
            }
        }


        public static List<getStudentfAttendance> getStudentForAttendance(string empId, string clubName, string date)
        {
            List<getStudentfAttendance> list = new List<getStudentfAttendance>();

            string q1 = "select A.Univroll,A.`Name` from boyshostelattendance.clubmaster A,gla_student_management.student_semester B WHERE A.`Status`='Active' and A.ClubName='" + clubName + "' and A.Univroll=B.MRollNo and B.Semester!='PO';";

            q1 = "select A.Univroll,A.`Name` from boyshostelattendance.clubmaster A  WHERE A.`Status`='Active' and A.ClubName='" + clubName + "' ;\r\n";

            DataTable d = ExecuteMe.Select(q1, "HostelR");

            string Rolls = string.Join(",", d.AsEnumerable().Select(r => r.Field<string>("Univroll")).ToArray());
            string Query = "SELECT A.MRollNo,B.Student_FName FROM gla_student_management.student_semester A,gla_student_management.student_master B WHERE A.Student_ID=B.Student_ID AND `Status`!='PO' AND MRollNo IN (" + Rolls + ")";

            DataTable dt = ExecuteMe.Select(Query, Connection.Attendance.ToString());
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new getStudentfAttendance
                {
                    Name = dt.Rows[i]["Student_FName"].ToString(),
                    Univroll = dt.Rows[i]["MRollNo"].ToString()
                });
            }
            return list;
        }

        public static string ClubAttendanceUpdate(string clubname, string type, string detail, string emp, string date)
        {

            string status = "Pending";


            genrate_club_attendnace(date);

            string query = "";

            string[] univroll = detail.ToString().Split('#');
            if (univroll.Length > 0)
            {
                for (int i = 0; i < univroll.Length; i++)
                {
                    if (type.ToString().Equals("In-Attendance"))
                    {
                        query += "update boyshostelattendance.clubattendance set Attendance='P',InTime=now(),CalculatedBy='" + emp + "',CalculatedOn=now(),CalculatedIp='Android'  where Univroll='" + univroll[i].ToString() + "' and ClubName='" + clubname + "' and DATE(AttendanceDate)=DATE('" + date + "');";
                    }
                    else
                    {
                        query += "update boyshostelattendance.clubattendance set Attendance='P',OutTime=now(),CalculatedBy='" + emp + "',CalculatedOn=now(),CalculatedIp='Android'  where Univroll='" + univroll[i].ToString() + "' and ClubName='" + clubname + "' and DATE(AttendanceDate)=DATE('" + date + "');";
                    }
                }
                ExecuteMe.DeleteInsertUpdate(query,"HostelR");
                status = "Attendance Updated Successfully.";
            }
            else
            {
                status = "No Any Records Found.";
            }

            return status;
        }

        public static string genrate_club_attendnace(string date)
        {
            string status = "Pending";

            DataTable dt = ExecuteMe.Select("select count(*) from boyshostelattendance.clubattendance where DATE(AttendanceDate)=DATE('" + date + "')", "HostelR");
            if (Convert.ToInt32(dt.Rows[0][0].ToString()) > 0)
            {
                status = "Already";
            }
            else
            {
                string query = "INSERT into boyshostelattendance.clubattendance(Univroll,Name,Course,Branch,Year,Mbnos,Mbnoh,emailid,ClubName,Attendance,AttendanceDate,hname,roomno) ";
                query += "select Univroll,Name,Course,Branch,Year,Mbnos,Mbnoh,emailid,ClubName,'A','" + date + "',hname,roomno from boyshostelattendance.clubmaster where status='Active'";
                ExecuteMe.DeleteInsertUpdate(query, "HostelR");
                status = "Success";
            }


            return status;
        }
        #endregion


        #region for upload event
        public static List<coursehead> GetCourseHeadForAdvertisement(string CampusCode, string admitType, string semester)
        {
            string c = CampusCode;

            string condition = "";
            if (CampusCode != "All")
            {
                condition += "And CampusName='" + CampusCode + "'";
            }
            if (semester != "All")
            {
                string[] s = semester.Split(',');

                List<string> s1 = new List<string>();


                condition += "And MySem in (" + string.Join(",", s).ToString() + ") ";
            }
            if (admitType != "All")
            {
                condition += "And AdmitType='" + admitType + "'";
            }



            List<coursehead> list0 = new List<coursehead>();
            string str = "select DISTINCT main,course,MySem,MyCourseCode from registrations where true " + condition + " ORDER BY MyCourseCode,MySem";
            DataTable dt1 = ExecuteMe.Select(str, Connection.Attendance.ToString());
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                list0.Add(new coursehead
                {
                    course = dt1.Rows[i]["main"].ToString(),
                    branch = dt1.Rows[i]["course"].ToString(),
                    semester = dt1.Rows[i]["MySem"].ToString(),
                    course_code = dt1.Rows[i]["MyCourseCode"].ToString(),
                });
            }
            return list0;
        }
       
        public static object adupload(SubmitAdvertisementDetail eventupload, string EmpId,string EmpName)
        {
            //if(eventupload.addordelete=="Add")
            //{
            DataTable ty = ExecuteMe.Select("SELECT Type FROM user_login where  User_Id ='" + EmpId + "'", Connection.Attendance.ToString());
            if (ty.Rows.Count > 0)
            {
                if (ty.Rows[0][0].ToString() == "Admin" || ty.Rows[0][0].ToString() == "HOD")
                {
                    string queForRef = "Select CONCAT(max(TransactionID+1),'" + EmpId + "') as ref from event_calendar ";
                    DataTable dtRef = ExecuteMe.Select(queForRef, Connection.Attendance.ToString());

                    string insertintonotice = "insert into event_calendar (Session,Caption,Message,UploadedOn,UploadedByID,UploadedByName,UploadFrom,VideoLink,ReferenceNoForFile,ComeFrom,Department,Gender) values ";
                    insertintonotice = insertintonotice + "((select CurrentSession from campus_session_mapping where CampusCode='101' and ApplicationCode='0' and IsActive='1' and AdmissionSubSession='Summer'),'" + eventupload.Caption.Trim().Replace("'", "''").Replace("\"", "\\\"") + "','" + eventupload.Message.Trim().Replace("\n", "<br/>").Replace("'", "''").Replace("\"", "\\\"") + "',now(),'" + EmpId + "','"+EmpName+"','" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + eventupload.video_link + "','" + dtRef.Rows[0][0].ToString() + "','Advertisement Data','" + eventupload.Department + "','" + eventupload.Gender + "')";
                    
                    ExecuteMe.DeleteInsertUpdate(insertintonotice, Connection.Attendance.ToString());
                    DataTable DD = ExecuteMe.Select("Select MAX(TransactionID) from event_calendar where UploadedByID='" + EmpId + "'", Connection.Attendance.ToString());
                    if (eventupload.Courses.Count > 0)
                    {
                        if (DD.Rows.Count > 0 && DD.Rows[0][0].ToString().Length > 0)
                        {
                            string ins = "insert into event_calendar_courses (MainID,PCourseCode,PSemester,PCouse,PBranch) values ";

                            for (int i = 0; i < eventupload.Courses.Count; i++)
                            {
                                ins = ins + "(" + DD.Rows[0][0].ToString() + ",'" + eventupload.Courses[i].course_code + "','" + eventupload.Courses[i].semester + "','" + eventupload.Courses[i].course + "','" + eventupload.Courses[i].branch + "'),";

                                var tempTransactionID = DD.Rows[0][0].ToString();
                                //string myquerych = "INSERT INTO notice_logs_external(`Session`,UniversityRollNo, ComeFrom,Type,Caption,Message,MessageOn,UploadedBy,UploadedFrom,TransactionID,ReferenceNoForFile,VideoLink,AttachmentType,uploaded_by_id)" +
                                //    " SELECT '2023-24',MRollNo ,'Advertisement Data','Advertisement','" + eventupload.Caption.Trim().Replace("'", "''").Replace("\"", "\\\"") + "','" + eventupload.Message.Trim().Replace("\n", "<br/>").Replace("'", "''").Replace("\"", "\\\"") + "',now(),'" + get_name + "','" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + tempTransactionID + "','" + dtRef.Rows[0][0].ToString() + "','" + eventupload.video_link + "','" + fileExtension + "','" + ipload_id + "'  FROM student_semester WHERE Course_Code='" + eventupload.Courses[i].course_code + "' and Semester='" + eventupload.Courses[i].semester + "' and (Status='Y' or Status='N')";
                                //string myquerych1 = "INSERT INTO notice_logs_external(`Session`,UniversityRollNo, ComeFrom,Type,Caption,Message,MessageOn,UploadedBy,UploadedFrom,TransactionID,ReferenceNoForFile,VideoLink,AttachmentType,uploaded_by_id)" +
                                //    " SELECT '" + eventupload.Session + "',employee_code ,'Advertisement Data','Advertisement','" + eventupload.Caption.Trim().Replace("'", "''").Replace("\"", "\\\"") + "','" + eventupload.Message.Trim().Replace("\n", "<br/>").Replace("'", "''").Replace("\"", "\\\"") + "',now(),'" + get_name + "','" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + tempTransactionID + "','" + dtRef.Rows[0][0].ToString() + "','" + eventupload.video_link + "','" + fileExtension + "','" + ipload_id + "'  FROM salary_management.emp_master WHERE `status`='Active'";

                                //ExecuteMe.DeleteInsertUpdate(myquerych, "Demo");
                                //ExecuteMe.DeleteInsertUpdate(myquerych1, "Demo");

                            }
                            ExecuteMe.DeleteInsertUpdate(ins.Substring(0, ins.Length - 1), Connection.Attendance.ToString());

                        }
                    }
                }
                else
                {
                    return "Sorry you Are Not Authorized For This Request";
                }


                return "Success";
            }
            else
            {
                return "Sorry you Are Not Authorized For This Request";
            }


        }
        public static string EncryptWithKey(string clearText)
        {

            string EncryptionKey = "GLA";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }
        public static object uploadFileForadvertisement(HttpPostedFile file, string empCode)
        {
            ApiResponse apiResponse = new ApiResponse();
            var k = System.Web.HttpContext.Current.Request["FirstYearFile"];

            string ParentUrl = Export.GetParentOfRoot();
            if (System.IO.Directory.Exists(ParentUrl + ("/Students/EventCalendar/Advertisement/")) == false)
            {
                System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/EventCalendar/Advertisement"));
            }
           string path = ParentUrl + ("/Students/EventCalendar/Advertisement") + "/";
            //string path = System.Web.HttpContext.Current.Server.MapPath("~/Students/EventCalendar/Advertisement/");
            //if (!Directory.Exists(path))
            //{
            //    Directory.CreateDirectory(path);
            //}
            HttpPostedFile postedFile = file;
           
            var ext = Path.GetExtension(postedFile.FileName);

            DataTable Dt = new DataTable();
            if (k == "Yes")
            {
                Dt = ExecuteMe.Select("select max(ReferenceNoForFile) from lms.notification_new_admission where uploadedBy='" + empCode + "'", Connection.Attendance.ToString());
            }
            else
            {
                Dt = ExecuteMe.Select("select ReferenceNoForFile from event_calendar where UploadedByID='" + empCode + "' and TransactionID IN(select MAX(TransactionID) from event_calendar WHERE  UploadedByID='" + empCode + "')", Connection.Attendance.ToString());
            }
            var enc_name = EncryptWithKey(Dt.Rows[0][0].ToString());
            var f_name = enc_name.Replace('/', '-').Replace('+','_').Replace('&','n').Replace('?','q');
            postedFile.SaveAs(path + f_name + ext);
            string q = string.Empty;
            if (k == "Yes")
            {
                 q = "update lms.notification_new_admission set AttachmentType='" + ext + "',FileName='" + f_name + "',Attachment=1 where ReferenceNoForFile='" + Dt.Rows[0][0].ToString() + "' ";
                ExecuteMe.DeleteInsertUpdate(q, Connection.Attendance.ToString());
            }
            else
            {
                 q = "update event_calendar set AttachmentType='" + ext + "',FileName='" + f_name + "',Attachment=1 where ReferenceNoForFile='" + Dt.Rows[0][0].ToString() + "' ";
                ExecuteMe.DeleteInsertUpdate(q, Connection.Attendance.ToString());
            }

            apiResponse.Status = "Success";
            apiResponse.Message = "Post Upload Successfully";
            return apiResponse;

        }

        public static List<GetAddDetail> GetEmpadcertismentDetail(string EmpId)
        {
            DataTable dt = ExecuteMe.Select("select TransactionID,CONCAT(Caption,' ( ','On : ',DATE(UploadedOn)) 'Caption' from event_calendar where UploadedByID='" + EmpId + "' and `Status`='Approved' and `Session`=(SELECT * from current_session) ORDER BY UploadedOn DESC", Connection.Attendance.ToString());
            List<GetAddDetail> list = new List<GetAddDetail>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new GetAddDetail
                {
                    TransactionID = dt.Rows[i]["TransactionID"].ToString(),
                    Caption = dt.Rows[i]["Caption"].ToString(),
                });
            }
            return list;

        }
        public static object deleteAdvertisement(string EmpId, string transectionId)
        {
            ApiResponse apiResponse = new ApiResponse();
            DataTable dt = ExecuteMe.Select("select ReferenceNoForFile from event_calendar where TransactionID='" + transectionId + "'", Connection.Attendance.ToString());
            ExecuteMe.DeleteInsertUpdate("update event_calendar SET `Status`='Deleted' where TransactionID='" + transectionId + "' and UploadedByID='" + EmpId + "'", Connection.Attendance.ToString());
            ExecuteMe.DeleteInsertUpdate("DELETE from notice_logs_external WHERE ReferenceNoForFile='" + dt.Rows[0][0] + "'", Connection.Attendance.ToString());

            apiResponse.Status = "Success";
            apiResponse.Message = "Post Detele Successfully";
            return apiResponse;
        }

        #endregion



        #region get step for notice floating
        public static object Getstep()
        {
            List<string> lst = new List<string>();
            lst.Add("Other");
            lst.Add("Course Registration Pending");
            lst.Add("Exam Fee Not Paid");
            lst.Add("Exam Not Book");
            lst.Add("Pending Fee Details");
            lst.Add("Exam Booked But Not Attempt");
            lst.Add("Admission Not Taken");

            List<string> Course = new List<string>();
            DataTable cou = ExecuteMe.Select("SELECT DISTINCT Tag FROM lms.`lead_master` where CampusCode='101' AND Tag!='' ORDER BY Tag", Connection.Attendance.ToString());

            for (int i = 0; i < cou.Rows.Count; i++)
            {
                Course.Add(cou.Rows[i]["Tag"].ToString());
            }


            return new { lst = lst, course = Course };
        }

        public static object insertNoticeForFirstYear(string empCode, string Name, string Type, List<course> course, string Message, string videoLink)
        {
            DataTable dtIsValid = ExecuteMe.Select("SELECT * FROM gla_student_management.`othervalues` WHERE Type='Ist Year Notice Add' AND FIND_IN_SET('"+ empCode + "',Text);", Connection.Attendance.ToString());

            if (dtIsValid?.Rows.Count > 0) 
            {
                string condition = "";

                if (Type == "Course Registration Pending")
                {
                    condition += " And CourseRegistrationDoneOn is null";
                }

                else if (Type == "Exam Fee Not Paid")
                {
                    condition += " And ExamFeeStatus = 'Pending'";
                }
                else if (Type == "Exam Not Book")
                {
                    condition += " And ExamBooked = 'No'";
                }
                else if (Type == "Pending Fee Details")
                {
                    condition += " And FeeDetails is null";
                }
                else if (Type == "Exam Booked But Not Attempt")
                {
                    condition += " And ExamBooked = 'Yes' And ExamStatus = 'Pending'";
                }
                else if (Type == "Admission Not Taken")
                {
                    condition += " And AdmissionTaken = 'Pending'";
                }

              
                DataTable GetNoriceID = ExecuteMe.Select("select max(TransactionID+1) from lms.notification_new_admission ", Connection.Attendance.ToString());

                for (int i = 0; i < course.Count; i++)
                {
                    string query1 = "insert INTO lms.notification_new_admission (Session,UniversityRollNo,ComeFrom,Type,Caption,Message,MessageOn,UploadedBy,UploadedFrom,ReferenceNoForFile,VideoLink) VALUES ";
                    DataTable dt1 = ExecuteMe.Select("select GLARegNo,Application_No,Name,Contact_1,`Session`,Tag,Father_Name from lms.lead_master where GLARegNo is NOT null and GLARegNo!='' AND Tag='" + course[i].CourseName + "' And TRUE" + condition, Connection.Attendance.ToString());

                    for (int k = 0; k < dt1.Rows.Count; k++)
                    {
                        query1 = query1 + " ( '" + dt1.Rows[k]["Session"]?.ToString() +"', '" + dt1.Rows[k]["GLARegNo"].ToString() + "','App','Notice','" + Type + "','" + Message + "',now(),'" + empCode + "','" + HttpContext.Current.Request.UserHostAddress + "','" + GetNoriceID.Rows[0][0].ToString() + "','" + videoLink + "'),";
                    }
                    if (dt1.Rows.Count > 0)
                    {
                        ExecuteMe.DeleteInsertUpdate(query1.Substring(0, query1.Length - 1), Connection.Attendance.ToString());
                    }
                }
                return "Notice Submitted Successfully";
            }
            else
            {
                return "Sorry! You Are Authorized For This Service";
            }
            
        }





        public static object GetNoticeForFirstYear(string EmpCode, string Name)
        {
            List<object> lst = new List<object>();
            DataTable dt = ExecuteMe.Select("select DISTINCT Caption,Message,ReferenceNoForFile,DATE_FORMAT(MessageOn, '%d-%m-%Y') MessageOn from lms.notification_new_admission where uploadedBy='" + EmpCode + "'", Connection.Attendance.ToString());
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                lst.Add(new
                {
                    Type = dt.Rows[i]["Caption"].ToString(),
                    Message = dt.Rows[i]["Message"].ToString(),
                    FileRefNo = dt.Rows[i]["ReferenceNoForFile"].ToString(),
                    SendOn = dt.Rows[i]["MessageOn"].ToString(),
                });
            }

            return lst;
        }
        public static object DeleteFirstYearNotice(string EmpCode, string Name, string RefIdFile)
        {

            ExecuteMe.DeleteInsertUpdate("DELETE from lms.notification_new_admission where ReferenceNoForFile='" + RefIdFile + "'", Connection.Attendance.ToString());
            return "Notice Deleted SuccessFully";
        }

        #endregion


        public static List<getFilterDetail> addFilterDetail(string CampusCode)
        {
            string q = "select DISTINCT AdmitType,MySem from registrations ORDER BY MySem";
            string q2 = "select DISTINCT Gender from registrations where Gender != ''  ORDER BY semester";

            DataTable dt = ExecuteMe.Select(q, Connection.Attendance.ToString());
            DataTable dt1 = ExecuteMe.Select(q2, Connection.Attendance.ToString());
            List<getFilterDetail> getFilterDetails = new List<getFilterDetail>();
            List<getValueForAcademic> acadval = new List<getValueForAcademic>();
            List<gender> gender1 = new List<gender>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                acadval.Add(new getValueForAcademic
                {
                    AdmitType = dt.Rows[i]["AdmitType"].ToString(),
                    sem = dt.Rows[i]["MySem"].ToString()

                });
            }
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                gender1.Add(new gender
                {
                    gen = dt1.Rows[i]["Gender"].ToString()
                });
            }
            getFilterDetails.Add(new getFilterDetail
            {
                gvalforacademic = acadval,
                genders = gender1,
            });



            return getFilterDetails;
        }


        #region for car
        public static object GetCarPageLoad(string empId, string bookedstatus)
        {
            DataTable dt = ExecuteMe.Select("SELECT s1.id,b1.fromdate,b1.todate,s1.bookingid,b1.carno,b1.carname,b1.drivername,b1.drivermobileno,b1.fromplace,b1.toplace,b1.bookingdate,s1.bookedby_id,s1.bookedby_name,s1.bookedby_mobile,s1.designation,s1.department,s1.purpose,s1.userid,b1.status1 as status,s1.sourcelocation,s1.passengername,(select GROUP_CONCAT(s2.bookedby_name,'-',s2.bookedby_mobile,'(',s2.status,')') from transport.shairingmaster_master s2 where s2.bookingid=s1.bookingid GROUP BY s2.bookingid ) as passenger  FROM transport.booking_master b1,transport.shairingmaster_master s1 where s1.bookingid=b1.id and (s1.userid LIKE '%" + empId + "%' or s1.bookedby_id LIKE '" + empId + "') and b1.status1 LIKE '%" + bookedstatus + "%' ORDER BY b1.id DESC", "HostelR");

            List<object> lst = new List<object>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                lst.Add(new
                {
                    id = dt.Rows[i]["id"].ToString(),
                    fromdate = dt.Rows[i]["fromdate"].ToString(),
                    ToDate = dt.Rows[i]["todate"].ToString(),
                    BookingId = dt.Rows[i]["bookingid"].ToString(),
                    CarNo = dt.Rows[i]["carno"].ToString(),
                    Carname = dt.Rows[i]["carname"].ToString(),
                    driverName = dt.Rows[i]["drivername"].ToString(),
                    DriverContactNo = dt.Rows[i]["drivermobileno"].ToString(),
                    fromPlace = dt.Rows[i]["fromplace"].ToString(),
                    ToPlace = dt.Rows[i]["toplace"].ToString(),
                    BookingDate = dt.Rows[i]["bookingdate"].ToString(),
                    BookById = dt.Rows[i]["bookedby_id"].ToString(),
                    BookByName = Export.ToTitle(dt.Rows[i]["bookedby_name"].ToString()),
                    BookByContact = dt.Rows[i]["bookedby_mobile"].ToString(),
                    designation = Export.ToTitle(dt.Rows[i]["designation"].ToString()),
                    Department = Export.ToTitle(dt.Rows[i]["department"].ToString()),
                    Purpose = dt.Rows[i]["purpose"].ToString(),
                    userid = dt.Rows[i]["userid"].ToString(),
                    Status = dt.Rows[i]["status"].ToString(),
                    sourcelocation = dt.Rows[i]["sourcelocation"].ToString(),
                    passengername = Export.ToTitle(dt.Rows[i]["passengername"].ToString()),
                    passenger = Export.ToTitle(dt.Rows[i]["passenger"].ToString()),

                });
            }
            return lst;


        }
        public static object SearchCar(string empId, string from, string to)
        {
            DateTime originalDateTime = DateTime.Parse(from);
            string FromDateTime = originalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            DateTime originaTolDateTime = DateTime.Parse(to);
            string ToDateTime = originaTolDateTime.ToString("yyyy-MM-dd HH:mm:ss");

            if (originalDateTime > originaTolDateTime)
            {
                return "Sorry! From Date Or Time Is Greater Then To Date Or Time";
            }
            //check Teaching Staff
            DataSet special1 = exequery("select count(*),if(count(*)>0,if(Rule='Yes','1','0'),0) as rule from transport.booking_permission_nonteaching where Employeeid='" + empId + "'");

            if (Convert.ToInt32(special1.Tables[0].Rows[0][0].ToString()) > 0 && special1.Tables[0].Rows[0]["rule"].ToString().Equals("0"))
            {
                //bypass condition
            }
            else
            {
                TimeSpan timerestriction = originalDateTime - DateTime.Now;
                double hours1 = timerestriction.TotalHours;
                if (hours1 < 48)
                {
                    return "Sorry, You can book car before 48 hours from journey time.";
                }
                DataTable d = ExecuteMe.Select("select first_name,deisgnation,santioneddeptt,doj,contactno,emailid,resident_add,staff_type from salary_management.emp_master where employee_code='" + empId + "'", Connection.Attendance.ToString());
                if (special1.Tables[0].Rows[0]["rule"].ToString().Equals("1"))
                {
                }
                else
                {
                    // Check Teaching / Non Teaching
                    if (!d.Rows[0]["staff_type"].ToString().Trim().ToUpper().Equals("TEACHING"))
                    {
                        return "Sorry, Only Teaching staff is applicable for online car booking, For more details kindly contact to Transport Incharge .";
                    }
                    // Check Teaching / Non Teaching
                    //if (d.Rows[0]["santioneddeptt"].ToString().Trim().ToUpper().Equals("UNIVERSITY POLYTECHNIC"))
                    //{
                    //    return "Sorry, Polytechnic department is not allowed applicable for online car booking, For more details kindly contact to Transport Incharge .";
                    //}
                }

                HashSet<string> userIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "GLA101204", "GLA103205" };

                if (!userIds.Contains(empId.ToUpper()))
                {
                    DataSet maximumbooking = exequery("select count(*) from transport.booking_master where userdepartment='" + d.Rows[0]["santioneddeptt"].ToString() + "' AND userid NOT IN ('GLA101204','GLA103205') and status='Booked' and DATE(fromdate)='" + FromDateTime.Split(' ')[0].ToString() + "'");
                    if (Convert.ToInt32(maximumbooking.Tables[0].Rows[0][0].ToString()) >= 1)
                    {
                        return "Sorry, One Department can book only one car in same day, Kindly contact to transport incharge for more informaion.";
                    }
                }
            }
            int dif = originaTolDateTime.ToString("yyyy-MM-dd HH:mm:ss").CompareTo(originalDateTime.ToString("yyyy-MM-dd HH:mm:ss"));
            if (dif > 0)
            {
                MySqlCommand mc = new MySqlCommand("transport.bookingstep1", MyConnections.MyConnectionString("HostelR"));
                mc.CommandTimeout = 120000;
                mc.CommandType = CommandType.StoredProcedure;
                mc.Parameters.AddWithValue("type1", "CAR");
                mc.Parameters.AddWithValue("checkin1", originalDateTime);
                mc.Parameters.AddWithValue("checkout1", originaTolDateTime);
                mc.Parameters.AddWithValue("bookingfor1", "Employee");
                MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                DataSet CurStatus = new DataSet();
                dauu1.Fill(CurStatus);
                if (CurStatus.Tables.Count >= 1)
                {
                    if (CurStatus.Tables[0].Rows[0][0].ToString() != "")
                    {
                        // RId = CurStatus.Tables[0].Rows[0][0].ToString();
                    }
                    List<object> CarList = new List<object>();
                    for (int i = 0; i < CurStatus.Tables[0].Rows.Count; i++)
                    {
                        string driverstatus = transport_car_booking_driver(FromDateTime, CurStatus.Tables[0].Rows[i]["carno"].ToString());
                        string CarStatus = carstatus(CurStatus.Tables[0].Rows[i]["carno"].ToString(), originalDateTime, originaTolDateTime);
                        string EnableBooking = "";
                        if (CarStatus == "Booked" || CarStatus == "Blocked" || CarStatus == "Waiting" || driverstatus.ToString().Equals("NA"))
                        {
                            EnableBooking = "No";
                        }
                        else
                        {
                            List<string> AllDates = GetAllDatesOfTwoDates(from, to);
                            bool isOff = false;
                            foreach (string Date in AllDates)
                            {
                                if (isDriverWeekOff((Date + Convert.ToDateTime(from).ToString(" HH:mm:ss")), CurStatus.Tables[0].Rows[i]["carno"].ToString()))
                                {
                                    isOff = true;
                                    break;
                                }

                            }
                            if (isOff)
                            {
                                CarStatus = "Sorry!! You Can Not Book This Car Due To Unavailability Of Driver During Selected Period....";
                                EnableBooking = "No";
                            }
                            else
                            {
                                EnableBooking = "Yes";
                            }
                        }


                        CarList.Add(new
                        {
                            id = CurStatus.Tables[0].Rows[i]["id"].ToString(),
                            carNo = CurStatus.Tables[0].Rows[i]["carno"].ToString(),
                            CarName = CurStatus.Tables[0].Rows[i]["carname"].ToString(),
                            seat = CurStatus.Tables[0].Rows[i]["seat"].ToString(),
                            MinSeat = CurStatus.Tables[0].Rows[i]["MinSeat"].ToString(),
                            Status = driverstatus.ToString().Equals("NA") ? "Driver Not Available" : CarStatus,
                            Shairing = CurStatus.Tables[0].Rows[i]["Shairing"].ToString(),
                            Driver = CurStatus.Tables[0].Rows[i]["driver"].ToString(),
                            EnableBooking = EnableBooking,
                        });
                    }
                    return CarList;
                }
                return "Sorry! Car Not Available";
            }
            else
            {
                return "Sorry! To Date should be greater than Or Equal the from date.?";
            }
        }
        public static List<string> GetAllDatesOfTwoDates(string FromDate, string ToDate)
        {
            List<string> AllDates = new List<string>();

            DateTime start = DateTime.Parse(FromDate);

            while (start.Date <= DateTime.Parse(ToDate).Date)
            {
                AllDates.Add(start.ToString("yyyy-MM-dd"));
                start = start.AddDays(1);
            }
            return AllDates;
        }

        public static bool isDriverWeekOff(string Date, string carno)
        {

            string q = "select * from transport.driver_master where dutytime=IF(HOUR('" + Date + "')>=6 && HOUR('" + Date + "')<=17,'Day','Night') and carno='" + carno + "' and weekoff =DAYNAME('" + Date + "') and status='Working' ";

            DataSet dt = exequery(q);
            if (dt.Tables.Count > 0 && dt.Tables[0].Rows.Count >= 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static string transport_car_booking_driver(string datefrom, string carno)
        {
            string status = "NA";

            string query5 = "select count(*) from transport.driver_master where dutytime=IF(HOUR('" + datefrom + "')>=6 && HOUR('" + datefrom + "')<=17,'Day','Night') and carno='" + carno + "' and weekoff !=DAYNAME('" + datefrom + "') and status='Working' ";

            DataTable dt = ExecuteMe.Select(query5, "HostelR");
            if (Convert.ToInt32(dt.Rows[0][0].ToString()) > 0)
            {
                status = "Available";
            }
            else
            {
                status = "NA";
            }

            return status;
        }
        public static object GetSharingOrOther(string CarNo, string FromDate, string Todate)
        {

            DateTime FromDatetime = DateTime.Parse(FromDate);
            string FromDateTime = FromDatetime.ToString("yyyy-MM-dd HH:mm:ss");
            DateTime originaTolDateTime = DateTime.Parse(Todate);
            string ToDateTime = originaTolDateTime.ToString("yyyy-MM-dd HH:mm:ss");

            DataTable f = ExecuteMe.Select("select CONCAT(first_name,' [ ',deisgnation,': ',santioneddeptt,' (',employee_code,')',' ]') as emp_details from salary_management.emp_master where `status`='Active' ORDER BY first_name,santioneddeptt", Connection.Attendance.ToString());
            List<string> EmpList = f.AsEnumerable().Select(x => x.ItemArray[0].ToString()).ToList();


            string carstatus = carstatusforbooking(CarNo, FromDatetime, originaTolDateTime);
            string bookingtype = "normal";

            DataTable getminSeat = ExecuteMe.Select("select MinSeats from transport.min_seat_limit where CarNo='" + CarNo + "' and `Status`='1';", "HostelR");
            string minSeat = "1";
            if (getminSeat.Rows.Count > 0)
            {
                minSeat = getminSeat.Rows[0][0].ToString();
            }


            if (carstatus.ToString().Equals("Vacant"))
            {
                return new { bookingtype = "normal", MinSeat = minSeat, empList = EmpList };
            }
            else if (carstatus.ToString().Equals("Shairing") || carstatus.ToString().Equals("Booked"))
            {
                MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["HostelR"].ConnectionString);
                List<object> lst = new List<object>();
                string q = "select * from transport.booking_master ng where (('" + FromDateTime + "' between ng.fromdate and ng.todate) or ('" + ToDateTime + "' between ng.fromdate and ng.todate) or ('" + FromDateTime + "' <= ng.fromdate and '" + ToDateTime + "' >= ng.todate)) and status='Booked' and carno='" + CarNo + "'";
                MySqlDataAdapter da3 = new MySqlDataAdapter(q, con);
                DataSet dt3 = new DataSet();
                da3.Fill(dt3);
                for (int i = 0; i < dt3.Tables[0].Rows.Count; i++)
                {
                    string shairingDetails = "select GROUP_CONCAT(bookedby_name,'-',bookedby_mobile) from transport.shairingmaster_master where bookingid='" + dt3.Tables[0].Rows[i]["id"].ToString() + "' and status='Booked' GROUP BY bookingid";
                    MySqlDataAdapter da5 = new MySqlDataAdapter(shairingDetails, con);
                    DataTable dt5 = new DataTable();
                    da5.Fill(dt5);
                    lst.Add(new
                    {
                        SharingId = dt3.Tables[0].Rows[i]["id"].ToString(),
                        CarName = dt3.Tables[0].Rows[i]["carname"].ToString(),
                        CarNo = dt3.Tables[0].Rows[i]["carno"].ToString(),
                        DateFrom = dt3.Tables[0].Rows[i]["fromdate"].ToString(),
                        DateTo = dt3.Tables[0].Rows[i]["todate"].ToString(),
                        Driver = dt3.Tables[0].Rows[i]["drivername"].ToString(),
                        DriverContact = dt3.Tables[0].Rows[i]["drivermobileno"].ToString(),
                        Status = dt3.Tables[0].Rows[i]["status"].ToString(),
                        BookByName = dt3.Tables[0].Rows[i]["bookedby_name"].ToString(),
                        Bookedby_Mobile = dt3.Tables[0].Rows[i]["bookedby_mobile"].ToString(),
                        Bookedby_Id = dt3.Tables[0].Rows[i]["bookedby_id"].ToString(),
                        FromPlace = dt3.Tables[0].Rows[i]["fromplace"].ToString(),
                        ToPlace = dt3.Tables[0].Rows[i]["toplace"].ToString(),
                        Purpose = dt3.Tables[0].Rows[i]["purpose"].ToString(),
                        SharingDetails = dt5.Rows[0][0].ToString()
                    });
                }
                return new { bookingtype = "Shairing", MinSeat = minSeat, Sharelist = lst, empList = EmpList };
            }
            else
            {
                return "Sorry ! This car is not in booking condition.?";
            }
        }
        public static string carstatusforbooking(string carno, DateTime FromDate, DateTime ToDate)
        {
            string status;


            MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["HostelR"].ConnectionString);
            MySqlCommand cmd1 = new MySqlCommand("select Distinct status,(bookingseat-availseat) as total from transport.booking_master ng where carno='" + carno + "' and (('" + FromDate.ToString("yyyy-MM-dd HH:mm:ss") + "' between ng.fromdate and ng.todate) or ('" + ToDate.ToString("yyyy-MM-dd HH:mm:ss") + "' between ng.fromdate and ng.todate) or ('" + FromDate.ToString("yyyy-MM-dd HH:mm:ss") + "' <= ng.todate and '" + ToDate.ToString("yyyy-MM-dd HH:mm:ss") + "' >= ng.todate)) and status='Booked' or status='Runing' ORDER BY status", con);
            MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
            DataSet dt1 = new DataSet();
            da1.Fill(dt1);

            if (dt1.Tables[0].Rows.Count > 0)
            {
                if (dt1.Tables[0].Rows[0][0].ToString().Equals("Booked") || dt1.Tables[0].Rows[0][0].ToString().Equals("Waiting"))
                {

                    if (Convert.ToInt32(dt1.Tables[0].Rows[0][1].ToString()) > 0)
                    {
                        status = "Shairing";
                    }
                    else
                    {
                        status = "Booked";
                    }
                }
                else
                {
                    status = "Vacant";
                }
            }
            else
            {
                status = "Vacant";
            }
            return status;
        }
        public static object SaveBooking(string empId, SubmitCarDetailsModel Sm)
        {
            DateTime originalDateTime = DateTime.Parse(Sm.fromdate);
            string FromDateTime = originalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            DateTime originaTolDateTime = DateTime.Parse(Sm.todate);
            string ToDateTime = originaTolDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["HostelR"].ConnectionString);
            string query4;
            string status;
            query4 = "select Distinct status from transport.booking_master ng where carid='" + Sm.CarId + "' and (('" + FromDateTime + "' between ng.fromdate and ng.todate) or ('" + ToDateTime + "' between ng.fromdate and ng.todate) or ('" + FromDateTime + "' <= ng.fromdate and '" + ToDateTime + "' >= ng.todate)) and status='Booked' or status='Running' or status='Waiting'";
            MySqlDataAdapter da3 = new MySqlDataAdapter(query4, con);
            DataSet dt3 = new DataSet();
            da3.Fill(dt3);
            MySqlCommand com = new MySqlCommand(query4, con);
            com.CommandType = CommandType.Text;
            if (dt3.Tables[0].Rows.Count > 0)
            {
                status = dt3.Tables[0].Rows[0][0].ToString();
            }
            else
            {
                status = "Vacant";
            }
            if (status.ToString().Equals("Booked") && Sm.bookingtype.Equals("normal"))
            {
                return "Sorry,Your are too late seat is already availed select another seat.";

            }
            else
            {
                string userid1 = empId;
                string year12 = DateTime.Now.Year.ToString();
                if (Sm.bookingtype.Equals("normal"))
                {
                    string[] detail3 = Sm.personname.Split(',');
                    if (detail3.Length == Convert.ToInt32(Sm.noofperson))
                    {
                        if (Convert.ToInt32(Sm.minimumseat) != 0 && Convert.ToInt32(Sm.minimumseat) != Convert.ToInt32(Sm.noofperson))
                        {
                            string message1 = "Sorry ! This vechile required minimum " + Sm.minimumseat + " passenger for booking.";
                            return message1;
                        }
                        DataTable dt = ExecuteMe.Select("select * from salary_management.emp_master where employee_code='" + empId + "'", Connection.Attendance.ToString());
                        DataTable dt1 = ExecuteMe.Select("select * from salary_management.emp_master where employee_code='" + Sm.BookForempId + "'", Connection.Attendance.ToString());

                        MySqlCommand cmd11_bak1 = new MySqlCommand("insert into transport.booking_master(id,carname,carno,carid,fromdate,todate,fromplace,toplace,bookingdate,bookedby_name,bookedby_mobile,designation,department,purpose,userid,username,userdepartment,userdesignation,usermobile,usermail,status,status1,status1_date,msg_status,year,emailid,sourcelocation,bookingseat,availseat,bookedby_id) values('0','" + Sm.carname + "','" + Sm.carno + "','" + Sm.CarId + "','" + FromDateTime + "','" + ToDateTime + "','" + Sm.fromplace + "','" + Sm.toplace + "',now(),'" + dt.Rows[0]["first_name"].ToString() + "','" + dt.Rows[0]["contactno"].ToString() + "','" + dt.Rows[0]["deisgnation"].ToString() + "','" + dt.Rows[0]["santioneddeptt"].ToString() + "','" + Sm.purpose + "','" + userid1 + "','" + dt1.Rows[0]["first_name"].ToString() + "','" + dt1.Rows[0]["santioneddeptt"].ToString() + "','" + dt1.Rows[0]["deisgnation"].ToString() + "','" + dt1.Rows[0]["contactno"].ToString() + "','" + dt1.Rows[0]["emailid"].ToString() + "','Booked','Waiting',now(),'0','" + year12 + "','" + dt1.Rows[0]["emailid"].ToString() + "','" + Sm.sourcelocation + "','" + Sm.bookingseat + "','" + Sm.noofperson + "','" + empId + "')", con);
                        MySqlDataAdapter da11_bak1 = new MySqlDataAdapter(cmd11_bak1);
                        DataTable dt11_bak1 = new DataTable();
                        da11_bak1.Fill(dt11_bak1);

                        MySqlCommand cmd1 = new MySqlCommand("select max(id) from transport.booking_master", con);
                        MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
                        DataSet dt6 = new DataSet();
                        da1.Fill(dt6);
                        for (int i = 0; i < detail3.Length; i++)
                        {
                            MySqlCommand cmd2 = new MySqlCommand("insert into transport.shairingmaster_master(id,bookingid,carno,fromplace,toplace,bookingdate,bookedby_name,bookedby_mobile,designation,department,purpose,userid,username,userdepartment,userdesignation,usermobile,usermail,status,msg_status,emailid,sourcelocation,bookingseat,availseat,bookedby_id,passengername) values('0','" + dt6.Tables[0].Rows[0][0].ToString() + "','" + Sm.carno + "','" + Sm.fromplace + "','" + Sm.toplace + "',now(),'" + dt.Rows[0]["first_name"].ToString() + "','" + dt.Rows[0]["contactno"].ToString() + "','" + dt.Rows[0]["deisgnation"].ToString() + "','" + dt.Rows[0]["santioneddeptt"].ToString() + "','" + Sm.purpose + "','" + userid1 + "','" + dt1.Rows[0]["first_name"].ToString() + "','" + dt1.Rows[0]["santioneddeptt"].ToString() + "','" + dt1.Rows[0]["deisgnation"].ToString() + "','" + dt1.Rows[0]["contactno"].ToString() + "','" + dt1.Rows[0]["emailid"].ToString() + "','Booked','0','" + dt1.Rows[0]["emailid"].ToString() + "','" + Sm.sourcelocation + "','" + Sm.bookingseat + "','1','" + empId + "','" + detail3[i].ToString() + "')", con);
                            MySqlDataAdapter da2 = new MySqlDataAdapter(cmd2);
                            DataTable dt2 = new DataTable();
                            da2.Fill(dt2);
                        }
                        return "Car has been booked successfully..";

                    }
                    else
                    {
                        return "Sorry! Passenger detail should be equal to no of seats each name seprated with comma (,)..";
                    }
                }
                else
                {
                    if (Convert.ToInt32(availseatdetail(Sm.shairingId)) > 0 && Convert.ToInt32(availseatdetail(Sm.shairingId)) >= Convert.ToInt32(Sm.noofperson))
                    {
                        string availseat = availseatdetail(Sm.shairingId);

                        string[] detail3 = Sm.personname.Split(',');
                        if (detail3.Length == Convert.ToInt32(Sm.noofperson))
                        {
                            DataTable dt = ExecuteMe.Select("select * from salary_management.emp_master where employee_code='" + empId + "'", Connection.Attendance.ToString());
                            DataTable dt1 = ExecuteMe.Select("select * from salary_management.emp_master where employee_code='" + Sm.BookForempId + "'", Connection.Attendance.ToString());
                            // UPDATE BOOKING TABLE
                            MySqlCommand cmd1 = new MySqlCommand("UPDATE transport.booking_master SET availseat=availseat + '" + Convert.ToInt32(Sm.noofperson) + "' where id='" + Sm.shairingId + "' ", con);
                            MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
                            DataSet dt2 = new DataSet();
                            da1.Fill(dt2);

                            for (int i = 0; i < detail3.Length; i++)
                            {
                                MySqlCommand cmd2 = new MySqlCommand("insert into transport.shairingmaster_master(id,bookingid,carno,fromplace,toplace,bookingdate,bookedby_name,bookedby_mobile,designation,department,purpose,userid,status,msg_status,emailid,sourcelocation,bookingseat,availseat,bookedby_id,passengername) values('0','" + Sm.shairingId + "','" + Sm.carno + "','" + Sm.fromplace + "','" + Sm.toplace + "',now(),'" + dt.Rows[0]["first_name"].ToString() + "','" + dt.Rows[0]["contactno"].ToString() + "','" + dt.Rows[0]["deisgnation"].ToString() + "','" + dt.Rows[0]["santioneddeptt"].ToString() + "','" + Sm.purpose + "','" + userid1 + "','Booked','0','" + dt1.Rows[0]["emailid"].ToString() + "','" + Sm.sourcelocation + "','" + Sm.bookingseat + "','" + availseat + "','" + empId + "','" + detail3[i].ToString() + "')", con);
                                MySqlDataAdapter da2 = new MySqlDataAdapter(cmd2);
                                DataTable dt7 = new DataTable();
                                da2.Fill(dt7);
                            }

                            MySqlCommand cmd14 = new MySqlCommand("UPDATE transport.shairingmaster_master SET bookingtype='Shairing' where bookingid='" + Sm.shairingId + "' ", con);
                            MySqlDataAdapter da14 = new MySqlDataAdapter(cmd14);
                            DataSet dt14 = new DataSet();
                            da14.Fill(dt14);

                            return "Car has been booked successfully..";

                        }
                        else
                        {
                            return "Sorry! Passenger detail should be equal to no of seats each name seprated with comma (,)..";

                        }

                    }
                    else
                    {
                        return "Sorry !!! Shairing Seat is not available according to no of passenger..";
                    }
                }


            }




        }
        public static string availseatdetail(string bookingid)
        {

            MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["HostelR"].ConnectionString);
            MySqlCommand cmd1 = new MySqlCommand("select bookingseat,count(*) from transport.shairingmaster_master where bookingid='" + bookingid + "' and status='Booked' GROUP BY bookingid; ", con);
            MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
            DataSet dt1 = new DataSet();
            da1.Fill(dt1);
            int finalseat = 0;
            if (dt1.Tables[0].Rows.Count > 0)
            {
                finalseat = Convert.ToInt32(dt1.Tables[0].Rows[0][0].ToString()) - Convert.ToInt32(dt1.Tables[0].Rows[0][1].ToString());

            }

            // availseat.Text = Convert.ToString(finalseat);

            return Convert.ToString(finalseat);
        }
        public static string CancelBooking(string userId, string bookingId, string CancellationId)
        {
            MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["HostelR"].ConnectionString);

            string Status = "Booking has been cancelled successfully.!!";

            //string userid1 = (string)Session["userid"];

            MySqlCommand checkdate = new MySqlCommand("SELECT ( DATE(fromdate)<DATE(NOW())) as 'stat' FROM transport.booking_master WHERE id=" + CancellationId + ";",con);
            MySqlDataAdapter da = new MySqlDataAdapter(checkdate);
            DataSet dt = new DataSet();
            da.Fill(dt);
            if (dt.Tables[0].Rows.Count > 0)
            {
                if (dt.Tables[0].Rows[0]["stat"].ToString().Equals("1"))
                {
                    return "Sorry! You can not cancel this booking because it is already passed.";
                }
            }


            MySqlCommand cmd1 = new MySqlCommand("select count(*) from transport.shairingmaster_master where bookingid='" + CancellationId + "' and status='Booked'", con);
            MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
            DataSet dt1 = new DataSet();
            da1.Fill(dt1);

            if (Convert.ToInt32(dt1.Tables[0].Rows[0][0].ToString()) > 1)
            {
                MySqlCommand cmd11_bak2 = new MySqlCommand("update transport.shairingmaster_master set status='Cancel',userid='" + userId + "',cancellationdate=now(),cancellationip='" + HttpContext.Current.Request.UserHostAddress.ToString() + "' where id='" + bookingId + "'", con);
                MySqlDataAdapter da11_bak2 = new MySqlDataAdapter(cmd11_bak2);
                DataTable dt11_bak2 = new DataTable();
                da11_bak2.Fill(dt11_bak2);

                MySqlCommand cmd11_bak1 = new MySqlCommand("update transport.booking_master set availseat=availseat-1 where id='" + CancellationId + "'", con);
                MySqlDataAdapter da11_bak1 = new MySqlDataAdapter(cmd11_bak1);
                DataTable dt11_bak1 = new DataTable();
                da11_bak1.Fill(dt11_bak1);


            }
            else
            {
                MySqlCommand cmd11_bak1 = new MySqlCommand("update transport.booking_master set status='Cancel', status1='Cancel',userid='" + userId + "',status1_date=now() where id='" + CancellationId + "'", con);
                MySqlDataAdapter da11_bak1 = new MySqlDataAdapter(cmd11_bak1);
                DataTable dt11_bak1 = new DataTable();
                da11_bak1.Fill(dt11_bak1);

                MySqlCommand cmd11_bak2 = new MySqlCommand("update transport.shairingmaster_master set status='Cancel',userid='" + userId + "',cancellationdate=now(),cancellationip='" + HttpContext.Current.Request.UserHostAddress.ToString() + "' where id='" + bookingId + "'", con);
                MySqlDataAdapter da11_bak2 = new MySqlDataAdapter(cmd11_bak2);
                DataTable dt11_bak2 = new DataTable();
                da11_bak2.Fill(dt11_bak2);

                // RadGrid2.Rebind();
            }
            return Status;
        }
      
        public static string carstatus(string carno, DateTime fromDate, DateTime ToTime)
        {
            string status;



            MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["HostelR"].ConnectionString);
            MySqlCommand cmd1 = new MySqlCommand("select Distinct status,(bookingseat-availseat) as total from transport.booking_master ng where carno='" + carno + "' and (('" + fromDate.ToString("yyyy-MM-dd HH:mm:ss") + "' between ng.fromdate and ng.todate) or ('" + ToTime.ToString("yyyy-MM-dd HH:mm:ss") + "' between ng.fromdate and ng.todate) or ('" + fromDate.ToString("yyyy-MM-dd HH:mm:ss") + "' <= ng.fromdate and '" + ToTime.ToString("yyyy-MM-dd HH:mm:ss") + "' >= ng.todate)) and status='Booked' or status='Running' or status='Waiting'", con);
            MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
            DataSet dt1 = new DataSet();
            da1.Fill(dt1);

            if (dt1.Tables[0].Rows.Count > 0)
            {
                if (dt1.Tables[0].Rows[0][0].ToString().Equals("Booked") || dt1.Tables[0].Rows[0][0].ToString().Equals("Waiting"))
                {
                    if (Convert.ToInt32(dt1.Tables[0].Rows[0][1].ToString()) > 0)
                    {
                        status = "Available Seat In Shairing - " + dt1.Tables[0].Rows[0][1].ToString();
                    }
                    else
                    {
                        status = "Booked";
                    }
                }
                else
                {
                    status = "Vacant";
                }
            }
            else
            {
                status = "Vacant";
            }
            return status;
        }
        public static DataSet exequery(string query)
        {
            MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["HostelR"].ConnectionString);
            MySqlCommand cmd1 = new MySqlCommand(query, con);
            MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
            DataSet dt1 = new DataSet();
            da1.Fill(dt1);
            return dt1;
        }

        #endregion
        public static List<Nodes> GetAllModules(string subjectCode)
        {
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT Parent_Id,Node_Name,Child_Id,SubjectCode,NodeType,ContactMinutes FROM `subject_hierarchy` where SubjectCode='" + subjectCode + "' AND NodeType='Module' ORDER BY Node_Name;", "Attendance");

            List<Nodes> nodes = new List<Nodes>();

            Nodes NoModule = new Nodes();
            NoModule.SubjectCode = subjectCode;
            NoModule.ParentId = "Guest / Placement Lecture";
            NoModule.Minutes = 0;
            NoModule.NodeName = "Guest / Placement Lecture";
            NoModule.ChildId = "";
            NoModule.NodeType = "Module";

            nodes.Add(NoModule);

            foreach (DataRow dr in dt.Rows)
            {
                nodes.Add(new Nodes(dr));
            }
            return nodes;
        }

        public static int GetTotalContactMinutes(string subjectCode)
        {
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT Parent_Id,Node_Name,Child_Id,SubjectCode,NodeType,ContactMinutes FROM `subject_hierarchy` where SubjectCode='" + subjectCode + "' AND NodeType='Module' ORDER BY Node_Name;", "Attendance");

            int totalMinutes = 0;

            foreach (DataRow dr in dt.Rows)
            {
                List<Nodes> contactNodes = GetAllTopics(subjectCode, dr["Parent_Id"].ToString());
                foreach (Nodes node in contactNodes)
                {
                    totalMinutes += node.Minutes;
                }
            }
            return totalMinutes;
        }


        public static List<Nodes> GetAllTopics(string subjectCode, string childId)
        {

            List<Topics> nodes = GetTopics(subjectCode, childId);

            List<Nodes> topics = new List<Nodes>();

            Nodes NoModule = new Nodes();
            NoModule.SubjectCode = subjectCode;
            NoModule.ParentId = "Guest / Placement Lecture";
            NoModule.Minutes = 0;
            NoModule.NodeName = "Guest / Placement Lecture";
            NoModule.ChildId = "";
            NoModule.NodeType = "Topic";

            topics.Add(NoModule);

            foreach (Topics node in nodes)
            {
                if (node.InnerNodes.Count <= 0)
                {
                    topics.Add(node.Node);
                }
                else
                {
                    foreach (Topics innerNode in node.InnerNodes)
                    {

                        List<Nodes> AllNodes = new List<Nodes>();

                        GenerateCustomNodeInner(innerNode, ref AllNodes);

                        foreach (Nodes customNode in AllNodes)
                        {
                            topics.Add(customNode);
                        }
                    }
                }
            }

            return topics;
        }

        public static void GenerateCustomNodeInner(Topics topic, ref List<Nodes> AllNodes)
        {
            if (topic.InnerNodes.Count <= 0)
            {
                Nodes customNodes = new Nodes();
                customNodes.Minutes = topic.Node.Minutes;
                customNodes.NodeName = topic.Node.NodeName;
                customNodes.ParentId = topic.Node.ParentId;
                customNodes.ChildId = topic.Node.ChildId;
                customNodes.SubjectCode = topic.Node.SubjectCode;
                customNodes.NodeType = topic.Node.NodeType;
                AllNodes.Add(customNodes);
            }
            else
            {
                foreach (Topics innerNode in topic.InnerNodes)
                {
                    GenerateCustomNodeInner(innerNode, ref AllNodes);
                }
            }
        }


        public static List<Topics> GetTopics(string subjectCode, string childId)
        {
            List<Topics> nodes = new List<Topics>();
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT Parent_Id,Node_Name,Child_Id,SubjectCode,NodeType,ContactMinutes FROM `subject_hierarchy` where SubjectCode='" + subjectCode + "' AND NodeType='Topic' and Child_Id='" + childId + "' ORDER BY Parent_Id;", "Attendance");

            foreach (DataRow dr in dt.Rows)
            {
                Topics topic = new Topics();
                topic.Node = new Nodes(dr);
                topic.InnerNodes = GetTopics(subjectCode, topic.Node.ParentId);
                nodes.Add(topic);
            }
            return nodes;
        }
        public static List<LeaveEmployee> GetLeaveAuth(string EmpCode, string SelDate)
        {
            List<LeaveEmployee> leaveEmployees = new List<LeaveEmployee>();
            //EmpCode = "GLA108236";
            //SelDate = "2023-11-01";
            string limit = "10";
            string[] aa = SelDate.Split('-');

            List<object> lst = new List<object>();
            string q = "SELECT DISTINCT A.employeecode,B.first_name,B.deisgnation,B.santioneddeptt,C.attendance_employee_code,'InTime' as 'InTime','OutTime' as 'OutTime','Status' as 'status' from salary_management.leave_authority A,salary_management.emp_master B,salary_management.salary_attendance_mapping C WHERE A.employeecode=B.employee_code AND B.employee_code=C.employee_code and B.`status`='Active' and  (A.Appby='" + EmpCode + "' or recby='" + EmpCode + "') order by B.first_name  ";
            DataTable dt = ExecuteMe.Select(q, Connection.Salary.ToString());

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string attendance = string.Empty;


                    using (SqlConnection sc = ExecuteMe.SQLConnectionString("EmployeeAttendance"))
                    using (SqlCommand cmd = new SqlCommand("Select StatusCode,FORMAT(CAST(InTime AS DATETIME),'hh:mm tt') as 'my',FORMAT(CAST(OutTime AS DATETIME),'hh:mm tt'),CONVERT(CHAR(5), DATEADD(MINUTE , 1, CAST(CONVERT(varchar(23),OutTime,120) AS DATETIME)-CAST(CONVERT(varchar(23),InTime,120)AS DATETIME)),8) AS TimeDiff,LateInStatus=(CASE WHEN LateBy >" + limit + " THEN CAST(LateBy as CHAR) ELSE NULL END),EarlyOutStatus=(CASE WHEN EarlyBy >" + limit + " THEN CAST(EarlyBy as CHAR) ELSE NULL END),OutDeviceId from AttendanceLogs where EmployeeId='" + dt.Rows[i]["attendance_employee_code"].ToString() + "' And AttendanceDate='" + aa[0] + "-" + aa[1] + "-" + aa[2] + "'", sc))
                    {
                        SqlDataAdapter sdatt = new SqlDataAdapter(cmd);
                        DataTable dt1 = new DataTable();
                        sdatt.Fill(dt1);

                        string cmop = SelDate;
                        string status = string.Empty;
                        if (dt1.Rows.Count > 0)
                        {
                            if (dt1.Rows[0]["LateInStatus"].ToString().Length > 0)
                            {
                                int hrs = Convert.ToInt32(dt1.Rows[0]["LateInStatus"].ToString()) / 60;
                                int over = Convert.ToInt32(dt1.Rows[0]["LateInStatus"].ToString());
                                dt1.Rows[0]["LateInStatus"] = "Late In : " + (hrs).ToString().PadLeft(2, '0') + " Hours & " + (over - (hrs * 60)).ToString().PadLeft(2, '0') + " Min.";
                            }
                            if (dt1.Rows[0]["EarlyOutStatus"].ToString().Length > 0)
                            {
                                int hrs = Convert.ToInt32(dt1.Rows[0]["EarlyOutStatus"].ToString()) / 60;
                                int over = Convert.ToInt32(dt1.Rows[0]["EarlyOutStatus"].ToString());
                                //dt1.Rows[0]["EarlyOutStatus"] = (hrs).ToString().PadLeft(2, '0') + ":" + (over - (hrs * 60)).ToString().PadLeft(2, '0');
                                dt1.Rows[0]["EarlyOutStatus"] = "Early Out : " + (hrs).ToString().PadLeft(2, '0') + " Hours & " + (over - (hrs * 60)).ToString().PadLeft(2, '0') + " Min.";
                            }

                            DataTable dtinside = ExecuteMe.Select("Select AttendanceType,IF((`Status` is NULL and StartFrom<='" + cmop + "') or (`Status` is not NULL and (StartFrom<='" + cmop + "' And '" + cmop + "'<=`Status` )),'N','Y') 'Stat',MapType from AttendanceDefaultPresent where Employee_Code='" + dt.Rows[i]["employeecode"].ToString() + "' And IF((`Status` is NULL and StartFrom<='" + cmop + "') or (`Status` is not NULL and (StartFrom<='" + cmop + "' And '" + cmop + "'<=`Status` )),true,false)", Connection.Salary.ToString());

                            if (dtinside.Rows.Count > 0)
                            {
                                if (dtinside.Rows[0]["stat"].ToString() == "N")
                                {
                                    if (dtinside.Rows[0][0].ToString() == "Present")
                                    {
                                        if (dt1.Rows[0]["StatusCode"].ToString() == "A")
                                        {
                                            string TagCode = dtinside.Rows[0]["MapType"].ToString();
                                            status = GetDefaultPresentStatus(TagCode);
                                        }
                                        else
                                        {
                                            if (dt1.Rows[0]["my"].ToString().Trim() == "12:00 AM")
                                            {
                                                dt1.Rows[0]["my"] = "";
                                            }
                                            if (dt1.Rows[0][2].ToString().Trim() == "12:00 AM")
                                            {
                                                dt1.Rows[0][2] = "";
                                            }
                                            if (dt1.Rows[0][3].ToString().Trim() == "00:01")
                                            {
                                                dt1.Rows[0][3] = "";
                                            }
                                            if (dt1.Rows[0][1].ToString().Trim() == "12:00 AM")
                                            {
                                                dt1.Rows[0][4] = "";
                                            }
                                            if (dt1.Rows[0][2].ToString().Trim() == "")
                                            {
                                                dt1.Rows[0][5] = "";
                                            }
                                            if (dt1.Rows[0]["OutDeviceId"].ToString() == "SE")
                                            {
                                                if (Convert.ToDateTime(new DateTime(Convert.ToInt32(aa[0]), Convert.ToInt32(aa[1]), Convert.ToInt32(aa[2]))) == DateTime.Now.Date)
                                                {
                                                    dt1.Rows[0][2] = "Wait";
                                                }
                                                else
                                                {
                                                    dt1.Rows[0][2] = "";
                                                }
                                                dt1.Rows[0][3] = "";
                                                dt1.Rows[0][5] = "";
                                            }
                                            {
                                                status = dt1.Rows[0][0].ToString() + "#" + dt1.Rows[0][1].ToString() + "#" + dt1.Rows[0][2].ToString() + "#" + dt1.Rows[0][3].ToString() + "#" + dt1.Rows[0][4].ToString() + "#" + dt1.Rows[0][5].ToString();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (dt1.Rows[0]["StatusCode"].ToString() == "A")
                                        {
                                            status = "A#####";
                                        }
                                        else
                                        {
                                            if (dt1.Rows[0]["my"].ToString().Trim() == "12:00 AM")
                                            {
                                                dt1.Rows[0]["my"] = "";
                                            }
                                            if (dt1.Rows[0][2].ToString().Trim() == "12:00 AM")
                                            {
                                                dt1.Rows[0][2] = "";
                                            }
                                            if (dt1.Rows[0][3].ToString().Trim() == "00:01")
                                            {
                                                dt1.Rows[0][3] = "";
                                            }
                                            if (dt1.Rows[0][1].ToString().Trim() == "12:00 AM")
                                            {
                                                dt1.Rows[0][4] = "";
                                            }
                                            if (dt1.Rows[0][2].ToString().Trim() == "")
                                            {
                                                dt1.Rows[0][5] = "";
                                            }
                                            if (dt1.Rows[0]["OutDeviceId"].ToString() == "SE")
                                            {
                                                if (Convert.ToDateTime(new DateTime(Convert.ToInt32(aa[0]), Convert.ToInt32(aa[1]), Convert.ToInt32(aa[2]))) == DateTime.Now.Date)
                                                {
                                                    dt1.Rows[0][2] = "Wait";
                                                }
                                                else
                                                {
                                                    dt1.Rows[0][2] = "";
                                                }
                                                dt1.Rows[0][3] = "";
                                                dt1.Rows[0][5] = "";
                                            }
                                            {
                                                status = dt1.Rows[0][0].ToString() + "#" + dt1.Rows[0][1].ToString() + "#" + dt1.Rows[0][2].ToString() + "#" + dt1.Rows[0][3].ToString() + "#" + dt1.Rows[0][4].ToString() + "#" + dt1.Rows[0][5].ToString();
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (Convert.ToDateTime(new DateTime(Convert.ToInt32(aa[0]), Convert.ToInt32(aa[1]), Convert.ToInt32(aa[2]))) <= DateTime.Now.Date)
                                    {
                                        status = "N/A#N/A#N/A#N/A#N/A#N/A";
                                    }
                                    else
                                    {
                                        status = "#####";
                                    }
                                }
                            }
                            else
                            {
                                if (dt1.Rows[0]["my"].ToString().Trim() == "12:00 AM")
                                {
                                    dt1.Rows[0]["my"] = "";
                                }
                                if (dt1.Rows[0][2].ToString().Trim() == "12:00 AM")
                                {
                                    dt1.Rows[0][2] = "";
                                }
                                if (dt1.Rows[0][3].ToString().Trim() == "00:01")
                                {
                                    dt1.Rows[0][3] = "";
                                }
                                if (dt1.Rows[0][1].ToString().Trim() == "12:00 AM")
                                {
                                    dt1.Rows[0][4] = "";
                                }
                                if (dt1.Rows[0][2].ToString().Trim() == "")
                                {
                                    dt1.Rows[0][5] = "";
                                }
                                if (dt1.Rows[0]["OutDeviceId"].ToString() == "SE")
                                {
                                    var k = new DateTime(Convert.ToInt32(aa[0]), Convert.ToInt32(aa[1]), Convert.ToInt32(aa[2]));
                                    if (Convert.ToDateTime(new DateTime(Convert.ToInt32(aa[0]), Convert.ToInt32(aa[1]), Convert.ToInt32(aa[2]))) == DateTime.Now.Date)
                                    {
                                        dt1.Rows[0][2] = "Wait";
                                    }
                                    else
                                    {
                                        dt1.Rows[0][2] = "";
                                    }
                                    dt1.Rows[0][3] = "";
                                    dt1.Rows[0][5] = "";
                                }
                                {
                                    status = dt1.Rows[0][0].ToString() + "#" + dt1.Rows[0][1].ToString() + "#" + dt1.Rows[0][2].ToString() + "#" + dt1.Rows[0][3].ToString() + "#" + dt1.Rows[0][4].ToString() + "#" + dt1.Rows[0][5].ToString();
                                }
                            }
                        }
                        else
                        {
                            DataTable dtinside = ExecuteMe.Select("Select AttendanceType,IF((`Status` is NULL and StartFrom<='" + cmop + "') or (`Status` is not NULL and (StartFrom<='" + cmop + "' And '" + cmop + "'<=`Status` )),'N','Y') 'Stat',MapType  from AttendanceDefaultPresent where Employee_Code='" + dt.Rows[i]["employeecode"].ToString() + "' And ('" + aa[0] + "-" + aa[1] + "-" + aa[2] + "' <= DATE(NOW())) And IF((`Status` is NULL and StartFrom<='" + cmop + "') or (`Status` is not NULL and (StartFrom<='" + cmop + "' And '" + cmop + "'<=`Status` )),true,false)", Connection.Salary.ToString());

                            if (dtinside.Rows.Count > 0)
                            {
                                if (dtinside.Rows[0]["stat"].ToString() == "N")
                                {
                                    if (dtinside.Rows[0][0].ToString() == "Present")
                                    {
                                        string TagCode = dtinside.Rows[0]["MapType"].ToString();
                                        status = GetDefaultPresentStatus(TagCode);
                                    }
                                    else
                                    {
                                        status = "A#####";
                                    }
                                }
                                else
                                {
                                    if (Convert.ToDateTime(new DateTime(Convert.ToInt32(aa[0]), Convert.ToInt32(aa[1]), Convert.ToInt32(aa[2]))) <= DateTime.Now.Date)
                                    {
                                        status = "N/A#N/A#N/A#N/A#N/A#N/A";
                                    }
                                    else
                                    {
                                        status = "#####";
                                    }
                                }
                            }
                            else
                            {
                                if (Convert.ToDateTime(new DateTime(Convert.ToInt32(aa[0]), Convert.ToInt32(aa[1]), Convert.ToInt32(aa[2]))) <= DateTime.Now.Date)
                                {
                                    status = "N/A#N/A#N/A#N/A#N/A#N/A";
                                }
                                else
                                {
                                    status = "#####";
                                }
                            }
                        }

                        if (status.ToString().Split('#')[0] == "A")
                        {
                            if (IsWorkFromHome(dt.Rows[i][1].ToString(), cmop))
                            {
                                status = GetDefaultPresentStatus("WFH");
                            }
                        }

                        string[] m = load_report_otherFor("All#All#All#All", SelDate, dt, dt.Rows[i]["employeecode"].ToString(), status);

                        leaveEmployees.Add(new LeaveEmployee
                        {
                            Name = Export.ToTitle(dt.Rows[i]["first_name"].ToString()),
                            EmpCode = dt.Rows[i]["employeecode"].ToString(),
                            Status = status,
                            InTime = m[2],
                            OutTime = m[3],
                            LateIn = m[5],
                            EarlyOut = m[6],
                            Duration = m[4],
                            PresentStatus = m[1],
                            LiEoStatus = m[7],
                            Department = Export.ToTitle(dt.Rows[i]["santioneddeptt"].ToString()),
                            Designation = Export.ToTitle(dt.Rows[i]["deisgnation"].ToString()),

                        });


                    }
                }
            }
            return leaveEmployees;
        }
        public static string[] load_report_otherFor(string selection, string heads, DataTable dtl, string empid, string status)
        {
            string[] myatt = null;
            if (dtl.Rows.Count > 0)
            {
                myatt = new string[8];
                for (int k = 0; k < myatt.Length; k++)
                    myatt[k] = "NO";

                string[] splt_selection = selection.Split('#');
                string[] splt_Head = heads.Split('-');

                string[] mnth = heads.Split('-');
                int no = Convert.ToInt32(mnth[1]);

                for (int i = 0; i < 1; i++)
                {
                    int lt = 0;
                    int ear = 0;
                    int cnntt = 0;
                    //string[] stats = { "Status", "In", "Out", "Duration", "LateIn", "EarlyOut" };
                    for (int c = 0; c < 1; c++)
                    {
                        string[] slt = status.Split('#');
                        myatt[cnntt] = splt_Head[2];
                        cnntt++;
                        string prob = "NO";
                        bool PR = false;
                        for (int R = 0; R < 6; R++)
                        {
                            if (slt[0] == "P")
                            {
                                if (R == 2 && slt[R] == "")
                                {
                                    //prob = slt[R];
                                    prob = "MP";
                                    DataTable MPTab = ExecuteMe.Select("Select * from salary_management.employeepunchrelaxation where Employee_Code='" + empid.Trim().ToUpper() + "' And ForDate='" + heads + "'", Connection.Salary.ToString());
                                    if (MPTab.Rows.Count > 0)
                                    {
                                        PR = true;
                                    }
                                }
                                if (R == 4 && slt[R] != "")
                                {
                                    prob = "LI";
                                }
                                if (R == 5 && slt[R] != "")
                                {
                                    prob = "EO";
                                }
                            }
                            {
                                myatt[cnntt] = slt[R];
                                if (myatt[cnntt] == "")
                                {
                                    if (R == 2 && prob == "MP")
                                    {
                                        if (PR)
                                        {
                                            myatt[cnntt] = "PR";
                                        }
                                        else
                                        {
                                            myatt[cnntt] = "MP";
                                        }
                                    }
                                    else
                                    {
                                        myatt[cnntt] = "NO";
                                    }
                                }
                                cnntt++;
                            }
                        }
                        if (prob != "MP")
                        {
                            myatt[cnntt] = prob;
                        }
                        else
                        {
                            if (prob == "MP" && PR)
                            {
                                myatt[cnntt] = "PR";
                            }
                            else
                            {
                                myatt[cnntt] = "NO";
                            }
                        }
                        cnntt++;
                    }
                }
            }
            else
            {
                myatt = new string[8];
                for (int k = 0; k < 8; k++)
                    myatt[k] = "NO";
            }
            return myatt;
        }


        #region for gate Pass
        public static object GetVisitDetails(string EmpCode, searchemployeeV se)
        {
            DataTable dt = getdetailsbybarcode_service_sql(se.barcode, se.mobileno);

            List<visitor> listreg = new List<visitor>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listreg.Add(new visitor
                {
                    id = dt.Rows[i]["id"].ToString(),
                    mobileno = dt.Rows[i]["mobile"].ToString(),
                    name = Export.ToTitle(dt.Rows[i]["Name"].ToString()),
                    vechileno = dt.Rows[i]["VechileNo"].ToString(),
                    noofperson = dt.Rows[i]["NoOfPerson"].ToString(),
                    district = Export.ToTitle(dt.Rows[i]["district"].ToString()),
                    lunchfacility = dt.Rows[i]["Lunch"].ToString(),
                    imagedata = dt.Rows[i]["Imageurl"].ToString(),
                    purpose = dt.Rows[i]["purpose"].ToString(),

                    sunivroll = dt.Rows[i]["sunivroll"].ToString(),
                    sname = Export.ToTitle(dt.Rows[i]["sname"].ToString()),
                    scourse = Export.ToTitle(dt.Rows[i]["scourse"].ToString()),
                    smobile = dt.Rows[i]["smobile"].ToString(),
                    hostel = Export.ToTitle(Export.ToTitle(dt.Rows[i]["hostel"].ToString())),
                    status = dt.Rows[i]["status"].ToString(),
                    intime = dt.Rows[i]["InTime"].ToString(),
                    outtime = dt.Rows[i]["OutTime"].ToString(),
                    aadharno = dt.Rows[i]["Identity"].ToString(),
                    residentialaddress = dt.Rows[i]["Address"].ToString()
                });
            }

            //var jsonResult = Json(new { listreg = listreg }, JsonRequestBehavior.AllowGet);
            //jsonResult.MaxJsonLength = int.MaxValue;
            return listreg;
            return "";
        }

        public static object GetDropNumber(string mobile)
        {
            List<string> lst = new List<string>();
            if (string.IsNullOrEmpty(mobile)) return lst;
            string query = string.Empty;
            if (mobile.Any(char.IsDigit))
            {
                query = "SELECT CONCAT(`Name`,'#',ContactNo1) as 'name' FROM visitor WHERE  `ContactNo1` like '" + mobile + "%' limit 50";
            }
            else
            {
                query = "SELECT CONCAT(`Name`,'#',ContactNo1) as 'name' FROM visitor WHERE  `Name` like '" + mobile + "%' limit 50";
            }
            if (string.IsNullOrEmpty(query)) return lst;
            else
            {
                DataTable d = MyConnections.Select(query, Connection.HostelR.ToString());

                for (int i = 0; i < d.Rows.Count; i++)
                {
                    lst.Add(d.Rows[i]["name"].ToString());
                }

            }
            return lst;
        }


        public static DataTable getdetailsbybarcode_service_sql(string barcode, string MobileNo)
        {
            //Change from here "undefined"
            string query = "";
            if (MobileNo != "")
            {


                if (MobileNo.Any(char.IsDigit))
                {
                    query = "SELECT `Name`,VechileNo,Identity,NoOfPerson,CONCAT(district,'-',state) as district,Lunch,Address,REPLACE(Imageurl,'~/Captures/','') as Imageurl,Purpose,ContactNo1 as mobile,id,sunivroll,sname,scourse,smobile,hostel,status,DATE_FORMAT(InTime,'%d %b %y %r') as InTime, DATE_FORMAT(OutTime,'%d %b %y %r') as OutTime FROM `visitor` WHERE ContactNo1='" + MobileNo + "' ORDER BY id DESC;";
                }
                else
                {
                    query = "SELECT `Name`,VechileNo,Identity,NoOfPerson,CONCAT(district,'-',state) as district,Lunch,Address,REPLACE(Imageurl,'~/Captures/','') as Imageurl,Purpose,ContactNo1 as mobile,id,sunivroll,sname,scourse,smobile,hostel,status,DATE_FORMAT(InTime,'%d %b %y %r') as InTime, DATE_FORMAT(OutTime,'%d %b %y %r') as OutTime FROM `visitor` WHERE ContactNo1='" + MobileNo + "'  ORDER BY id DESC;";
                }


            }
            else
            {
                query = "SELECT `Name`,VechileNo,Identity,NoOfPerson,CONCAT(district,'-',state) as district,Lunch,Address,REPLACE(Imageurl,'~/Captures/','') as Imageurl,Purpose,ContactNo1 as mobile,id,sunivroll,sname,scourse,smobile,hostel,status,DATE_FORMAT(InTime,'%d %b %y %r') as InTime, DATE_FORMAT(OutTime,'%d %b %y %r') as OutTime FROM `visitor` WHERE IF('" + barcode + "'='undefined' or '" + barcode + "'='null' or '" + barcode + "'='',TRUE,id='" + barcode.ToUpper().Replace("GLA", "").Trim() + "') and status IN ('Request','Pending') ORDER BY id DESC;";
            }

            DataTable dt = MyConnections.Select(query, "HostelR");
            return dt;
        }

        public static object GetOther()
        {
            List<string> PurposeDetails = Purpose();
            List<string> MeetWithPerson = MeetWith();
            return new { PurposeDetails, MeetWithPerson };
        }

        public static List<string> Purpose()
        {
            string query = "SELECT MeetingType  as empcode1 FROM `visitormeetingtype`; ";
            DataTable dt = MyConnections.Select(query, "HostelR");
            List<string> list = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(dr[0].ToString());
            }
            return list;
        }
        public static List<string> MeetWith()
        {
            List<string> lst = new List<string>();

            lst.Add("Employee Name");
            lst.Add("Employee Code");
            lst.Add("Employee Mobile");
            lst.Add("Student Name");
            lst.Add("Student Univroll");
            //lst.Add("Student Library Code");
            return lst;
        }

        public static List<string> DropDownService(string name, string meettingwith)
        {
            List<string> lst = new List<string>();
            switch (meettingwith)
            {
                case "Employee Name":
                    string s = "SELECT CONCAT(first_name,'#',santioneddeptt,'#',deisgnation,'#',contactno,'#',employee_code) as 'name' FROM salary_management.emp_master WHERE first_name like '" + name + "%' and `status`='Active'";
                    DataTable dt = MyConnections.Select(s, Connection.Attendance.ToString());
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lst.Add(dt.Rows[i]["name"].ToString());
                    }
                    return lst;

                    break;
                case "Employee Code":
                    s = "SELECT CONCAT(first_name,'#',santioneddeptt,'#',deisgnation,'#',contactno,'#',employee_code) as 'name' FROM salary_management.emp_master WHERE   employee_code like '" + name + "%' and `status`='Active'";
                    dt = MyConnections.Select(s, Connection.Attendance.ToString());
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lst.Add(dt.Rows[i]["name"].ToString());
                    }
                    break;
                case "Employee Mobile":
                    s = "SELECT CONCAT(first_name,'#',santioneddeptt,'#',deisgnation,'#',contactno,'#',employee_code) as 'name' FROM salary_management.emp_master WHERE   contactno like '" + name + "%' and `status`='Active'";
                    dt = MyConnections.Select(s, Connection.Attendance.ToString());
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lst.Add(dt.Rows[i]["name"].ToString());
                    }
                    break;
                case "Student Name":
                    s = "SELECT CONCAT(IFNULL(MRollNo,'Not Found'),'#',B.Student_FName,'#',C.Tag,'#',A.Semester,'#',B.Corr_Mob_Student,'#Resident : ',IFNULL(E.Hostel_Name,'Day Scholar')) as 'name'   FROM gla_student_management.student_semester A,gla_student_management.course C,gla_student_management.student_semester D, gla_student_management.student_master B LEFT JOIN gla_student_management.student_hostel E ON B.Student_ID=E.Student_ID WHERE A.Student_ID=B.Student_ID  AND C.`Code`=A.Course_Code and B.Student_FName LIKE '" + name + "%' LIMIT 50";
                    dt = MyConnections.Select(s, Connection.Attendance.ToString());
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lst.Add(dt.Rows[i]["name"].ToString());
                    }
                    break;
                case "Student Univroll":
                    s = "SELECT CONCAT(IFNULL(MRollNo,'Not Found'),'#',B.Student_FName,'#',C.Tag,'#',A.Semester,'#',B.Corr_Mob_Student,'#Resident : ',IFNULL(E.Hostel_Name,'Day Scholar')) as 'name'   FROM gla_student_management.student_semester A,gla_student_management.course C, gla_student_management.student_master B LEFT JOIN gla_student_management.student_hostel E ON B.Student_ID=E.Student_ID WHERE   A.Student_ID=B.Student_ID  AND C.`Code`=A.Course_Code and A.MRollNo LIKE '" + name + "%' LIMIT 50";
                    dt = MyConnections.Select(s, Connection.Attendance.ToString());
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lst.Add(dt.Rows[i]["name"].ToString());
                    }
                    break;
                case "Student Library Code":
                    s = "SELECT CONCAT(IFNULL(MRollNo,'Not Found'),'#',B.Student_FName,'#',C.Tag,'#',A.Semester,'#',B.Corr_Mob_Student,'#Resident : ',IFNULL(E.Hostel_Name,'Day Scholar')) as 'name'   FROM gla_student_management.student_semester A,gla_student_management.course C, gla_student_management.student_master B LEFT JOIN gla_student_management.student_hostel E ON B.Student_ID=E.Student_ID WHERE A.Student_ID=B.Student_ID  AND C.`Code`=A.Course_Code and A.Lib_Code LIKE '" + name + "%' LIMIT 50";
                    dt = MyConnections.Select(s, Connection.Attendance.ToString());
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lst.Add(dt.Rows[i]["name"].ToString());
                    }
                    break;
                default:
                    return lst;


            }


            return lst;
        }

        public static List<string> getDistrict(string name)
        {
            //Change from here "undefined"
            string query = "SELECT DISTINCT CONCAT(District,'-',State) as 'dist' FROM `visitordistrict` where District LIKE '" + name + "%' ";
            DataTable dt = MyConnections.Select(query, "HostelR");
            List<string> district = new List<string>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                district.Add(dt.Rows[i]["dist"].ToString());
            }
            return district;
        }
        public static List<string> getCountry(string name)
        {
            //Change from here "undefined"
            string query = "SELECT DISTINCT country FROM visitor_country where country LIKE '" + name + "%' ";
            DataTable dt = MyConnections.Select(query, "HostelR");
            List<string> district = new List<string>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                district.Add(dt.Rows[i]["country"].ToString());
            }
            return district;
        }


        public static async Task<object> SaveVisitoeDetails(visitor customer)
        {
            string imagenametxt = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + HttpContext.Current.Request.UserHostAddress.Replace('.', '_').ToString().Replace(':', '_') + ".png";
            DataTable dt = addvisitor_service(customer.name, customer.mobileno, customer.vechileno, customer.noofperson, customer.district, customer.lunchfacility, customer.residentialaddress, customer.purpose, customer.meetingwith, customer.referenceperson, imagenametxt, customer.userid, customer.username, customer.gate, customer.temperature, customer.visitingdate, customer.visittype, customer.country, customer.aadharno);
            if (dt.Rows[0][0].ToString().Contains("Successfully") && !string.IsNullOrWhiteSpace(customer.imagedata))
            {
                // System.Net.WebClient webClient = new WebClient();
                // webClient.UploadData("http://hostel.glauniversity.in/Captures/","POST", imageBytes);
                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, "http://hostel.glauniversity.in:83/UploadImage");
                var content = new StringContent("{\"ImageName\":\"" + imagenametxt + "\",\"ImageData\":\"" + customer.imagedata + "\"}", Encoding.UTF8, "application/json");
                request.Content = content;
                try
                {
                    var response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                    Console.WriteLine(await response.Content.ReadAsStringAsync());
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"Request failed: {ex.Message}");
                }
            }
            List<object> listreg = new List<object>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listreg.Add(new
                {
                    result = dt.Rows[i]["result"].ToString(),
                    result1 = dt.Rows[i]["result1"].ToString()
                });
            }
            return listreg;
        }
        public static DataTable addvisitor_service(string name, string mobileno, string vechileno, string noofperson, string district, string lunchfacility, string residentialaddress, string purpose, string meetingwith, string referenceperson, string imagedata, string userid, string username, string gate, string temperature, string visitdate, string visittype, string country, string aadharno)
        {
            string query = "", query1 = "", query2 = "", finalquery = "", imageurl1 = "", sunivroll = "", sname = "", scourse = "", syear = "", smobile = "", hostel = "", alert = "0";

            if (country.ToString().Contains("undefine") || country.ToString() == "")
            {
                country = "NA";
            }
            if (visitdate == "")
            {
                visitdate = "2025-01-01";
            }

            //Check Alumni Detatils and In / Out Enrty
            if (purpose.ToString().Contains("Alumni"))
            {
                alert = alumni_in_out(aadharno, userid, vechileno, purpose, meetingwith + "#" + referenceperson, mobileno);
                if (alert.ToString().Equals("1"))
                {
                    query = "SELECT 'Sorry ! Selected Alumni University Roll No is not available in our repository, kindly try again.' as result,'1' as result1; ";
                }
            }


            DataTable dt = MyConnections.Select("select count(*),status from hostel_attendaance.visitor where ContactNo1='" + mobileno + "' and DATE(InTime)=DATE(now())", Connection.HostelR.ToString());
            if (Convert.ToInt32(dt.Rows[0][0].ToString()) > 0)
            {
                if (dt.Rows[0]["status"].ToString().Equals("Pending"))
                {
                    MyConnections.DeleteInsertUpdate("update hostel_attendaance.visitor set status='Request',AuthorizedBy='" + username + "',EntryGate='" + gate + "' where ContactNo1='" + mobileno + "' and DATE(InTime)=DATE(now());", Connection.HostelR.ToString());
                    query = "SELECT 'Visitor Detail Update Successfully.' as result,'0' as result1;";
                }
                else
                {

                    query = "SELECT 'Visitor Detail Already available in current date.' as result,'0' as result1; ";
                }
            }
            else
            {
                //Find student Or Employee
                if (meetingwith.ToString().Contains("Employee"))
                {
                    //RAMKRISHNA PARAMHANS0-COMPUTER SECTION1-SOFTWARE ENGINEER2-8449211352 3-GLA214049 4
                    sunivroll = referenceperson.Split('#')[4].ToString();
                    sname = referenceperson.Split('#')[0].ToString();
                    scourse = referenceperson.Split('#')[1].ToString();
                    syear = referenceperson.Split('#')[2].ToString();
                    smobile = referenceperson.Split('#')[3].ToString();
                    hostel = "NA";
                }
                else
                {
                    //174100107-NEELMANI KUMAR-BBA-V-7033542295-Resident : Wing - 5 (Non AC)( 65 )
                    sunivroll = referenceperson.Split('#')[0].ToString();
                    sname = referenceperson.Split('#')[1].ToString();
                    scourse = referenceperson.Split('#')[2].ToString();
                    syear = referenceperson.Split('#')[3].ToString();
                    smobile = referenceperson.Split('#')[4].ToString();
                    hostel = referenceperson.Split('#')[5].ToString();
                }
                lunchfacility = "No";
                if (!alert.ToString().Equals("1"))
                {
                    query1 = "AlumniCourseCode,Identity,name,address,contactno1,contactno2,vechileno,persontomeet";
                    query2 += "'" + alert + "','" + aadharno + "','" + name + "','" + residentialaddress.ToUpper().Trim() + "','" + mobileno.Trim() + "','" + mobileno.Trim() + "','" + vechileno.ToUpper() + "','" + meetingwith + "'";
                    query1 += ",purpose,imageurl,sunivroll,sname,scourse,syear,smobile,hostel";
                    query2 += ",'" + purpose + "','" + "~/Captures/" + imagedata + "','" + sunivroll + "','" + sname + "','" + scourse + "','" + syear + "','" + smobile + "','" + hostel + "'";
                    query1 += ",intime,inday,inmonth,inyear,district,state,status,lunch,AuthorizedBy,EntryGate,NoOfPerson,BodyTemp,LastForeign,ForeginVisit,Country";
                    query2 += ",now(),DAY(now()),MONTHNAME(now()),YEAR(now()),'" + district.Split('-')[0].ToString() + "','" + district.Split('-')[1].ToString() + "','Request','" + lunchfacility + "','" + userid.ToUpper() + "-" + username.ToUpper() + "','" + gate + "','" + noofperson + "','" + temperature + "','" + visitdate + "','" + visittype + "','" + country + "'";
                    finalquery = "insert into hostel_attendaance.visitor(" + query1 + ") VALUES(" + query2 + ");";
                    MyConnections.DeleteInsertUpdate(finalquery, Connection.HostelR.ToString());
                    query = "SELECT 'Visitor Detail Saved Successfully.' as result,'0' as result1; ";
                }
            }
            //Change from here "undefined"
            DataTable dt1 = MyConnections.Select(query, Connection.HostelR.ToString());
            return dt1;
        }
        public static string alumni_in_out(string univroll, string updatedby, string vehicleno, string purpose, string meetto, string Contactno)
        {
            string status = "0", query = "";


            //Check Alumni details in alumni master

            query = "SELECT COUNT(University_Roll_No),Course_Code,Year_Of_Passing,CONCAT(`Name`,' PO-',Year_Of_Passing) as name1 FROM alumni_management.`alumni_master` WHERE University_Roll_No='" + univroll + "';";

            DataTable dt = MyConnections.Select(query, Connection.Attendance.ToString());

            if (Convert.ToInt32(dt.Rows[0][0].ToString()) > 0)
            {
                // check entry of current date
                query = "SELECT COUNT(U_Roll_No) FROM alumni_management.`alumni_in_out` WHERE U_Roll_No='" + univroll + "' and DATE(In_UpdatedOn)=DATE(NOW());";
                DataTable dtinout = MyConnections.Select(query, Connection.Attendance.ToString());
                if (Convert.ToInt32(dtinout.Rows[0][0].ToString()) > 0)
                {
                    status = dt.Rows[0]["Course_Code"].ToString();
                }
                else
                {
                    //insert command
                    query = "INSERT into alumni_management.alumni_in_out(U_Roll_No,Name,Course,Branch,Passing_Year,Alumni_Master_Id,Address,Student_ID,Status,In_UpdatedBy,In_UpdatedOn,Reason,Vehicle_Number,Purpose,MeetWith,Contact_Number)  SELECT University_Roll_No,`Name`,Course,Branch,Year_Of_Passing,Id,Home_Address,Student_ID,'IN','" + updatedby + "',now(),'','" + vehicleno + "','" + purpose + "','" + meetto + "','" + Contactno + "' from alumni_management.alumni_master where University_Roll_No='" + univroll + "'";
                    MyConnections.DeleteInsertUpdate(query, Connection.Attendance.ToString());
                    status = dt.Rows[0]["Course_Code"].ToString();
                    //Send Message From Here
                    exequery("Select visitor_alumni_message('" + univroll + "','" + dt.Rows[0]["name1"].ToString() + "','" + Contactno + "','" + dt.Rows[0]["Course_Code"].ToString() + "');");
                    MyConnections.Select(query, Connection.Attendance.ToString());

                    //Send Hod Message
                    //CALL gla_student_management.GetStudentHierarchy('Course Role','1500','HOD','PO');
                    // DataSet dthod = hs.exemaindataset("CALL gla_student_management.GetStudentHierarchy('Course Role','" + dt.Rows[0]["Course_Code"].ToString() + "','HOD','PO');", "@1@");
                    MySqlCommand mc = new MySqlCommand("gla_student_management.GetStudentHierarchy", ExecuteMe.MyConnectionString("Attendance"));
                    mc.CommandTimeout = 120000;
                    mc.CommandType = CommandType.StoredProcedure;
                    mc.Parameters.AddWithValue("MyType", "Course Role");
                    mc.Parameters.AddWithValue("StuCode", dt.Rows[0]["Course_Code"].ToString());
                    mc.Parameters.AddWithValue("MyRole", "HOD");
                    mc.Parameters.AddWithValue("Sem", "PO");
                    MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                    DataSet dthod = new DataSet();
                    dauu1.Fill(dthod);
                    if (dthod.Tables[0].Rows.Count > 0)
                    {
                        string message = "Alumni - " + dt.Rows[0]["name1"].ToString() + " has arrived at University Main Gate. You can contact on " + Contactno + " FYI.";
                        for (int i = 0; i < dthod.Tables[0].Rows.Count; i++)
                        {
                            query = " insert into boyshostelattendance.messagerepository(Heading,Type,SendingDate,remarks,Createdfrom,createdon,sendstatus,message,sendingto,sendingtype,mobilemessage,detailupdate,mbno,email)";
                            query += " VALUES ('Alumni Campus Visit','MailMessage',now(),'MailMessage','This message is used for hod message available in visitor_in_out page mvc function name is addvisitor-alumni_in_out',now(),'Pending','" + message + "','" + dthod.Tables[0].Rows[i]["Code"].ToString() + "','Employee','" + message + "','1','" + dthod.Tables[0].Rows[i]["Mob"].ToString() + "','" + dthod.Tables[0].Rows[i]["Email"].ToString() + "');";
                            MyConnections.DeleteInsertUpdate(query, Connection.HostelR.ToString());
                        }
                    }

                }
            }
            else
            {
                status = "1";
            }
            return status;
        }
        public static object CloseGatePassEntry(string userid, string username, string gate, string id)
        {
            string message = "";
            string query = "update hostel_attendaance.visitor SET outpermissionby='" + userid + " - " + username + " - " + gate.ToUpper() + "',OutTime=now(),status='permitted' WHERE id='" + id + "';";
            MyConnections.DeleteInsertUpdate(query, Connection.HostelR.ToString());

            //Update Alumni Table
            query = "select Identity,Purpose,ContactNo1 from hostel_attendaance.visitor where id='" + id + "'";
            DataTable dtchk = MyConnections.Select(query, Connection.HostelR.ToString());

            if (dtchk.Rows[0]["Purpose"].ToString().Contains("Alumni"))
            {

                //Check Alumni details in alumni master
                DataTable dtmax = MyConnections.Select("select MAX(id) as id from alumni_management.`alumni_in_out` where  U_Roll_No='" + dtchk.Rows[0]["Identity"].ToString() + "' and DATE(In_UpdatedOn)=DATE(now())", Connection.Attendance.ToString());
                if (!string.IsNullOrWhiteSpace(dtmax.Rows[0]["id"].ToString()))
                {
                    query = "update alumni_management.`alumni_in_out` set Out_UpdatedBy='" + userid + "',Out_UpdatedOn=now()  WHERE id='" + dtmax.Rows[0]["id"].ToString() + "';";
                    MyConnections.DeleteInsertUpdate(query, Connection.Attendance.ToString());

                    //call alumnimaster
                    TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;

                    DataTable dt2 = MyConnections.Select("SELECT id,`Name` FROM alumni_management.`alumni_master` WHERE University_Roll_No='" + dtchk.Rows[0]["Identity"].ToString() + "';", Connection.Attendance.ToString());
                    message = "Dear " + textInfo.ToTitleCase(dt2.Rows[0]["Name"].ToString()) + " ,Thanks For GLAU Visit kindly give your valuable feedback on http://glauniversity.in:8095/Admin/AlumniFeedback?main=" + Export.Encrypt(dt2.Rows[0]["id"].ToString()) + " . Regards, GLAU.";
                    exequery("SELECT visitor_alumni_message_out('" + dtchk.Rows[0]["Identity"].ToString() + "','" + dt2.Rows[0]["Name"].ToString() + "','" + dtchk.Rows[0]["ContactNo1"].ToString() + "','" + message + "');");
                }
            }

            //DataTable dt = exequery("Select 'You have successfully closed visitor entry, Thank You.' as result;");
            return new { Status = "You have successfully closed visitor entry, Thank You." };
        }

        public static object GetGateDetails()
        {

            List<Gates> lst = new List<Gates>();
            lst.Add(new Gates
            {
                Text = "Main Gate",
                Value = "Main Gate-Gate No1"
            });
            lst.Add(new Gates
            {
                Text = "Polytechnic Gate",
                Value = "Main Gate-Polytechnic Gate"
            });
            lst.Add(new Gates
            {
                Text = "Main Gate - No. 3",
                Value = "Main Gate-Gate No3"
            });
            lst.Add(new Gates
            {
                Text = "Noida Campus Gate No - 1",
                Value = "Main Gate-Noida Campus Gate No1"
            });
            lst.Add(new Gates
            {
                Text = "Noida Campus Gate No - 2",
                Value = "Main Gate-Noida Campus Gate No2"
            });
            lst.Add(new Gates
            {
                Text = "Main Gate Krishna Valley",
                Value = "Main Gate-Krishna Valley"
            });
            lst.Add(new Gates
            {
                Text = "Ganga",
                Value = "Hostel Gate-Ganga"
            });
            lst.Add(new Gates
            {
                Text = "Yamuna",
                Value = "Hostel Gate-Yamuna"
            });
            lst.Add(new Gates
            {
                Text = "Godawari",
                Value = "Hostel Gate-Godawari"
            });
            lst.Add(new Gates
            {
                Text = "Kalpana Chawla",
                Value = "Hostel Gate-Kalpana Chawla"
            });
            lst.Add(new Gates
            {
                Text = "B Tower : Krishna Valley",
                Value = "Hostel Gate-B Tower : Krishna Valley"
            });
            lst.Add(new Gates
            {
                Text = "J Tower : Krishna Valley",
                Value = "Hostel Gate-J Tower : Krishna Valley"
            });
            lst.Add(new Gates
            {
                Text = "C Tower : Krishna Valley",
                Value = "Hostel Gate-C Tower : Krishna Valley"
            });
            lst.Add(new Gates
            {
                Text = "Kaveri",
                Value = "Hostel Gate-Kaveri"
            });
            return lst;
        }

        #endregion

        #region Push Transport

        public static async Task<string> PushTransportData()
        {
            try
            {
                DataTable dt = MyConnections.Select("SELECT A.*, IFNULL(SUBSTRING_INDEX(B.Section_ID,'#',-1),'---') 'Section' FROM (select Student_FName 'Name',Sub_Category 'MEmail',IF(C.MRollNo='' or C.MRollNo is NULL,Mode_GLAU_Rgno,MRollNo) 'RollNo',Tag 'Course',D.MyYear 'Year',Corr_Mob_Student 'MobS',Gender,Trim(Concat(if(Corr_HNO !='',Corr_HNO,''),if(Corr_Area!='',CONCAT(', ',Corr_Area),''),if(Corr_Post!='',CONCAT(', ',Corr_Post),''),if(Corr_District!='',CONCAT(', ',Corr_District),''),if(Corr_State!='',CONCAT(', ',Corr_State),''),if(Corr_Pin!='',CONCAT('-',Corr_Pin),''),if(Corr_Country!='',CONCAT(', ',Corr_Country),''))) 'Address',Father_Name 'FatherName',Corr_Mob_Father 'MobF',Remarks 'Stopage', A.Student_ID,CAST(IF(A.Type like '%Half%',(Half*2+ExtraRequired),`Full`)+AlumniR+Extra1R+Extra2R+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount) as CHAR) 'Required',CAST((IF(Paid is NULL,0,Paid)+IF(Rebate is NULL,0,Rebate)+IF(Security is NULL,0,Security)+IF(Alumni is NULL,0,Alumni)+IF(Extra1 is NULL,0,Extra1)+IF(Extra2 is NULL,0,Extra2)-IF(Excess is NULL,0,Excess)) as CHAR) 'Deposit',CAST(IF(A.Type like '%Half%',(Half*2+ExtraRequired),`Full`)+AlumniR+Extra1R+Extra2R+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount)-IF(Paid is NULL,0,Paid)-IF(Rebate is NULL,0,Rebate)-Alumni-Extra1-Extra2-IF(Security is NULL,0,Security)+IF(Excess is NULL,0,Excess) as CHAR) 'Dues',B.Mode_GLAU_Rgno from fee_management.fee_stored A,gla_student_management.student_master B,gla_student_management.student_semester C,gla_student_management.semtocourse D,gla_student_management.course E,fee_management.current_fee_session F where A.Student_ID=B.Student_ID AND A.Student_ID=C.Student_ID AND C.Semester=D.Semester AND C.Course_Code=D.Course_Code AND C.Course_Code=E.`Code` AND F.CampusCode=C.CampusCode AND F.AdmissionSubSession=C.AdmissionSubSession AND A.`Session`=F.Bus AND FeeOf='Bus' And `Full`>0 AND C.CampusCode=101) A LEFT JOIN gla_student_management.section_master B ON A.Student_ID=B.Student_ID;", Connection.Attendance.ToString());
                foreach (DataRow item in dt.Rows)
                {
                    forstudent fs = new forstudent();
                    fs.name = item["Name"].ToString();
                    fs.email = item["MEmail"].ToString();
                    fs.roll = item["RollNo"].ToString();
                    fs.course = item["Course"].ToString();
                    fs.year = item["Year"].ToString();
                    fs.section = item["Section"].ToString();
                    fs.phone = item["MobS"].ToString();
                    fs.feepaid = Convert.ToInt32(item["Deposit"].ToString());
                    fs.pendingfee = Convert.ToInt32(item["Dues"].ToString());
                    fs.gender = item["Gender"].ToString();
                    fs.address = item["Address"].ToString();
                    fs.stoppage = item["Stopage"].ToString();
                    fs.father_name = item["FatherName"].ToString();
                    fs.father_phone = item["MobF"].ToString();
                    fs.reg = item["Mode_GLAU_Rgno"].ToString();

                    try
                    {
                        await PushTransport(fs);
                    }
                    catch (Exception ex)
                    {
                        string msg = ex.StackTrace;
                        string filePath = @"C:\\LeadMessaging.txt";
                        using (StreamWriter writer = new StreamWriter(filePath, true))
                        {
                            writer.WriteLine("Transport Data Push :" + ex.Message + "(Student Name : " + fs.name + ")" + "<br/>" + Environment.NewLine + "StackTrace :" + ex.StackTrace +
                                                              "" + Environment.NewLine + "Date :" + DateTime.Now.ToString());
                            writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                        }
                    }
                }
                return "Data Pushed Successfully";
            }
            catch(Exception ex)
            {
                return "Error in Data Push : " + ex.Message;
            }
        }
        public static async Task<object> PushTransport(forstudent fs)
        {
            //return null;
            try
            {
                //Console.WriteLine("Student Data Push : " + fs.name+" : "+fs.email);
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, "https://glatrnp.in/api/user/create/");
                request.Headers.Add("access-key", "84997f2f0c4390525ebbe5f1ed0491d333ba2cc9");
                var content = new StringContent(" {\"name\": \"" + fs.name + "\",\r\n    \"email\": \"" + fs.email + "\",\r\n    \"roll\": \"" + fs.roll + "\",\r\n    \"reg\": \"" + fs.reg + "\",\r\n    \"course\": \"" + fs.course + "\",\r\n    \"year\": \"" + fs.year + "\",\r\n    \"section\": \"" + fs.section + "\",\r\n    \"phone\": \"" + fs.phone + "\",\r\n    \"feepaid\": " + fs.feepaid + ",\r\n    \"pendingfee\": " + fs.pendingfee + ",\r\n    \"gender\": \"" + fs.gender + "\",\r\n    \"address\": \"" + fs.address + "\",\r\n    \"stoppage\": \"" + fs.stoppage + "\",\r\n    \"father_name\": \"" + fs.father_name + "\",\r\n    \"father_phone\": \"" + fs.father_phone + "\"\r\n }", null, "application/json");
                request.Content = content;
                //Task t = Task.Run(async () => { await client.SendAsync(request); });
                //t.Wait();
                var response = client.SendAsync(request).Result;
                var s = (response.Content.ReadAsStringAsync().Result);
                OutputRequest OutputData = JsonConvert.DeserializeObject<OutputRequest>(s);
                //Console.WriteLine("Push");
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        #endregion
        public static UserMaster ValidateEmp(string userid)
        {
            UserMaster master = new UserMaster();
            string query = $"select first_name,`Password`,staff_type,deisgnation,B.Type,AppActive,WebActive,AppLogout,AppStudentSearch,AppFacultySearch,AppToBeWatch,AppSalary,ForceChangePassword,AppIp,A.CampusCode from emp_master A, user_login B where A.employee_code=B.Employee_Code And A.employee_code='{userid}' And A.`Status`!='INACTIVE'";
            DataTable dt1 = ExecuteMe.Select(query, Connection.Salary.ToString());
            if (dt1.Rows.Count > 0)
            {
                if (dt1.Rows[0]["AppActive"].ToString() != "1" || dt1.Rows[0]["WebActive"].ToString() != "1")
                {
                    master.ErrorMessage = "Sorry! Your Login Has Been Disabled";
                    return master;
                }
                master.ErrorMessage = "";
                return master;
            }
            else
            {
                master.ErrorMessage = "Sorry! Account Not Activated Yet!";
                return master;
            }
        }

        public static List<MentorStudents> MentorMentor(string empid)
        {
            string q = $"SELECT A.Student_ID,A.Course_Code,A.Semester,A.CampusCode,A.AdmissionSubSession,A.MRollNo,A.Employee_ID, A.Tag,A.Student_FName,A.Gender,A.Category,A.Sub_Category,A.Father_Name,A.Mother_Name,A.Corr_Mob_Student,A.Mode_GLAU_Rgno ,B.Employee_Name,B.Department,B.Designation,A.MyCPI,A.MyTotalBack,A.AttPer,A.Corr_Mob_Father,A.RegisterStatus,A.EJ,A.EJStatus,C.CompanyPlaced FROM (SELECT A.Student_ID,A.Course_Code,A.Semester,A.CampusCode,A.AdmissionSubSession,A.MRollNo,A.Employee_ID, C.Tag,B.Student_FName,B.Gender,B.Category,B.Sub_Category,B.Father_Name,B.Mother_Name,B.Corr_Mob_Student,B.Mode_GLAU_Rgno,ROUND(D.MyCPI,2) AS 'MyCPI',D.MyTotalBack,D.AttPer,B.Corr_Mob_Father ,IF(D.RegOn is NULL,'N',DATE_FORMAT(D.RegOn,'%d %b, %Y')) 'RegisterStatus',D.EJ,D.EJStatus from ( SELECT A.Student_ID,A.Course_Code,A.Semester,A.CampusCode,A.AdmissionSubSession,A.MRollNo,B.Employee_ID FROM gla_student_management.student_semester  A LEFT JOIN bouquet_student_faculty B ON A.Student_ID=B.Student_ID AND B.`Status`='Active' WHERE A.`Status` IN ('Y','N') AND A.Semester!='PO'  AND B.Employee_ID='{empid}'  ) A , gla_student_management.student_master B , gla_student_management.course C, gla_student_management.registrations D   WHERE  A.Student_ID=D.ID AND D.PromoteStatus='Y' AND A.Student_ID=B.Student_ID AND A.Course_Code=C.`Code` ) A LEFT JOIN gla_student_management.employee_master B ON A.Employee_ID=B.Employee_ID LEFT JOIN gla_student_management.placementtracker C ON A.Student_ID=C.StudentID";

            DataTable dt1 = MyConnections.Select(q);
            List<MentorStudents> students = new List<MentorStudents>();
            foreach (DataRow dr in dt1.Rows)
            {
                students.Add(new MentorStudents(dr));
            }
            return students;
        }
      
    }
}