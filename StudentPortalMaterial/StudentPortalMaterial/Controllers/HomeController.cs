using AjaxControlToolkit;
using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Wordprocessing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using Microsoft.Ajax.Utilities;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Cmp;
using Razorpay.Api;

//using Shreetron.Aadhaar.AUAKUA;
using StudentPortalMaterial.hostelService;
using StudentPortalMaterial.ModelParam;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI.WebControls;
using DataTable = System.Data.DataTable;


namespace StudentPortalMaterial.Controllers
{

    public class HomeController : Controller
    {
        [SessionCheck] // This attribute is used to check if the session is valid to restrict multiple logins
        public ActionResult Index()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                if (Session["Menu"] == null)
                {
                    Session["Menu"] = Export.GetMenu("Old").ToList();
                }
                return View();
            }
        }

        public ActionResult SubjectDetails()
        {
            Session["MasterEmpCode"] = "";
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }

        public ActionResult IndexOnline()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["Menu"] = Export.GetMenu("Old").ToList();
                return View();
            }
        }

        [SessionCheck]
        public ActionResult TempHome()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["Menu"] = Export.GetMenu("Old").ToList();
                return View();
            }
        }
        public ActionResult MasterPage()
        {
            return View();
        }

        [HttpPost]
        public ActionResult HomeIndex()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlPayroll'", "Student");
            //DataTable dt = ExecuteMe.Select("Select A.Batch_ID,A.Subject_Code,A.Subject_Name,A.Employee_ID,A.Type,A.LecType,A.Credit,GROUP_CONCAT(DISTINCT A.Employee_Name SEPARATOR ',') 'EmpName',SUM(IF(A.`Status`!='L',A.`Status`,0)) 'Attended',SUM(IF(A.`Status`!='L',A.`Weight`,0)) 'Held',SUM(IF(A.`Status`='L',1,0)) 'Leave',SUM(A.Weight) 'Total',ROUND(SUM(IF(A.`Status`!='L',A.`Status`,0))/SUM(IF(A.`Status`!='L',A.`Weight`,0))*100,2) 'LecPer' from (Select A.Batch_ID,A.Subject_Code,A.Subject_Name,A.Type,A.Credit,A.Employee_ID,B.Type 'LecType',A.Employee_Name,Weight,`Status`,DATE_FORMAT(Lecture_Date,'%d.%m.%Y') 'DShow',DATE_FORMAT(Lecture_Date,'%m/%d/%Y') 'DBack',Lecture_No from (Select B.Subject_Code,Student_ID,A.Batch_ID,D.Subject_Name,D.Type,D.Credit,C.Employee_Name,C.Employee_ID from student_batch A, employee_section_subject_mapping B,employee_master C,subject_master D where Student_ID='" + Session["Student_ID"].ToString() + "' And A.Batch_ID=B.Batch_ID And B.Employee_ID=C.Employee_ID And B.Subject_Code=D.Subject_Code) A, lecture_master B, lecture_attendance C where A.Batch_ID=B.Batch_ID And B.Lecture_ID=C.Lecture_ID And A.Student_ID=C.Student_ID) A GROUP BY A.Subject_Code ORDER BY A.Type DESC,A.Subject_Code ", "Student");
            DataTable dt = ExecuteMe.Select("SELECT A.*,IFNULL(B.Attended,0) 'Attended',IFNULL(B.Held,0) 'Held',IFNULL(B.`Leave`,0) 'Leave',IFNULL(B.Total,0) 'Total',IFNULL(B.LecPer,0) 'LecPer' from (Select A.Batch_ID,A.Subject_Code,A.Subject_Name,A.Employee_ID,A.Type,IF(SUBSTRING_INDEX(A.Batch_ID,'#',-1)='All','Lecture',IF(SUBSTRING_INDEX(A.Batch_ID,'#',-1) like 'L%','Lab','Tutorial'))'LecType',A.Credit,GROUP_CONCAT(DISTINCT A.Employee_Name SEPARATOR ',') 'EmpName' from (Select B.Subject_Code,Student_ID,A.Batch_ID,D.Subject_Name,D.Type,D.Credit,C.Employee_Name,C.Employee_ID from student_batch A, employee_section_subject_mapping B,employee_master C,subject_master D where Student_ID='" + Session["Student_ID"].ToString() + "' And A.Batch_ID=B.Batch_ID And B.Employee_ID=C.Employee_ID And B.Subject_Code=D.Subject_Code) A GROUP BY A.Subject_Code ORDER BY A.Type DESC,A.Subject_Code) A LEFT JOIN (SELECT SUBSTRING_INDEX(SUBSTRING_INDEX(B.Batch_ID,'#',4),'#',-1) 'Sub',SUM(IF(A.`Status`!='L',A.`Status`,0)) 'Attended',SUM(IF(A.`Status`!='L',B.`Weight`,0)) 'Held',SUM(IF(A.`Status`='L',1,0)) 'Leave',SUM(B.Weight) 'Total',ROUND(SUM(IF(A.`Status`!='L',A.`Status`,0))/SUM(IF(A.`Status`!='L',B.`Weight`,0))*100,2) 'LecPer' from lecture_master B, lecture_attendance A where A.Lecture_ID=B.Lecture_ID And A.Student_ID='" + Session["Student_ID"].ToString() + "' GROUP BY SUBSTRING_INDEX(SUBSTRING_INDEX(B.Batch_ID,'#',4),'#',-1)) B on A.Subject_Code=B.Sub", "Student");
            List<HomeIndexM> list = new List<HomeIndexM>();
            double held = 0, attend = 0, perA = 0;
            bool atten = false;
            DataTable dtBarrier = ExecuteMe.Select("Select * from prepfeedbacktypes", "Student");
            if (dtBarrier.Rows[0]["Attendance"].ToString().Equals("Yes"))
            {
                atten = true;
            }

            if (atten)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    double heldVal = 0, attendVal = 0;
                    if (double.TryParse(dt.Rows[i]["Held"].ToString(), out heldVal))
                    {
                        held += heldVal;
                    }
                    if (double.TryParse(dt.Rows[i]["Attended"].ToString(), out attendVal))
                    {
                        attend += attendVal;
                    }
                }
                if (held > 0)
                {
                    perA = Math.Round((attend / held) * 100, 2);
                }
                else
                {
                    perA = 0;
                }
            }
            //if (atten)
            //{
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        held += Convert.ToDouble(dt.Rows[i]["Held"].ToString());
            //        attend += Convert.ToDouble(dt.Rows[i]["Attended"].ToString());
            //    }
            //    double dd = (attend / held) * 100;
            //    perA = Math.Round(dd, 2);
            //}

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new HomeIndexM
                {
                    ImgUrl = dtUrl.Rows[0][0].ToString() + "/assets/profiles/" + dt.Rows[i]["Employee_ID"].ToString() + ".jpg",
                    SuCode = dt.Rows[i]["Subject_Code"].ToString(),
                    SuName = Export.ToTitle(dt.Rows[i]["Subject_Name"].ToString()),
                    SuType = dt.Rows[i]["Type"].ToString(),
                    Credit = Convert.ToInt32(dt.Rows[i]["Credit"].ToString()),
                    LecType = dt.Rows[i]["LecType"].ToString(),
                    EmpName = Export.ToTitle(dt.Rows[i]["EmpName"].ToString()),
                    Attend = atten == false ? "NA" : dt.Rows[i]["Attended"].ToString(),
                    EmpCode = dt.Rows[i]["Employee_ID"].ToString(),
                    Held = atten == false ? "NA" : dt.Rows[i]["Held"].ToString(),
                    AttPer = atten == false ? "NA" : dt.Rows[i]["LecPer"].ToString(),
                    Total = atten == false ? "NA" : dt.Rows[i]["Total"].ToString(),
                    Leave = atten == false ? "NA" : dt.Rows[i]["Leave"].ToString(),
                    BatchId = dt.Rows[i]["Batch_ID"].ToString().Split('#')[3],
                    BatchCode = dt.Rows[i]["Batch_ID"].ToString(),
                    OverAllP = atten == false ? "NA" : perA.ToString(),
                    tabId = i + 1,
                    encDiscussLink = "/Home/DiscussionForum?code=" + Export.EncryptDiscussForum(Session["Student_RNo"].ToString()) + "&subCode=" + Export.EncryptDiscussForum(dt.Rows[i]["Subject_Code"].ToString()) + "",
                });
            }

            int assignment_tot_n = 0, assignment_sub_n = 0, exp_tot_n = 0, Backlockt = 0, exp_sub_n = 0, summer = 0, UFM = 0, PB = 0;
            double assignment_per = 0.0, exp_per = 0.0;
            string cpi = "NA";

            DataTable D = ExecuteMe.Select("Select COUNT(*) 'Total',SUM(IF(A.`Status` not in ('Pending','Expired'),1,0)) 'Sub' from assignment_library_student A, student_semester B where A.Student_ID=B.Student_ID And A.Student_ID=" + Session["Student_ID"].ToString() + " And `Session`='" + Session[Application.AMS.ToString()] + "' And SUBSTRING_INDEX(SUBSTRING_INDEX(Batch,'#',2),'#',-1)=Semester having COUNT(*)>0;", "Attendance");
            if (D.Rows.Count > 0)
            {
                assignment_tot_n = Convert.ToInt32(D.Rows[0][0].ToString());
                assignment_sub_n = Convert.ToInt32(D.Rows[0][1].ToString());
                assignment_per = Math.Round(assignment_sub_n / (double)assignment_tot_n * 100, 2);
            }
            DataTable D1 = ExecuteMe.Select("Select COUNT(*) 'Total',SUM(IF(A.`Status` not in ('Pending','Expired'),1,0)) 'Sub' from experiment_library_student A, student_semester B where A.Student_ID=B.Student_ID And A.Student_ID=" + Session["Student_ID"].ToString() + " And `Session`='" + Session[Application.AMS.ToString()] + "' And SUBSTRING_INDEX(SUBSTRING_INDEX(Batch,'#',2),'#',-1)=Semester having COUNT(*)>0;", "Attendance");
            if (D1.Rows.Count > 0)
            {
                exp_tot_n = Convert.ToInt32(D1.Rows[0][0].ToString());
                exp_sub_n = Convert.ToInt32(D1.Rows[0][1].ToString());
                exp_per = Math.Round(exp_sub_n / (double)exp_tot_n * 100, 2);
            }
            string email = "Not Fond", contact = "Not Found", advison = "Yet Not Decided", Code = "";



            //DataTable DS = ExecuteMe.Select("Select * from ((Select 'Summer' as 'Type', A.Subject_Code,B.Subject_Name,Semester,Prev_Grade,Cur_Grade,Final_Grade,`Session` from glauexam.summer_record A, glauexam.subject_master_final B where A.Subject_Code=B.Subject_Code And University_Roll_No=" + Session["Student_RNO"].ToString() + " ORDER BY `Session`) UNION (Select 'Extra' as 'Type',A.Subject_Code,B.Subject_Name,Semester,Prev_Grade,Cur_Grade,Final_Grade,`Session` from glauexam.extra_summer_record A, glauexam.subject_master_final B where A.Subject_Code=B.Subject_Code And University_Roll_No=" + Session["Student_RNO"].ToString() + " ORDER BY `Session`)) A ORDER BY A.`Session`,A.Type DESC;", "Attendance");
            //if (DS.Rows.Count>0)
            //{
            //    summer=Convert.ToInt32 (DS.Rows[0][0].ToString());
            //}
            if (dtBarrier.Rows[0]["Exam"].ToString().Equals("Yes"))
            {
                DataTable dtC = ExecuteMe.Select("SELECT ROUND(CGP/CCredit,2)*10 'Per'  FROM result_cpi WHERE University_Roll_No='" + Session["Student_RNO"].ToString() + "' ORDER BY SemNum DESC LIMIT 0,1 ", "Exam");
                if (dtC.Rows.Count > 0)
                {
                    cpi = dtC.Rows[0][0].ToString();

                }
                else
                {
                    DataTable dtP = ExecuteMe.Select("SELECT ROUND((Total/MaxMarks)*100,2) 'Per' FROM percentage_based_result WHERE University_Roll_No='" + Session["Student_RNO"].ToString() + "' AND Subject_Code='OP' ORDER BY SemNum DESC LIMIT 0,1", "Exam");
                    if (dtP.Rows.Count > 0)
                    {
                        if (dtBarrier.Rows[0]["Exam"].ToString().Equals("Yes"))
                        {
                            cpi = dtP.Rows[0][0].ToString();
                        }
                    }
                }
            }
            else
            {
                cpi = "NA";
            }
            string fid = "Not Found", fpass = "Not Found";
            string eid = "Not Found", epass = "Not Found";
            DataTable dtStudentSem = ExecuteMe.Select("SELECT Sub_Category FROM student_master WHERE Student_ID=" + Session["Student_ID"] + "", "Student");
            if (dtStudentSem.Rows.Count > 0 && dtStudentSem.Rows[0][0].ToString() != "") eid = dtStudentSem.Rows[0][0].ToString();
            DataTable dtFor = ExecuteMe.Select("SELECT IFNULL(EmailPass,'Not Found') 'EmailPass',IFNULL(FortigateID,'Not Found') 'FID',IFNULL(FortigatePass,'Not Found') 'FPASS' FROM student_semester WHERE Student_ID='" + Session["Student_ID"] + "'", "Student");
            if (dtFor.Rows.Count > 0) { fid = dtFor.Rows[0]["FID"].ToString(); fpass = dtFor.Rows[0]["FPASS"].ToString(); epass = dtFor.Rows[0]["EmailPass"].ToString(); }
            List<HomeHeader> hList = new List<HomeHeader>();
            hList.Add(new HomeHeader
            {
                EmailPass = epass,
                Email = eid,
                AdvisorCode = Code,
                AdvisorName = advison,
                AdvironContact = contact,
                AdvisorEmail = email,
                AssignmentPer = assignment_per,
                AssignmentSubmited = assignment_sub_n,
                AssignmentTotal = assignment_tot_n,
                BackLock = Backlockt,
                CPI = cpi,
                PB = PB,
                UFM = UFM,
                Summer = summer,
                ExperimentsPer = exp_per,
                ExperimentsToatl = exp_tot_n,
                ExperimentsSubmited = exp_sub_n,
                FID = fid,
                FPASS = fpass,
            });
            List<object> CPIpList = new List<object>();
            if (Export.BarrierStatus("Exam"))
            {
                //Begin. Commented as needs to be hidden from dashboard
                //DataTable QChk = ExecuteMe.Select("select * from result_barred_list where University_Roll_No = '" + Session["Student_RNO"].ToString() + "'", "Exam");
                //if (QChk.Rows.Count == 0)
                //{

                //    double dd = 0.0;
                //    DataTable dtProgress = ExecuteMe.Select("select Semester,ROUND(CGP/CCredit,2) 'CPI' from glauexam.result_cpi where University_Roll_No='" + Session["Student_RNO"].ToString() + "'  ORDER BY SemNum", "Exam");
                //    for (int i = 0; i < dtProgress.Rows.Count; i++)
                //    {
                //        string up = "";
                //        if (i > 0)
                //        {
                //            if (dd > Convert.ToDouble(dtProgress.Rows[i]["CPI"].ToString()))
                //                up = "down";
                //            else
                //                up = "up";
                //        }
                //        CPIpList.Add(new
                //        {
                //            Sem = dtProgress.Rows[i]["Semester"].ToString(),
                //            CPI = dtProgress.Rows[i]["CPI"].ToString(),
                //            Up = up,
                //        });
                //        dd = Convert.ToDouble(dtProgress.Rows[i]["CPI"].ToString());
                //    }
                //}
                //End. Commented as needs to be hidden from dashboard
            }

            List<SubjectMapped> mappedSubject = new List<SubjectMapped>();
            if (Session["Campus"].ToString().Split('#')[1] == "103")
            {
                DataTable dtmapped = ExecuteMe.Select($"SELECT B.Subject_Code,B.Grade,B.`Session`,B.Semester,A.Subject_Name,Type FROM gla_student_management.subject_master A,\r\n (SELECT Subject_Code,`Session`,Semester,Grade FROM result_sem_i_copy WHERE University_Roll_No={Session["Student_RNo"].ToString()} AND LENGTH(Subject_Code)>4  UNION ALL\r\nSELECT Subject_Code,`Session`,Semester,Grade FROM result_sem_ii_copy WHERE University_Roll_No={Session["Student_RNo"].ToString()} AND LENGTH(Subject_Code)>4  UNION ALL\r\nSELECT Subject_Code,`Session`,Semester,Grade FROM result_sem_iii_copy WHERE University_Roll_No={Session["Student_RNo"].ToString()} AND LENGTH(Subject_Code)>4  UNION ALL\r\nSELECT Subject_Code,`Session`,Semester,Grade FROM result_sem_iv_copy WHERE University_Roll_No={Session["Student_RNo"].ToString()} AND LENGTH(Subject_Code)>4 ) B WHERE A.Subject_Code=B.Subject_Code ORDER BY B.`Session`,B.Semester,A.Type;\r\n", Connection.Exam.ToString());
                foreach (DataRow item in dtmapped.Rows)
                {
                    mappedSubject.Add(new SubjectMapped
                    {
                        SuName = Export.ToTitle(item["Subject_Name"].ToString()),
                        SuCode = item["Subject_Code"].ToString(),
                        SuType = item["Type"].ToString(),
                        Session = item["Session"].ToString(),
                        Grade = item["Grade"].ToString(),
                        Semester = item["Semester"].ToString(),
                        encDiscussLink = "/Home/DiscussionForum?code=" + Export.EncryptDiscussForum(Session["Student_RNo"].ToString()) + "&subCode=" + Export.EncryptDiscussForum(item["Subject_Code"].ToString()) + "",
                    });
                }

                if (list.Count > 0 && mappedSubject.Count > 0)
                {
                    // Get subject codes from the first list
                    var subjectCodesToRemove = new HashSet<string>(list.Select(x => x.SuCode));
                    // Remove matching items from second list
                    mappedSubject = mappedSubject.Where(x => !subjectCodesToRemove.Contains(x.SuCode)).ToList();
                }
            }

            DataTable dtR = MyConnections.Select("SELECT RegOn from registrations WHERE ID='" + Session["Student_ID"].ToString() + "'", "Attendance");
            bool isRegistered =false;
            if(dtR.Rows.Count > 0 && dtR.Rows[0][0].ToString()=="")
            {
                isRegistered = true;
            }

            return Json(new { listD = list, hl = hList, prgList = CPIpList, mappedSubject = mappedSubject, isRegistered= isRegistered }, JsonRequestBehavior.DenyGet);
        }




        [HttpPost]
        public ActionResult GetPrepAttDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlPayroll'", "Student");
            string query = "SELECT E.*,(SELECT Employee_Name FROM employee_master WHERE Employee_ID=F.Employee_ID) 'EmpName',Employee_ID FROM employee_section_subject_mapping F,(SELECT C.*,D.Subject_Name FROM subject_master D,(SELECT A.Batch_ID 'Register',SUBSTRING_INDEX(A.Batch_ID,'#',4) 'BatchId',SUBSTRING_INDEX(SUBSTRING_INDEX(A.Batch_ID,'#',4),'#',-1) 'Subject',Student_ID,SUM(IF(`Status`!='L',Weight,0)) 'Held',SUM(IF(`Status`!='L',Status,0)) 'Attend',ROUND((SUM(IF(`Status`!='L',Status,0))/SUM(IF(`Status`!='L',Weight,0))*100),2) 'Per',Roll_No,A.Lecture_ID  from lecture_master A, lecture_attendance B where A.Lecture_ID=B.Lecture_ID And A.`Session`='" + Session[Application.EMERSION.ToString()] + "' AND Student_ID=" + Session["Student_ID"] + "  GROUP BY SUBSTRING_INDEX(A.Batch_ID,'#',4),Student_ID) C WHERE C.`Subject`=D.Subject_Code) E WHERE F.Batch_ID=E.Register";
            DataTable dt = ExecuteMe.Select(query, "Emersion");
            List<object> list = new List<object>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new
                {
                    ImgUrl = dtUrl.Rows[0][0].ToString() + "/assets/profiles/" + dt.Rows[i]["Employee_ID"].ToString() + ".jpg",
                    SuCode = dt.Rows[i]["Subject"],
                    EmpCode = dt.Rows[i]["Employee_ID"],
                    SubName = Export.ToTitle(dt.Rows[i]["Subject_Name"].ToString()),
                    Register = dt.Rows[i]["BatchId"],
                    EmpName = Export.ToTitle(dt.Rows[i]["EmpName"].ToString()),
                    Attend = dt.Rows[i]["Attend"],
                    Held = dt.Rows[i]["Held"],
                    Per = dt.Rows[i]["Per"],
                    Lecture_ID = dt.Rows[i]["Lecture_ID"],
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetPrepTimetableList()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string Query = "Select lectureno,extra1,CONCAT(extra3,'/',extra5,'/',buildingname,'/',roomno,' / ',classmode) 'building',extra4,employeename,batchid,C.Student_ID,IF(start_date>now(),'Y','N') 'IsFuture',start_date,extra3  from emersion.student_batch A, emersion.mytimetable B,glauexam.student_master_exam C where A.Batch_ID=B.batchid And A.Student_ID=C.Student_ID And C.Student_ID=" + Session["Student_ID"] + " And end_date=DATE(NOW()) ORDER BY start_date";
            DataTable dt = ExecuteMe.Select(Query, "Emersion");

            //List<object> timeTables = new List<object>();
            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    timeTables.Add(new
            //    {
            //        ImgUrl ="",// dtUrl.Rows[0][0].ToString() + "/assets/profiles/" + dt.Rows[i]["Employee_ID"].ToString() + ".jpg",
            //        SuCode = dt.Rows[i]["extra3"],
            //        EmpCode = dt.Rows[i]["employeename"],
            //        SubName = Export.ToTitle(dt.Rows[i]["extra4"].ToString()),
            //        Register = dt.Rows[i]["BatchId"],
            //        EmpName = Export.ToTitle(dt.Rows[i]["employeename"].ToString()),
            //        Attend = 0,//dt.Rows[i]["Attend"],
            //        Held =0,// dt.Rows[i]["Held"],
            //        Per = 0,//dt.Rows[i]["Per"],
            //        Lecture_ID =""// dt.Rows[i]["Lecture_ID"],
            //    });
            //}


            List<TimeTable> timeTables = dt.AsEnumerable().Select(x => new TimeTable(x["extra1"].ToString(), x["building"].ToString(), x["extra4"].ToString(), x["employeename"].ToString(), x["IsFuture"].ToString(), x["batchid"].ToString(), x["Student_ID"].ToString(), string.Empty, x["lectureno"].ToString(), DateTime.Today.ToString("dd-MM-yyyy"))).ToList();
            return Json(timeTables, JsonRequestBehavior.AllowGet);
        }


        public class TimeTable
        {
            public TimeTable(string lecTime, string building, string subject, string employee, string isFuture, string batchId, string studentId, string status, string lecNo, string lecDate)
            {
                LecTime = lecTime;
                Building = building;
                Subject = subject;
                Employee = Export.ToTitle(employee);
                IsFuture = isFuture;
                BatchId = batchId;
                StudentId = studentId;
                Status = status;
                LecNo = lecNo;
                LecDate = lecDate;
                if (isFuture == "Y")
                {
                    Status = "Upcoming Lecture";
                }
                else
                {
                    //DataTable DD = ExecuteMe.Select("Select `Status` from lecture_master A, lecture_attendance B where A.Lecture_ID=B.Lecture_ID And Student_ID='" + studentId + "'  And LectureTime='" + lecTime + "' And Lecture_Date='" + lecDate + "' And Lecture_No='" + lecNo + "' And Batch_ID='" + batchId + "'", Connection.Attendance.ToString());
                    //if (DD.Rows.Count <= 0)
                    {
                        Status = "N/A";
                    }
                    //else
                    //{
                    //    Status = (DD.Rows[0][0].ToString() == "1" ? "Present" : DD.Rows[0][0].ToString() == "0" ? "Absent" : DD.Rows[0][0].ToString() == "L" ? "Leave" : "????");
                    //}
                }

            }

            public string LecNo { get; set; }
            public string LecTime { get; set; }
            public string LecDate { get; set; }
            public string Building { get; set; }
            public string Subject { get; set; }
            public string Employee { get; set; }
            public string IsFuture { get; set; }
            public string BatchId { get; set; }
            public string StudentId { get; set; }
            public string Status { get; set; }

        }

        [HttpPost]
        public ActionResult PrepAttendance(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT DATE_FORMAT(Lecture_Date,'%d %b,%Y') 'Lecture_Date',Weight,Status from lecture_master A, lecture_attendance B where A.Lecture_ID=B.Lecture_ID And A.`Session`='" + Session[Application.EMERSION.ToString()] + "' AND Student_ID=" + Session["Student_ID"] + " And SUBSTRING_INDEX(A.Batch_ID,'#',4)='" + dd.Text + "' ", "Emersion");
            List<object> list = new List<object>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new
                {
                    date = dt.Rows[i]["Lecture_Date"],
                    weight = dt.Rows[i]["Weight"],
                    status = dt.Rows[i]["Status"],
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetProgressRank(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string query = "";
            List<object> list = new List<object>();
            if (Export.BarrierStatus("Exam"))
            {
                double dd1 = 0.0;
                if (dd.Text == "SPI")
                {
                    query = "select A.* from ((select Semester,Grade_Point 'SPI' from glauexam.result_sem_i_copy where University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Subject_Code='SPI') UNION (select Semester,Grade_Point 'SPI' from glauexam.result_sem_ii_copy where University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Subject_Code='SPI') UNION (select Semester,Grade_Point 'SPI' from glauexam.result_sem_iii_copy where University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Subject_Code='SPI') UNION (select Semester,Grade_Point 'SPI' from glauexam.result_sem_iv_copy where University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Subject_Code='SPI'))  A, gla_student_management.semsequence B where A.Semester=B.Sem ORDER BY B.MyOrder";
                }
                DataTable dt = ExecuteMe.Select(query, "Student");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string up = "";
                    if (i > 0)
                    {
                        if (dd1 > Convert.ToDouble(dt.Rows[i]["SPI"].ToString()))
                            up = "down";
                        else
                            up = "up";
                    }
                    list.Add(new
                    {
                        Sem = dt.Rows[i]["Semester"].ToString(),
                        CPI = dt.Rows[i]["SPI"].ToString(),
                        Up = up,
                    });
                    dd1 = Convert.ToDouble(dt.Rows[i]["SPI"].ToString());
                }
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult GetRankInUniversity(DropdownTextValue dd)
        {
            string[] sems = null;
            int ddi = 0;
            string up = "";
            List<object> list = new List<object>();
            if (Export.BarrierStatus("Exam"))
            {
                DataTable dt = ExecuteMe.Select("select DISTINCT Semester from glauexam.student_semester_exam where University_Roll_No='" + Session["Student_RNO"].ToString() + "' ORDER BY MSemNum", "Student");
                if (dt.Rows.Count > 0)
                {
                    if (dd.Text == "Branch")
                    {
                        sems = dt.AsEnumerable().Select(r => r.Field<string>("Semester")).ToArray();
                        DataTable dtb = ExecuteMe.Select("Select A.University_Roll_No,A.Semester,ROUND(CGP/CCredit,2) 'CPI' from ((Select A.University_Roll_No,A.Semester from glauexam.student_semester_exam A,  (select University_Roll_No,Course_Code,Semester,`Session` from glauexam.student_semester_exam where University_Roll_No='" + Session["Student_RNO"].ToString() + "' ORDER BY Semester) B where A.Course_Code=B.Course_Code And A.Semester=B.Semester And A.`Session`=B.`Session`)) A, result_cpi B where A.University_Roll_No=B.University_Roll_No And A.Semester=B.Semester ORDER BY Semester,CPI desc", "Exam");
                        for (int i = 0; i < sems.Length; i++)
                        {
                            List<Int64> rnos = (from row in dtb.AsEnumerable().Where(r => r.Field<string>("Semester") == sems[i]).OrderByDescending(r => r.Field<double>("CPI")) select Convert.ToInt64(row["University_Roll_No"])).ToList();





                            int cnt = dtb.AsEnumerable().Where(r => r.Field<string>("Semester") == sems[i]).Count();
                            int cnti = rnos.IndexOf(Convert.ToInt64(Session["Student_RNO"].ToString()));

                            if (cnt == 0 || cnti < 0) break;
                            cnti++;

                            up = "";
                            string fag = sems[i];
                            if (i > 0)
                            {
                                if (ddi > cnti)
                                    up = "up";
                                else
                                    up = "down";
                            }
                            list.Add(new
                            {
                                Sem = fag,
                                Up = up,
                                TotalStu = cnt.ToString(),
                                Rank = cnti.ToString(),
                            });

                            ddi = cnti;
                        }
                    }
                    if (dd.Text == "Course")
                    {
                        sems = null;
                        ddi = 0;

                        sems = dt.AsEnumerable().Select(r => r.Field<string>("Semester")).ToArray();
                        DataTable dtc = ExecuteMe.Select("Select A.University_Roll_No,A.Semester,ROUND(CGP/CCredit,2) 'CPI' from ((Select A.University_Roll_No,A.Semester from glauexam.student_semester_exam A,  (select University_Roll_No,Main,Semester,`Session` from glauexam.student_semester_exam A, gla_student_management.course B where A.Course_Code=B.`Code` And University_Roll_No='" + Session["Student_RNO"].ToString() + "' ORDER BY Semester) B,gla_student_management.course C where A.Course_Code=C.`Code` And C.Main=B.Main And A.Semester=B.Semester And A.`Session`=B.`Session`)) A, result_cpi B where A.University_Roll_No=B.University_Roll_No And A.Semester=B.Semester ORDER BY Semester,CPI desc", "Exam");
                        for (int i = 0; i < sems.Length; i++)
                        {

                            List<int> rnos = (from row in dtc.AsEnumerable().Where(r => r.Field<string>("Semester") == sems[i]).OrderByDescending(r => r.Field<double>("CPI")) select Convert.ToInt32(row["University_Roll_No"])).ToList();
                            int cnt = dtc.AsEnumerable().Where(r => r.Field<string>("Semester") == sems[i]).Count();
                            int cnti = rnos.IndexOf(Convert.ToInt32(Session["Student_RNO"].ToString()));

                            if (cnt == 0 || cnti < 0) break;
                            cnti++;
                            string fag = sems[i];
                            up = "";
                            if (i > 0)
                            {
                                if (ddi > cnti)
                                    up = "up";
                                else
                                    up = "down";
                            }
                            list.Add(new
                            {
                                Sem = fag,
                                Up = up,
                                TotalStu = cnt.ToString(),
                                Rank = cnti.ToString(),
                            });

                            ddi = cnti;
                        }
                    }
                    if (dd.Text == "University")
                    {
                        sems = null;
                        ddi = 0;

                        sems = dt.AsEnumerable().Select(r => r.Field<string>("Semester")).ToArray();
                        DataTable dtu = ExecuteMe.Select("Select A.University_Roll_No,A.Semester,ROUND(CGP/CCredit,2) 'CPI' from ((Select A.University_Roll_No,A.Semester from glauexam.student_semester_exam A,  (select University_Roll_No,Semester,`Session` from glauexam.student_semester_exam where University_Roll_No='" + Session["Student_RNO"].ToString() + "' ORDER BY Semester) B where A.Semester=B.Semester And A.`Session`=B.`Session`)) A, result_cpi B where A.University_Roll_No=B.University_Roll_No And A.Semester=B.Semester ORDER BY Semester,CPI desc;", "Exam");
                        for (int i = 0; i < sems.Length; i++)
                        {
                            List<int> rnos = (from row in dtu.AsEnumerable().Where(r => r.Field<string>("Semester") == sems[i]).OrderByDescending(r => r.Field<double>("CPI")) select Convert.ToInt32(row["University_Roll_No"])).ToList();
                            int cnt = dtu.AsEnumerable().Where(r => r.Field<string>("Semester") == sems[i]).Count();
                            int cnti = rnos.IndexOf(Convert.ToInt32(Session["Student_RNO"].ToString()));

                            if (cnt == 0 || cnti < 0) break;
                            cnti++;
                            string fag = sems[i];
                            if (i > 0)
                            {
                                if (ddi > cnti)
                                    up = "up";
                                else
                                    up = "down";
                            }
                            list.Add(new
                            {
                                Sem = fag,
                                Up = up,
                                TotalStu = cnt.ToString(),
                                Rank = cnti.ToString(),
                            });

                            ddi = cnti;
                        }
                    }
                }
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }


        public ActionResult MajorProject()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {

                return View();
            }
        }

        public ActionResult FeeReciepts()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }


        [HttpPost]
        public ActionResult PaymentReceiptDetailInsert(string TransactionDate, string Amount, string PaymentMode, string Remarks)
        {
            if (Session["Student_Name"] == null || string.IsNullOrWhiteSpace(Session["Student_ID"]?.ToString()))
            {
                return Json(new { Message = "Sorry!! Session Expired.. Re-Login And Try Again....", Status = "Error" }, JsonRequestBehavior.DenyGet);
            }

            if (string.IsNullOrWhiteSpace(TransactionDate) || string.IsNullOrWhiteSpace(Amount) || string.IsNullOrWhiteSpace(PaymentMode) || string.IsNullOrWhiteSpace(Remarks))
            {
                return Json(new { Message = "Please Fill All The Fields Carefully And Try Again..", Status = "Error" }, JsonRequestBehavior.DenyGet);
            }

            try
            {
                TransactionDate = Convert.ToDateTime(TransactionDate).ToString("yyyy-MM-dd");

                ExecuteMe.Select("INSERT INTO fee_management.fee_reciepts (Student_ID,TransactionDate,Amount,PaymentMode,Remark,UploadedBy,UploadedOn,UploadedFrom) VALUES ('" + Session["Student_ID"]?.ToString() + "','" + TransactionDate + "','" + Amount + "','" + PaymentMode + "','" + Remarks + "','" + (Session["Student_Name"]?.ToString() + "#" + Session["Student_ID"]?.ToString()) + "',NOW(),'" + Request.UserHostAddress + "')", "Fee");

                DataTable dtId = ExecuteMe.Select("SELECT Id FROM fee_management.fee_reciepts WHERE Student_ID='" + Session["Student_ID"]?.ToString() + "' AND TransactionDate='" + TransactionDate + "' AND Amount='" + Amount + "' AND PaymentMode='" + PaymentMode + "' ORDER BY Id DESC LIMIT 1", "Fee");

                string id = dtId.Rows?[0]?[0]?.ToString();

                return Json(new { Message = "Success", Status = "Success", RecordId = id }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception e)
            {
                return Json(new { Message = "Some Error Occured.. Please Try Again Later..", Status = "Error", Exception = "Message : " + e.Message + ", StackTrace : " + e.StackTrace }, JsonRequestBehavior.DenyGet);
            }
        }


        public ActionResult GetRecieptRecords()
        {

            if (Session["Student_Name"] == null || string.IsNullOrWhiteSpace(Session["Student_ID"]?.ToString()))
            {
                return Json(new { Message = "Sorry!! Session Expired.. Re-Login And Try Again....", Status = "Error" }, JsonRequestBehavior.DenyGet);
            }
            try
            {
                string q = "SELECT Id,DATE_FORMAT(TransactionDate,'%d.%m.%Y')'TDate',Amount,PaymentMode,Remark,DATE_FORMAT(UploadedOn,'%d.%m.%Y %r')'UplOn' from fee_management.fee_reciepts  WHERE Student_ID='" + Session["Student_ID"]?.ToString() + "' ORDER BY Id DESC;";

                DataTable dt = ExecuteMe.Select(q, "Fee");

                List<object> list = new List<object>();

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new
                    {
                        Id = dt.Rows[i]["Id"]?.ToString(),
                        TDate = dt.Rows[i]["TDate"]?.ToString(),
                        Amount = dt.Rows[i]["Amount"]?.ToString(),
                        PaymentMode = dt.Rows[i]["PaymentMode"]?.ToString(),
                        Remark = dt.Rows[i]["Remark"]?.ToString(),
                        UplOn = dt.Rows[i]["UplOn"]?.ToString(),
                        FilePath = "https://glauniversity.in/Students/FeeReciepts/" + Export.GenerateEncrypterFileName(dt.Rows[i]["Id"]?.ToString()) + ".pdf",
                    });
                }

                return Json(new { Message = "Success", Status = "Success", Records = list }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception e)
            {

                return Json(new { Message = "Some Error Occured.. Please Try Again Later..", Status = "Error", Exception = "Message : " + e.Message + ", StackTrace : " + e.StackTrace }, JsonRequestBehavior.DenyGet);
            }
        }

        [HttpPost]
        public ActionResult LoadMajorProjectBasic()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlAttendance'", "Student");
            string submited = "No", area = "";
            List<object> attendance = new List<object>();
            List<ProjectTaken> list2 = new List<ProjectTaken>();
            DataTable dtC = ExecuteMe.Select("SELECT Source,SourceType,`Group`,Title,Description,CAST(CONCAT(GuideName,'@',GuideDepartment) AS CHAR) 'Guide' FROM project WHERE Student_ID='" + Session["Student_ID"].ToString() + "' AND Sem='" + Session["Details"].ToString().Split('#')[2] + "' And `Status`='Entry'", "Student");
            if (dtC.Rows.Count > 0)
            {
                submited = "Yes";
            }
            List<object> list = new List<object>();
            List<DropdownTextValue> empList = new List<DropdownTextValue>();
            if (submited == "No")
            {
                DataTable dtArea = ExecuteMe.Select("SELECT SubText FROM othervalues WHERE Type='Major Project' AND SUBSTRING_INDEX(Text,'#',1)='" + Session["Details"].ToString().Split('#')[3] + "'", "Student");
                DataTable dt = ExecuteMe.Select("SELECT * FROM project WHERE CourseCode='" + Session["Details"].ToString().Split('#')[3] + "' AND Sem='" + Session["Details"].ToString().Split('#')[2] + "' And `Status`='Entry' And Session='" + Session[Application.AMS.ToString()] + "'", "Student");


                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new
                    {
                        ProjectArea = dt.Rows[i]["ProjectArea"].ToString(),
                        Source = dt.Rows[i]["Source"].ToString(),
                        SourceType = dt.Rows[i]["SourceType"].ToString(),
                        Text = dt.Rows[i]["Group"].ToString(),
                        Value = dt.Rows[i]["Title"].ToString(),
                        Desc = dt.Rows[i]["Description"].ToString(),
                        ProjectDuration = dt.Rows[i]["ProjectDuration"].ToString(),
                        GuideD = dt.Rows[i]["GuideName"].ToString() + "#" + dt.Rows[i]["GuideDesg"].ToString() + "#" + dt.Rows[i]["GuideDepartment"].ToString(),
                        GuideCode = dt.Rows[i]["GuideCode"].ToString(),
                        ContactPersonName = dt.Rows[i]["ContactPersonName"].ToString(),
                        ContactPersonNumber = dt.Rows[i]["ContactPersonNumber"].ToString(),
                        AgencyName = dt.Rows[i]["AgencyName"].ToString(),
                    });
                }
                if (dtArea.Rows.Count > 0)
                {
                    area = dtArea.Rows[0][0].ToString();
                }
                else
                {
                    area = "No Area";
                }

                DataTable dtEmp = ExecuteMe.Select("SELECT CAST(CONCAT(first_name,'#',deisgnation,'#',santioneddeptt) AS CHAR) 'Text',employee_code FROM salary_management.emp_master WHERE currentstatus='ACTIVE' and staff_type='TEACHING' ORDER BY first_name,santioneddeptt,deisgnation", "Student");
                for (int i = 0; i < dtEmp.Rows.Count; i++)
                {
                    empList.Add(new DropdownTextValue
                    {
                        Text = dtEmp.Rows[i]["Text"].ToString(),
                        Value = dtEmp.Rows[i]["employee_code"].ToString(),
                    });
                }
            }
            else
            {
                DataTable dt2 = ExecuteMe.Select("SELECT ProjectDuration,Session,CourseCode,ProjectArea,Source,SourceType,`Group`,Title,Description,CAST(CONCAT(GuideName,'@',GuideDepartment) AS CHAR) 'Guide',Sem,ProjectId,EID FROM project WHERE Student_ID='" + Session["Student_ID"].ToString() + "' And `Status`='Entry' AND Sem='" + Session["Details"].ToString().Split('#')[2] + "' ", "Student");
                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    list2.Add(new ProjectTaken
                    {
                        Source = dt2.Rows[i]["Source"].ToString(),
                        Type = dt2.Rows[i]["SourceType"].ToString(),
                        Group = dt2.Rows[i]["Group"].ToString(),
                        Desc = Export.ToTitle(dt2.Rows[i]["Description"].ToString()),
                        Title = dt2.Rows[i]["Title"].ToString(),
                        Guide = Export.ToTitle(dt2.Rows[i]["Guide"].ToString()),
                        Sem = dt2.Rows[i]["Sem"].ToString(),
                        ProjectArea = dt2.Rows[i]["ProjectArea"].ToString(),
                        ProjectDuration = dt2.Rows[i]["ProjectDuration"].ToString(),
                        Attach = dtUrl.Rows[0][0].ToString() + "/Students/MajorProject/" + dt2.Rows[i]["EID"].ToString() + ".pdf",
                    });
                }
                if (dt2.Rows.Count > 0)
                {
                    DataTable dtOA = ExecuteMe.Select("SELECT B.Roll_No,COUNT(A.Lecture_Date) 'Held',SUM(IF(B.`Status`=1,1,0)) 'Attend',ROUND((SUM(IF(B.`Status`=1,1,0))/COUNT(A.Lecture_Date))*100,2) 'Per' FROM project_master A,project_attendance B WHERE A.Lecture_ID=B.Lecture_ID AND A.Batch_ID='" + dt2.Rows[0]["ProjectId"].ToString() + "' AND Roll_No='" + Session["Student_RNO"].ToString() + "' GROUP BY B.Roll_No", "Student");
                    DataTable dtA = ExecuteMe.Select("SELECT IF(`Status`=1,'P','A') 'Attend',`Comment`,DATE_FORMAT(B.Lecture_Date,'%d %b,%Y') 'On' FROM project_attendance A,project_master B WHERE A.Lecture_ID=B.Lecture_ID AND Roll_No='" + Session["Student_RNO"].ToString() + "' ORDER BY RateOn", "Attendance");
                    for (int i = 0; i < dtA.Rows.Count; i++)
                    {
                        attendance.Add(new
                        {
                            Held = dtOA.Rows[0]["Held"],
                            Attend = dtOA.Rows[0]["Attend"],
                            Per = dtOA.Rows[0]["Per"],
                            Date = dtA.Rows[i]["On"],
                            AP = dtA.Rows[i]["Attend"],
                            Comment = dtA.Rows[i]["Comment"],
                        });
                    }
                }
            }
            return Json(new { blist = list, plist = list2, sub = submited, area = area, lemp = empList, attendance = attendance }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult GetEmpName(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<DropdownTextValue> list = new List<DropdownTextValue>();
            if (dd.Text != null && dd.Text.Length > 2)
            {

                DataTable dt = ExecuteMe.Select("SELECT CAST(CONCAT(first_name,'#',deisgnation,'#',santioneddeptt) AS CHAR) 'Text',employee_code FROM salary_management.emp_master WHERE currentstatus='ACTIVE' and staff_type='TEACHING' and first_name LIKE '" + '%' + dd.Text + '%' + "' limit 0,20", "Student");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new DropdownTextValue
                    {
                        Text = dt.Rows[i]["Text"].ToString(),
                        Value = dt.Rows[i]["employee_code"].ToString(),
                    });
                }
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }


        [HttpPost]
        public ActionResult SubmitMajorProject(ProjectTaken p)
        {

            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                string[] str = p.GuideCode.Split('#');

                DataTable dtC = ExecuteMe.Select("SELECT * FROM project WHERE Student_ID='" + Session["Student_ID"].ToString() + "' AND Sem='" + Session["Details"].ToString().Split('#')[2] + "' AND `Session`='" + Session[Application.AMS.ToString()] + "' AND ProjectType='Major Project' And `Status`='Entry'", "Student");
                if (dtC.Rows.Count > 0)
                {
                    return Content("You are alredy submitted  major project details");
                }
                else
                {
                    Session["MajorProject"] = Session[Application.AMS.ToString()] + "_" + Session["Details"].ToString().Split('#')[3] + "_" + p.Group;
                    string pid = Session[Application.AMS.ToString()] + Session["Details"].ToString().Split('#')[3] + "M" + p.Group;
                    string inCode = "";
                    DataTable dtSec = ExecuteMe.Select("SELECT SUBSTRING_INDEX(Section_ID,'#',-1) 'Sec' FROM section_master  WHERE Student_ID='" + Session["Student_ID"].ToString() + "'", "Student");
                    DataTable dtIncharge = ExecuteMe.Select("SELECT SUBSTRING_INDEX(Text,'#',-1) FROM othervalues WHERE Type='Major Project' AND SUBSTRING_INDEX(Text,'#',1)='" + Session["Details"].ToString().Split('#')[3] + "'", "Student");
                    if (dtIncharge.Rows.Count > 0)
                        inCode = dtIncharge.Rows[0][0].ToString();
                    ExecuteMe.DeleteInsertUpdate("INSERT into project(Student_ID,`Session`,Sem,Source,SourceType,`Group`,Title,Description,GuideCode,GuideName,GuideDepartment,GuideDesg,CourseCode,ProjectType,Section,Name,UnivRoll,Tag,SubmitedOn,ProjectArea,ProjectId,ProjectDuration,ContactPersonName,ContactPersonNumber,AgencyName,ProjectInchargeCode,EID) VALUES('" + Session["Student_ID"].ToString() + "','" + Session[Application.AMS.ToString()] + "','" + Session["Details"].ToString().Split('#')[2] + "','" + p.Source + "','" + p.Type + "','" + p.Group.ToUpper() + "','" + p.Title + "','" + p.Desc.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + p.Guide + "','" + str[0] + "','" + str[2] + "','" + str[1] + "','" + Session["Details"].ToString().Split('#')[3] + "','Major Project','" + dtSec.Rows[0][0].ToString() + "','" + Session["Student_Name"].ToString() + "','" + Session["Student_RNO"].ToString() + "','" + Session["Details"].ToString().Split('#')[1] + "',NOW(),'" + p.ProjectArea + "','" + pid + "','" + p.ProjectDuration + "','" + p.ContactPersonName + "','" + p.ContactPersonNumber + "','" + p.AgencyName + "','" + inCode + "','" + Export.GenerateEncrypterFileName(Session["MajorProject"].ToString()) + "')", "Student");
                }
            }
            catch (Exception ex)
            {
                return Content("Some Problem Occured.Please Try After Some Time.");
            }
            return Content("Major Project Details Submitted Successfully");
        }
        [HttpPost]
        public ActionResult DateWiseAttendance(BatchP bb)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            List<HomeAttendance> alist = new List<HomeAttendance>();
            bool attend = Export.BarrierStatus("Attendance");
            if (attend)
            {
                DataTable dt = ExecuteMe.Select("select CAST(DATE_FORMAT(Lecture_Date,'%d %b') as CHAR) 'Subjects',GROUP_CONCAT(IF(`Status`='0','A',IF(`Status`='L','L','P')) SEPARATOR ',') 'Per',Topics,A.Lecture_ID,FeedbackComment,FeedbackRate  from lecture_master A, lecture_attendance B where A.Lecture_ID=B.Lecture_ID And B.Student_ID='" + GetStudentId() + "' and Batch_ID like '%#" + bb.Batch + "#%' GROUP BY Lecture_Date ORDER BY Lecture_Date desc", "Student");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    alist.Add(new HomeAttendance
                    {
                        LecDate = dt.Rows[i]["Subjects"].ToString(),
                        Lec = dt.Rows[i]["Per"].ToString().ToUpper().Split(',').ToList(),
                        FeedbackRate = dt.Rows[i]["FeedbackRate"].ToString(),
                        FeedbackComment = dt.Rows[i]["FeedbackComment"].ToString(),
                        LecID = dt.Rows[i]["Lecture_ID"].ToString(),
                        Topic = dt.Rows[i]["Topics"].ToString().Split('@')[1]
                    });
                }
            }
            return Json(alist, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult CourseContentF(DropdownTextValue pp)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            string TargetCode = pp.Value;
            string[] splt = pp.Value.Split('#');
            List<CourseContent> cList = new List<CourseContent>();
            DataTable dt = ExecuteMe.Select("SELECT LDPId,Topics,SUBSTRING_INDEX(UpdatedBy,'#',1) 'Code',SUBSTRING_INDEX(UpdatedBy,'#',-1) 'Name',GROUP_CONCAT(Subtopics SEPARATOR '###') 'subtopic' FROM section_ldp where Module='" + pp.Text + "' AND ParentKey!='-1'  And  Subject_Code='" + splt[3] + "' And Session ='" + Session[Application.AMS.ToString()] + "' And Course_Code='" + splt[0] + "' And Semester='" + splt[1] + "' GROUP BY Topics order by MyOrder,UpdatedOn", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                cList.Add(new CourseContent
                {
                    LDPId = dt.Rows[i]["LDPId"].ToString(),
                    Topic = dt.Rows[i]["Topics"].ToString(),
                    SubTopic = dt.Rows[i]["subtopic"].ToString(),
                });
            }
            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM gla_student_management.siteurls WHERE Tag='BaseUrlAttendance'", "Student");
            DataTable dt2 = ExecuteMe.Select("Select AssignmentID,CAST(IF(MyLink IS NULL,CONCAT('" + dtUrl.Rows[0][0].ToString() + "','/Students/Notes/Given/',EID,Type),MyLink) as CHAR) 'MyLink',Type,Module,Caption,CAST(DATE_FORMAT(UploadedOn,'%d %b') as CHAR) 'On',IF(DATEDIFF(now(),UploadedOn)<=3,'Y','N') 'IsNew' from notes_library_master where Main='Notes' And Batch='" + pp.Value + "' And Module='" + pp.Text + "' And `Session`='" + Session[Application.AMS.ToString()] + "' ORDER BY UploadedOn DESC", "Student");
            List<CourseContentLink> linkList = new List<CourseContentLink>();
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                linkList.Add(new CourseContentLink
                {
                    AssignmentId = dt2.Rows[i]["AssignmentID"].ToString(),
                    Caption = dt2.Rows[i]["Caption"].ToString() + "[ On " + dt2.Rows[i]["On"].ToString() + " ]",
                    Link = dt2.Rows[i]["MyLink"].ToString(),
                    Type = dt2.Rows[i]["Type"].ToString(),
                    IsNew = dt2.Rows[i]["IsNew"].ToString(),
                });
            }
            return Json(new { ccList = cList, llist = linkList }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult TermWiseMarks()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            List<TermMarks> list = new List<TermMarks>();

            if (Export.BarrierStatus("Exam"))
            {
                int min1 = 20, min2 = 20, min3 = 40;
                int[] maxmarks = new int[] { 3 };
                DataTable dt_11 = ExecuteMe.Select("Select Mid1,Mid2,`End` from course_marks_structure A, student_semester B where A.`Code`=B.Course_Code And A.Semester=B.Semester And A.`Session`='" + Session[Application.AMS.ToString()] + "' And B.Student_ID='" + GetStudentId() + "'", "Student");
                if (dt_11.Rows.Count > 0)
                {
                    min1 = Convert.ToInt32(dt_11.Rows[0]["Mid1"].ToString());
                    min2 = Convert.ToInt32(dt_11.Rows[0]["Mid2"].ToString());
                    min3 = Convert.ToInt32(dt_11.Rows[0]["End"].ToString());
                }

                DataTable dt = ExecuteMe.Select("Select * from term_lock", "Student");
                string[] spt = Session["Details"].ToString().Split('#');
                DataTable Marks = ExecuteMe.Select("Select 'First Term' as 'Term','" + min1 + "' as 'Max',Marks,SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',-2),'#',1) 'SuCode' from glauexam.marks_first_term WHERE `Session`='" + Session[Application.AMS.ToString()] + "'  AND University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Register_ID like '____#" + spt[2] + "#%' UNION Select 'Mid Term' as 'Term','" + min2 + "' as 'Max',Marks,SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',-2),'#',1) 'SuCode' from glauexam.marks_mid_term WHERE `Session`='" + Session[Application.AMS.ToString()] + "'  AND University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Register_ID like '____#" + spt[2] + "#%' UNION Select 'End Term' as 'Term','" + min3 + "' as 'Max',Marks,SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',-2),'#',1) 'SuCode' from glauexam.marks_end_term WHERE `Session`='" + Session[Application.AMS.ToString()] + "'  AND University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Register_ID like '____#" + spt[2] + "#%'", "Exam");

                if (Marks.Rows.Count > 0)
                {
                    string[] Subs = Marks.AsEnumerable().Select(r => r.Field<string>("SuCode")).Distinct().ToArray();
                    Array.Sort(Subs);
                    foreach (string s in Subs)
                    {
                        TermMarks T = new Models.TermMarks();
                        T.M1 = "--";
                        T.M2 = "--";
                        T.M3 = "--";
                        T.SuCode = s;
                        T.M1Max = min1.ToString();
                        T.M2Max = min2.ToString();
                        T.M3Max = min3.ToString();

                        if (dt.Rows[0]["Hide_First_Term"].ToString() != "Activated")
                        {
                            DataRow[] DR = Marks.Select("Term='First Term' And SuCode='" + s + "'");
                            if (DR.Length > 0)
                            {
                                T.M1 = DR[0]["Marks"].ToString();
                            }
                        }

                        if (dt.Rows[0]["Hide_Mid_Term"].ToString() != "Activated")
                        {
                            DataRow[] DR = Marks.Select("Term='Mid Term' And SuCode='" + s + "'");
                            if (DR.Length > 0)
                            {
                                T.M2 = DR[0]["Marks"].ToString();
                            }
                        }

                        if (dt.Rows[0]["Hide_End_Term"].ToString() != "Activated")
                        {
                            DataRow[] DR = Marks.Select("Term='End Term' And SuCode='" + s + "'");
                            if (DR.Length > 0)
                            {
                                T.M3 = DR[0]["Marks"].ToString();
                            }
                        }

                        list.Add(T);
                    }

                }

            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AssigmentES(DropdownTextValue dd)
        {

            if (Session["Student_Name"] == null)
            {
                return null;
            }


            string Baseurl = "", GivenU = "";

            DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' and Tag='Student Upload' order by Tag", "Student");

            if (dt31.Rows.Count > 0)
            {

                if (dd.Text.Equals("Theory"))
                {
                    Baseurl = dt31.Rows[0]["Site"] + "Assignments/Solution/";
                    GivenU = dt31.Rows[0]["Site"].ToString() + "Assignments/Given/";
                }
                if (dd.Text.Equals("Practical"))
                {
                    Baseurl = dt31.Rows[0]["Site"] + "LabExperiment/Solution/";
                    GivenU = dt31.Rows[0]["Site"].ToString() + "LabExperiment/Given/";
                }

            }
            List<Assignment> list = new List<Assignment>();
            string tbl = "";
            if (dd.Text.Equals("Theory"))
            {
                tbl = "assignment_library_student";
            }
            if (dd.Text.Equals("Practical"))
            {
                tbl = "experiment_library_student";
            }
            DataTable dt = ExecuteMe.Select("Select EID,TransactionID,AssignmentID,Type,SubmitType,REPLACE(Module,'Module-','') 'Mod',Caption as 'Title',MinMarks 'Min',MaxMarks 'Max',CAST(DATE_FORMAT(ExpireOn,'%d %b') as CHAR) 'Till',`Status`,CAST(IFNULL(ObtMarks,'--') as CHAR) 'Obt',Feedback,IF(DATEDIFF(now(),StartOn)<=3,'Y','N') 'IsNew' from " + tbl + " where StartOn<=DATE(now()) and Student_ID='" + Session["Student_ID"].ToString() + "'  and SubjectCode='" + dd.Value + "' ORDER BY StartOn Desc", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string uu = "";
                DataTable MUId = ExecuteMe.Select("Select EID,Type from " + tbl.Replace("_student", "_master") + " where AssignmentID=" + dt.Rows[i]["AssignmentID"].ToString(), "Attendance");
                if (MUId.Rows.Count > 0)
                {
                    if (MUId.Rows[0]["Type"].ToString().Contains('.') && (!MUId.Rows[0]["Type"].ToString().Contains(' ')))
                    {
                        uu = GivenU + MUId.Rows[0]["EID"].ToString() + MUId.Rows[0]["Type"].ToString();
                    }
                }

                list.Add(new Assignment
                {
                    TransactionId = dt.Rows[i]["TransactionID"].ToString(),
                    AssignmentId = dt.Rows[i]["AssignmentID"].ToString(),
                    Type = dt.Rows[i]["Type"].ToString(),
                    SubmitedType = dt.Rows[i]["SubmitType"].ToString(),
                    Mode = dt.Rows[i]["Mod"].ToString(),
                    Title = dt.Rows[i]["Title"].ToString(),
                    Min = dt.Rows[i]["Min"].ToString(),
                    Max = dt.Rows[i]["Max"].ToString(),
                    Till = dt.Rows[i]["Till"].ToString(),
                    Obt = dt.Rows[i]["Obt"].ToString(),
                    Status = dt.Rows[i]["Status"].ToString(),
                    Feedback = dt.Rows[i]["Feedback"].ToString(),
                    IsNew = dt.Rows[i]["IsNew"].ToString(),
                    GivenLink = uu,
                    EID = dt.Rows[i]["EID"].ToString(),
                    //AttLink = Baseurl + dt.Rows[i]["AssignmentID"].ToString()+"_"+ Session["Student_ID"].ToString() + dt.Rows[i]["SubmitType"].ToString(),
                    AttLink = Baseurl + dt.Rows[i]["EID"].ToString() + dt.Rows[i]["SubmitType"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SubmitAssignment(BatchP pp)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }


            string msg = "";
            try
            {
                string[] str = pp.Batch.ToString().Split('#');



                if (str[1].ToLower() == "pdf")
                {
                    string query = "";
                    if (str[2].ToUpper().Equals("PRACTICAL"))
                    {
                        query = "update experiment_library_student set `Status`='Submitted',SubmittedOn=now(),SubmittedFrom='" + Request.UserHostAddress + "',SubmitType='" + "." + str[1] + "' where TransactionID='" + str[0] + "'";
                        msg = "Experiment Solution Uploaded Successfully..You would be getting feedback soon...";
                    }
                    if (str[2].ToUpper().Equals("THEORY"))
                    {
                        query = "update assignment_library_student set `Status`='Submitted',SubmittedOn=now(),SubmittedFrom='" + Request.UserHostAddress + "',SubmitType='" + "." + str[1] + "' where TransactionID='" + str[0] + "'";
                        msg = "Assignment Solution Uploaded Successfully..You would be getting feedback soon...";
                    }
                    ExecuteMe.DeleteInsertUpdate(query, "Student");
                }
                else
                {
                    msg = "Only Accept .pdf File.Please Upload Correct File";
                }
            }
            catch (Exception ex)
            {
                string str = ex.ToString();
                msg = "Sorry! Error During Solution Uploaded.. Please Retry After Some Time...";
            }
            return Content(msg);
        }
        public class BatchP
        {
            public string Batch { get; set; }
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult ChangePassword()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {

                return View();
            }
        }

        public ActionResult Logout()
        {
            ExecuteMe.DeleteInsertUpdate("DELETE FROM usersessions WHERE UserId ='" + Session["Student_RNO"] + "'", Connection.Attendance.ToString());
            Session["Student_ID"] = null;
            Session["Student_RNO"] = null;
            Session.Abandon();
            Session.RemoveAll();
            Session.Clear();
            this.Dispose();
            HttpContext.Application.Lock();
            HttpContext.Application["NOF_USER"] = (int)HttpContext.Application["NOF_USER"] - 1;
            HttpContext.Application.UnLock();

            return Redirect("/Main/Index");
        }

        [HttpPost]
        public ActionResult ChangePasswordFn(ChangePass chk)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            DataTable dt;
            if (Session["Student_RNO"] == null)
            {
                return Redirect("/Login/Login");
            }
            else
            {
                dt = ExecuteMe.Select("Select Password From student_login where User_ID='" + Session["Student_RNO"].ToString() + "'", "Student");
            }
            if (chk.oldpass.Trim().Equals(""))
            {
                return Content("Enter Old Password");
            }
            else if (chk.newpass.Trim().Equals(""))
            {
                return Content("Enter New Password");
            }
            else if (chk.conpass.Trim().Equals(""))
            {
                return Content("Enter Confirm Password");
            }
            else if (!Export.EncryptOrDecrypt(dt.Rows[0][0].ToString()).Equals(chk.oldpass))
            {
                return Content("Your Old Password Mismatch. Please Enter Valid Old Password");
            }
            else
            {
                ExecuteMe.DeleteInsertUpdate("UPDATE student_login SET `Password`='" + Export.EncryptOrDecrypt(chk.conpass) + "',AppLogout=1 WHERE User_ID='" + Session["Student_RNO"].ToString() + "'", "Student");
                Session["Student_ID"] = null;
                Session["Student_RNO"] = null;
                Session.Abandon();
                Session.RemoveAll();
                Session.Clear();
                this.Dispose();
                return Content("success:/Main/Index");
            }

            return Content("Error During Change Password ! Please Try Later.");
        }

        public ActionResult HostelRegistration()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (!Export.BarrierStatus("HostelRegister"))
            {
                return Redirect("/MyAccount/Lock");
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT A.* from student_semester A, student_payment_details B where A.Student_ID='" + Session["Student_ID"].ToString() + "' and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + Session[Application.AMS.ToString()] + "';", "Student");
                if (dt.Rows.Count > 0)
                {
                    ViewBag.Registration = "Yes";
                }
                else
                {
                    ViewBag.Registration = "No";
                }
                return View();
            }
        }

        [HttpPost]
        public ActionResult LoadHostelRule()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }


            string str = "", str2 = "", hstatus = "", strAR = "";
            List<object> hdetails = new List<object>();
            List<object> sdetails = new List<object>();
            DataTable dths = ExecuteMe.Select("SELECT * FROM hostel_registration WHERE UniversityRollNo='" + Session["Student_RNO"].ToString() + "' AND `Session`='" + Session[Application.AMS.ToString()] + "'", "Hostel");
            if (dths.Rows.Count > 0)
            {
                strAR = "You have successfully registered in hostel. Please collect all accessories from concerned warden";
            }
            else
            {
                DataTable dtH = ExecuteMe.Select("SELECT hname,`Status`,DATE_FORMAT(b_date,'%d-%b-%Y %h:%i %p') 'BookDate',roomno FROM hostelmaster WHERE  regno='" + Session["Student_RNO"].ToString() + "' AND `Status`='Booked' AND `session`='" + Session[Application.AMS.ToString()] + "'", "Hostel");
                if (dtH.Rows.Count > 0)
                {
                    try
                    {

                        hostelbooking_service hh = new hostelbooking_service();
                        hstatus = hh.BiometricRegistration_8083(Session["Student_RNO"].ToString(), str2, Session[Application.AMS.ToString()].ToString());
                        TempData["HostelStatus"] = hstatus;
                        TempData["hname"] = dtH.Rows[0]["hname"].ToString();
                    }
                    catch (Exception ex) { string s = ex.ToString(); }
                    hdetails.Add(new
                    {
                        hname = dtH.Rows[0]["hname"] + " (Room No : " + dtH.Rows[0]["roomno"] + ")",
                        bdate = dtH.Rows[0]["BookDate"],
                        bstatus = hstatus,
                    });

                    DataTable dtB = ExecuteMe.Select("SELECT Course,`Name`,MobS,MobF,MySem,Gender,'" + Session[Application.AMS.ToString()] + "' Session FROM registrations WHERE RNo='" + Session["Student_RNO"].ToString() + "'", "Student");
                    TempData["CourseD"] = dtB.Rows[0]["Course"] + " @ " + dtB.Rows[0]["MySem"] + " Sem";
                    TempData["ContactD"] = "Own : " + dtB.Rows[0]["MobS"] + ", Father's : " + dtB.Rows[0]["MobF"];
                    sdetails.Add(new
                    {
                        Name = Export.ToTitle(dtB.Rows[0]["Name"].ToString()),
                        Gender = Export.ToTitle(dtB.Rows[0]["Gender"].ToString()),
                        Course = dtB.Rows[0]["Course"] + " @ " + dtB.Rows[0]["MySem"] + " Sem",
                        Contact = "Own : " + dtB.Rows[0]["MobS"] + ", Father's : " + dtB.Rows[0]["MobF"],
                        Session = dtB.Rows[0]["Session"],
                    });
                    DataTable dt = ExecuteMe.Select("SELECT GROUP_CONCAT(Text SEPARATOR '#') FROM othervalues WHERE Type='Hostel Rule'", "Student");
                    if (dt.Rows.Count > 0)
                        str = dt.Rows[0][0].ToString();

                    str2 = dtH.Rows[0][0].ToString();
                }
            }

            return Json(new { rule = str, hst = hdetails, ar = strAR, sd = sdetails }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult LockHostelRegistration()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            try
            {
                string s1 = TempData.Peek("duesstatus").ToString();
                string s2 = TempData.Peek("HostelStatus").ToString();
                if (s1.Equals("NO") && s2.ToLower().Equals("registered"))
                {

                    ExecuteMe.DeleteInsertUpdate("INSERT into hostel_registration(StudentId,UniversityRollNo,HostelName,SubmitedFrom,SubmitedOn,SubmitedBy,Session,CourseDetails,ContactDetails) VALUES('" + Session["Student_ID"].ToString() + "','" + Session["Student_RNO"].ToString() + "','" + TempData.Peek("hname").ToString() + "','" + Request.UserHostAddress + "',now(),'" + Session["Student_Name"].ToString() + "','" + Session[Application.AMS.ToString()] + "','" + TempData.Peek("CourseD").ToString() + "','" + TempData.Peek("ContactD").ToString().Replace("\'", "") + "')", "Hostel");
                    return Content("You have successfully registered in hostel.Please collect all accessories from concerned warden");
                }
            }
            catch (Exception ex)
            {
                string sssss = ex.ToString();
                return Content("Sorry! Something is wrong.Please try again");
            }
            return Content("Sorry! Something is wrong.Please try again");
        }
        //public ActionResult IndustrialTraining()
        //{
        //    if (Session["Student_Name"] == null)
        //    {
        //        return Redirect("/Main/Index");
        //    }
        //    else
        //    {
        //        List<LockRegistrtion> list = new List<LockRegistrtion>();
        //        ViewBag.List = list;
        //        DataTable ED = ExecuteMe.Select("Select  * from registrationaddonsdetails where Type='Training Certificate' And Student_ID='" + Session["Student_ID"].ToString() + "'", "Attendance");
        //        if (ED.Rows.Count <= 0)
        //        {
        //            ViewBag.TraningVisible = "YES";
        //        }
        //        else
        //        {
        //            ViewBag.TraningVisible = "NO";
        //            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='Student Upload'", "Student");
        //            string pic = "No";
        //            try
        //            {
        //                if (System.IO.File.Exists(Export.GetParentOfRoot() + "//Students//Certificates//" + Export.GenerateEncrypterFileName(Session["Student_RNO"].ToString()) + ".pdf"))
        //                {
        //                    pic = "Yes";
        //                }
        //            }
        //            catch (Exception ex) { }
        //            DataTable dt = ExecuteMe.Select("SELECT `Values`,DATE_FORMAT(UpdatedOn,'%d %b ,%Y %h:%i %p') 'On', Extra1 'Title',Extra2 'CompanyName',Extra3 'Address',Extra4 'ContactPerson',Extra5 'Email',Extra6 'Mobile',DATE_FORMAT(ExtraD1,'%d %b,%Y') 'From',DATE_FORMAT(ExtraD2,'%d %b,%Y') 'To' FROM registrationaddonsdetails WHERE Student_ID='" + Session["Student_ID"].ToString() + "' and Type='Training Certificate' ;", "Student");
        //            if (dt.Rows.Count > 0)
        //            {
        //                list.Add(new LockRegistrtion
        //                {
        //                    CompanyDomain = dt.Rows[0]["Values"].ToString(),
        //                    SpelizationText = dt.Rows[0]["On"].ToString(),
        //                    ProjectTitle = dt.Rows[0]["Title"].ToString(),
        //                    CompanyName = dt.Rows[0]["CompanyName"].ToString(),
        //                    CompanyAddress = dt.Rows[0]["Address"].ToString(),
        //                    ContactPerson = dt.Rows[0]["ContactPerson"].ToString(),
        //                    ContactEmail = dt.Rows[0]["Email"].ToString(),
        //                    ContactNumber = dt.Rows[0]["Mobile"].ToString(),
        //                    TFrom = dt.Rows[0]["From"].ToString(),
        //                    TTo = dt.Rows[0]["To"].ToString(),
        //                    SpelizationValue = dtUrl.Rows[0][0].ToString() + "Certificates/" + Export.GenerateEncrypterFileName(Session["Student_RNO"].ToString()) + ".pdf",
        //                    FileFound = pic,
        //                });

        //                ViewBag.List = list;
        //            }
        //        }
        //        return View();
        //    }
        //}
        public ActionResult IndustrialTraining()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                List<LockRegistrtion> list = new List<LockRegistrtion>();
                ViewBag.List = list;
                DataTable ED = ExecuteMe.Select("Select  * from registrationaddonsdetails where Type='Training Certificate' And Student_ID='" + Session["Student_ID"].ToString() + "'", "Attendance");
                ViewBag.TraningVisible = "YES";
                DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='Student Upload'", "Student");
                string pic = "No";

                DataTable dt = ExecuteMe.Select("SELECT FileAttachement_Value,Id,`Values`,DATE_FORMAT(UpdatedOn,'%d %b ,%Y %h:%i %p') 'On', Extra1 'Title',Extra2 'CompanyName',Extra3 'Address',Extra4 'ContactPerson',Extra5 'Email',Extra6 'Mobile',DATE_FORMAT(ExtraD1,'%d %b,%Y') 'From',DATE_FORMAT(ExtraD2,'%d %b,%Y') 'To' FROM registrationaddonsdetails WHERE Student_ID='" + Session["Student_ID"].ToString() + "' and Type='Training Certificate' ;", "Student");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        try
                        {
                            if (System.IO.File.Exists(Export.GetParentOfRoot() + "//Students//Certificates//" + Export.GenerateEncrypterFileName(Session["Student_RNO"].ToString()) + ".pdf") || System.IO.File.Exists(Export.GetParentOfRoot() + "//Students//Certificates//" + dt.Rows[i]["FileAttachement_Value"].ToString()))
                            {
                                pic = "Yes";
                            }
                        }
                        catch (Exception ex) { }

                        list.Add(new LockRegistrtion
                        {
                            Id = dt.Rows[i]["Id"].ToString(),
                            CompanyDomain = dt.Rows[i]["Values"].ToString(),
                            SpelizationText = dt.Rows[i]["On"].ToString(),
                            ProjectTitle = dt.Rows[i]["Title"].ToString(),
                            CompanyName = dt.Rows[i]["CompanyName"].ToString(),
                            CompanyAddress = dt.Rows[i]["Address"].ToString(),
                            ContactPerson = dt.Rows[i]["ContactPerson"].ToString(),
                            ContactEmail = dt.Rows[i]["Email"].ToString(),
                            ContactNumber = dt.Rows[i]["Mobile"].ToString(),
                            TFrom = dt.Rows[i]["From"].ToString(),
                            TTo = dt.Rows[i]["To"].ToString(),
                            SpelizationValue = dtUrl.Rows[0][0].ToString() + "Certificates/" + dt.Rows[i]["FileAttachement_Value"].ToString(),

                            fileValue = dt.Rows[i]["FileAttachement_Value"].ToString(),
                            FileFound = (dt.Rows[i]["FileAttachement_Value"].ToString() == "" || dt.Rows[i]["FileAttachement_Value"].ToString() == null) ? "No" : "Yes",
                        });
                    }
                    ViewBag.List = list;
                }
                //}
                return View();
            }
        }
        [HttpPost]
        public ActionResult SubmitIndustrialTraningDetails(LockRegistrtion r)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }

            string ins = "insert into registrationaddonsdetails (Type,Session,Category,Course_Code,Semester,Student_ID,`Values`,UpdatedOn,UpdatedFrom,Extra1,Extra2,Extra3,Extra4,Extra5,Extra6,ExtraD1,ExtraD2) values ('Training Certificate','" + Session[Application.AMS.ToString()] + "','Training Certificate','" + Session["Details"].ToString().Split('#')[3] + "','" + Session["Details"].ToString().Split('#')[2] + "','" + Session["Student_ID"].ToString() + "','" + r.CompanyDomain + "',now(),'" + Request.UserHostAddress + "','" + Export.ToTitle(r.ProjectTitle) + "','" + Export.ToTitle(r.CompanyName.Trim()) + "','" + r.CompanyAddress.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim().ToUpper() + "','" + Export.ToTitle(r.ContactPerson.Trim()) + "','" + r.ContactEmail.Trim().ToLower() + "','" + r.ContactNumber.Trim() + "','" + Convert.ToDateTime(r.TFrom).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(r.TTo).ToString("yyyy-MM-dd") + "')";
            ExecuteMe.DeleteInsertUpdate(ins, "Student");
            return Content("Sucess");
        }
        public ActionResult RegisterMe()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (!Export.BarrierStatus("Registration"))
            {
                return Redirect("/MyAccount/Lock");
            }
            else
            {
                if (Session["AllowRegister"] == null || Session["AllowRegister"].ToString() != "Yes")
                {
                    return Redirect("/Home/ValidedStudentPage");
                }
                else
                {
                    Session["AllowRegister"] = null;
                    return View();
                }
            }
        }

        [HttpPost]
        public ActionResult ShowDues()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            List<DuesForRegistration> DuesList = new List<DuesForRegistration>();
            DuesForRegistration DFR = new DuesForRegistration();
            DFR = load_dues();
            DuesList.Add(DFR);

            List<EducationDetails> EducationList = new List<EducationDetails>();
            EducationDetails EDU = new EducationDetails();
            EDU = load_educationalDetails();
            EducationList.Add(EDU);

            return Json(new { Duelist = DuesList, Edulist = EducationList,CourseList=Export.GetAllCourses(), isParentOtpRequired = Export.IsByPass(Session["Student_ID"].ToString(), "Academic Registration Parent OTP") }, JsonRequestBehavior.AllowGet);
        }

        protected DuesForRegistration load_dues()
        {
            Export.CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", Session["Student_ID"].ToString());
            TempData["session"] = CBC.StudentSession;
            TempData["sem"] = CBC.Semester;
            TempData["ccode"] = CBC.CourseCode;

            DuesForRegistration ddreg = new DuesForRegistration();
            ddreg.AcaPermited = "No";
            ddreg.AcaPermitedBy = "No";
            ddreg.AcaPermitedUpto = "No";
            ddreg.HostePermited = "No";
            ddreg.HostePermitedBy = "No";
            ddreg.HostePermitedUpto = "No";
            ddreg.MessPermited = "No";
            ddreg.MessPermitedBy = "No";
            ddreg.MessPermitedUpto = "No";
            ddreg.BusPermited = "No";
            ddreg.BusPermitedBy = "No";
            ddreg.BusPermitedUpto = "No";
            ddreg.TraningVisible = "NO";
            ddreg.Specelization = "NO";
            ddreg.PlacementConsent = "NO";
            ddreg.DuesMessage = "No Permission Required Because Dues Are Already Cleared For This Semester!";
            TempData["duesstatus"] = "NO";

            string stat = "Regular";
            //txt_aadhar.Enabled = true;
            string session = TempData.Peek("session").ToString();
            string rgno = Session["Student_ID"].ToString();
            {
                string q = "select Admission_type,UUIDNo from student_admission_extra_details where Student_ID='" + rgno + "'";
                DataTable dtsem2 = ExecuteMe.Select(q, "Student");
                if (dtsem2.Rows.Count > 0)
                {
                    stat = dtsem2.Rows[0][0].ToString();
                    if (dtsem2.Rows[0][1].ToString().Trim().Length == 12 && dtsem2.Rows[0][1].ToString().StartsWith("0") == false && dtsem2.Rows[0][1].ToString().StartsWith("1") == false && dtsem2.Rows[0][1].ToString() != "999999999999")
                    {
                        ddreg.AdharNumber = dtsem2.Rows[0][1].ToString();
                        //txt_aadhar.Enabled = false;
                    }
                }
            }

            DataTable dtsem = ExecuteMe.Select("SELECT ModiAcad,ModiHost,ModiMess,ModiBus,AcadPermission,AcadPermissionBy,DATE_FORMAT(AcadPermissionUpto,'%b %d,%Y') 'AcadUpto',HostPermission,HostPermissionBy,DATE_FORMAT(HostPermissionUpto,'%b %d,%Y') 'HostUpto',MessPermission,MessPermissionBy,DATE_FORMAT(MessPermissionUpto,'%b %d,%Y') 'MessUpto',BusPermission,BusPermissionBy,DATE_FORMAT(BusPermissionUpto,'%b %d,%Y') 'BusUpto',EFile_No,IsDisability,A.IsCampusPlacementRequired,A.ABCId from student_semester A, student_payment_details B where A.Student_ID='" + rgno + "' and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + Session[Application.AMS.ToString()] + "';", "Student");
            if (dtsem.Rows.Count > 0)
            {
                TempData["StoredOrot"] = "Yes";
                ddreg.AcaSemWise = dtsem.Rows[0]["ModiAcad"].ToString() + ".00/- Rs";
                ddreg.HosteSemWise = dtsem.Rows[0]["ModiHost"].ToString() + ".00/- Rs";
                ddreg.MessSemWise = dtsem.Rows[0]["ModiMess"].ToString() + ".00/- Rs";
                ddreg.BusSemWise = dtsem.Rows[0]["ModiBus"].ToString() + ".00/- Rs";

                bool duesstatus = false;
                bool perstatus = false;
                int totamout = 0;

                if (Convert.ToInt32(dtsem.Rows[0]["ModiAcad"].ToString()) > 0)
                {
                    if (dtsem.Rows[0]["AcadUpto"].ToString().Length > 0)
                    {
                        ddreg.AcaPermited = dtsem.Rows[0]["AcadPermission"].ToString() + ".00/- Rs";
                        ddreg.AcaPermitedBy = dtsem.Rows[0]["AcadPermissionBy"].ToString();
                        ddreg.AcaPermitedUpto = dtsem.Rows[0]["AcadUpto"].ToString();

                        if (Convert.ToInt32(dtsem.Rows[0]["ModiAcad"].ToString()) <= Convert.ToInt32(dtsem.Rows[0]["AcadPermission"].ToString()))
                        {
                            ddreg.AcaDuesSt = "No";
                            perstatus = true;
                        }
                        else
                        {
                            ddreg.AcaDuesSt = "Yes";
                            duesstatus = true;
                            totamout += (Convert.ToInt32(dtsem.Rows[0]["ModiAcad"].ToString()) - Convert.ToInt32(dtsem.Rows[0]["AcadPermission"].ToString()));
                        }
                    }
                    else
                    {
                        ddreg.AcaDuesSt = "Yes";
                        duesstatus = true;
                        totamout += Convert.ToInt32(dtsem.Rows[0]["ModiAcad"].ToString());
                    }
                }
                else
                {
                    ddreg.AcaDuesSt = "No";
                }



                if (Convert.ToInt32(dtsem.Rows[0]["ModiHost"].ToString()) > 0)
                {
                    if (dtsem.Rows[0]["HostUpto"].ToString().Length > 0)
                    {
                        ddreg.HostePermited = dtsem.Rows[0]["HostPermission"].ToString() + ".00/- Rs";
                        ddreg.HostePermitedBy = dtsem.Rows[0]["HostPermissionBy"].ToString();
                        ddreg.HostePermitedUpto = dtsem.Rows[0]["HostUpto"].ToString();

                        if (Convert.ToInt32(dtsem.Rows[0]["ModiHost"].ToString()) <= Convert.ToInt32(dtsem.Rows[0]["HostPermission"].ToString()))
                        {
                            ddreg.HosteDuesSt = "No";
                            perstatus = true;
                        }
                        else
                        {
                            ddreg.HosteDuesSt = "Yes";
                            duesstatus = true;
                            totamout += (Convert.ToInt32(dtsem.Rows[0]["ModiHost"].ToString()) - Convert.ToInt32(dtsem.Rows[0]["HostPermission"].ToString()));
                        }
                    }
                    else
                    {
                        ddreg.HosteDuesSt = "Yes";
                        duesstatus = true;
                        totamout += Convert.ToInt32(dtsem.Rows[0]["ModiHost"].ToString());
                    }
                }
                else
                {
                    ddreg.HosteDuesSt = "No";
                }

                if (Convert.ToInt32(dtsem.Rows[0]["ModiMess"].ToString()) > 0)
                {
                    if (dtsem.Rows[0]["MessUpto"].ToString().Length > 0)
                    {
                        ddreg.MessPermited = dtsem.Rows[0]["MessPermission"].ToString() + ".00/- Rs";
                        ddreg.MessPermitedBy = dtsem.Rows[0]["MessPermissionBy"].ToString();
                        ddreg.MessPermitedUpto = dtsem.Rows[0]["MessUpto"].ToString();

                        if (Convert.ToInt32(dtsem.Rows[0]["ModiMess"].ToString()) <= Convert.ToInt32(dtsem.Rows[0]["MessPermission"].ToString()))
                        {
                            ddreg.MessDuesSt = "No";
                            perstatus = true;
                        }
                        else
                        {
                            ddreg.MessDuesSt = "Yes";
                            duesstatus = true;
                            totamout += (Convert.ToInt32(dtsem.Rows[0]["ModiMess"].ToString()) - Convert.ToInt32(dtsem.Rows[0]["MessPermission"].ToString()));
                        }
                    }
                    else
                    {
                        ddreg.MessDuesSt = "Yes";
                        duesstatus = true;
                        totamout += Convert.ToInt32(dtsem.Rows[0]["ModiMess"].ToString());
                    }
                }
                else
                {
                    ddreg.MessDuesSt = "No";
                }

                if (Convert.ToInt32(dtsem.Rows[0]["ModiBus"].ToString()) > 0)
                {
                    if (dtsem.Rows[0]["BusUpto"].ToString().Length > 0)
                    {
                        ddreg.BusPermited = dtsem.Rows[0]["BusPermission"].ToString() + ".00/- Rs";
                        ddreg.BusPermitedBy = dtsem.Rows[0]["BusPermissionBy"].ToString();
                        ddreg.BusPermitedUpto = dtsem.Rows[0]["BusUpto"].ToString();

                        if (Convert.ToInt32(dtsem.Rows[0]["ModiBus"].ToString()) <= Convert.ToInt32(dtsem.Rows[0]["BusPermission"].ToString()))
                        {
                            ddreg.BusDuesSt = "No";
                            perstatus = true;
                        }
                        else
                        {
                            ddreg.BusDuesSt = "Yes";
                            duesstatus = true;
                            totamout += (Convert.ToInt32(dtsem.Rows[0]["ModiBus"].ToString()) - Convert.ToInt32(dtsem.Rows[0]["BusPermission"].ToString()));
                        }
                    }
                    else
                    {
                        ddreg.BusDuesSt = "Yes";
                        duesstatus = true;
                        totamout += Convert.ToInt32(dtsem.Rows[0]["ModiBus"].ToString());
                    }
                }
                else
                {
                    ddreg.BusDuesSt = "No";
                }

                if (duesstatus == true)
                {
                    ddreg.DuesMessage = "You Are Requested To Clear Your Dues of Amount " + totamout.ToString() + ".00 Rs/- First To Proceed For Registration Error";
                }
                else
                {
                    if (perstatus == true)
                    {
                        ddreg.DuesMessage = "You Are Allowed To Proceed For Registration With Dues Permission & Expected To Clear Upto Dates Error";
                    }
                }
            }
            else
            {
                TempData["StoredOrot"] = "No";
                bool duesstatus = false;
                bool HostelMessCheck = true;
                if ((CBC.HostelStatus == "Booked" || CBC.HostelStatus == "Reported"))
                {
                    HostelMessCheck = Export.HostelMessCheckNow(CBC.HostelStatus, session, rgno);
                }
                List<FeeStructureAndStatus> sList = Export.StudentCurrentFeeStructureWithStatus(rgno);


                //For In Process Amount To Be Subtracted From Balance To Be Only Use In Case Of Registration ( Date : 2025-07-17 )
                for (int i = 0; i < sList.Count; i++)
                {
                    int inProcessAmount = Export.GetInProcessAmount(rgno, sList[i].FeeType, CBC.StudentSession);
                    if (inProcessAmount > 0)
                    {
                        sList[i].Balance = (Convert.ToInt32(sList[i].Balance) - inProcessAmount).ToString();

                        if (Convert.ToInt32(sList[i].Balance) <= 0) sList[i].Balance = "0";

                        int sembal = Convert.ToInt32(sList[i].Balance);
                        string allowCanBal = "0";
                        switch (sList[i].FeeType)
                        {
                            case "Academic":
                                if (CBC.AllowAcadSem == "1" && sList[i].FeeMode != "Full")
                                {
                                    sembal = sembal - Convert.ToInt32(sList[i].CanDues);
                                    if (sembal <= 0) sembal = 0;
                                    allowCanBal = "1";
                                }
                                break;

                            case "Hostel":
                                if (CBC.AllowHostelSem == "1")
                                {
                                    sembal = sembal - Convert.ToInt32(sList[i].CanDuesFromFull);
                                    if (sembal <= 0) sembal = 0;
                                    allowCanBal = "1";
                                }
                                break;

                            case "Mess":
                                if (CBC.AllowMessSem == "1")
                                {
                                    sembal = sembal - Convert.ToInt32(sList[i].CanDuesFromFull);
                                    if (sembal <= 0) sembal = 0;
                                    allowCanBal = "1";
                                }
                                break;

                            case "Bus":
                                if (CBC.AllowBusSem == "1")
                                {
                                    sembal = sembal - Convert.ToInt32(sList[i].CanDuesFromFull);
                                    if (sembal <= 0) sembal = 0;
                                    allowCanBal = "1";
                                }
                                break;
                        }

                        sList[i].CanBalanceAllowed = allowCanBal;
                        sList[i].SemBalance = sembal.ToString();

                        sList[i].Status = Convert.ToInt32(sList[i].Balance) > 0 ? "Dues" : "No Dues";
                        sList[i].SemStatus = Convert.ToInt32(sList[i].SemBalance) > 0 ? "Dues" : "No Dues";
                    }
                }

                {



                    if (sList.Where(p => p.FeeType == "Academic").Count() > 0)
                    {
                        FeeStructureAndStatus LS = sList.Where(p => p.FeeType == "Academic").FirstOrDefault();



                        if (Convert.ToInt32(LS.SemBalance) <= 0)
                        {
                            ddreg.AcaSemWise = "0.00/- Rs";
                            ddreg.AcaDuesSt = "No";
                        }
                        else
                        {
                            ddreg.AcaSemWise = Convert.ToInt32(LS.SemBalance) + ".00/- Rs";
                            ddreg.AcaDuesSt = "Yes";
                            duesstatus = true;
                        }
                    }
                    else
                    {
                        string MinBal = "0";
                        Export.FeeStructure F = Export.GetAcademicFeeStructureForGivenSemWiseRequired(rgno, session, "", out MinBal);


                        if (F.Found)
                        {
                            if (Convert.ToInt32(MinBal) <= 0)
                            {
                                ddreg.AcaSemWise = "0.00/- Rs";
                                ddreg.AcaDuesSt = "No";
                            }
                            else
                            {
                                ddreg.AcaSemWise = (MinBal) + ".00/- Rs";
                                ddreg.AcaDuesSt = "Yes";
                                duesstatus = true;
                            }
                        }
                        else
                        {
                            ddreg.AcaSemWise = "Not Defined";
                            ddreg.AcaDuesSt = "Yes";
                            duesstatus = true;
                        }
                    }
                }



                {

                    if (sList.Where(p => p.FeeType == "Hostel").Count() > 0)
                    {
                        FeeStructureAndStatus LS = sList.Where(p => p.FeeType == "Hostel").FirstOrDefault();
                        if (Convert.ToInt32(LS.SemBalance) <= 0)
                        {
                            ddreg.HosteSemWise = "0.00/- Rs";
                            ddreg.HosteDuesSt = "No";
                        }
                        else
                        {

                            if (CBC.HostDue == "1" && HostelMessCheck)
                            {
                                ddreg.HosteSemWise = Convert.ToInt32(LS.Balance) + ".00/- Rs";
                                ddreg.HosteDuesSt = "Yes";
                                duesstatus = true;
                            }
                            else
                            {
                                if ((Convert.ToInt32(LS.OpenDue) - Convert.ToInt32(LS.Deposite)) > 0)
                                {
                                    ddreg.HosteSemWise = (Convert.ToInt32(LS.OpenDue) - Convert.ToInt32(LS.Deposite)) + ".00/- Rs";
                                    ddreg.HosteDuesSt = "Yes";
                                    duesstatus = true;
                                }
                                else
                                {
                                    ddreg.HosteSemWise = "0.00/- Rs";
                                    ddreg.HosteDuesSt = "No";
                                }
                            }
                        }
                    }
                    else
                    {
                        ddreg.HosteSemWise = "0.00/- Rs";
                        ddreg.HosteDuesSt = "No";
                    }
                }


                {
                    if (sList.Where(p => p.FeeType == "Mess").Count() > 0)
                    {
                        FeeStructureAndStatus LS = sList.Where(p => p.FeeType == "Mess").FirstOrDefault();
                        if (Convert.ToInt32(LS.SemBalance) <= 0)
                        {
                            ddreg.MessSemWise = "0.00/- Rs";
                            ddreg.MessDuesSt = "No";
                        }
                        else
                        {

                            if (CBC.MessDue.ToString() == "1" && HostelMessCheck)
                            {
                                ddreg.MessSemWise = Convert.ToInt32(LS.Balance).ToString() + ".00/- Rs";
                                ddreg.MessDuesSt = "Yes";
                                duesstatus = true;
                            }
                            else
                            {
                                if ((Convert.ToInt32(LS.OpenDue) - Convert.ToInt32(LS.Deposite)) > 0)
                                {
                                    ddreg.MessSemWise = (Convert.ToInt32(LS.OpenDue) - Convert.ToInt32(LS.Deposite)) + ".00/- Rs";
                                    ddreg.MessDuesSt = "Yes";
                                    duesstatus = true;
                                }
                                else
                                {
                                    ddreg.MessSemWise = "0.00/- Rs";
                                    ddreg.MessDuesSt = "No";
                                }
                            }
                        }
                    }
                    else
                    {
                        ddreg.MessSemWise = "0.00/- Rs";
                        ddreg.MessDuesSt = "No";
                    }
                }


                {
                    if (sList.Where(p => p.FeeType == "Bus").Count() > 0)
                    {
                        FeeStructureAndStatus LS = sList.Where(p => p.FeeType == "Bus").FirstOrDefault();
                        if (Convert.ToInt32(LS.SemBalance) <= 0)
                        {
                            ddreg.BusSemWise = "0.00/- Rs";
                            ddreg.BusDuesSt = "No";
                        }
                        else
                        {
                            if (CBC.BusDue == "1")
                            {
                                ddreg.BusSemWise = Convert.ToInt32(LS.Balance) + ".00/- Rs";
                                ddreg.BusDuesSt = "Yes";
                                duesstatus = true;
                            }
                            else
                            {
                                if ((Convert.ToInt32(LS.OpenDue) - Convert.ToInt32(LS.Deposite)) > 0)
                                {
                                    ddreg.BusSemWise = (Convert.ToInt32(LS.OpenDue) - Convert.ToInt32(LS.Deposite)).ToString() + ".00/- Rs";
                                    ddreg.BusDuesSt = "Yes";
                                    duesstatus = true;
                                }
                                else
                                {
                                    ddreg.BusSemWise = "0.00/- Rs";
                                    ddreg.BusDuesSt = "No";
                                }
                            }
                        }
                    }
                    else
                    {
                        ddreg.BusSemWise = "0.00/- Rs";
                        ddreg.BusDuesSt = "No";
                    }
                }

                if (duesstatus == true)
                {
                    TempData["duesstatus"] = "YES";
                    ddreg.DuesMessage = "You Are Requested To Clear Your Dues Amount First To Proceed For Registration Error";
                }
            }

            //btn_lock.Visible = false;
            //Panel5.Visible = true;
            string RDetails = string.Empty;
            ddreg.LockButton = "NO";
            ddreg.LockPanel = "YES";
            if (ddreg.AcaDuesSt == "No" && ddreg.HosteDuesSt == "No" && ddreg.MessDuesSt == "No" && ddreg.BusDuesSt == "No")
            {
                ddreg.LockButton = "YES";
                ddreg.LockPanel = "NO";
            }
            DataTable D = ExecuteMe.Select("Select DISTINCT Category,`Values` from registrationaddons where `Session`='" + session + "' And Course_Code='" + CBC.CourseCode + "' And Semester='" + TempData.Peek("sem").ToString() + "' And Type='Training Certificate'", "Student");
            if (D.Rows.Count > 0)
            {
                DataTable ED = ExecuteMe.Select("Select  * from registrationaddonsdetails where Type='Training Certificate' And Student_ID='" + Session["Student_ID"].ToString() + "' ", "Attendance");
                if (ED.Rows.Count <= 0)
                {
                    ddreg.TraningVisible = "YES";
                    TempData["TraningVisible"] = "YES";
                }
                else
                {
                    TempData["TraningVisible"] = "NO";
                }
            }
            else
            {
                TempData["TraningVisible"] = "NO";
            }
            TempData["Traning"] = ddreg.TraningVisible;
            DataTable dtSpe = ExecuteMe.Select("Select DISTINCT Category,`Values` from registrationaddons where `Session`='" + session + "' And Course_Code='" + CBC.CourseCode + "' And Semester='" + TempData.Peek("sem").ToString() + "' And Type='Specialization' ORDER BY Category", "Student");
            if (dtSpe.Rows.Count > 0)
            {
                ddreg.Specelization = "YES";
                TempData["Specelization"] = "YES";
            }
            else
            {
                TempData["Specelization"] = "NO";
            }

            dtSpe = ExecuteMe.Select("SELECT PlacementSession FROM placementtracker WHERE StudentID='" + Session["Student_ID"].ToString() + "' AND PlacementSession='" + Session[Application.AMS.ToString()] + "'", "Student");
            if (dtSpe.Rows.Count > 0)
            {
                ddreg.PlacementConsent = "YES";
                TempData["PlacementConsent"] = "YES";
            }
            else
            {
                TempData["PlacementConsent"] = "NO";
            }

            dtSpe = ExecuteMe.Select("SELECT  IF(ABCId is NULL or ABCId='',0,ABCId) FROM student_payment_details WHERE Student_ID='" + Session["Student_ID"].ToString() + "' AND ABCId is NOT NULL ORDER BY Semester DESC LIMIT 1", "Student");
            if (dtSpe.Rows.Count > 0)
            {
                ddreg.ABCID = Convert.ToInt64(dtSpe.Rows[0][0]);
            }
            dtSpe = ExecuteMe.Select("SELECT EFile_No,IsDisability,IsCampusPlacementRequired FROM student_semester WHERE Student_ID=" + Session["Student_ID"].ToString(), "Student");
            ddreg.EFile_No = dtSpe.Rows[0]["EFile_No"].ToString();
            ddreg.IsDisability = dtSpe.Rows[0]["IsDisability"].ToString();
            ddreg.IsCampusPlacementRequired = dtSpe.Rows[0]["IsCampusPlacementRequired"].ToString();

            //Block If Personal or Official Email Not Found
            if (ddreg.LockPanel == "YES")
            {
                ddreg.LockButton = "NO";
                RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! You can not Register Yourself without clearance/approval of Pending Dues & Payment Details.</div>";
            }
            if (string.IsNullOrEmpty(Export.CheckOfficialEmail(Session["Student_ID"].ToString())))
            {
                ddreg.LockPanel = "YES";
                ddreg.LockButton = "NO";
                RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Official Email Not Found. Verify Concern Department First.</div>";
            }
            if (string.IsNullOrEmpty(Export.CheckPersonalEmail(Session["Student_ID"].ToString())))
            {
                ddreg.LockPanel = "YES";
                ddreg.LockButton = "NO";
                RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Personal Email Not Found. Verify Concern Department First.</div>";
            }

            //Block If Student contact no same as parent contact no
            bool isSameContact = false;
            DataTable dtContact = ExecuteMe.Select("SELECT IF(Corr_Mob_Student=Corr_Mob_Father,'Student And Father Contact No Same',IF(Corr_Mob_Student=C.Col4,'Student And Mother Contact No Same',IF(Corr_Mob_Father=C.Col4,'Father And Mother Contact No Same',''))) 'ContactNoAlert',Corr_Mob_Student,Corr_Mob_Father,C.Col4,A.Emergency_Person_Mbno FROM gla_student_management.student_master A,gla_student_management.student_semester B,gla_student_management.student_admission_extra_details C WHERE A.Student_ID=B.Student_ID AND B.Student_ID=C.Student_ID AND A.Student_ID=" + Session["Student_ID"].ToString() + " ", "Student");
            if (dtContact.Rows.Count > 0 && (dtContact.Rows[0]["Corr_Mob_Father"].ToString() == "" || dtContact.Rows[0]["Col4"].ToString() == ""))
            {
                isSameContact = true;
                ddreg.LockPanel = "YES";
                ddreg.LockButton = "NO";
                if (dtContact.Rows[0]["Corr_Mob_Father"].ToString() == "")
                {
                    RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Your father's contact number missing, To update mobile number contact to your HOD office.</div>";
                }
                if (dtContact.Rows[0]["Col4"].ToString() == "")
                {
                    RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Your mother's contact number missing, To update mother`s mobile number <a class='badge badge-info text-white pull-right' href='/MyAccount/MyProfile'>Click here</a></div>";
                }
                //if (dtContact.Rows[0]["Emergency_Person_Mbno"].ToString() == "")
                //{
                //    RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Your emergency contact persons's contact number missing, To update mobile number contact to your HOD office.</div>";
                //}
            }
            else if (dtContact.Rows.Count > 0 && (dtContact.Rows[0]["Corr_Mob_Student"].ToString() == dtContact.Rows[0]["Corr_Mob_Father"].ToString() || dtContact.Rows[0]["Corr_Mob_Student"].ToString() == dtContact.Rows[0]["Col4"].ToString() || dtContact.Rows[0]["Corr_Mob_Father"].ToString() == dtContact.Rows[0]["Col4"].ToString()))
            {
                isSameContact = true;
                ddreg.LockPanel = "YES";
                ddreg.LockButton = "NO";
                RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Your contact number must be different from your father`s and mother`s contact number and the contact numbers of your father and mother must not be the same. Contact to your HOD office or <a class='badge badge-info text-white pull-right' href='/MyAccount/MyProfile'>Click here</a></div>";
            }

            if (dtContact.Rows.Count > 0 && dtContact.Rows[0]["Corr_Mob_Father"].ToString() != "" && dtContact.Rows[0]["Col4"].ToString() != "" && isSameContact == false)
            {
                string matchContact = Export.CheckOneAnotherContactNo(Session["Student_ID"].ToString());
                if (!string.IsNullOrEmpty(matchContact))
                {
                    if (matchContact.Contains("father's contact"))
                    {
                        DataTable dtCheckSiblingfatherNo = ExecuteMe.Select($"SELECT * FROM (SELECT Father_Name,Corr_Mob_Father,Student_ID FROM gla_student_management.student_master WHERE Student_ID={Session["Student_ID"].ToString()}) A,gla_student_management.student_master B WHERE REPLACE(A.Father_Name,' ','')=REPLACE(B.Father_Name,' ','') AND A.Corr_Mob_Father=B.Corr_Mob_Father AND A.Student_ID!=B.Student_ID;", Connection.Attendance.ToString());
                        if (dtCheckSiblingfatherNo.Rows.Count == 0)
                        {
                            ddreg.LockPanel = "YES";
                            ddreg.LockButton = "NO";
                            string extraText = "";
                            RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! " + matchContact + " To update mobile number contact to your HOD office " + extraText + "</div>";
                        }
                    }
                    else
                    {
                        ddreg.LockPanel = "YES";
                        ddreg.LockButton = "NO";
                        string extraText = "";
                        if (matchContact.Contains("mother's contact"))
                            extraText = " or <a class='badge badge-info text-white pull-right' href='/MyAccount/MyProfile'>Click here</a>";
                        RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! " + matchContact + " To update mobile number contact to your HOD office " + extraText + "</div>";
                    }

                }
            }
            ddreg.AlertMessage = RDetails;
            return ddreg;
        }

        protected EducationDetails load_educationalDetails()
        {
            string[] splt = Session["Details"].ToString().Split('#');

            EducationDetails edu = new EducationDetails();
            DataTable dt = ExecuteMe.Select("select A.*,B.Col4 'MotherContact',UUIDNo,Trim(Concat(if(Corr_HNO !='',Corr_HNO,''),if(Corr_Area!='',CONCAT(', ',Corr_Area),''),if(Corr_Post!='',CONCAT(', ',Corr_Post),''),if(Corr_District!='',CONCAT(', ',Corr_District),''),if(Corr_State!='',CONCAT(', ',Corr_State),''),if(Corr_Pin!='',CONCAT('-',Corr_Pin),''),if(Corr_Country!='',CONCAT(', ',Corr_Country),''))) 'Corr',Trim(Concat(if(Per_HNO !='',Per_HNO,''),if(Per_Area!='',CONCAT(', ',Per_Area),''),if(Per_Post!='',CONCAT(', ',Per_Post),''),if(Per_District!='',CONCAT(', ',Per_District),''),if(Per_State!='',CONCAT(', ',Per_State),''),if(Per_Pin!='',CONCAT('-',Per_Pin),''),if(Per_Country!='',CONCAT(', ',Per_Country),''))) 'Per',DATE_FORMAT(DOB,'%d.%m.%Y') 'StuDOB' from student_master A,student_admission_extra_details B where A.Student_ID=B.Student_ID AND A.Student_ID = '" + Session["Student_ID"].ToString() + "'", "Student");

            edu.CheckUpTo = Convert.ToInt32(splt[4]);
            edu.MyCurrentSem = TempData.Peek("sem").ToString();
            edu.StreamTen = dt.Rows[0][40].ToString();
            edu.Subject10 = dt.Rows[0][43].ToString();
            edu.MaxMarks10 = dt.Rows[0][44].ToString();
            edu.MarkObtains10 = dt.Rows[0][45].ToString();
            edu.Percentage10 = dt.Rows[0][46].ToString();
            edu.StreamTen = dt.Rows[0]["High_Stream"].ToString();
            edu.Board10 = dt.Rows[0]["High_Board"].ToString();
            edu.PassingYear10 = dt.Rows[0]["High_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["High_Year"].ToString();


            edu.Stream12 = dt.Rows[0][47].ToString();
            edu.Subject12 = dt.Rows[0][50].ToString();
            edu.MaxMarks12 = dt.Rows[0][51].ToString();
            edu.MarkObtains12 = dt.Rows[0][52].ToString();
            edu.Percentage12 = dt.Rows[0][53].ToString();
            edu.Stream12 = dt.Rows[0]["Inter_Stream"].ToString();
            edu.Board12 = dt.Rows[0]["Inter_Board"].ToString();
            edu.PassingYear12 = dt.Rows[0]["Inter_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["Inter_Year"].ToString(); ;


            edu.Stream13 = dt.Rows[0][54].ToString();
            edu.Subject13 = dt.Rows[0][57].ToString();
            edu.MaxMarks13 = dt.Rows[0]["Grad_Max_Marks"].ToString();
            edu.MarkObtains13 = dt.Rows[0][59].ToString();
            edu.Percentage13 = dt.Rows[0][60].ToString();
            edu.Stream13 = dt.Rows[0]["Grad_Stream"].ToString();
            edu.Board13 = dt.Rows[0]["Grad_Board"].ToString();
            edu.PassingYear13 = dt.Rows[0]["Grad_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["Grad_Year"].ToString();


            edu.Stream14 = dt.Rows[0][61].ToString();
            edu.Subject14 = dt.Rows[0][64].ToString();
            edu.MaxMarks14 = dt.Rows[0][65].ToString();
            edu.MarkObtains14 = dt.Rows[0][66].ToString();
            edu.Percentage14 = dt.Rows[0][67].ToString();
            edu.Stream14 = dt.Rows[0]["PG_Stream"].ToString();
            edu.Board14 = dt.Rows[0]["PG_Board"].ToString();
            edu.PassingYear14 = dt.Rows[0]["PG_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["PG_Year"].ToString();

            edu.FatherContact = dt.Rows[0]["Corr_Mob_Father"].ToString();
            edu.EmgContact = dt.Rows[0]["Emergency_Person_Mbno"].ToString();
            edu.MotherContact = dt.Rows[0]["MotherContact"].ToString();
            edu.UUIDNo = dt.Rows[0]["UUIDNo"].ToString();
            edu.Student_FName = Export.ToTitle(dt.Rows[0]["Student_FName"].ToString());
            edu.Gender = dt.Rows[0]["Gender"].ToString();
            edu.Sub_Category = dt.Rows[0]["Sub_Category"].ToString();
            edu.Category = dt.Rows[0]["Category"].ToString();
            edu.Father_Name = Export.ToTitle(dt.Rows[0]["Father_Name"].ToString());
            edu.Father_Qualification = dt.Rows[0]["Father_Qualification"].ToString();
            edu.Father_Occupation = dt.Rows[0]["Father_Occupation"].ToString();
            edu.Mother_Email = dt.Rows[0]["Mother_Email"].ToString();
            edu.Mother_Name = Export.ToTitle(dt.Rows[0]["Mother_Name"].ToString());
            edu.Mother_Occupation = dt.Rows[0]["Mother_Occupation"].ToString();
            edu.Mother_Qualification = dt.Rows[0]["Mother_Qualification"].ToString();
            edu.Lib_Code = dt.Rows[0]["Lib_Code"].ToString();
            edu.Per = Export.ToTitle(dt.Rows[0]["Per"].ToString());
            edu.Corr = Export.ToTitle(dt.Rows[0]["Corr"].ToString());
            edu.Email = dt.Rows[0]["Email"].ToString();
            edu.Corr_Mob_Student = dt.Rows[0]["Corr_Mob_Student"].ToString();
            edu.Father_Email = dt.Rows[0]["Father_Email"].ToString();
            edu.StuDOB = dt.Rows[0]["StuDOB"].ToString();



            DataTable dtHind = ExecuteMe.Select("SELECT StudentHName,FatherHName,MotherHName FROM glauexam.student_master_exam WHERE Student_ID=" + Session["Student_ID"].ToString(), Connection.Attendance.ToString());
            if (dtHind.Rows.Count > 0)
            {
                edu.StudentHName = dtHind.Rows[0]["StudentHName"].ToString();
                edu.FatherHName = dtHind.Rows[0]["FatherHName"].ToString();
                edu.MotherHName = dtHind.Rows[0]["MotherHName"].ToString();
            }
            else
            {
                edu.StudentHName = "";
                edu.FatherHName = "";
                edu.MotherHName = "";
            }
            return edu;
        }
        public ActionResult ValidedStudentPage()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            else
            {
                if (Request.QueryString["Type"] == null || Request.QueryString["Type"].Length < 0)
                    TempData["type"] = "";
                else
                    TempData["type"] = Request.QueryString["Type"].ToString();

                return View();
            }
        }

        [HttpPost]
        public ActionResult ValidatePage()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            string myType = "", result = "", activity = "";
            string respo = "Neg";
            string type = TempData["type"].ToString();
            if (type != null && type.Length > 0)
            {
                try
                {
                    myType = Export.DecryptWithoutHour(type);
                    result = setstatus(myType, out respo);
                    activity = "Registration";
                }
                catch (Exception E)
                {
                    result = "Sorry! " + E.StackTrace.ToString();
                }
            }
            else
            {
                result = "Sorry! Invalid Access";
            }
            return Json(new { result, respo, activity }, JsonRequestBehavior.AllowGet);
        }

        protected string setstatus(string mytype, out string respo)
        {
            respo = "Neg";
            try
            {
                if (mytype == "ServiceMyRegistrationService")
                {

                    //Get Session Status
                    Export.CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", Session["Student_ID"].ToString());
                    if (CBC.Found == false || CBC.StudentSession == "" || CBC.StudentSession == "NA" || CBC.StudentSession != CBC.CourseSession || CBC.RegStatus != "Open")
                    {
                        respo = "Neg";
                        return "Sorry! Your Status Is Not Valid For Registration Till Now";
                    }

                    //New Admission Registration Condition (Not Enabled Now)
                    DataTable NewAdmit = ExecuteMe.Select("SELECT * from lms.student_master_temp where `Session`='" + CBC.StudentSession + "' And New_Student_ID=" + Session["Student_ID"].ToString() + " And Semester='" + CBC.Semester + "' ", "Student");
                    if (NewAdmit.Rows.Count > 0)
                    {
                        respo = "Neg";
                        return "Sorry! You Are Newly Admitted Student And You Have To Complete Your Registration For This Semester Using New Admission Portal Only.";
                    }

                    //Check Already Registered
                    string query = "SELECT RegisterOn,ApprovedOn from student_payment_details where Student_ID='" + Session["Student_ID"].ToString() + "' And `Session`='" + CBC.StudentSession + "' And Semester='" + CBC.Semester + "';";
                    DataTable dt1 = ExecuteMe.Select(query, "Student");

                    if (dt1.Rows.Count > 0)
                    {
                        if (dt1.Rows[0][1].ToString().Length > 0)
                        {
                            respo = "Pos";
                            return "Sorry! You Have Already Registered.";
                        }
                        if (dt1.Rows[0][0].ToString().Length > 0)
                        {
                            respo = "Pos";
                            return "Sorry! You Have Completed First Step of Registration. Approval Is Still Pending.";
                        }
                    }




                    {
                        if (CBC.RegStatus == "Closed")
                        {
                            return "Sorry! Your Registration Date Has Been Closed On `" + CBC.RegClose + "`. Please Contact To Concern Head of Department.";
                        }

                        string RDetails = "";
                        bool OnlySoon = true;
                        //bool OnlyWindowOpen = true;

                        if (CBC.RegStatus == "Soon")
                        {
                            RDetails += "<div class='alert alert-info'><i class='fa fa-info-circle'></i>&nbsp;Wait! Your Registration Window Will Start On `" + CBC.RegStart + "`.</div>";
                        }
                        if (CBC.RegStatus == "NF")
                        {
                            RDetails += "<div class='alert alert-info'><i class='fa fa-info-circle'></i>&nbsp;Wait! Your Registration Start Date Not Finalized Till Now.</div>";
                        }
                        if (CBC.RegStatus == "Open")
                        {
                            //RDetails += "<div class='alert alert-success'><i class='fa fa-info-circle'></i>&nbsp;Hye! Your Registration Window Open" + (CBC.RegClose != "" ? " Till `" + CBC.RegClose +"`": "") + ".</div>";
                            OnlySoon = false;
                        }

                        if ((CBC.LockHostel == "1" || CBC.LockWeb == "1") && CheckIP(Request.UserHostAddress, (CBC.LockHostel == "1" ? true : false), (CBC.LockWeb == "1" ? true : false)))
                        {
                            RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Registration Allowed From University Academic Campus Premises (LAN Network Only).</div>";
                            OnlySoon = false;
                        }

                        if (CBC.FineStatus == "Open" && Convert.ToInt32(CBC.Fine) > 0)
                        {
                            string[] ss = Session["Details"].ToString().Split('#');
                            int FineAmount = Convert.ToInt32(Export.RegistrationFine(Session["Student_ID"].ToString(), ss[3], ss[2]));
                            if (FineAmount > 0)
                            {
                                RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Clear Late Reg. Fine (Till Date) of " + FineAmount + " Rs./- First. <a class='badge badge-info text-white pull-right' href='/FeeSubmit/FeeSubmit'>Pay Now</a></div>";
                                OnlySoon = false;
                            }
                        }
                        if (Convert.ToInt32(CBC.OtherFeeCheck) > 0)
                        {
                            DataTable dtExtaFee = Export.StudentFeeAccount(Session["Student_ID"].ToString(), "", "", "Extra");
                            if (dtExtaFee.AsEnumerable().Where(f => f.Field<string>("Balance") != "0").Count() > 0)
                            {
                                foreach (DataRow item in dtExtaFee.Rows)
                                {
                                    if (Convert.ToInt16(item["Balance"].ToString()) > 10)
                                    {
                                        RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Clear Your Other Account Dues First. <a class='badge badge-info text-white pull-right' href='/FeeSubmit/FeeSubmit'>Pay Now</a></div>";
                                        OnlySoon = false;
                                    }
                                }

                            }
                        }

                        if (CBC.LockLibFine == "1" || CBC.LockBookBal == "1")
                        {
                            string Amt = "", Books = "";
                            if (Export.GetLibFineAmountWithBooks(Session["Student_ID"].ToString(), out Books, out Amt))
                            {
                                if (CBC.LockLibFine == "1" && Convert.ToInt32(Amt) >= 100)
                                {
                                    RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Clear Library Dues of " + Amt + " Rs./- & Verify Using Library First. <a class='badge badge-info text-white pull-right'  href='/FeeSubmit/FeeSubmit'>Pay Now</a></div>";
                                    OnlySoon = false;
                                }
                                if (CBC.LockBookBal == "1" && Convert.ToInt32(Books) > 0)
                                {
                                    RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! You Have " + Books + " Library Books Due. Please Submit Them Before Registration.</div>";
                                    OnlySoon = false;
                                }
                            }
                        }

                        //Block for sport fine
                        int sportfine = Export.GetSportFine(Session["Student_ID"].ToString());
                        if (sportfine > 0)
                        {
                            RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;Sorry! Clear Sport Dues of " + sportfine + " Rs./- & Verify Sport Department First. <a class='badge badge-info text-white pull-right'  href='/FeeSubmit/FeeSubmit'>Pay Now</a></div>";
                            OnlySoon = false;
                        }


                        if (CBC.FillFeedback == "1")
                        {
                            string[] str = Session["Details"].ToString().Split('#');
                            {
                                DataTable dt = ExecuteMe.Select("SELECT `Session`,FeedbackCode,FeedbackName,DATE_FORMAT(AddedOn,'%d %b,%Y') 'AddOn',UploadStatus,IF(UploadStatus='1',DATE_FORMAT(UploadedOn,'%d %b,%Y'),'') 'DoneOn' FROM extra_feedbackheadmapping WHERE Student_ID='" + Session["Student_ID"].ToString() + "' AND `Status`='Active' And UploadStatus=0 And CloseDate>=DATE(now()) ORDER BY AddedOn", "Student");
                                if (dt.Rows.Count > 0)
                                {
                                    RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;`" + dt.Rows.Count + "` Basic/Questionaire Feedback Pending In Your Account. <a class='badge badge-info text-white pull-right' href='/MyAccount/MyFeedback?Type=" + Export.Encrypt("Questionnaire") + "\'>Fill Now</a></div>";
                                    OnlySoon = false;
                                }
                            }


                            if (Export.OpenFeedback(str[3], str[2], "Previous Semester Subjects"))
                            {
                                DataTable dt = ExecuteMe.Select("SELECT * from feedbackpendinglast where FinalStatus='Active' And StudentID='" + Session["Student_ID"].ToString() + "' And `Status`='N';", "Student");

                                if (dt.Rows.Count > 0)
                                {
                                    RDetails += "<div class='alert alert-danger'><i class='fa fa-info-circle'></i>&nbsp;`" + dt.Rows.Count + "` Previous Semester Subject Feedback Pending In Your Account. <a class='badge badge-info text-white pull-right' href='/MyAccount/MyFeedback?Type=" + Export.Encrypt("Previous Semester Subjects") + "\'>Fill Now</a></div>";
                                    OnlySoon = false;
                                }
                            }
                        }


                        if (RDetails.Length > 0)
                        {
                            if (OnlySoon)
                            {
                                respo = "Pos";
                                return RDetails;
                            }
                            else
                            {
                                return "Please Complete The Following Pendencies Before Start Registration<br/>" + RDetails;
                            }
                        }
                        else
                        {

                            Session["AllowRegister"] = "Yes";
                            respo = "Pos";
                            return "Ok:/Home/RegisterMe";
                        }
                    }
                }
                if (mytype == "ServiceMyNewSemesterRegistrationService")
                {
                    respo = "Pos";
                    return "Congratulation! You Have Registered Successfully.Wait Till Approve.";
                }
                if (mytype == "ServiceMyNewSemesterRegistrationSuccessfullyService")
                {
                    respo = "Pos";
                    return "Congratulation! You Have Registered Successfully.";
                }
                if (mytype == "ServiceMyBranchNotFoundService")
                {
                    respo = "Neg";
                    return "Sorry! Please Decide Your Branch First. Kindly Contact To Admission Office";
                }

                return "Sorry! Invalid Service Access In Your Account";
            }
            catch (Exception E)
            {
                return E.Message;
            }
        }
        [HttpPost]
        public ActionResult GetDomain()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("Select DISTINCT CategoryName 'Text',CategoryName 'Value' from placement_management.category_master where Type ='Category' ORDER BY CategoryName", "Student");
            List<DropdownTextValue> ddlist = new List<DropdownTextValue>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ddlist.Add(new DropdownTextValue
                {
                    Text = dt.Rows[i]["Text"].ToString(),
                    Value = dt.Rows[i]["Value"].ToString(),
                });
            }
            return Json(ddlist, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetSpecilizaton()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            DataTable dt = ExecuteMe.Select("Select DISTINCT Category,`Values` from registrationaddons where `Session`= '" + TempData.Peek("session").ToString() + "' And Course_Code = '" + TempData.Peek("ccode").ToString() + "' And Semester = '" + TempData.Peek("sem").ToString() + "' And Type = 'Specialization' ORDER BY Category", "Student");
            List<DropdownTextValue> ddlist = new List<DropdownTextValue>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ddlist.Add(new DropdownTextValue
                {
                    Text = dt.Rows[i]["Category"].ToString(),
                    Value = dt.Rows[i]["Values"].ToString(),
                });
            }
            return Json(ddlist, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult FeedbackPlacementQuestion()
        {
            if (Session["Temp_User_Name"] == null)
            {
                return null;
            }
            List<FeedbackStudentM> list = new List<FeedbackStudentM>();
            {
                DataTable dt = ExecuteMe.Select("SELECT Id,SNo,Question,AnswerType,List,MaxPoint,GroupName,FeedbackCode,FeedbackName FROM extra_feedbackquestionsnew WHERE `Session`='" + Session[Application.AMS.ToString()] + "' AND `Status`='Active' AND FeedbackName LIKE '%Placement%' ORDER BY SNo", "Student");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new FeedbackStudentM
                    {
                        SNo = Convert.ToInt32(dt.Rows[i]["SNo"].ToString()),
                        MaxPoint = Convert.ToInt32(dt.Rows[i]["MaxPoint"].ToString()),
                        Question = dt.Rows[i]["Question"].ToString(),
                        GroupName = dt.Rows[i]["GroupName"].ToString(),
                        AnswerType = dt.Rows[i]["AnswerType"].ToString(),
                        MyList = dt.Rows[i]["List"].ToString(),
                        id = Convert.ToInt32(dt.Rows[i]["Id"].ToString()),
                        Answer = "",
                        FeedbackName = dt.Rows[i]["FeedbackName"].ToString(),
                        FeedbaclId = dt.Rows[i]["FeedbackCode"].ToString(),
                        BatchId = "",
                        SubCode = "",
                    });
                }
            }
            return Json(list, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        public ActionResult LockRegistration(LockRegistrtion r)
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Sorry! Session Out,Please Re-Login");
            }

            if (r.IsDisability == "Yes")
            {
                DataTable dt = ExecuteMe.Select("SELECT * FROM student_other_details_categorywise WHERE Student_ID=" + Session["Student_ID"].ToString() + " and Category='Personal Disability'", "Student");
                if (dt.Rows.Count == 0)
                {
                    return Content("Sorry! Please Upload Disablity Certificate First For Proceed Academic Registration");
                }
            }

            //DataTable dtCovid = ExecuteMe.Select("SELECT * FROM covid19 WHERE StudentID="+ Session["Student_ID"].ToString() + "", "Student");
            //if (dtCovid.Rows.Count < 2)
            //{
            //    return Content("Sorry! Please Fill Covid-19 First & Second Dose Details For Proceed Academic Registration");
            //}
            string send = "";
            if (TempData["duesstatus"].ToString().Equals("NO"))
            {
                string apprequired = "R", query = "", sec = "";
                string StoredOrot = TempData["StoredOrot"].ToString();
                string session = TempData["session"].ToString();
                string sem = TempData["sem"].ToString();
                string Student_ID = Session["Student_ID"].ToString();

                //Block to pay CSED Fee
                DataTable dtCsed = ExecuteMe.Select("SELECT Amount FROM fee_management.fee_stored_other WHERE `Session`='" + session + "' AND ActivityFrom='CSED' AND `Status`='Pending' AND Student_ID='" + Student_ID + "'", "Fee");
                if (dtCsed.Rows.Count > 0)
                {
                    return Content("Sorry! Please Clear CSED Dues Amount `" + dtCsed.Rows[0][0].ToString() + "` For Proceed Academic Registration. FYI");
                }

                //Block Registration if Half Required Amount Not Paid
                if (Export.IsHalfRequiredFeeSubmitted(Student_ID, session, sem) == false)
                {
                    return Content("Sorry! Please Clear Academic Dues For Proceed Academic Registration. Scholarship Amount Depends On Payment Mode. FYI");
                }

                DataTable dtC = ExecuteMe.Select("select A.Course_Code,A.Semester,B.Tag,B.Main, AppType from student_semester A, course B, course_reg C  where A.Course_Code=B.`Code` And Student_ID = " + Session["Student_ID"].ToString() + " And A.Course_Code=C.Course_Code and A.Semester=C.Semester and A.CampusCode=C.CampusCode and A.AdmissionSubSession=C.AdmissionSubSession AND A.CampusCode=" + Session["Campus"].ToString().Split('#')[1] + " AND A.AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "'", "Student");
                string cou = dtC.Rows[0]["Course_Code"].ToString();
                string tag = dtC.Rows[0]["Tag"].ToString();
                string main = dtC.Rows[0]["Main"].ToString();
                apprequired = dtC.Rows[0]["AppType"].ToString();

                DataTable dt111sec = ExecuteMe.Select("select SUBSTRING_INDEX(Section_ID,'#',-1) from section_master where Student_ID='" + Session["Student_ID"].ToString() + "'", "Student");
                if (dt111sec.Rows.Count > 0)
                {
                    sec = dt111sec.Rows[0][0].ToString();
                }
                DataTable dtSM = ExecuteMe.Select("SELECT * FROM student_master WHERE Student_ID='" + Student_ID + "'", "Student");
                if (StoredOrot == "No")
                {

                    if (apprequired == "R")
                    {
                        DataTable dtCheck = ExecuteMe.Select("SELECT * FROM gla_student_management.student_payment_details WHERE Student_ID='" + Student_ID + "' AND `Session`='" + session + "' and Semester='" + sem + "'", "Attendance");
                        if (dtCheck.Rows.Count > 0)
                        {
                            query = "update student_payment_details set RegisterOn=now(),RegisterFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',ABCId='" + r.ABCID + "',AntiRaggingRefNo='" + r.AntiRaggingRefNo + "' where Student_ID='" + Student_ID + "' And Session='" + session + "' And Semester='" + sem + "'";
                        }
                        else
                        {
                            query = "insert into student_payment_details (Student_ID,Session,AddSession,Main,Course,Semester,Name,FatherName,MobS,MobF,Gender,AcadBal,ModiAcad,HostBal,ModiHost,MessBal,ModiMess,BusBal,ModiBus,RegisterOn,RegisterFrom,ABCId,AntiRaggingRefNo) values ('" + Student_ID + "','" + session + "','" + dtSM.Rows[0]["Session"].ToString() + "','" + main + "','" + tag + "','" + sem + "','" + dtSM.Rows[0]["Student_FName"].ToString() + "','" + dtSM.Rows[0]["Father_Name"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Student"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Father"].ToString() + "','" + dtSM.Rows[0]["Gender"].ToString() + "',0,0,0,0,0,0,0,0,now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + r.ABCID + "','" + r.AntiRaggingRefNo + "')";
                        }
                    }
                    else
                    {
                        DataTable dtCheck = ExecuteMe.Select("SELECT * FROM gla_student_management.student_payment_details WHERE Student_ID='" + Student_ID + "' AND `Session`='" + session + "' and Semester='" + sem + "'", "Attendance");
                        if (dtCheck.Rows.Count > 0)
                        {
                            query = "update student_payment_details set RegisterOn=now(),RegisterFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',ABCId='" + r.ABCID + "',AntiRaggingRefNo='" + r.AntiRaggingRefNo + "' where Student_ID='" + Student_ID + "' And Session='" + session + "' And Semester='" + sem + "'";
                        }
                        else
                        {
                            query = "insert into student_payment_details (Student_ID,Session,AddSession,Main,Course,Semester,Name,FatherName,MobS,MobF,Gender,AcadBal,ModiAcad,HostBal,ModiHost,MessBal,ModiMess,BusBal,ModiBus,RegisterOn,RegisterFrom,ApprovedOn,ApprovedBy,ApprovedFrom,ABCId,AntiRaggingRefNo) values ('" + Student_ID + "','" + session + "','" + dtSM.Rows[0]["Session"].ToString() + "','" + main + "','" + tag + "','" + sem + "','" + dtSM.Rows[0]["Student_FName"].ToString() + "','" + dtSM.Rows[0]["Father_Name"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Student"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Father"].ToString() + "','" + dtSM.Rows[0]["Gender"].ToString() + "',0,0,0,0,0,0,0,0,now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "',now(),'AutoApproval#AutoApproval','" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + r.ABCID + "','" + r.AntiRaggingRefNo + "')";
                        }
                    }
                }
                else
                {
                    if (apprequired == "R")
                    {
                        query = "update student_payment_details set RegisterOn=now(),RegisterFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',ABCId='" + r.ABCID + "',AntiRaggingRefNo='" + r.AntiRaggingRefNo + "' where Student_ID='" + Student_ID + "' And Session='" + session + "' And Semester='" + sem + "'";
                    }
                    else
                    {
                        query = "update student_payment_details set RegisterOn=now(),RegisterFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',ApprovedOn=now(),ApprovedBy='AutoApproval#AutoApproval',ApprovedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',ABCId='" + r.ABCID + "',AntiRaggingRefNo='" + r.AntiRaggingRefNo + "' where Student_ID='" + Student_ID + "' And Session='" + session + "' And Semester='" + sem + "'";
                    }
                }
                DataTable dtP = ExecuteMe.Select(query, "Student");

                query = "select * from registrations where ID='" + Student_ID + "'";
                DataTable dtnp_1 = ExecuteMe.Select(query, "Student");

                if (dtnp_1.Rows.Count > 0)
                {
                    if (apprequired == "R")
                    {
                        query = "update registrations set SubmitOn=now() where ID='" + Student_ID + "'";
                    }
                    else
                    {
                        query = "update registrations set SubmitOn=now(),AppOn=DATE_FORMAT(now(),'%b %d,%y'),AppBy=DATE_FORMAT(now(),'%m/%d/%Y'),RegOn=now() where ID='" + Student_ID + "'";
                    }
                    DataTable dtnp_ = ExecuteMe.Select(query, "Student");
                }
                else
                {
                    DataTable dtY = ExecuteMe.Select("SELECT MyYear FROM semtocourse WHERE Course_Code='" + cou + "' AND Semester='" + sem + "' ", "Student");
                    string myyr = dtY.Rows[0][0].ToString();

                    if (apprequired == "R")
                    {
                        query = "insert into registrations (Main,Course,Semester,Section,ID,Name,FatherName,Gender,SubmitOn,MobS,MobF) values ('" + main + "','" + tag + "','" + myyr + "','" + sec + "','" + Student_ID + "','" + dtSM.Rows[0]["Student_FName"].ToString() + "','" + dtSM.Rows[0]["Father_Name"].ToString() + "','" + dtSM.Rows[0]["Gender"].ToString() + "',now(),'" + dtSM.Rows[0]["Corr_Mob_Student"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Father"].ToString() + "')";
                    }
                    else
                    {
                        query = "insert into registrations (Main,Course,Semester,Section,ID,Name,FatherName,Gender,SubmitOn,MobS,MobF,AppOn,AppBy,RegOn) values ('" + main + "','" + tag + "','" + myyr + "','" + sec + "','" + Student_ID + "','" + dtSM.Rows[0]["Student_FName"].ToString() + "','" + dtSM.Rows[0]["Father_Name"].ToString() + "','" + dtSM.Rows[0]["Gender"].ToString() + "',now(),'" + dtSM.Rows[0]["Corr_Mob_Student"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Father"].ToString() + "',DATE_FORMAT(now(),'%b %d,%y'),DATE_FORMAT(now(),'%m/%d/%Y'),now())";
                    }
                    DataTable dtnp_ = ExecuteMe.Select(query, "Student");
                }
                query = "update student_login set Status = 'YES',Done_On=now() where User_ID = '" + Session["Student_RNO"].ToString() + "'";
                DataTable dt2 = ExecuteMe.Select(query, "Student");
                if (TempData["Specelization"].ToString().Equals("YES"))
                {
                    string[] val = r.SpelizationValue.Substring(0, (r.SpelizationValue.Length - 1)).Split('#');
                    string[] txt = r.SpelizationText.Substring(0, (r.SpelizationText.Length - 1)).Split('#');
                    for (int i = 0; i < val.Length; i++)
                    {
                        DataTable dtnp = ExecuteMe.Select("insert into registrationaddonsdetails (Type,Session,Category,Course_Code,Semester,Student_ID,`Values`,UpdatedOn,UpdatedFrom) values ('Specialization','" + session + "','" + txt[i] + "','" + cou + "','" + sem + "','" + Session["Student_ID"].ToString() + "','" + val[i] + "',now(),'" + Request.UserHostAddress + "')", "Student");
                    }
                }
                if (TempData["TraningVisible"].ToString().Equals("YES"))
                {
                    string ins = "insert into registrationaddonsdetails (Type,Session,Category,Course_Code,Semester,Student_ID,`Values`,UpdatedOn,UpdatedFrom,Extra1,Extra2,Extra3,Extra4,Extra5,Extra6,ExtraD1,ExtraD2) values ('Training Certificate','" + session + "','Training Certificate','" + cou + "','" + sem + "','" + Session["Student_ID"].ToString() + "','" + r.CompanyDomain + "',now(),'" + Request.UserHostAddress + "','" + Export.ToTitle(r.ProjectTitle) + "','" + Export.ToTitle(r.CompanyName.Trim()) + "','" + r.CompanyAddress.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim().ToUpper() + "','" + Export.ToTitle(r.ContactPerson.Trim()) + "','" + r.ContactEmail.Trim().ToLower() + "','" + r.ContactNumber.Trim() + "','" + Convert.ToDateTime(r.TFrom).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(r.TTo).ToString("yyyy-MM-dd") + "')";
                    ExecuteMe.DeleteInsertUpdate(ins, "Student");
                }
                ExecuteMe.DeleteInsertUpdate("insert into update_logs (Session,SystemType,UserType,UserId,ActionType,UpdatedOn,UpdatedBy,UpdatedByName) values   ('" + session + "','Attendance','Student','" + Session["Student_ID"].ToString() + "','Registration',now(),'" + Session["Student_ID"].ToString() + "','Self');", "Student");
                send = Export.EncryptWithoutHour("ServiceMyNewSemesterRegistrationService");
                if (apprequired == "NR")
                {
                    send = Export.EncryptWithoutHour("ServiceMyNewSemesterRegistrationSuccessfullyService");
                }

                if (TempData["PlacementConsent"].ToString().Equals("YES") && r.feedbackStudents != null && r.feedbackStudents?.Count > 0)
                {
                    string[] s = Session["Details"].ToString().Split('#');
                    string semType = string.Empty;
                    DataTable dtS = ExecuteMe.Select("SELECT MySemType FROM semtocourse WHERE Course_Code='" + s[3] + "' AND Semester='" + s[2] + "'", "Student");
                    if (dtS.Rows.Count > 0)
                    {
                        semType = dtS.Rows[0][0].ToString();
                    }
                    string insert = "insert into extra_feedbackresultsnew (Student_ID,Session,FeedbackCode,FeedbackName,Semester,MSemType,QId,Question,Points,Marking,GroupName,MaxPoint,DoneOn,DoneFrom,DoneBy,CourseCode) VALUES ";
                    foreach (FeedbackStudentM feedbackHead in r.feedbackStudents)
                    {
                        insert = insert + "('" + Session["Student_ID"].ToString() + "','" + Session[Application.AMS.ToString()] + "','" + feedbackHead.FeedbaclId + "','" + feedbackHead.FeedbackName + "','" + s[2] + "','" + semType + "','" + feedbackHead.id + "','" + HttpUtility.HtmlDecode(feedbackHead.Question) + "','-1','" + feedbackHead.Answer + "','" + feedbackHead.GroupName + "','" + feedbackHead.MaxPoint + "',now(),'" + Request.UserHostAddress + "#" + r.PlacementConsent + "','" + Session["Student_RNO"].ToString() + "'," + s[3] + "),";

                    }
                    ExecuteMe.DeleteInsertUpdate((insert.Substring(0, insert.Length - 1)), "Student");
                }

                ExecuteMe.DeleteInsertUpdate("UPDATE student_semester SET IsCampusPlacementRequired='" + r.PlacementConsent + "',ABCId='" + r.ABCID + "',IsDisability='" + r.IsDisability + "' WHERE Student_ID=" + Student_ID, "Student");
            }
            return Content(send);
        }

        [HttpPost]
        public ActionResult AddRelativeStuding(RelativeStudyDetails reld)
        {
            string Message = "Sorry! Invalid Data Found.", Status = "Error";
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            if (reld.Category == "Relative Student Details")
            {
                DataTable dataTable = ExecuteMe.Select($"SELECT * FROM student_other_details_categorywise WHERE Student_ID='{Session["Student_ID"]}' AND Category='Relative Student Details' AND RelativeName='{reld.Name}' AND RelativeFatherName='{reld.FatherName}'", "Student");
                if (dataTable.Rows.Count > 0)
                {
                    Message = "Relative Student Details Already Exist";
                    Status = "Error";
                    return Json(new { Message = Message, Status = Status });
                }
                ExecuteMe.DeleteInsertUpdate($"INSERT into student_other_details_categorywise(Student_ID,Category,RelativeName,RelativeFatherName,RelativeContactNo,RelativeCourseCode,RelativeCourseName,SubmittedOn,SubmittedBy,SubmittedFrom) VALUES ('{Session["Student_ID"]}','Relative Student Details','{reld.Name}','{reld.FatherName}','{reld.ContactNo}',{reld.CourseCode},'{reld.Tag}',now(),'{Session["Student_RNO"]}','{Request.UserHostAddress}')");
                Message = "Relative Students Details Added Successfully";
                Status = "Success";
            }
            if (reld.Category == "Delete Relative Student Details")
            {
                ExecuteMe.DeleteInsertUpdate($"Delete FROM student_other_details_categorywise WHERE Id='{reld.Id}'", "Student");
                Message = "Relative Students Details Deleted Successfully";
                Status = "Success";
            }
            if (reld.Category == "Validate University Roll No")
            {
                DataTable dt = ExecuteMe.Select($"SELECT MRollNo,Student_FName,Tag FROM gla_student_management.student_master A,gla_student_management.student_semester B,gla_student_management.course C WHERE A.Student_ID=B.Student_ID AND B.Course_Code=C.`Code` AND MRollNo='{reld.Id}' AND B.Semester='PO' AND Student_FName='{Session["Student_Name"].ToString()}'", "Student");
                if (dt.Rows.Count == 0)
                {
                    Message = "Sorry! Mentioned University Roll Number Details Not Found or Missed Match";
                    Status = "Error";
                }
                else
                {
                    DataTable dataTable = ExecuteMe.Select($"SELECT * FROM student_other_details_categorywise WHERE Student_ID='{Session["Student_ID"]}' AND Category='Alumni Details' AND AlumniUniversityRollNo='{reld.Id}' ", "Student");
                    if (dataTable.Rows.Count > 0)
                    {
                        Message = "Alumni Details Already Exist";
                        Status = "Error";
                        return Json(new { Message = Message, Status = Status });
                    }

                    ExecuteMe.DeleteInsertUpdate($"INSERT into student_other_details_categorywise(Student_ID,Category,AlumniName,AlumniUniversityRollNo,AlumniCourse,SubmittedOn,SubmittedBy,SubmittedFrom) VALUES ('{Session["Student_ID"]}','Alumni Details','{dt.Rows[0]["Student_FName"]}','{dt.Rows[0]["MRollNo"]}','{dt.Rows[0]["Tag"]}',now(),'{Session["Student_RNO"]}','{Request.UserHostAddress}')");

                    Message = "Alumni Details Added Successfully";
                    Status = "Success";
                }

            }

            return Json(new { Message = Message, Status = Status, AlumniDetails = reld });
        }

        [HttpPost]
        public ActionResult GetRelativeStuding()
        {
            string Message = "Sorry! Invalid Data Found.", Status = "Error";
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<RelativeStudyDetails> list = Export.GetRelativeStudentsDetails();
            Status = "Success";
            return Json(new { Message = Message, Status = Status, list = list });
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
        public bool CheckIP(string myIP, bool LockHostel, bool LockWeb)
        {
            string[] splt = myIP.Split('.');
            {
                if (splt[0] == "172")
                {
                    if (LockHostel)
                    {
                        DataTable dtempsub1 = ExecuteMe.Select("Select * from hostelIP where IPAddress like '" + splt[0] + "." + splt[1] + "." + splt[2] + ".%'", "Student");
                        if (dtempsub1.Rows.Count > 0)
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    if (LockWeb)
                    {
                        return true;
                    }
                }
            }

            return false;
        }


        public ActionResult SerachEmployee()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("SearchEmployee"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult GetDepartment()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<string> list = new List<string>();
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT santioneddeptt from emp_master WHERE `status`='ACTIVE' AND staff_type='TEACHING' ORDER BY santioneddeptt", "Salary");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(dt.Rows[i]["santioneddeptt"].ToString());
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SearchEmployee(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<SearchEmp> list = new List<SearchEmp>();
            if (dd.Text.Contains("'") || dd.Text.Contains("=") || dd.Value.Contains("'") || dd.Value.Contains("="))
            {
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            string query = "SELECT employee_code,first_name,deisgnation,santioneddeptt,emailid,last_name 'Roomno' from emp_master WHERE `status`='ACTIVE' AND staff_type='TEACHING' and TRUE ";
            if (dd.Text != null)
            {
                query += " and first_name like '" + '%' + dd.Text + '%' + "'";
            }
            if (dd.Value != null)
            {
                query += " and santioneddeptt='" + dd.Value + "'";
            }
            query += " ORDER BY first_name";
            DataTable dt = ExecuteMe.Select(query, "Salary");

            string baseurl = "glau.com:8088";
            DataTable baseurltab = Session["Base"] as DataTable;
            DataRow[] DR = baseurltab.Select("Tag = 'BaseUrlPayroll'");
            if (DR.Length > 0)
            {
                baseurl = DR[0][1].ToString();
            }
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new SearchEmp
                {
                    Department = Export.ToTitle(dt.Rows[i]["santioneddeptt"].ToString()),
                    EmpCode = baseurl + "/assets/profiles/" + dt.Rows[i]["employee_code"].ToString() + ".jpg",
                    Name = Export.ToTitle(dt.Rows[i]["first_name"].ToString()),
                    Email = dt.Rows[i]["emailid"].ToString(),
                    RommNo = dt.Rows[i]["Roomno"].ToString(),
                    Designation = Export.ToTitle(dt.Rows[i]["deisgnation"].ToString()),
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OtherExam()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult GetExamName()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            DataTable dt = ExecuteMe.Select("SELECT Text,SubText FROM othervalues WHERE Type='OtherExamination' order by Text", "Student");
            List<DropdownTextValue> list = new List<DropdownTextValue>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new DropdownTextValue
                {
                    Text = dt.Rows[i]["Text"].ToString(),
                    Value = dt.Rows[i]["SubText"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SubmitExam(otherExamM oo)
        {
            string id = "0";
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            try
            {
                string examDt = Convert.ToDateTime(oo.ExamDate).ToString("yyyy-MM-dd");
                DataTable dtM = ExecuteMe.Select("select * from tbl_otherexamination where ExamCategory='" + oo.ExamType + "' and ExamName='" + oo.ExamName + "' and ExamDate='" + examDt + "' and RollNumber='" + Session["Student_RNO"].ToString() + "'", "Student");
                if (dtM.Rows.Count == 0)
                {

                    string[] ss = Session["Details"].ToString().Split('#');
                    if (oo.ResultSt.Equals("Declared"))
                    {
                        string resultDt = Convert.ToDateTime(oo.ResultDeclaredDate).ToString("yyyy-MM-dd");
                        ExecuteMe.DeleteInsertUpdate("INSERT INTO tbl_otherexamination(Session,RollNumber,StudentID,Semester,ExamCategory,ExamName,Description,ResultStatus,ExamDate,ResultDeclaredOn,Percentage,`Rank`,SubmitedOn,SubmitedFrom,Name,Course) VALUES('" + Convert.ToDateTime(oo.ExamDate).ToString("yyyy") + "','" + Session["Student_RNO"].ToString() + "','" + Session["Student_ID"].ToString() + "','" + ss[2] + "','" + oo.ExamType + "','" + oo.ExamName + "','" + oo.description.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + oo.ResultSt + "','" + examDt + "','" + resultDt + "','" + oo.Percentage + "','" + Convert.ToInt32(oo.Rank) + "',now(),'" + Request.UserHostAddress + "','" + Session["Student_Name"].ToString() + "','" + Session["Tag"].ToString().Split(':')[0].TrimEnd() + "')", "Student");
                        DataTable dtId = ExecuteMe.Select("SELECT Id FROM tbl_otherexamination WHERE StudentID='" + Session["Student_ID"].ToString() + "' AND ExamDate='" + examDt + "'", "Student");
                        if (dtId.Rows.Count > 0)
                        {
                            id = dtId.Rows[0][0].ToString();

                        }
                    }
                    else
                    {
                        ExecuteMe.DeleteInsertUpdate("INSERT INTO tbl_otherexamination(Session,RollNumber,StudentID,Semester,ExamCategory,ExamName,Description,ResultStatus,ExamDate,SubmitedOn,SubmitedFrom,Name,Course) VALUES('" + Convert.ToDateTime(oo.ExamDate).ToString("yyyy") + "','" + Session["Student_RNO"].ToString() + "','" + Session["Student_ID"].ToString() + "','" + ss[2] + "','" + oo.ExamType + "','" + oo.ExamName + "','" + oo.description.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + oo.ResultSt + "','" + examDt + "',now(),'" + Request.UserHostAddress + "','" + Session["Student_Name"].ToString() + "','" + Session["Tag"].ToString().Split(':')[0].TrimEnd() + "')", "Student");
                    }
                    return Content("Examination Details Successfully Submited#" + id);
                }
                else
                {
                    return Content("Alert", "Sorry !! This Record Already Submitted");
                }
            }
            catch (Exception ex)
            {
                string s = ex.ToString();
                return Content("Sorry !! Some Problem Occured.Please Try Again");
            }
        }

        [HttpPost]
        public ActionResult GetOtherExamDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt31 = Session["Base"] as DataTable;
            DataRow[] DRS = dt31.Select("Tag='BaseUrlAttendance'");
            string add = "";
            if (DRS.Length > 0)
            {
                add = DRS[0]["Site"].ToString();
            }

            DataTable dt = ExecuteMe.Select("SELECT EID,StudentID,Remark,Id,ExamCategory,ExamName,Description,ResultStatus,DATE_FORMAT(ExamDate,'%d.%m.%Y') 'ExamDate',DATE_FORMAT(ResultDeclaredOn,'%d.%m.%Y') 'ResultDt',Percentage,`Rank`,ApprovedStatus FROM tbl_otherexamination where RollNumber='" + Session["Student_RNO"].ToString() + "' order by SubmitedOn DESC", "Student");
            List<otherExamM> list = new List<otherExamM>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new otherExamM
                {
                    description = dt.Rows[i]["Description"].ToString(),
                    ExamType = dt.Rows[i]["ExamCategory"].ToString(),
                    ExamName = dt.Rows[i]["ExamName"].ToString(),
                    ResultSt = dt.Rows[i]["ResultStatus"].ToString(),
                    ExamDate = dt.Rows[i]["ExamDate"].ToString(),
                    ResultDeclaredDate = dt.Rows[i]["ResultDt"].ToString(),
                    Percentage = dt.Rows[i]["Percentage"].ToString(),
                    Rank = dt.Rows[i]["Rank"].ToString(),
                    Id = dt.Rows[i]["Id"].ToString(),
                    StudentId = dt.Rows[i]["StudentID"].ToString(),
                    AppSt = dt.Rows[i]["ApprovedStatus"].ToString(),
                    Remark = dt.Rows[i]["Remark"].ToString(),
                    EID = add + "/Students/Achievements/" + dt.Rows[i]["EID"].ToString() + ".pdf",
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateOtherExamDetails(otherExamM ee)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string rd = Convert.ToDateTime(ee.ResultDeclaredDate).ToString("yyyy-MM-dd");
            ExecuteMe.DeleteInsertUpdate("UPDATE tbl_otherexamination SET ResultStatus='Declared',ResultDeclaredOn='" + rd + "',Percentage='" + ee.Percentage + "',`Rank`='" + ee.Rank + "' WHERE Id='" + ee.Id + "'", "Student");
            return Content("Examination Details Updated Successfully");
        }

        [HttpPost]

        public ActionResult LoadNoTificationMessage()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<NoticeM> listM = new List<NoticeM>();
            DataTable dt = ExecuteMe.Select("SELECT Type,Message,DATE_FORMAT(MessageOn,'%h:%i %p | %d.%b.%Y') 'On' FROM notice_logs_external WHERE UniversityRollNo='" + Session["Student_RNO"].ToString() + "' AND SeenStatus=0 ORDER BY MessageOn DESC", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listM.Add(new NoticeM
                {
                    Caption = dt.Rows[i]["Type"].ToString(),
                    Message = dt.Rows[i]["Message"].ToString(),
                    Start = dt.Rows[i]["On"].ToString(),
                });
            }

            List<EventCalender> listE = new List<EventCalender>();
            DataTable dtE = ExecuteMe.Select("SELECT Caption,Message,Department,Venue,EventType,DATE_FORMAT(StartOn,'%d.%m.%Y') 'Start',DATE_FORMAT(ExpireOn,'%d.%m.%Y') 'End',RelatedPersonName,B.emailid FROM event_calendar A,salary_management.emp_master B WHERE A.RelatedPersonID=B.employee_code AND A.`Session`='" + Session[Application.AMS.ToString()] + "' AND ExpireOn>=NOW()", "Student");
            for (int i = 0; i < dtE.Rows.Count; i++)
            {
                listE.Add(new EventCalender
                {
                    Caption = dtE.Rows[i]["Caption"].ToString(),
                    Message = dtE.Rows[i]["Message"].ToString(),
                    Department = Export.ToTitle(dtE.Rows[i]["Department"].ToString()),
                    Venue = Export.ToTitle(dtE.Rows[i]["Venue"].ToString()),
                    EventType = dtE.Rows[i]["EventType"].ToString(),
                    Start = dtE.Rows[i]["Start"].ToString(),
                    End = dtE.Rows[i]["End"].ToString(),
                    RelatedPN = dtE.Rows[i]["RelatedPersonName"].ToString(),
                    RelatedPE = dtE.Rows[i]["emailid"].ToString(),
                });
            }

            int UFM = 0, YB = 0, summer = 0, Backlock = 0, PB = 0;
            if (Session["AddType"].ToString() == "Old")
            {
                DataTable DSU = ExecuteMe.Select("SELECT UFMCount,YBCount,SummerCount,FYearBack+SYearBack+TYearBack+LYearBack 'BackLock' FROM student_master_exam WHERE Student_ID='" + Session["Student_ID"].ToString() + "'", "Exam");
                if (DSU.Rows.Count > 0)
                {
                    UFM = Convert.ToInt32(DSU.Rows[0][0].ToString());
                    YB = Convert.ToInt32(DSU.Rows[0][1].ToString());
                    summer = Convert.ToInt32(DSU.Rows[0][2].ToString());
                    Backlock = Convert.ToInt32(DSU.Rows[0][3].ToString());
                }

                DataTable DPB = ExecuteMe.Select("Select Type,DoneOn as 'On',Decision from student_external_activities where RollNo='" + Session["Student_RNO"].ToString() + "' And ActivityType='Proctorial' ORDER BY UpdatedOn;", "Attendance");
                if (DPB.Rows.Count > 0)
                {
                    PB = Convert.ToInt32(DPB.Rows.Count);
                }
            }
            List<BackSummerPbUfm> listP = new List<BackSummerPbUfm>();
            listP.Add(new BackSummerPbUfm
            {
                BackLock = Backlock,
                PB = PB,
                Summer = summer,
                UFM = UFM,
                YB = YB,
            });
            List<NoticeP> listPcd = new List<NoticeP>();
            string query = "SELECT Caption,Type,Message,DATE_FORMAT(MessageOn,'%d.%m.%Y')  MsgOn,Session FROM `notice_logs_external` WHERE ComeFrom='Placement' and UniversityRollNo='" + Session["Student_RNO"].ToString() + "'";
            DataTable dtp = ExecuteMe.Select(query, "Attendance");
            if (dtp.Rows.Count > 0)
            {
                for (int i = 0; i < dtp.Rows.Count; i++)
                {
                    listPcd.Add(new NoticeP
                    {
                        Caption = dtp.Rows[i]["Caption"].ToString(),
                        Message = dtp.Rows[i]["Message"].ToString(),
                        MessageOn = dtp.Rows[i]["MsgOn"].ToString(),
                        Session = dtp.Rows[i]["Session"].ToString(),
                        NotiType = dtp.Rows[i]["Type"].ToString()
                    });
                }
            }
            List<forumList> listForum = new List<forumList>();

            DataTable dtf = ExecuteMe.Select("Select T.* from (SELECT * FROM ( SELECT DISTINCT C.ReferenceNo, C.ResponseType, C.Category,C.Discription, C.SubjectName, C.Module, C.Topic, C.Title, C.SubmittedOn AS 'PostedOn', C.SubmittedBy AS 'PostedBy', DATE_FORMAT(C.StartDate, '%d.%m.%y') AS 'StartDate', DATE_FORMAT(C.EndDate, '%d.%m.%y') AS 'EndDate' FROM `subject_forum_courses` A, student_batch B, subject_forum_summary C WHERE A.BatchId = B.Batch_ID AND A.RefNo = C.ReferenceNo AND B.Student_ID = '" + Session["Student_ID"].ToString() + "' ) Z LEFT JOIN ( SELECT DISTINCT A.ReferenceNo as ReferenceNo2 , CASE WHEN enddate < CURDATE() THEN 'Expired' WHEN startdate > CURDATE() THEN 'Upcoming' ELSE 'Active' END AS status1 FROM subject_forum_summary A, subject_forum_courses B WHERE A.ReferenceNo = B.RefNo AND A.SubjectCode = B.SubjectCode  ) X ON Z.ReferenceNo = X.ReferenceNo2) T where T.status1='Active' ");
            if (dtf.Rows.Count > 0)
            {
                for (int i = 0; i < dtf.Rows.Count; i++)
                {
                    listForum.Add(new forumList
                    {
                        category = dtf.Rows[i]["Category"].ToString(),
                        endDate = dtf.Rows[i]["EndDate"].ToString(),
                        postedBy = dtf.Rows[i]["PostedBy"].ToString(),
                        postedOn = dtf.Rows[i]["PostedOn"].ToString(),
                        status1 = dtf.Rows[i]["status1"].ToString(),
                        subjectName = dtf.Rows[i]["SubjectName"].ToString(),
                        title = dtf.Rows[i]["Title"].ToString(),
                        discription = dtf.Rows[i]["Discription"].ToString(),
                    });
                }
            }

            return Json(new { lm = listM, le = listE, lp = listP, pct = listPcd, listForum = listForum }, JsonRequestBehavior.DenyGet);
        }
        //public ActionResult LoadNoTificationMessage()
        //{
        //    if (Session["Student_Name"] == null)
        //    {
        //        return null;
        //    }


        //    List<NoticeM> listM = new List<NoticeM>();
        //    DataTable dt = ExecuteMe.Select("SELECT Type,Message,DATE_FORMAT(MessageOn,'%h:%i %p | %d.%b.%Y') 'On' FROM notice_logs_external WHERE UniversityRollNo='" + Session["Student_RNO"].ToString() + "' AND SeenStatus=0 ORDER BY MessageOn DESC", "Student");
        //    for (int i = 0; i < dt.Rows.Count; i++)
        //    {
        //        listM.Add(new NoticeM
        //        {
        //            Caption = dt.Rows[i]["Type"].ToString(),
        //            Message = dt.Rows[i]["Message"].ToString(),
        //            Start = dt.Rows[i]["On"].ToString(),
        //        });
        //    }

        //    List<EventCalender> listE = new List<EventCalender>();
        //    DataTable dtE = ExecuteMe.Select("SELECT Caption,Message,Department,Venue,EventType,DATE_FORMAT(StartOn,'%d.%m.%Y') 'Start',DATE_FORMAT(ExpireOn,'%d.%m.%Y') 'End',RelatedPersonName,B.emailid FROM event_calendar A,salary_management.emp_master B WHERE A.RelatedPersonID=B.employee_code AND A.`Session`='" + Session[Application.AMS.ToString()] + "' AND ExpireOn>=NOW()", "Student");
        //    for (int i = 0; i < dtE.Rows.Count; i++)
        //    {
        //        listE.Add(new EventCalender
        //        {
        //            Caption = dtE.Rows[i]["Caption"].ToString(),
        //            Message = dtE.Rows[i]["Message"].ToString(),
        //            Department = Export.ToTitle(dtE.Rows[i]["Department"].ToString()),
        //            Venue = Export.ToTitle(dtE.Rows[i]["Venue"].ToString()),
        //            EventType = dtE.Rows[i]["EventType"].ToString(),
        //            Start = dtE.Rows[i]["Start"].ToString(),
        //            End = dtE.Rows[i]["End"].ToString(),
        //            RelatedPN = dtE.Rows[i]["RelatedPersonName"].ToString(),
        //            RelatedPE = dtE.Rows[i]["emailid"].ToString(),
        //        });
        //    }

        //    int UFM = 0, YB = 0, summer = 0, Backlock = 0, PB = 0;
        //    if (Session["AddType"].ToString() == "Old")
        //    {
        //        DataTable DSU = ExecuteMe.Select("SELECT UFMCount,YBCount,SummerCount,FYearBack+SYearBack+TYearBack+LYearBack 'BackLock' FROM student_master_exam WHERE Student_ID='" + Session["Student_ID"].ToString() + "'", "Exam");
        //        if (DSU.Rows.Count > 0)
        //        {
        //            UFM = Convert.ToInt32(DSU.Rows[0][0].ToString());
        //            YB = Convert.ToInt32(DSU.Rows[0][1].ToString());
        //            summer = Convert.ToInt32(DSU.Rows[0][2].ToString());
        //            Backlock = Convert.ToInt32(DSU.Rows[0][3].ToString());
        //        }

        //        DataTable DPB = ExecuteMe.Select("Select Type,DoneOn as 'On',Decision from student_external_activities where RollNo='" + Session["Student_RNO"].ToString() + "' And ActivityType='Proctorial' ORDER BY UpdatedOn;", "Attendance");
        //        if (DPB.Rows.Count > 0)
        //        {
        //            PB = Convert.ToInt32(DPB.Rows.Count);
        //        }
        //    }
        //    List<BackSummerPbUfm> listP = new List<BackSummerPbUfm>();
        //    listP.Add(new BackSummerPbUfm
        //    {
        //        BackLock = Backlock,
        //        PB = PB,
        //        Summer = summer,
        //        UFM = UFM,
        //        YB = YB,
        //    });

        //    return Json(new { lm = listM, le = listE, lp = listP }, JsonRequestBehavior.DenyGet);
        //}

        public ActionResult Placement()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult GetPlacementRecord()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("Select A.ResultDeclaredOn,A.ResultRequired,A.`Status`, SUBSTRING_INDEX(B.`Session`,'-',1) 'Session',B.ReferenceNo,A.RecuitmentType,B.CompanyName,B.CompanyId,RelativePersonName,DATE_FORMAT(VisitFrom,'%d.%m.%Y') 'On',IF(RoundText='Selected',IF(PublishStatus='Published',RoundText,'Final Round'),RoundText) 'Round',RoundNo from placement_management.recruitment_approval_summary A, placement_management.recruitment_approval_participants B where A.ReferenceNo=B.ReferenceNo And A.`Status` in ('Pending','Approved') And  Student_ID='" + Session["Student_ID"].ToString() + "' And A.ResultRequired='Yes' And A.RecuitmentType!='Internship' ORDER BY VisitFrom DESC", "Placement");
            List<PlacementRecord> list = new List<PlacementRecord>();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                PlacementRecord pR = new PlacementRecord();
                DataTable dt2 = ExecuteMe.Select("SELECT RoundName,RoundNo FROM recruitment_approval_rounds WHERE ReferenceNo='" + dt.Rows[i]["ReferenceNo"].ToString() + "' order By RoundNo", "Placement");
                pR.GoRoundName = dt.Rows[i]["Round"].ToString();
                int round = 0;

                if (dt.Rows[i]["RoundNo"].ToString() == "99" && dt.Rows[i]["ResultDeclaredOn"].ToString() != "" && dt.Rows[i]["ResultRequired"].ToString() == "Yes" && dt.Rows[i]["Status"].ToString() == "Approved")
                {
                    round = Convert.ToInt32(dt.Rows[i]["RoundNo"].ToString() + "9");
                }

                else
                {
                    round = Convert.ToInt32(dt.Rows[i]["RoundNo"].ToString());
                }
                pR.Enc = Export.Encrypt(Session["Student_ID"].ToString() + "$" + dt.Rows[i]["ReferenceNo"].ToString());
                pR.GoRoundNo = round;
                pR.CompanyName = dt.Rows[i]["CompanyName"].ToString();
                pR.CompanyId = dt.Rows[i]["CompanyId"].ToString();
                pR.RelativePerson = dt.Rows[i]["RelativePersonName"].ToString();
                pR.Date = dt.Rows[i]["On"].ToString();
                pR.RefNo = dt.Rows[i]["ReferenceNo"].ToString();
                pR.Session = dt.Rows[i]["Session"].ToString();

                List<PlacementRound> pRou = new List<PlacementRound>();
                for (int j = 0; j < dt2.Rows.Count; j++)
                {
                    pRou.Add(new PlacementRound
                    {
                        RoundName = dt2.Rows[j]["RoundName"].ToString(),
                        RoundNo = Convert.ToInt32(dt2.Rows[j]["RoundNo"].ToString()),
                    });
                }
                pR.Round = pRou;

                list.Add(pR);
            }

            List<object> list2 = new List<object>();
            DataTable dt3 = ExecuteMe.Select(" SELECT AA.*,BB.emailid FROM (SELECT B.CompanyName,B.AttendanceCriteria,DATE_FORMAT(B.VisitFrom,'%d.%m.%Y') 'VisitedDate',IF(DATEDIFF(B.VisitFrom,DATE(NOW()))<0,'Completed','Upcoming') 'Status',B.RelativePersonName,GROUP_CONCAT(A.Course_Name) 'Course',B.RelativePersonID,B.`Session` FROM recruitment_approval_courses A,recruitment_approval_summary B WHERE A.ReferenceNo=B.ReferenceNo AND YEAR(B.VisitFrom)>=2019 GROUP BY A.ReferenceNo) AA,salary_management.emp_master BB WHERE AA.RelativePersonID=BB.employee_code", "Placement");
            for (int i = 0; i < dt3.Rows.Count; i++)
            {
                list2.Add(new
                {
                    CompanyName = dt3.Rows[i]["CompanyName"],
                    Name = dt3.Rows[i]["RelativePersonName"],
                    Email = dt3.Rows[i]["emailid"],
                    Date = dt3.Rows[i]["VisitedDate"],
                    Criteria = dt3.Rows[i]["AttendanceCriteria"],
                    Course = dt3.Rows[i]["Course"],
                    Status = dt3.Rows[i]["Status"],
                    Session = dt3.Rows[i]["Session"],
                });
            }
            //return Json(new { mlist = list, plist = list2 }, JsonRequestBehavior.DenyGet);

            var jsonResult = Json(new { mlist = list, plist = list2 }, JsonRequestBehavior.DenyGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public ActionResult GetAlumni(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("Select Year_Of_Passing,Tag,`Name`,Work_Email from alumni_management.company_list A, alumni_management.alumni_master B where A.Company_id=" + dd.Text + " And B.Work_Org is not NULL And A.Company_name=B.Work_Org  And B.Work_Org is not NULL And LENGTH(IFNULL(Work_Email,''))>5 And CAST(Year_Of_Passing as UNSIGNED)<" + dd.Value + "  ORDER BY CAST(Year_Of_Passing as UNSIGNED) DESC,Tag,Name ", "Student");
            List<Alumni> list = new List<Alumni>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new Alumni
                {
                    Course = dt.Rows[i]["Tag"].ToString(),
                    Email = dt.Rows[i]["Work_Email"].ToString(),
                    Name = dt.Rows[i]["Name"].ToString(),
                    YOP = dt.Rows[i]["Year_Of_Passing"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        public ActionResult Prep()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult GetPrepDropdown()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<PrepBasic> list = new List<PrepBasic>();
            DataTable dt = ExecuteMe.Select("SELECT A.`Session`,A.Semester,B.Subject_Name,A.Subject_Code,A.ExamMasterName,IF(`Status` IN ('Finished','Expired'),`Status`,CAST(IF(ExamDate>DATE(now()),'Pending',IF(ExamDate<DATE(now()),'Expired',IF(ADDTIME(TimeFrom,Duration)<=TIME(now()),'Expired',IF(TimeFrom>TIME(now()),'Pending',IF(ADDTIME(TimeFrom,Duration)<TIME(now()),'Expired','Attempt'))))) as CHAR)) as 'Status' FROM student_test_master A ,subject_master B WHERE A.SubjectId=B.SubjectId AND A.Student_ID='" + Session["Student_ID"].ToString() + "' GROUP BY A.Subject_Code ORDER BY A.`Session`;", "OnlineExam");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new PrepBasic
                {
                    ExamType = dt.Rows[i]["ExamMasterName"].ToString(),
                    Semester = dt.Rows[i]["Semester"].ToString(),
                    Session = dt.Rows[i]["Session"].ToString(),
                    Status = dt.Rows[i]["Status"].ToString(),
                    SubCode = dt.Rows[i]["Subject_Code"].ToString(),
                    SubName = dt.Rows[i]["Subject_Name"].ToString(),
                });
            }


            PrepBasic pb = new PrepBasic();
            pb.Session = Session[Application.AMS.ToString()].ToString();
            pb.Semester = Session["Details"].ToString().Split('#')[2];
            pb.Status = "";
            pb.SubCode = "";
            pb.ExamType = "";
            List<PrepDetails> list2 = GetPrepDetailsFn(pb);
            return Json(new { basic = list, record = list2 }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult GetPrepDetails(PrepBasic pp)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<PrepDetails> list = GetPrepDetailsFn(pp);
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        public List<PrepDetails> GetPrepDetailsFn(PrepBasic pp)
        {
            pp.Session = pp.Session == null ? "" : pp.Session;
            pp.ExamType = pp.ExamType == null ? "" : pp.ExamType;
            pp.Semester = pp.Semester == null ? "" : pp.Semester;
            pp.Status = pp.Status == null ? "" : pp.Status;
            pp.SubCode = pp.SubCode == null ? "" : pp.SubCode;
            List<PrepDetails> list = new List<PrepDetails>();
            string q2 = "";
            string query = "SELECT DATE_FORMAT(A.ExamDate,'%d.%m.%Y') 'ExamDate',TIME_FORMAT(A.TimeFrom,'%h:%i %p') 'Time',A.Total,A.Correct,A.Incorrect,A.Blank,A.Score,A.`Session`,A.Semester,B.Subject_Name,A.ExamMasterName,A.ShowResult,IF(TimeTakenMinute>DurationNumeric,DurationNumeric,TimeTakenMinute) 'TimeTaken',CAST(IF(NegMark=0,'No',CONCAT('Yes - ',CAST(NegMark as CHAR))) as CHAR) 'NegMark',CONCAT(CAST(DurationNumeric as CHAR),' Min.') 'ExamDur',IF(`Status` IN ('Finished','Expired'),`Status`,CAST(IF(ExamDate>DATE(now()),'Pending',IF(ExamDate<DATE(now()),'Expired',IF(ADDTIME(TimeFrom,Duration)<=TIME(now()),'Expired',IF(TimeFrom>TIME(now()),'Pending',IF(ADDTIME(TimeFrom,Duration)<TIME(now()),'Expired','Attempt'))))) as CHAR)) as 'Status' FROM student_test_master A ,subject_master B WHERE A.SubjectId=B.SubjectId AND A.Student_ID='" + Session["Student_ID"].ToString() + "' AND TRUE ";
            if (pp.Semester != "")
            {
                q2 += " and A.Semester='" + pp.Semester + "'";
            }
            if (pp.Session != "")
            {
                q2 += " and A.Session='" + pp.Session + "'";
            }
            if (pp.ExamType != "")
            {
                q2 += " and A.ExamMasterName='" + pp.ExamType + "'";
            }
            if (pp.SubCode != "")
            {
                q2 += " and B.Subject_Code='" + pp.SubCode + "'";
            }
            if (!pp.Status.Equals(""))
            {
                q2 += " and IF(`Status` IN ('Finished','Expired'),`Status`,CAST(IF(ExamDate>DATE(now()),'Pending',IF(ExamDate<DATE(now()),'Expired',IF(ADDTIME(TimeFrom,Duration)<=TIME(now()),'Expired',IF(TimeFrom>TIME(now()),'Pending',IF(ADDTIME(TimeFrom,Duration)<TIME(now()),'Expired','Attempt'))))) as CHAR))='" + pp.Status + "'";
            }
            query = query + " " + q2 + " ORDER BY A.ExamDate DESC,A.`Session`,A.Semester,B.Subject_Name,A.ExamMasterName";

            DataTable dt = ExecuteMe.Select(query, "OnlineExam");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new PrepDetails
                {
                    Correct = dt.Rows[i]["Correct"].ToString(),
                    InCorrect = dt.Rows[i]["Incorrect"].ToString(),
                    Skip = dt.Rows[i]["Blank"].ToString(),
                    Score = dt.Rows[i]["Score"].ToString(),
                    Duration = dt.Rows[i]["ExamDur"].ToString(),
                    ExamDate = dt.Rows[i]["ExamDate"].ToString(),
                    ExamTime = dt.Rows[i]["Time"].ToString(),
                    ExamType = dt.Rows[i]["ExamMasterName"].ToString(),
                    Flag = dt.Rows[i]["ShowResult"].ToString(),
                    NegMarks = dt.Rows[i]["NegMark"].ToString(),
                    Semester = dt.Rows[i]["Semester"].ToString(),
                    Session = dt.Rows[i]["Session"].ToString(),
                    Status = dt.Rows[i]["Status"].ToString(),
                    SubName = dt.Rows[i]["Subject_Name"].ToString(),
                    TimeTaken = dt.Rows[i]["TimeTaken"].ToString(),
                    Total = dt.Rows[i]["Total"].ToString(),
                });
            }
            return list;
        }

        public ActionResult Policy()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                ViewBag.Tree = LoadMyTree();
                //ViewBag.Json = (new JavaScriptSerializer()).Serialize(nodes);
                return View();
            }
        }

        protected string LoadMyTree()
        {
            string cond = Export.PolicyCond(Session["Student_ID"].ToString());
            List<string> Ls = new List<string>();
            DataTable D = ExecuteMe.Select("Select Distinct PolicyHirarchyId from salary_management.policy_student_details where  `Status`='Added' ORDER BY OrderIndex", "Attendance");  ///Add conditional Code
            string ss = "";
            string ulss = "";
            foreach (DataRow DR in D.Rows)
            {
                string st = TraverseMyTree(DR["PolicyHirarchyId"].ToString());
                Ls.Add(st.Substring(0, st.Length - 1));
            }
            Ls.Sort();
            TreeView PolicyTree = new TreeView();
            LoadTreeView(out PolicyTree, Ls);
            return "<li class='treeview'><a href='#'><i class=\"fa fa-cog\"></i><span>Policies / Guidelines</span><i class=\"fa pull-right fa-angle-left\"></i></a>" + ParseTreeViewToHTML(PolicyTree.Nodes) + "</li>";
        }
        protected string TraverseMyTree(string ParentId)
        {
            DataTable D = ExecuteMe.Select("Select Child_Id from salary_management.policy_student_hierarchy where Parent_Id='" + ParentId + "' And Child_Id is not null;", "Attendance");
            if (D.Rows.Count <= 0)
                return "";
            else
            {
                string st = TraverseMyTree(D.Rows[0][0].ToString());
                if (st != "")
                {
                    return st + ParentId + "/";
                }
                else
                {
                    return ParentId + "/";
                }
            }
        }
        private string ParseTreeViewToHTML(TreeNodeCollection parentNodes)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul class='treeview-menu'>");
            ParseTreeViewToHTML(parentNodes, sb);
            sb.Append("</ul>");

            return sb.ToString();

        }
        private void ParseTreeViewToHTML(TreeNodeCollection parentNodes, StringBuilder sb)
        {
            foreach (TreeNode node in parentNodes)
            {
                if (node.ChildNodes.Count <= 0)
                {
                    sb.Append("<li><a href='#' ng-click='getD(" + node.Value + ")'><i class=\"fa fa-angle-double-right\"></i>" + node.Text + "</a></li>");
                }
                else
                {
                    sb.Append("<li class='treeview'><a href='#'><i class=\"fa fa-signal\"></i><span>" + node.Text + "</span><i class=\"fa pull-right fa-angle-left\"></i></a>");
                }
                if (node.ChildNodes.Count > 0)
                {
                    sb.Append("<ul class='treeview-menu'>");

                    ParseTreeViewToHTML(node.ChildNodes, sb);

                    sb.Append("</ul></li>");
                }
            }
        }
        protected void LoadTreeView(out TreeView PolicyTree, List<string> Ls)
        {
            PolicyTree = new TreeView();
            PolicyTree.Nodes.Clear();
            for (int i = 0; i < Ls.Count; i++)
            {
                string[] splt = Ls[i].Split('/');
                for (int l = 0; l < splt.Length; l++)
                {
                    DataTable D = ExecuteMe.Select("Select * from salary_management.policy_student_hierarchy where Parent_Id='" + splt[l] + "';", "Attendance");

                    if (l == 0)
                    {
                        TreeNode tn = PolicyTree.FindNode(WebUtility.HtmlEncode(splt[0]));
                        if (tn == null)
                        {

                            PolicyTree.Nodes.Add(new TreeNode(D.Rows[0]["Node_Name"].ToString(), splt[l]));
                        }
                    }
                    else
                    {
                        string fme = string.Join("/", splt, 0, l);

                        TreeNode tn = PolicyTree.FindNode(WebUtility.HtmlEncode(fme));
                        if (tn != null)
                        {
                            TreeNode tn1 = PolicyTree.FindNode(WebUtility.HtmlEncode(fme + "/" + splt[l]));
                            if (tn1 == null)
                            {
                                tn.ChildNodes.Add(new TreeNode(D.Rows[0]["Node_Name"].ToString(), splt[l]));
                            }
                        }
                    }
                }
            }
        }

        [HttpPost]
        public ActionResult GetPolicyDeatls(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }


            DataTable dt31 = Session["Base"] as DataTable;

            DataRow[] DRS = dt31.Select("Tag='Student Policy'");
            string add = "";
            if (DRS.Length > 0)
            {
                add = DRS[0]["Site"].ToString();
            }

            DataTable dt = ExecuteMe.Select("Select Caption,Description,File_Name from salary_management.policy_student_details where  PolicyHirarchyId='" + dd.Value + "' and ApprovedStatus='Approved'", "Salary");
            List<DropdownTextValue> lu = new List<DropdownTextValue>();
            string f = "";
            if (dt.Rows.Count > 0)
            {
                lu.Add(new DropdownTextValue
                {
                    Text = dt.Rows[0][0].ToString(),
                    Value = dt.Rows[0][1].ToString(),
                });

                f = (dt.Rows[0][2].ToString().Length > 0 ? add : "") + dt.Rows[0][2].ToString();
            }
            return Json(new { list = lu, file = f }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult SubmitFeedback(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT * FROM new_website_feedback WHERE Student_ID='" + Session["Student_ID"] + "' AND Remark='" + dd.Text.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "' AND Rating='" + dd.Value + "'", "Student");
            if (dt.Rows.Count == 0)
            {
                ExecuteMe.DeleteInsertUpdate("INSERT INTO new_website_feedback(Student_ID,Rating,Remark,SubmittedOn,SubmittedFrom) VALUES('" + Session["Student_ID"].ToString() + "','" + dd.Value + "','" + dd.Text.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "',NOW(),'" + Request.UserHostAddress + "')", "Student");
            }
            return Content("ok");
        }
        public ActionResult EarlyJoining()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                if (Export.EarlyJoining())
                {

                    ViewBag.FeeDues = "No";
                    //List<FeeStructureAndStatus> sList = Export.StudentCurrentFeeStructureWithStatus(Session["Student_ID"].ToString());
                    //foreach (FeeStructureAndStatus F in sList)
                    //{
                    //    if (F.SemStatus == "Dues")
                    //    {
                    //        ViewBag.FeeDues = "Yes";
                    //    }
                    //}

                    DataTable dt = ExecuteMe.Select("SELECT B.* from student_semester A, student_payment_details B where A.Student_ID='" + Session["Student_ID"].ToString() + "' and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + Session[Application.AMS.ToString()] + "' And ApprovedOn is not NULL;", "Student");

                    if (dt.Rows.Count > 0)
                    {
                        ViewBag.Reg = "Yes";

                    }
                    else
                    {
                        ViewBag.Reg = "No";
                    }
                }
                else
                {
                    return Redirect("/MyAccount/Lock");
                }
                return View();
            }
        }
        public string CheckEarlyJoining()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT FinalStatus FROM student_earlyjoining WHERE University_RollNo='" + Session["Student_RNO"].ToString() + "' ORDER BY Id DESC LIMIT 1", "Placement");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else
            {
                return "No";
            }
        }
        [HttpPost]
        public ActionResult GetCountry()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT Country FROM stateanddistrict ORDER BY Country", "Student");
            List<string> country = new List<string>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                country.Add(dt.Rows[i]["Country"].ToString());
            }
            return Json(country, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult GetState(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT State FROM stateanddistrict where Country='" + dd.Text + "' ORDER BY State", "Student");
            List<string> country = new List<string>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                country.Add(dt.Rows[i]["State"].ToString());
            }
            return Json(country, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult GetDistrict(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT District FROM stateanddistrict where Country='" + dd.Text + "' and State='" + dd.Value + "' ORDER BY District", "Student");
            List<string> country = new List<string>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                country.Add(dt.Rows[i]["District"].ToString());
            }
            return Json(country, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult GetCompanyList(DropdownTextValue dd)
        {
            DataTable dt;
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            List<object> country = new List<object>();
            if (dd.Text == "Other")
            {
                dt = ExecuteMe.Select("SELECT 0 as 'TakeHome','0' as 'RefNo','0' as 'RelatedId','0' as 'RelatedName','0' as 'Date',A.CompanyId,A.CompanyName, A.CompanyAddress,A.CompanyCountry,A.CompanyState,A.CompanyDistrict,B.CompanyPersonOfficialEmail,B.CompanyPersonName,B.CompanyPersonMobile,B.CompanyPersonDesg FROM company_master A,company_contact_person_master B WHERE A.CompanyId=B.CompanyId AND A.`Status`='Active' AND B.`Status`='Active' GROUP BY A.CompanyId ORDER BY A.CompanyName", "Placement");
            }
            else
            {
                dt = ExecuteMe.Select("SELECT C.*,A.CompanyAddress,A.CompanyCountry,A.CompanyState,A.CompanyDistrict,B.CompanyPersonOfficialEmail,B.CompanyPersonName,B.CompanyPersonMobile,B.CompanyPersonDesg FROM company_master A,company_contact_person_master B,(Select A.ReferenceNo as 'RefNo',B.CompanyId,B.CompanyName,A.RelativePersonID as 'RelatedId',A.RelativePersonName as 'RelatedName',CAST(IF(VisitFrom=VisitTo,DATE_FORMAT(VisitFrom,'%d %b, %Y'),CONCAT(DATE_FORMAT(VisitFrom,'%d %b'),' - ',DATE_FORMAT(VisitTo,'%d %b, %Y'))) As CHAR) as 'Date',C.TakeHome from recruitment_approval_summary A, recruitment_approval_participants B,recruitment_approval_courses C where B.Course_Code=C.Course_Code And A.`Status`='Approved' And A.ReferenceNo=B.ReferenceNo And PublishOn is not NULL And UnivRNo='" + Session["Student_RNO"].ToString() + "' And B.RoundNo=99 And B.PublishStatus='Published' And A.CompanyId not in (Select CompanyId from student_earlyjoining where University_RollNo='" + Session["Student_RNO"].ToString() + "' AND FinalStatus IN('Approved','Returned','Pending'))) C WHERE A.CompanyId=B.CompanyId And A.CompanyId=C.CompanyId AND A.`Status`='Active' AND B.`Status`='Active' GROUP BY A.CompanyId ORDER BY A.CompanyName ", "Placement");
                //dt = ExecuteMe.Select("SELECT DISTINCT B.ReferenceNo,B.RelativePersonID,B.RelativePersonName,CAST(IF(VisitFrom=VisitTo,DATE_FORMAT(VisitFrom,'%d %b, %Y'),CONCAT(DATE_FORMAT(VisitFrom,'%d %b'),' - ',DATE_FORMAT(VisitTo,'%d %b, %Y'))) As CHAR) as 'Date', A.CompanyId,A.CompanyName,A.RoundNo FROM recruitment_approval_participants A,recruitment_approval_summary B,student_earlyjoining C  WHERE A.ReferenceNo=B.ReferenceNo AND B.ReferenceNo!=C.RefrenceNo AND A.Student_ID='" + Session["Student_ID"]+"' AND RoundNo=99 AND B.ResultRequired='Yes' AND B.`Status`='Approved' AND ResultDeclaredOn is not NULL", "Placement");
                //if (dt.Rows.Count > 0)
                //{
                //    string str = "";
                //    for (int i = 0; i < dt.Rows.Count; i++)
                //    {
                //        str += dt.Rows[i]["CompanyId"].ToString()+",";
                //    }
                //    str = str.Substring(0,str.Length-1);
                //    dt = ExecuteMe.Select("SELECT A.CompanyId,A.CompanyName, A.CompanyAddress,A.CompanyCountry,A.CompanyState,A.CompanyDistrict,B.CompanyPersonOfficialEmail,B.CompanyPersonName,B.CompanyPersonMobile,B.CompanyPersonDesg,'" + dt.Rows[0]["ReferenceNo"] + "' as 'RefNo','" + dt.Rows[0]["RelativePersonID"] + "' as 'RelatedId','" + dt.Rows[0]["RelativePersonName"] + "' as 'RelatedName','" + dt.Rows[0]["Date"] + "' as 'Date' FROM company_master A,company_contact_person_master B WHERE A.CompanyId=B.CompanyId AND A.`Status`='Active' AND B.`Status`='Active' and A.CompanyId IN ("+str+") GROUP BY A.CompanyId ORDER BY A.CompanyName", "Placement");
                //}
            }
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                country.Add(new
                {
                    CmpId = dt.Rows[i]["CompanyId"],
                    CmpName = dt.Rows[i]["CompanyName"],
                    CmpAdd = dt.Rows[i]["CompanyAddress"],
                    CmpCountry = dt.Rows[i]["CompanyCountry"],
                    CmpState = dt.Rows[i]["CompanyState"],
                    CmpDistrict = dt.Rows[i]["CompanyDistrict"],
                    HrEmail = dt.Rows[i]["CompanyPersonOfficialEmail"],
                    HrName = dt.Rows[i]["CompanyPersonName"],
                    HrContact = dt.Rows[i]["CompanyPersonMobile"],
                    RefNo = dt.Rows[i]["RefNo"],
                    RelatedId = dt.Rows[i]["RelatedId"],
                    RelatedName = dt.Rows[i]["RelatedName"],
                    Date = dt.Rows[i]["Date"],
                    Ctc = dt.Rows[i]["TakeHome"],
                });
            }
            //return Json(country, JsonRequestBehavior.DenyGet);
            var jsonResult = Json(country, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public ActionResult SubmitEarlyJoining(EarlyEntry e)
        {
            try
            {

                DataTable dt = ExecuteMe.Select("select * from student_earlyjoining where Student_ID='" + Session["Student_ID"].ToString() + "' and FinalStatus='Pending'", "Placement");
                if (dt.Rows.Count == 0)
                {
                    string ip = "";
                    if (Session["sal_emp_code"] == null)
                    {
                        ip = Request.UserHostAddress.ToString();
                    }
                    else
                    {
                        ip = Request.UserHostAddress.ToString() + "#" + Session["sal_emp_code"].ToString();
                    }
                    e.JoinDt = e.JoinDt.Split('/')[2] + "-" + e.JoinDt.Split('/')[0] + "-" + e.JoinDt.Split('/')[1];
                    DataTable dtM = ExecuteMe.Select("SELECT Course,Semester 'Year',MySem,IFNULL(Section,'NA') as 'Section_ID',FatherName FROM registrations WHERE RNo='" + Session["Student_RNO"] + "'", "Student");
                    ExecuteMe.DeleteInsertUpdate("INSERT INTO student_earlyjoining(Student_ID,University_RollNo,PlacementSourse,CompanyId,CompanyName,CompanyHRName,HRContactNo,HREmail,CompanyAddress,SalaryPerMonth,ExpectedJoiningDate,CompanyCountry,CompanyState,CompanyDistrict,SubmitedFrom,SubmitedOn,Session,Comment,StudentName,FName,Course,Sem,Year,SectionId,CourseCode,RefrenceNo,RelatedPersonName,RelatedPersonCode,DriveDate,EID)VALUES('" + Session["Student_ID"].ToString() + "','" + Session["Student_RNO"].ToString() + "','" + e.PlacementSource + "','" + e.CmpId + "','" + e.DtPlacedCompany + "','" + e.HrName + "','" + e.HrContact + "','" + e.HrEmail + "','" + e.CompanyAddress + "','" + e.Ctc + "','" + e.JoinDt + "','" + e.CompanyCountry + "','" + e.CompanyState + "','" + e.CompanyDistrict + "','" + ip + "',NOW(),'" + Session[Application.AMS.ToString()] + "','" + e.Comment.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + Session["Student_Name"].ToString() + "','" + dtM.Rows[0]["FatherName"] + "','" + dtM.Rows[0]["Course"] + "','" + dtM.Rows[0]["MySem"] + "','" + dtM.Rows[0]["Year"] + "','" + dtM.Rows[0]["Section_ID"] + "','" + Session["Details"].ToString().Split('#')[3] + "','" + e.RefNo + "','" + e.RelatedName + "','" + e.RelatedId + "','" + e.Date + "','" + Export.GenerateEncrypterFileName(Session["Student_ID"].ToString()) + "')", "Placement");
                    DataTable dtC = ExecuteMe.Select("select Id from student_earlyjoining where Student_ID='" + Session["Student_ID"].ToString() + "' order by Id desc limit 1", "Placement");

                    {
                        MySqlCommand mc = new MySqlCommand("EarlyJoinCreate", ExecuteMe.MyConnectionString("Placement"));
                        mc.CommandTimeout = 120000;
                        mc.CommandType = CommandType.StoredProcedure;
                        mc.Parameters.AddWithValue("EId", dtC.Rows[0][0].ToString());
                        mc.Parameters.AddWithValue("RefNo", e.RefNo);
                        mc.Parameters.AddWithValue("RollNo", Session["Student_RNO"].ToString());
                        mc.Parameters.AddWithValue("MyType", "Entry");
                        mc.Parameters.AddWithValue("CCode", Session["Details"].ToString().Split('#')[3]);
                        mc.Parameters.AddWithValue("Sem", Session["Details"].ToString().Split('#')[2]);
                        MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                        DataSet dtuu1 = new DataSet();
                        dauu1.Fill(dtuu1);
                    }

                    bool chk = true;

                    DataTable RelatedPerson = ExecuteMe.Select("SELECT RelativePersonID FROM placement_management.recruitment_approval_summary A,placement_management.officer_roles B WHERE A.RelativePersonID=B.OfficerCode AND B.`Status`='Active' AND ReferenceNo=" + e.RefNo + ";");
                    if (RelatedPerson.Rows.Count == 0)
                    {
                        DataTable getRelatedPerson = ExecuteMe.Select("SELECT CompanyOfficerEmployeeCode FROM placement_management.recruitment_approval_summary A,placement_management.company_officer_relation B WHERE A.CompanyId=B.CompanyId AND CompanyOfficerStatus='Open' AND ReferenceNo=" + e.RefNo + ";");
                        if (getRelatedPerson.Rows.Count == 0)
                        {
                            string NewrelatedId = e.RelatedId;
                            DataTable d = ExecuteMe.Select("SELECT *,BossId,Status FROM placement_management.officer_hierarchy WHERE OfficerCode='" + e.RelatedId + "'");
                            string s = GetBossId(e.RelatedId);
                            DataTable ds = ExecuteMe.Select("SELECT 1 FROM student_earlyjoining_approval WHERE EmployeeCode='" + s + "' and EairlyJoinId='" + dtC.Rows[0][0].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            if (ds.Rows.Count > 0)
                            {
                                ExecuteMe.DeleteInsertUpdate("Delete from student_earlyjoining_approval WHERE EmployeeCode='" + e.RelatedId + "' and EairlyJoinId='" + dtC.Rows[0][0].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            }
                            else
                            {
                                ExecuteMe.DeleteInsertUpdate("UPDATE student_earlyjoining_approval SET EmployeeCode='" + s + "' WHERE EmployeeCode='" + e.RelatedId + "' and EairlyJoinId='" + dtC.Rows[0][0].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            }
                        }
                        else
                        {
                            if (getRelatedPerson.Rows[0]["CompanyOfficerEmployeeCode"].ToString() == "GLA115065")
                            {
                                ExecuteMe.DeleteInsertUpdate("Delete from student_earlyjoining_approval WHERE EmployeeCode='" + e.RelatedId + "' and EairlyJoinId='" + dtC.Rows[0][0].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            }
                            else
                            {
                                ExecuteMe.DeleteInsertUpdate("UPDATE student_earlyjoining_approval SET EmployeeCode='" + getRelatedPerson.Rows[0]["CompanyOfficerEmployeeCode"].ToString() + "' WHERE EmployeeCode='" + e.RelatedId + "' and EairlyJoinId='" + dtC.Rows[0][0].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            }
                        }
                    }

                    /*DataTable dt2 = ExecuteMe.Select("Select Employee_Code from gla_student_management.myhierarchy where HierarchyType='Academic' And Semester='"+Session["Details"].ToString().Split('#')[2]+"' AND Course_Code='"+ Session["Details"].ToString().Split('#')[3] + "' and ForPost='HOD' GROUP BY Employee_Code  UNION SELECT Text FROM gla_student_management.othervalues WHERE Type='Early Joining';", "Student");
                    for (int i = 0; i < dt2.Rows.Count; i++)
                    {
                        ExecuteMe.Select("INSERT into student_earlyjoining_approval(EairlyJoinId,EmployeeCode,UniversityRollNo) VALUES('" + dtC.Rows[0][0].ToString()+"','"+dt2.Rows[i]["Employee_Code"].ToString() +"','"+Session["Student_RNO"].ToString()+"')", "Placement");
                    }
                    ExecuteMe.Select("INSERT into student_earlyjoining_approval(EairlyJoinId,EmployeeCode,UniversityRollNo) VALUES('" + dtC.Rows[0][0].ToString() + "','" + e.RelatedId + "','" + Session["Student_RNO"].ToString() + "')", "Placement");*/
                }
                return Content("success");
            }
            catch (Exception ex)
            {
                return Content(ex.ToString());
            }
        }
        public static string GetBossId(string empcode)
        {
            DataTable d = ExecuteMe.Select("SELECT *,BossId,Status FROM placement_management.officer_hierarchy WHERE OfficerCode='" + empcode + "'", Connection.Placement.ToString());
            if (d.Rows[0]["Status"].ToString() == "Active")
            {
                return d.Rows[0]["OfficerCode"].ToString() == "GLA115065" ? "GLA106221" : d.Rows[0]["OfficerCode"].ToString();
            }
            else
            {
                DataTable d1 = ExecuteMe.Select("SELECT OfficerCode,Status FROM placement_management.officer_hierarchy WHERE OfficerId=" + d.Rows[0]["BossId"].ToString() + "", Connection.Placement.ToString());
                if (d1.Rows[0]["Status"].ToString() == "Active")
                {
                    return d.Rows[0]["OfficerCode"].ToString() == "GLA115065" ? "GLA106221" : d.Rows[0]["OfficerCode"].ToString();
                }
                else
                {
                    GetBossId(d1.Rows[0]["OfficerCode"].ToString());
                }
            }
            return "";

        }
        [HttpPost]
        public ActionResult CheckAlreadySubmitEarlyJoining()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM gla_student_management.siteurls WHERE Tag='BaseUrlAttendance'", "Student");
            string str = "", finalStatus = "No";
            DataTable dt1 = ExecuteMe.Select("SELECT GROUP_CONCAT(Text SEPARATOR '#') FROM othervalues where Type='Early Joining Rule' GROUP BY Type", "Student");
            if (dt1.Rows.Count > 0)
            {
                str = dt1.Rows[0][0].ToString();
            }
            string check = CheckEarlyJoining();
            finalStatus = check;
            List<EaryData> list = new List<EaryData>();
            List<EaryData> listReturn = new List<EaryData>();
            if (check != "No")
            {
                string query = "SELECT DISTINCT A.ReturnedStatus, A.DriveDate,B.MySem,DATE_FORMAT(A.SubmitedOn,'%d %b, %Y %h:%i %p') 'ApplyOn',B.MobS, C.Course_Name,C.Branch,A.Student_ID,B.RNo,A.Id, A.PlacementSourse,C.Tag,A.Id,B.`Name`,A.CompanyAddress,A.CompanyCountry,A.CompanyDistrict,A.CompanyHRName,A.CompanyName,A.CompanyState,DATE_FORMAT(A.ExpectedJoiningDate,'%d %b, %Y') 'JoinDate',A.HRContactNo,A.HREmail,A.EID FROM  placement_management.student_earlyjoining A,gla_student_management.registrations B,gla_student_management.course C,placement_management.student_earlyjoining_approval D WHERE A.University_RollNo=B.RNo AND B.MyCourseCode=C.`Code` AND A.Id=D.EairlyJoinId and D.UniversityRollNo='" + Session["Student_RNO"].ToString() + "' and D.ApprovalType='Entry' and TRUE ";

                DataTable dt = ExecuteMe.Select(query, "Placement");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    EaryData ed = new EaryData();

                    ed.Id = Convert.ToInt32(dt.Rows[i]["Id"].ToString());
                    ed.RollNo = dt.Rows[i]["RNo"].ToString();
                    ed.EID = dt.Rows[i]["EID"].ToString();
                    ed.Student_ID = dt.Rows[i]["Student_ID"].ToString();
                    ed.Name = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[i]["Name"].ToString().ToLower());
                    ed.Sourse = dt.Rows[i]["PlacementSourse"].ToString();
                    ed.Course = dt.Rows[i]["Tag"].ToString();
                    ed.CmpAdd = dt.Rows[i]["CompanyAddress"].ToString();
                    ed.CmpCountry = dt.Rows[i]["CompanyCountry"].ToString();
                    ed.CmpDistrict = dt.Rows[i]["CompanyDistrict"].ToString();
                    ed.CmpName = dt.Rows[i]["CompanyName"].ToString();
                    ed.CmpState = dt.Rows[i]["CompanyState"].ToString();
                    ed.HrContact = dt.Rows[i]["HRContactNo"].ToString();
                    ed.HrName = dt.Rows[i]["CompanyHRName"].ToString();
                    ed.HrEmail = dt.Rows[i]["DriveDate"].ToString();
                    ed.JoinDate = dt.Rows[i]["JoinDate"].ToString();
                    ed.CourseName = dt.Rows[i]["Course_Name"].ToString();
                    ed.Branch = dt.Rows[i]["Branch"].ToString();
                    ed.Sem = dt.Rows[i]["MySem"].ToString();
                    ed.ApplyOn = dt.Rows[i]["ApplyOn"].ToString();
                    ed.MobS = dt.Rows[i]["MobS"].ToString();


                    DataTable dt2 = ExecuteMe.Select("SELECT B.deisgnation,B.first_name,A.`Status`,Remark,A.EmployeeCode,A.EairlyJoinId,CAST(IF(A.ApprovalOn is NOT NULL,DATE_FORMAT(A.ApprovalOn,'%d %b, %Y %h:%i %p'),'') AS CHAR) 'On' FROM placement_management.student_earlyjoining_approval A,salary_management.emp_master B WHERE A.EmployeeCode=B.employee_code AND EairlyJoinId='" + dt.Rows[i]["Id"].ToString() + "' AND UniversityRollNo='" + dt.Rows[i]["RNo"].ToString() + "' and ApprovalType='Entry'", "Placement");

                    List<AppPerson> list2 = new List<AppPerson>(); ;
                    for (int j = 0; j < dt2.Rows.Count; j++)
                    {
                        AppPerson ap = new AppPerson();
                        ap.AppName = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt2.Rows[j]["first_name"].ToString().ToLower());
                        ap.AppOn = dt2.Rows[j]["On"].ToString();
                        ap.AppRemark = dt2.Rows[j]["Remark"].ToString();
                        ap.AppStatus = dt2.Rows[j]["Status"].ToString();
                        ap.Id = dt2.Rows[j]["EairlyJoinId"].ToString();
                        ap.AppDesg = Export.ToTitle(dt2.Rows[j]["deisgnation"].ToString());
                        list2.Add(ap);
                    }
                    ed.AppPerson = list2;
                    ed.EID = dtUrl.Rows[0][0].ToString() + "/Students/JoiningLetter/" + dt.Rows[i]["EID"].ToString() + ".pdf";
                    list.Add(ed);

                }
                if (check == "Rejected")
                {
                    finalStatus = "No";
                }
                if (dt.Rows.Count > 0)
                {
                    if (check == "Approved" && dt.Rows[dt.Rows.Count - 1]["ReturnedStatus"].ToString() == "Approved")
                    {
                        DataTable dtB = ExecuteMe.Select("SELECT ReturnEJGoToEJ FROM barrier", "Placement");
                        if (dtB.Rows[0][0].ToString() == "1")
                        {
                            finalStatus = "No";
                        }
                        else
                        {
                            finalStatus = "Yes";

                        }
                    }
                }
                //if (check == "Approved")
                {
                    string query2 = "SELECT DISTINCT B.Id,B.Student_ID,A.ReturnedReferenceId,B.JoinDate,B.CompanyName,IF(A.ReturnedReferenceId=B.ReturnedReferenceId,B.ReturnedStatus,'Rejected') 'ReturnedStatus',B.FinalStatus,DATE_FORMAT(A.AReturnOn,'%d.%m.%Y') 'ReturnedOn',DATE_FORMAT(A.AReturnEntryOn,'%d %b, %Y %h:%i %p') 'ApplyOn',A.AReturnRemark FROM student_earlyjoining_approval A, (SELECT ReturnedReferenceId,ReturnedStatus,FinalStatus,Id,Student_ID,DATE_FORMAT(ExpectedJoiningDate,'%d %b, %Y') 'JoinDate',CompanyName FROM student_earlyjoining WHERE  FinalStatus='Approved' AND University_RollNo='" + Session["Student_RNO"].ToString() + "' ORDER BY Id DESC) B WHERE A.EairlyJoinId=B.Id AND A.ApprovalType='Returned';";

                    DataTable dtR = ExecuteMe.Select(query2, "Placement");
                    for (int i = 0; i < dtR.Rows.Count; i++)
                    {
                        EaryData ed = new EaryData();

                        ed.Id = Convert.ToInt32(dtR.Rows[i]["Id"].ToString());
                        ed.Student_ID = dtR.Rows[i]["Student_ID"].ToString();
                        ed.JoinDate = dtR.Rows[i]["JoinDate"].ToString();
                        ed.Sem = dtR.Rows[i]["ReturnedOn"].ToString();
                        ed.MobS = dtR.Rows[i]["AReturnRemark"].ToString();
                        ed.ApplyOn = dtR.Rows[i]["ApplyOn"].ToString();
                        ed.Name = dtR.Rows[i]["CompanyName"].ToString();
                        ed.Status = dtR.Rows[i]["FinalStatus"].ToString();
                        ed.Sourse = dtR.Rows[i]["ReturnedStatus"].ToString();

                        DataTable dt2 = ExecuteMe.Select("SELECT  B.deisgnation,B.first_name,A.`Status`,Remark,A.EmployeeCode,A.EairlyJoinId,CAST(IF(A.ApprovalOn is NOT NULL,DATE_FORMAT(A.ApprovalOn,'%d %b, %Y %h:%i %p'),'') AS CHAR) 'On' FROM placement_management.student_earlyjoining_approval A,salary_management.emp_master B WHERE A.EmployeeCode=B.employee_code AND EairlyJoinId='" + dtR.Rows[i]["Id"].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "' and ApprovalType='Returned' And ReturnedReferenceId=" + dtR.Rows[i]["ReturnedReferenceId"].ToString(), "Placement");

                        List<AppPerson> list2 = new List<AppPerson>(); ;
                        for (int j = 0; j < dt2.Rows.Count; j++)
                        {
                            AppPerson ap = new AppPerson();
                            ap.AppName = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt2.Rows[j]["first_name"].ToString().ToLower());
                            ap.AppOn = dt2.Rows[j]["On"].ToString();
                            ap.AppRemark = dt2.Rows[j]["Remark"].ToString();
                            ap.AppStatus = dt2.Rows[j]["Status"].ToString();
                            ap.Id = dt2.Rows[j]["EairlyJoinId"].ToString();
                            ap.AppDesg = Export.ToTitle(dt2.Rows[j]["deisgnation"].ToString());
                            list2.Add(ap);
                        }
                        if (dt.Rows.Count > 0)
                        {
                            ed.EID = dtUrl.Rows[0][0].ToString() + "/Students/JoiningLetter/" + dt.Rows[0]["EID"].ToString() + ".pdf";
                        }

                        ed.AppPerson = list2;
                        listReturn.Add(ed);
                    }
                }
            }

            string returnst = "No";
            DataTable dtRR = ExecuteMe.Select("Select Id from student_earlyjoining where University_RollNo='" + Session["Student_RNO"] + "' And FinalStatus='Approved' And ReturnedStatus='Pending' ORDER BY Id DESC LIMIT 1", "Placement");
            if (dtRR.Rows.Count > 0)
                returnst = "Yes";

            //fst=Final Status
            return Json(new { flag = finalStatus, rule = str, ldata = list, fst = check, rlist = listReturn, allowReturn = returnst }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult EairlyJoiningSinglePage()
        {
            //Session["Student_Name"] = "Single";
            if (Request.QueryString["RefNo"] != null && Request.QueryString["RefNo"].Length > 0)
            {
                Session["sal_emp_code"] = Export.Decrypt(Request.QueryString["RefNo"].ToString());
                return View();
            }
            else
            {
                return null;
            }
        }
        [HttpPost]
        public ActionResult CheckEairyJoinSinglePage(DropdownTextValue dd)
        {

            string query = "select Student_FName,Tag,B.Semester,B.Status,Session,C.Code,C.MinQual,MinPer,MinPCM,Relaxation,MinAge,C.Branch,A.Gender,Lib_Code,A.Student_ID from student_master A,student_semester B,course C where A.Student_ID=B.Student_ID And C.Code=B.Course_Code And A.Student_ID = (SELECT Student_ID FROM glauexam.student_master_exam WHERE  University_Roll_No='" + dd.Text + "')";
            DataTable dt3 = ExecuteMe.Select(query, "Student");

            if (dt3.Rows[0]["Status"].ToString() == "LT")
            {
                return Content("Sorry! This Utility Can Not Be Used By Left Students..");
            }
            if (dt3.Rows[0]["Status"].ToString() == "I")
            {
                return Content("Sorry! This Utility Can Not Be Used By In-Active Students..");
            }

            Session["Student_Name"] = Export.ToTitle(dt3.Rows[0][0].ToString());
            Session["LibCode"] = dt3.Rows[0]["Lib_Code"].ToString();
            Session["Student_ID"] = dt3.Rows[0]["Student_ID"].ToString();
            Session["Student_RNO"] = dd.Text.Trim();
            Session["Details"] = Export.ToTitle(dt3.Rows[0]["Student_FName"].ToString()) + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt3.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt3.Rows[0]["Branch"].ToString() + "#" + dt3.Rows[0]["Gender"].ToString();

            if (Export.EarlyJoining())
            {

                DataTable dt = ExecuteMe.Select("SELECT B.* from student_semester A, student_payment_details B where A.Student_ID='" + Session["Student_ID"].ToString() + "' and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + Session[Application.AMS.ToString()] + "' And ApprovedOn is not NULL;", "Student");
                if (dt.Rows.Count > 0)
                {
                    string check = CheckEarlyJoining();
                    if (check == "No")
                    {
                        return Content("Yes#" + Session["Student_Name"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt3.Rows[0]["Semester"].ToString());
                    }
                    else
                    {
                        return Content("Sorry ! This student already apply for `Eairly Joining`.");
                    }
                }
                else
                {
                    return Content("Sorry! This student academic registration is still pending.Please registed first ...");
                }
            }
            else
            {
                return Content("Sorry! No Record Found In Placement Drive..");
            }

        }

        [HttpPost]
        public ActionResult SubmitEarlyJoiningReturn(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                string[] rdate = dd.Value.Split('/');
                string returnOn = rdate[2] + "-" + rdate[0] + "-" + rdate[1]; //Convert.ToDateTime(dd.Value).ToString("yyyy-MM-dd");
                returnOn = Convert.ToDateTime(returnOn).ToString("yyyy-MM-dd");
                string query = "Select IFNULL(CAST(MAX(ReturnedReferenceId)+1 as CHAR),CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'0001')) 'Id' from student_earlyjoining_approval where ReturnedReferenceId like CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'%');";
                DataTable dtRef = ExecuteMe.Select(query, "Placement");

                DataTable dt = ExecuteMe.Select("select Id,IF(ExpectedJoiningDate>'" + returnOn + "','Nok','Ok') 'IsPast',RefrenceNo,RelatedPersonCode from student_earlyjoining where University_RollNo='" + Session["Student_RNO"].ToString() + "' and FinalStatus='Approved' and ReturnedStatus='Pending'", "Placement");
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["IsPast"].ToString() != "Ok")
                    {
                        return Content("Sorry! Your Return Date Can Not Be Less Than Your Date Of Joining");
                    }
                    ExecuteMe.DeleteInsertUpdate("update student_earlyjoining set ReturnedStatus='In-Process',ReturnedReferenceId='" + dtRef.Rows[0][0].ToString() + "' where University_RollNo='" + Session["Student_RNO"].ToString() + "' and FinalStatus='Approved' and ReturnedStatus='Pending'", "Placement");
                    ExecuteMe.DeleteInsertUpdate("insert into student_earlyjoining_approval (EairlyJoinId,UniversityRollNo,EmployeeCode,ApprovalType,AReturnOn,AReturnEntryOn,AReturnEntryFrom,AReturnRemark,AReturnEntryBy,ReturnedReferenceId) Select EairlyJoinId,UniversityRollNo,EmployeeCode,'Returned',DATE(now()),now(),'" + Request.UserHostAddress + "','" + dd.Text.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + Session["Student_RNO"].ToString() + "'," + dtRef.Rows[0][0] + " from student_earlyjoining_approval where EairlyJoinId=" + dt.Rows[0]["Id"].ToString() + " And ApprovalType='Entry' And UniversityRollNo=" + Session["Student_RNO"].ToString() + "", "Placement");


                    DataTable RelatedPerson = ExecuteMe.Select("SELECT RelativePersonID FROM placement_management.recruitment_approval_summary A,placement_management.officer_roles B WHERE A.RelativePersonID=B.OfficerCode AND B.`Status`='Active' AND ReferenceNo=" + dt.Rows[0]["RefrenceNo"].ToString() + ";");
                    if (RelatedPerson.Rows.Count == 0)
                    {
                        DataTable getRelatedPerson = ExecuteMe.Select("SELECT CompanyOfficerEmployeeCode FROM placement_management.recruitment_approval_summary A,placement_management.company_officer_relation B WHERE A.CompanyId=B.CompanyId AND CompanyOfficerStatus='Open' AND ReferenceNo=" + dt.Rows[0]["RefrenceNo"].ToString() + ";");
                        if (getRelatedPerson.Rows.Count == 0)
                        {
                            string NewrelatedId = dt.Rows[0]["RelatedPersonCode"].ToString();
                            DataTable d = ExecuteMe.Select("SELECT *,BossId,Status FROM placement_management.officer_hierarchy WHERE OfficerCode='" + dt.Rows[0]["RelatedPersonCode"].ToString() + "'");
                            string s = GetBossId(dt.Rows[0]["RelatedPersonCode"].ToString());
                            DataTable ds = ExecuteMe.Select("SELECT 1 FROM student_earlyjoining_approval WHERE EmployeeCode='" + s + "' and EairlyJoinId='" + dt.Rows[0]["Id"].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            if (ds.Rows.Count > 0)
                            {
                                ExecuteMe.DeleteInsertUpdate("Delete from student_earlyjoining_approval WHERE EmployeeCode='" + dt.Rows[0]["RelatedPersonCode"].ToString() + "' and EairlyJoinId='" + dt.Rows[0]["Id"].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            }
                            else
                            {
                                ExecuteMe.DeleteInsertUpdate("UPDATE student_earlyjoining_approval SET EmployeeCode='" + s + "' WHERE EmployeeCode='" + dt.Rows[0]["RelatedPersonCode"].ToString() + "' and EairlyJoinId='" + dt.Rows[0]["Id"].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            }
                        }
                        else
                        {
                            if (getRelatedPerson.Rows[0]["CompanyOfficerEmployeeCode"].ToString() == "GLA115065")
                            {
                                ExecuteMe.DeleteInsertUpdate("Delete from student_earlyjoining_approval WHERE EmployeeCode='" + dt.Rows[0]["RelatedPersonCode"].ToString() + "' and EairlyJoinId='" + dt.Rows[0]["Id"].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            }
                            else
                            {
                                ExecuteMe.DeleteInsertUpdate("UPDATE student_earlyjoining_approval SET EmployeeCode='" + getRelatedPerson.Rows[0]["CompanyOfficerEmployeeCode"].ToString() + "' WHERE EmployeeCode='" + dt.Rows[0]["RelatedPersonCode"].ToString() + "' and EairlyJoinId='" + dt.Rows[0]["Id"].ToString() + "' AND UniversityRollNo='" + Session["Student_RNO"].ToString() + "'", "Placement");
                            }
                        }
                    }
                }

                return Content("success");
            }
            catch (Exception ex)
            {
                return Content("Sorry! Error Occured During Form Submission");
            }
        }

        [HttpPost]
        public ActionResult KeepSession()
        {
            if (Session["LibCode"] != null)
            {

            }
            return Content("");
        }

        public ActionResult GetOtherStateAddress()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        [HttpPost]
        public ActionResult GetStateDistrict()
        {
            DataTable dt = ExecuteMe.Select("SELECT State,District FROM stateanddistrict WHERE Country='INDIA' AND State!='Uttar Pradesh' ORDER BY State", "Student");
            List<object> list = new List<object>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new
                {
                    state = dt.Rows[i]["State"],
                    district = dt.Rows[i]["District"],
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SubmitOtherStateAddress(OtherState fm)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string contact = fm.person;
            if (fm.contact != null && fm.contact != "")
                contact += "#" + fm.contact;
            string[] str = Session["Details"].ToString().Split('#');
            DataTable dt = ExecuteMe.Select("select * from extra_feedbackresultsnew where Student_ID='" + Session["Student_ID"] + "' and FeedbackName='" + fm.state + "#" + fm.district + "' and GroupName LIke '" + "%" + fm.person + "'", "Student");
            if (dt.Rows.Count == 0)
            {

                string subQuery = "'" + Session["Student_ID"] + "','" + Session[Application.AMS.ToString()] + "',0,'" + fm.state + "#" + fm.district + "','" + str[2] + "','Other State Address',-1,'" + fm.address1 + " ," + fm.address2.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "',0,'No','" + contact + "',0,NOW(),'" + Request.UserHostAddress + "','" + str[0] + "','" + str[3] + "'";
                ExecuteMe.DeleteInsertUpdate("INSERT INTO extra_feedbackresultsnew(Student_ID,Session,FeedbackCode,FeedbackName,Semester,MSemType,QId,Question,Points,Marking,GroupName,MaxPoint,DoneOn,DoneFrom,DoneBy,CourseCode) VALUES(" + subQuery + ")", "Student");
                return Content("ok");
            }
            else
            {
                return Content("Sorry !! This address aleady added");
            }
        }

        [HttpPost]
        public ActionResult GetOtherStateDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT SUBSTRING_INDEX(FeedbackName,'#',1) 'state',SUBSTRING_INDEX(FeedbackName,'#',-1) 'district',Question,GroupName,DATE_FORMAT(DoneOn,'%d %b,%Y %h:%i %p') 'On' FROM `extra_feedbackresultsnew` WHERE Student_ID=" + Session["Student_ID"] + " and MSemType='Other State Address'  ORDER BY DoneOn desc;", "Student");
            List<object> list = new List<object>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new
                {
                    state = dt.Rows[i]["state"],
                    district = dt.Rows[i]["district"],
                    address = dt.Rows[i]["Question"],
                    person = dt.Rows[i]["GroupName"],
                    on = dt.Rows[i]["On"]
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Notes(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            string[] str = Session["Details"].ToString().Split('#');
            DataTable dt = ExecuteMe.Select("SELECT EID,Main,MyLink,AssignmentID,Type,Batch,Caption,Module,DATE_FORMAT(UploadedOn,'%d %b,%Y') 'On' FROM notes_library_master WHERE `Session`='" + Session[Application.AMS.ToString()] + "' AND SUBSTRING_INDEX(Batch,'#',4) = SUBSTRING_INDEX('" + dd.Text + "','#',4) and Main='Notes' ORDER BY UploadedOn DESC", "Student");
            List<object> list = new List<object>();
            DataTable dtu = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlAttendance'", "Attendance");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string url = dtu.Rows[0][0].ToString();
                if (dt.Rows[i]["Main"].ToString() == "Notes")
                {
                    if (dt.Rows[i]["Type"].ToString() != "Url")
                        url += "/Students/Notes/Given/" + dt.Rows[i]["EID"].ToString() + dt.Rows[i]["Type"].ToString();
                    else
                        url = dt.Rows[i]["MyLink"].ToString();
                }

                list.Add(new
                {
                    type = dt.Rows[i]["Main"],
                    link = url,
                    caption = Export.ToTitle(dt.Rows[i]["Caption"].ToString()),
                    module = dt.Rows[i]["Module"],
                    on = dt.Rows[i]["On"],
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult NoteVideos(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string[] str = Session["Details"].ToString().Split('#');
            DataTable dt = ExecuteMe.Select("SELECT Main,MyLink,AssignmentID,Type,Batch,Caption,Module,DATE_FORMAT(UploadedOn,'%d %b,%Y') 'On' FROM notes_library_master WHERE `Session`='" + Session[Application.AMS.ToString()] + "' and SubjectCode='" + dd.Value + "' and Main='Videos' and  (MyLink is not NULL OR MyLink!='') ORDER BY UploadedOn DESC", "Student");
            List<object> list = new List<object>();
            DataTable dtu = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlAttendance'", "Attendance");
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                if (dt.Rows[i]["MyLink"].ToString() != "")
                {
                    //string url = "/Students/Video/Given/" + dt.Rows[i]["MyLink"].ToString();
                    string url = dt.Rows[i]["MyLink"].ToString();

                    list.Add(new
                    {
                        ext = dt.Rows[i]["MyLink"].ToString().Split('.')[1].ToLower(),
                        type = dt.Rows[i]["Main"],
                        link = url.Replace("watch?v=", "embed/"),
                        caption = Export.ToTitle(dt.Rows[i]["Caption"].ToString()),
                        module = dt.Rows[i]["Module"],
                        on = dt.Rows[i]["On"],
                    });
                }
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckSession()
        {
            string text = "No";
            if (Session["Student_ID"] == null)
            {
                text = "Yes";
            }
            return Json(text, JsonRequestBehavior.AllowGet);
        }

        public ActionResult HelpDesk()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT Qid,Question,Answer,DATE_FORMAT(LastUpdatedOn,'%d %b, %Y %r') 'On' FROM `help_desk` ORDER BY Qid", "Student");
                List<HelpD> list = new List<HelpD>();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new HelpD
                    {
                        On = dt.Rows[i]["On"].ToString(),
                        Qid = dt.Rows[i]["Qid"].ToString(),
                        Question = dt.Rows[i]["Question"].ToString(),
                        Answer = dt.Rows[i]["Answer"].ToString(),
                    });
                }
                ViewBag.myList = list;
                return View();
            }
        }

        public ActionResult Scholarship()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.CheckScholarship(Session["Details"].ToString().Split('#')[2]))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }
        [HttpPost]
        public JsonResult GetScholarshipBasic()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string studentID = "0";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }
            List<string> list = new List<string>();
            List<string> banklist = new List<string>();
            string cast = "", display = "No", session = "";

            session = Session[Application.AMS.ToString()].ToString();

            DataTable dtreject = ExecuteMe.Select("SELECT FinalStatus,DATE_FORMAT(SubmittedOn,'%d.%m.%Y') 'On',Category,Session,ScholarshipType,Stage,ApplicationNumber,PrevReceivedAmount,BankName,AccountNumber,IfscCode,BranchName,A.FinalStatus,A.Reason,A.ReferenceNo FROM scholarship A WHERE A.StudentID='" + studentID + "' AND `Session`='" + session + "' AND FinalStatus='Rejected'", "Student");
            List<object> listReject = new List<object>();
            for (int i = 0; i < dtreject.Rows.Count; i++)
            {
                listReject.Add(new
                {
                    Session = dtreject.Rows[i]["Session"],
                    Category = dtreject.Rows[i]["Category"],
                    On = dtreject.Rows[i]["On"],
                    Type = dtreject.Rows[i]["ScholarshipType"],
                    AppNo = dtreject.Rows[i]["ApplicationNumber"],
                    Reason = dtreject.Rows[i]["Reason"],
                    BankName = dtreject.Rows[i]["BankName"],
                    Status = dtreject.Rows[i]["FinalStatus"],
                });
            }

            DataTable dtcheck = ExecuteMe.Select("SELECT Rejected,A.`Lock`,DATE_FORMAT(A.SubmittedOn,'%d.%m.%y') 'On',DocumentLock,A.Remark,B.Remark 'DocRemark',DocRequired,Category,Session,ScholarshipType,Stage,ApplicationNumber,PrevReceivedAmount,BankName,AccountNumber,IfscCode,BranchName,B.DocumentType,B.EID,B.Id,B.Uploaded,`Status`,A.FinalStatus,A.Reason,A.ReferenceNo FROM scholarship A,scholarship_document B WHERE A.ReferenceNo=B.ReferenceNo AND A.StudentID='" + studentID + "' AND `Session`='" + session + "' AND FinalStatus!='Rejected'", "Student");
            List<object> dlist = new List<object>();
            if (dtcheck.Rows.Count > 0)
            {
                DataRow[] dr = dtcheck.Select("DocumentLock='Open'");
                DataTable dt31 = ExecuteMe.Select("SELECT Site from siteurls where Type='Tags' and Tag='Student Upload' order by Tag", "Student");
                display = "Yes";
                for (int i = 0; i < dtcheck.Rows.Count; i++)
                {
                    dlist.Add(new
                    {
                        Rejected = dtcheck.Rows[i]["Rejected"],
                        Lock = dtcheck.Rows[i]["Lock"],
                        On = dtcheck.Rows[i]["On"],
                        LockVisible = dr.Length > 0 ? "Yes" : "No",
                        DocLock = dtcheck.Rows[i]["DocumentLock"],
                        Remark = dtcheck.Rows[i]["Remark"],
                        Category = dtcheck.Rows[i]["Category"],
                        DocRequired = dtcheck.Rows[i]["DocRequired"],
                        Session = dtcheck.Rows[i]["Session"],
                        ScholarshipType = dtcheck.Rows[i]["ScholarshipType"],
                        Stage = dtcheck.Rows[i]["Stage"],
                        ApplicationNumber = dtcheck.Rows[i]["ApplicationNumber"],
                        PrevReceivedAmount = dtcheck.Rows[i]["PrevReceivedAmount"],
                        BankName = dtcheck.Rows[i]["BankName"],
                        AccountNumber = dtcheck.Rows[i]["AccountNumber"],
                        IfscCode = dtcheck.Rows[i]["IfscCode"],
                        BranchName = dtcheck.Rows[i]["BranchName"],
                        DocumentType = dtcheck.Rows[i]["DocumentType"],
                        Url = dt31.Rows[0][0].ToString() + "Scholarship/" + dtcheck.Rows[i]["EID"] + ".pdf",
                        Id = dtcheck.Rows[i]["Id"],
                        Uploaded = dtcheck.Rows[i]["Uploaded"],
                        Status = dtcheck.Rows[i]["Status"],
                        FinalStatus = dtcheck.Rows[i]["FinalStatus"],
                        Reason = dtcheck.Rows[i]["Reason"],
                        ReferenceNo = dtcheck.Rows[i]["ReferenceNo"],
                        EID = dtcheck.Rows[i]["EID"],
                        DocRemark = dtcheck.Rows[i]["DocRemark"].ToString() == "" ? "No" : dtcheck.Rows[i]["DocRemark"].ToString(),
                    });
                }
            }
            else
            {
                //DataTable dtReg = ExecuteMe.Select("SELECT * FROM registrations WHERE RegOn is not NULL AND PromoteStatus='Y' AND ID='" + studentID + "'", "Student"); // this code uncomment when required registration for scholarship
                DataTable dtReg = ExecuteMe.Select("SELECT * FROM registrations WHERE PromoteStatus='Y' AND ID='" + studentID + "'", "Student");
                if (dtReg.Rows.Count > 0)
                {
                    DataTable dt = ExecuteMe.Select("SELECT Text FROM othervalues WHERE Type='ScholarshipType'", "Student");
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(dt.Rows[i]["Text"].ToString());
                    }
                    DataTable dtBank = ExecuteMe.Select("SELECT Text FROM `othervalues` WHERE Type='Bank List' ORDER BY Text;", "Student");
                    for (int i = 0; i < dtBank.Rows.Count; i++)
                    {
                        banklist.Add(dtBank.Rows[i]["Text"].ToString());
                    }
                    DataTable dtC = ExecuteMe.Select("SELECT Category FROM student_master WHERE Student_ID='" + studentID + "';", "Student");
                    if (dtC.Rows.Count > 0)
                    {
                        cast = dtC.Rows[0][0].ToString();
                    }
                }
            }

            //Final Status Deleted means university deleted the scholarship ,Student never apply for scholarship again on same session
            DataTable dtDeletCheck = ExecuteMe.Select("SELECT FinalStatus,Reason FROM gla_student_management.scholarship WHERE `Session`='" + session + "' and StudentID='" + studentID + "' AND FinalStatus='Deleted'", "Student");
            string finalStatus = "No";
            if (dtDeletCheck.Rows.Count > 0)
            {
                finalStatus = dtDeletCheck.Rows[0]["Reason"].ToString();
            }
            return Json(new { cast = cast, stype = list, display = display, dlist = dlist, sess = session, blist = banklist, rlist = listReject, finalStatus = finalStatus }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SubmitScholarship(scholar s)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string studentID = "0";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }

            DataTable dtcheck = ExecuteMe.Select("SELECT * FROM `scholarship` WHERE `Session`='" + s.session + "' AND StudentID='" + studentID + "' AND FinalStatus='Pending'", "Student");
            if (dtcheck.Rows.Count == 0)
            {
                try
                {
                    string mycpi = "0";
                    DataTable dtReg = ExecuteMe.Select("SELECT MyCPI FROM registrations WHERE RegOn is not NULL AND PromoteStatus='Y' AND ID='" + studentID + "'", "Student");
                    if (dtReg.Rows.Count > 0) { mycpi = dtReg.Rows[0][0].ToString(); }
                    string query = "Select IFNULL(CAST(MAX(ReferenceNo)+1 as CHAR),CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'0001')) 'ReferenceNo' from scholarship where ReferenceNo like CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'%')";
                    DataTable dtRef = ExecuteMe.Select(query, "Student");
                    string[] details = Session["Details"].ToString().Split('#');

                    DataTable dtHOd = ExecuteMe.Select("SELECT Employee_Code,Employee_Name FROM `myhierarchy` WHERE Course_Code=" + details[3] + " AND ForPost='HOD' AND Semester='" + details[2] + "' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode)", "Student");
                    if (dtHOd.Rows.Count == 0)
                    {
                        return Content("Sorry! HOD Not Mapped.Please Contact Administrator");
                    }

                    string lecPer = "0.00";
                    //get current lecture attendance
                    DataTable dtLec = ExecuteMe.Select("SELECT ROUND(SUM(IF(A.`Status`!='L',A.`Status`,0))/SUM(IF(A.`Status`!='L',B.`Weight`,0))*100,2) 'LecPer' from gla_student_management.lecture_master B, gla_student_management.lecture_attendance A where A.Lecture_ID=B.Lecture_ID And A.Student_ID='" + studentID + "' GROUP BY A.Student_ID;", "Student");
                    if (dtLec.Rows.Count > 0)
                    {
                        lecPer = dtLec.Rows[0][0].ToString();
                    }

                    if (s.remark == null) s.remark = "";
                    if (s.prebAmount == null) s.prebAmount = "0";
                    string sub = "'" + mycpi + "'," + dtRef.Rows[0][0] + ",'" + Session["Student_RNO"] + "','" + Session["Student_Name"] + "','" + details[1] + "','" + details[3] + "','" + details[2] + "','" + studentID + "','" + s.category + "','" + s.session + "','" + s.form + "','" + s.stage + "','" + s.regno + "','" + s.prebAmount + "','" + s.bankName + "','" + s.accNo + "','" + s.ifsc + "','" + s.branch + "','" + s.remark.Replace("'", "`") + "',now(),'" + Request.UserHostAddress + "','" + lecPer + "'";
                    query = "INSERT into scholarship(MyCPI,ReferenceNo,UniversityRollNo,`Name`,Course,CourseCode,Semester,StudentID,Category,`Session`,ScholarshipType,Stage,ApplicationNumber,PrevReceivedAmount,BankName,AccountNumber,IfscCode,BranchName,Remark,SubmittedOn,SubmittedFrom,LecPercentage) VALUES(" + sub + ")";
                    ExecuteMe.DeleteInsertUpdate(query, "Student");

                    sub = "";
                    if (s.category == "GEN")
                    {
                        sub += " and Text!='Cast Certificate'";
                    }
                    ExecuteMe.Select("INSERT INTO scholarship_document(ReferenceNo,DocumentType,DocRequired,EmpCode,EmpName) SELECT distinct " + dtRef.Rows[0][0] + ",Text,SubText,'" + dtHOd.Rows[0][0] + "','" + dtHOd.Rows[0][1] + "' FROM othervalues WHERE Type='ScholarshipDocument' " + sub + "", "Student");
                }
                catch (Exception ex)
                {
                    return Content("Sorry! HOD Not Mapped.Please Contact Administrator");
                }
            }
            return Content("Scholarship Data Successfully Submitted");
        }
        [HttpPost]
        public ActionResult DeleteDocument(MyParameter dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string log = "Student Delete Document :" + Session["Student_Name"].ToString() + " " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + " " + Request.UserHostAddress;
            ExecuteMe.DeleteInsertUpdate("UPDATE scholarship_document SET EID=NULL,Uploaded='No',DocOpenLog=IF(DocOpenLog is NULL,'" + log + "',CONCAT(DocOpenLog,' | ','" + log + "')) WHERE ReferenceNo=" + dd.P2 + " AND Id=" + dd.P1 + "", "Student");
            //string ParentUrl = Export.GetParentOfRoot();
            //string folderPath = ParentUrl+ "/Students/Scholarship/";
            //if (System.IO.Directory.Exists(folderPath) == false)
            //{
            //    folderPath = folderPath + dd.P3 + ".pdf";
            //    if (System.IO.File.Exists(folderPath))
            //    {
            //        System.IO.File.Delete(folderPath);
            //    }
            //}
            return Content("Document Successfully Submitted");
        }

        [HttpPost]
        public ActionResult LockAllDocument(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string log = "Student Lock Document :" + Session["Student_Name"].ToString() + " " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + " " + Request.UserHostAddress;
            ExecuteMe.DeleteInsertUpdate("UPDATE scholarship_document SET DocumentLock='Locked',DocOpenLog=IF(DocOpenLog is NULL,'" + log + "',CONCAT(DocOpenLog,' | ','" + log + "')) WHERE ReferenceNo=" + dd.Text + "", "Student");
            ExecuteMe.DeleteInsertUpdate("update scholarship set `Lock`='Locked' where ReferenceNo=" + dd.Text + "", "Student");
            return Content("All Document Locked Successfully Submitted");
        }
        [HttpPost]
        public JsonResult UpdateProjectTitleSummerTraning(string GroupName, string ReferNo, string PTitle)
        {
            string msg = "";
            string Status = "";
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            try
            {
                ExecuteMe.DeleteInsertUpdate("UPDATE summer_traning_student SET ProjectTitle='" + PTitle + "' WHERE ReferenceNo='" + ReferNo + "' and GroupName='" + GroupName + "'", "Student");
                return Json(new { msg = "Project Title Updated Successfully!!!", Status = "Success" }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { msg = "Sorry!!!Some Error Occured!!!!", Status = "Failed" }, JsonRequestBehavior.DenyGet);
            }

        }
        [HttpPost]
        public ActionResult DeleteScholarship(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT * FROM scholarship WHERE `Lock`='Open' AND ReferenceNo=" + dd.Text + "", "Student");
            if (dt.Rows.Count > 0)
            {
                ExecuteMe.Select("delete FROM scholarship WHERE `Lock`='Open' AND ReferenceNo=" + dd.Text + "", "Student");
                ExecuteMe.Select("delete FROM scholarship_document WHERE  ReferenceNo=" + dd.Text + "", "Student");
            }
            return Content("Your Scholarship Details Deleted Successfully.");
        }

        public ActionResult SummerTraning()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        [HttpPost]
        public JsonResult checkSupervisorCount(string empId, string refernceNo)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string Mesg = "";
            bool Status = false;
            string myquery = "SELECT Type,Text from gla_student_management.othervalues WHERE Type='AllowMaximumSummerTraningGroupToFaculty'";
            DataTable dt1 = ExecuteMe.Select(myquery, "Student");
            string query = "SELECT  DISTINCT GroupName FROM gla_student_management.`summer_traning_student` WHERE SupervisorCode='" + empId + "' and ReferenceNo=" + refernceNo + "";
            //string query = "SELECT  DISTINCT GroupName FROM gla_student_management.`summer_traning_student` WHERE SupervisorCode='" + empId + "' and ReferenceNo='" + refernceNo + "'";
            DataTable dt = ExecuteMe.Select(query, "Student");
            int check1 = Convert.ToInt32(dt1.Rows[0][1].ToString());
            int check2 = Convert.ToInt32(dt.Rows.Count);
            if (check1 <= check2)
            {
                Mesg = "Sorry!!Can't Choose This Faculty Because This Faculty Already Added In `" + check2 + "` Groups.";
                Status = true;
            }
            return Json(new { Mesg = Mesg, Status = Status }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetStuListtoAllowInGroup(string GpName, string ReferenceNo)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string Mesg = "";
            bool Status = false;
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("SELECT GroupName From summer_traning_student WHERE GroupName LIKE '%" + GpName + "' and ReferenceNo='" + ReferenceNo + "' and Session ='" + Session[Application.AMS.ToString()] + "'", "Student");
            DataTable dt1 = ExecuteMe.Select("SELECT Type,Text from gla_student_management.othervalues WHERE Type='AllowMaximumStudentToSummerTraningGroup'", "Student");
            int check1 = Convert.ToInt32(dt.Rows.Count);
            int check2 = Convert.ToInt32(dt1.Rows[0][1].ToString());
            if (check1 >= check2)
            {
                Mesg = "Sorry!!Can't Choose This Group Becasue This Group Already Filled.";
                Status = true;
            }
            return Json(new { Mesg = Mesg, Status = Status }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetAllTraning()
        {

            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<object> list = new List<object>();
            List<string> RestrictedGroup = new List<string>();
            string showformQuery = "SELECT IF((DATE(NOW())>=VisibleFrom AND DATE(NOW())<=VisibleTo),'Yes','No')'ModuleVisible' from summer_traning_master A WHERE FIND_IN_SET(" + Session["Details"].ToString().Split('#')[3] + ",CourseCode)  AND `Session`=(Select CurrentSession from campus_session_mapping C WHERE C.IsActive=1 AND ApplicationCode=0 AND C.CampusCode=A.CampusCode and AdmissionSubSession='Summer')  AND `Status`='Active'";
            DataTable dtShowForm = ExecuteMe.Select(showformQuery, "Student");
            string CountMember = "";
            string GroupName = "";
            int totalgroup = 0;
            if (dtShowForm.Rows[0]["ModuleVisible"].ToString() == "Yes")
            {
                DataTable dtgroup = ExecuteMe.Select("SELECT (COUNT(*) div (SELECT CAST(Text as UNSIGNED) from gla_student_management.othervalues WHERE Type='AllowMaximumStudentToSummerTraningGroup') )+(SELECT Text from gla_student_management.othervalues WHERE Type='CreateExtraGroupForProjectAndInternShip') as 'Total Group',GROUP_CONCAT(GroupName) as 'groups' from summer_traning_student A,summer_traning_master B WHERE A.ReferenceNo=B.ReferenceNo and A.CourseCode='" + Session["Details"].ToString().Split('#')[3] + "' and A.`Session`=(Select CurrentSession from campus_session_mapping C WHERE C.IsActive=1 AND ApplicationCode=0 AND C.CampusCode=B.CampusCode and AdmissionSubSession='Summer') and  DATE(NOW())>=B.VisibleFrom AND DATE(NOW())<=VisibleTo;", "Student");
                totalgroup = Convert.ToInt32(dtgroup.Rows[0][0].ToString());
                GroupName = dtgroup.Rows[0][1].ToString();
                DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlAttendance'", "Student");
                DataTable dt = ExecuteMe.Select("SELECT A.Sem,DATE_FORMAT(StartDate,'%d.%m.%Y') as StartDate,SynopsysUploaded,FirstStepCompleted,ProjectTitle,GroupName,A.ReferenceNo,B.Id,A.Type,A.Days,Title,Description,DATE_FORMAT(CompleteDate,'%d.%m.%Y') 'ComDate',DATE_FORMAT(CompleteDate,'%Y-%m-%d') 'CompleteDate',SupervisorReq,ProgressReq,ProgressFrequency,StuUploaded FROM summer_traning_master A,summer_traning_student B WHERE A.ReferenceNo=B.ReferenceNo AND B.StudentID=" + Session["Student_ID"] + " AND B.`Session`='" + Session[Application.AMS.ToString()] + "' and A.`Status`='Active'", "Student");
                DataTable dtMembersCount = ExecuteMe.Select("SELECT Count(*) as TotalMemberInGroup FROM summer_traning_student WHERE GroupName = '" + dt.Rows[0]["GroupName"].ToString() + "' and ReferenceNo='" + dt.Rows[0]["ReferenceNo"].ToString() + "'", "Student");
                CountMember = dtMembersCount.Rows[0]["TotalMemberInGroup"].ToString();

                DataTable restrictedGroup = ExecuteMe.Select("SELECT COUNT(GroupName),GroupName from summer_traning_student A,summer_traning_master B WHERE A.ReferenceNo=B.ReferenceNo and A.CourseCode='" + Session["Details"].ToString().Split('#')[3] + "' and A.`Session`=(Select CurrentSession from campus_session_mapping C WHERE C.IsActive=1 AND ApplicationCode=0 AND C.CampusCode=A.CampusCode and AdmissionSubSession='Summer') and  DATE(NOW())>=B.VisibleFrom AND DATE(NOW())<=VisibleTo GROUP BY GroupName HAVING COUNT(GroupName)>=(SELECT CAST(Text AS UNSIGNED) from gla_student_management.othervalues WHERE Type='AllowMaximumStudentToSummerTraningGroup')", "Student");

                for (int i = 0; i < restrictedGroup.Rows.Count; i++)
                {
                    RestrictedGroup.Add(restrictedGroup.Rows[i]["GroupName"].ToString());
                }

                foreach (DataRow item in dt.Rows)
                {
                    list.Add(new
                    {
                        ViewDocId = dtUrl.Rows[0][0].ToString() + "/Students/SummerTraning/ApprovalForm/" + Export.GenerateEncrypterFileName(item["ReferenceNo"].ToString() + item["GroupName"].ToString()) + ".pdf",
                        Id = item["Id"],
                        GroupName = item["GroupName"],
                        Type = item["Type"],
                        Days = item["Days"],
                        Title = item["Title"],
                        Desc = item["Description"],
                        CompleteDate = item["CompleteDate"],
                        ComDate = item["ComDate"],
                        SupReq = item["SupervisorReq"],
                        ProReq = item["ProgressReq"],
                        ProFre = item["ProgressFrequency"],
                        Sub = item["StuUploaded"],
                        Sem = item["Sem"],
                        RefNo = item["ReferenceNo"],
                        PTitle = item["ProjectTitle"],
                        StartDate = item["StartDate"],
                        FirstStepCompleted = item["FirstStepCompleted"],
                        SynopsysUploaded = item["SynopsysUploaded"],

                    });
                }
            }
            return Json(new { list = list, dtMembersCount = CountMember, TotalGroup = totalgroup, GroupNames = GroupName, RestrictGroup = RestrictedGroup }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetBasicSummerTraing(string sem, string rf, string refenceNo)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<object> list = new List<object>();
            List<string> listD = new List<string>();
            List<object> GroupMemList = new List<object>();

            List<object> listAreas = new List<object>();
            List<SummerTran> listGroupInfo = new List<SummerTran>();
            string submitted = "No";
            DataTable dt3 = ExecuteMe.Select("SELECT * FROM summer_traning_student WHERE Id='" + rf + "' AND FirstStepCompleted=0", "Attendance");
            //if (dt3.Rows.Count <= 0)
            if (dt3.Rows.Count > 0)
            {
                DataTable dt = ExecuteMe.Select("SELECT A.ReferenceNo, A.Sem,B.Id,A.Type,A.Days,Title,Description,DATE_FORMAT(CompleteDate,'%d.%m.%Y') 'ComDate',DATE_FORMAT(CompleteDate,'%Y-%m-%d') 'CompleteDate',DATE_FORMAT(StartDate,'%Y-%m-%d') as StartDate,SupervisorReq,ProgressReq,ProgressFrequency FROM summer_traning_master A,summer_traning_student B WHERE A.ReferenceNo=B.ReferenceNo AND B.Id=" + rf + "", "Student");
                foreach (DataRow item in dt.Rows)
                {
                    list.Add(new
                    {
                        Id = item["Id"],
                        Type = item["Type"],
                        Days = item["Days"],
                        Title = item["Title"],
                        Desc = item["Description"],
                        CompleteDate = item["CompleteDate"],
                        ComDate = item["ComDate"],
                        StartDate = item["StartDate"],
                        SupReq = item["SupervisorReq"],
                        ProReq = item["ProgressReq"],
                        ProFre = item["ProgressFrequency"],
                        Sem = item["Sem"],
                        ReferenceNo = item["ReferenceNo"]
                    });
                }
                dt = ExecuteMe.Select("SELECT DISTINCT State FROM stateanddistrict where Country='INDIA' ORDER BY State", "Student");
                foreach (DataRow item in dt.Rows)
                {
                    listD.Add(item["State"].ToString());
                }
                dt = ExecuteMe.Select("SELECT DISTINCT ResearchArea From salary_management.research_areas_approvals_employee where FIND_IN_SET(" + Session["Details"].ToString().Split('#')[3] + ",Course_Code) ORDER BY ResearchArea", "Student");
                foreach (DataRow item in dt.Rows)
                {
                    listAreas.Add(new
                    {
                        ResearchArea = item["ResearchArea"],
                    });
                }

                string querych = "SELECT DISTINCT GroupName,ProjectTitle,SupervisorCode,SupervisorName,SupervisorArea,ArragedBy,OrgName,OrgCountry,OrgState,OrgDistrict,OrgAddress,OrgEmail,OrgContact,RelContact,RelDesg,RelEmail,RelPersonName,DATE_FORMAT(ExpStartDate,'%m/%d/%Y') 'ExpStartDate',DATE_FORMAT(ExpComDate,'%m/%d/%Y') 'ExpComDate' FROM summer_traning_student WHERE ReferenceNo=" + refenceNo + " and GroupName is not NULL ORDER BY GroupName";
                dt = ExecuteMe.Select(querych, "Student");
                foreach (DataRow item in dt.Rows)
                {
                    listGroupInfo.Add(new SummerTran
                    {
                        arrangedBy = item["ArragedBy"].ToString(),
                        dfrom = item["ExpStartDate"].ToString(),
                        dto = item["ExpComDate"].ToString(),
                        GroupName = item["GroupName"].ToString(),
                        orgAddress = item["OrgAddress"].ToString(),
                        orgContact = item["OrgContact"].ToString(),
                        orgDist = item["OrgDistrict"].ToString(),
                        orgEmail = item["OrgEmail"].ToString(),
                        orgName = item["OrgName"].ToString(),
                        orgState = item["OrgState"].ToString(),
                        projectTitle = item["ProjectTitle"].ToString(),
                        relContact = item["RelContact"].ToString(),
                        relDesg = item["RelDesg"].ToString(),
                        relEmail = item["RelEmail"].ToString(),
                        relName = item["RelPersonName"].ToString(),
                        SupervisorArea = item["SupervisorArea"].ToString(),
                        supervisor = item["SupervisorCode"].ToString() + "#" + item["SupervisorName"].ToString()
                    });
                }
            }
            else
            {
                submitted = "Yes";
                DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlAttendance'", "Student");
                DataTable dt = ExecuteMe.Select("SELECT GroupName,StuUploaded,Domain,FinalReportSubmitted,CompanyFeedback,SupervisorArea,LearningFeedback,B.ReferenceNo,ProjectTitle,A.Sem,B.Id,A.Type,A.Days,Title,Description,DATE_FORMAT(CompleteDate,'%d.%m.%Y') 'ComDate',DATE_FORMAT(CompleteDate,'%Y-%m-%d') 'CompleteDate',SupervisorReq,ProgressReq,ProgressFrequency, SupervisorName,ArragedBy,OrgName,OrgCountry,OrgState,OrgDistrict,OrgAddress,OrgEmail,OrgContact,RelPersonName,RelDesg,RelContact,RelEmail,DATE_FORMAT(ExpStartDate,'%d.%m.%Y') 'Start' ,DATE_FORMAT(ExpComDate,'%d.%m.%Y') 'End',DATE_FORMAT(UpdateOn,'%d.%m.%Y') 'On',B.GroupName,B.ReferenceNo,SynopsysUploaded,DATE_FORMAT(SynopsysUploadedOn,'%d-%m-%Y') 'SynopsysUploadedOn',DATE_FORMAT(FinalPresentationUploadedOn,'%d-%m-%Y') FinalPresentationUploadedOn,FinalPresentationUploaded,CertificateUploaded,DATE_FORMAT(CertificateUploadedOn,'%d-%m-%Y') CertificateUploadedOn,FinalReportUploaded,DATE_FORMAT(FinalReportUploadedOn,'%d-%m-%Y') FinalReportUploadedOn,PartialFinalReportUploaded,DATE_FORMAT(PartialFinalReportUploadedOn,'%d-%m-%Y') PartialFinalReportUploadedOn,DATE_FORMAT(B.SubOn,'%d-%m-%Y') SubOn  FROM summer_traning_master A,summer_traning_student B WHERE A.ReferenceNo=B.ReferenceNo AND B.Id=" + rf + " AND FirstStepCompleted=1", "Attendance");
                string queryfetchAllGroupStudent = "SELECT a.UniversityRoll, b.RNo,b.`Name` FROM `summer_traning_student` a,registrations b WHERE a.UniversityRoll = b.RNo and ReferenceNo = '" + refenceNo + "' and GroupName = '" + dt.Rows[0]["GroupName"].ToString() + "'";
                DataTable dt6 = ExecuteMe.Select(queryfetchAllGroupStudent, "Attendance");
                foreach (DataRow item5 in dt6.Rows)
                {
                    GroupMemList.Add(new
                    {
                        UniversityRoll = item5["UniversityRoll"],
                        Name = item5["Name"],
                    });
                }

                foreach (DataRow item in dt.Rows)
                {
                    List<object> listPro = new List<object>();
                    string que = "SELECT ProgressRound,Marks,TaskDone,Feedback,NextTask,DATE_FORMAT(UploadOn,'%d.%m.%Y') 'On' FROM summer_traning_progress WHERE StsId=" + item["Id"].ToString() + " and UploadOn is not null ORDER BY ProgressRound";
                    DataTable dt2 = ExecuteMe.Select(que, "Student");
                    foreach (DataRow item2 in dt2.Rows)
                    {
                        listPro.Add(new
                        {
                            ProgressRound = item2["ProgressRound"],
                            TaskDone = item2["TaskDone"],
                            Feedback = item2["Feedback"],
                            NextTask = item2["NextTask"],
                            Marks = item2["Marks"],
                            On = item2["On"]
                        });
                    }
                    string encId = Export.GenerateEncrypterFileName(item["Id"].ToString());
                    list.Add(new
                    {
                        Id = dtUrl.Rows[0][0].ToString() + "/Students/SummerTraning/ApprovalForm/" + Export.GenerateEncrypterFileName(item["ReferenceNo"].ToString() + item["GroupName"].ToString()) + ".pdf",
                        StuUploaded = item["StuUploaded"],
                        GroupName = item["GroupName"],
                        SupervisorArea = item["SupervisorArea"],
                        Type = item["Type"],
                        Days = item["Days"],
                        Title = item["ProjectTitle"],
                        Desc = item["Description"],
                        CompleteDate = item["CompleteDate"],
                        ComDate = item["ComDate"],
                        SupReq = item["SupervisorReq"],
                        ProReq = item["ProgressReq"],
                        ProFre = item["ProgressFrequency"],
                        Supervisor = item["SupervisorName"],
                        ArragedBy = item["ArragedBy"],
                        OrgName = item["OrgName"],
                        OrgState = item["OrgState"],
                        OrgDistrict = item["OrgDistrict"],
                        OrgAddress = item["OrgAddress"],
                        OrgEmail = item["OrgEmail"],
                        OrgContact = item["OrgContact"],
                        RelName = item["RelPersonName"],
                        RelDesg = item["RelDesg"],
                        RelContact = item["RelContact"],
                        RelEmail = item["RelEmail"],
                        Start = item["Start"],
                        End = item["End"],
                        On = item["On"],
                        Sem = item["Sem"],
                        tid = item["Id"].ToString(),
                        FinalReportSubmitted = item["FinalReportSubmitted"].ToString(),
                        Domain = item["Domain"].ToString(),
                        CompanyFeedback = item["CompanyFeedback"].ToString(),
                        LearningFeedback = item["LearningFeedback"].ToString(),
                        ReferenceNo = item["ReferenceNo"].ToString(),
                        CC = dtUrl.Rows[0][0].ToString() + "/Students/SummerTraning/Certificate/" + encId + ".pdf",
                        FR = dtUrl.Rows[0][0].ToString() + "/Students/SummerTraning/FinalReport/" + encId + ".pdf",
                        FinalPresentationUrl = dtUrl.Rows[0][0].ToString() + "/Students/SummerTraning/FinalPresentation/" + encId + ".pdf",
                        PartialFinalReportUrl = dtUrl.Rows[0][0].ToString() + "/Students/SummerTraning/PartialFinalReport/" + encId + ".pdf",
                        SynopsysUrl = dtUrl.Rows[0][0].ToString() + "/Students/SummerTraning/Synopsys/" + encId + ".pdf",
                        SubOn = item["SubOn"],
                        SynopsysUploaded = item["SynopsysUploaded"],
                        SynopsysUploadedOn = item["SynopsysUploadedOn"].ToString(),
                        FinalReportUploaded = item["FinalReportUploaded"],
                        FinalReportUploadedOn = item["FinalReportUploadedOn"].ToString(),
                        CertificateUploaded = item["CertificateUploaded"],
                        CertificateUploadedOn = item["CertificateUploadedOn"].ToString(),
                        FinalPresentationUploaded = item["FinalPresentationUploaded"],
                        FinalPresentationUploadedOn = item["FinalPresentationUploadedOn"].ToString(),
                        PartialFinalReportUploaded = item["PartialFinalReportUploaded"],
                        PartialFinalReportUploadedOn = item["PartialFinalReportUploadedOn"].ToString(),

                        Pro = listPro
                    });
                }
            }
            return Json(new { GroupMemList = GroupMemList, listAreas = listAreas, list = list, listD = listD, submitted = submitted, listGroupInfo = listGroupInfo }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetEmployeeAccordingToArea(Param P)
        {
            List<object> listE = new List<object>();
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT A.employee_code as 'code', CAST(CONCAT(A.employee_code,'#',first_name) AS CHAR) 'Value',CAST(CONCAT(first_name,' @ ',santioneddeptt) AS CHAR) 'Text' FROM salary_management.emp_master A,salary_management.research_areas_approvals_employee B WHERE A.staff_type='TEACHING' AND A.`status`='ACTIVE' And B.ResearchArea ='" + P.RAreaOP + "' and FIND_IN_SET(" + Session["Details"].ToString().Split('#')[3] + ",Course_Code) and A.employee_code=B.Employee_Code ORDER BY first_name; ", "Student");
            foreach (DataRow item in dt.Rows)
            {

                //if (b.Rows.Count == 0)
                {
                    listE.Add(new
                    {
                        Text = item["Text"],
                        Value = item["Value"].ToString().Trim(),
                    });
                }

            }
            return Json(new { listE = listE }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ContentResult FinalSummerTraningSubmit(Param P)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            string qu = "UPDATE summer_traning_student SET FinalReportSubmitted='Yes',CompanyFeedback='" + P.P2.Replace("'", "").Replace("#", "") + "',LearningFeedback='" + P.P3.Replace("'", "").Replace("#", "") + "',FRSubOn=NOW(),FRSubFrom='" + Request.UserHostAddress + "',FRSubBy='" + Session["Student_RNO"] + "',Domain='" + P.P4 + "' WHERE Id=" + P.P1 + "";
            ExecuteMe.DeleteInsertUpdate(qu, "Student");
            return Content("Final Details Submitted Successfully");
        }

        public FileResult DownloadFile(DropdownTextValue dd)
        {
            Guid g = Guid.NewGuid();
            string actualPath = dd.Text;

            Stream rtn = null;
            HttpWebRequest aRequest = (HttpWebRequest)WebRequest.Create(actualPath);
            HttpWebResponse aResponse = (HttpWebResponse)aRequest.GetResponse();
            rtn = aResponse.GetResponseStream();
            return File(rtn, "application/zip", g.ToString() + ".zip");
        }
        [HttpPost]
        public JsonResult GetCompanyName(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string query = "";
            if (dd.Value == "Company")
            {
                query = "SELECT CompanyName FROM `company_master` WHERE CompanyName LIKE '" + "%" + dd.Text + "%" + "' ORDER BY CompanyName LIMIT 50";
            }
            else
            {
                query = "SELECT  District 'CompanyName' FROM gla_student_management.stateanddistrict WHERE State='" + dd.Text + "' ORDER BY District";
            }
            DataTable dt = ExecuteMe.Select(query, "Placement");
            List<string> list = new List<string>();
            foreach (DataRow item in dt.Rows)
            {
                list.Add(item["CompanyName"].ToString());
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ContentResult SubmitSummerTraning(SummerTran s)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string query1 = "";
            string query2 = "";
            string cond = "";
            string cond1 = "";
            DataTable dtcheck = ExecuteMe.Select("SELECT DISTINCT ReferenceNo,GroupName,StuUploaded,SubFrom,SubOn FROM `summer_traning_student` WHERE GroupName='" + s.GroupName + "' and ReferenceNo ='" + s.Refernid + "' and StuUploaded=1 ", "Student");
            if (dtcheck.Rows.Count > 0)
            {
                cond = ",StuUploaded = 1,SubOn=STR_TO_DATE('" + dtcheck.Rows[0]["SubOn"].ToString() + "', '%m/%d/%Y %h:%i:%s %p'),SubFrom = STR_TO_DATE('" + dtcheck.Rows[0]["SubOn"].ToString() + "', '%m/%d/%Y %h:%i:%s %p')";

            }
            if (s.supervisor == "" || s.supervisor == "undefined" || s.supervisor == null)
            {
                query1 = "UPDATE summer_traning_student set FirstStepCompleted=1, ProjectTitle='" + s.projectTitle.Replace("'", "").Replace("#", "") + "',ArragedBy='" + s.arrangedBy + "',OrgName='" + s.orgName + "',OrgCountry='India',OrgState='" + s.orgState + "',OrgDistrict='" + s.orgDist + "',OrgAddress='" + s.orgAddress.Replace("'", "`") + "',OrgEmail='" + s.orgEmail + "',OrgContact='" + s.orgContact + "',RelPersonName='" + s.relName + "',RelDesg='" + s.relDesg + "',RelContact='" + s.relContact + "',RelEmail='" + s.relEmail + "',ExpStartDate='" + Convert.ToDateTime(s.dfrom).ToString("yyyy-MM-dd") + "',ExpComDate='" + Convert.ToDateTime(s.dto).ToString("yyyy-MM-dd") + "',UpdateOn=now(),UpdateFrom='" + Request.UserHostAddress + "',GroupName='" + s.GroupName + "' WHERE Id=" + s.Id + "";
            }
            else
            {
                query1 = "UPDATE summer_traning_student set FirstStepCompleted=1, ProjectTitle='" + s.projectTitle.Replace("'", "").Replace("#", "") + "',SupervisorName='" + s.supervisor.Split('#')[1] + "',SupervisorArea='" + s.PArea + "', SupervisorCode='" + s.supervisor.Split('#')[0] + "',ArragedBy='" + s.arrangedBy + "',OrgName='" + s.orgName + "',OrgCountry='India',OrgState='" + s.orgState + "',OrgDistrict='" + s.orgDist + "',OrgAddress='" + s.orgAddress.Replace("'", "`") + "',OrgEmail='" + s.orgEmail + "',OrgContact='" + s.orgContact + "',RelPersonName='" + s.relName + "',RelDesg='" + s.relDesg + "',RelContact='" + s.relContact + "',RelEmail='" + s.relEmail + "',ExpStartDate='" + Convert.ToDateTime(s.dfrom).ToString("yyyy-MM-dd") + "',ExpComDate='" + Convert.ToDateTime(s.dto).ToString("yyyy-MM-dd") + "',UpdateOn=now(),UpdateFrom='" + Request.UserHostAddress + "',GroupName='" + s.GroupName + "'" + cond + "  WHERE Id=" + s.Id + "";
            }

            DataTable DtcheckSynopsys = ExecuteMe.Select("SELECT DISTINCT ReferenceNo,GroupName,SynopsysUploaded,SynopsysUploadedOn FROM `summer_traning_student` WHERE GroupName='" + s.GroupName + "' and ReferenceNo ='" + s.Refernid + "' and SynopsysUploaded=1 ", "Student");


            ExecuteMe.DeleteInsertUpdate(query1, "Attendance");
            if (DtcheckSynopsys.Rows.Count > 0)
            {
                cond1 = ",SynopsysUploaded = 1,SynopsysUploadedOn = '" + DtcheckSynopsys.Rows[0]["SynopsysUploadedOn"].ToString() + "'";
            }
            if (s.supervisor != "" && s.supervisor != "undefined" && s.supervisor != null)
            {
                if (cond1 != "")
                {


                    query2 = "UPDATE summer_traning_student set FirstStepCompleted=1, ProjectTitle='" + s.projectTitle.Replace("'", "").Replace("#", "") + "',SupervisorName='" + s.supervisor.Split('#')[1] + "',SupervisorArea='" + s.PArea + "', SupervisorCode='" + s.supervisor.Split('#')[0] + "',ArragedBy='" + s.arrangedBy + "',OrgName='" + s.orgName + "',OrgCountry='India',OrgState='" + s.orgState + "',OrgDistrict='" + s.orgDist + "',OrgAddress='" + s.orgAddress.Replace("'", "`") + "',OrgEmail='" + s.orgEmail + "',OrgContact='" + s.orgContact + "',RelPersonName='" + s.relName + "',RelDesg='" + s.relDesg + "',RelContact='" + s.relContact + "',RelEmail='" + s.relEmail + "',ExpStartDate='" + Convert.ToDateTime(s.dfrom).ToString("yyyy-MM-dd") + "',ExpComDate='" + Convert.ToDateTime(s.dto).ToString("yyyy-MM-dd") + "',UpdateOn=now(),UpdateFrom='" + Request.UserHostAddress + "',GroupName='" + s.GroupName + "'" + cond1 + "  WHERE Id=" + s.Id + "";
                    ExecuteMe.DeleteInsertUpdate(query2, "Attendance");
                }
            }


            DataTable dt = ExecuteMe.Select("SELECT ROUND(DATEDIFF(CompleteDate,StartDate)/ProgressFrequency,0),ReferenceNo  FROM summer_traning_master WHERE ProgressReq='Yes' AND SupervisorReq='Yes' AND ReferenceNo=(SELECT A.ReferenceNo FROM summer_traning_student A WHERE Id=" + s.Id + ")", "Student");
            string query = "";
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < Convert.ToInt32(dt.Rows[0][0]); i++)
                {
                    DataTable dtCheck = ExecuteMe.Select("select * from summer_traning_progress where ReferenceNo=" + dt.Rows[0][1] + " and StsId=" + s.Id + " and StudentID=" + Session["Student_ID"] + " and ProgressRound=" + (i + 1) + "", "Student");
                    if (dtCheck.Rows.Count == 0)
                    {
                        query += "(" + dt.Rows[0][1] + "," + s.Id + "," + Session["Student_ID"] + "," + (i + 1) + "),";
                    }
                }
            }
            if (query.Length > 1)
                ExecuteMe.DeleteInsertUpdate("INSERT into summer_traning_progress(ReferenceNo,StsId,StudentID,ProgressRound) VALUES " + query.Substring(0, query.Length - 1), "Student");
            return Content("Traning Details Submitted Successfully");
        }
        [HttpPost]

        // GLAU Club
        public ActionResult ClubEvent()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.CheckClubAdmin(Session["Student_RNO"].ToString()))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public JsonResult GetClub()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("SELECT ClubName,Description,Id,Logo,Category,OpenTime,CloseTime FROM club_master WHERE AdminCode='" + Session["Student_RNO"] + "' AND `Status`='Active';", "Student");
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    ClubName = item["ClubName"],
                    Description = item["Description"],
                    Id = item["Id"],
                    Logo = item["Logo"],
                    Category = item["Category"],
                    OpenTime = item["OpenTime"],
                    CloseTime = item["CloseTime"],
                });
            }
            return Json(new { list }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetRoleCourse()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<string> role = new List<string>();
            DataTable dt = ExecuteMe.Select("SELECT Text FROM othervalues WHERE Type='Event Role'", "Student");
            foreach (DataRow item in dt.Rows)
            {
                role.Add(item["Text"].ToString());
            }
            List<object> course = new List<object>();
            dt = ExecuteMe.Select("SELECT DISTINCT Main,Course,MySem,MyCourseCode FROM registrations WHERE PromoteStatus='Y' AND Main!='Ph.D.' ORDER BY Course,MySem", "Student");
            foreach (DataRow item in dt.Rows)
            {
                course.Add(new
                {
                    Code = item["MyCourseCode"],
                    Course = item["Course"],
                    Sem = item["MySem"],
                    Main = item["Main"],
                    Sel = false,
                });
            }
            return Json(new { role, course }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult ValidateStudent(Param p)
        {
            string msg = "";
            if (Session["Student_ID"] == null)
            {
                msg = "Session Out.Please Re-Login";
            }
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("SELECT RNo,Course,MySem,`Name`,Gender,PaidAmount,MobS,MEmail FROM registrations  WHERE RNo='" + p.P1 + "'", "Student");
            if (dt.Rows.Count > 0)
            {
                string url = "";
                string query = "SELECT Tag,Site from siteurls where Type='Tags' order by Tag";
                DataTable dt31 = ExecuteMe.Select(query, "Student");
                DataRow[] DRS = dt31.Select("Tag='BaseUrlExamPhoto'");
                if (DRS.Length > 0)
                {
                    url = DRS[0]["Site"] + "/" + dt.Rows[0]["RNo"] + ".jpg";
                }

                list.Add(new
                {
                    Url = url,
                    RNo = dt.Rows[0]["RNo"].ToString(),
                    Course = dt.Rows[0]["Course"].ToString(),
                    Sem = dt.Rows[0]["MySem"].ToString(),
                    Name = dt.Rows[0]["Name"].ToString(),
                    Gender = dt.Rows[0]["Gender"].ToString(),
                    Type = dt.Rows[0]["PaidAmount"].ToString(),
                    Mob = dt.Rows[0]["MobS"].ToString(),
                    Email = dt.Rows[0]["MEmail"].ToString(),
                });
            }

            return Json(new { msg, list }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult AddEvent(EventDetails pp)
        {

            string msg = "";
            if (Session["Student_ID"] == null)
            {
                msg = "Session Out.Please Re-Login";
            }

            DataTable dtAll = ExecuteMe.Select("SELECT * FROM event_calendar WHERE EventStatus='Active' and EventName='" + pp.eventName + "' AND MasterId='" + pp.MasterId + "' and EventStart='" + Convert.ToDateTime(pp.estart).ToString("yyyy-MM-dd") + "' ", "Student");
            if (dtAll.Rows.Count == 0)
            {
                string fee = "0", member = "1";
                if (pp.feeReq == "Yes") { fee = pp.entryFee; }
                if (pp.pCat == "Team") { member = pp.tMember; }
                ExecuteMe.DeleteInsertUpdate("INSERT INTO event_calendar(`Session`,Caption,Message,Department,Venue,EventType,`Status`,StartOn,ExpireOn,UploadedOn,UploadedByID,UploadedByName,UploadFrom,MasterId,ClubName,EventName,Description,ResStart,ResEnd,EventStart,EventEnd,TotalTeam,FoodFacility,StayFacility,CurYear,CurMonth,EntryFeeApply,EntryFeeOther,EntryFeeGlau,EventStatus,ParticipantsCategory,ParticipantsType,MemberInTeam,Rule) VALUES('" + Session[Application.AMS.ToString()] + "','" + pp.eventName + "','" + pp.desc.Replace("'", "") + "','" + pp.club + "','" + pp.Venue + "','" + pp.eventType + "','Approved','" + Convert.ToDateTime(pp.estart).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(pp.eend).ToString("yyyy-MM-dd") + "',NOW(),'" + Session["Student_RNO"] + "','" + Session["Student_Name"] + "','" + Request.UserHostAddress + "','" + pp.MasterId + "','" + pp.club + "','" + pp.eventName + "','" + pp.desc.Replace("'", "") + "','" + Convert.ToDateTime(pp.rstart).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(pp.rend).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(pp.estart).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(pp.eend).ToString("yyyy-MM-dd") + "','1','No','No','" + DateTime.Now.Year + "','" + DateTime.Now.ToString("MM") + "','" + pp.feeReq + "','" + fee + "','" + fee + "','Active','" + pp.pCat + "','" + pp.pType.Substring(0, pp.pType.Length - 1) + "','" + member + "','" + pp.rules.Replace("'", "") + "')", "Student");
                DataTable dt = ExecuteMe.Select("SELECT MAX(TransactionID) FROM event_calendar", "Student");
                string query = "", sub = "";
                for (int i = 0; i < pp.Member.Count; i++)
                {
                    sub += "(" + pp.MasterId + ",'" + pp.club + "'," + dt.Rows[0][0].ToString() + ",'" + pp.eventName + "','" + pp.Member[i].Role + "','" + pp.Member[i].Code + "','" + pp.Member[i].Name + "','" + pp.Member[i].Course + "','Student','" + Session["Student_RNO"] + "',now(),'" + Request.UserHostAddress + "','" + pp.Member[i].RoleDesc.Replace("'", "`") + "'),";
                }
                query = "INSERT into club_event_member(MasterId,ClubName,EventId,EventName,Role,`Code`,`Name`,Course,MemberType,SubBy,SubOn,SubFrom,RoleDescription) VALUES " + sub.Substring(0, sub.Length - 1) + "";
                ExecuteMe.DeleteInsertUpdate(query, "Student");
                query = ""; sub = "";
                for (int i = 0; i < pp.Course.Count; i++)
                {
                    if (pp.Course[i].Sel == true)
                    {
                        sub += "(" + dt.Rows[0][0] + ",'" + pp.Course[i].Code + "','" + pp.Course[i].Sem + "','" + pp.Course[i].Main + "','" + pp.Course[i].Course + "'),";
                    }
                }
                query = "INSERT into event_calendar_courses(MainID,PCourseCode,PSemester,PCouse,PBranch) VALUES " + sub.Substring(0, sub.Length - 1) + "";
                ExecuteMe.DeleteInsertUpdate(query, "Student");
                return Json(new { msg = msg, Id = dt.Rows[0][0].ToString(), alt = "" }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                return Json(new { msg = msg, Id = "", alt = "Sorry " + pp.eventName + " Already Created" }, JsonRequestBehavior.DenyGet);
            }

        }
        [HttpPost]
        public JsonResult GetEventDetails(DropdownTextValue dd)
        {
            string msg = "";
            if (Session["Student_ID"] == null)
            {
                msg = "Session Out.Please Re-Login";
            }
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("SELECT Venue,TransactionID,MasterId,ClubName,EventName,Description,DATE_FORMAT(ResStart,'%d %b,%Y') 'ResStart',DATE_FORMAT(ResEnd,'%d %b,%Y') 'ResEnd',DATE_FORMAT(EventStart,'%d %b,%Y') 'EventStart',DATE_FORMAT(EventEnd,'%d %b,%Y') 'EventEnd',TotalTeam,MemberInTeam,FoodFacility,StayFacility,CurYear,CurMonth,EntryFeeApply,EntryFeeOther,EntryFeeGlau,EventStatus,DATE_FORMAT(UploadedOn,'%d %b,%Y') 'On',Poster,CAST(IF(EventStart=EventEnd,DATE_FORMAT(EventStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(EventStart,'%d %b'),'-',DATE_FORMAT(EventEnd,'%d %b,%Y'))) AS CHAR) 'event',CAST(IF(ResStart=ResEnd,DATE_FORMAT(ResStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(ResStart,'%d %b'),'-',DATE_FORMAT(ResEnd,'%d %b,%Y'))) AS CHAR) 'reg',ParticipantsType,DATEDIFF(EventEnd,DATE(NOW())) 'Flag' FROM event_calendar WHERE EventStatus='Active' and MasterId=" + dd.Text + " ORDER BY EventStart DESC", "Student");
            foreach (DataRow item in dt.Rows)
            {
                List<object> listMem = new List<object>();
                DataTable dtmem = ExecuteMe.Select("SELECT Role,`Name`,Course FROM club_event_member WHERE EventId=" + item["TransactionID"] + "", "Student");
                foreach (DataRow mem in dtmem.Rows)
                {
                    listMem.Add(new
                    {
                        Role = mem["Role"],
                        Name = mem["Name"],
                        Course = mem["Course"]
                    });
                }
                list.Add(new
                {
                    Member = listMem,
                    EventDt = item["event"],
                    RegtDt = item["reg"],
                    Id = item["TransactionID"],
                    MasterId = item["MasterId"],
                    ClubName = item["ClubName"],
                    EventName = item["EventName"],
                    Description = item["Description"],
                    ResStart = item["ResStart"],
                    ResEnd = item["ResEnd"],
                    EventStart = item["EventStart"],
                    EventEnd = item["EventEnd"],
                    TotalTeam = item["TotalTeam"],
                    PlayerInTeam = item["MemberInTeam"],
                    FoodFacility = item["FoodFacility"],
                    StayFacility = item["StayFacility"],
                    CurYear = item["CurYear"],
                    CurMonth = item["CurMonth"],
                    EntryFeeApply = item["EntryFeeApply"],
                    EntryFeeOther = item["EntryFeeOther"],
                    EntryFeeGlau = item["EntryFeeGlau"],
                    EventStatus = item["EventStatus"],
                    On = item["On"],
                    Poster = item["Poster"],
                    pType = item["ParticipantsType"],
                    Venue = item["Venue"],
                    Flag = Convert.ToInt32(item["Flag"]) >= 0 ? "Active" : "Expired",
                });
            }

            return Json(new { msg, list }, JsonRequestBehavior.DenyGet);
        }
        //End GLAU Club
        public ActionResult ValueAddedCourse(string Roll = "")
        {
            if (!string.IsNullOrEmpty(Roll))
            {
                Export.SessionReAssign(Export.Decrypt(Roll));
            }
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            return View();
        }
        [HttpPost]
        public JsonResult GetVACBacic()
        {
            if (Session["Student_ID"] == null) return null;
            string baseUrl = "", allowFeedback = "No";
            DataTable dt31 = (DataTable)Session["Base"];
            DataRow[] DRS = dt31.Select("Tag='BaseUrlPayroll'");
            if (DRS.Length > 0)
            {
                baseUrl = DRS[0]["Site"].ToString();
            }
            DataTable dtBasic = ExecuteMe.Select("SELECT A.Course_Code 'MyCourseCode',MyYear 'Semester' FROM gla_student_management.student_semester A,gla_student_management.semtocourse B WHERE A.Course_Code=B.Course_Code AND A.Semester=B.Semester AND MRollNo='" + Session["Student_RNO"] + "'", "Student");
            if (dtBasic.Rows.Count <= 0) return null;

            MySqlCommand mc = new MySqlCommand("ValueAddedCourse", ExecuteMe.MyConnectionString("Salary"));
            mc.CommandTimeout = 120000;
            mc.CommandType = CommandType.StoredProcedure;
            mc.Parameters.AddWithValue("MyType", "Get VAC");
            mc.Parameters.AddWithValue("EmpCode", dtBasic.Rows[0]["MyCourseCode"].ToString());
            mc.Parameters.AddWithValue("MyRole", "");
            mc.Parameters.AddWithValue("AnyFilter", dtBasic.Rows[0]["Semester"].ToString());

            MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
            DataSet dtuu1 = new DataSet();
            dauu1.Fill(dtuu1);
            DataTable dt = dtuu1.Tables[0];

            DataTable dtTransHist = ExecuteMe.Select("Select Student_ID,OtherUniqueNo,`Session`,'' as 'SNO',ChallanFor 'FFETYPE',PaymentMode as 'FEEMODE',BankName as 'BANK',Tution 'TUTION',`Security` 'SECURITY',Misc 'MISC',Amount 'TOTAL',IFNULL(CAST(DATE_FORMAT(IF(MaturedOn is not null,MaturedOn,ProcessedOn),'%d.%m.%Y') as CHAR),'---') 'ON',IF(`Status`='Success','Success',IF(`Status`='In-Process','In-Proc.',IF(`Status`='Pending','Pending','Reject')))  as 'Status',IF(`Status`='Success','success',IF(`Status`='In-Process','warning',IF(`Status`='Pending','primary','danger')))  as 'Class',Col2,ReferenceNo,Alumni,Extra1,Extra2,IFNULL(DATE_FORMAT(Col3,'%d.%m.%Y'),'----') 'Sattel' from fee_management.payment_transactions where Student_ID=" + Session["Student_ID"].ToString() + " AND OtherLinkedMode='VAC Registration' AND (`Status` in ('In-Process','Success','Aborted') or (`Status`='Pending' And now()<=DATE_ADD(Col3,INTERVAL 3 HOUR))) ORDER BY Col3 DESC,ChallanFor", "Fee");

            //DataTable dt = ExecuteMe.Select("SELECT IF(RegFrom>DATE(now()),'U',IF(RegTill>=DATE(now()),'R','E')) 'RegStatus',DATE_FORMAT(RegFrom,'%d.%m.%Y') 'RegStart',DATE_FORMAT(RegTill,'%d.%m.%Y') 'RegEnd',DepartmentName,ReferenceNo,Title,DATE_FORMAT(VisitFrom,'%d.%m.%Y') 'Start',DATE_FORMAT(VisitTo,'%d.%m.%Y') 'End',TotalDays,CONCAT(RelativePersonName,'(',RelativeDepartment,')') 'RelName',DATE_FORMAT(ExtendedResultDate,'%d.%m.%Y') 'Result',EID,PartcipantCategory,ParticipantLimit,Description,PatentType 'CourseHighLights',ParticipantLimit,Registered FROM target_approval_summary WHERE MyType='Value Added Course' AND `Status`='Approved' AND PartcipantCategory LIKE '%Student%' ORDER BY VisitTo DESC", "Salary");
            List<object> list = new List<object>();
            foreach (DataRow item in dt.Rows)
            {
                DataTable dtAF = ExecuteMe.Select("SELECT * FROM target_approval_participants WHERE ReferenceNo='" + item["ReferenceNo"].ToString() + "' AND AddedBy='" + Session["Student_RNO"].ToString() + "' AND FeedbackUpOn is NULL", "Salary");
                if (dtAF.Rows.Count > 0 && item["AllowFeedback"].ToString() == "Yes")
                {
                    allowFeedback = "Yes";
                }

                List<FeeDetailsReturn> Flist = new List<FeeDetailsReturn>();
                DataRow[] DRTH = dtTransHist.Select("OtherUniqueNo=" + item["ReferenceNo"].ToString() + " and Student_ID=" + Session["Student_ID"].ToString());
                foreach (DataRow Tran in DRTH)
                {
                    Flist.Add(new FeeDetailsReturn
                    {
                        Paymode = Tran["Session"].ToString(),
                        FeeType = Tran["FFETYPE"].ToString(),
                        FeeMode = Tran["FEEMODE"].ToString(),
                        Category = Tran["BANK"].ToString(),
                        FeeAmmount = Tran["TUTION"].ToString(),
                        Security = Tran["SECURITY"].ToString(),
                        AlumniFee = Tran["Alumni"].ToString(),
                        ExamSummer = Tran["Extra1"].ToString(),
                        AnyOther = Tran["Extra2"].ToString(),
                        Misc = Tran["MISC"].ToString(),
                        TotalAmount = Tran["TOTAL"].ToString(),
                        FeeSession = Tran["ON"].ToString(),
                        Message = Tran["STATUS"].ToString(),
                        Settle = Tran["Sattel"].ToString(),
                        RefNo = Tran["ReferenceNo"].ToString(),
                        PrevBal = Export.Encrypt(Tran["ReferenceNo"].ToString()),
                    });
                }
                string isApplicable = "No";
                List<object> listEx = new List<object>();
                DataTable dtEx = ExecuteMe.Select("SELECT ReferenceNo,StudentApprovalId 'Id',`Code`,`Name`,Designation,Department,StaffType,Email,Mob,MemberType,FeeApplicable,UsedFor,AttendancePer 'MaxParticipant',Feedback 'ForYear'  FROM target_approval_participants WHERE ReferenceNo=" + item["ReferenceNo"] + "", "Salary");
                DRS = dtEx.Select("Code='" + dtBasic.Rows[0]["MyCourseCode"] + "' and ForYear='" + dtBasic.Rows[0]["Semester"] + "'");
                DataRow[] DR = dtEx.Select("Code='" + Session["Student_ID"] + "' and ReferenceNo='" + item["ReferenceNo"] + "' and UsedFor='Participants'");

                DataRow[] DRTotalRegisterCW = dtEx.Select("Designation='" + dtBasic.Rows[0]["MyCourseCode"] + "' and ForYear='" + dtBasic.Rows[0]["Semester"] + "' and ReferenceNo='" + item["ReferenceNo"] + "' and UsedFor='Participants'");
                DataRow[] DRTotalAllowCW = dtEx.Select("Code='" + dtBasic.Rows[0]["MyCourseCode"] + "' and ForYear='" + dtBasic.Rows[0]["Semester"] + "' and ReferenceNo='" + item["ReferenceNo"] + "' and UsedFor='Student Course'");

                //int TotalParticipantCW = Convert.ToInt32(dtEx.Compute("SUM(Price)", "ProductId > 3"));
                if (item["RegStatus"].ToString() == "R" && DRS.Length > 0 && DR.Length <= 0 && Convert.ToInt32(item["ParticipantLimit"].ToString()) > Convert.ToInt32(item["Registered"].ToString()) && Convert.ToInt32(DRTotalAllowCW[0]["FeeApplicable"]) > DRTotalRegisterCW.Length)
                { isApplicable = "Yes"; }
                foreach (DataRow item2 in dtEx.Rows)
                {
                    listEx.Add(new
                    {
                        Id = item2["Id"],
                        Code = item2["Code"],
                        Name = item2["Name"].ToString(),
                        Designation = item2["Designation"],
                        Department = item2["Department"],
                        StaffType = item2["StaffType"],
                        Email = item2["Email"],
                        Mob = item2["Mob"],
                        MemberType = item2["MemberType"],
                        FeeApplicable = item2["FeeApplicable"],
                        UsedFor = item2["UsedFor"],
                        MaxParticipant = item2["MaxParticipant"],
                        ForYear = item2["ForYear"]
                    });
                }
                list.Add(new
                {
                    ExList = listEx,
                    HistList = Flist,
                    IsApplicable = isApplicable,
                    ReferenceNo = item["ReferenceNo"],
                    Title = item["Title"],
                    StartDate = item["Start"],
                    EndDate = item["End"],
                    TotalDays = item["TotalDays"],
                    RelName = item["RelName"],
                    Result = item["Result"],
                    EID = item["EID"],
                    PartcipantCategory = item["PartcipantCategory"],
                    ParticipantLimit = item["ParticipantLimit"],
                    Description = item["Description"],
                    CourseHighLights = item["CourseHighLights"],
                    Department = item["DepartmentName"],
                    RegStart = item["RegStart"],
                    RegEnd = item["RegEnd"],
                    RegStatus = item["RegStatus"],
                    AllowFeedback = allowFeedback
                });
            }
            return Json(new { list = list, bUrl = baseUrl });
        }

        [HttpPost]
        public ContentResult VacRegistrationPayment(MyParameter P)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            if (Convert.ToInt32(P.P4) > 0)  //Payment + Registraion
            {
                Session["Redirect"] = "Value Added Course Payment Processing #Home#ValueAddedCourse#" + Session["Student_RNO"].ToString();
                FeeSubmitController fsc = new FeeSubmitController();
                return Content(fsc.HandleOtherPayment("VAC Registration", Session["Student_ID"].ToString(), P.P5, "VAC" + P.P5, P.P4, P.P5, "Academic", "Miss", "", ""));
                //fsc.HandleOtherPayment("VAC Registration", "StuID", "VACRefNo", "VAC" + "VACRefNo", "Amount", "VACRefNo", "Academic", "Miss", "", "");
                //return PaymentRequest(StuID, MapAccount='Academic', "", Amt, (MapAccountColumn == "Tution" ? Amt : "0"), (MapAccountColumn == "Security" ? Amt : "0"), (MapAccountColumn == "Miss" ? Amt : "0"), Remark, MapAccountColumn, "", "", (MapAccountColumn == "Alumni" ? Amt : "0"), (MapAccountColumn == "Extra1" ? Amt : "0"), (MapAccountColumn == "Extra2" ? Amt : "0"), Cat, TID, LocalId);
            }
            else
            {
                //Fee 0 Registration
                {
                    MySqlCommand mc = new MySqlCommand("ValueAddedCourse", ExecuteMe.MyConnectionString("Salary"));
                    mc.CommandTimeout = 120000;
                    mc.CommandType = CommandType.StoredProcedure;
                    mc.Parameters.AddWithValue("MyType", "Add Participant");
                    mc.Parameters.AddWithValue("EmpCode", Session["Student_ID"].ToString());
                    mc.Parameters.AddWithValue("MyRole", "0@NA@" + Request.UserHostAddress);  //MyRole (AMT@Status@IP)
                    mc.Parameters.AddWithValue("AnyFilter", P.P5);

                    MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                    DataSet dtuu1 = new DataSet();
                    dauu1.Fill(dtuu1);
                }
                return Content("Ok:");
            }
        }

        [HttpPost]
        public ActionResult InsertAnswer(List<FeedbackStudentM> str, string refNo)
        {
            if (Session["Temp_User_Name"] == null)
            {
                return null;
            }
            try
            {
                string semType = "";
                string[] s = Session["Details"].ToString().Split('#');

                string insert = "insert into target_approval_feedbacknew (ReferenceNo,Student_ID,Session,FeedbackCode,FeedbackName,Semester,MSemType,QId,Question,Points,Marking,GroupName,MaxPoint,DoneOn,DoneFrom,DoneBy,CourseCode) VALUES ";
                for (int i = 0; i < str.Count; i++)
                {
                    insert = insert + "('" + refNo + "','" + Session["Student_ID"].ToString() + "','" + Session[Application.AMS.ToString()] + "','" + str[i].FeedbaclId + "','" + str[i].FeedbackName + "','" + s[2] + "','" + semType + "','" + str[i].id + "','" + HttpUtility.HtmlDecode(str[i].Question) + "','-1','" + str[i].Answer + "','" + str[i].GroupName + "','" + str[i].MaxPoint + "',now(),'" + Request.UserHostAddress + "','" + Session["Student_RNO"].ToString() + "'," + s[3] + "),";
                }

                ExecuteMe.DeleteInsertUpdate((insert.Substring(0, insert.Length - 1)), "Salary");
                ExecuteMe.DeleteInsertUpdate("UPDATE target_approval_participants SET FeedbackUpOn=NOW(),FeedbackUpFrom='" + Request.UserHostAddress + "',FeedbackUpBy='" + Session["Student_RNO"].ToString() + "'  WHERE ReferenceNo=" + refNo + " AND `Code`='" + Session["Student_ID"].ToString() + "'", "Salary");

                return Content("Thanks! For Submitting Your Valuable Feedback. Have A Great Day!");
            }
            catch (Exception ex)
            {
                string s = ex.ToString();
                return Content("Sorry !! Some Problem Occured.Please Try After Some Time");
            }
        }
        [HttpPost]
        public ActionResult GetCovid()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string sid = Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString();
            string[] str = { "First Dose", "Second Dose" };
            List<covid> list = new List<covid>();
            for (int i = 0; i < str.Length; i++)
            {
                covid co = new covid();
                DataTable dt = ExecuteMe.Select("SELECT verifyStatus,Id,StudentID,Dose,Remark,DATE_FORMAT(DoseDate,'%d.%m.%Y') 'DoseDate',`Status`,IF(`Status`='Awaited',(IF(DoseDate<=DATE(NOW()),1,0)),0) 'AllowUpload' FROM covid19 WHERE StudentID=" + sid + " and Dose='" + str[i] + "'", "Student");
                if (dt.Rows.Count > 0 && dt.Rows[0]["AllowUpload"].ToString() == "0")
                {
                    co.Id = Export.GenerateEncrypterFileName(dt.Rows[0]["Id"].ToString()); ;
                    co.Dose = str[i];
                    co.DoseDate = dt.Rows[0]["DoseDate"].ToString();
                    co.Remark = dt.Rows[0]["Remark"].ToString();
                    co.Status = dt.Rows[0]["Status"].ToString();
                    co.VerifyStatus = dt.Rows[0]["verifyStatus"].ToString();
                }
                else
                {
                    co.Id = "";
                    co.Dose = str[i];
                    co.DoseDate = "";
                    co.Remark = "";
                    co.Status = "";
                    co.VerifyStatus = "";
                }
                list.Add(co);
            }

            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult SubmitCovid(covid co)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string sid = Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString();
            DataTable dtCheck = ExecuteMe.Select("select `Status`,DATE_FORMAT(SubOn,'%d.%m.%Y') 'Done' from covid19 where StudentID=" + sid + " and Dose='" + co.Dose + "'", "Student");
            if (dtCheck.Rows.Count == 0)
            {
                ExecuteMe.Select("INSERT INTO covid19(StudentID,Dose,Remark,DoseDate,`Status`,SubOn,SubBy,SubFrom) VALUES('" + sid + "','" + co.Dose + "','" + co.Remark + "','" + Convert.ToDateTime(co.DoseDate).ToString("yyyy-MM-dd") + "','" + co.Status + "',NOW(),'" + Session["Student_RNO"] + "','" + Request.UserHostAddress + "')", "Student");
            }
            else
            {
                string log = Session["Student_RNO"].ToString() + "(Submitted On " + DateTime.Now.ToString("dd.MM.yyyy") + ") Previous Submitted On " + dtCheck.Rows[0][1];
                ExecuteMe.DeleteInsertUpdate("update covid19 set Log=IF(Log is NULL,'" + log + "',CONCAT(Log,'|','" + log + "')),Remark='" + co.Remark + "',DoseDate='" + Convert.ToDateTime(co.DoseDate).ToString("yyyy-MM-dd") + "',`Status`='" + co.Status + "',SubOn=now(),SubBy='" + Session["Student_RNO"] + "',SubFrom='" + Request.UserHostAddress + "',verifyStatus='Pending' where StudentID=" + sid + " and Dose='" + co.Dose + "'", "Student");
            }
            DataTable dt = ExecuteMe.Select("select Id from covid19 where StudentID=" + sid + " and Dose='" + co.Dose + "'", "Student");
            return Json(new { id = dt.Rows[0][0] }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult Covid()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            return View();
        }
        public ActionResult OfferLetter()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            return View();
        }
        [HttpPost]
        public JsonResult getPlacedCompanyName()
        {
            string Message = "", Status = "Error";
            List<object> list = new List<object>();
            List<object> slist = new List<object>();
            string Baseurl = "";

            if (HttpContext.Session["Student_ID"] == null)
            {
                Message = "Sorry! Session Expired.Login Again.";
                Status = "Error";
                return Json(new { Message = Message, Status = Status });
            }
            else
            {
                DataTable dt = Export.GetSelectedCompany();

                foreach (DataRow item in dt.Rows)
                {

                    string OfficerCode = "";
                    DataTable RelatedPerson = ExecuteMe.Select("SELECT RelativePersonID FROM placement_management.recruitment_approval_summary A,placement_management.officer_roles B WHERE A.RelativePersonID=B.OfficerCode AND B.`Status`='Active' AND ReferenceNo=" + item["RefNo"].ToString() + ";");
                    if (RelatedPerson.Rows.Count == 0)
                    {
                        DataTable getRelatedPerson = ExecuteMe.Select("SELECT CompanyOfficerEmployeeCode FROM placement_management.recruitment_approval_summary A,placement_management.company_officer_relation B WHERE A.CompanyId=B.CompanyId AND CompanyOfficerStatus='Open' AND ReferenceNo=" + item["RefNo"].ToString() + ";");
                        if (getRelatedPerson.Rows.Count == 0)
                        {
                            //string NewrelatedId = e.RelatedId;
                            DataTable d1 = ExecuteMe.Select("SELECT *,BossId,Status FROM placement_management.officer_hierarchy WHERE OfficerCode='" + item["RelativePersonID"].ToString() + "'");
                            string s = GetBossId(item["RelativePersonID"].ToString());
                            OfficerCode = s;

                        }
                        else
                        {
                            if (getRelatedPerson.Rows[0]["CompanyOfficerEmployeeCode"].ToString() == "GLA115065")
                            {
                                OfficerCode = "GLA106221";
                            }
                            else
                            {
                                OfficerCode = getRelatedPerson.Rows[0]["CompanyOfficerEmployeeCode"].ToString();
                            }

                        }
                    }
                    else
                    {
                        OfficerCode = item["RelativePersonID"].ToString();
                    }
                    var cmp_id = item["CompanyId"].ToString();

                    DataTable d = ExecuteMe.Select("select VerifiedStatus from placement_management.student_offer_letter where CompanyId='" + cmp_id + "' and Student_ID='" + Session["Student_ID"] + "' and VerifiedStatus='Approved'", "Student");
                    if (d.Rows.Count == 0)
                    {
                        list.Add(new
                        {
                            currSession = item["Session"].ToString(),
                            RefNo = item["RefNo"].ToString(),
                            relativePersion = OfficerCode,
                            CId = item["CompanyId"].ToString(),
                            cName = item["CompanyName"].ToString().Replace("&", "and"),
                            Date = item["Date"].ToString(),
                            Sal = item["TakeHome"].ToString(),
                            Type = item["MyType"].ToString(),

                        });
                    }


                }
                DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' order by Tag", "Student");
                //DataTable dt31 = Session["Base"] as DataTable;
                DataRow[] DRS = dt31.Select("Tag='Student Upload'");
                if (DRS.Length > 0)
                {
                    Baseurl = DRS[0]["Site"] + "OfferLetter/";
                }
                dt = ExecuteMe.Select("SELECT CompanyName,DATE_FORMAT(UploadedOn,'%d.%m.%Y') 'On',CompanyId,UniversityRollNo,VerifiedStatus,IF(VerifiedOn=NULL,'',CONCAT(' ( ',DATE(VerifiedOn),' )')) as VerifiedOn,IF(RejectReason=NULL,'',CONCAT(' ( Rejected Reason : ',RejectReason,' )')) as reject,first_name FROM `student_offer_letter` A,salary_management.emp_master B WHERE A.VerifiedBy=B.employee_code AND A. Student_ID=" + Session["Student_ID"] + ";", "Placement");
                foreach (DataRow item in dt.Rows)
                {
                    slist.Add(new
                    {
                        rejectreason = item["reject"].ToString(),
                        verifiedon = item["VerifiedOn"].ToString(),
                        status = item["VerifiedStatus"].ToString(),
                        On = item["On"].ToString(),
                        cName = item["CompanyName"].ToString(),
                        cId = item["CompanyId"].ToString(),
                        Url = Baseurl + Export.GenerateEncrypterFileName(item["UniversityRollNo"].ToString() + "_" + item["CompanyId"].ToString()) + ".pdf",
                        AppName = Export.ToTitle(item["first_name"].ToString()),
                    });
                }
                if (list.Count == slist.Count)
                {
                    HttpContext.Session["Student_Name"] = HttpContext.Session["Temp_User_Name"];
                }
                Status = "Success";
            }
            return Json(new { Message = Message, Status = Status, list = list, slist = slist }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult JoiningPreference()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            return View();
        }
        [HttpPost]
        public JsonResult getSelectedCompany()
        {
            string Message = "", Status = "Error", SubMessage = "";
            List<PlacedCompanyInfo> list = new List<PlacedCompanyInfo>();

            if (HttpContext.Session["Student_ID"] == null)
            {
                Message = "Sorry! Session Expired.Login Again.";
                Status = "Error";
                return Json(new { Message = Message, Status = Status });
            }
            else
            {
                DataTable dt = Export.GetSelectedCompany();

                foreach (DataRow item in dt.Rows)
                {
                    bool isSel = false;
                    if (ExecuteMe.Select("SELECT * FROM placement_management.recruitment_approval_participants WHERE Student_ID=" + Session["Student_ID"].ToString() + " AND ReferenceNo=" + item["RefNo"].ToString() + " and JoiningPreference='Primary'", "Placement").Rows.Count > 0)
                    {
                        isSel = true;
                    }
                    list.Add(new PlacedCompanyInfo
                    {
                        RefNo = item["RefNo"].ToString(),
                        CId = item["CompanyId"].ToString(),
                        cName = item["CompanyName"].ToString().Replace("&", "and"),
                        Date = item["Date"].ToString(),
                        Sal = item["TakeHome"].ToString(),
                        Type = item["MyType"].ToString(),
                        Officer = item["RelativePersonName"].ToString(),
                        IsSel = isSel
                    });
                }

                dt = ExecuteMe.Select("SELECT CONCAT(`Comment`,' Selected For Joining Preference On ',DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')) FROM placement_management.update_log WHERE UniqueKey='" + Session["Student_ID"].ToString() + "'", "Placement");
                if (dt.Rows.Count > 0)
                {
                    SubMessage = dt.Rows[0][0].ToString();
                }

                Status = "Success";
            }
            return Json(new { Message = Message, Status = Status, list = list, SubMessage = SubMessage }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult SubmitJoiningPreference(List<PlacedCompanyInfo> p)
        {
            string Message = "", Status = "Error";

            if (HttpContext.Session["Student_ID"] == null)
            {
                Message = "Sorry! Session Expired.Login Again.";
                Status = "Error";
                return Json(new { Message = Message, Status = Status });
            }
            else
            {

                foreach (PlacedCompanyInfo pi in p)
                {
                    ExecuteMe.DeleteInsertUpdate("UPDATE placement_management.recruitment_approval_participants SET JoiningPreference='" + (pi.IsSel == true ? "Primary" : "Secondary") + "' WHERE Student_ID=" + Session["Student_ID"].ToString() + " AND ReferenceNo=" + pi.RefNo + "", "Placement");
                }

                ExecuteMe.DeleteInsertUpdate("insert into placement_management.update_log (ServiceType,UniqueKey,UpdateCategory,`Comment`,UpdatedOn,UpdatedFrom,UpdatedBy,UpdatedByName) VALUES ('Placement','" + Session["Student_ID"].ToString() + "','Student Joining Preference','" + (p.Where(x => x.IsSel == true).Select(x => x.cName).FirstOrDefault()) + "',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + Session["Student_RNO"].ToString() + "','" + Session["Student_Name"].ToString() + "')", "Placement");

                Message = "Joining Preference Company Updated Successfully";
                Status = "Success";
            }
            return Json(new { Message = Message, Status = Status }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult ClubRegDescriptionPage()
        {
            if (Session["Student_RNO"] == null)
            {
                return Redirect("/Main/Index");

            }
            else
            {
                return View();
            }

        }
        [HttpPost]
        public ActionResult ClubRegDetails()
        {
            List<object> list = new List<object>();

            DataTable dt9 = ExecuteMe.Select("SELECT Course, Semester From registrations where  RNo = '" + Session["Student_RNO"] + "'", "Student");
            if (dt9.Rows.Count > 0)
            {
                string que = "SELECT B.Tag,B.Course_Code,B.FeeApplicable,B.Yr,B.UsedFor,Rule,Amount,A.Id,A.ReferenceNo,A.Session,A.Club_Timing_Start,A.Club_Timing_Close,A.DepartmentName,ActivityName,A.Feerule,TotalDays as 'RegOpenDays',RelativePersonID,RelativePersonName,RelativeDepartment,RelativeDesignation,Amount as 'RegCharge',ParticipantLimit,ParticipantType,DATE_FORMAT(A.RegFrom,'%d %b,%Y') AS RegFrom, DATE_FORMAT(A.RegTill,'%d %b,%Y') AS RegTill,Description FROM `club_registration_master` A,club_registration_participants B where A.ReferenceNo=B.ReferenceNo AND A.`Status`='Active' and A.`Session`= '" + Session[Application.AMS.ToString()] + "' AND (B.Tag = '" + dt9.Rows[0]["Course"].ToString() + "' OR B.Course_Code = 'All') AND(B.Yr = '" + dt9.Rows[0]["Semester"].ToString() + "' OR B.Yr = '' OR B.Yr = 'All') and DATE(NOW()) between RegFrom and RegTill GROUP BY A.ReferenceNo";
                DataTable dt = ExecuteMe.Select(que, "Student");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    List<object> list1 = new List<object>();
                    DataTable dt6 = ExecuteMe.Select("SELECT Permitted_By, Permitted_On, Permitted_By_Id,ReqStatus from club_registration_participants where SRollNo = '" + Session["Student_RNO"] + "' and ReferenceNo=" + dt.Rows[i]["ReferenceNo"].ToString() + " and UsedFor = 'Participants'", "Student");
                    for (int j = 0; i < dt6.Rows.Count; j++)
                    {
                        list1.Add(new
                        {
                            Permitted_By = dt6.Rows[j]["Permitted_By"].ToString(),
                            Permitted_On = dt6.Rows[j]["Permitted_On"].ToString(),
                            Permitted_By_Id = dt6.Rows[j]["Permitted_By_Id"].ToString(),
                            ReqStatus = dt6.Rows[j]["ReqStatus"].ToString(),
                        });
                    }

                    list.Add(new
                    {
                        PerList = list1,
                        ReferenceNo = dt.Rows[i]["ReferenceNo"].ToString(),
                        ID = dt.Rows[i]["ID"].ToString(),
                        Amount = dt.Rows[i]["Amount"].ToString(),
                        Session = dt.Rows[i]["Session"].ToString(),
                        Club_Timing_Start = dt.Rows[i]["Club_Timing_Start"].ToString(),
                        Club_Timing_Close = dt.Rows[i]["Club_Timing_Close"].ToString(),
                        DepartmentName = dt.Rows[i]["DepartmentName"].ToString(),
                        ActivityName = dt.Rows[i]["ActivityName"].ToString(),
                        Feerule = dt.Rows[i]["Feerule"].ToString(),
                        RegOpenDays = dt.Rows[i]["RegOpenDays"].ToString(),
                        RelativePersonID = dt.Rows[i]["RelativePersonID"].ToString(),
                        RelativePersonName = dt.Rows[i]["RelativePersonName"].ToString(),
                        RelativeDepartment = dt.Rows[i]["RelativeDepartment"].ToString(),
                        RelativeDesignation = dt.Rows[i]["RelativeDesignation"].ToString(),
                        RegCharge = dt.Rows[i]["RegCharge"].ToString(),
                        ParticipantLimit = dt.Rows[i]["ParticipantLimit"].ToString(),
                        ParticipantType = dt.Rows[i]["ParticipantType"].ToString(),
                        RegFrom = dt.Rows[i]["RegFrom"].ToString(),
                        RegTill = dt.Rows[i]["RegTill"].ToString(),
                        Descript = dt.Rows[i]["Description"].ToString(),
                        Rule = dt.Rows[i]["Rule"].ToString(),
                        Tag = dt.Rows[i]["Tag"].ToString(),
                        Course_Code = dt.Rows[i]["Course_Code"].ToString(),
                        Yr = dt.Rows[i]["Yr"].ToString(),
                        UsedFor = dt.Rows[i]["UsedFor"].ToString(),
                        FeeApplicable = dt.Rows[i]["FeeApplicable"].ToString(),
                    });
                }

            }
            return Json(new { list = list }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult isertClubJoinerDetails(RegClass user)
        {
            if (Session["Student_RNO"] == null)
            {
                return null;
            }
            else
            {
                string qq = "SELECT COUNT(ReferenceNo) as TotalstudentCount from club_registration_participants where UsedFor='Participants' and ReferenceNo='" + user.refno + "'";
                DataTable dt1 = ExecuteMe.Select(qq, "Student");
                string quu = "SELECT FeeApplicable From club_registration_participants where ReferenceNo = '" + user.refno + "' and FeeApplicable!= '0'";
                DataTable dt9 = ExecuteMe.Select(quu, "Student");
                if (Convert.ToInt32(dt1.Rows[0]["TotalstudentCount"].ToString()) < Convert.ToInt32(dt9.Rows[0]["FeeApplicable"].ToString()))
                {
                    string q = "insert into club_registration_participants(ReferenceNo,Sname,Student_id,SRollNo,ClubName,Club_id,session,RegFee,Added_By_Name,Added_By,Added_On,Added_From,UsedFor,ContactPerId,ContactPerDept,ContactPerName,ContactPerDesig,Req_On,Club_Timing_Close,Club_Timing_Start,RegFrom,RegTill,Feerule)";
                    q = q + " values ('" + user.refno + "','" + Session["Student_Name"] + "','" + Session["Student_ID"] + "','" + Session["Student_RNO"] + "','" + user.clubName + "','" + user.clubId + "','" + user.Session + "','" + user.RegFee + "','" + Session["Student_Name"].ToString() + "','" + Session["Student_RNO"].ToString() + "',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "','Participants','" + user.ContactPerId + "','" + user.ContactPerDept + "','" + user.ContactPerName + "','" + user.ContactPerDesig + "',now(),'" + user.Club_Timing_Close + "','" + user.Club_Timing_Start + "','" + user.RegFrom + "','" + user.RegTill + "','" + user.Feerule + "')";
                    ExecuteMe.DeleteInsertUpdate(q, "Student");
                    return Content("Club Registration Done Successfully");
                }
                else
                {
                    return Content("Sorry!!! You Are Not Allowed For Registration.");
                }

            }
        }

        #region FeeSource
        public ActionResult FeeSource()
        {
            if (Session["Student_RNO"] == null)
            {
                return Redirect("/Main/Index");

            }
            else
            {
                return View();
            }
        }
        [HttpPost]
        public JsonResult PaymentSourceDetailInsert(SourceD user)
        {
            string Status = " ";
            if (Session["Student_RNO"] == null)
            {
                return null;
            }
            else
            {
                string qq = "SELECT IF(max(id) IS NULL,1, MAX(id)+1) as id From paymentsource_details";
                DataTable dt = ExecuteMe.Select(qq, "Student");
                string max = dt.Rows[0]["id"].ToString();
                string qqq = "SELECT MySem,MyCourseCode,Course  From registrations where RNo ='" + Session["Student_RNO"].ToString() + "'";
                DataTable dt1 = ExecuteMe.Select(qqq, "Student");
                string query5 = "SELECT Text FROM `othervalues` where Type='FeeSource _ApprovalAuthority'";
                DataTable dt7 = MyConnections.Select(query5, "Student");
                string q = "insert into paymentsource_details(Student_Id,Source,Sub_Source,Submitted_by,Submitted_On,Submitted_from,Amount,Session,RegNo_RollNo,Semester,CourseCode,Course,Verified_by)";

                if (user.Source == "Self")
                {
                    q = q + " values ('" + Session["Student_ID"].ToString() + "','" + user.Source + "','NA','" + Session["Student_RNO"].ToString() + "',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "','NA','" + user.sess + "','" + Session["Student_RNO"].ToString() + "','" + dt1.Rows[0]["MySem"].ToString() + "','" + dt1.Rows[0]["MyCourseCode"].ToString() + "','" + dt1.Rows[0]["Course"].ToString() + "','" + dt7.Rows[0]["Text"].ToString() + "')";

                }
                else
                {
                    q = q + " values ('" + Session["Student_ID"].ToString() + "','" + user.Source + "','" + user.SubSource + "','" + Session["Student_RNO"].ToString() + "',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + user.Amount + "','" + user.sess + "','" + Session["Student_RNO"].ToString() + "','" + dt1.Rows[0]["MySem"].ToString() + "','" + dt1.Rows[0]["MyCourseCode"].ToString() + "','" + dt1.Rows[0]["Course"].ToString() + "','" + dt7.Rows[0]["Text"].ToString() + "')";

                }
                ExecuteMe.DeleteInsertUpdate(q, "Student");
                return Json(new { Status = "Success", max = max }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult getpaymentResDetails()
        {
            if (Session["Student_RNO"] == null)
            {
                return null;
            }
            string studentID = "0";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }

            string Status = " ";
            List<object> list = new List<object>();
            string que = "SELECT id,Student_ID,Session,Source,Sub_Source,Submitted_by,DATE_FORMAT(Submitted_On,'%d %b %Y') as Submitted_On,Amount,Attachment FROM `paymentsource_details` WHERE Student_ID='" + studentID + "'";
            DataTable dt = ExecuteMe.Select(que, "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new
                {
                    id = dt.Rows[i]["id"].ToString(),
                    Student_id = dt.Rows[i]["Student_ID"].ToString(),
                    Session = dt.Rows[i]["Session"].ToString(),
                    Source = dt.Rows[i]["Source"].ToString(),
                    Sub_Source = dt.Rows[i]["Sub_Source"].ToString(),
                    Submitted_by = dt.Rows[i]["Submitted_by"].ToString(),
                    Submitted_On = dt.Rows[i]["Submitted_On"].ToString(),
                    Amount = dt.Rows[i]["Amount"].ToString(),
                    Attachment = dt.Rows[i]["Attachment"].ToString(),
                });
            }
            return Json(new { list = list, Status = "Success" }, JsonRequestBehavior.AllowGet);
        }
        #endregion FeeSource

        public ActionResult UpdateDetails()
        {
            if (Session["Student_RNO"] == null)
            {
                return Redirect("/Main/Index");

            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public JsonResult GetPersonalEducation()
        {

            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from student_master_temp where Student_ID='" + Session["Student_ID"] + "' ", "Lms");
            List<object> list = new List<object>();
            string course = "";
            if (dt.Rows[0]["Branch"].ToString().Trim().Length > 3)
            {
                course = dt.Rows[0]["Course"].ToString() + " : " + dt.Rows[0]["Branch"].ToString();
            }
            else
            {
                course = dt.Rows[0]["Course"].ToString();
            }
            list.Add(new
            {
                Course = course,
                Nature = dt.Rows[0]["Nature_Prog"].ToString(),
                Session = dt.Rows[0]["Session"].ToString(),
                Semester = dt.Rows[0]["Semester"].ToString(),
                CourseType = dt.Rows[0]["Semester"].ToString() == "III" ? "Lateral" : "Regular",
                AddOffice = dt.Rows[0]["Admission_Office"].ToString(),
                AddType = dt.Rows[0]["Admission_Type"].ToString(),
                FirstName = dt.Rows[0]["Student_FName"].ToString(),
                LastName = dt.Rows[0]["Student_LName"].ToString(),
                MiddleName = dt.Rows[0]["Student_MName"].ToString(),
                FName = dt.Rows[0]["Father_Name"].ToString(),
                DOB = dt.Rows[0]["DOB_Disp"].ToString(),
                Category = dt.Rows[0]["Category"].ToString(),
                SMobile = dt.Rows[0]["Corr_Mob_Student"].ToString(),
                FMobile = dt.Rows[0]["Corr_Mob_Father"].ToString(),
                Gender = Export.ToTitle(dt.Rows[0]["Gender"].ToString()),
                SEmail = dt.Rows[0]["Email"].ToString(),
                SubCategory = dt.Rows[0]["Other_Category"].ToString(),
                RegNo = Session["Student_RNO"].ToString(),
                Address1 = dt.Rows[0]["Corr_HNO"].ToString(),
                Address2 = dt.Rows[0]["Corr_Post"].ToString(),
                Tehsil = dt.Rows[0]["Corr_Area"].ToString(),
                Pin = dt.Rows[0]["Corr_Pin"].ToString(),
                Country = dt.Rows[0]["Corr_Country"].ToString(),
                District = dt.Rows[0]["Corr_District"].ToString().Trim(),
                State = dt.Rows[0]["Corr_State"].ToString(),
                Fqualification = dt.Rows[0]["Father_Qualification"].ToString(),
                Foccupation = dt.Rows[0]["Father_Occupation"].ToString(),
                MName = dt.Rows[0]["Mother_Name"].ToString(),
                Mqualification = dt.Rows[0]["Mother_Qualification"].ToString(),
                Moccupation = dt.Rows[0]["Mother_Occupation"].ToString(),
                Blood = dt.Rows[0]["Blood_Group"].ToString(),
                FEmail = dt.Rows[0]["Father_Email"].ToString(),
                MEmail = dt.Rows[0]["Mother_Email"].ToString(),
                Religion = dt.Rows[0]["Religion"].ToString(),
                Adhar = dt.Rows[0]["MyUUIDNo"].ToString(),
                Pan = dt.Rows[0]["ParentPANCard"].ToString(),
                Income = dt.Rows[0]["ParentAnnualIncome"].ToString(),
                MMobile = dt.Rows[0]["Corr_Mob_Mother"].ToString(),

                Address1Per = dt.Rows[0]["Per_HNO"].ToString(),
                Address2Per = dt.Rows[0]["Per_Post"].ToString(),
                TehsilPer = dt.Rows[0]["Per_Area"].ToString(),
                PinPer = dt.Rows[0]["Per_Pin"].ToString(),
                CountryPer = dt.Rows[0]["Per_Country"].ToString(),
                DistrictPer = dt.Rows[0]["Per_District"].ToString().Trim(),
                StatePer = dt.Rows[0]["Per_State"].ToString(),

                EmgName = dt.Rows[0]["Emergency_Person_Name"].ToString(),
                EmgRelation = dt.Rows[0]["Emergency_Person_Relationship"].ToString(),
                EmgCity = dt.Rows[0]["Emergency_Person_City"].ToString(),
                EmgMobile = dt.Rows[0]["Emergency_Person_Mbno"].ToString(),
                Mother_Department = dt.Rows[0]["Mother_Department"].ToString(),
                Mother_Designation = dt.Rows[0]["Mother_Designation"].ToString(),
                Father_Department = dt.Rows[0]["Father_Department"].ToString(),
                Father_Designation = dt.Rows[0]["Father_Designation"].ToString(),


            });

            DataTable dtC = ExecuteMe.Select("SELECT DISTINCT Country FROM signup_admission_office ORDER BY Country", "Lms");
            List<object> csd = new List<object>();
            foreach (DataRow item in dtC.Rows)
            {
                csd.Add(new
                {
                    Country = item["Country"],
                });
            }
            string isEmp = "No";
            return Json(new { list = list, msg = msg, clist = csd, step = TempData.Peek("step"), isEmp, isOTPRequired = false }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult Load_ProfileDetails()
        {
            List<SubmiTEducate> list2 = new List<SubmiTEducate>();
            List<ExamD> list3 = new List<ExamD>();
            new NewAdmissionController().load_profile_from_fms(list2, Session["Student_RegNo"].ToString(), Session["Student_ID"].ToString(), Session["AddSession"].ToString(), "AMS");

            new NewAdmissionController().LoadEntranceSubmitted(list3, Session["Student_RegNo"].ToString(), Session["Student_ID"].ToString());
            List<SemDetails> exList = new List<SemDetails>();
            DataTable dt = ExecuteMe.Select("SELECT ExamType,ExamSem,MaxM,ObtM FROM student_graduationdetails WHERE GLARegistrationID='" + Session["Student_RegNo"] + "' ORDER BY MyOrder", "Lms");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                exList.Add(new SemDetails
                {
                    Category = dt.Rows[i]["ExamType"].ToString(),
                    Sem = dt.Rows[i]["ExamSem"].ToString(),
                    Max = dt.Rows[i]["MaxM"].ToString(),
                    Obt = dt.Rows[i]["ObtM"].ToString(),
                });
            }

            DataTable dtC = ExecuteMe.Select("SELECT DISTINCT Country FROM signup_admission_office ORDER BY Country", "Lms");
            List<object> csd = new List<object>();
            foreach (DataRow item in dtC.Rows)
            {
                csd.Add(new
                {
                    Country = item["Country"],
                });
            }

            return Json(new { list2, list3, exList, csd }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ContentResult UpdatePersonalDetails(personalNew p)
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            if (p.memail == null) p.memail = ""; else p.memail = p.memail.Trim().Replace(" ", "");
            if (p.email == null) p.email = ""; else p.email = p.email.Trim().Replace(" ", "");
            if (p.memail == null) p.memail = ""; else p.memail = p.memail.Trim().Replace(" ", "");
            if (p.mmob == null) p.mmob = "";
            if (p.mdept == null) p.mdept = "";
            if (p.mdesg == null) p.mdesg = "";
            if (p.fdesg == null) p.fdesg = "";
            if (p.fdept == null) p.fdept = "";
            if (p.middleName == null) p.middleName = "";
            if (p.lastName == null) p.lastName = "";
            if (p.femail == null) p.femail = ""; else p.femail = p.femail.Trim().Replace(" ", "");
            string dateOfBirth = Convert.ToDateTime(p.dob).ToString("yyyy-MM-dd");

            string CampusCode = "NULL";
            DataTable dtCm = ExecuteMe.Select("SELECT IFNULL(CampusCode,NULL) FROM student_semester WHERE Student_ID='" + Session["Student_ID"] + "'", "Student");
            if (dtCm.Rows.Count > 0) CampusCode = dtCm.Rows[0][0].ToString();

            DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RegNo"] + "' And Session='" + Session["AddSession"] + "'", "Lms");

            string query = "update student_master_temp set Gender='" + p.gender + "',Category='" + p.category + "',Father_Name='" + p.fname + "',DOB='" + dateOfBirth + "',Student_FName='" + p.firstName.ToUpper() + "',Student_MName='" + p.middleName.ToUpper() + "',Student_LName='" + p.lastName.ToUpper() + "',Religion='" + p.religion + "',Mother_Name = '" + p.mname.ToUpper().Trim() + "',";
            query = query + "Mother_Department='" + p.mdept.Replace("'", "") + "',Mother_Designation='" + p.mdesg.Replace("'", "") + "',Father_Designation='" + p.fdesg.Replace("'", "") + "',Father_Department='" + p.fdept.Replace("'", "") + "',Email='" + p.email.ToLower().Replace(" ", "") + "',Father_Qualification ='" + p.fqualification + "', Father_Occupation ='" + p.foccupation.Trim() + "',Mother_Qualification ='" + p.mqualification + "',Mother_Occupation ='" + p.moccupation + "',";
            query = query + "Father_Email ='" + p.femail + "', Mother_Email='" + p.memail + "',Blood_Group='" + p.blood + "',Other_Category='" + p.subCat + "',Corr_Mob_Student = '" + p.mobs.Trim() + "',Corr_Mob_Father = '" + p.fmob.Trim() + "',Corr_Mob_Mother = '" + p.mmob.Trim() + "',Academic_Last=now(),Resident_Status='Pending'";
            query = query + ",MyUUIDNo='" + p.adhar.Trim() + "',ParentPANCard='" + p.pan.Trim().ToUpper() + "',ParentAnnualIncome='" + p.income.Trim() + "',CampusCode=" + CampusCode + " where Mode_GLAU_Rgno = '" + Session["Student_RegNo"] + "'";
            ExecuteMe.DeleteInsertUpdate(query, "Lms");

            {
                query = "update student_master_temp set Gender='" + p.gender + "',Category='" + p.category + "',Father_Name='" + p.fname + "',DOB='" + dateOfBirth + "',Student_FName='" + p.firstName.ToUpper() + "',Student_MName='" + p.middleName.ToUpper() + "',Student_LName='" + p.lastName.ToUpper() + "',Religion='" + p.religion + "',Mother_Name = '" + p.mname.ToUpper().Trim() + "',";
                query = query + "Email='" + p.email.ToLower().Replace(" ", "") + "',Father_Qualification ='" + p.fqualification + "', Father_Occupation ='" + p.fqualification.Trim() + "',Mother_Qualification ='" + p.mqualification + "',Mother_Occupation ='" + p.moccupation.Trim() + "',";
                query = query + "Father_Email ='" + p.femail + "', Mother_Email='" + p.memail + "',Blood_Group='" + p.blood + "',Corr_Mob_Student = '" + p.mobs.Trim() + "',Corr_Mob_Father = '" + p.fmob + "'";

                query = query + " where New_Student_ID = '" + dt.Rows[0]["Student_ID"] + "'";
                ExecuteMe.DeleteInsertUpdate(query, "Student");
            }
            {

                string Name = p.firstName.ToUpper() + (p.middleName.ToUpper().Length > 0 ? " " + p.middleName.ToUpper() : "") + (p.lastName.ToUpper().Length > 0 ? " " + p.lastName.ToUpper() : "");

                query = "update student_master set Gender='" + p.gender + "',Category='" + p.category + "',Father_Name='" + p.fname + "',DOB='" + dateOfBirth + "',Student_FName='" + Name + "',Religion='" + p.religion + "',Mother_Name = '" + p.mname.ToUpper().Trim() + "',";
                query = query + "Email='" + p.email.ToLower().Replace(" ", "") + "',Father_Qualification ='" + p.fqualification + "', Father_Occupation ='" + p.foccupation + "',Mother_Qualification ='" + p.mqualification + "',Mother_Occupation ='" + p.moccupation + "',";
                query = query + "Father_Email ='" + p.femail + "', Mother_Email='" + p.memail + "',Blood_Group='" + p.blood + "',Corr_Mob_Student = '" + p.mobs.Trim() + "',Corr_Mob_Father = '" + p.fmob.Trim() + "'";
                query = query + " where Student_ID = '" + dt.Rows[0]["Student_ID"] + "'";
                ExecuteMe.DeleteInsertUpdate(query, "Student");

            }
            {
                query = "update student_admission_extra_details set Col4='" + p.mmob.Trim() + "',Col5='" + p.subCat + "'";
                query = query + ",UUIDNo='" + p.adhar.Trim() + "',Col7='" + p.pan + "',Col8='" + p.income.Trim() + "' where Student_ID = '" + dt.Rows[0]["Student_ID"] + "'";
                ExecuteMe.DeleteInsertUpdate(query, "Student");

            }

            return Content(msg);
        }

        [HttpPost]
        public ContentResult UpdateResidentialDetails(residentialNew r)
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            if (r.corTehsil == null) r.corTehsil = "";
            if (r.perTehsil == null) r.perTehsil = "";
            if (r.emgCity == null) r.emgCity = "";
            if (r.corTehsil == null) r.emgCity = "";
            if (r.perTehsil == null) r.emgCity = "";
            // try
            {
                if (true)
                {
                    string query = "update student_master_temp set Corr_HNO='" + r.corAddres.ToUpper() + "',Corr_Area='" + r.corTehsil.Trim().ToUpper() + "',Corr_District='" + r.corDistrict + "',Corr_State='" + r.corState + "',Corr_Country='" + r.corCountry + "',Per_HNO='" + r.perAddres.ToUpper() + "',Per_Area='" + r.perTehsil.ToUpper() + "',Per_District='" + r.perDistrict + "',Per_State='" + r.perState + "',Per_Country='" + r.perCountry + "',Corr_Pin='" + r.corPin + "',Per_Pin='" + r.perPin + "',";
                    query = query + "Emergency_Person_Name ='" + r.emgName.Trim().ToUpper() + "',Emergency_Person_City = '" + r.emgCity.Trim().ToUpper() + "', Emergency_Person_Relationship ='" + r.emgRel.Trim().ToUpper() + "', Emergency_Person_Mbno  ='" + r.empemgContact.Trim() + "',";
                    query = query + "Resident_Last=now(),Resident_Status='Pending'";
                    query = query + " where Mode_GLAU_Rgno = '" + Session["Student_RegNo"] + "'";
                    ExecuteMe.DeleteInsertUpdate(query, "Lms");
                }
                if (true)
                {
                    DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RegNo"] + "'", "Lms");
                    {
                        string query = "update student_master_temp set Corr_HNO='" + r.corAddres.ToUpper() + "',Corr_Area='" + r.corTehsil.Trim().ToUpper() + "',Corr_District='" + r.corDistrict + "',Corr_State='" + r.corState + "',Corr_Country='" + r.corCountry + "',Per_HNO='" + r.perAddres.ToUpper() + "',Per_Area='" + r.perTehsil.ToUpper() + "',Per_District='" + r.perDistrict + "',Per_State='" + r.perState + "',Per_Country='" + r.perCountry + "',Corr_Pin='" + r.corPin + "',Per_Pin='" + r.perPin + "',";
                        query = query + "Emergency_Person_Name ='" + r.emgName.Trim().ToUpper() + "',Emergency_Person_City = '" + r.emgCity.Trim().ToUpper() + "', Emergency_Person_Relationship ='" + r.emgRel.Trim().ToUpper() + "', Emergency_Person_Mbno  ='" + r.empemgContact.Trim() + "'";
                        query = query + " where New_Student_ID = '" + dt.Rows[0]["Student_ID"] + "'";

                        ExecuteMe.DeleteInsertUpdate(query, "Student");
                    }
                    {
                        string query = "update student_master_temp set Corr_HNO='" + r.corAddres.ToUpper() + "',Corr_Area='" + r.corTehsil.Trim().ToUpper() + "',Corr_District='" + r.corDistrict + "',Corr_State='" + r.corState + "',Corr_Country='" + r.corCountry + "',Per_HNO='" + r.perAddres.ToUpper() + "',Per_Area='" + r.perTehsil.ToUpper() + "',Per_District='" + r.perDistrict + "',Per_State='" + r.perState + "',Per_Country='" + r.perCountry + "',Corr_Pin='" + r.corPin + "',Per_Pin='" + r.perPin + "',";
                        query = query + "Emergency_Person_Name ='" + r.emgName.Trim().ToUpper() + "',Emergency_Person_City = '" + r.emgCity.Trim().ToUpper() + "', Emergency_Person_Relationship ='" + r.emgRel.Trim().ToUpper() + "', Emergency_Person_Mbno  ='" + r.empemgContact.Trim() + "',Resident_Last=now()";
                        query = query + " where Mode_GLAU_Rgno = '" + Session["Student_RegNo"] + "'";
                        ExecuteMe.DeleteInsertUpdate(query, "Lms");

                    }
                    {
                        string query = "update student_master set Corr_HNO='" + r.corAddres.ToUpper() + "',Corr_Area='" + r.corTehsil.Trim().ToUpper() + "',Corr_District='" + r.corDistrict + "',Corr_State='" + r.corState + "',Corr_Country='" + r.corCountry + "',Per_HNO='" + r.perAddres + "',Per_Area='" + r.perTehsil.Trim().ToUpper() + "',Per_District='" + r.perDistrict + "',Per_State='" + r.perState + "',Per_Country='" + r.perCountry + "',Corr_Pin='" + r.corPin + "',Per_Pin='" + r.perPin + "',";
                        query = query + "Emergency_Person_Name ='" + r.emgName.Trim().ToUpper() + "',Emergency_Person_City = '" + r.emgCity.ToUpper() + "', Emergency_Person_Relationship ='" + r.emgRel.Trim().ToUpper() + "', Emergency_Person_Mbno  ='" + r.empemgContact.Trim() + "'";
                        query = query + " where Student_ID = '" + dt.Rows[0]["Student_ID"] + "'";
                        ExecuteMe.DeleteInsertUpdate(query, "Student");
                    }
                }
            }
            // catch (Exception ex) { return Content(ex.ToString());  }
            return Content(msg);
        }

        [HttpPost]
        public ContentResult SubmitEducationDetails(SubmiTEducate user)
        {

            if (user.tenthYear == null)
            {
                user.tenthYear = "";
            }
            if (user.tenthSubjects == null)
            {
                user.tenthSubjects = "";
            }
            if (user.tenthMax == null)
            {
                user.tenthMax = "";
            }
            if (user.tenthObt == null)
            {
                user.tenthObt = "";
            }
            if (user.tenthAgre == null)
            {
                user.tenthAgre = "";
            }
            if (user.tenthAgre == null)
            {
                user.tenthAgre = "";
            }
            if (user.tenthSchoolCountry == null)
            {
                user.tenthSchoolCountry = "";
            }
            if (user.tenthSchoolState == null)
            {
                user.tenthSchoolState = "";
            }
            if (user.twelveStream == null)
            {
                user.twelveStream = "";
            }
            if (user.twelveCountry == null)
            {
                user.twelveCountry = "";
            }
            if (user.twelveState == null)
            {
                user.twelveState = "";
            }
            if (user.twelveBoard == null)
            {
                user.twelveBoard = "";
            }
            if (user.twelveYear == null)
            {
                user.twelveYear = "";
            }
            if (user.twelveSubjects == null)
            {
                user.twelveSubjects = "";
            }
            if (user.twelveMax == null)
            {
                user.twelveMax = "";
            }
            if (user.twelveObt == null)
            {
                user.twelveObt = "";
            }
            if (user.twelveSchName == null)
            {
                user.twelveSchName = "";
            }

            if (user.UGCountry == null)
            {
                user.UGCountry = "";
            }
            if (user.UGState == null)
            {
                user.UGState = "";
            }
            if (user.UGStream == null)
            {
                user.UGStream = "";
            }
            if (user.UGBoard == null)
            {
                user.UGBoard = "";
            }
            if (user.UGYear == null)
            {
                user.UGYear = "";
            }
            if (user.UGSubjects == null)
            {
                user.UGSubjects = "";
            }
            if (user.UGMax == null)
            {
                user.UGMax = "";
            }
            if (user.UGObt == null)
            {
                user.UGObt = "";
            }
            if (user.UGSchName == null)
            {
                user.UGSchName = "";
            }

            if (user.PGStream == null)
            {
                user.PGStream = "";
            }
            if (user.PGBoard == null)
            {
                user.PGBoard = "";
            }
            if (user.PGYear == null)
            {
                user.PGYear = "";
            }
            if (user.PGSubjects == null)
            {
                user.PGSubjects = "";
            }
            if (user.PGMax == null)
            {
                user.PGMax = "";
            }
            if (user.PGObt == null)
            {
                user.PGObt = "";
            }
            if (user.PGSchName == null)
            {
                user.PGSchName = "";
            }
            if (user.PGCountry == null)
            {
                user.PGCountry = "";
            }
            if (user.PGState == null)
            {
                user.PGState = "";
            }

            if (user.Physics == null)
            {
                user.Physics = "";
            }
            if (user.Chemistry == null)
            {
                user.Chemistry = "";
            }
            if (user.English == null)
            {
                user.English = "";
            }
            if (user.PCM == null)
            {
                user.PCM = "";
            }
            if (user.Other == null)
            {
                user.Other = "";
            }
            if (user.OverAll == null)
            {
                user.OverAll = "";
            }
            if (user.Math == null) { user.Math = ""; }
            if (user.tenthAgre == null) user.tenthAgre = "";
            if (user.twelveAgre == null) user.twelveAgre = "";
            if (user.UGAgre == null) user.UGAgre = "";
            if (user.PGAgre == null) user.PGAgre = "";
            user.tenthSchool = user.tenthSchool + "/" + user.tenthSchoolState + "/" + user.tenthSchoolCountry;
            if (user.twelveSchool != "") { user.twelveSchool = user.twelveSchool + "/" + user.twelveState + "/" + user.twelveCountry; }
            if (user.UGSchool != "") { user.UGSchool = user.UGSchool + "/" + user.UGState + "/" + user.UGCountry; }
            if (user.PGSchool != "") { user.PGSchool = user.PGSchool + "/" + user.PGState + "/" + user.UGCountry; }
            //  try
            //  {
            if (true)
            {
                string query = "";
                string query1 = "";

                string Student_Rno = Session["Student_RegNo"].ToString();
                query1 += "update student_master_temp set ";
                query1 += "High_RNo='" + user.tenthRno + "',Inter_RNo='" + user.twelveRno + "',Grad_RNo='" + user.UGRno + "',PG_RNo='" + user.PGRno + "',High_Stream ='" + user.tenthStream.Trim() + "',High_Board ='" + user.tenthBoard.Trim() + "',High_Year ='" + user.tenthYear.Trim() + "',High_Subjects ='" + user.tenthSubjects.Trim().Replace("'", "") + "',High_Max_Marks ='" + user.tenthMax.Trim() + "',High_Marks_Obt ='" + user.tenthObt.Trim() + "',High_School='" + user.tenthSchName.Trim().ToUpper().Replace("'", "") + "',High_City='" + user.tenthSchool + "',High_Per = '" + user.tenthAgre.Trim() + "',";
                query1 += "Inter_Stream ='" + user.twelveStream.Trim() + "',Inter_Board ='" + user.twelveBoard.Trim() + "',Inter_Year ='" + user.twelveYear.Trim() + "',Inter_Subjects ='" + user.twelveSubjects.Trim().Replace("'", "") + "',Inter_Max_Marks ='" + user.twelveMax.Trim() + "',Inter_Marks_Obt ='" + user.twelveObt.Trim() + "',Inter_School='" + user.twelveSchName.Trim().ToUpper().Replace("'", "") + "',Inter_City='" + user.twelveSchool + "',Inter_Per = '" + user.twelveAgre.Trim() + "',";
                query = query + "Grad_Stream ='" + user.UGStream.Trim() + "',Grad_Board ='" + user.UGBoard.Trim() + "',Grad_Year ='" + user.UGYear.Trim() + "',Grad_Subjects ='" + user.UGSubjects.Trim().Replace("'", "") + "',Grad_Max_Marks ='" + user.UGMax.Trim() + "',Grad_Marks_Obt ='" + user.UGObt.Trim() + "',Grad_School='" + user.UGSchName.Trim().ToUpper().Replace("'", "") + "',Grad_City='" + user.UGSchool + "',Grad_Per = '" + user.UGAgre.Trim() + "',";
                query = query + "PG_Stream ='" + user.PGStream.Trim() + "',PG_Board ='" + user.PGBoard.Trim() + "',PG_Year ='" + user.PGYear.Trim() + "',PG_Subjects ='" + user.PGSubjects.Trim().Replace("'", "") + "',PG_Max_Marks ='" + user.PGMax.Trim() + "',PG_Marks_Obt ='" + user.PGObt.Trim() + "',PG_School='" + user.PGSchName.Trim().ToUpper().Replace("'", "") + "',PG_City='" + user.PGSchool + "',PG_Per = '" + user.PGAgre.Trim() + "',";
                query1 += "For_Btech_Physics_Marks='" + user.Physics.Trim() + "',For_Btech_Chemistry_Marks='" + user.Chemistry.Trim() + "',For_Btech_Maths_Marks='" + user.Math.Trim() + "',For_Btech_English_Marks='" + user.English.Trim() + "',For_Btech_Other_Marks='" + user.Other.Trim() + "',For_Btech_Over_Per='" + user.OverAll.Trim() + "',";

                int p, c, mths;
                bool chk1 = int.TryParse(user.Physics.Trim(), out p);
                bool chk2 = int.TryParse(user.Chemistry.Trim(), out c);
                bool chk3 = int.TryParse(user.Math.Trim(), out mths);
                if (chk1 == true && chk2 == true && chk3 == true)
                {
                    query1 = query1 + "For_Btech_PCM_Per='" + Math.Round((double)(p + c + mths) / 3, 2).ToString() + "',";
                }
                else
                {
                    query1 = query1 + "For_Btech_PCM_Per='',";
                }

                query1 = query1 + "Educational_Last=now(),Educational_Status='Pending'";
                query = query1 + "where Mode_GLAU_Rgno = '" + Student_Rno + "'";
                ExecuteMe.DeleteInsertUpdate(query, "Lms");
            }
            if (true)
            {
                string query = "update gla_student_management.student_master_temp set ";
                query += "High_RNo='" + user.tenthRno + "',Inter_RNo='" + user.twelveRno + "',Grad_RNo='" + user.UGRno + "',PG_RNo='" + user.PGRno + "',High_Stream ='" + user.tenthStream.Trim() + "',High_Board ='" + user.tenthBoard.Trim() + "',High_Year ='" + user.tenthYear.Trim() + "',High_Subjects ='" + user.tenthSubjects.Trim().Replace("'", "") + "',High_Max_Marks ='" + user.tenthMax.Trim() + "',High_Marks_Obt ='" + user.tenthObt.Trim() + "',High_School='" + user.tenthSchName.Trim().ToUpper().Replace("'", "") + "',High_City='" + user.tenthSchool + "',High_Per = '" + user.tenthAgre.Trim() + "',";
                query += "Inter_Stream ='" + user.twelveStream.Trim() + "',Inter_Board ='" + user.twelveBoard.Trim() + "',Inter_Year ='" + user.twelveYear.Trim() + "',Inter_Subjects ='" + user.twelveSubjects.Trim().Replace("'", "") + "',Inter_Max_Marks ='" + user.twelveMax.Trim() + "',Inter_Marks_Obt ='" + user.twelveObt.Trim() + "',Inter_School='" + user.twelveSchName.Trim().ToUpper().Replace("'", "") + "',Inter_City='" + user.twelveSchool + "',Inter_Per = '" + user.twelveAgre.Trim() + "',";
                query = query + "Grad_Stream ='" + user.UGStream.Trim() + "',Grad_Board ='" + user.UGBoard.Trim() + "',Grad_Year ='" + user.UGYear.Trim() + "',Grad_Subjects ='" + user.UGSubjects.Trim().Replace("'", "") + "',Grad_Max_Marks ='" + user.UGMax.Trim() + "',Grad_Marks_Obt ='" + user.UGObt.Trim() + "',Grad_School='" + user.UGSchName.Trim().ToUpper().Replace("'", "") + "',Grad_City='" + user.UGSchool + "',Grad_Per = '" + user.UGAgre.Trim() + "',";
                query = query + "PG_Stream ='" + user.PGStream.Trim() + "',PG_Board ='" + user.PGBoard.Trim() + "',PG_Year ='" + user.PGYear.Trim() + "',PG_Subjects ='" + user.PGSubjects.Trim().Replace("'", "\\\'") + "',PG_Max_Marks ='" + user.PGMax.Trim() + "',PG_Marks_Obt ='" + user.PGObt.Trim() + "',PG_School='" + user.PGSchName.Trim().ToUpper().Replace("'", "") + "',PG_City='" + user.PGSchool + "',PG_Per = '" + user.PGAgre.Trim() + "',";
                query += "For_Btech_Physics_Marks='" + user.Physics.Trim() + "',For_Btech_Chemistry_Marks='" + user.Chemistry.Trim() + "',For_Btech_Maths_Marks='" + user.Math.Trim() + "',For_Btech_English_Marks='" + user.English.Trim() + "',For_Btech_Other_Marks='" + user.Other.Trim() + "',For_Btech_Over_Per='" + user.OverAll.Trim() + "',";

                int p, c, mths;
                bool chk1 = int.TryParse(user.Physics.Trim(), out p);
                bool chk2 = int.TryParse(user.Chemistry.Trim(), out c);
                bool chk3 = int.TryParse(user.Math.Trim(), out mths);
                if (chk1 == true && chk2 == true && chk3 == true)
                {
                    query = query + "For_Btech_PCM_Per='" + Math.Round((double)(p + c + mths) / 3, 2).ToString() + "'";
                }
                else
                {
                    query = query + "For_Btech_PCM_Per=''";
                }
                query = query + " where New_Student_ID = '" + Session["Student_ID"] + "'";
                ExecuteMe.DeleteInsertUpdate(query, "Attendance");
                {
                    ExecuteMe.DeleteInsertUpdate(query.Replace("gla_student_management.student_master_temp", "student_master").Replace("New_Student_ID", "Student_ID"), "Student");
                }

            }
            if (user.Examdetails != null && user.Examdetails.Count > 0)
            {
                string Student_Rno = Session["Student_RegNo"].ToString();
                ExecuteMe.DeleteInsertUpdate("delete from lms.student_entranceexams where GLARegistrationID = '" + Student_Rno + "'", "Lms");
                {
                    string ins = "insert into lms.student_entranceexams (GLARegistrationID,ExamType,ExamName,MyOrder,MyYear,MyRank,LastUpdatedOn,UploadedDocument) values ";
                    for (int s = 0; s < user.Examdetails.Count; s++)
                    {
                        ins = ins + "('" + Student_Rno + "','" + user.Examdetails[s].ExamType + "','" + user.Examdetails[s].ExamName + "',0,'" + user.Examdetails[s].ExamYear + "','" + user.Examdetails[s].ExamRank + "',now(),'" + ((user.Examdetails[s].UpDoc == null) ? "0" : user.Examdetails[s].UpDoc) + "'),";
                    }
                    ExecuteMe.DeleteInsertUpdate(ins.Substring(0, ins.Length - 1), "Lms");
                }
            }

            if (user.SemD != null && user.SemD.Count > 0)
            {
                string Student_Rno = Session["Student_RegNo"].ToString();
                ExecuteMe.DeleteInsertUpdate("delete from lms.student_graduationdetails where GLARegistrationID='" + Student_Rno + "'", "Lms");
                {
                    string ins = "insert into lms.student_graduationdetails (GLARegistrationID,ExamType,ExamSem,MyOrder,MaxM,ObtM,PerM,LastUpdatedOn) values ";
                    for (int s = 0; s < user.SemD.Count; s++)
                    {
                        double pr = Math.Round(Convert.ToDouble(user.SemD[s].Obt) / Convert.ToDouble(user.SemD[s].Max) * 100, 2);
                        ins = ins + "('" + Student_Rno + "','" + user.SemD[s].Category + "','" + user.SemD[s].Sem + "','" + (s + 1) + "','" + user.SemD[s].Max + "','" + user.SemD[s].Obt + "','" + pr + "',now()),";

                    }

                    ExecuteMe.DeleteInsertUpdate(ins.Substring(0, ins.Length - 1), "Lms");
                }
                if (true)//Session["MyType"].ToString() == "FMS"
                {
                    Export.Graducation_Marksheet(Session["Student_ID"].ToString(), Session["Details"].ToString().Split('#')[3], System.Web.HttpContext.Current.Session["AddSession"].ToString(), Student_Rno);
                }
            }
            return Content("Educational Details Saved Successfullly");
        }


        #region Online Campus

        [HttpPost]
        public ActionResult PullVideoData(string category, string subjectCode, string topicCode, string LDPId)
        {
            string query = "";
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                query = "SELECT * FROM online_contentupload_tbl as ocu JOIN section_ldp as slp ON (ocu.LDPId = slp.LDPId) WHERE ocu.LDPId='" + LDPId + "' AND ocu.Status='Active' and ocu.MCampusCode='"+ System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'";

                DataTable dt = ExecuteMe.Select(query, "Student");
                List<object> list = new List<object>();
                string ContentPath = Export.GetContentPath();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new
                    {
                        SuCode = subjectCode,
                        attachmentID = dt.Rows[i]["id"],
                        Topic_Name = dt.Rows[i]["Subtopics"],
                        type = dt.Rows[i]["AttachmentType"],
                        addedBy = dt.Rows[i]["Added_By"],
                        fileName = dt.Rows[i]["FileName"],
                        on = Convert.ToDateTime(dt.Rows[i]["Added_On"].ToString()).ToString("dd/MM/yyyy hh:mm:ss tt"),
                        url = ContentPath + "/Content/office_docs/TopicContent/" + dt.Rows[i]["FileName"].ToString(),
                    });
                }
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { message = e.Message, status = "Error" }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult OnlineNotes(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                string[] str = Session["Details"].ToString().Split('#');

                DataTable dt = ExecuteMe.Select("SELECT * FROM `section_ldp` WHERE `Session`='" + Session[Application.AMS.ToString()].ToString() + "' AND Course_Code=SUBSTRING_INDEX('" + dd.Text + "','#',1) AND Semester=SUBSTRING_INDEX(SUBSTRING_INDEX('" + dd.Text + "','#',2),'#',-1) AND Subject_Code=SUBSTRING_INDEX(SUBSTRING_INDEX('" + dd.Text + "','#',-2),'#',1) AND CampusCode='" + Session["Campus"].ToString().Split('#')[1] + "' AND Subtopics!=''", "Student");


                List<SubTopicCard> list = new List<SubTopicCard>();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    list.Add(new SubTopicCard
                    {
                        SuCode = dt.Rows[i]["Subject_Code"].ToString(),
                        Module = dt.Rows[i]["Module"].ToString(),
                        TopicName = dt.Rows[i]["Topics"].ToString(),
                        SubTopicName = dt.Rows[i]["Subtopics"].ToString(),
                        Rating = Convert.ToInt32(dt.Rows[i]["Rating"]),
                        LDPId = dt.Rows[i]["LDPId"].ToString(),
                        report = GetSummary(dt.Rows[i]["LDPId"].ToString()).ovpercentage
                    });
                }
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { message = e.Message, status = "Error" }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult PushProgressReport(string vWatchedTime, string subjectCode, string topicCode, string category, string totalPage, string attachmentID, string LDPId)
        {
            string query = "";
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                try
                {
                    DataTable CheckQuery = ExecuteMe.Select("Select * from online_note_progress where attachmentID='" + attachmentID + "' and LDPId ='" + LDPId + "' and University_roll_no='" + Session["Student_RNO"].ToString() + "'", "Student");
                    if (CheckQuery.Rows.Count == 0)
                    {
                        if (category == "video")
                        {
                            query = "INSERT INTO online_note_progress(University_roll_no,pauseTime,total_video_time,subjectCode,Topic_Name,type,attachmentID,LDPId) VALUES('" + Session["Student_RNO"].ToString() + "','" + vWatchedTime + "','" + totalPage + "','" + subjectCode + "','" + topicCode + "','.mp4','" + attachmentID + "','" + LDPId + "')";
                        }
                        if (category == "PPT")
                        {
                            query = "INSERT INTO online_note_progress(University_roll_no,pptProgress,subjectCode,total_ppt_slide,Topic_Name,type,attachmentID,LDPId) VALUES('" + Session["Student_RNO"].ToString() + "','" + vWatchedTime + "','" + subjectCode + "','" + totalPage + "','" + topicCode + "','pptx','" + attachmentID + "','" + LDPId + "')";
                        }
                        if (category == "PDF")
                        {
                            query = "INSERT INTO online_note_progress(University_roll_no,pdfProgress,subjectCode,Topic_Name,total_pdf_page,type,attachmentID,LDPId) VALUES('" + Session["Student_RNO"].ToString() + "','" + vWatchedTime + "','" + subjectCode + "','" + topicCode + "','" + totalPage + "','pdf','" + attachmentID + "','" + LDPId + "')";
                        }
                        ExecuteMe.DeleteInsertUpdate(query, "Student");
                        return Json(new { message = "Insert Success", status = "Success" });
                    }
                    else
                    {
                        if (category == "video")
                        {
                            query = "Update online_note_progress set total_video_time='" + totalPage + "' , pauseTime='" + vWatchedTime + "' where attachmentID='" + attachmentID + "' and LDPId='" + LDPId + "' and University_roll_no='" + Session["Student_RNO"].ToString() + "'";
                        }
                        if (category == "PPT")
                        {
                            query = "Update online_note_progress set pptProgress='" + vWatchedTime + "',total_ppt_slide='" + totalPage + "' where attachmentID='" + attachmentID + "' and LDPId='" + LDPId + "' and University_roll_no='" + Session["Student_RNO"].ToString() + "'";
                        }
                        if (category == "PDF")
                        {
                            query = "Update online_note_progress set pdfProgress='" + vWatchedTime + "',total_pdf_page='" + totalPage + "' where attachmentID='" + attachmentID + "' and LDPId='" + LDPId + "' and University_roll_no='" + Session["Student_RNO"].ToString() + "'";
                        }
                        ExecuteMe.DeleteInsertUpdate(query, "Student");
                        return Json(new { list = GetSummary(LDPId), message = "Update Success", status = "Success" });

                    }

                }
                catch (Exception e)
                {
                    return Json(new { message = e.Message, status = "Error" });
                }

            }
        }

        [HttpPost]
        public ActionResult FetchProgressReport(string subjectCode, string topicCode, string LDPId)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                try
                {
                    Summary summary = GetSummary(LDPId);
                    return Json(summary, JsonRequestBehavior.AllowGet);
                }
                catch (Exception e)
                {
                    return Json(new { message = e.Message, status = "Error" });
                }


            }
        }

        public static Summary GetSummary(string LDPId)
        {
            Summary summary = new Summary();
            DataTable dt1 = ExecuteMe.Select("Select COUNT(case when ocu.attachmentType='.mp4' then 1 END) 'TotalVideo', COUNT(case when ocu.attachmentType='.pdf' then 1 END) 'TotalPdf', COUNT(case when ocu.attachmentType='.pptx' then 1 END) 'TotalPpt'  FROM section_ldp as otm JOIN online_contentupload_tbl as ocu ON(otm.LDPId =ocu.LDPId) WHERE ocu.LDPId='" + LDPId + "' and ocu.Status='Active' and ocu.MCampusCode='"+ System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'", "Student");
            if (dt1.Rows.Count > 0)
            {
                summary.TotalVideo = dt1.Rows[0]["TotalVideo"].ToString();
                summary.TotalPdf = dt1.Rows[0]["TotalPdf"].ToString();
                summary.TotalPpt = dt1.Rows[0]["TotalPpt"].ToString();
            }
            DataTable dt = ExecuteMe.Select("Select ROUND(SUM(pauseTime) * 100.0 / SUM(total_video_time), 2) 'video' , COUNT(case when pdfProgress != '0' and type='pdf' then 1 END) 'pdfAttempted',COUNT(case when pauseTime != '0' and type='.mp4' then 1 END) 'watchedTime', ROUND(SUM(pdfProgress) * 100.0 / SUM(total_pdf_page), 2) 'pdf', COUNT(case when pptProgress != '0' and type='pptx' then 1 END) 'pptx' FROM online_note_progress where LDPId ='" + LDPId + "' and attachmentID is not NULL and University_roll_no='" + System.Web.HttpContext.Current.Session["Student_RNO"].ToString() + "'", "Student");
            if (dt.Rows.Count > 0)
            {
                summary.video = string.IsNullOrWhiteSpace(dt.Rows[0]["video"].ToString()) ? "0" : dt.Rows[0]["video"].ToString();
                summary.watchedTime = string.IsNullOrWhiteSpace(dt.Rows[0]["watchedTime"].ToString()) ? "0" : dt.Rows[0]["watchedTime"].ToString();
                summary.pdfAttempted = string.IsNullOrWhiteSpace(dt.Rows[0]["pdfAttempted"].ToString()) ? "0" : dt.Rows[0]["pdfAttempted"].ToString();
                summary.pdf = string.IsNullOrWhiteSpace(dt.Rows[0]["pdf"].ToString()) ? "0" : dt.Rows[0]["pdf"].ToString();
                summary.pptx = string.IsNullOrWhiteSpace(dt.Rows[0]["pptx"].ToString()) ? "0" : dt.Rows[0]["pptx"].ToString();
                if (summary.TotalPpt == "0")
                {
                    summary.ovpercentage = Convert.ToDouble(Convert.ToDouble(summary.video) + Convert.ToDouble(summary.pdf) + 0) / 3;
                }
                else
                {
                    summary.ovpercentage = (Convert.ToDouble(summary.video) + Convert.ToDouble(summary.pdf) + Convert.ToDouble(Convert.ToDouble(summary.pptx) * 100) / Convert.ToInt32(summary.TotalPpt)) / 3;
                }
            }
            return summary;
        }

        [HttpPost]
        public ActionResult UpdateRating(string Rating, string LDPId)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                try
                {
                    ExecuteMe.DeleteInsertUpdate("Update section_ldp set Rating='" + Rating + "' where LDPId='" + LDPId + "'", "Student");
                    return Json(new { message = "Update Success", status = "Success" });
                }
                catch (Exception e)
                {
                    return Json(new { message = e.Message, status = "Error" });
                }
            }
        }

        [HttpPost]
        public ActionResult GetContent(string attachmentID)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                try
                {
                    List<object> list = new List<object>();
                    DataTable dt = ExecuteMe.Select("Select * from online_note_progress where attachmentID='" + attachmentID + "' and University_roll_no='" + Session["Student_RNO"].ToString() + "'", "Student");
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            list.Add(new
                            {
                                pauseTime = dt.Rows[i]["pauseTime"].ToString(),
                                pptProgress = dt.Rows[i]["pptProgress"].ToString(),
                                pdfProgress = dt.Rows[i]["pdfProgress"].ToString(),
                                LDPId = dt.Rows[i]["LDPId"].ToString(),
                                attachmentID = dt.Rows[i]["attachmentID"].ToString()
                            });
                        }
                    }
                    return Json(list, JsonRequestBehavior.AllowGet);
                }
                catch (Exception e)
                {
                    return Json(new { message = e.Message, status = "Error" });
                }
            }
        }

        public static List<onlineChatCommunication> GetChatContent(string batchCode)
        {
            List<onlineChatCommunication> list = new List<onlineChatCommunication>();
            DataTable dt = ExecuteMe.Select("SELECT * from online_student_communication where SUBSTRING_INDEX('" + batchCode + "','#',2) = SUBSTRING_INDEX(batchCode,'#',2) and SUBSTRING_INDEX('" + batchCode + "','#',-2) = SUBSTRING_INDEX(batchCode,'#',-2) order by SendOn", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                string msgF = "left";


                if (dt.Rows[i]["Student_ID"].ToString() == GetStudentId())
                {
                    msgF = "right";
                }
                list.Add(new onlineChatCommunication
                {
                    Name = dt.Rows[i]["Name"].ToString(),
                    Sem = dt.Rows[i]["Semester"].ToString(),
                    Sec = dt.Rows[i]["Section"].ToString(),
                    Message = dt.Rows[i]["Message"].ToString(),
                    SendByCode = dt.Rows[i]["SendByRole"].ToString(),
                    SendByName = dt.Rows[i]["SendByName"].ToString(),
                    SendByRole = dt.Rows[i]["SendByRole"].ToString(),
                    SendOn = dt.Rows[i]["SendOn"].ToString(),
                    photo = dt.Rows[i]["Photo"].ToString(),
                    MsgFlag = msgF,
                });
            }
            return list;
        }

        [HttpPost]
        public ActionResult SubmitMessage(string msg, string batchCode)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                try
                {

                    if (string.IsNullOrWhiteSpace(msg))
                    {
                        return Json(new { message = "noMsg", status = "Error" });
                    }
                    msg = msg.Replace("'", "").Replace("\"", "").Replace("/*", " ").Replace("*/", " ").Replace("#", " ").Replace("\\", "").Trim();
                    if (string.IsNullOrWhiteSpace(msg))
                    {
                        return Json(new { message = "noMsg", status = "Error" });
                    }

                    string query = "INSERT INTO online_student_communication(University_roll_no,Student_ID,Name,Course,Semester,Section,Message,SendOn,SendBy,SendByRole,SendFrom,Session,BatchCode,Photo) VALUES('"
                        + Session["Student_RNO"].ToString() + "','" + GetStudentId() + "','" + Session["Temp_User_Name"] + "',SUBSTRING_INDEX('" + Session["Tag"] + "',':',1),SUBSTRING_INDEX(SUBSTRING_INDEX('" + batchCode + "','#',2),'#',-1),SUBSTRING_INDEX(SUBSTRING_INDEX('" + batchCode + "','#',3),'#',-1),'" + Export.ToTitle(msg) + "',NOW(),'" + GetStudentId() + "','Student','" + Request.UserHostAddress + "','" + Session[Application.AMS.ToString()] + "','" + batchCode + "','" + Session["Student_Photo"] + "')";
                    ExecuteMe.DeleteInsertUpdate(query, "Student");
                    List<onlineChatCommunication> chatSummary = new List<onlineChatCommunication>();
                    chatSummary = GetChatContent(batchCode);
                    return Json(new { chatSummary = chatSummary, message = "Success", status = "Success" });
                }
                catch (Exception e)
                {
                    return Json(new { message = e.Message, status = "Error" });
                }
            }
        }

        [HttpPost]
        public ActionResult Communication(string batchCode)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            var currentChat = GetChatContent(batchCode);

            return Json(currentChat, JsonRequestBehavior.DenyGet);
        }



        #endregion




        #region Online Campus Details Update Regular 

        public ActionResult _EDITREGULARDETAILS()
        {
            return View();
        }
        public ActionResult EditRegularDetailsStudent()
        {
            if (Session["Student_ID"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["MyType"] = "FMS";
                Session["Doc_ID"] = "";

                if (!string.IsNullOrEmpty(Session["New_Student_ID"]?.ToString()))
                {
                    CheckDocID(Session["New_Student_ID"].ToString());
                }
                return View();
            }
        }
        [HttpPost]
        public JsonResult SubmitFinalOldStudentSubmitDetails()
        {
            string RStatus = "Error", RMsg = "Sorry!! Session Expired. Re-Login And Try Again...";
            if (Session["Student_ID"] == null || Session["Student_RNO"] == null)
            {
                return Json(new { RStatus = RStatus, RMsg = RMsg }, JsonRequestBehavior.AllowGet);
            }
            Session["HideMenu"] = "No";

            ExecuteMe.DeleteInsertUpdate("INSERT INTO `restrict_to_update_details` (GLARegNo,UpdatedFrom,UpdatedOn) VALUES ('" + Session["Student_RNO"].ToString() + "','" + Request.UserHostAddress + "',NOW());", "Lms");

            RStatus = "Success"; RMsg = "Details Updated Successfully";

            return Json(new { RStatus = RStatus, RMsg = RMsg, LinkRedirect = "/Home/Index" }, JsonRequestBehavior.AllowGet);
        }
        protected string CheckDocID(string NewStudentID)
        {
            string[] str = Session["Details"].ToString().Split('#');
            string nextsemester = nextsem(str[3], str[2], Session["New_Student_ID"].ToString());
            if (nextsemester == "")
            {
                TempData["NextSem"] = str[2];
            }
            else
            {
                TempData["NextSem"] = nextsemester;
            }
            {
                DataTable dtType = ExecuteMe.Select("Select A.Col1,B.`Session` from student_admission_extra_details A,student_master B where A.Student_ID=B.Student_ID AND A.Student_ID='" + Session["New_Student_ID"].ToString() + "'", "Student");
                TempData["AType"] = dtType.Rows[0]["Col1"].ToString();
                TempData["ASession"] = dtType.Rows[0]["Session"].ToString();
            }
            //For Doc ID
            {
                DataTable DID = ExecuteMe.Select("SELECT A.Student_ID as 'NID',A.File_No,B.Student_ID,EDoct_ID from student_master_temp A, student_semester B where A.New_Student_ID = B.Student_ID And A.New_Student_ID='" + NewStudentID + "'", "Attendance");
                foreach (DataRow DR in DID.Rows)
                {
                    if (DR["EDoct_ID"].ToString().Length <= 0)
                    {
                        ExecuteMe.DeleteInsertUpdate("Update student_semester set EDoct_ID='" + Export.GenerateEncrypterFileName(DR["NID"].ToString() + "_" + DR["File_No"].ToString()) + "' where Student_ID='" + DR["Student_ID"] + "'", "Attendance");
                    }
                }

                string SID = "", DocID = "", File = "", RegNo = "", RollNo = "";
                Export.GetEncryptedDataForStudent(DID.Rows[0]["Student_ID"].ToString(), out SID, out DocID, out File, out RegNo, out RollNo);
                Session["Doc_ID"] = DocID;
                return DocID;
            }

        }
        protected string nextsem(string CourseCode, string mySem, string Id)
        {
            string q = "select * from fee_management.current_fee_session A,(SELECT CampusCode,AdmissionSubSession FROM student_semester WHERE Student_ID='" + Id + "') B where A.CampusCode=B.CampusCode AND A.AdmissionSubSession=B.AdmissionSubSession AND Extra!=Hostel ";
            DataTable dt211 = ExecuteMe.Select(q, "Student");
            if (dt211.Rows.Count > 0)
            {
                q = "Select * from gla_student_management.student_master A where A.`Session`='" + Export.GetStudentFeeSession(StudentInputType.StudentID, Id, FeeType.Hostel) + "' And A.Student_ID='" + Id + "'";
                DataTable dt21111_ = ExecuteMe.Select(q, "Student");
                if (dt21111_.Rows.Count <= 0)
                {
                    //q = "select Semester from semtocourse where Course_Code=" + CourseCode+ " And Semester>'" +mySem+ "' order by MyYearNum,Semester LIMIT 1";
                    q = "Select B.Course_Code,B.Semester from (Select DISTINCT B.Course_Code,MyYearNum from student_semester A, semtocourse B where A.Course_Code=B.Course_Code And A.Semester=B.Semester And A.Student_ID=" + Id + ") A , semtocourse B where A.Course_Code=B.Course_Code And B.MyYearNum>A.MyYearNum ORDER BY B.MyYearNum,B.MySemNum LIMIT 1";
                    DataTable dt21111 = ExecuteMe.Select(q, "Student");
                    if (dt21111.Rows.Count > 0)
                    {
                        return dt21111.Rows[0][1].ToString();
                    }
                    else
                    {
                        return "PO";
                    }
                }
            }
            return "";
        }
        #endregion

        #region syllabus update changes
        [HttpPost]
        public ActionResult GetAllPreviousYearDetails(string subCode)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                List<object> Getlist = new List<object>();

                string queryCh = "SELECT id, `Session`,Term,PaperType,FileName,`Status`,Subjecct_Code,Subject_Name,Subject_Type From previous_year_paper_detail WHERE `Status`='Active' and Subjecct_Code='" + subCode + "'";
                DataTable dt = ExecuteMe.Select(queryCh, "Attendance");
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Getlist.Add(new
                        {
                            id = dr["id"].ToString(),
                            Session = dr["Session"].ToString(),
                            Term = dr["Term"].ToString(),
                            PaperType = dr["PaperType"].ToString(),
                            FileName = "https://glauniversity.in:8107/Content/office_docs/PreviousYearPaper/" + dr["FileName"].ToString(),
                            Status = dr["Status"].ToString(),
                            Subject_Code = dr["Subjecct_Code"].ToString(),
                            Subject_Name = dr["Subject_Name"].ToString(),
                            Subject_Type = dr["Subject_Type"].ToString(),
                        });
                    }
                }
                return Json(new { Message = "Success", Status = "Success", Getlist = Getlist }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e) { return Json(new { Message = "Sorry!! Some Error Occurred", Status = "Error" }, JsonRequestBehavior.AllowGet); }
        }

        public static object getAssignmetsUpdated(string SubjectType, string SubjectCode, string category)
        {

            List<reportAssignment> report = new List<reportAssignment>();
            //string query = "SELECT DISTINCT C.ReferenceNo,A.BatchID, C.ResponseType,C.Status,C.Category,C.SubjectName,C.isAttachmentRequired,C.isTextRequired,C.Module,C.Topic,C.Title,C.Discription,C.SubmittedOn as 'PostedOn',C.SubmittedBy as 'PostedBy',C.MaxMarks,C.MinMarks,DATE_FORMAT( C.StartDate,'%d.%m.%y') as 'StartDate',DATE_FORMAT( C.EndDate,'%d.%m.%y') as 'EndDate',C.EncFileName,status1 FROM (select DISTINCT Z.*,CASE WHEN enddate < CURDATE() THEN 'Expired' WHEN startdate > CURDATE() THEN 'Upcoming' ELSE 'Active' END AS status1 from subject_forum_summary A1,subject_forum_courses B1 where A1.ReferenceNo=B1.RefNo and A1.Category='" + SubjectType + "' and A1.SubjectCode=B1.SubjectCode and A1.SubjectCode='" + SubjectCode + "') Z FROM `subject_forum_courses` A,student_batch B,subject_forum_summary C where A.BatchId=B.Batch_ID and A.SubjectCode='" + SubjectCode + "' and A.RefNo=C.ReferenceNo and B.Student_ID='" + System.Web.HttpContext.Current.Session["Student_ID"].ToString() + "' and C.Category='" + category + "'";

            string query = "SELECT * FROM ( SELECT DISTINCT(A.BatchId) as 'BatchId', C.ReferenceNo, C.AllowPlagiarism, C.ResponseType, C. STATUS, C.Category, C.SubjectName, C.isAttachmentRequired, C.isTextRequired, C.Module, C.Topic, C.Title, C.Discription, C.SubmittedOn AS 'PostedOn', C.SubmittedBy AS 'PostedBy', C.MaxMarks, C.MinMarks, DATE_FORMAT(C.StartDate, '%d.%m.%y') AS 'StartDate', DATE_FORMAT(C.EndDate, '%d.%m.%y') AS 'EndDate', C.EncFileName FROM `subject_forum_courses` A, student_batch B, subject_forum_summary C WHERE A.BatchId = B.Batch_ID AND A.SubjectCode = '" + SubjectCode + "' AND A.RefNo = C.ReferenceNo AND B.Student_ID = '" + GetStudentId() + "' AND C.Category = '" + category + "' ORDER BY C.SubmittedOn DESC ) Z LEFT JOIN ( SELECT DISTINCT A.ReferenceNo, CASE WHEN enddate < CURDATE() THEN 'Expired' WHEN startdate > CURDATE() THEN 'Upcoming' ELSE 'Active' END AS status1 FROM subject_forum_summary A, subject_forum_courses B WHERE A.ReferenceNo = B.RefNo AND A.Category = '" + category + "' AND A.SubjectCode = B.SubjectCode AND A.SubjectCode = '" + SubjectCode + "' ) X ON Z.ReferenceNo = X.ReferenceNo ";


            DataTable dt = ExecuteMe.Select(query, "Attendance");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string NewStatus1 = "", Ass_SubmittedOn = "", ReplyMessage = "", isEvaluated = "", obtMarks = "", EncFileName = "", FileType = "", Feedback = "";
                    DataTable daa = ExecuteMe.Select("select AssignmentID,`Status`, DATE_FORMAT(SubmittedOn, '%d %b,%Y') as 'Ass_SubmittedOn', Message as 'ReplyMessage', ObtMarks, IsEvaluated,EID,Type, Feedback from assignment_library_student where Student_ID='" + GetStudentId() + "' and AssignmentID='" + dt.Rows[i]["ReferenceNo"].ToString() + "'", "Student");
                    if (daa.Rows.Count > 0)
                    {
                        if (daa.Rows[0]["Status"].ToString() == "Submitted")
                        {
                            NewStatus1 = "Submitted";
                        }
                        if (daa.Rows[0]["Status"].ToString() == "Rejected")
                        {
                            NewStatus1 = "Rejected";
                        }
                        if (daa.Rows[0]["Status"].ToString() == "Evaluated")
                        {
                            NewStatus1 = "Evaluated";
                        }
                        Ass_SubmittedOn = daa.Rows[0]["Ass_SubmittedOn"].ToString();
                        ReplyMessage = daa.Rows[0]["ReplyMessage"].ToString();
                        obtMarks = daa.Rows[0]["ObtMarks"].ToString();
                        isEvaluated = daa.Rows[0]["IsEvaluated"].ToString();
                        EncFileName = daa.Rows[0]["EID"].ToString();
                        FileType = daa.Rows[0]["Type"].ToString();
                        Feedback = daa.Rows[0]["Feedback"].ToString();
                    }
                    report.Add(new reportAssignment
                    {

                        Title = dt.Rows[i]["Title"].ToString(),
                        StartDtae = dt.Rows[i]["StartDate"].ToString(),
                        EndDate = dt.Rows[i]["EndDate"].ToString(),
                        MinMarks = dt.Rows[i]["MinMarks"].ToString() == "" ? "0" : dt.Rows[i]["MinMarks"].ToString(),
                        MaxMarks = dt.Rows[i]["MaxMarks"].ToString() == "" ? "0" : dt.Rows[i]["MaxMarks"].ToString(),
                        EncFileName = dt.Rows[i]["EncFileName"].ToString(),
                        Topic = dt.Rows[i]["Topic"].ToString(),
                        Status = dt.Rows[i]["Status1"].ToString(),
                        //Status = (NewStatus1 == "") ? dt.Rows[i]["Status"].ToString() : NewStatus1,
                        NewStatus = NewStatus1,
                        SubmittedOn = Ass_SubmittedOn,
                        Ass_SubmittedOn = Ass_SubmittedOn,
                        PostedOn = dt.Rows[i]["PostedOn"].ToString(),
                        PostedBy = dt.Rows[i]["PostedBy"].ToString(),
                        Discription = dt.Rows[i]["Discription"].ToString(),
                        ReferenceNo = dt.Rows[i]["ReferenceNo"].ToString(),
                        ResponseType = dt.Rows[i]["ResponseType"].ToString(),
                        Category = dt.Rows[i]["Category"].ToString(),
                        isAttachmentRequired = dt.Rows[i]["isAttachmentRequired"].ToString(),
                        isTextRequired = dt.Rows[i]["isTextRequired"].ToString(),
                        Module = dt.Rows[i]["Module"].ToString(),
                        BatchID = dt.Rows[i]["BatchId"].ToString(),
                        SubjectName = dt.Rows[i]["SubjectName"].ToString(),
                        ReplyMessage = ReplyMessage,
                        obtMarks = obtMarks,
                        isEvaluated = isEvaluated,
                        EID = EncFileName,
                        FileType = FileType,
                        Feedback = Feedback,
                        AllowPlagiarism = dt.Rows[i]["AllowPlagiarism"].ToString(),

                    });

                }

            }
            return report;
        }

        [HttpPost]
        public ActionResult getAssignedreport(string SubjectType, string SubjectCode, string category)
        {

            return Json(new { Message = "Success", Status = "Success", Getlist = getAssignmetsUpdated(SubjectType, SubjectCode, category) }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult submitAssignmentNew(assignmenDetailsForSubmit noP)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string msg = "";
            try
            {
                string postedByName = "", curr_session = Session[Application.AMS.ToString()].ToString(), query = "";



                System.Data.DataTable dt = ExecuteMe.Select("select Employee_Name from employee_master where `Employee_ID` ='" + noP.UploadedByID + "'", "Student");
                System.Data.DataTable dt1 = ExecuteMe.Select("select AssignmentID from assignment_library_student WHERE Student_ID='" + GetStudentId() + "' and AssignmentID='" + noP.assignmentID + "' ;", "Student");


                if (dt.Rows.Count > 0)
                {
                    postedByName = dt.Rows[0][0].ToString();
                }


                DateTime dtm = Convert.ToDateTime(noP.UploadedOn);
                string mydt = dtm.Year + "-" + dtm.Month.ToString().PadLeft(2, '0') + "-" + dtm.Day.ToString().PadLeft(2, '0');

                if (noP.NewStatus == "Rejected")
                {
                    query = "update assignment_library_student set EID='" + Export.GenerateEncrypterFileName(noP.assignmentID + '_' + GetStudentId()) + "',Type='', Status='Submitted', SubmittedOn=now(), SubmittedFrom='" + Request.UserHostAddress + "', Message='" + noP.Message + "' where  AssignmentID='" + noP.assignmentID + "' and Student_ID='" + GetStudentId() + "'";
                }
                if (noP.NewStatus == "" || noP.NewStatus == null)
                {
                    if (dt1.Rows.Count == 0)
                    {
                        if (noP.ResponseType == "Attachment" || noP.ResponseType == "Video")
                        {
                            query = "insert into assignment_library_student(AssignmentID,ResponseType,Session,Batch,SubjectCode,SubjectName,Status, UploadedOn,UploadedByID," +
                        "UploadedByName,StartOn,ExpireOn,Caption,Module,Message,MaxMarks,MinMarks,Student_ID,SubmittedOn,SubmittedFrom, SubmitType, EID, isEvaluated, Type, PlagiarismDetected) " +
                        "Values ('" + noP.assignmentID + "','" + noP.ResponseType + "','" + curr_session + "','" + noP.BatchID.ToString() + "','" + noP.SubjectCode + "','" + noP.SubjectName + "'" +
                        ",'Submitted','" + mydt + "','" + noP.UploadedByID + "','" + postedByName + "','" + noP.StartOn + "','" + noP.ExpiredOn + "','" + noP.Caption + "','" + noP.Module + "','" + noP.Message + "','" + noP.MaxMarks + "'" +
                        ",'" + noP.MinMarks + "','" + GetStudentId() + "',now(),'" + Request.UserHostAddress + "','" + noP.SubmitType + "'," +
                        "'" + Export.GenerateEncrypterFileName(noP.assignmentID + '_' + GetStudentId()) + "','No','." + noP.FileType + "','" + noP.PlagiarismDetected + "')";
                        }
                        if (noP.ResponseType == "Text" || noP.ResponseType == "Voice")
                        {
                            query = "insert into assignment_library_student(AssignmentID,ResponseType,Session,Batch,SubjectCode,SubjectName,Status, UploadedOn,UploadedByID," +
                        "UploadedByName,StartOn,ExpireOn,Caption,Module,Message,MaxMarks,MinMarks,Student_ID,SubmittedOn,SubmittedFrom, SubmitType,isEvaluated,Type, PlagiarismDetected) " +
                        "Values ('" + noP.assignmentID + "','" + noP.ResponseType + "','" + curr_session + "','" + noP.BatchID.ToString() + "','" + noP.SubjectCode + "','" + noP.SubjectName + "'" +
                        ",'Submitted','" + mydt + "','" + noP.UploadedByID + "','" + postedByName + "','" + noP.StartOn + "','" + noP.ExpiredOn + "','" + noP.Caption + "','" + noP.Module + "','" + noP.Message.Replace("'", "''") + "','" + noP.MaxMarks + "'" +
                        ",'" + noP.MinMarks + "','" + GetStudentId() + "',now(),'" + Request.UserHostAddress + "','" + noP.SubmitType + "','No','" + noP.FileType + "','" + noP.PlagiarismDetected + "')";
                        }
                        ExecuteMe.DeleteInsertUpdate(query, "Student");
                        msg = "Assignment Solution Uploaded Successfully..You would be getting feedback soon...";
                    }
                    else
                    {
                        msg = "Assignment is already submitted";
                    }

                }

                return Json(new { Status = "Success", msg = msg, Getlist = getAssignmetsUpdated(noP.SubmitType, noP.SubjectCode, noP.Category) });

            }
            catch (Exception ex)
            {
                string str = ex.ToString();
                msg = "Sorry! Error During Solution Uploaded.. Please Retry After Some Time...";
                return Json(new { Status = "Error", msg = msg });
            }

        }

        [HttpPost]
        public ActionResult submitLectureRating(string RatingCount, string lectID, string batchID)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {

                DataTable dt = MyConnections.Select("select FeedbackRate from lecture_attendance where Lecture_ID='" + lectID + "' and Student_ID='" + GetStudentId() + "'");
                var IsFeedback = Convert.ToInt32(dt.Rows[0][0].ToString());
                string query = "";
                if (IsFeedback == 0)
                {
                    query = "UPDATE lecture_attendance SET FeedbackRate ='" + RatingCount + "' where Lecture_ID='" + lectID + "' and Student_ID='" + GetStudentId() + "'";
                    MyConnections.DeleteInsertUpdate(query, "Student");
                }


                BatchP pp = new BatchP();
                pp.Batch = batchID;

                return Json(new { Status = "Success", alist = DateWiseAttendance(pp), IsFeedback = IsFeedback });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error" });
            }
            ;
        }

        public static string val = "";
        private static int ccnt = 0;
        public static Dictionary<string, string> My_dict = new Dictionary<string, string>();


        public static int FillChild(List<TeamTree> parent, int IID, DataTable dtempsub, string rot)
        {
            DataView dv1 = dtempsub.DefaultView;
            dv1.RowFilter = " Child_Id=" + IID;
            DataTable dtNew = dv1.ToTable();

            if (dtNew.Rows.Count > 0)
            {
                TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
                foreach (DataRow dr in dtNew.Rows)
                {
                    TeamTree u1 = new TeamTree();
                    getVal g = new getVal();

                    u1.text = dr["Node_Name"].ToString();


                    val = val + " # " + dr["Node_Name"].ToString();

                    g.textForTopicSub = " # " + dr["Node_Name"].ToString();
                    DataTable tb = ExecuteMe.Select("SELECT ReferenceNo FROM `online_contentupload_tbl` where LDPId='" + dr["Parent_Id"] + "' and MCampusCode='"+ System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'", "Student");
                    string iscontent = "N";
                    if (tb.Rows.Count > 0)
                    {
                        iscontent = "Y";
                        My_dict.Add(dr["Parent_Id"].ToString() + "$" + tb.Rows[0][0].ToString(), val);
                    }
                    u1.nodeType = "Sub";
                    u1.typeId = dr["Parent_Id"].ToString();
                    u1.tags = new List<string>();
                    u1.nodes = new List<TeamTree>();
                    int mycnt = FillChild(u1.nodes, Convert.ToInt32(dr["Parent_Id"].ToString()), dtempsub, rot);
                    string cls = "danger";

                    if (u1.nodes.Count > 0)
                    {
                        var m = val.Split('#');
                        val = "";
                        for (int i = 0; i < m.Length - 1; i++)
                        {
                            if (val == "")
                            {
                                val = m[i];
                            }
                            else
                            {
                                val = val + "#" + m[i].ToString();
                            }

                        }
                        cls = "success";
                    }
                    else
                    {
                        u1.nodes = null;
                        var m = val.Split('#');
                        val = "";
                        for (int i = 0; i < m.Length - 1; i++)
                        {
                            if (val == "")
                            {
                                val = m[i];
                            }
                            else
                            {
                                val = val + "#" + m[i].ToString();
                            }

                        }

                    }
                    parent.Add(u1);
                    ccnt++;
                }
                return ccnt;
            }
            else
            {
                return ccnt;
            }
        }
        [HttpPost]
        public ActionResult SyllabusDetails(DropdownTextValue pp)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                string Url = "", query = "select Syl from subject_master WHERE Subject_Code ='" + pp.Text.ToString() + "'";
                DataTable dt = ExecuteMe.Select(query, "Student");
                if (Convert.ToInt32(dt.Rows[0][0]) == 1)
                {
                    Url = "https://glauniversity.in:8107/Students/Subjects/Syllabus/" + pp.Text.Replace(" ", "_") + ".pdf";
                }
                return Json(new { Status = "Success", Message = "Success", url = Url });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = "Error During Record Processing" });
            }

        }

        [HttpPost]
        public ActionResult GetTopicSubtopic1(DropdownTextValue pp)
        {
            string[] str = pp.Text.Split('#');
            string SubjectCode = str[3], module_id = pp.Value;

            string q = "select * from subject_hierarchy where SubjectCode='" + SubjectCode + "'";
            DataTable d = MyConnections.Select(q, Connection.Attendance.ToString());
            //var parentId = "8194";
            //string s = parentId;
            List<TeamTree> locations = new List<TeamTree>();
            TeamTree u1 = new TeamTree();
            getVal g = new getVal();

            TextInfo myTI = new CultureInfo("en-US", false).TextInfo;

            u1.nodes = new List<TeamTree>();
            DataView dv1 = d.DefaultView;
            dv1.RowFilter = " Child_Id=" + module_id;

            DataTable dtNew = dv1.ToTable();

            My_dict = new Dictionary<string, string>();
            for (int i = 0; i < dtNew.Rows.Count; i++)
            {
                val = "";
                //My_dict.Add("text", dtNew.Rows[i]["Node_Name"].ToString());

                string root = dtNew.Rows[i]["Node_Name"].ToString();

                TeamTree u2 = new TeamTree();
                u2.text = dtNew.Rows[i]["Node_Name"].ToString();
                val = dtNew.Rows[i]["Node_Name"].ToString();
                string query = "SELECT ReferenceNo FROM `online_contentupload_tbl` where ReferenceNo like '" + dtNew.Rows[i]["Node_Name"].ToString() + "#%' and MCampusCode='"+ System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'";
                DataTable tb = ExecuteMe.Select("SELECT ReferenceNo FROM `online_contentupload_tbl` where LDPId='" + dtNew.Rows[i]["Parent_Id"].ToString() + "' and MCampusCode='"+ System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'", "Student");
                string iscontent = "N";
                if (tb.Rows.Count > 0)
                {
                    iscontent = "Y";
                    My_dict.Add(dtNew.Rows[i]["Parent_Id"].ToString() + '$' + tb.Rows[0][0].ToString(), val);
                }

                g.textForTopicSub = dtNew.Rows[i]["Node_Name"].ToString();
                u2.nodeType = "Sub";
                u2.typeId = dtNew.Rows[i]["Parent_Id"].ToString();
                //  u2.employeecode = d.Rows.ToString();
                u2.tags = new List<string>();
                u2.nodes = new List<TeamTree>();
                ccnt = 0;
                int mycnt = FillChild(u2.nodes, Convert.ToInt32(dtNew.Rows[i]["Parent_Id"].ToString()), d, root);
                string cls = "danger";
                if ((mycnt) > 0)
                {
                    cls = "success";
                    //u2.tags.Add("<button type=\"button\" class=\"mycircle btn btn-xs btn-" + cls + " \" title=\"Total Team Members\">" + (mycnt) + "</button><i class='fa fa-plus text-success' onclick=\"return LoadContactPersons('" + dr["OfficerName"].ToString() + "','" + dr["OfficerId"].ToString() + "','" + dr["OfficerLevel"].ToString() + "','" + dr["OfficerPath"].ToString() + dr["OfficerName"].ToString() + "/');\" title='Click To Add New Team Member' ></i>&nbsp;<i class='fa fa-close text-danger' onclick=\"return DeactivateContactPersons('" + dr["OfficerId"].ToString() + "','" + dr["OfficerName"].ToString() + "','" + mycnt + "');\" title='Click To Delete Team Hierarchy' ></i>");
                    // u2.tags.Add("<button type=\"button\" class=\"mycircle btn btn-xs btn-" + cls + " \" title=\"Total Team Members\">" + (mycnt) + "</button><i class='fa fa-plus text-success' onclick=\"return LoadContactPersons('" + dr["name"].ToString() + "','" + dr["currentid"].ToString() + "','" + dr["currentid"].ToString() + "','" + dr["children"].ToString() + dr["name"].ToString() + "/');\" title='Click To Add New Team Member' ></i>&nbsp;<i class='fa fa-times text-danger' onclick=\"return DeactivateContactPersons('" + dr["currentid"].ToString() + "','" + dr["name"].ToString() + "','" + mycnt + "','" + dr["employeecode"] + "');\" title='Click To Delete Team Hierarchy' ></i>");
                }
                else
                {
                    u2.nodes = null;
                    //u2.tags.Add("<button type=\"button\" class=\"mycircle btn btn-xs btn-" + cls + " \" title=\"Total Team Members\">0</button><i class='fa fa-plus text-success' onclick=\"return LoadContactPersons('" + dr["OfficerName"].ToString() + "','" + dr["OfficerId"].ToString() + "','" + dr["OfficerLevel"].ToString() + "','" + dr["OfficerPath"].ToString() + dr["OfficerName"].ToString() + "/');\" title='Click To Add New Team Member' ></i>&nbsp;<i class='fa fa-close text-danger' onclick=\"return DeactivateContactPersons('" + dr["OfficerId"].ToString() + "','" + dr["OfficerName"].ToString() + "','0');\" title='Click To Delete Team Hierarchy' ></i>");
                    //u2.tags.Add("<button type=\"button\" class=\"mycircle btn btn-xs btn-" + cls + " \" title=\"Total Team Members\">0</button><i class='fa fa-plus text-success' onclick=\"return LoadContactPersons('" + dr["name"].ToString() + "','" + dr["currentid"].ToString() + "','" + dr["currentid"].ToString() + "','" + dr["children"].ToString() + dr["name"].ToString() + "/');\" title='Click To Add New Team Member' ></i>&nbsp;<i class='fa fa-times text-danger' onclick=\"return DeactivateContactPersons('" + dr["currentid"].ToString() + "','" + dr["name"].ToString() + "','0','" + dr["employeecode"] + "');\" title='Click To Delete Team Hierarchy' ></i>");
                }
                //cccnt = cccnt + mycnt;
                u1.nodes.Add(u2);
                locations.Add(u1);

                var jsonSerialiser = new JavaScriptSerializer();
                var products = locations.ToList();
                var json = jsonSerialiser.Serialize(products);
                var k = val.ToString();
                List<MyObject> objects = JsonConvert.DeserializeObject<List<MyObject>>(json);
            }
            return Json(new { list = My_dict.ToList(), JsonRequestBehavior.AllowGet });
        }


        [HttpPost]
        public ActionResult submitLectureComment(string Comment, string lectID, string batchID)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                string query = "UPDATE lecture_attendance SET FeedbackComment ='" + Comment.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "' where Lecture_ID='" + lectID + "' and Student_ID='" + GetStudentId() + "'";
                MyConnections.DeleteInsertUpdate(query, "Student");
                BatchP pp = new BatchP();
                pp.Batch = batchID;
                return Json(new { Status = "Success", alist = DateWiseAttendance(pp) });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error" });
            }
            ;
        }

        public static List<module> GetModule(string subjectCode)
        {

            string q = "select distinct Parent_Id,Node_Name,Child_Id from subject_hierarchy where SubjectCode='" + subjectCode + "' and NodeType='Module' ORDER BY Parent_Id LIMIT 5;";
            DataTable dt = MyConnections.Select(q, "Student");
            List<module> list = new List<module>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new module
                {
                    Module = dt.Rows[i]["Node_Name"].ToString(),
                    Parent_Id = dt.Rows[i]["Parent_Id"].ToString(),
                    Child_Id = dt.Rows[i]["Child_Id"].ToString()
                });
            }

            return list;
        }

        [HttpPost]
        public ActionResult ViewTopicContent(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                if (dd.Text.IsNullOrWhiteSpace())
                {
                    return Json(new { message = "Error during recording processing", status = "Error" }, JsonRequestBehavior.AllowGet);
                }
                string[] str = dd.Text.Split('#');
                List<ModuleContent> list = new List<ModuleContent>();
                //string query = "SELECT id, ReferenceNo,AttachmentType,FileName,`Status`,LDPId,Added_By,DATE_FORMAT(Added_On,'%d.%m.%Y') as Added_On From online_contentupload_tbl WHERE `Status`='Active' and SUBSTRING_INDEX(SUBSTRING_INDEX(ReferenceNo,'#',-4),'#',1 ) = '" + dd.Value + "' and ReferenceNo like '%" + str[3] + "%'";
                string query = "SELECT id, ReferenceNo,AttachmentType,FileName,`Status`,LDPId,Added_By,DATE_FORMAT(Added_On,'%d.%m.%Y') as Added_On From online_contentupload_tbl WHERE `Status`='Active' and ReferenceNo LIKE '%" + dd.Value + "%' and ReferenceNo LIKE '%" + str[3] + "%' and MCampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "'";
                DataTable dt = MyConnections.Select(query, "Student");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(new ModuleContent
                        {
                            id = dt.Rows[i]["id"].ToString(),
                            ReferenceNo = dt.Rows[i]["ReferenceNo"].ToString(),
                            FileName = dt.Rows[i]["FileName"].ToString(),
                            AttachmentType = dt.Rows[i]["AttachmentType"].ToString(),
                            AddedBy = dt.Rows[i]["Added_By"].ToString(),
                            AddedOn = dt.Rows[i]["Added_On"].ToString(),
                            Status = dt.Rows[i]["Status"].ToString(),

                        });
                    }
                }
                return Json(new { Message = "Module Content Fetched", Status = "Success", list = list, JsonRequestBehavior.AllowGet });

                //return Json(moduleContent, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { message = e.Message, status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public ActionResult GetModuleMaterialNew(string subjectCode, string ldpid)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                if (ldpid.IsNullOrWhiteSpace())
                {
                    return Json(new { message = "Error during recording processing", status = "Error" }, JsonRequestBehavior.AllowGet);
                }
                List<ModuleContent> list = new List<ModuleContent>();
                string contentPath = "https://glauniversity.in:8107";
                string query = "SELECT id,WikiContent, ReferenceNo,AttachmentType,FileName,`Status`,LDPId,Added_By,DATE_FORMAT(Added_On,'%d.%m.%Y') as Added_On, LDPId From online_contentupload_tbl WHERE `Status`='Active' and LDPId ='" + ldpid + "' and MCampusCode='"+ System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'";
                DataTable dt = MyConnections.Select(query, "Student");
                DataTable dt31 = Session["Base"] as DataTable;
                DataRow[] DRS = dt31.Select("Tag='BaseUrlAttendance'");
                string add = "";
                if (DRS.Length > 0)
                {
                    add = DRS[0]["Site"].ToString();
                }
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(new ModuleContent
                        {
                            id = dt.Rows[i]["id"].ToString(),
                            ReferenceNo = dt.Rows[i]["ReferenceNo"].ToString(),
                            FileName = dt.Rows[i]["FileName"].ToString(),
                            AttachmentType = dt.Rows[i]["AttachmentType"].ToString(),
                            AddedBy = dt.Rows[i]["Added_By"].ToString(),
                            AddedOn = dt.Rows[i]["Added_On"].ToString(),
                            Status = dt.Rows[i]["Status"].ToString(),
                            ldpid = dt.Rows[i]["LDPId"].ToString(),
                            url = contentPath + "/Content/office_docs/NewTopicContent/" + dt.Rows[i]["FileName"].ToString(),
                            wikiContent = dt.Rows[i]["WikiContent"].ToString(),
                        });
                    }
                }
                return Json(new { Message = "Module Content Fetched", Status = "Success", list = list, JsonRequestBehavior.AllowGet });

            }
            catch (Exception e)
            {
                return Json(new { message = e.Message, status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult GetModuleMaterial(string category, string subjectCode, string topicCode, string refNo, string LDPId)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                if (refNo.IsNullOrWhiteSpace())
                {
                    return Json(new { message = "Error during recording processing", status = "Error" }, JsonRequestBehavior.AllowGet);
                }
                string fileType = "";
                if (category == "PDF")
                {
                    fileType = ".pdf";
                }
                if (category == "VIDEO")
                {
                    fileType = ".mp4";
                }
                if (category == "PPT")
                {
                    fileType = ".pptx";
                }
                if (category == "Wiki Content")
                {
                    fileType = "Wiki Content";
                }
                //string[] str = dd.Text.Split('#');
                List<ModuleContent> list = new List<ModuleContent>();

                string contentPath = "https://glauniversity.in:8107";

                string query = "SELECT id,WikiContent, ReferenceNo,AttachmentType,FileName,`Status`,LDPId,Added_By,DATE_FORMAT(Added_On,'%d.%m.%Y') as Added_On, LDPId From online_contentupload_tbl WHERE `Status`='Active' and AttachmentType='" + fileType + "' and LDPId ='" + LDPId + "' and MCampusCode='"+ System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'";
                DataTable dt = MyConnections.Select(query, "Student");
                DataTable dt31 = Session["Base"] as DataTable;
                DataRow[] DRS = dt31.Select("Tag='BaseUrlAttendance'");
                string add = "";
                if (DRS.Length > 0)
                {
                    add = DRS[0]["Site"].ToString();
                }
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(new ModuleContent
                        {
                            id = dt.Rows[i]["id"].ToString(),
                            ReferenceNo = dt.Rows[i]["ReferenceNo"].ToString(),
                            FileName = dt.Rows[i]["FileName"].ToString(),
                            AttachmentType = dt.Rows[i]["AttachmentType"].ToString(),
                            AddedBy = dt.Rows[i]["Added_By"].ToString(),
                            AddedOn = dt.Rows[i]["Added_On"].ToString(),
                            Status = dt.Rows[i]["Status"].ToString(),
                            ldpid = dt.Rows[i]["LDPId"].ToString(),
                            url = contentPath + "/Content/office_docs/NewTopicContent/" + dt.Rows[i]["FileName"].ToString(),
                            wikiContent = dt.Rows[i]["WikiContent"].ToString(),
                        });
                    }
                }
                return Json(new { Message = "Module Content Fetched", Status = "Success", list = list, JsonRequestBehavior.AllowGet });

            }
            catch (Exception e)
            {
                return Json(new { message = e.Message, status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult StudyMaterial(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                if (dd.Text.IsNullOrWhiteSpace())
                {
                    return Json(new { message = "Error during recording processing", status = "Error" }, JsonRequestBehavior.AllowGet);
                }
                string[] BatchCodeString = dd.Text.Split('#');
                List<module> moduleList = new List<module>();
                moduleList = GetModule(BatchCodeString[3]);
                return Json(moduleList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { message = e.Message, status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult FetchProgressReportoffline(string subjectCode, string topicCode, string module, string LDPId)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                try
                {
                    Summary summary = GetSummaryReport(subjectCode, topicCode, module, LDPId);
                    return Json(summary, JsonRequestBehavior.AllowGet);
                }
                catch (Exception e)
                {
                    return Json(new { message = e.Message, status = "Error" });
                }
            }
        }

        public static Summary GetSummaryReport(string subjectCode, string topicCode, string module, string LDPId)
        {
            Summary summary = new Summary();
            //DataTable dt1 = ExecuteMe.Select("Select COUNT(case when ocu.attachmentType='.mp4' then 1 END) 'TotalVideo', COUNT(case when ocu.attachmentType='.pdf' then 1 END) 'TotalPdf', COUNT(case when ocu.attachmentTyp`e='.pptx' then 1 END) 'TotalPpt'  FROM section_ldp as otm JOIN online_contentupload_tbl as ocu ON(otm.LDPId =ocu.LDPId) WHERE ocu.LDPId='" + LDPId + "' and ocu.Status='Active'", "Student");            
            DataTable dt1 = ExecuteMe.Select("Select COUNT(case when AttachmentType='.mp4' then 1 END) 'TotalVideo', COUNT(case when AttachmentType='.pdf' then 1 END) 'TotalPdf', COUNT(case when AttachmentType='.pptx' then 1 END) 'TotalPpt'  from online_contentupload_tbl where ReferenceNo LIKE '%" + subjectCode + "%' and SUBSTRING_INDEX(SUBSTRING_INDEX(ReferenceNo,'#',-4),'#', 1)='" + module + "' and LDPId ='" + LDPId + "' and Status='Active' and MCampusCode='"+ System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'", "Student");

            if (dt1.Rows.Count > 0)
            {
                summary.TotalVideo = dt1.Rows[0]["TotalVideo"].ToString();
                summary.TotalPdf = dt1.Rows[0]["TotalPdf"].ToString();
                summary.TotalPpt = dt1.Rows[0]["TotalPpt"].ToString();
            }
            string query = "Select ROUND(SUM(pauseTime) * 100.0 / SUM(total_video_time), 2) 'video' , COUNT(case when pdfProgress != '0' and type='pdf' then 1 END) 'pdfAttempted',COUNT(case when pauseTime != '0' and type='.mp4' then 1 END) 'watchedTime', ROUND(SUM(pdfProgress) * 100.0 / SUM(total_pdf_page), 2) 'pdf', COUNT(case when pptProgress != '0' and type='pptx' then 1 END) 'pptx' FROM online_note_progress where subjectCode  ='" + subjectCode + "' and attachmentID is not NULL and University_roll_no='" + System.Web.HttpContext.Current.Session["Student_RNO"].ToString() + "'";
            DataTable dt = ExecuteMe.Select("Select ROUND(SUM(pauseTime) * 100.0 / SUM(total_video_time), 2) 'video' , COUNT(case when pdfProgress != '0' and type='pdf' then 1 END) 'pdfAttempted',COUNT(case when pauseTime != '0' and type='.mp4' then 1 END) 'watchedTime', ROUND(SUM(pdfProgress) * 100.0 / SUM(total_pdf_page), 2) 'pdf', COUNT(case when pptProgress != '0' and type='pptx' then 1 END) 'pptx' FROM online_note_progress where subjectCode  ='" + subjectCode + "' and attachmentID is not NULL and LDPId = '" + LDPId + "' and University_roll_no='" + System.Web.HttpContext.Current.Session["Student_RNO"].ToString() + "'", "Student");
            if (dt.Rows.Count > 0)
            {
                summary.video = string.IsNullOrWhiteSpace(dt.Rows[0]["video"].ToString()) ? "0" : dt.Rows[0]["video"].ToString();
                summary.watchedTime = string.IsNullOrWhiteSpace(dt.Rows[0]["watchedTime"].ToString()) ? "0" : dt.Rows[0]["watchedTime"].ToString();
                summary.pdfAttempted = string.IsNullOrWhiteSpace(dt.Rows[0]["pdfAttempted"].ToString()) ? "0" : dt.Rows[0]["pdfAttempted"].ToString();
                summary.pdf = string.IsNullOrWhiteSpace(dt.Rows[0]["pdf"].ToString()) ? "0" : dt.Rows[0]["pdf"].ToString();
                summary.pptx = string.IsNullOrWhiteSpace(dt.Rows[0]["pptx"].ToString()) ? "0" : dt.Rows[0]["pptx"].ToString();
                if (summary.TotalPpt == "0")
                {
                    summary.ovpercentage = Convert.ToDouble(Convert.ToDouble(summary.video) + Convert.ToDouble(summary.pdf) + 0) / 3;
                }
                else
                {
                    summary.ovpercentage = (Convert.ToDouble(summary.video) + Convert.ToDouble(summary.pdf) + Convert.ToDouble(Convert.ToDouble(summary.pptx) * 100) / Convert.ToInt32(summary.TotalPpt)) / 3;
                }
            }
            return summary;
        }


        [WebMethod]
        public ActionResult getQuizDetails(string SubjectCode)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string query = "SELECT QuizNo,TestName,DATE_FORMAT(ExamDate,'%d.%m.%Y') as ExamDate,TimeFrom,Duration,TotalMarks,Score, DATE_FORMAT(LoginOn,'%d.%m.%Y') as LoginOn From question_bank.student_test_master WHERE Student_ID='" + GetStudentId() + "' and Subject_Code='" + SubjectCode + "'";
            DataTable dt = ExecuteMe.Select(query, "Salary");
            List<object> list = new List<object>();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new
                {
                    QuizNo = dt.Rows[i]["QuizNo"].ToString(),
                    TestName = dt.Rows[i]["TestName"].ToString(),
                    ExamDate = dt.Rows[i]["ExamDate"].ToString(),
                    TimeFrom = dt.Rows[i]["TimeFrom"].ToString(),
                    Duration = dt.Rows[i]["Duration"].ToString(),
                    TotalMarks = dt.Rows[i]["TotalMarks"].ToString(),
                    Score = dt.Rows[i]["Score"].ToString(),
                    LoginOn = dt.Rows[i]["LoginOn"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [WebMethod]
        public ActionResult getQuizDetailsSubjective(string batchId)
        {
            if (Session["Student_Name"] == null)
            {
                return Json(new { Message = "Sorry!! Session Expired... Login and Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            string StudentId = GetStudentId();

            if (StudentId.IsNullOrWhiteSpace())
            {
                return Json(new { Message = "Sorry!! Session Expired... Login and Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            List<SubjectiveQuiz> SubjectiveQuizes = new List<SubjectiveQuiz>();

            string q = "SELECT A.QuizNo,A.TestName,DATE_FORMAT(A.ExamDateFrom,'%d.%m.%Y') AS 'ExamDateFrom',DATE_FORMAT(A.TimeFrom,'%r') AS 'TimeFrom',DATE_FORMAT(A.ExamDateTo,'%d.%m.%Y') AS 'ExamDateTo',DATE_FORMAT(A.TimeTo,'%r') AS 'TimeTo',IF(A.`Status` ='Finished','Finished',IF(CONCAT(A.ExamDateFrom, ' ',A.TimeFrom)>NOW(),'Upcoming',IF(CONCAT(A.ExamDateTo, ' ',A.TimeTo)< NOW(),'Expired',IF(CONCAT(A.ExamDateFrom, ' ',A.TimeFrom)<=NOW() AND CONCAT(A.ExamDateTo, ' ',A.TimeTo) >=NOW(),'Active',A.`Status`) ))) AS 'Status', COUNT(C.Id) AS 'Topics',A.Total AS 'TotalQuestions',A.LastQuesId,A.`Status` AS 'QuizStatus', A.ExamType,A.DurationType,A.TotalMarks,A.Score,DATE_FORMAT(A.LoginOn,'%d.%m.%Y %r') AS 'LoginOn' FROM `ai_student_test_master` A,ai_test_master B,ai_questions_topic_summary C  WHERE A.QuizNo=B.QuizNo AND A.BatchId=B.BatchID AND B.PaperSetReferenceNo=C.ReferenceNo  AND A.Student_ID='" + StudentId + "' AND A.BatchId='" + batchId + "'  AND B.`Status`='Approved'  GROUP BY A.QuizNo ORDER BY A.ExamDateFrom DESC,A.TimeFrom DESC;";

            DataTable dt = ExecuteMe.Select(q, "Attendance");

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    SubjectiveQuizes.Add(new SubjectiveQuiz(dr));
                }
            }

            List<SubjectiveQuiz> activeQuizes = SubjectiveQuizes.Where(item => item.Status == "Active").ToList();
            List<SubjectiveQuiz> upcomingQuizes = SubjectiveQuizes.Where(item => item.Status == "Upcoming").ToList();
            List<SubjectiveQuiz> otherQuizes = SubjectiveQuizes.Where(item => item.Status != "Upcoming" && item.Status != "Active").ToList();

            List<SubjectiveQuiz> NewQuizList = activeQuizes.Concat(upcomingQuizes).Concat(otherQuizes).ToList();
            return Json(new { Message = "Success", Status = "Success", SubjectiveQuizes = NewQuizList }, JsonRequestBehavior.AllowGet);
        }



        [WebMethod]
        public ActionResult GetQuestionForQuiz(string QuizNo, string QuestionNo, string IsLoginAttempt)
        {
            if (Session["Student_Name"] == null)
            {
                return Json(new { Message = "Sorry!! Session Expired... Login and Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            string StudentId = GetStudentId();

            if (StudentId.IsNullOrWhiteSpace())
            {
                return Json(new { Message = "Sorry!! Session Expired... Login and Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            if (string.IsNullOrWhiteSpace(QuizNo) || string.IsNullOrWhiteSpace(QuestionNo))
            {
                return Json(new { Message = "Sorry!! Invalid Request... Please Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }

            List<SubjectiveQuiz> SubjectiveQuizes = new List<SubjectiveQuiz>();

            string q = "SELECT A.Total from ai_test_master A,ai_student_test_master B,ai_test_questions C WHERE A.QuizNo=B.QuizNo AND B.QuizNo=C.QuizNo AND A.`Status`='Approved' AND CONCAT(B.ExamDateFrom,' ' , B.TimeFrom)<=NOW() AND CONCAT(B.ExamDateTo, ' ',B.TimeTo)>=NOW() AND A.QuizNo='" + QuizNo + "' AND B.Student_ID='" + StudentId + "' AND C.QuestionNo='" + QuestionNo + "';";

            DataTable dt = ExecuteMe.Select(q, "Attendance");

            if (dt.Rows.Count <= 0 || string.IsNullOrWhiteSpace(dt.Rows[0][0]?.ToString()))
            {
                return Json(new { Message = "Sorry!! Invalid Quiz Details Found Or Try Again......", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            string TotalQuestions = dt.Rows[0][0]?.ToString();

            q = "SELECT A.Result_Log_ID,A.QuestionNo,A.SelectedAnswer,B.Question,B.TotalOption FROM ai_student_test_question A,ai_test_questions B WHERE A.QuizNo=B.QuizNo AND A.QuestionNo=B.QuestionNo AND A.QuizNo='" + QuizNo + "' AND A.Student_ID='" + StudentId + "' AND A.QuestionNo='" + QuestionNo + "' ORDER BY A.RandomQuesNo";

            dt.Clear();
            dt = ExecuteMe.Select(q, "Attendance");

            if (dt.Rows.Count <= 0)
            {
                return Json(new { Message = "Sorry!! Invalid Question Details Found ......", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            if (IsLoginAttempt == "Y")
            {
                MyConnections.DeleteInsertUpdate("UPDATE `ai_student_test_master` SET LoginOn=IF(LoginOn IS NULL,NOW(),LoginOn),LastPing=NOW(),LoginTimes=IF(LoginTimes IS NULL,NOW(),CONCAT(LoginTimes,'#',NOW())),LoginAttempt=LoginAttempt+1,LastLoginFrom='" + Request.UserHostAddress + "',LoginFrom=IF(LoginFrom IS NULL,'" + Request.UserHostAddress + "',CONCAT(LoginFrom,'#','" + Request.UserHostAddress + "')) where QuizNo='" + QuizNo + "' AND Student_ID='" + StudentId + "';", "Attendance");
            }

            QuizQuestion quizQuestion = new QuizQuestion(dt.Rows[0], QuizNo, TotalQuestions);
            if (quizQuestion.SelectedAnswer == "0")
            {
                quizQuestion.SelectedAnswer = "";
            }

            List<QuizOptionsList> AttemptStatus = Export.GetQuizQuestionsAttemptedStatus(QuizNo);

            return Json(new { Message = "Success", Status = "Success", Question = quizQuestion, AttemptStatus = AttemptStatus }, JsonRequestBehavior.AllowGet);
        }



        [WebMethod]
        public ActionResult SaveAndGetNextQuestion(QuizQuestion Ques, string status)
        {
            if (Session["Student_Name"] == null)
            {
                return Json(new { Message = "Sorry!! Session Expired... Login and Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            string StudentId = GetStudentId();

            if (StudentId.IsNullOrWhiteSpace())
            {
                return Json(new { Message = "Sorry!! Session Expired... Login and Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            string q = "";

            if (status == "Time Up")
            {
                q = "UPDATE ai_student_test_question SET Correct=IF(SelectedAnswer=CorrectAnswer,1,0),Incorrect=IF(SelectedAnswer!=CorrectAnswer,1,0), Score=IF(SelectedAnswer=CorrectAnswer,BaseMark,0) WHERE QuizNo='" + Ques.QuizNo + "' AND Student_ID='" + StudentId + "';";

                MyConnections.DeleteInsertUpdate(q, "Attendance");

                q = "UPDATE `ai_student_test_master` A,ai_student_test_question B ,(SELECT A.QuizNo,A.Student_ID, SUM(IF(B.Blank=0 AND B.Correct=1,1,0)) 'Correct',SUM(IF(B.Blank=0 AND B.Incorrect=1,1,0)) 'InCorrect', SUM(IF(B.Blank=1,1,0))'Blank',SUM(B.Score)'Score' FROM `ai_student_test_master` A,ai_student_test_question B WHERE A.QuizNo=B.QuizNo AND A.Student_ID=B.Student_ID AND A.QuizNo='" + Ques.QuizNo + "' AND A.Student_ID='" + StudentId + "' GROUP BY A.QuizNo) C SET A.Correct=C.Correct,A.Incorrect=C.InCorrect,A.Blank=C.Blank,A.Score=C.Score,A.ResultAlloted=1,B.ResultCalculated=1,A.`Status`='Finished',A.LogOut=NOW(),A.LogoutType='Quiz Finished Time Up' WHERE A.QuizNo=B.QuizNo AND B.QuizNo=C.QuizNo AND A.Student_ID=B.Student_ID AND B.Student_ID=C.Student_ID AND A.QuizNo='" + Ques.QuizNo + "' AND A.Student_ID='" + StudentId + "'";

                MyConnections.DeleteInsertUpdate(q, "Attendance");

                return Json(new { Message = "You have run out of time, Quiz submitted successfully", Status = "Success", Finished = "Yes" }, JsonRequestBehavior.AllowGet);
            }
            q = "UPDATE ai_student_test_question SET SelectedAnswer='" + Ques.SelectedAnswer + "',AnsweredOn=NOW(),AnsweredFrom='" + Request.UserHostAddress + "',Blank=0,Visited=1 WHERE  QuizNo='" + Ques.QuizNo + "' AND Student_ID='" + StudentId + "' AND QuestionNo='" + Ques.QuestionNo + "' AND Result_Log_ID='" + Ques.Result_Log_ID + "';";
            MyConnections.DeleteInsertUpdate(q, "Attendance");

            q = "UPDATE `ai_student_test_master` SET LastQuesId='" + Ques.QuestionNo + "' WHERE Student_ID='" + StudentId + "' AND QuizNo='" + Ques.QuizNo + "';";

            MyConnections.DeleteInsertUpdate(q, "Attendance");

            if (Ques.QuestionNo == Ques.TotalQuestions)
            {
                q = "UPDATE ai_student_test_question SET Correct=IF(SelectedAnswer=CorrectAnswer,1,0),Incorrect=IF(SelectedAnswer!=CorrectAnswer,1,0), Score=IF(SelectedAnswer=CorrectAnswer,BaseMark,0) WHERE QuizNo='" + Ques.QuizNo + "' AND Student_ID='" + StudentId + "';";

                MyConnections.DeleteInsertUpdate(q, "Attendance");

                q = "UPDATE `ai_student_test_master` A,ai_student_test_question B ,(SELECT A.QuizNo,A.Student_ID, SUM(IF(B.Blank=0 AND B.Correct=1,1,0)) 'Correct',SUM(IF(B.Blank=0 AND B.Incorrect=1,1,0)) 'InCorrect', SUM(IF(B.Blank=1,1,0))'Blank',SUM(B.Score)'Score' FROM `ai_student_test_master` A,ai_student_test_question B WHERE A.QuizNo=B.QuizNo AND A.Student_ID=B.Student_ID AND A.QuizNo='" + Ques.QuizNo + "' AND A.Student_ID='" + StudentId + "' GROUP BY A.QuizNo) C SET A.Correct=C.Correct,A.Incorrect=C.InCorrect,A.Blank=C.Blank,A.Score=C.Score,A.ResultAlloted=1,B.ResultCalculated=1,A.`Status`='Finished',A.LogOut=NOW(),A.LogoutType='Quiz Finished By Student' WHERE A.QuizNo=B.QuizNo AND B.QuizNo=C.QuizNo AND A.Student_ID=B.Student_ID AND B.Student_ID=C.Student_ID AND A.QuizNo='" + Ques.QuizNo + "' AND A.Student_ID='" + StudentId + "'";

                MyConnections.DeleteInsertUpdate(q, "Attendance");

                return Json(new { Message = "Congatulations... Quiz Submitted Successfully...", Status = "Success", Finished = "Yes" }, JsonRequestBehavior.AllowGet);
            }



            return Json(new { Message = "Success", Status = "Success" }, JsonRequestBehavior.AllowGet);
        }


        [WebMethod]
        public ActionResult GetQuestionForQuizSubmitted(string QuizNo, string QuestionNo, string IsLoginAttempt)
        {
            if (Session["Student_Name"] == null)
            {
                return Json(new { Message = "Sorry!! Session Expired... Login and Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            string StudentId = GetStudentId();

            if (StudentId.IsNullOrWhiteSpace())
            {
                return Json(new { Message = "Sorry!! Session Expired... Login and Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
            if (string.IsNullOrWhiteSpace(QuizNo))
            {
                return Json(new { Message = "Sorry!! Invalid Request... Please Try Again...", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }

            //string q = "SELECT A.Total,DATE_FORMAT(B.ExamDateTo,'%d.%m.%Y') 'ExamDateTo' from ai_test_master A,ai_student_test_master B,ai_test_questions C WHERE A.QuizNo=B.QuizNo AND B.QuizNo=C.QuizNo AND A.`Status`='Approved' AND  CONCAT(B.ExamDateTo, ' ',B.TimeTo)<NOW() AND A.QuizNo='" + QuizNo + "' AND B.Student_ID='" + StudentId + "' ";
            //DataTable dt = ExecuteMe.Select(q, "Attendance");
            //if(dt.Rows.Count<=0)
            //{
            //    return Json(new { Message = "Sorry!! Quiz Preview Option Enabled After " + dt.Rows[0]["ExamDateTo"].ToString(), Status = "Error" }, JsonRequestBehavior.AllowGet);
            //}
            //dt.Clear();
            string q = "SELECT A.Result_Log_ID,A.QuestionNo,A.SelectedAnswer,B.Question,B.TotalOption,IF(A.Correct=1,'Correct',IF(A.Incorrect=1,'Incorrect','Not Attempt')) 'Status',Score,CorrectAnswer,SelectedAnswer FROM ai_student_test_question A,ai_test_questions B WHERE A.QuizNo=B.QuizNo AND A.QuestionNo=B.QuestionNo AND A.QuizNo='" + QuizNo + "' AND A.Student_ID='" + StudentId + "'  ORDER BY A.RandomQuesNo";

            DataTable dt = ExecuteMe.Select(q, "Attendance");

            List<QuizQuestionAttempt> quizQuestionAttempt = new List<QuizQuestionAttempt>();
            if (dt.Rows.Count > 0)
            {
                quizQuestionAttempt = dt.AsEnumerable().Select(row => new QuizQuestionAttempt
                {
                    QuestionNo = row["QuestionNo"].ToString(),
                    Question = row["Question"].ToString(),
                    TotalOption = row["TotalOption"].ToString(),
                    CorrectOption = "",
                    SelectedOption = row["SelectedAnswer"].ToString(),
                    Score = row["Score"].ToString(),
                    Status = row["Status"].ToString()
                }).ToList();
            }
            if (dt.Rows.Count <= 0)
            {
                return Json(new { Message = "Sorry!! Invalid Question Details Found ......", Status = "Error" }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Message = "Success", Status = "Success", Question = quizQuestionAttempt }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region plagariam check code
        public class plagClass
        {
            public string assignmentID { get; set; }
            public string subCode { get; set; }
            public string Message { get; set; }
        }
        [HttpPost]

        public async Task<ActionResult> CheckPlagiarism(plagClass noP)
        {
            string msg = "";
            try
            {

                // Extract text from the uploaded PDF
                string uploadedText = Regex.Replace(noP.Message, "<.*?>", string.Empty);

                // Define stopwords
                string[] stopwords = new string[] { "i", "me", "my", "myself", "we", "our", "ours", "ourselves", "you", "your", "yours", "yourself", "yourselves", "he", "him", "his", "himself", "she", "her", "hers", "herself", "it", "its", "itself", "they", "them", "their", "theirs", "themselves", "what", "which", "who", "whom", "this", "that", "these", "those", "am", "is", "are", "was", "were", "be", "been", "being", "have", "has", "had", "having", "do", "does", "did", "doing", "a", "an", "the", "and", "but", "if", "or", "because", "as", "until", "while", "of", "at", "by", "for", "with", "about", "against", "between", "into", "through", "during", "before", "after", "above", "below", "to", "from", "up", "down", "in", "out", "on", "off", "over", "under", "again", "further", "then", "once", "here", "there", "when", "where", "why", "how", "all", "any", "both", "each", "few", "more", "most", "other", "some", "such", "no", "nor", "not", "only", "own", "same", "so", "than", "too", "very", "s", "t", "can", "will", "just", "don", "should", "now" };

                // Clean the uploaded text
                string cleanedUploadedText = RemoveStopwords(uploadedText, stopwords);

                // Get the list of all stored PDF filenames excluding the uploaded one
                string getStoredTextQuery = "SELECT A.Message, A.Student_ID, B.ResponseCheckMode, B.AllowPlagiarism FROM assignment_library_student A , subject_forum_summary B where A.AssignmentID = B.ReferenceNo and A.AssignmentID = '" + noP.assignmentID + "' and B.SubjectCode='" + noP.subCode + "'";
                DataTable storedFilesDt = ExecuteMe.Select(getStoredTextQuery, "Student");

                if (storedFilesDt.Rows.Count == 0)
                {
                    return Json(new { Status = "Success", msg = 0 });
                }
                string allowPlagiarismString = storedFilesDt.Rows[0]["AllowPlagiarism"].ToString();
                int allowPlagiarism = Int32.Parse(allowPlagiarismString);


                List<double> similarityPercentages = new List<double>();
                foreach (DataRow row in storedFilesDt.Rows)
                {
                    // Extract text from the stored PDF
                    string storedText = Regex.Replace(row["Message"].ToString(), "<.*?>", string.Empty);
                    string studentId = row["Student_ID"].ToString();
                    string responseCheckMode = row["ResponseCheckMode"].ToString();

                    // Clean the stored text
                    string cleanedStoredText = RemoveStopwords(storedText, stopwords);

                    // Calculate plagiarism percentage
                    double similarityPercentage = Math.Round(CalculateCosineSimilarity(cleanedUploadedText, cleanedStoredText), 2) * 100;
                    similarityPercentage = Math.Round(similarityPercentage, 0); // Round to the nearest whole number

                    if (allowPlagiarism != 0 && similarityPercentage > allowPlagiarism)
                    {
                        return Json(new { Status = "Plagiarism", msg = similarityPercentage });
                    }
                    similarityPercentages.Add(similarityPercentage);

                }
                if (allowPlagiarism == 0)
                {
                    return Json(new { Status = "Success", msg = Convert.ToDouble(similarityPercentages.Average()) });
                }
                if (similarityPercentages.Any()) // Check if the list is not empty
                {
                    double averageSimilarityPercentage = similarityPercentages.Average();
                    averageSimilarityPercentage = Math.Round(averageSimilarityPercentage, 0); // Round to the nearest whole number
                    return Json(new { Status = "Success", msg = Convert.ToDouble(similarityPercentages.Average()) });
                }
                else
                {
                    return Json(new { Status = "NoData", msg = "No similarity percentages calculated." });
                }
            }
            catch (Exception ex)
            {
                msg = "Sorry! Error During Solution Uploaded.. Please Retry After Some Time...";
                return Json(new { Status = "Error", msg = msg });
            }
        }




        private async Task<string> ExtractTextFromPdf(string filePath)
        {
            StringBuilder textBuilder = new StringBuilder();

            using (PdfReader reader = new PdfReader(filePath))
            {
                for (int i = 1; i <= reader.NumberOfPages; i++)
                {
                    string pageText = PdfTextExtractor.GetTextFromPage(reader, i);
                    textBuilder.AppendLine(pageText);
                }
            }

            return textBuilder.ToString();
        }

        public static string RemoveStopwords(string text, string[] stopwords)
        {
            var words = text.Split(new[] { ' ', '.', ',', ';', ':', '-', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var filteredWords = words.Where(word => !stopwords.Contains(word.ToLower())).ToArray();
            return string.Join(" ", filteredWords);
        }


        public static double CalculateCosineSimilarity(string text1, string text2)
        {
            var vector1 = GetWordFrequencyVector(text1);
            var vector2 = GetWordFrequencyVector(text2);

            var intersection = vector1.Keys.Intersect(vector2.Keys).ToList();
            double dotProduct = intersection.Sum(word => vector1[word] * vector2[word]);
            double magnitude1 = Math.Sqrt(vector1.Values.Sum(value => Math.Pow(value, 2)));
            double magnitude2 = Math.Sqrt(vector2.Values.Sum(value => Math.Pow(value, 2)));

            return dotProduct / (magnitude1 * magnitude2);
        }

        public static Dictionary<string, int> GetWordFrequencyVector(string text)
        {
            var words = text.ToLower().Split(new[] { ' ', '.', ',', ';', ':', '-', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var frequencyVector = new Dictionary<string, int>();

            foreach (var word in words)
            {
                if (frequencyVector.ContainsKey(word))
                    frequencyVector[word]++;
                else
                    frequencyVector[word] = 1;
            }

            return frequencyVector;
        }

        [HttpPost]
        public async Task<ActionResult> CheckPlagiarismAssignment()
        {
            string msg = "";
            string tempFilePath = "";
            string tempFileName = "";
            try
            {
                // Get the uploaded file
                HttpPostedFileBase uploadedFile = Request.Files[0];
                if (uploadedFile == null || uploadedFile.ContentLength == 0)
                {
                    return Json(new { Status = "Error", msg = "No file uploaded." });
                }

                // Get the additional parameter
                string AssignmentID = Request.Form["AssignmentID"];
                string SubCode = Request.Form["SubCode"];

                // Save the uploaded file to a temporary location

                string ParentUrltemp = Export.GetParentOfRoot();
                tempFilePath = ParentUrltemp + ("/Students/Temp/") + "/";
                if (System.IO.Directory.Exists(tempFilePath) == false)
                {
                    System.IO.Directory.CreateDirectory(tempFilePath);
                }
                uploadedFile.SaveAs(tempFilePath + System.IO.Path.GetFileName(uploadedFile.FileName));
                tempFileName = tempFilePath + System.IO.Path.GetFileName(uploadedFile.FileName);

                // Extract text from the uploaded PDF
                string uploadedText = await ExtractTextFromPdf(tempFileName);

                if (uploadedText == null || uploadedText == "\r\n")
                {
                    return Json(new { Status = "images", msg = 0 });
                }

                // Define stopwords
                string[] stopwords = new string[] { "i", "me", "my", "myself", "we", "our", "ours", "ourselves", "you", "your", "yours", "yourself", "yourselves", "he", "him", "his", "himself", "she", "her", "hers", "herself", "it", "its", "itself", "they", "them", "their", "theirs", "themselves", "what", "which", "who", "whom", "this", "that", "these", "those", "am", "is", "are", "was", "were", "be", "been", "being", "have", "has", "had", "having", "do", "does", "did", "doing", "a", "an", "the", "and", "but", "if", "or", "because", "as", "until", "while", "of", "at", "by", "for", "with", "about", "against", "between", "into", "through", "during", "before", "after", "above", "below", "to", "from", "up", "down", "in", "out", "on", "off", "over", "under", "again", "further", "then", "once", "here", "there", "when", "where", "why", "how", "all", "any", "both", "each", "few", "more", "most", "other", "some", "such", "no", "nor", "not", "only", "own", "same", "so", "than", "too", "very", "s", "t", "can", "will", "just", "don", "should", "now" };

                // Clean the uploaded text
                string cleanedUploadedText = RemoveStopwords(uploadedText, stopwords);

                // Get the list of all stored PDF filenames excluding the uploaded one
                //string getStoredTextQuery = $"SELECT A.EID, A.Student_ID, B.ResponseCheckMode, B.AllowPlagiarism FROM assignment_library_student A JOIN subject_forum_summary B ON A.AssignmentID = B.ReferenceNo WHERE A.AssignmentID = '{AssignmentID}'";
                string getStoredTextQuery = "SELECT A.EID, A.Student_ID, B.ResponseCheckMode, B.AllowPlagiarism FROM assignment_library_student A,subject_forum_summary B where A.AssignmentID = B.ReferenceNo and A.AssignmentID = '" + AssignmentID + "' and B.SubjectCode='" + SubCode + "'";
                DataTable storedFilesDt = ExecuteMe.Select(getStoredTextQuery, "Student");

                if (storedFilesDt.Rows.Count == 0)
                {
                    return Json(new { Status = "Success", msg = 0, message = "No store File" });
                }

                int allowPlagiarism = 0;
                string allowPlagiarismString = storedFilesDt.Rows[0]["AllowPlagiarism"].ToString();

                if (allowPlagiarismString.IsNullOrWhiteSpace())
                {
                    allowPlagiarism = 0;
                }
                else
                {
                    allowPlagiarism = Convert.ToInt32(allowPlagiarismString);
                }
                List<double> similarityPercentages = new List<double>();
                foreach (DataRow row in storedFilesDt.Rows)
                {
                    // Extract text from the stored PDF
                    string studentId = row["Student_ID"].ToString();
                    string responseCheckMode = row["ResponseCheckMode"].ToString();

                    string ParentUrl = Export.GetParentOfRoot() + ("/Students/Assignments/Solution/") + row["EID"].ToString() + ".pdf";
                    string storedText = "cleanText";
                    if (!string.IsNullOrEmpty(ParentUrl) && System.IO.File.Exists(ParentUrl))
                    {
                        storedText = await ExtractTextFromPdf(ParentUrl);
                    }

                    // Clean the stored text
                    string cleanedStoredText = RemoveStopwords(storedText, stopwords);

                    // Calculate plagiarism percentage
                    double similarityPercentage = Math.Round(CalculateCosineSimilarity(cleanedUploadedText, cleanedStoredText), 2) * 100;

                    if (allowPlagiarism != 0 && similarityPercentage > allowPlagiarism)
                    {
                        return Json(new { Status = "Plagiarism", msg = similarityPercentage, message = "Plag barrer applied" });
                    }
                    if (Double.IsNaN(similarityPercentage))
                    {
                        similarityPercentage = 0;
                    }
                    similarityPercentages.Add(similarityPercentage);
                }
                if (allowPlagiarism == 0)
                {
                    return Json(new { Status = "Success", msg = Convert.ToDouble(similarityPercentages.Average()), message = "Plag Not allowed" });
                }
                if (similarityPercentages.Any())
                {
                    return Json(new { Status = "Success", msg = Convert.ToDouble(similarityPercentages.Average()), message = "Plag allowed and Found" });
                }
                else
                {
                    return Json(new { Status = "NoData", msg = "No similarity percentages calculated." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = "Error", msg = "Sorry! Error During Solution Uploaded..Please Retry After Some Time..." });
            }
            finally
            {
                // Delete the uploaded file from the temporary location
                if (!string.IsNullOrEmpty(tempFilePath) && System.IO.File.Exists(tempFileName))
                {
                    System.IO.File.Delete(tempFileName);
                }
            }
        }


        #endregion


        [WebMethod]
        public ActionResult policyDetails()
        {
            try
            {
                string query = "SELECT A.Parent_Id, A.Node_Name, A.Child_Id, B.Caption,B.Description,B.File_Name,B.Updated_On FROM policy_student_hierarchy A LEFT JOIN policy_student_details B ON A.Parent_Id = B.PolicyHirarchyId";

                DataTable policyData = new DataTable();
                List<Dictionary<string, string>> dataList = new List<Dictionary<string, string>>();

                policyData = ExecuteMe.Select(query, "Salary");

                foreach (DataRow row in policyData.Rows)
                {
                    Dictionary<string, string> rowDict = new Dictionary<string, string>
                    {
                        { "Parent_Id", row["Child_Id"] != DBNull.Value ? row["Child_Id"].ToString() : string.Empty },
                        { "Node_Name", row["Node_Name"] != DBNull.Value ? row["Node_Name"].ToString() : string.Empty },
                        { "Child_Id", row["Parent_Id"] != DBNull.Value ? row["Parent_Id"].ToString() : string.Empty },
                        { "Caption", row["Caption"] != DBNull.Value ? row["Caption"].ToString() : string.Empty },
                        { "Description", row["Description"] != DBNull.Value ? row["Description"].ToString() : string.Empty },
                        {"File_Name", row["File_Name"] != DBNull.Value ? row["File_Name"].ToString() : string.Empty  },
                        {"Updated_On", row["Updated_On"] != DBNull.Value ? row["Updated_On"].ToString() : string.Empty  }

                    };
                    dataList.Add(rowDict);
                }

                return Json(new { Success = true, DataList = dataList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #region Aadhar number validate
        public ActionResult AadharValidate()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {

                return View();
            }
        }

        [HttpPost]
        public ActionResult GetAadharAuthBasic()
        {
            if (Session["Student_RNo"] == null)
            {
                return Redirect("/Main/Index");
            }
            List<AadharValidateBasic> aadharValidateBasics = new List<AadharValidateBasic>();

            DataTable dataTable = ExecuteMe.Select("SELECT * FROM gla_student_management.aadhar_authentication WHERE StudentID='" + Session["Student_ID"] + "' AND IsValidate='Y'", "Student");
            if (dataTable.Rows.Count > 0)
            {
                return Json(new { Status = "Success", Message = "Aadhar Number Already Validated", list = aadharValidateBasics, isValiadte = "Y" });
            }

            DataTable dt = ExecuteMe.Select("SELECT B.Student_ID,B.Student_FName,IF(MRollNo='---',B.Mode_GLAU_Rgno,MRollNo) 'RollNo',DATE_FORMAT(B.DOB,'%Y-%m-%d') 'DOB',DATE_FORMAT(B.DOB,'%d-%m-%Y') 'DOBSHOW',IF(B.Gender='MALE','M','F') 'Gender',C.UUIDNo FROM gla_student_management.student_semester A,gla_student_management.student_master B,gla_student_management.student_admission_extra_details C WHERE A.Student_ID=B.Student_ID AND B.Student_ID=C.Student_ID AND B.Student_ID='" + Session["Student_ID"] + "'", "Student");
            if (dt.Rows.Count > 0)
            {
                aadharValidateBasics.Add(new AadharValidateBasic
                {
                    StudentId = Export.Base64Encode(dt.Rows[0]["Student_ID"].ToString()),
                    Name = Export.Base64Encode(dt.Rows[0]["Student_FName"].ToString()),
                    RollNo = Export.Base64Encode(dt.Rows[0]["RollNo"].ToString()),
                    DOB = Export.Base64Encode(dt.Rows[0]["DOB"].ToString()),
                    DOBSHOW = Export.Base64Encode(dt.Rows[0]["DOBSHOW"].ToString()),
                    Gender = Export.Base64Encode(dt.Rows[0]["Gender"].ToString()),
                    AadharNo = Export.Base64Encode(dt.Rows[0]["UUIDNo"].ToString())
                });

                return Json(new { Status = "Success", Message = "Success", list = aadharValidateBasics, isValiadte = "N" });
            }
            else
            {
                return Json(new { Status = "Error", Message = "Sorry!! Invalid Request... Please Try Again..." });
            }
        }

        //[HttpPost]
        //public async Task<ActionResult> ValidateAadharNumber(AadharValidateBasic aadhar)
        //{
        //    if (Session["Student_RNo"] == null)
        //    {
        //        return Redirect("/Main/Index");
        //    }
        //    string isAuthenticate = "N";
        //    string Message = "";

        //    try
        //    {
        //        string AadharNo = Export.Base64Decode(aadhar.AadharNo);
        //        string StudentId = Export.Base64Decode(aadhar.StudentId);
        //        string RollNo = Export.Base64Decode(aadhar.RollNo);
        //        string DOB = Export.Base64Decode(aadhar.DOB);
        //        string Gender = Export.Base64Decode(aadhar.Gender);
        //        string Name = Export.Base64Decode(aadhar.Name);

        //        if (Validator.ValidateAadharNo(AadharNo) == false)
        //        {
        //            return Json(new { Status = "Error", Message = Export.Base64Encode("Sorry! Mention Valid Aadhar No"), ExceptioMsg = "" });
        //        }
        //        if (Validator.ValidateStuid(StudentId) == false)
        //        {
        //            return Json(new { Status = "Error", Message = Export.Base64Encode("Sorry! Invalid Student Id"), ExceptioMsg = "" });
        //        }
        //        if (Validator.ValidateRoll(RollNo) == false)
        //        {
        //            return Json(new { Status = "Error", Message = Export.Base64Encode("Sorry! Invalid University Roll Number"), ExceptioMsg = "" });
        //        }

        //        DataTable dtCheck = ExecuteMe.Select("SELECT * FROM gla_student_management.student_semester WHERE Student_ID='" + StudentId + "'", "Student");
        //        if (dtCheck.Rows.Count == 0)
        //        {
        //            return Json(new { Status = "Error", Message = Export.Base64Encode("Sorry! Invalid Student Details"), ExceptioMsg = "" });
        //        }

        //        dtCheck.Clear();

        //        dtCheck = ExecuteMe.Select("SELECT * FROM `aadhar_authentication` WHERE StudentID='" + StudentId + "' AND IsValidate='Y'", "Student");
        //        if (dtCheck.Rows.Count == 0)
        //        {
        //            string response = GenerateAadharOTP(AadharNo, "LQMPS-HHZKQ-NPNRU-SKQNP", Name, StudentId, RollNo, DOB, Gender);
        //            string jsonObject = JsonConvert.SerializeObject(response);


        //            ExecuteMe.DeleteInsertUpdate("INSERT into aadhar_authentication(StudentID,UniversityRollNo,ValidatedOn,Response) VALUES('" + StudentId + "','" + RollNo + "',now(),'" + jsonObject.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "')", "Student");

        //            DataTable dt = ExecuteMe.Select("SELECT Response,Id FROM gla_student_management.aadhar_authentication WHERE StudentID='" + StudentId + "' ORDER BY Id DESC LIMIT 1", "Student");
        //            if (dt.Rows.Count > 0)
        //            {

        //                dynamic parsedJso = JsonConvert.DeserializeObject(dt.Rows[0]["Response"].ToString());

        //                JObject parsedJson = JObject.Parse(parsedJso);

        //                string retValue = parsedJson["ret"]?.ToString();
        //                string code = parsedJson["code"]?.ToString();
        //                string txn = parsedJson["txn"]?.ToString();
        //                string ts = parsedJson["ts"]?.ToString();
        //                string err = parsedJson["err"]?.ToString();
        //                string errdesc = parsedJson["errdesc"]?.ToString();
        //                string rrn = parsedJson["rrn"]?.ToString();
        //                string REF = parsedJson["ref"]?.ToString();
        //                string responseXML = parsedJson["responseXML"]?.ToString();
        //                if (errdesc == null) errdesc = "";
        //                if (retValue.ToUpper() == "Y") isAuthenticate = "Y";

        //                ExecuteMe.DeleteInsertUpdate("update aadhar_authentication set RetValue='" + retValue + "',`Code`='" + code + "',Txn='" + txn + "',Ts='" + ts + "',Err='" + err + "',ErrDesc='" + errdesc.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Rrn='" + rrn + "',RefNo='" + REF + "',ResponseXML='" + responseXML.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',IsValidate='" + isAuthenticate + "' where Id='" + dt.Rows[0]["Id"].ToString() + "'", "Student");

        //                Message = retValue.ToUpper() == "Y" ? "Aadhar Number Succesfully Authenticated" : "Aadhar Number Not Authenticated,Please Verify Submiited Details With Your Aadhar Card";
        //            }
        //            return Json(new { Status = (isAuthenticate == "Y" ? "Success" : "Error"), Message = Export.Base64Encode(Message), response = isAuthenticate, ExceptioMsg = "" });
        //        }
        //        else
        //        {
        //            return Json(new { Status = "Error", Message = Export.Base64Encode("Sorry! Aadhar Already Validate"), ExceptioMsg = "" });
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { Status = "Error", Message = Export.Base64Encode("Some Error Occured During Aadhar Authentication, Please Try After Some Time"), ExceptioMsg = Export.Base64Encode(ex.ToString()) });
        //    }

        //}
        //protected string GenerateAadharOTP(string aadhaarno, string LicKey, string name, string sid, string rollno, string dob, string gender)
        //{

        //    try
        //    {
        //        Authentication objauth = new Authentication();
        //        AUAKUAResponse resp = new AUAKUAResponse();
        //        AUAKUAParameters parms = new AUAKUAParameters();
        //        // objauth.SystemEnvironment =Environment.Production;
        //        objauth.SystemEnvironment = Shreetron.Aadhaar.AUAKUA.Environment.PreProduction;
        //        parms.LAT = "17.494568";//STATIS
        //        parms.LONG = "78.392056";//STATIS
        //        parms.DEVMACID = "11:22:33:44:55";//STATIS
        //        parms.DEVID = "F0178BF2AA61380FBFF0";//STATIS
        //        parms.CONSENT = "Y";
        //        parms.SHRC = "Y";
        //        parms.VER = "2.5";
        //        parms.SERTYPE = "07";
        //        parms.ENV = "2";
        //        parms.AADHAARID = aadhaarno;
        //        parms.SLK = LicKey;
        //        parms.RRN = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        //        parms.ISPA = false;
        //        parms.ISPFA = false;
        //        parms.PAMS = false;
        //        parms.ISPI = true;
        //        //parms.PAHOUSE = "12-695";
        //        parms.PIGENDER = gender;
        //        parms.NAME = name;
        //        parms.PIDOB = dob;
        //        parms.REF = rollno;
        //        parms.UDC = sid;
        //        //parms.PIMS = "P";
        //        //parms.PIMV = "20";
        //        //parms.PIGENDER = "F";

        //        resp = objauth.DoDemoAUTH(parms);

        //        return resp.Response;
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }

        //}

        #endregion
        public static string GetStudentId()
        {
            string studentID = "0";
            if (System.Web.HttpContext.Current.Session["AddType"].ToString() == "New")
            {
                studentID = System.Web.HttpContext.Current.Session["New_Student_ID"].ToString();
            }
            else
            {
                studentID = System.Web.HttpContext.Current.Session["Student_ID"].ToString();
            }
            return studentID;
        }
        public static string GetEmpDetails(string empID)
        {
            string empName = "";
            DataTable dt = MyConnections.Select("SELECT Employee_Name from employee_master WHERE Employee_ID='" + empID + "'", "Attendance");
            if (dt.Rows.Count > 0)
            {
                empName = dt.Rows[0][0].ToString();
            }
            return empName;
        }

        [HttpPost]
        public ActionResult LoadClassQuizDetails(string batchCode, string subCode)
        {
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            try
            {
                List<object> list = new List<object>();
                string query = "SELECT * FROM `subject_master_syllabus` where Type = 'Class Notes' AND SectionId = SUBSTRING_INDEX('" + batchCode + "','#',3) and `Status`='Active';";
                DataTable dt = MyConnections.Select(query, "Attendance");
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        list.Add(new
                        {
                            type = dr["AttachmentType"].ToString(),
                            description = dr["Description"].ToString(),
                            sectionId = dr["SectionId"].ToString(),
                            uploadedOn = Convert.ToDateTime(dr["SubOn"]).ToString("dd-MM-yyyy"),
                            id = dr["Id"].ToString(),
                            videoUrl = dr["VideoUrl"].ToString(),
                            status = dr["Status"].ToString(),
                            enc_id = dr["Enc_Id"].ToString(),
                            SubjectHierarchyId = dr["SubjectHierarchyId"].ToString(),
                            SubBy = GetEmpDetails(dr["SubBy"].ToString())
                        });
                    }
                }

                return Json(new { Status = "Success", list = list }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = "Error", Message = ex.Message });
            }
        }

        #region Student details update
        public ActionResult StudentUpdateDetails()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetBasicDetails()
        {

            string RollNo1 = "";
            StuDetails stuDetails = new StuDetails();
            stuDetails.AlreadyUpdate = 0;
            stuDetails.UpdateEngStu = string.Empty;
            stuDetails.UpdateHindiStu = string.Empty;
            stuDetails.UpdateEngFather = string.Empty;
            stuDetails.UpdateHindiFather = string.Empty;
            stuDetails.UpdateEngMother = string.Empty;
            stuDetails.UpdateHindiMother = string.Empty;
            stuDetails.UpdateUid = string.Empty;
            stuDetails.Status = string.Empty;
            //string Query = "SELECT A.Student_FName 'StudentName',A.Father_Name 'FatherName',A.Mother_Name 'MotherName',C.`Name` 'HindiName',C.Father_Name 'FatherHindi',C.Mother_Name 'MotherHindi',D.UpdateFatherEngName,D.UpdateFatherHindiName,D.UpdateMotherEngName,D.UpdateMotherHindiName,D.UpdateStuEngName,D.UpdateStuHindName,D.UpdateUid,EStudent_ID FROM gla_student_management.student_master A , updatestudentinfo D,gla_student_management.student_semester B LEFT JOIN glauexam.`student_master_hindi` C ON B.MRollNo=C.University_Roll_No  WHERE A.Student_ID=B.Student_ID AND B.MRollNo=D.RollNo AND B.MRollNo='" + Session["RollNo"].ToString() + "';";
            string Query = "SELECT A.Student_FName 'StudentName',A.Father_Name 'FatherName',A.Mother_Name 'MotherName',C.`Name` 'HindiName',C.Father_Name 'FatherHindi',C.Mother_Name 'MotherHindi',D.UpdateFatherEngName,D.UpdateFatherHindiName,D.UpdateMotherEngName,D.UpdateMotherHindiName,D.UpdateStuEngName,D.UpdateStuHindName,D.UpdateUid,EStudent_ID,E.UUIDNo FROM gla_student_management.student_master A INNER JOIN gla_student_management.student_semester B ON A.Student_ID=B.Student_ID LEFT JOIN gla_student_management.student_admission_extra_details E ON A.Student_ID=E.Student_ID  LEFT JOIN glauexam.`student_master_hindi` C ON B.MRollNo=C.University_Roll_No LEFT JOIN updatestudentinfo D ON B.MRollNo=D.RollNo WHERE B.MRollNo='" + Session["RollNo"].ToString() + "';";
            string CheckForUpdate = "SELECT UpdateFatherEngName,UpdateFatherHindiName,UpdateMotherEngName,UpdateMotherHindiName,UpdateStuEngName,UpdateStuHindName,UpdateUid,Status FROM updatestudentinfo WHERE RollNo='" + Session["RollNo"].ToString() + "' AND `Status`!='Rejected' ORDER BY SubmittedOn DESC LIMIT 1";
            DataTable dt = MyConnections.Select(CheckForUpdate, "Attendance");
            DataTable d = MyConnections.Select(Query);
            if (d.Rows.Count > 0)
            {
                stuDetails.Rollno = Session["RollNo"].ToString();
                stuDetails.EName = d.Rows[0]["StudentName"].ToString();
                stuDetails.EFName = d.Rows[0]["FatherName"].ToString();
                stuDetails.EMName = d.Rows[0]["MotherName"].ToString();
                stuDetails.HName = d.Rows[0]["HindiName"].ToString();
                stuDetails.HFName = d.Rows[0]["FatherHindi"].ToString();
                stuDetails.HMName = d.Rows[0]["MotherHindi"].ToString();
                stuDetails.Uid = d.Rows[0]["UUIDNo"].ToString();
                stuDetails.ImageUrl = $"https://glauniversity.in:8111/{d.Rows[0]["EStudent_ID"].ToString()}.jpg";
                if (dt.Rows.Count > 0)
                {
                    stuDetails.UpdateEngStu = dt.Rows[0]["UpdateStuEngName"].ToString();
                    stuDetails.UpdateHindiStu = dt.Rows[0]["UpdateStuHindName"].ToString();
                    stuDetails.UpdateEngFather = dt.Rows[0]["UpdateFatherEngName"].ToString();
                    stuDetails.UpdateHindiFather = dt.Rows[0]["UpdateFatherHindiName"].ToString();
                    stuDetails.UpdateEngMother = dt.Rows[0]["UpdateMotherEngName"].ToString();
                    stuDetails.UpdateHindiMother = dt.Rows[0]["UpdateMotherHindiName"].ToString();
                    stuDetails.UpdateUid = dt.Rows[0]["UpdateUid"].ToString();
                    stuDetails.Status = dt.Rows[0]["Status"].ToString();

                }
                stuDetails.AlreadyUpdate = dt.Rows.Count > 0 ? 1 : 0;
                return Json(stuDetails, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(stuDetails, JsonRequestBehavior.AllowGet);
            }


        }

        [HttpPost]
        public JsonResult SubmitStudent(UpdateStudentInfo updateStudentInfo)
        {
            string q = "select * FROM updatestudentinfo WHERE RollNo='" + Session["RollNo"] + "' AND `Status`='Pending';";
            DataTable d = MyConnections.Select(q, "Attendance");
            if (d.Rows.Count > 0)
            {
                return Json(new { Status = "Success", Message = "Sorry! Your Request Already Send, Waiting For Approval Authority" }, JsonRequestBehavior.AllowGet);
            }

            if (string.IsNullOrEmpty(updateStudentInfo.UpdateStuEngName)) updateStudentInfo.UpdateStuEngName = string.Empty;
            if (string.IsNullOrEmpty(updateStudentInfo.UpdateStuHindName)) updateStudentInfo.UpdateStuHindName = string.Empty;
            if (string.IsNullOrEmpty(updateStudentInfo.UpdateMotherEngName)) updateStudentInfo.UpdateMotherEngName = string.Empty;
            if (string.IsNullOrEmpty(updateStudentInfo.UpdateMotherHindiName)) updateStudentInfo.UpdateMotherHindiName = string.Empty;
            if (string.IsNullOrEmpty(updateStudentInfo.UpdateFatherEngName)) updateStudentInfo.UpdateFatherEngName = string.Empty;
            if (string.IsNullOrEmpty(updateStudentInfo.UpdateFatherHindiName)) updateStudentInfo.UpdateFatherHindiName = string.Empty;
            if (string.IsNullOrEmpty(updateStudentInfo.UpdateUid)) updateStudentInfo.UpdateUid = string.Empty;

            string appAuth = "GLA108236";
            DataTable dtOnline = ExecuteMe.Select("SELECT Text 'EmpCode',SubText 'EmpName' FROM `othervalues` WHERE Type='Student Basic Details Approval Authority';", "Student");
            if (dtOnline.Rows.Count > 0)
            {
                appAuth = dtOnline.Rows[0]["EmpCode"].ToString();
            }
            string s = "INSERT INTO updatestudentinfo (RollNo,StuEngName,StuHindiName,MotherEngName,MotherHindiName,FatherEngName,FatherHindiName,Uid,UpdateStuEngName,UpdateStuHindName,UpdateMotherEngName,UpdateMotherHindiName,UpdateFatherEngName,UpdateFatherHindiName,UpdateUid,SubmittedBy,SubmittedFrom,SubmittedOn,ApprovalAuthority) \r\nVALUES ('" + Session["RollNo"].ToString() + "','" + updateStudentInfo.StuEngName + "','" + updateStudentInfo.StuHindiName + "','" + updateStudentInfo.MotherEngName + "','" + updateStudentInfo.MotherHindiName + "','" + updateStudentInfo.FatherEngName + "','" + updateStudentInfo.FatherHindiName + "','" + updateStudentInfo.Uid + "','" + updateStudentInfo.UpdateStuEngName.Trim() + "','" + updateStudentInfo.UpdateStuHindName.Trim() + "','" + updateStudentInfo.UpdateMotherEngName.Trim() + "','" + updateStudentInfo.UpdateMotherHindiName.Trim() + "','" + updateStudentInfo.UpdateFatherEngName.Trim() + "','" + updateStudentInfo.UpdateFatherHindiName.Trim() + "','" + updateStudentInfo.UpdateUid + "','" + Session["RollNo"].ToString() + "','" + HttpContext.Request.UserHostAddress.ToString() + "',NOW(),'" + appAuth + "')";
            MyConnections.DeleteInsertUpdate(s, "Attendance");
            return Json(new { Status = "Success", Message = "Record Successfiully Updated", RollNo = Session["RollNo"].ToString() }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SendOtp(Stude stud)
        {
            string s = "SELECT * FROM gla_student_management.student_master A,gla_student_management.student_semester B WHERE A.Student_ID=B.Student_ID AND B.MRollNo='" + stud.RollNo + "' AND (Sub_Category='" + stud.Email + "' or Email='" + stud.Email + "') AND Corr_Mob_Student='" + stud.mobileNo + "'";

            DataTable d = ExecuteMe.Select(s, Connection.Attendance.ToString());
            if (d.Rows.Count == 0)
            {
                return Json(new { Status = "Error", Message = "Sorry! Invalid Details Found" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var otp = new Random().Next(100000, 999999).ToString();
                string msg = $"Your OTP-{otp} for Details Updation is valid for next 2 minutes. -GLA University";
                var result = Export.messagesenders(stud.mobileNo, msg, "GLAUNY");
                if (result.Contains("Success"))
                {
                    string str = "INSERT INTO OTPVerification (Activity,UserId,ContactNo,OTPValue,DoneOn,DoneFrom,SendStatus) VALUES('Student Details Update','" + stud.RollNo + "','" + stud.mobileNo + "','" + otp + "',NOW(),'" + HttpContext.Request.UserHostAddress.ToString() + "','Success')";
                    MyConnections.DeleteInsertUpdate(str, "Attendance");
                    Session["RollNo"] = stud.RollNo;
                    Session["MobileNo"] = stud.mobileNo;
                    return Json(new { Status = "Success", Message = "OTP Successfully Send On ******" + stud.mobileNo.Substring(stud.mobileNo.Length - 4) + " Mobile No." }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Status = "Error", Message = "Sorry! Error During OTP Sending" }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpPost]
        public JsonResult OtpVerification(string OTP)
        {
            string s = "SELECT OTPValue FROM OTPVerification WHERE UserId='" + Session["RollNo"].ToString() + "' AND ContactNo='" + Session["MobileNo"].ToString() + "' AND Activity='Student Details Update' AND VerifyStatus='Pending' and OTPValue='" + OTP + "';";
            DataTable dt = MyConnections.Select(s, "Attendance");
            if (dt.Rows.Count > 0)
            {
                s = "UPDATE OTPVerification SET VerifyStatus='Success', LastVerifyOn=Now(),LastVerifyFrom='" + HttpContext.Request.UserHostAddress.ToString() + "' WHERE UserId='" + Session["RollNo"].ToString() + "' AND ContactNo='" + Session["MobileNo"].ToString() + "' AND Activity='Student Details Update' AND VerifyStatus='Pending';";
                MyConnections.DeleteInsertUpdate(s, "Attendance");
                return Json(new { Status = "Success", Message = "Success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { Status = "Error", Message = "Sorry! Invalid Otp " }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region DiscussionForum

        [WebMethod]
        public JsonResult SubmitPost(string postContent, string postDescription)
        {
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                Response.Redirect("/Main/Index");
            }
            try
            {
                string query = "INSERT INTO posts (SubjectCode,AddedOn,AddedBy,AddedFrom,LikesCount,PostText,Description) VALUES ('" + Session["MasterSubCode"].ToString() + "',NOW(),'" + Session["MasterEmpCode"].ToString() + "','" + Request.UserHostAddress.ToString() + "',0,'" + postContent + "','" + postDescription + "');";
                MyConnections.DeleteInsertUpdate(query, "Attendance");
                return Json(new { Status = "Success" });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        [WebMethod]
        public JsonResult GetPosts()
        {
            if (string.IsNullOrEmpty(System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString()))
            {
                if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
                {
                    Response.Redirect("/Main/Index");
                }
            }
            try
            {
                List<object> lst = new List<object>();
                List<object> replies = new List<object>();
                string query = "";
                if (Session["MasterEmpCode"] != null && Session["MasterEmpCode"].ToString() != "")
                {
                    query = "SELECT Id,SubjectCode,LikesCount,PostText,Description,AddedOn,AddedBy,Status,Tags,DATE_FORMAT(StartDate,'%d-%m-%Y') 'StartDate',DATE_FORMAT(EndDate,'%d-%m-%Y') 'EndDate' from posts where SubjectCode = '" + Session["MasterSubCode"].ToString() + "' AND Status ='Active' AND  CURDATE() BETWEEN DATE(StartDate) AND DATE(EndDate)  ORDER BY AddedOn DESC";
                }
                else
                {
                    query = "SELECT Id,SubjectCode,LikesCount,PostText,Description,AddedOn,AddedBy,Status,Tags,DATE_FORMAT(StartDate,'%d-%m-%Y') 'StartDate',DATE_FORMAT(EndDate,'%d-%m-%Y') 'EndDate' from posts where SubjectCode = '" + Session["MasterSubCode"].ToString() + "' AND Status ='Active' AND  CURDATE() BETWEEN DATE(StartDate) AND DATE(EndDate)  ORDER BY AddedOn DESC";
                }

                DataTable dt = MyConnections.Select(query, "Attendance");

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        lst.Add(new
                        {
                            id = Convert.ToInt32(dr["Id"]),
                            subjectCode = dr["SubjectCode"].ToString(),
                            likesCount = Convert.ToInt32(dr["LikesCount"]),
                            postText = dr["PostText"].ToString(),
                            replies = getRepliesPost(dr["Id"].ToString()),
                            addedOn = dr["AddedOn"].ToString(),
                            showReplyBtn = false,
                            Status = dr["Status"].ToString(),
                            addedByEmpCode = getEmp(dr["AddedBy"].ToString()),
                            showHideBtn = Session["MasterEmpCode"] != null ? true : false,
                            description = dr["Description"].ToString(),
                            tags = dr["Tags"].ToString().Split(','),
                            startDate = dr["StartDate"].ToString(),
                            endDate = dr["EndDate"].ToString(),
                        });
                    }
                }
                return Json(new { Status = "Success", lst, subjectDetail = getSubjectDetails(), postTags = getTags() });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        [WebMethod]
        public JsonResult GetPostSpecificId(string postId)
        {
            if (string.IsNullOrEmpty(System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString()))
            {
                if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
                {
                    Response.Redirect("/Main/Index");
                }
            }
            try
            {
                List<object> lst = new List<object>();
                List<object> replies = new List<object>();
                string query = "";
                if (Session["MasterEmpCode"] != null && Session["MasterEmpCode"].ToString() != "")
                {
                    query = "SELECT Id,SubjectCode,LikesCount,PostText,Description,AddedOn,AddedBy,Status,Tags,DATE_FORMAT(StartDate,'%d-%m-%Y') 'StartDate',DATE_FORMAT(EndDate,'%d-%m-%Y') 'EndDate' from posts where Status = 'Active' AND SubjectCode = '" + Session["MasterSubCode"].ToString() + "' AND Id = " + postId + " AND CURDATE() BETWEEN DATE(StartDate) AND DATE(EndDate) ORDER BY AddedOn DESC";
                }
                else
                {
                    query = "SELECT Id,SubjectCode,LikesCount,PostText,Description,AddedOn,AddedBy,Status,Tags,DATE_FORMAT(StartDate,'%d-%m-%Y') 'StartDate',DATE_FORMAT(EndDate,'%d-%m-%Y') 'EndDate' from posts where Status = 'Active' AND SubjectCode = '" + Session["MasterSubCode"].ToString() + "' AND Id = " + postId + " AND CURDATE() BETWEEN DATE(StartDate) AND DATE(EndDate) ORDER BY AddedOn DESC";
                }

                DataTable dt = MyConnections.Select(query, "Attendance");

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        lst.Add(new
                        {
                            id = Convert.ToInt32(dr["Id"]),
                            subjectCode = dr["SubjectCode"].ToString(),
                            likesCount = Convert.ToInt32(dr["LikesCount"]),
                            postText = dr["PostText"].ToString(),
                            replies = getRepliesPost(dr["Id"].ToString()),
                            addedOn = dr["AddedOn"].ToString(),
                            showReplyBtn = false,
                            Status = dr["Status"].ToString(),
                            addedByEmpCode = getEmp(dr["AddedBy"].ToString()),
                            showHideBtn = Session["MasterEmpCode"] != null ? true : false,
                            description = dr["Description"].ToString(),
                            tags = dr["Tags"].ToString().Split(','),
                            startDate = dr["StartDate"].ToString(),
                            endDate = dr["EndDate"].ToString(),
                        });
                    }
                }
                return Json(new { Status = "Success", lst });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        public static List<string> getTags()
        {
            string query = "SELECT DISTINCT Tags from posts where Status = 'Active' AND Tags IS NOT NULL AND Tags != '' AND SubjectCode = '" + System.Web.HttpContext.Current.Session["MasterSubCode"].ToString() + "' AND  CURDATE() BETWEEN DATE(StartDate) AND DATE(EndDate)";
            DataTable dt = MyConnections.Select(query, "Attendance");

            List<string> tags = new List<string>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr["Tags"].ToString().Split(',').Length > 1)
                    {
                        for (int i = 0; i < dr["Tags"].ToString().Split(',').Length; i++)
                        {
                            tags.Add(dr["Tags"].ToString().Split(',')[i]);
                        }
                    }
                    else
                    {
                        tags.Add(dr["Tags"].ToString());
                    }
                }
            }
            return new HashSet<string>(tags.Select(t => t.Trim())).ToList();
        }

        public static string getEmp(string empCode)
        {
            string queryEmp = "SELECT first_name,employee_code from salary_management.emp_master where Status = 'Active' and employee_code = '" + empCode + "'";
            DataTable dtEmp = MyConnections.Select(queryEmp, "Attendance");
            if (dtEmp.Rows.Count > 0)
            {
                return dtEmp.Rows[0][1].ToString() + "#" + dtEmp.Rows[0][0].ToString();
            }
            return "0#Faculty";
        }

        public static List<object> getRepliesPost(string postId)
        {
            List<object> lst = new List<object>();
            string getRepliesQuery = "SELECT Id,ReplyText,RepliedOn,RepliedBy,ReplyParentId,ReplyUserType from replies where MappedPostId = " + postId + " ORDER BY RepliedOn DESC";
            DataTable dtReplies = MyConnections.Select(getRepliesQuery, "Attendance");

            if (dtReplies.Rows.Count > 0)
            {
                foreach (DataRow dr in dtReplies.Rows)
                {
                    lst.Add(new
                    {
                        replyText = dr["ReplyText"].ToString(),
                        repliedOn = dr["RepliedOn"].ToString(),
                        repliedBy = getReplyPerson(dr["RepliedBy"].ToString(), dr["ReplyUserType"].ToString()),
                        id = dr["Id"].ToString(),
                        parentReplyId = dr["ReplyParentId"].ToString(),
                        replyUserType = dr["ReplyUserType"].ToString(),
                    });
                }
            }
            return lst;
        }

        public static string getReplyPerson(string repliedBy, string replyUserType)
        {
            if (replyUserType == "Student")
            {
                string getStuId = "SELECT Student_ID,EStudent_ID FROM student_semester where MRollNo = '" + repliedBy + "'";
                DataTable dtStuId = MyConnections.Select(getStuId, "Attendance");
                if (dtStuId.Rows.Count > 0)
                {
                    string getStu = "SELECT Student_FName,Student_ID from student_master where Student_ID = '" + dtStuId.Rows[0][0].ToString() + "'";
                    DataTable dt = MyConnections.Select(getStu, "Attendance");
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0][1] + "#" + dt.Rows[0][0] + "#" + dtStuId.Rows[0][1].ToString();
                    }
                    else
                    {
                        return "0#Student#0";
                    }
                }
                else
                {
                    return "0#Student#0";
                }
            }
            else
            {
                string query = "SELECT employee_code,first_name from salary_management.emp_master where employee_code = '" + repliedBy + "' and Status = 'Active'";
                DataTable dt = MyConnections.Select(query, "Attendance");
                //return dt.Rows[0][0] + "#" + dt.Rows[0][1];

                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0][0] + "#" + dt.Rows[0][1];
                }
                else
                {
                    return "Faculty#Faculty";
                }
            }
        }

        public string getSubjectDetails()
        {
            string query = "SELECT Subject_Name,Type,Subject_Code from subject_master where Subject_Code = '" + Session["MasterSubCode"].ToString() + "'";
            DataTable dt = MyConnections.Select(query, "Attendance");

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString() + "#" + dt.Rows[0][1].ToString() + "#" + dt.Rows[0][2].ToString();
            }
            else
            {
                return "Subject#Theory#0";
            }
        }

        [WebMethod]
        public JsonResult Like(string postId)
        {
            if (string.IsNullOrEmpty(System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString()))
            {
                if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
                {
                    Response.Redirect("/Main/Index");
                }
                //return Json(new { Status = "Success" });
            }
            try
            {
                string query = "UPDATE posts SET LikesCount = LikesCount + 1 where Id = " + postId + " AND Status = 'Active'";

                MyConnections.DeleteInsertUpdate(query, "Attendance");

                return Json(new { Status = "Success" });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        [WebMethod]
        public JsonResult ToggleVisibility(string postId)
        {
            if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
            {
                Response.Redirect("/Main/Index");
            }
            try
            {
                string query = "UPDATE posts SET Status = 'De-Active' where Id = " + postId + "";

                MyConnections.DeleteInsertUpdate(query, "Attendance");

                return Json(new { Status = "Success" });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        [WebMethod]
        public JsonResult ToggleVisibilityNew(string postId)
        {
            if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
            {
                Response.Redirect("/Main/Index");
            }
            try
            {
                string query = "UPDATE posts SET Status = 'Active' where Id = " + postId + "";

                MyConnections.DeleteInsertUpdate(query, "Attendance");

                return Json(new { Status = "Success" });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        [WebMethod]
        public JsonResult DisLike(string postId)
        {
            if (string.IsNullOrEmpty(System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString()))
            {
                if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
                {
                    Response.Redirect("/Main/Index");
                }
            }
            try
            {
                string query = "UPDATE posts SET LikesCount = LikesCount - 1 where Id = " + postId + " AND Status = 'Active'";

                MyConnections.DeleteInsertUpdate(query, "Attendance");

                return Json(new { Status = "Success" });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        [WebMethod]
        public JsonResult doReply(string postId, string replyContent)
        {
            if (string.IsNullOrEmpty(System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString()))
            {
                if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
                {
                    Response.Redirect("/Main/Index");
                }
            }

            try
            {
                if (string.IsNullOrEmpty(System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString()))
                {
                    string query = "INSERT INTO replies (ReplyText,RepliedOn,RepliedFrom,RepliedBy,MappedPostId,ReplyUserType) VALUES ('" + replyContent.Replace("'","`") + "',NOW(),'" + Request.UserHostAddress + "','" + System.Web.HttpContext.Current.Session["Student_RNO"].ToString() + "'," + postId + ",'Student')";

                    MyConnections.DeleteInsertUpdate(query, "Attendance");
                }
                else
                {
                    string query = "INSERT INTO replies (ReplyText,RepliedOn,RepliedFrom,RepliedBy,MappedPostId,ReplyUserType) VALUES ('" + replyContent.Replace("'","`") + "',NOW(),'" + Request.UserHostAddress + "','" + System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString() + "'," + postId + ",'Faculty')";

                    MyConnections.DeleteInsertUpdate(query, "Attendance");
                }

                return Json(new { Status = "Success", Message = "Success" });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        [WebMethod]
        public JsonResult doReplyNested(string postId, string parentReplyId, string replyContent)
        {
            if (string.IsNullOrEmpty(System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString()))
            {
                if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
                {
                    Response.Redirect("/Main/Index");
                }
            }

            try
            {
                if (string.IsNullOrEmpty(System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString()))
                {
                    string query = "INSERT INTO replies (ReplyText,ReplyParentId,RepliedOn,RepliedBy,RepliedFrom,MappedPostId,ReplyUserType) VALUES ('" + replyContent.Replace("'", "`") + "'," + parentReplyId + ",NOW(),'" + System.Web.HttpContext.Current.Session["Student_RNO"].ToString() + "','" + Request.UserHostAddress + "'," + postId + ",'Student')";
                    MyConnections.DeleteInsertUpdate(query, "Attendance");
                }
                else
                {
                    string query = "INSERT INTO replies (ReplyText,ReplyParentId,RepliedOn,RepliedBy,RepliedFrom,MappedPostId,ReplyUserType) VALUES ('" + replyContent.Replace("'", "`") + "'," + parentReplyId + ",NOW(),'" + System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString() + "','" + Request.UserHostAddress + "'," + postId + ",'Faculty')";
                    MyConnections.DeleteInsertUpdate(query, "Attendance");
                }

                return Json(new { Status = "Success", Message = "Success" });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        [WebMethod]
        public JsonResult filterThreads()
        {
            if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
            {
                Response.Redirect("/Main/Index");
            }
            try
            {
                List<object> lst = new List<object>();

                //SELECT Id, SubjectCode, LikesCount, PostText, Description, AddedOn, AddedBy, Status, Tags, DATE_FORMAT(StartDate, '%d-%m-%Y') 'StartDate',DATE_FORMAT(EndDate, '%d-%m-%Y') 'EndDate' from posts where Status = 'Active' AND SubjectCode = '" + Session["MasterSubCode"].ToString() + "' AND CURDATE() BETWEEN DATE(StartDate) AND DATE(EndDate)  ORDER BY AddedOn DESC
                string query = "SELECT DISTINCT A.Id, A.SubjectCode, A.LikesCount, A.PostText, A.Description, A.AddedOn, A.AddedBy, A.Status, A.Tags,DATE_FORMAT(A.StartDate, '%d-%m-%Y') 'StartDate',DATE_FORMAT(A.EndDate, '%d-%m-%Y') 'EndDate' FROM posts A LEFT JOIN replies B ON A.Id = B.MappedPostId where A.Status = 'Active' AND A.SubjectCode = '" + Session["MasterSubCode"].ToString() + "' AND B.RepliedBy = '" + Session["Student_RNO"].ToString() + "' AND CURDATE() BETWEEN DATE(StartDate) AND DATE(EndDate) ORDER BY A.AddedOn DESC";
                DataTable dt = MyConnections.Select(query, "Attendance");

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        lst.Add(new
                        {
                            id = Convert.ToInt32(dr["Id"]),
                            subjectCode = dr["SubjectCode"].ToString(),
                            likesCount = Convert.ToInt32(dr["LikesCount"]),
                            postText = dr["PostText"].ToString(),
                            replies = getRepliesPost(dr["Id"].ToString()),
                            addedOn = dr["AddedOn"].ToString(),
                            showReplyBtn = false,
                            Status = dr["Status"].ToString(),
                            addedByEmpCode = getEmp(dr["AddedBy"].ToString()),
                            showHideBtn = Session["MasterEmpCode"] != null ? true : false,
                            description = dr["Description"].ToString(),
                            tags = dr["Tags"].ToString().Split(','),
                            startDate = dr["StartDate"].ToString(),
                            endDate = dr["EndDate"].ToString()
                        });
                    }
                }
                return Json(new { Status = "Success", lst });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }

        public ActionResult DiscussionForum()
        {

            string empCode = "", subCode = "", code = "";

            if (Request.QueryString["empCode"] != null)
            {
                empCode = Export.DecryptDiscussForum(HttpUtility.HtmlDecode(Request.QueryString["empCode"].ToString()));
                //empCode = HttpUtility.HtmlDecode(Request.QueryString["empCode"].ToString());
            }

            if (Request.QueryString["subCode"] != null)
            {
                subCode = Export.DecryptDiscussForum(HttpUtility.HtmlDecode(Request.QueryString["subCode"].ToString()));
                //subCode = HttpUtility.HtmlDecode(Request.QueryString["subCode"].ToString());
            }

            if (Request.QueryString["code"] != null)
            {
                code = Export.DecryptDiscussForum(HttpUtility.HtmlDecode(Request.QueryString["code"].ToString()));
                //code = HttpUtility.HtmlDecode(Request.QueryString["code"].ToString());
            }

            Session["MasterSubCode"] = subCode;
            Session["MasterEmpCode"] = empCode;
            Session["MasterStuCode"] = code;

            if (string.IsNullOrEmpty(System.Web.HttpContext.Current.Session["MasterEmpCode"].ToString()))
            {
                if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
                {
                    Response.Redirect("/Main/Index");
                }
            }
            return View();
        }

        public JsonResult GetPostsOffline(string Pindex, string subType, string subCode, string category)
        {

            if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
            {
                Response.Redirect("/Main/Index");
            }
            try
            {
                Session["MasterSubCode"] = subCode;
                Session["MasterStuCode"] = Session["Student_RNO"].ToString();
                List<object> lst = new List<object>();
                List<object> replies = new List<object>();
                string query = "";
                if (Session["MasterEmpCode"] != null && Session["MasterEmpCode"].ToString() != "")
                {
                    query = "SELECT Id,SubjectCode,LikesCount,PostText,Description,AddedOn,AddedBy,Status,Tags,DATE_FORMAT(StartDate,'%d-%m-%Y') 'StartDate',DATE_FORMAT(EndDate,'%d-%m-%Y') 'EndDate' from posts where SubjectCode = '" + Session["MasterSubCode"].ToString() + "' AND Status ='Active' AND  CURDATE() BETWEEN DATE(StartDate) AND DATE(EndDate)  ORDER BY AddedOn DESC";
                }
                else
                {
                    query = "SELECT Id,SubjectCode,LikesCount,PostText,Description,AddedOn,AddedBy,Status,Tags,DATE_FORMAT(StartDate,'%d-%m-%Y') 'StartDate',DATE_FORMAT(EndDate,'%d-%m-%Y') 'EndDate' from posts where Status = 'Active' AND SubjectCode = '" + Session["MasterSubCode"].ToString() + "' AND Status ='Active' AND  CURDATE() BETWEEN DATE(StartDate) AND DATE(EndDate)  ORDER BY AddedOn DESC";
                }

                DataTable dt = MyConnections.Select(query, "Attendance");

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        lst.Add(new
                        {
                            id = Convert.ToInt32(dr["Id"]),
                            subjectCode = dr["SubjectCode"].ToString(),
                            likesCount = Convert.ToInt32(dr["LikesCount"]),
                            postText = dr["PostText"].ToString(),
                            replies = getRepliesPost(dr["Id"].ToString()),
                            addedOn = dr["AddedOn"].ToString(),
                            showReplyBtn = false,
                            Status = dr["Status"].ToString(),
                            addedByEmpCode = getEmp(dr["AddedBy"].ToString()),
                            showHideBtn = Session["MasterEmpCode"] != null ? true : false,
                            description = dr["Description"].ToString(),
                            tags = dr["Tags"].ToString().Split(','),
                            startDate = dr["StartDate"].ToString(),
                            endDate = dr["EndDate"].ToString(),
                        });
                    }
                }
                return Json(new { Status = "Success", lst, subjectDetail = getSubjectDetails(), postTags = getTags() });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }
        #endregion
    }
}


