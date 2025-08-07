using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.ModelParam;
using StudentPortal.Models;
using System.IO;

namespace StudentPortalMaterial.Controllers
{
    public class LeaveRequestController : Controller
    {
        public ActionResult DateTimePicker()
        {
            return View();
        }
        public ActionResult Testing()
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
        // GET: LeaveRequest
        public ActionResult Index()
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

        
        public ActionResult ResponsiveTable()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CheckRestriction()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            Restriction rr = new Restriction();
            if (Session["Student_ID"] == null)
            {
                rr.Message = "ok:/Main/Index";
            }
            if (Export.BarrierStatus("LeaveApply") == false)
            {
                TempData["valid"] = "Red";
                rr.Message = "Sorry !! Leave Request Yet Not Open";
                rr.Color = "Red";
            }
            else
            {
                rr = load_details();
            }
            List<Restriction> list = new List<Restriction>();
            list.Add(rr);
            return Json(list,JsonRequestBehavior.AllowGet);
        }
        protected Restriction load_details()
        {
            Restriction rr = new Restriction();
            if (Export.EnableLeaveService(Session["Student_RNO"].ToString()) == false)
            {
                TempData["valid"] = "Red";
                rr.Message = "Sorry !! Leave Request Yet Not Open";
                rr.Color = "Red";
                return rr;
            }

            try
            {

            //BookPanel.Visible = false;
            TempData["valid"] = "Red";
            rr.Message = "In-Active";
            rr.Color="Red";

                bool proceedpanel = false;

                TempData["myruleno"] = Export.MyRuleNo(Session["Student_ID"].ToString());

                DataTable dt11 =ExecuteMe.Select("select * from student_master A,student_semester B, course C where A.Student_ID = '" + Session["Student_ID"].ToString() + "' And A.Student_ID=B.Student_ID And B.Course_Code=C.Code", "Student");
                if (dt11.Rows.Count > 0)
                {
                    TempData["Semester"] = dt11.Rows[0]["Semester"].ToString();
                    //ccode.Text = dt11.Rows[0]["Code"].ToString();
                    //Label3.Text = dt11.Rows[0]["Student_FName"].ToString();
                    //Label4.Text = dt11.Rows[0]["Father_Name"].ToString();

                    //mysec1.Text = dt11.Rows[0]["Tag"].ToString();

                    //if (dt11.Rows[0]["Gender"].ToString().ToUpper() == "FEMALE")
                    //{
                    //    Gender.Text = "Female";
                    //}
                    //else
                    //{
                    //    Gender.Text = "Male";
                    //}

                    //if (dt11.Rows[0]["Status"].ToString() == "Y")
                    //{
                    //    StudentStatus.Text = "Regular";
                    //    StudentStatus.ForeColor = System.Drawing.Color.Green;

                    //    sectionstatus.Text = "Proceed";


                    //}
                    //else
                    //{
                    if (dt11.Rows[0]["Status"].ToString() == "N")
                    {
                        TempData["valid"] = "Red";
                        rr.Color = "Red";
                        rr.Message = "Sorry! Not In Section...Can't Proceed";
                        return rr;
                    }
                    if (dt11.Rows[0]["Status"].ToString() == "I")
                    {
                        TempData["valid"] = "Red";
                        rr.Color = "Red";
                        rr.Message = "Sorry! You Can't Apply For Leave";
                        return rr;
                    }
                    if (dt11.Rows[0]["Status"].ToString() == "LT")
                    {
                        TempData["valid"] = "Red";
                        rr.Color = "Red";
                        rr.Message = "Sorry! You Can't Apply For Leave";
                        return rr;
                    }
                
               // }
                }
                {
                    DataTable dt111 = ExecuteMe.Select("Select SUBSTRING_INDEX(A.Section_ID,'#',-1) 'Sec',Roll_NO,C.Employee_ID,C.Employee_Name,A.Section_ID from section_master A, classadvisor_section B, employee_master C where A.Section_ID=B.Section_ID And B.Employee_ID=C.Employee_ID And Student_ID=" + Session["Student_ID"].ToString(), "Student");
                    if (dt111.Rows.Count > 0)
                    {
                        //Ses.Text = dt111.Rows[0][0].ToString();
                        //sectionstatus.ForeColor = System.Drawing.Color.Green;

                        TempData["mysec"] = dt111.Rows[0][0].ToString();
                        TempData["mysec0"] = dt111.Rows[0]["Section_ID"].ToString();


                        //myclassroll.Text = dt111.Rows[0][1].ToString();
                        //sectionstatus.Text = "Section : " + mysec.Text + ", Class Roll No. : " + myclassroll.Text;
                        proceedpanel = true;
                        TempData["advisorname"] = dt111.Rows[0][3].ToString();
                        //advisorname.ForeColor = System.Drawing.Color.Green;
                        //advcode.Text = dt111.Rows[0][2].ToString();

                    }
                    else
                    {
                        TempData["valid"] = "Red";
                        rr.Color = "Red";
                        rr.Message = "Sorry! Not In Section...Can't Proceed";
                        return rr;
                    }
                }
                
                {
                    DataTable dt111 = ExecuteMe.Select("SELECT MyYear from semtocourse where Course_Code=" + dt11.Rows[0]["Course_Code"].ToString() + " And Semester='" + dt11.Rows[0]["Semester"].ToString() + "'", "Student");
                    TempData["myyr"] = dt111.Rows[0][0].ToString();
                }
                DataTable D = ExecuteMe.Select("Select grade,grade_point,grade_description from (Select RuleRefNo from student_semester_exam where University_Roll_No='" +Session["Student_RNO"].ToString() + "' ORDER BY MyPromotionOn DESC LIMIT 1) A , marks_grade_relation_rule B where A.RuleRefNo=B.RuleRefNo And B.RuleType='Leave'", "Exam");
                if (D.Rows.Count > 0)
                {
                    if (D.Rows[0][0].ToString() != "Y" || D.Rows[0][1].ToString() != "1")
                    {
                        TempData["valid"] = "Red";
                        rr.Color = "Red";
                        rr.Message = "Sorry! You Can't Apply For Leave @ Reason - " + D.Rows[0][2].ToString();
                        return rr;
                    }
                    else
                    {

                        if (proceedpanel == true)
                        {
                            DataTable dt111 =ExecuteMe.Select("Select DATE_FORMAT(IF(AllowBeforeCurrent>0,IF(FromData>SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY) ,  FromData,IF(SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY)>ToData,ToData,SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY))),FromData),'%d %b, %Y') 'FShow',DATE_FORMAT(IF(AllowBeforeCurrent>0,IF(FromData>SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY),FromData,IF(SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY)>ToData,ToData,SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY))),FromData),'%m/%d/%Y') 'FHide',DATE_FORMAT(ToData,'%d %b, %Y') 'TShow',DATE_FORMAT(ToData,'%m/%d/%Y') 'THide',DATE_FORMAT(CloseData,'%d %b, %Y') 'CShow',IF(DATE(CloseData)<DATE(now()),'Y','N') 'IsClose' from leave_rules where `Session`='"+Session[Application.AMS.ToString()]+"' And Rule='Leave Slot' And `Status`='Active'", "Student");
                            if (dt111.Rows.Count > 0)
                            {
                                if (dt111.Rows[0]["IsClose"].ToString() == "Y")
                                {
                                    TempData["valid"] = "Red";
                                    rr.Color = "Red";
                                    rr.Message= "Close For Upload [ Closed On : " + dt111.Rows[0]["CShow"].ToString() + " ]";
                                    return rr;
                                }
                                else
                                {
                                    rr.DateFrom = dt111.Rows[0]["FHide"].ToString();
                                    rr.DateTo = dt111.Rows[0]["THide"].ToString();

                                //load_types();
                                    TempData["valid"] = "Green";
                                    rr.Color = "Green";
                                    rr.Message = "Open For Upload [ Leave From : " + dt111.Rows[0]["FShow"].ToString() + " Leave Till : " + dt111.Rows[0]["TShow"].ToString() + " ]";
                                    
                                    string qry = "select CONCAT(LeaveType,'(',LeaveStatus,') : ',CAST(DATE_FORMAT(LeaveFrom,'%M %d,%Y') as char),'-->',CAST(DATE_FORMAT(LeaveTo,'%M %d,%Y') as char)) from leaveentries_approval where Student_ID='" + Session["Student_ID"].ToString() + "' And   `Session`='" + Session[Application.AMS.ToString()] + "' And `Status` in ('Pending') And Semester='" + TempData.Peek("Semester").ToString() + "' ";
                                    DataTable dt_check = ExecuteMe.Select(qry, "Student");
                                    if (dt_check.Rows.Count > 0)
                                    {
                                        TempData["valid"] = "Red";
                                        rr.Message = "Sorry! Your Previous Leave(s) Specified As " + dt_check.Rows[0][0].ToString() + " Still Pending For Approval ... Please Complete It First";
                                        rr.Color = "Red";
                                        return rr;
                                    }
                                }
                            }
                            else
                            {
                                TempData["valid"] = "Red";
                                rr.Color ="Red";
                                rr.Message = "Sorry! Leave Range Not Decided Yet";
                                return rr;
                            }
                        }
                        else
                        {
                            TempData["valid"] = "Red";
                            rr.Color = "Red";
                            rr.Message = "Sorry! You Can't Apply For Leave";
                            return rr;
                        }
                    }
                }
                else
                {
                    TempData["valid"] = "Red";
                    rr.Color = "Red";
                    rr.Message = "Sorry! You Can't Apply For Leave (Rule Not Defined Yet)";
                    return rr;
                }

            //load_report();
            //leadrec(Session["Student_ID"].ToString());
            //Panel1.Visible = false;
            //if (GridView1.Rows.Count > 0)
            //{
            //    Panel1.Visible = true;
            //}

            }
            catch (Exception E)
            {
                TempData["valid"] = "Red";
                rr.Color = "Red";
                rr.Message = E.ToString();
                return rr;
            }
           return rr;
        }

        [HttpPost]
        public ActionResult LoadLeaveType(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string q = "Select LeaveType as 'Text',CAST(CONCAT(CAST(LeaveId as CHAR),'#',CAST(LeaveType as CHAR),'#',CAST(MinDay as CHAR),'#',CAST(MaxDay as CHAR),'#',CAST(RequiredPVC as CHAR),'#',CAST(AfterDays as CHAR),'#',CAST(EmployeeCode as CHAR),'#',CAST(MaxPresentPercent as CHAR),'#',CAST(MinOverallPer as CHAR),'#',CAST(MinSubjectPer as CHAR)) as CHAR) 'Value' from leave_type where LeaveCategory='" + dd.Text + "' And RuleNo='" + TempData.Peek("myruleno").ToString() + "' And `Status`='Active' ORDER BY MyOrder";
            DataTable dt = ExecuteMe.Select(q,"Student");
            List<DropdownTextValue> list = new List<DropdownTextValue>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new DropdownTextValue {
                    Text=dt.Rows[i]["Text"].ToString(),
                    Value = dt.Rows[i]["Value"].ToString(),
                });
            }
            return Json(list,JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult LeaveTypeChanged(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return RedirectToAction("~/Main/Index");
            }

            string ss = "";
            List<DropdownTextValue> list = new List<DropdownTextValue>();

            if (dd.Text != "")
            {
                string[] splt = dd.Text.Split('#');

                ss = "Atleast Attendance records must be their to proceed for leave.##";

                if (splt[2] != "0" && splt[3] != "0")
                {
                    ss = ss + "You can apply this leave for Minimum " + splt[2] + " Days.##";
                }
                else
                {
                    if (splt[2] != "0")
                    {
                        ss = ss + "You can apply this leave for Minimum " + splt[2] + " Days.##";
                    }
                    if (splt[3] != "0")
                    {
                        ss = ss + "You can apply this leave for Maximum " + splt[3] + " Days.##";
                    }
                }
                if (splt[7] != "0")
                {
                    ss = ss + "You present status in specified duration of leave should not exceed " + splt[7] + "%.##";
                }
                if (dd.Value=="Full Day")
                {
                    if (splt[9] != "0")
                    {
                        ss = ss + "You percentage of attendance must be >= " + splt[9] + "% in `Individual Subjects`.##";
                    }
                    if (splt[8] != "0")
                    {
                        ss = ss + "You percentage of attendance must be >= " + splt[8] + "% in `Overall Term`.##";
                    }
                }
                if (dd.Value == "Partial")
                {
                    ss = ss + "Lecture details are taken as per uploaded `Time Table`.##";
                    if (splt[9] != "0")
                    {
                        ss = ss + "You percentage of attendance must be >= " + splt[9] + "% in `Subjects Having Classes On Applied Duration`.##";
                    }
                    if (splt[8] != "0")
                    {
                        ss = ss + "You percentage of attendance must be >= " + splt[8] + "% in `Overall Term`.##";
                    }
                }
                if (splt[1] == "Cultural Event")
                {
                    DataTable dt2 = ExecuteMe.Select("Select DATE_FORMAT(IF(AllowBeforeCurrent>0,IF(FromData>SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY) ,  FromData,IF(SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY)>ToData,ToData,SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY))),FromData),'%d %b, %Y') 'FShow',DATE_FORMAT(IF(AllowBeforeCurrent>0,IF(FromData>SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY),FromData,IF(SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY)>ToData,ToData,SUBDATE(now(),INTERVAL AllowBeforeCurrent DAY))),FromData),'%Y-%m-%d') 'From',DATE_FORMAT(ToData,'%d %b, %Y') 'TShow',DATE_FORMAT(ToData,'%Y-%m-%d') 'To' from leave_rules where `Session`='" + Session[Application.AMS.ToString()] + "' And Rule='Leave Slot' And `Status`='Active'", "Student");
                    string[] sd = Session["Details"].ToString().Split('#');
                    //DataTable dtEC = ExecuteMe.Select("SELECT GROUP_CONCAT('''',Text,'''') 'Event' FROM othervalues WHERE Type='Event Category' AND SubText='Leave' GROUP BY Type", "Student");
                    DataTable dt = ExecuteMe.Select("SELECT CAST(CONCAT(TransactionID,'#',RelatedPersonID,'#',RelatedPersonName,'#',DATE_FORMAT(StartOn,'%m/%d/%Y'),'#',DATE_FORMAT(ExpireOn,'%m/%d/%Y')) AS CHAR) 'Value',Caption 'Text' FROM event_calendar A,event_calendar_courses B WHERE A.TransactionID=B.MainID AND B.PCourseCode='" + sd[3] + "' AND B.PSemester='" + sd[2] + "' AND DATE(A.StartOn)>='"+dt2.Rows[0]["From"].ToString()+"' AND DATE(A.StartOn)<='"+ dt2.Rows[0]["To"].ToString() + "' AND A.StudentLeave='Allowed' and A.RelatedPersonID Is not null", "Student");

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(new DropdownTextValue
                        {
                            Text = dt.Rows[i]["Text"].ToString(),
                            Value = dt.Rows[i]["Value"].ToString(),
                        });
                    }
                }
            }
            ss = ss.Substring(0, ss.Length - 2);
            
            return Json(new { alt=ss,cList=list },JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult LeaveValidate(LeaveApply ll)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string validornot = validateLeave(ll);
            TempData["LeaveValidate"] = validornot;
            if (validornot == "success")
            {
               return Json(new { valmsg = validornot }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { valmsg = validornot }, JsonRequestBehavior.AllowGet);
            }
        }
        public string validateLeave(LeaveApply ll)
        {
            DateTime rdt1, rdt2;
            bool B1, B2;
            string altMsg = "success";
            if (ll.LeaveCat == "Partial")
            {
                B1 = DateTime.TryParse(ll.DateFrom, out rdt1);
                B2 = DateTime.TryParse(ll.DateFrom, out rdt2);
            }
            else
            {
                B1 = DateTime.TryParse(ll.DateFrom, out rdt1);
                B2 = DateTime.TryParse(ll.DateTo, out rdt2);
            }

            if (rdt1>rdt2)
            {
                altMsg = "Sorry! [ To Date ] Can Not Be Less Than [ From Date ] ...";
                return altMsg;
            }
            else
            {
                string[] splt = ll.LeaveType.Split('#');
                double cc = (rdt2.Date - rdt1).TotalDays + 1;
                if (cc < Convert.ToDouble(splt[2]))
                {
                    altMsg = "Sorry! You Can Apply " + splt[1] + " Leave Atleast For " + splt[2] + " Days...";
                    return altMsg;
                }
                else
                {
                    if(cc > Convert.ToDouble(splt[3]))
                    {
                        altMsg = "Sorry! You Can Apply " + splt[1] + " Leave Atmost For " + splt[3] + " Days...";
                        return altMsg;
                    }
                    else
                    {
                        if (cc >= Convert.ToDouble(splt[5]))
                        {
                            TempData["pvccode"] = splt[6];
                            altMsg = "success";
                        }
                    }
                }
            }
            string qry = "";
            for (DateTime dts = rdt1.Date; dts <= rdt2.Date; dts = dts.AddDays(1))
            {
                qry = "select CONCAT(LeaveType,'(',LeaveStatus,') : ',CAST(DATE_FORMAT(LeaveFrom,'%M %d,%Y') as char),'-->',CAST(DATE_FORMAT(LeaveTo,'%M %d,%Y') as char)) from leaveentries_approval where Student_ID='" + Session["Student_ID"].ToString() + "' And  `Session`='" + Session[Application.AMS.ToString()] + "' And `Status` in ('Approved') And Semester='" + TempData.Peek("Semester").ToString() + "'  And ('" + dts.Date.Year + "-" + dts.Date.Month + "-" + dts.Date.Day + "' >=LeaveFrom And '" + dts.Date.Year + "-" + dts.Date.Month + "-" + dts.Date.Day + "' <= LeaveTo  )";
                DataTable dt_check = ExecuteMe.Select(qry,"Student");
                
                if (dt_check.Rows.Count > 0)
                {
                    altMsg = "Sorry! Request Leave Conflicting With Previous Leave Specified As " + dt_check.Rows[0][0].ToString();
                    return altMsg;
                }
            }

            /*Temporary Conflict Check*/
            for (DateTime dts = rdt1.Date; dts <= rdt2.Date; dts = dts.AddDays(1))
            {
                qry = "select CONCAT(LeaveType,'(',LeaveStatus,') : ',CAST(DATE_FORMAT(LeaveFrom,'%M %d,%Y') as char),'-->',CAST(DATE_FORMAT(LeaveTo,'%M %d,%Y') as char)) from leaveentries_approval where Student_ID='" + Session["Student_ID"].ToString() + "' And   `Session`='" + Session[Application.AMS.ToString()] + "' And `Status` in ('Pending') And Semester='" + TempData.Peek("Semester").ToString() + "' ";

                DataTable dt_check =ExecuteMe.Select(qry,"Student");
                if (dt_check.Rows.Count > 0)
                {
                    altMsg = "Sorry! Your Previous Leave(s) Specified As " + dt_check.Rows[0][0].ToString() + " Still Pending For Approval ... Please Complete It First";
                    return altMsg;
                }
            }

            return altMsg;
        }

        [HttpPost]
        public ActionResult LoadAttendanceForLeave( LeaveApply ll)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            if (TempData["LeaveValidate"].ToString() == "success")
            {
                List<LeaveAttendanceDetails> listADetails = new List<LeaveAttendanceDetails>();
                List<LeaveAttendancePercentage> listAPer = new List<LeaveAttendancePercentage>();
                string msg = "", status = "0";
                int cnt = 0;

                DateTime d1 = Convert.ToDateTime(ll.DateFrom);
                DateTime d2 = Convert.ToDateTime(ll.DateTo);

                string s1 = d1.Year + "-" + d1.Month.ToString().PadLeft(2, '0') + "-" + d1.Day.ToString().PadLeft(2, '0');
                string s2 = d2.Year + "-" + d2.Month.ToString().PadLeft(2, '0') + "-" + d2.Day.ToString().PadLeft(2, '0');
                string[] splt = ll.LeaveType.Split('#');
                if (ll.LeaveCat == "Full Day")
                {
                    DataTable dt11 = ExecuteMe.Select("Select '' as 'SN',DATE_FORMAT(Lecture_Date,'%d %b, %Y') 'Date',CAST(DATE_FORMAT(Lecture_Date,'%Y-%m-%d') as CHAR) 'LDate','All' as 'LNo',GROUP_CONCAT(CONCAT('Lec : ',CAST(Lecture_No as CHAR),' (',IF(A.`Status`='L','L',IF(A.`Status`>0,'P','A')),')') ORDER BY B.Lecture_No SEPARATOR ', ' ) 'Data','All' as 'Subject','All' as 'Type','All' as 'BatchId' from lecture_attendance A, lecture_master B where `Status`!='L' And B.Lecture_Date>='" + s1 + "' And B.Lecture_Date<='" + s2 + "' And A.Lecture_ID=B.Lecture_ID And Student_ID='" + Session["Student_ID"].ToString() + "' GROUP BY Lecture_Date ORDER BY Lecture_Date", "Student");
                    if (dt11.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt11.Rows.Count; i++)
                        {
                            listADetails.Add(new LeaveAttendanceDetails
                            {
                                Id=i,
                                LecDate = dt11.Rows[i]["Date"].ToString(),
                                LecDateFE = dt11.Rows[i]["LDate"].ToString(),
                                BGColor = "none",
                                check = true,
                                enable = 0,
                                LeaveCat = ll.LeaveCat,
                                LecNo = dt11.Rows[i]["LNo"].ToString(),
                                Details = dt11.Rows[i]["Data"].ToString(),
                                BatchId = "",
                                LecType = "",
                                SuCode = "",
                                Status = "0",
                            });
                        }
                        DataTable dt111 = ExecuteMe.Select("Select SUM(Weight),SUM(A.`Status`),ROUND(SUM(IF(A.`Status`='L',B.Weight,A.`Status`))/SUM(Weight)*100,2) from lecture_attendance A, lecture_master B where `Status`!='L' And B.Lecture_Date>='" + s1 + "' And B.Lecture_Date<='" + s2 + "' And A.Lecture_ID=B.Lecture_ID And Student_ID='" + Session["Student_ID"].ToString() + "' GROUP BY Student_ID", "Student");
                        if (Convert.ToDouble(dt111.Rows[0][2].ToString()) > Convert.ToDouble(splt[7]))
                        {
                            msg = "Sorry! You Were Present In " + dt111.Rows[0][2].ToString() + " % Class. So You Can Not Apply For Leave...";
                        }
                        else
                        {
                            msg = "You Were Present In " + dt111.Rows[0][2].ToString() + " % Class.You Can Proceed For Leave...";
                        }
                    }
                    else
                    {
                        msg = "No Attendance Details Found";
                    }

                }
                if (ll.LeaveCat == "Partial")
                {
                    DataTable dt11 = ExecuteMe.Select("Select '' as 'SN',DATE_FORMAT(end_date,'%d %b, %Y') 'Date',CAST(DATE_FORMAT(end_date,'%Y-%m-%d') as CHAR) 'LDate',lectureno as 'LNo',GROUP_CONCAT(CONCAT('Lec : ',CAST(lectureno as CHAR),' (A',')') ORDER BY lectureno SEPARATOR ', ' ) 'Data','0' as 'Status',extra3 'Subject',extra5 'Type',batchid 'BatchId' from mytimetable A, student_batch B where A.batchid=B.Batch_ID And B.Student_ID='" + Session["Student_ID"].ToString() + "' And end_date='" + s1 + "' GROUP BY lectureno ORDER BY lectureno ", "Student");
                    if (dt11.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt11.Rows.Count; i++)
                        {
                            DataTable A = ExecuteMe.Select("Select `Status` from lecture_master A, lecture_attendance B where A.Lecture_ID=B.Lecture_ID And B.Student_ID='" + Session["Student_ID"].ToString() + "' And Lecture_Date='" + dt11.Rows[i]["LDate"].ToString() + "' And A.Batch_ID='" + dt11.Rows[i]["BatchId"].ToString() + "' And Lecture_No='" + dt11.Rows[i]["LNo"].ToString() + "'", "Student");
                            if (A.Rows.Count > 0)
                            {
                                if (A.Rows[0][0].ToString() != "0")
                                {
                                    dt11.Rows[i]["Status"] = A.Rows[0][0].ToString();
                                    dt11.Rows[i]["Data"] = dt11.Rows[i]["Data"].ToString().Replace("(A)", (A.Rows[0][0].ToString() == "L" ? "(L)" : "(P)"));
                                    status = dt11.Rows[i]["Data"].ToString();
                                }
                            }
                            if (dt11.Rows[i]["Status"].ToString() == "0")
                            {
                                cnt++;
                            }

                            listADetails.Add(new LeaveAttendanceDetails
                            {
                                Id=i,
                                LecDate = dt11.Rows[i]["Date"].ToString(),
                                LecDateFE = dt11.Rows[i]["LDate"].ToString(),
                                BGColor = "none",
                                check = false,
                                enable = dt11.Rows[i]["Status"].ToString() == "0" ? 1 : 0,
                                LeaveCat = ll.LeaveCat,
                                LecNo = dt11.Rows[i]["LNo"].ToString(),
                                Details = dt11.Rows[i]["Data"].ToString(),
                                BatchId = dt11.Rows[i]["BatchId"].ToString(),
                                LecType = dt11.Rows[i]["Type"].ToString(),
                                SuCode = dt11.Rows[i]["Subject"].ToString(),
                                Status=status,
                            });
                        }
                        if (cnt <= 0)
                        {
                            msg = "Sorry! You Were Present In All Class. So You Can Not Apply For Leave...";
                        }
                        else
                        {
                            msg = "You Were Absent In " + cnt + " Class. You Can Proceed For Leave...";
                        }
                    }
                    else
                    {
                        msg = "Sorry! No Attendance / Time Table Details Found. So You Can Not Apply For Leave...";
                    }
                }
                DataTable D = ExecuteMe.Select("Select B.*,A.Subject_Name 'Name',IF(Type='Theory','Thy','Lab') 'Type' from subject_master A,(Select SUBSTRING_INDEX(SUBSTRING_INDEX(Batch_ID,'#',4),'#',-1) 'Code',SUM(Weight) 'Held',SUM(`Status`) 'Att',FORMAT(ROUND(SUM(IF(`Status`='L',Weight,`Status`))/SUM(Weight)*100,2),2) 'Per' from lecture_master A, lecture_attendance B where `Status`!='L' And Lecture_Date<'" + s1 + "' And A.Lecture_ID=B.Lecture_ID And B.Student_ID='" + Session["Student_ID"].ToString() + "' GROUP BY SUBSTRING_INDEX(SUBSTRING_INDEX(Batch_ID,'#',4),'#',-1) ORDER BY SUBSTRING_INDEX(SUBSTRING_INDEX(Batch_ID,'#',4),'#',-1)) B where A.Subject_Code=B.`Code` ORDER BY Type DESC,Subject_Code;", "Student");
                int h = 0, a = 0;
                double p = 0;
                string comm = "";

                for (int i = 0; i < D.Rows.Count; i++)
                {
                    listAPer.Add(new LeaveAttendancePercentage
                    {
                        BGColor = "none",
                        Percentage = D.Rows[i]["Per"].ToString(),
                        SuCode = D.Rows[i]["Code"].ToString(),
                        SuName = D.Rows[i]["Name"].ToString(),
                        SuType = D.Rows[i]["Type"].ToString(),
                    });
                }

                for (int i = 0; i < D.Rows.Count; i++)
                {
                    if (splt[9] != "0" && splt[9] != "")
                    {
                        if (Convert.ToDouble(D.Rows[i]["Per"].ToString()) < Convert.ToDouble(splt[9]))
                        {
                            listAPer[i].BGColor = "Red";
                            if (ll.LeaveCat == "Full Day")
                            {
                                comm = comm + D.Rows[i]["Code"].ToString() + " - " + D.Rows[i]["Per"].ToString() + ", ";
                            }
                            else
                            {
                                for (int j = 0; j < listADetails.Count; j++)
                                {
                                    if (D.Rows[i]["Code"].ToString() == listADetails[j].SuCode && listADetails[j].enable==1)
                                    {
                                        listADetails[j].enable = 0;
                                        listADetails[j].BGColor = "Red";
                                    }
                                }
                            }
                        }
                    }

                    h = h + Convert.ToInt32(D.Rows[i]["Held"].ToString());
                    a = a + Convert.ToInt32(D.Rows[i]["Att"].ToString());
                }

                if (D.Rows.Count > 0)
                {
                    p = Math.Round(a / (double)h * 100, 2);
                    listAPer[0].OverColor = "Green";
                    listAPer[0].OverPer = p.ToString();
                    if (splt[8] != "" && splt[8] != "0")
                    {
                        if (p < Convert.ToDouble(splt[8]))
                        {
                            listAPer[0].OverPer = p.ToString("0.00");
                            listAPer[0].OverColor = "Red";
                            comm = comm + "Overall - " + p.ToString("0.00") + ", ";
                        }
                    }
                }


                if (D.Rows.Count > 0 && D.Rows[0][0].ToString() != "")
                {
                    if (comm != "")
                    {
                        comm = "Sorry! Attendance Not Statisfactory In Specified Criteria (" + comm.Substring(0, comm.Length - 2) + ") .. You Can Not Proceed For Leave";
                    }

                }
                else
                {
                    comm = "";
                }


                if (msg.StartsWith("Sorry") == false && comm != "")
                {
                    msg = comm;
                }
                else
                {
                    if ((msg.StartsWith("Sorry") == false && ll.LeaveCat == "Partial"))
                    {
                        int cnt1 = 0;
                        string lec = "";
                        for (int k = 0; k < listADetails.Count; k++)
                        {
                            if (listADetails[k].enable == 1)
                            {
                                lec = lec + listADetails[k].LecNo + ", ";
                                cnt1++;
                            }
                        }
                        if (cnt1 <= 0)
                        {
                            msg = "Sorry! You are not applicable to apply leave for any lecture on specified date. So You Can Not Apply For Leave...";
                        }
                        else
                        {
                            msg = "Ok! You are applicable to apply leave for (" + lec + ") Lectures only on specified date. So You Can Proceed For Leave...";
                        }
                    }
                }

                return Json(new { altmsgv = msg, adlist = listADetails, aplist = listAPer }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { altmsgv="Sorry! Somethging Is Going Wrong"});
            }
        }

        [HttpPost]
        public ActionResult SubmitRequest(LeaveSubmit ll)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string RecByDesg = "Class Advisor",EventCalenderId="0";
            DateTime rdt1, rdt2;
            LeaveApply la = new LeaveApply();
            la.DateFrom = ll.DateFrom;
            la.DateTo = ll.DateTo;
            la.LeaveType = ll.LeaveType;
            la.LeaveCat = ll.LeaveCat;
            string validStr = validateLeave(la);
            if (ll.LeaveCat == "Partial")
            {
                rdt1 = Convert.ToDateTime(ll.DateFrom);
                rdt2 = Convert.ToDateTime(ll.DateFrom);
            }
            else
            {
                rdt1 = Convert.ToDateTime(ll.DateFrom);
                rdt2 = Convert.ToDateTime(ll.DateTo);

            }
            string Ses = "", mysec = "", mysec0 = "", myclassroll = "", advisorname = "", advcode = "",fatherName="";
            if (validStr=="success")
            {
                string myruleno = Export.MyRuleNo(Session["Student_ID"].ToString());
                DataTable dts =ExecuteMe.Select("Select SUBSTRING_INDEX(A.Section_ID,'#',-1) 'Sec',Roll_NO,C.Employee_ID,C.Employee_Name,A.Section_ID,D.Father_Name from section_master A, classadvisor_section B, employee_master C,student_master D where A.Section_ID=B.Section_ID And B.Employee_ID=C.Employee_ID AND A.Student_ID=D.Student_ID And A.Student_ID=" + Session["Student_ID"].ToString(), "Student");
                if (dts.Rows.Count > 0)
                {
                    
                    Ses= Session[Application.AMS.ToString()].ToString();
                    mysec= dts.Rows[0][0].ToString();
                    mysec0 = dts.Rows[0]["Section_ID"].ToString();
                    myclassroll= dts.Rows[0][1].ToString();
                    fatherName = dts.Rows[0]["Father_Name"].ToString();
                    //sectionstatus.Text = "Section : " + mysec.Text + ", Class Roll No. : " + myclassroll.Text;

                    advisorname = dts.Rows[0][3].ToString();
                    advcode = dts.Rows[0][2].ToString();

                }
                else
                {
                    //sectionstatus.Text = "Sorry! Not In Section...Can't Proceed";
                    advisorname = "No Found";
                    advcode = "";

                }
                if (ll.LeaveCat == "Partial")
                {
                    if (ll.ADetailsStr.Count<=0)
                    {
                        return Content("Please Select Date(s)/Lecture(s) To Submit Leave Request...");
                    }
                }
                if (ll.DocExt.Trim()=="")
                {
                    return Content("Please Provide Valid *.pdf File Only...");
                }
                else if (ll.DocExt.Trim().ToUpper() != "PDF")
                {
                    return Content("Please Provide Valid *.pdf File Only...");
                }
                else
                {
                    string[] str = Session["Details"].ToString().Split('#');
                    string refpat = DateTime.Now.Year.ToString().Substring(2, 2) + "" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "" + DateTime.Now.Day.ToString().PadLeft(2, '0'); Int64 myref;string myrefWithKey="";
                    {
                        string q = "SELECT IFNULL(max(ReferenceNo)+1," + refpat + "0001) 'Ref' from leaveentries_approval WHERE ReferenceNo like '" + refpat + "%'";
                        DataTable dtn1 = ExecuteMe.Select(q,"Student");
                        myref = Convert.ToInt64(dtn1.Rows[0][0].ToString());
                        myrefWithKey = Export.GenerateEncrypterFileName(dtn1.Rows[0][0].ToString());
                    }

                    string[] splt = ll.LeaveType.Split('#');
                    string s1 = rdt1.Year + "-" + rdt1.Month.ToString().PadLeft(2, '0') + "-" + rdt1.Day.ToString().PadLeft(2, '0');
                    string s2 = rdt2.Year + "-" + rdt2.Month.ToString().PadLeft(2, '0') + "-" + rdt2.Day.ToString().PadLeft(2, '0');


                    string appcd = "NULL";
                    string appname = "NULL";
                    string appdesg = "NULL";
                    string hodcd = "NULL";
                    string hodname = "NULL";
                    string hoddesg = "'HOD'";

                    string exshow = "''";
                    string pvccode = TempData["pvccode"].ToString();
                    if (pvccode.Length > 0)
                    {
                        string qry1 = "Select employee_code,first_name,deisgnation from salary_management.emp_master where employee_code='" + pvccode + "'";
                        DataTable dt = ExecuteMe.Select(qry1,"Student");
                        appcd = "'" + dt.Rows[0][0].ToString() + "'";
                        appname = "'" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[0][1].ToString().ToLower()) + "'";
                        appdesg = "'" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[0][2].ToString().ToLower()) + "'";
                    }
                    else
                    {
                        appdesg = "'HOD'";
                    }
                    {
                        string qry1 = "Select Employee_Code,Employee_Name from myhierarchy where Course_Code=" + str[3] + " And Semester='" + str[2] + "' And ForPost='PC' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode)";
                        DataTable dt11 = ExecuteMe.Select(qry1,"Student");
                        if (dt11.Rows.Count == 1)
                        {
                            exshow = hodcd = "'" + dt11.Rows[0][0].ToString() + "'";
                            hodname = "'" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt11.Rows[0][1].ToString().ToLower()) + "'";
                            hoddesg = "'PC'";

                            if (pvccode.Length <= 0)
                            {
                                appcd = hodcd;
                                appname = hodname;
                                appdesg = hoddesg;
                            }

                            {
                                qry1 = "Select Employee_Code from myhierarchy where Course_Code=" + str[3] + " And Semester='" + str[2] + "' And ForPost='HOD' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode)";
                                DataTable dt = ExecuteMe.Select(qry1,"Student");
                                if (dt.Rows.Count > 0)
                                {
                                    exshow = "'" + dt.Rows[0][0].ToString() + "'";
                                }
                            }
                        }
                        else
                        {
                            {
                                qry1 = "Select Employee_Code,Employee_Name from myhierarchy where Course_Code=" + str[3] + " And Semester='" + str[2] + "' And ForPost='HOD' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode)";
                                DataTable dt = ExecuteMe.Select(qry1,"Student");
                                if (dt.Rows.Count == 1)
                                {
                                    hodcd = "'" + dt.Rows[0][0].ToString() + "'";
                                    hodname = "'" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[0][1].ToString().ToLower()) + "'";
                                    hoddesg = "'HOD'";
                                    exshow = "'" + dt.Rows[0][0].ToString() + "'";
                                    if (pvccode.Length <= 0)
                                    {
                                        appcd = hodcd;
                                        appname = hodname;
                                        appdesg = hoddesg;
                                    }
                                }
                            }
                        }
                    }
                    string lodstatus = "No";
                    if (ll.ADetailsStr!=null && ll.ADetailsStr.Count > 0)
                    {
                        lodstatus = "Yes";
                    }

                    {
                        if (splt[1] == "Cultural Event")
                        {
                            string[] ed = ll.EventDetails.Split('#');
                            RecByDesg = "Event Coordinator";
                            advcode = ed[1];
                            advisorname = ed[2];
                            EventCalenderId = ed[0];
                        }
                        string qry = "insert into leaveentries_approval (ReferenceNo,LeaveStatus,LeaveTypeId,LeaveType,Student_ID,LeaveFrom,LeaveTo,RecByCode,RecByName,RecByDesg,PassByCode,PassByName,PassByDesg,AppByCode,AppByName,AppByDesg,Remark,EntryUpdateOn,LoadArrangement,EntryBy,EntryByName,EntryOn,EntryFrom,`Session`,Course_Code,Semester,Section,Section_ID,MyRoll,MyTag,MyFather,ExtraShow,MyRuleNo,EventCalenderId,Source,EID,CampusCode,CampusName,AdmissionSubSession) Values ('" + myref + "','" + ll.LeaveCat + "','" + splt[0] + "','" + splt[1] + "','" + Session["Student_ID"].ToString() + "','" + rdt1.Year + "-" + rdt1.Month.ToString().PadLeft(2, '0') + "-" + rdt1.Day.ToString().PadLeft(2, '0') + "','" + rdt2.Year + "-" + rdt2.Month.ToString().PadLeft(2, '0') + "-" + rdt2.Day.ToString().PadLeft(2, '0') + "','" + advcode + "','" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(advisorname.ToLower()) + "','" + RecByDesg + "'," + hodcd + "," + hodname + "," + hoddesg + "," + appcd + "," + appname + "," + appdesg + ",'" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(ll.Remark.Trim().ToUpper().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").ToLower()) + "',now(),'" + lodstatus + "','" + Session["Student_ID"].ToString() + "','" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Session["Student_Name"].ToString().ToLower()) + "',now(),'" + Request.UserHostAddress + "','" + Ses + "','" + str[3] + "','" + str[2] + "','" + mysec + "','" + mysec0 + "','" + Session["Student_RNO"].ToString() + "','" + str[1] + "','" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(fatherName.ToLower()) + "'," + exshow + ",'" + myruleno + "','" + EventCalenderId + "','New','"+myrefWithKey+"','"+ Session["Campus"].ToString().Split('#')[1] + "','"+ Session["Campus"].ToString().Split('#')[0] + "','"+ Session["AdmissionSubSession"] + "')  ";
                        DataTable dt = ExecuteMe.Select(qry, "Student");

                        string atten_entry = "";
                        string pre_atten_entry = "";
                        if (ll.ADetailsStr != null)
                        {
                            for (int k = 0; k < ll.ADetailsStr.Count; k++)
                            {
                                if (ll.LeaveCat == "Full Day")
                                {
                                    atten_entry = atten_entry + "('" + myref + "','" + Session["Student_ID"].ToString() + "','" + ll.ADetailsStr[k].LecDateFE + "','" + HttpUtility.HtmlDecode(ll.ADetailsStr[k].Details) + "','" + ll.ADetailsStr[k].LecNo + "'),";
                                }
                                else
                                {
                                    atten_entry = atten_entry + "('" + myref + "','" + Session["Student_ID"].ToString() + "','" + ll.ADetailsStr[k].LecDateFE + "','" + HttpUtility.HtmlDecode(ll.ADetailsStr[k].Details) + "','" + ll.ADetailsStr[k].LecNo + "','" + HttpUtility.HtmlDecode(ll.ADetailsStr[k].LecType) + "','" + HttpUtility.HtmlDecode(ll.ADetailsStr[k].SuCode) + "','" + HttpUtility.HtmlDecode(ll.ADetailsStr[k].BatchId) + "'),";
                                }
                            }
                        }
                        if (ll.APerStr != null) { 
                            for (int k = 0; k < ll.APerStr.Count; k++)
                            {
                                pre_atten_entry = pre_atten_entry + "('" + myref + "','" + HttpUtility.HtmlDecode(ll.APerStr[k].SuCode) + "','" + HttpUtility.HtmlDecode(ll.APerStr[k].SuName) + "','" + HttpUtility.HtmlDecode(ll.APerStr[k].SuType) + "','" + HttpUtility.HtmlDecode(ll.APerStr[k].Percentage) + "'),";
                            }
                         }
                        if (atten_entry.Length > 0)
                        {
                            if (ll.LeaveCat == "Full Day")
                            {
                                atten_entry = "insert into leaveentries_attendance_approval (ReferenceNo,Student_ID,Lecture_Date,Data,Lecture_No) Values " + atten_entry.Substring(0, atten_entry.Length - 1);
                            }
                            else
                            {
                                atten_entry = "insert into leaveentries_attendance_approval (ReferenceNo,Student_ID,Lecture_Date,Data,Lecture_No,SType,SCode,SBatch) Values " + atten_entry.Substring(0, atten_entry.Length - 1);
                            }
                            ExecuteMe.DeleteInsertUpdate(atten_entry, "Student");
                        }
                        if (pre_atten_entry.Length > 0)
                        {
                            pre_atten_entry = pre_atten_entry + "('" + myref + "','Total','Total','Total','" + HttpUtility.HtmlDecode(ll.APerStr[0].OverPer) + "'),";
                            pre_atten_entry = "insert into leaveentries_preattendance (ReferenceNo,Code,`Name`,`Type`,Per) Values " + pre_atten_entry.Substring(0, pre_atten_entry.Length - 1);
                            ExecuteMe.DeleteInsertUpdate(pre_atten_entry, "Student");
                        }
                    }
                }
                return Content("Leave Request Uploaded Successfully...");
            }
            else
            {
                return Content(validStr);
            }
            //return Content("");
        }

        [HttpPost]
        public ActionResult RequestDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<LeaveDetails> list = new List<LeaveDetails>();
            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlAttendance'", "Student");
            string[] str = Session["Details"].ToString().Split('#');
            string showcond = " And `Session`='" + Session[Application.AMS.ToString()] + "' And Semester='" + str[2] + "' And Student_ID='" + Session["Student_ID"].ToString() + "' And EntryBy='" + Session["Student_ID"].ToString() + "' And `Status`!='Deleted'";
            string query = "Select EID,LoadArrangement,LeaveEntryId,ReferenceNo,LeaveStatus,LeaveType,DATE_FORMAT(LeaveFrom,'%d %b, %y') 'FromDate',DATE_FORMAT(LeaveTo,'%d %b, %y') 'ToDate',CAST(IF(LeaveStatus='Partial','.5',CAST((DATEDIFF(LeaveTo,LeaveFrom)+1) as CHAR)) as CHAR) 'Days',Remark,EntryByName,CAST(DATE_FORMAT(EntryOn,'%d %b, %y %h:%i %p') as CHAR) 'AppDate',`Status`,CAST(IF(`Status`='Rejected' OR `Status`='Expired',CONCAT('Rejected By : ',CAST(IF(RecStatus='Rejected',RecByName,CAST(IF(AppStatus='Rejected',AppByName,CAST(IF(`Status`='Expired','Automatic System','Load Engaged By') as CHAR)) as CHAR)) as CHAR),'<br/>Reason : ',CAST(IFNULL(RejectionReason,'N/A') as CHAR)),'') as CHAR) 'RejectedReason',RecByCode,RecStatus,RecByName,CAST(IFNULL(CAST(DATE_FORMAT(RecDoneOn,'%d %b') as CHAR),'NA') as CHAR) 'RecOn',PassByCode,PassStatus,PassByName,CAST(IFNULL(CAST(DATE_FORMAT(PassDoneOn,'%d %b') as CHAR),'NA') as CHAR) 'PassOn',AppByCode,AppStatus,AppByName,CAST(IFNULL(CAST(DATE_FORMAT(AppDoneOn,'%d %b') as CHAR),'NA') as CHAR) 'AppOn',`Session` from leaveentries_approval where true  " + showcond + " ORDER BY EntryOn DESC";
            DataTable dt = ExecuteMe.Select(query,"Student");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new LeaveDetails {
                    Id = dt.Rows[i]["LeaveEntryId"].ToString(),
                    RequestDate = dt.Rows[i]["AppDate"].ToString(),
                    RequestBy = dt.Rows[i]["EntryByName"].ToString(),
                    LeaveCat = dt.Rows[i]["LeaveStatus"].ToString(),
                    LeaveType = dt.Rows[i]["LeaveType"].ToString(),
                    LeaveDays = dt.Rows[i]["Days"].ToString(),
                    DateFrom = dt.Rows[i]["FromDate"].ToString(),
                    DateTo = dt.Rows[i]["ToDate"].ToString(),
                    Remark = dt.Rows[i]["Remark"].ToString(),
                    Status = dt.Rows[i]["Status"].ToString(),
                    PassBy = dt.Rows[i]["PassByName"].ToString(),
                    PassOn = dt.Rows[i]["PassOn"].ToString(),
                    PassStatus = dt.Rows[i]["PassStatus"].ToString(),
                    RecBy = dt.Rows[i]["RecByName"].ToString(),
                    RecOn = dt.Rows[i]["RecOn"].ToString(),
                    RecStatus = dt.Rows[i]["RecStatus"].ToString(),
                    AppBy = dt.Rows[i]["AppByName"].ToString(),
                    AppOn = dt.Rows[i]["AppOn"].ToString(),
                    AppStatus = dt.Rows[i]["AppStatus"].ToString(),
                    AppCode = dt.Rows[i]["AppByCode"].ToString(),
                    PassCode = dt.Rows[i]["PassByCode"].ToString(),
                    Reason = dt.Rows[i]["RejectedReason"].ToString(),
                    Refno = Export.Encrypt(dt.Rows[i]["ReferenceNo"].ToString()),
                    PdfUrl = dtUrl.Rows[0][0].ToString()+ "/Students/Leaves/" + dt.Rows[i]["Session"].ToString().Replace("-", "") + "/" + dt.Rows[i]["EID"].ToString() + ".pdf",
                });
            }
            return Json(list,JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult LeaveSummeryDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("Select `Session`,Semester,LeaveType,SUM(CAST(DATEDIFF(LeaveTo,LeaveFrom)+1 as UNSIGNED)) 'Days' from gla_student_management.leaveentries_approval where Student_ID='" + Session["Student_ID"].ToString() + "' And `Status` in ('Approved','Pending') GROUP BY `Session`,Semester,LeaveType ORDER BY LeaveFrom", "Student");
            List<LeaveSummery> list = new List<LeaveSummery>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new LeaveSummery {
                    Days=dt.Rows[i]["Days"].ToString(),
                    LeaveType = dt.Rows[i]["LeaveType"].ToString(),
                    Semester = dt.Rows[i]["Semester"].ToString(),
                    Session = dt.Rows[i]["Session"].ToString(),
                });
            }
            var sess = list.GroupBy(i => i.Session).Select(group => group.First()).ToList();
            string inr = "";
            string str = "<table class='table'>";
            inr += "<tr><td>Leave Type & Details</td>";
            for (int i = 0; i < sess.Count; i++)
            {
                inr += "<td>"+sess[i]+"</td>";
            }
            inr = inr + "</tr>";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                
            }
            str += "</table>";
            return Json(list,JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult DeleteLeave(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT * FROM leaveentries_approval WHERE Student_ID='"+Session["Student_ID"].ToString()+"' AND RecStatus='Pending' AND PassStatus='Pending' AND LeaveEntryId='"+dd.Text+"';", "Student");
            if (dt.Rows.Count > 0)
            {
                string query = "update leaveentries_approval set `Status`='Deleted',DeletedOn=now(),DeletedBy='Self',DeletedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "' where  LeaveEntryId=" + dd.Text;
                ExecuteMe.Select(query, "Student");
            }
            return Content("Leave Request Deleted Successfully");
        }
        public ActionResult PrintLeaveDeatils()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {

                if (Request.QueryString["MyKey"] != null)
                {
                    if (Request.QueryString["MyKey"].ToString().Length > 0)
                    {
                        string refs = Export.Decrypt(Request.QueryString["MyKey"].ToString());
                        TempData["RefNo"] = refs;
                        //load_details(refs);
                    }
                    else
                    {
                        return Redirect("/Main/Index");
                    }
                }
                else
                {
                    return Redirect("/Main/Index");
                }

                return View();
            }
        }

        [HttpPost]
        public ActionResult LoadPrintDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string refno = TempData["RefNo"].ToString();
            DataTable dt =ExecuteMe.Select("Select MyTag,MyRoll,ByPass,EntryBy,LoadArrangement,LeaveEntryId,ReferenceNo,LeaveStatus,LeaveType,DATE_FORMAT(LeaveFrom,'%d %b, %y') 'FromDate',DATE_FORMAT(LeaveFrom,'%d.%m.%Y') 'FromDate2',DATE_FORMAT(LeaveTo,'%d %b, %y') 'ToDate',CAST(IF(LeaveStatus='Partial','.5',CAST((DATEDIFF(LeaveTo,LeaveFrom)+1) as CHAR)) as CHAR) 'Days',Remark,EntryByName,CAST(DATE_FORMAT(EntryOn,'%d %b, %y %h:%i %p') as CHAR) 'AppDate',`Status`,CAST(IF(`Status`='Rejected' OR `Status`='Expired',CONCAT('Rejected By : ',CAST(IF(RecStatus='Rejected',RecByName,CAST(IF(AppStatus='Rejected',AppByName,CAST(IF(`Status`='Expired','Automatic System','Load Engaged By') as CHAR)) as CHAR)) as CHAR),'<br/>Reason : ',CAST(IFNULL(RejectionReason,'N/A') as CHAR)),'') as CHAR) 'RejectedReason',RecByCode,RecStatus,RecByName,CAST(IFNULL(CAST(DATE_FORMAT(RecDoneOn,'%d %b,%Y %h:%i %p') as CHAR),'NA') as CHAR) 'RecOn',PassByCode,PassStatus,PassByName,CAST(IFNULL(CAST(DATE_FORMAT(PassDoneOn,'%d %b,%Y %h:%i %p') as CHAR),'NA') as CHAR) 'PassOn',AppByCode,AppStatus,AppByName,CAST(IFNULL(CAST(DATE_FORMAT(AppDoneOn,'%d %b,%Y %h:%i %p') as CHAR),'NA') as CHAR) 'AppOn',Course_Code,Semester,Section,RecByDesg,PassByDesg,AppByDesg from leaveentries_approval where ReferenceNo=" + refno, "Student");
            List<LeaveDetails> listLD = new List<LeaveDetails>();
            List<BasicDetails> listSD = new List<BasicDetails>();
            LeaveDetails ld = new LeaveDetails();
            BasicDetails sd = new BasicDetails();
            sd.Course = dt.Rows[0]["MyTag"].ToString();
            sd.RollNo = dt.Rows[0]["MyRoll"].ToString();
            sd.CSem = dt.Rows[0]["Semester"].ToString();
            sd.Section = dt.Rows[0]["Section"].ToString();

            ld.Refno = refno;
            ld.RequestDate = dt.Rows[0]["AppDate"].ToString();
            ld.Status = dt.Rows[0]["Status"].ToString();
            ld.Remark = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[0]["Remark"].ToString().ToLower());
            ld.DateFrom = dt.Rows[0]["FromDate"].ToString();
            ld.DateTo= dt.Rows[0]["ToDate"].ToString();
            ld.Reason = dt.Rows[0]["RejectedReason"].ToString();
            ld.LeaveDays= dt.Rows[0]["Days"].ToString();
            ld.RecBy = dt.Rows[0]["RecByName"].ToString();
            ld.PassBy = dt.Rows[0]["PassByName"].ToString();
            ld.AppBy = dt.Rows[0]["AppByName"].ToString();
            ld.RecStatus = dt.Rows[0]["RecStatus"].ToString();
            ld.PassStatus = dt.Rows[0]["PassStatus"].ToString();
            ld.AppStatus = dt.Rows[0]["AppStatus"].ToString();
            ld.RecOn = dt.Rows[0]["RecOn"].ToString();
            ld.PassOn = dt.Rows[0]["PassOn"].ToString();
            ld.AppOn = dt.Rows[0]["AppOn"].ToString();
            ld.LeaveType = dt.Rows[0]["LeaveType"].ToString();
            ld.LeaveCat = dt.Rows[0]["LeaveStatus"].ToString();
            ld.AppDes = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[0]["AppByDesg"].ToString().ToLower());
            ld.RecDes = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[0]["RecByDesg"].ToString().ToLower());
            ld.PassDeg = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[0]["PassByDesg"].ToString().ToLower());

            DataTable dtS = ExecuteMe.Select("Select * from course where Code=" + dt.Rows[0]["Course_Code"].ToString(),"Student");
            sd.Course = dtS.Rows[0]["Course_Name"].ToString();
            sd.BG = dtS.Rows[0]["Branch"].ToString();
            if (dtS.Rows[0]["Branch"].ToString().Trim().Length<=0)
            {
                sd.BG = "---";
            }
            DataTable dtsd = ExecuteMe.Select("Select Corr_Mob_Father,Corr_Mob_Student,Father_Name,Mode_GLAU_Rgno,Trim(Concat(if(Corr_HNO !='',Corr_HNO,''),if(Corr_Area!='',CONCAT(', ',Corr_Area),''),if(Corr_Post!='',CONCAT(', ',Corr_Post),''),if(Corr_District!='',CONCAT(', ',Corr_District),''),if(Corr_State!='',CONCAT(', ',Corr_State),''),if(Corr_Pin!='',CONCAT('-',Corr_Pin),''),if(Corr_Country!='',CONCAT(', ',Corr_Country),''))) \"Address\" from student_master where Student_ID=" + dt.Rows[0]["EntryBy"].ToString(),"Student");
            sd.MobileF = dtsd.Rows[0]["Corr_Mob_Father"].ToString();
            sd.Name = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[0]["EntryByName"].ToString().ToLower());
            sd.FName = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dtsd.Rows[0]["Father_Name"].ToString().ToLower()) ;
            sd.MobileS = dtsd.Rows[0]["Corr_Mob_Student"].ToString();
            sd.AddSt= System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dtsd.Rows[0]["Address"].ToString().ToLower());

            if (dt.Rows[0]["RecOn"].ToString().Length > 2)
            {
                ld.RecOn = dt.Rows[0]["RecOn"].ToString();

                if (dt.Rows[0]["ByPass"].ToString().Contains("Member-1,") == false)
                {
                    if (dt.Rows[0]["RecStatus"].ToString() == "Approved")
                    {
                        ld.RecSrc = "/Content/Image/recstmp.png";
                    }
                    if (dt.Rows[0]["RecStatus"].ToString() == "Rejected")
                    {
                        ld.RecSrc = "/Content/Image/rejstamp.png";
                    }
                    if (dt.Rows[0]["RecStatus"].ToString() == "Expired")
                    {
                        ld.RecSrc = "/Content/Image/rejstamp.png";
                        ld.RecOn = "Auto Expired";
                    }
                }
                else
                {
                    ld.RecOn = "By Passed";
                }
            }
            else
            {
                ld.RecOn = "Approval Pending";
            }

            if (dt.Rows[0]["PassOn"].ToString().Length > 2)
            {
                ld.PassOn = dt.Rows[0]["PassOn"].ToString();
                if (dt.Rows[0]["ByPass"].ToString().Contains("Member-2,") == false)
                {
                    if (dt.Rows[0]["PassStatus"].ToString() == "Approved")
                    {
                        ld.PassSrc = "/Content/Image/appstmp.png";
                    }
                    if (dt.Rows[0]["PassStatus"].ToString() == "Rejected")
                    {
                        ld.PassSrc = "/Content/Image/rejstamp.png";
                    }
                    if (dt.Rows[0]["PassStatus"].ToString() == "Expired")
                    {
                        ld.PassSrc = "/Content/Image/rejstamp.png";
                        ld.PassOn = "Auto Expired";
                    }
                }
                else
                {
                    ld.PassOn = "By Passed";
                }
            }
            else
            {
                ld.PassOn = "Approval Pending";
            }


            if (dt.Rows[0]["AppOn"].ToString().Length > 2)
            {
                ld.AppOn = dt.Rows[0]["AppOn"].ToString();
                if (dt.Rows[0]["ByPass"].ToString().Contains("Member-3,") == false)
                {
                    if (dt.Rows[0]["AppStatus"].ToString() == "Approved")
                    {
                        ld.AppSrc = "/Content/Image/appstmp.png";
                    }
                    if (dt.Rows[0]["AppStatus"].ToString() == "Rejected")
                    {
                        ld.AppSrc = "/Content/Image/rejstamp.png";
                    }
                    if (dt.Rows[0]["AppStatus"].ToString() == "Expired")
                    {
                        ld.AppSrc = "/Content/Image/rejstamp.png";
                        ld.AppOn = "Auto Expired";
                    }
                }
                else
                {
                    ld.AppOn = "By Passed";
                }
            }
            else
            {
                ld.AppOn = "Approval Pending";
            }
            listLD.Add(ld);
            listSD.Add(sd);

            DataTable dtad = ExecuteMe.Select("SELECT DATE_FORMAT(Lecture_Date,'%d %b') 'ld',`Data` from leaveentries_attendance_approval where ReferenceNo="+refno+ " ORDER BY Lecture_Date", "Student");
            List<LeaveAttendanceDetails> adlist = new List<LeaveAttendanceDetails>();
            for (int i = 0; i < dtad.Rows.Count; i++)
            {
                adlist.Add(new LeaveAttendanceDetails {
                    LecDate=dtad.Rows[i]["ld"].ToString(),
                    Details = dtad.Rows[i]["Data"].ToString(),
                });
            }

            DataTable dtap = ExecuteMe.Select("SELECT `Code`,`Name`,Type,Per from leaveentries_preattendance where ReferenceNo=" + refno, "Student");
            List<LeaveAttendancePercentage> aplist = new List<LeaveAttendancePercentage>();
            for (int i = 0; i < dtap.Rows.Count; i++)
            {
                aplist.Add(new LeaveAttendancePercentage
                {
                    SuCode = dtap.Rows[i]["Code"].ToString(),
                    SuName = dtap.Rows[i]["Name"].ToString(),
                    SuType = dtap.Rows[i]["Type"].ToString(),
                    Percentage = dtap.Rows[i]["Per"].ToString(),
                });
            }

            return Json(new {slist=listSD,llist=listLD,adl=adlist,apl=aplist },JsonRequestBehavior.AllowGet);
        }

        
    }   
    public class Restriction
    {
        public string Message { get; set; }
        public string Color { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
    }
}
