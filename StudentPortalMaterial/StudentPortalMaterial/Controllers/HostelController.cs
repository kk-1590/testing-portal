using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using StudentPortalMaterial.ModelParam;
using StudentPortalMaterial.AdmissionService;
using MySql.Data.MySqlClient;
using System.Configuration;
using StudentPortalMaterial.WebApi;
using System.Web.Http.Filters;

namespace StudentPortalMaterial.Controllers
{
    public class HostelController : Controller
    {
        // GET: Hostel
        public ActionResult LeaveOutingRequest()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("HostelLeave"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult checkHosteler()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            string str = "No";

            DataTable dt = ExecuteMe.Select("SELECT PaidAmount FROM registrations WHERE " + (Session["AddType"].ToString() == "Old" ? "RNo" : "GLARegNo") + "='" + Session["Student_RNO"].ToString() + "'", "Student");
            if (!dt.Rows[0][0].ToString().Equals("Day Scholar"))
            {
                str = "Yes";
            }
            List<HostelLeave> hlist = new List<HostelLeave>();
            if (str == "Yes")
            {
                string qu = "SELECT id,DATE_FORMAT(datefrom,'%d.%m.%Y %h:%i %p') 'dateFrom',DATE_FORMAT(dateto,'%d.%m.%Y %h:%i %p') 'dateTo',place,purpose,leavetype,remark 'application',DATE_FORMAT(launchdate,'%d.%m.%Y %h:%i %p') 'submitedOn',DATE_FORMAT(authorized_date, '%d.%m.%Y %h:%i %p') 'wardenOn',authorized_by 'Warden',`status` 'wardenSt',emp_remark 'wardenRemark',DATE_FORMAT(hostel_security_approval_date, '%d.%m.%Y %h:%i %p') 'hostelSOn',hostel_security_name 'hostelS',hostel_security_status 'hostelSSt',DATE_FORMAT(maingate_approval_date, '%d.%m.%Y %h:%i %p') 'mainGateOn',maingate_security_name 'mainGate',maingate_security_status 'mainGateSt',DATE_FORMAT(return_maingate_approval_date, '%d.%m.%Y %h:%i %p') 'returnMainGateOn',return_maingate_security_name 'returnMainGate',return_maingate_security_status 'returnMainGateSt',DATE_FORMAT(return_hostelsecurity_approval_date, '%d.%m.%Y %h:%i %p') 'returnHostelOn',return_hostelsecurity_name 'returnHostel',return_hostelsecurity_status 'returnHostelSt' FROM studentleave WHERE univroll = '" + Session["Student_RNO"].ToString() + "' ORDER BY launchdate desc ";
                //AND ( `status`='Request' || hostel_security_status='Request' || maingate_security_status='Request' || return_maingate_security_status='Request' || return_hostelsecurity_status='Request')
                DataTable dth = ExecuteMe.Select(qu, "HostelR");
                for (int i = 0; i < dth.Rows.Count; i++)
                {
                    hlist.Add(new HostelLeave
                    {
                        Id = dth.Rows[i]["Id"].ToString(),
                        DateFrom = dth.Rows[i]["dateFrom"].ToString(),
                        DateTo = dth.Rows[i]["dateTo"].ToString(),
                        Place = dth.Rows[i]["place"].ToString(),
                        Purpose = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["purpose"].ToString().ToLower()),
                        LeaveType = dth.Rows[i]["leavetype"].ToString(),
                        Application = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["application"].ToString().ToLower()),
                        ApplyOn = dth.Rows[i]["submitedOn"].ToString(),

                        Warden = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["Warden"].ToString().ToLower()),
                        WardenOn = dth.Rows[i]["wardenOn"].ToString(),
                        WardenRemark = dth.Rows[i]["wardenRemark"].ToString(),
                        WardenSt = dth.Rows[i]["wardenSt"].ToString(),

                        Hostel = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["hostelS"].ToString().ToLower()),
                        HostelOn = dth.Rows[i]["hostelSOn"].ToString(),
                        HostelSt = dth.Rows[i]["hostelSSt"].ToString(),

                        HostelR = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["returnHostel"].ToString().ToLower()),
                        HostelROn = dth.Rows[i]["returnHostelOn"].ToString(),
                        HostelRSt = dth.Rows[i]["returnHostelSt"].ToString(),

                        MainGate = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["mainGate"].ToString().ToLower()),
                        MainGateOn = dth.Rows[i]["mainGateOn"].ToString(),
                        MainGateSt = dth.Rows[i]["mainGateSt"].ToString(),

                        MainGateR = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["returnMainGate"].ToString().ToLower()),
                        MainGateROn = dth.Rows[i]["returnMainGateOn"].ToString(),
                        MainGateRSt = dth.Rows[i]["returnMainGateSt"].ToString(),
                    });
                }
            }
            return Json(new { isH = str, listh = hlist }, JsonRequestBehavior.DenyGet); ;
        }
        [HttpPost]
        public ActionResult HostelLeaveApply(HostelLeave hl)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            try
            {

                DateTime dtTo = Convert.ToDateTime(hl.DateTo + " " + hl.TimeTo);
                DateTime dtFrom = Convert.ToDateTime(hl.DateFrom + " " + hl.TimeFrom);
                if (dtFrom > dtTo)
                {
                    return Content("Leave To Date Should Be Greater Than Leave From Date");
                }
                bool allow = false;
                DataTable dt = ExecuteMe.Select("SELECT leavetype,`status`,hostel_security_status,maingate_security_status,return_maingate_security_status,return_hostelsecurity_status FROM studentleave WHERE univroll='" + Session["Student_RNO"].ToString() + "' AND status != 'Not-Permitted' ORDER BY id DESC LIMIT 1", "HostelR");//AND (`status`='Request' || hostel_security_status='Request' || maingate_security_status='Request' || return_maingate_security_status='Request' || return_hostelsecurity_status='Request')
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["leavetype"].ToString().ToUpper() == "OUTING" && dt.Rows[0]["status"].ToString() == "Request")
                    {
                        return Content("Sorry !! Your Previous " + dt.Rows[0]["leavetype"] + " Is Under Preccesing.Please Wait For Approval.");
                    }
                    else if (dt.Rows[0]["leavetype"].ToString().ToUpper() == "LEAVE" && dt.Rows[0]["status"].ToString() != "Not-Permitted" && (dt.Rows[0]["status"].ToString() == "Request" || dt.Rows[0]["hostel_security_status"].ToString() == "Request" || dt.Rows[0]["maingate_security_status"].ToString() == "Request" || dt.Rows[0]["return_maingate_security_status"].ToString() == "Request" || dt.Rows[0]["return_hostelsecurity_status"].ToString() == "Request"))
                    {
                        return Content("Sorry !! Your Previous " + dt.Rows[0]["leavetype"] + " Is Under Preccesing.Please Wait For Approval.");
                    }
                    else
                    {
                        allow = true;
                    }

                }
                else
                {
                    allow = true;
                }
                if (allow)
                {
                    DataTable dtA = ExecuteMe.Select("Select A.Subject_Code,ROUND(SUM(IF(A.`Status`!='L',A.`Status`,0))/SUM(IF(A.`Status`!='L',A.`Weight`,0))*100,2) 'LecPer' from (Select A.Batch_ID,A.Subject_Code,A.Subject_Name,A.Type,A.Credit,B.Type 'LecType',Weight,`Status`,DATE_FORMAT(Lecture_Date,'%d.%m.%Y') 'DShow',DATE_FORMAT(Lecture_Date,'%m/%d/%Y') 'DBack',Lecture_No from (Select B.Subject_Code,Student_ID,A.Batch_ID,D.Subject_Name,D.Type,D.Credit from student_batch A, employee_section_subject_mapping B,subject_master D where Student_ID='" + (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()) + "' And A.Batch_ID=B.Batch_ID  And B.Subject_Code=D.Subject_Code) A, lecture_master B, lecture_attendance C where A.Batch_ID=B.Batch_ID And B.Lecture_ID=C.Lecture_ID And A.Student_ID=C.Student_ID) A GROUP BY A.Subject_Code ORDER BY A.Type DESC,A.Subject_Code", "Student");
                    string lec = "";
                    for (int i = 0; i < dtA.Rows.Count; i++)
                    {
                        lec += dtA.Rows[i][0].ToString() + " - " + dtA.Rows[i][1].ToString() + " % | ";
                    }
                    if (lec.Length > 0)
                    {
                        lec = lec.Substring(0, lec.Length - 1);
                    }
                    DataTable dts = ExecuteMe.Select("SELECT A.MobS,A.MobF,B.Lib_Code,A.RNo,A.`Name`,A.Main,TRIM(SUBSTRING_INDEX(A.Course,'-',-1)) 'Branch',A.Semester,A.MyCPI,TRIM(SUBSTRING_INDEX(A.PaidAmount,':',1)) 'Hostel',TRIM(SUBSTRING_INDEX(A.PaidAmount,':',-1)) 'RommNo',B.Corr_District,IF(B.Gender='FEMALE','F','M') 'Gender'  FROM registrations A,student_master B WHERE A.ID=B.Student_ID AND A.ID='" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()) + "'", "Student");

                    //DataTable dtHostel = ExecuteMe.Select("SELECT hname,roomno FROM hostel_attendaance.hostelmaster WHERE regno='" + Session["Student_RNO"] + "' and `session`='" + Session[Application.AMS.ToString()] + "'", "HostelR");

                    DataTable dtHostel = ExecuteMe.Select("SELECT hname,roomno FROM hostel_attendaance.hostelmaster WHERE regno='" + Session["Student_RNO"] + "' ", "HostelR");
                    
                    string hostel = "";
                    string roomNo = "";
                    if (dtHostel.Rows.Count > 0)
                    {
                        hostel = dtHostel.Rows[0]["hname"].ToString();
                        roomNo = dtHostel.Rows[0]["roomno"].ToString();
                    }

                    string val = "'" + dtFrom.ToString("yyyy-MM-dd HH:mm:ss") + "','" + dtTo.ToString("yyyy-MM-dd HH:mm:ss") + "','" + hl.Place.Replace("\\", "\\\\").Replace("'", "`").Replace("\"", "\\\"").Trim() + "','" + hl.Purpose.Replace("\\", "\\\\").Replace("'", "`").Replace("\"", "\\\"").Trim() + "','" + hl.LeaveType + "','" + Session["Student_RNO"] + "','" + dts.Rows[0]["Name"].ToString() + "','" + dts.Rows[0]["Main"].ToString() + "','" + dts.Rows[0]["Branch"].ToString() + "','" + dts.Rows[0]["Semester"].ToString() + "','" + roomNo + "','" + hostel + "','" + dts.Rows[0]["MyCPI"].ToString() + "','" + lec + "','" + dts.Rows[0]["MobS"].ToString() + "','" + dts.Rows[0]["MobF"].ToString() + "','" + dts.Rows[0]["Lib_Code"].ToString() + "','" + dts.Rows[0]["Corr_District"].ToString() + "','" + dts.Rows[0]["Gender"].ToString() + "',now(),'" + hl.Application.Replace("\\", "\\\\").Replace("'", "`").Replace("\"", "\\\"").Trim() + "','" + hl.LocalGAdd.Replace("\\", "\\\\").Replace("'", "`").Replace("\"", "\\\"").Trim() + "','" + hl.LocalGNo + "','Request'";
                    string qu = "INSERT INTO studentleave(datefrom,dateto,place,purpose,leavetype,univroll,`name`,course,branch,`year`,roomno,hostelname,cpi,academic_att,mbno,mbnoh,librarycode,district,gender,launchdate,remark,local_guardian_add,local_mbno,`status`) VALUES(" + val + ")";
                    ExecuteMe.DeleteInsertUpdate(qu, "HostelR");

                    //DataTable dtRef = ExecuteMe.Select("SELECT id,CONCAT(DATE_FORMAT(datefrom,'%d %b, %Y'), ' - ',DATE_FORMAT(dateto,'%d %b, %Y')) FROM `studentleave` WHERE univroll='" + Session["Student_RNO"] + "' ORDER BY id DESC LIMIT 1;", "HostelR");
                    //string message = $"Dear Parents,<br/> Your ward has applied hostel leave from {dtRef.Rows[0][1].ToString()} <br/> <span style=\"color:blue\"><a href=\"http://hostel.glauniversity.in:89/Default\" target=\"_blank\">Click Here To Approve</a></span><br/> This is for your kind information. GLAU";


                    return Content("Your Request Successfully Submited.");
                }
                return Content("Sorry !! Invalid Request.");
            }
            catch (Exception ex)
            {
                string s = ex.ToString();
                return Content("Sorry !! Something Going Wrong Please Try Again#" + ex.ToString());
            }

        }
        [HttpPost]
        public ActionResult DeleteHostelLeaveFn(DropdownTextValue dd)
        {
            DataTable dt = ExecuteMe.Select("SELECT *,DATE_FORMAT(datefrom,'%d. %m .%Y %r') 'df',DATE_FORMAT(dateto,'%d. %m .%Y %r') 'dt' FROM studentleave WHERE id='" + dd.Text + "' AND (hostel_security_status='Request' )", "HostelR");
            if (dt.Rows.Count > 0)
            {
                ExecuteMe.DeleteInsertUpdate("update studentleave set status='Not-Permitted',authorized_date=now(),emp_remark='Canceled By Self',maingate_security_status='Not-Permitted',hostel_security_status='Not-Permitted',return_maingate_security_status='Not-Permitted',return_hostelsecurity_status='Not-Permitted'  where id='" + dd.Text + "'", "HostelR");
                if (dt.Rows[0]["status"].ToString() == "Permitted")
                {
                    string message = "Dear Sir/Ma'am,<br/><br/>Hostel " + dt.Rows[0]["leavetype"].ToString() + " of Name : " + dt.Rows[0]["name"].ToString() + "<br/>Course : " + dt.Rows[0]["course"].ToString() + "-" + dt.Rows[0]["branch"].ToString() + ",Year-" + dt.Rows[0]["year"].ToString() + "<br/> from " + dt.Rows[0]["df"].ToString() + " to " + dt.Rows[0]["dt"].ToString() + " has canceled by student.<br/><br/>FYI";
                    DataTable dtM = ExecuteMe.Select("SELECT DISTINCT email FROM employee_login_permission WHERE type='Warden' AND emptype='Non-Teaching Warden' AND hostel=(SELECT hname FROM hostelmaster WHERE regno='" + Session["Student_RNO"].ToString() + "') ", "HostelR");
                    Parallel.ForEach(dtM.AsEnumerable(), row =>
                    {
                        Export.SendEmail(row["email"].ToString(), "glau.hostel@gla.ac.in", "host@4899", "Canceled hostel leave/outing", message);
                    });

                }
                return Content("Leave/Outing Deleted Successfully.");
            }
            else
            {
                return Content("Sorry !! You Can Not Delete This Request Beacuse Leave/Outing Is Proceed");
            }
        }

        public ActionResult HostelAttendance()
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
        public ActionResult RequestDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<HostelAttendance> list = StudentRepository.GetHostelAttendance(Session["Student_RNO"].ToString());

            return Json(list, JsonRequestBehavior.DenyGet);
        }

        public ActionResult MessMenu()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("MessMenu"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult MessMenuFn()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            List<MessMenu> list = StudentRepository.GetMessMenu(Session["Student_RNO"].ToString());

            return Json(list, JsonRequestBehavior.DenyGet);
        }


        public void GetDepositAmount(string StudentID, string Type, out int Amount, out int InProcessAmount, out int BD, out int AnyGroupNo, out string AdditionalHead,out bool IsCashSubmitted)
        {
            Amount = 0;
            BD = 0;
            InProcessAmount = 0;
            AnyGroupNo = 0;
            AdditionalHead = "";
            //Actual Deposited Or Previous Dues/Balance
            string curLmsSession = "'" + Session[Application.LMS.ToString()] + "'";

            DataTable Deposit = ExecuteMe.Select("Select CAST(IF(Paid is NULL, 0, Paid) + IF(Security is NULL, 0, Security) + Extra1 + Extra2 + Alumni - IFNULL(Excess, 0) as CHAR) 'Deposit',BroughtDown 'BD',AnyGroupNo,AdditionalHead from fee_management.fee_stored where `Session`= " + (Type == "Old" ? "(Select Hostel from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='" + Session["Campus"].ToString().Split('#')[1] + "')" : curLmsSession) + " And Student_ID = '" + StudentID + "' And FeeOf = 'Hostel'", "Fee");
            DataTable InProcess = ExecuteMe.Select("Select SUM(Amount) 'Deposit',Max(IF(OtherLinkedMode='Unique Grouping',OtherUniqueNo,0)) 'AnyGroupNo',MAX(IF(OtherLinkedMode='Unique Grouping',OtherUniqueNoText,'')) 'AdditionalHead' from fee_management.payment_transactions where ChallanFor = 'Hostel' And PaymentMode in (Select PaymentMode from fee_management.bypassmode  where Type = 'Hostel') And `Status`= 'In-Process' And Student_ID = '" + StudentID + "' And `Session`= " + (Type == "Old" ? "(Select Hostel from fee_management.current_fee_session  where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='" + Session["Campus"].ToString().Split('#')[1] + "')" : curLmsSession) + ";", "Fee");

            DataTable AnyCash = ExecuteMe.Select("Select 1 from fee_management.payment_transactions where ChallanFor = 'Hostel' And PaymentMode IN ('Cash','DD','Cheque','NEFT') And `Status` IN ('In-Process','Success') And Student_ID = '" + StudentID + "' And `Session`= " + (Type == "Old" ? "(Select Hostel from fee_management.current_fee_session  where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='" + Session["Campus"].ToString().Split('#')[1] + "')" : curLmsSession) + ";", "Fee");

            if (Deposit.Rows.Count > 0 && Deposit.Rows[0][0].ToString().Length > 0)
            {
                int.TryParse(Deposit.Rows[0][0].ToString(), out Amount);
                int.TryParse(Deposit.Rows[0][1].ToString(), out BD);
                if (Deposit.Rows[0]["AdditionalHead"].ToString().Length > 0 && Deposit.Rows[0]["AdditionalHead"].ToString().StartsWith("No") == false)
                {
                    AdditionalHead = Deposit.Rows[0]["AdditionalHead"].ToString();
                }
                if (Deposit.Rows[0]["AnyGroupNo"].ToString().Length > 0 && Convert.ToInt32(Deposit.Rows[0]["AnyGroupNo"].ToString()) > 0)
                {
                    AnyGroupNo = Convert.ToInt32(Deposit.Rows[0]["AnyGroupNo"].ToString());
                }
            }

            if (InProcess.Rows.Count > 0 && InProcess.Rows[0][0].ToString().Length > 0)
            {
                int.TryParse(InProcess.Rows[0][0].ToString(), out InProcessAmount);
                if (InProcess.Rows[0]["AdditionalHead"].ToString().Length > 0 && InProcess.Rows[0]["AdditionalHead"].ToString().StartsWith("No") == false)
                {
                    AdditionalHead = InProcess.Rows[0]["AdditionalHead"].ToString();
                }
                if (InProcess.Rows[0]["AnyGroupNo"].ToString().Length > 0 && Convert.ToInt32(InProcess.Rows[0]["AnyGroupNo"].ToString()) > 0)
                {
                    AnyGroupNo = Convert.ToInt32(InProcess.Rows[0]["AnyGroupNo"].ToString());
                }
            }

            IsCashSubmitted = AnyCash.Rows.Count > 0;
        }




        protected bool checkAlreadyBooking()
        {
            DataTable dt = ExecuteMe.Select("SELECT hname,floor,seatno,roomtype FROM hostel.hostelmaster WHERE regno='" + Session["Student_RNO"].ToString() + "' AND `Status` in ('Booked','Reported') AND `session`=(SELECT CurSession FROM hostel.current_session)", "Hostel");
            if (dt.Rows.Count > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }


        protected void BookHostelOnline(string hid)
        {

            string tag = Session["Details"].ToString().Split('#')[1];
            string course = "", branch = "";
            if (tag.Contains('-'))
            {
                if (tag == "MBA - FB")
                {
                    course = tag;
                    branch = tag;
                }
                else
                {
                    string[] str2 = tag.Split('-');
                    course = str2[0].Trim();
                    branch = str2[1].Trim();
                }
            }
            else
            {
                course = tag;
                branch = tag;
            }
            {
                DataTable dtb = ExecuteMe.Select("SELECT B.Lib_Code,Semester,`Name`,FatherName,A.Gender,MobS,MobF,B.Mother_Name,B.Per_District,B.Per_HNO FROM gla_student_management.registrations A,gla_student_management.student_master B WHERE A.ID=B.Student_ID AND RNo='" + Session["Student_RNO"].ToString() + "'", "Student");
                string queryu = "UPDATE hostelmaster SET studenttype='" + Session["AddType"].ToString() + "',regno='" + Session["Student_RNO"] + "',Name='" + dtb.Rows[0]["Name"] + "',year='" + dtb.Rows[0]["Semester"] + "',Branch='" + branch + "',course='" + course + "',gender='" + dtb.Rows[0]["Gender"] + "',b_date=NOW(),district='" + dtb.Rows[0]["Per_district"] + "',userid='" + Session["Student_RNO"] + "',username='" + dtb.Rows[0]["Name"] + "',office='Student',fname='" + dtb.Rows[0]["FatherName"] + "',mname='" + dtb.Rows[0]["Mother_Name"] + "',mbnoh='" + dtb.Rows[0]["MobF"] + "',mbnos='" + dtb.Rows[0]["MobS"] + "',paddress='" + dtb.Rows[0]["Per_HNO"] + "',Status='Booked',univno='" + Session["Student_RNO"] + "',barcode='" + dtb.Rows[0]["Lib_Code"] + "',imageid='" + "http://glauniversity.in:8080/Exam_Photos/" + Session["Student_RNO"] + ".jpg" + "',code='" + Session["Details"].ToString().Split('#')[3] + "',tag='" + tag + "',MyRemarks='',BookingPortal='Student' WHERE hid='" + hid + "'";
                ExecuteMe.DeleteInsertUpdate(queryu, "Hostel");
                queryu = "SELECT hname,htype,floor,roomno,seatno,roomtype,ctype,session FROM hostelmaster WHERE hid='" + hid + "'";
                DataTable dt = ExecuteMe.Select(queryu, "Hostel");
                string str = "'" + dt.Rows[0]["hname"] + "','" + dt.Rows[0]["htype"] + "','" + dt.Rows[0]["floor"] + "','" + dt.Rows[0]["roomno"] + "','" + dt.Rows[0]["seatno"] + "','" + dt.Rows[0]["roomtype"] + "','Booked','" + Session["Student_RNO"] + "','" + dtb.Rows[0]["Name"] + "','" + dtb.Rows[0]["Semester"] + "','" + branch + "','" + course + "',now(),'" + dtb.Rows[0]["Per_district"] + "','" + Session["Student_RNO"] + "','" + dtb.Rows[0]["Name"] + "#" + Request.UserHostAddress + "','MVC','" + dt.Rows[0]["ctype"] + "','" + dtb.Rows[0]["FatherName"] + "','" + dtb.Rows[0]["MobF"] + "','" + dtb.Rows[0]["MobS"] + "','" + Session["Student_RNO"] + "','" + dtb.Rows[0]["Name"] + "','Student',NOW(),'Student','" + dtb.Rows[0]["Lib_Code"] + "','" + Session["Student_RNO"] + "','" + dt.Rows[0]["session"] + "','" + Session["Details"].ToString().Split('#')[1] + "','" + tag + "','','Student'";
                queryu = "INSERT into hostel.hostel_book_cancel(hname,htype,floor,roomno,seatno,roomtype,`Status`,regno,`Name`,`year`,Branch,course,b_date,district,userid,username,office,ctype,fname,mbnoh,mbnos,event_userid,event_username,event_office,event_date,utype,barcode,univno,`session`,code,tag,MyRemarks,BookingPortal) VALUES(" + str + ")";
                ExecuteMe.DeleteInsertUpdate(queryu, "Hostel");
                //queryu = "insert into hostel_book_cancel(hid,hname, htype, floor, roomno, seatno, roomtype, Status, regno, Name, year, Branch, course, b_date, district, userid, username, office,event_userid,event_username,event_office,event_date,utype,cancel_remark,session) select '0',hname, htype, floor, roomno, seatno, roomtype, Status, regno, Name, year, Branch, course, b_date, district, userid, username, office,'" + userid.Text + "','" + username.Text + "','Employee',now(),'Employee','Booking From Management Seat Booking in ip " + Request.ServerVariables["REMOTE_ADDR"] + " ',session from hostelmaster where hid='" + hid + "'";


                ExecuteMe.DeleteInsertUpdate("INSERT INTO hostelmaster_temp_backup SELECT *,'Auto Booking From Student Portal',NOW(),'" + Request.UserHostAddress + "','Student' FROM hostelmaster_temp WHERE Hid=" + hid + "", "Hostel");
                ExecuteMe.DeleteInsertUpdate("delete from hostelmaster_temp where Univ_Roll='" + Session["Student_RNO"] + "'", "Hostel");
            }

        }


        //Step - 1
        
        public ActionResult Booking(string Roll = "")
        {
            if (!string.IsNullOrEmpty(Roll))
            {
                Export.SessionReAssign(Export.Decrypt(Roll));
            }

            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dtCheck = ExecuteMe.Select("SELECT HostelBookingAllowCampusWise FROM barriers WHERE FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',HostelBookingAllowCampusWise)", "Student");
                if (dtCheck.Rows.Count == 0)
                {
                    return Redirect("/Main/Index");
                }

                ViewBag.Error = "";
                //try
                {
                    //Delete Temporary Data Without Reference No
                    {
                        ExecuteMe.DeleteInsertUpdate("INSERT INTO hostelmaster_temp_backup SELECT *,'Flush By Student',NOW(),'" + Request.UserHostAddress + "','Student' FROM hostelmaster_temp WHERE TransactionRefNo is NULL AND Univ_Roll='" + Session["Student_RNO"] + "'", "Hostel");
                        ExecuteMe.DeleteInsertUpdate("delete from hostelmaster_temp where TransactionRefNo is NULL AND Univ_Roll='" + Session["Student_RNO"] + "'", "Hostel");
                    }

                    ViewBag.AnyPending = "";

                    //Check Already Booked Status
                    if (checkAlreadyBooking())  //If Not Booked Yet
                    {
                        var stuID = (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString());

                        GetMySeaters(stuID, Session["AddType"].ToString());

                        var Balance = 0;
                        var BalanceSes = string.Empty;

                        var prevDues = Export.GetPreviousDues(stuID, Session["AddType"].ToString(), out BalanceSes, out Balance);

                        if (!prevDues)
                        {
                            //Panel To Show And Confirm From User For Last Booking If Available
                            DataTable AnyPending = ExecuteMe.Select("Select regno,hname,floor,roomtype,roomno,seatno,DATE_FORMAT(A.SubmittedOn,'%d.%m.%Y %h:%i %p') 'On',B.`Status` from hostelmaster_temp A, hostelmaster B where TransactionRefNo is NOT NULL And Univ_Roll='" + Session["Student_RNO"] + "' And A.Hid=B.hid", "Hostel");
                            if (AnyPending.Rows.Count > 0)
                            {
                                if (AnyPending.Rows[0]["regno"].ToString() == Session["Student_RNO"].ToString() && AnyPending.Rows[0]["Status"].ToString() == "Booked")
                                {
                                    ExecuteMe.DeleteInsertUpdate("INSERT INTO hostelmaster_temp_backup SELECT *,'Re-Verification Booked',NOW(),'" + Request.UserHostAddress + "','Student' FROM hostelmaster_temp WHERE TransactionRefNo is not NULL AND Univ_Roll='" + Session["Student_RNO"] + "'", "Hostel");
                                    ExecuteMe.DeleteInsertUpdate("delete from hostelmaster_temp where TransactionRefNo is not NULL AND Univ_Roll='" + Session["Student_RNO"] + "'", "Hostel");
                                }
                                else
                                {
                                    ViewBag.AnyPending = AnyPending.Rows[0]["hname"] + "$" + Export.ToTitle(AnyPending.Rows[0]["floor"].ToString()) + "$" + AnyPending.Rows[0]["roomno"] + "$" + AnyPending.Rows[0]["roomtype"] + "$" + AnyPending.Rows[0]["seatno"] + "$" + (AnyPending.Rows[0]["Status"].ToString() == "Vacant" ? "Vacant" : "Processed By Other Student");
                                }
                            }
                        }
                        else
                        {
                            ViewBag.AnyPending = "You Have Dues In Hostel Account For Session `" + BalanceSes + "` of Amount `" + Balance + "` Rs./-" + "<hr/>Clear Previous Dues To Proceed Hostel Booking <a href='/FeeSubmit/FeeSubmit'><span class='badge badge-pill badge-info'>Pay Now</span></a>";
                        }
                    }
                }

            }

            //// Get the ActionDescriptor for the current action
            //var actionDescriptor = ControllerContext.RouteData.GetRequiredString("action");
            //var controllerDescriptor = new ReflectedControllerDescriptor(this.GetType());
            //var action = controllerDescriptor.FindAction(ControllerContext, actionDescriptor);
            //var parameters = new Dictionary<string, object> { { "message", "You have been logged out due to a login from another device." } };
            //// Create the context
            //var context = new ActionExecutingContext(
            //    ControllerContext,
            //    action, // Pass the ActionDescriptor
            //    parameters
            //);
            //var filter = new SessionCheckAttribute();
            //filter.OnActionExecuting(context);

            return View();
        }

        protected bool BookingAllowedOrNot(string StudentID, string AdmitType, string Ses, string Gender, out string MessageCategory, out string Message, out int time)
        {
            MessageCategory = "Not Found";
            Message = "Sorry! Booking Category Not Found";
            time = 0;

            //Hostel Booking New Admission Now Allowed If Not Paid In Academic
            if (System.Web.HttpContext.Current.Session["AddType"].ToString() == "New" && Export.NewAdmissionStopOtherIfAcadNotPaid(System.Web.HttpContext.Current.Session["New_Student_ID"].ToString()) == false)
            {
                MessageCategory = "Hostel Booking";
                Message = "Dear Student, Please Pay Your Academic Fee First To Start Hostel Booking.";
                return false;
            }

            if (Session["AddType"].ToString() == "New")
            {
                if (Export.BarrierStatus("NewHostelAllotment") == false)
                {
                    MessageCategory = "Hostel Booking (Not Open)";
                    Message = "Dear Student, Your Hostel Booking Status Is Not Valid.";
                    return false;
                }
            }
            else
            {

                //Hostel Booking Allowed
                if (Export.BarrierStatus("OldHostelAllotment") == false)
                {
                    MessageCategory = "Hostel Booking (Not Open)";
                    Message = "Dear Student, Your Hostel Booking Status Is Not Valid.";
                    return false;
                }
            }

            //Day Scholar Booking Allowed
            if (Session["AddType"].ToString() != "New")
            {
                DataTable dtH = ExecuteMe.Select("SELECT * FROM hostel.hostelmaster where regno='" + Session["Student_RNO"].ToString() + "' AND `session`=(SELECT PrevSession FROM hostel.current_session)", "Hostel");
                if (dtH.Rows.Count <= 0 && Export.BarrierStatus("DayScholarHostelAllotment") == false)
                {
                    MessageCategory = "Day Scholar Hostel Booking (Not Open)";
                    Message = "Dear Student, Your Hostel Booking Status Is Not Valid.";
                    return false;
                }
            }

            DataTable IsBarred = ExecuteMe.Select("SELECT * FROM barredme WHERE Type='Hostel' And `Status`='Block' AND Student_ID='" + StudentID + "'", "Student");
            if (IsBarred.Rows.Count > 0)
            {
                MessageCategory = "Hostel Booking Barred";
                Message = "Sorry! Your Hostel Booking Account Has Been Blocked. Kindly Contact To Chief Warden/Chief Proctor";
                return false;
            }

            {
                int Amount = 0, InProcessAmount = 0, BD = 0;
                int AnyGroupNo = 0;
                string AdditionalHead = "";
                bool IsCashSubmitted = false;
                GetDepositAmount(StudentID, Session["AddType"].ToString(), out Amount, out InProcessAmount, out BD, out AnyGroupNo, out AdditionalHead, out IsCashSubmitted);

                string WhatToAdd = "0";
                //if (InProcessAmount > 0)
                if (IsCashSubmitted)
                {
                    WhatToAdd = "AddSecond";
                }

                DataTable dt1 = ExecuteMe.Select("Select if(StartOn is NULL,'N',if(DATE_ADD(StartOn,INTERVAL " + WhatToAdd + " SECOND)<now(),'Y','NY')) 'Started',if(EndOn is NULL,'Y',if(EndOn<now(),'E','Y')) 'End', DATE_FORMAT(DATE_ADD(StartOn,INTERVAL " + WhatToAdd + " SECOND),' %d %b, %Y %h:%i:%s %p') 'StartOn', DATE_FORMAT(EndOn,' %d %b, %Y %h:%i %p') 'EndOn',CAST(IF(TIMESTAMPDIFF(SECOND,NOW(),DATE_ADD(StartOn,INTERVAL " + WhatToAdd + " SECOND))<10*60,IF(TIMESTAMPDIFF(SECOND,NOW(),DATE_ADD(StartOn,INTERVAL " + WhatToAdd + " SECOND))>0,TIMESTAMPDIFF(SECOND,NOW(),DATE_ADD(StartOn,INTERVAL " + WhatToAdd + " SECOND)),''),'') as CHAR) 'TimeDiff' from bookingslot where `Session`='" + Ses + "' And AdmitType='" + AdmitType + "' And Gender='" + (Gender.ToUpper() == "FEMALE" ? "Girls" : "Boys") + "'", "Hostel");

                if (dt1.Rows.Count > 0)
                {
                    if (dt1.Rows[0][0].ToString() == "Y" && dt1.Rows[0][1].ToString() == "Y")
                    {
                        MessageCategory = "Ok";
                        Message = "Ok";
                        return true;
                    }
                    else
                    {
                        if (dt1.Rows[0][0].ToString() == "N")
                        {
                            MessageCategory = "Hostel Booking (Not Started)";
                            Message = "Dear Student, Your Hostel Booking Would Be Starting Soon...";
                            return false;
                        }
                        else
                        {
                            if (dt1.Rows[0][0].ToString() == "NY")
                            {

                                if (dt1.Rows[0]["TimeDiff"].ToString() != "")
                                {
                                    time = Convert.ToInt32(dt1.Rows[0]["TimeDiff"].ToString());
                                }
                                MessageCategory = "Hostel Booking ( Not Started )";
                                Message = "Dear Student, Your Hostel Booking Will Be Starting On " + dt1.Rows[0][2].ToString();
                                return false;
                            }
                            else
                            {
                                if (dt1.Rows[0][1].ToString() == "E")
                                {
                                    MessageCategory = "Hostel Booking (Closed)";
                                    Message = "Dear Student, Your Hostel Booking Has Been Closed On " + dt1.Rows[0][3].ToString();
                                    return false;
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageCategory = "Hostel Booking (Not Decided)";
                    Message = "Dear Student, Your Hostel Booking Date Not Decided Yet..";
                    return false;
                }

            }

            return false;
        }


        //Step - 2
        public void GetMySeaters(string StudentID, string Type)
        {
            int TotalAmount = 0;
            int BD = 0;
            int Amount = 0, InProcessAmount = 0;
            int AnyGroupNo = 0;
            string AdditionalHead = "";
            bool IsCashSubmitted = false;
            GetDepositAmount(StudentID, Type, out Amount, out InProcessAmount, out BD, out AnyGroupNo, out AdditionalHead,out IsCashSubmitted);
            TotalAmount = (Amount + InProcessAmount);

            DataTable HostSes = ExecuteMe.Select((Type == "Old" ? "(Select Hostel from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='" + Session["Campus"].ToString().Split('#')[1] + "')" : "(Select '" + Session[Application.LMS.ToString()] + "' as cursession)"), "Fee");

            string ForYear = "", ForSem = "", CourseCode = "", Gender = "", MyAdmitMode = "";
            int CampusCode = 0;
            Export.GetHostelBasicInfo(StudentID, HostSes.Rows[0][0].ToString(), out ForSem, out MyAdmitMode, out CourseCode, out Gender, out CampusCode);
            DataTable MyYear = ExecuteMe.Select("Select MyYear from gla_student_management.semtocourse where Course_Code=" + CourseCode + " And Semester='" + ForSem + "'", "Attendance");
            Dictionary<string, string> BasicData = new Dictionary<string, string>();
            ForYear = ForSem;
            if (MyYear.Rows.Count > 0)
            {
                ForYear = MyYear.Rows[0][0].ToString();
            }

            DataTable HostelBookSes = ExecuteMe.Select("SELECT CurSession FROM current_session", "Hostel");

            BasicData.Add("HostSes", HostSes.Rows[0][0].ToString());
            BasicData.Add("HostBookSes", HostelBookSes.Rows[0][0].ToString());
            BasicData.Add("ForSem", ForSem);
            BasicData.Add("ForYear", ForYear);
            BasicData.Add("CourseCode", CourseCode);
            BasicData.Add("Course", Session["Details"].ToString().Split('#')[1]);

            BasicData.Add("Gender", Gender);
            BasicData.Add("GenderType", (Gender.ToUpper() == "FEMALE" ? "Girls" : "Boys"));
            BasicData.Add("MyAdmitMode", MyAdmitMode);

            BasicData.Add("Deposit", TotalAmount.ToString());
            BasicData.Add("PreviousBalance", BD.ToString());

            string Course = "", Branch = "";
            if (BasicData["Course"].Contains('-'))
            {
                string[] str = BasicData["Course"].Split('-');
                Course = str[0].Trim();
                Branch = str[1].Trim();
            }
            else
            {
                Branch = Course = BasicData["Course"].ToString();

            }
            BasicData.Add("HostCourse", Course);
            BasicData.Add("HostBranch", Branch);

            BasicData.Add("AnyGroupNo", AnyGroupNo.ToString());
            BasicData.Add("AdditionalHead", AdditionalHead);

            Session["BasicData"] = BasicData;

            DataTable Seaters = ExecuteMe.Select("Select IF('" + Session["AddType"].ToString() + "'='Old',(`Full`+`Security`+Extra+Extra1),Col3) 'Fees',SUBSTRING_INDEX(SybType,',',-1) 'Seater',IF(SUBSTRING_INDEX(SybType,',',1)=SUBSTRING_INDEX(SybType,',',-1),'Normal',SUBSTRING_INDEX(SybType,',',1)) 'HostelType' from fee_management.hostelfeestructures A, fee_management.seatermapping B where A.`Session`='" + BasicData["HostSes"] + "' And UPPER(A.Col1)='" + BasicData["Gender"] + "' And AdmMode='" + BasicData["MyAdmitMode"] + "' And A.Course_Code=" + BasicData["CourseCode"] + " And A.Semester='" + BasicData["ForSem"] + "' And A.Col2=B.Type AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',A.CampusCodes) ORDER BY (`Full`+`Security`+Extra+Extra1)", "Fee");
            Dictionary<string, string> SeaterData = new Dictionary<string, string>();

            foreach (DataRow DR in Seaters.Rows)
            {
                SeaterData.Add(DR["Seater"] + "," + DR["HostelType"], DR["Fees"].ToString());
            }

            Session["SeaterData"] = SeaterData;
            Session["LastHosteller"] = "0";


            DataTable LastHostel = ExecuteMe.Select("SELECT * from student_hostel where Student_ID=" + StudentID + " And HostelSession='" + (((Convert.ToInt32(HostSes.Rows[0][0].ToString().Split('-')[0])) - 1) + "-" + ((Convert.ToInt32(HostSes.Rows[0][0].ToString().Split('-')[1])) - 1)) + "'", "Attendance");
            if (LastHostel.Rows.Count > 0)
            {
                Session["LastHosteller"] = "1";
            }
        }
       
       
        [HttpPost]
        public ActionResult GetHostelBasic()
        {
            string MessageCategory = "";
            string Message = "";
            int time = 0;

            if (Session["Student_Name"] == null)
            {
                return Content("Logout");
            }
            List<string> rule = new List<string>();
            DataTable dt = ExecuteMe.Select("SELECT hname,floor,seatno,roomtype,roomno FROM hostel.hostelmaster WHERE regno='" + Session["Student_RNO"].ToString() + "' AND `Status` in ('Booked','Reported') AND `session`=(SELECT CurSession FROM hostel.current_session)", "Hostel");
            List<HostelBasic> list = new List<HostelBasic>();
            List<object> hlist = new List<object>();
            string barred = "No";
            if (dt.Rows.Count > 0)
            {
                list.Add(new HostelBasic
                {
                    BedNo = dt.Rows[0]["seatno"].ToString(),
                    Floor = dt.Rows[0]["floor"].ToString(),
                    HostelName = dt.Rows[0]["hname"].ToString(),
                    RoomType = dt.Rows[0]["roomtype"].ToString(),
                    RoomNO = dt.Rows[0]["roomno"].ToString(),
                });

                MessageCategory = "Ok";
                Message = "Ok";
            }
            else
            {
                Dictionary<string, string> BasicData = Session["BasicData"] as Dictionary<string, string>;
                bool AllowOrNot = BookingAllowedOrNot((Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()), Session["AddType"].ToString(), BasicData["HostSes"], BasicData["Gender"], out MessageCategory, out Message, out time);
                if (AllowOrNot == false)
                {
                    if (MessageCategory == "Hostel Booking Barred")
                    {
                        barred = "Yes";
                    }
                }
                else
                {

                    string Hostels = GetHostelName("", BasicData["HostCourse"], BasicData["HostBranch"], BasicData["ForYear"], BasicData["GenderType"]);
                    bool wasOutSiderPreviosYear = Export.WasOutSideHostellerPreviosYear();
                    bool wasInSiderPreviosYear = Export.WasInSideHostellerPreviosYear();
                    bool getChallanHostelsOnly = Export.ChallanHostelOnly();

                    if (Hostels.Length > 0)
                    {
                        DataTable CourseMaster = ExecuteMe.Select("SELECT ctype1,ctype2,ctype3,ctype4,ctype5 FROM course_master WHERE `year`='" + BasicData["ForYear"] + "' AND htype='" + BasicData["GenderType"] + "' AND Code='" + BasicData["CourseCode"] + "'", "Hostel");
                        if (Hostels.Length >= 0 && CourseMaster.Rows.Count > 0)
                        {

                            string cond = " AND A.`session`='" + BasicData["HostBookSes"] + "' And A.hname in (" + Hostels + ") AND A.ctype IN ('" + CourseMaster.Rows[0]["ctype1"] + "','" + CourseMaster.Rows[0]["ctype2"] + "','" + CourseMaster.Rows[0]["ctype3"] + "','" + CourseMaster.Rows[0]["ctype4"] + "','" + CourseMaster.Rows[0]["ctype5"] + "')";

                            if (wasOutSiderPreviosYear)
                            {
                                cond += " AND A.hname IN (SELECT DISTINCT hname FROM hostels_location) ";

                                //Remove this line after 2025-26 hostel booking
                                DataTable dataTable=ExecuteMe.Select("SELECT * FROM gla_student_management.placementtracker WHERE  Main not IN (SELECT DISTINCT BB.Main from gla_student_management.course BB where Course_Duration=2 AND FIND_IN_SET(101,CampusCodes)) AND  StudentID='"+ Session["Student_ID"].ToString() + "'  AND PlacementSession='2025-26'", "Student");
                                if (dataTable.Rows.Count > 0)
                                {
                                    cond += " AND A.hname NOT IN ('B Tower : Krishna Valley') ";
                                }
                                // End
                            }
                            if (wasInSiderPreviosYear)
                            {
                                cond += " AND A.hname NOT IN (SELECT DISTINCT hname FROM hostels_location) ";
                            }

                            if (Session["AddType"].ToString() != "New" && getChallanHostelsOnly)
                            {
                                string hostel = "", seater = "";
                                Export.GetChallanPaymentHostel(Session["Student_ID"].ToString(), out hostel, out seater);
                                if (!string.IsNullOrWhiteSpace(hostel) && !string.IsNullOrWhiteSpace(seater))
                                {
                                    string roomType = "", ctYpe = "";
                                    Export.IsAllSeatsFilled(hostel, seater, out roomType, out ctYpe);
                                    if (!string.IsNullOrWhiteSpace(roomType) && !string.IsNullOrWhiteSpace(ctYpe))
                                    {
                                        cond += " AND A.hname  ='" + hostel + "' AND A.roomtype='" + roomType + "'  AND  A.ctype ='" + ctYpe + "' ";
                                    }
                                }
                            }

                            string mainQuery = " SELECT DISTINCT A.hname,A.floor,A.roomtype,A.seatno,A.ctype FROM hostelmaster A WHERE A.Status='Vacant' " + cond + " GROUP BY A.hname,A.floor,A.roomtype,A.ctype ORDER BY A.hname,A.floor,A.roomtype";
                            DataTable dtH = ExecuteMe.Select(mainQuery, "Hostel");

                            for (int i = 0; i < dtH.Rows.Count; i++)
                            {
                                string htype = "";

                                if (dtH.Rows[i]["ctype"].ToString() == "AC" || dtH.Rows[i]["ctype"].ToString() == "NAC" || dtH.Rows[i]["ctype"].ToString() == "PRM" || dtH.Rows[i]["ctype"].ToString() == "PRMF")
                                {
                                    htype = dtH.Rows[i]["ctype"].ToString();
                                }
                                else
                                {
                                    htype = "Normal";
                                }
                                hlist.Add(new
                                {
                                    Hostel = dtH.Rows[i]["hname"].ToString(),
                                    Floor = Export.ToTitle(dtH.Rows[i]["floor"].ToString()),
                                    Seater = Export.ToTitle(dtH.Rows[i]["roomtype"].ToString()),
                                    HostelType = htype,
                                    HostelF = true,
                                    HostelTypeF = true,
                                });
                            }

                            DataTable dtR2 = ExecuteMe.Select("SELECT Text FROM  gla_student_management.`othervalues` WHERE Type='Hostel Rule' and SubText='" + BasicData["GenderType"] + "';", "Student");

                            for (int i = 0; i < dtR2.Rows.Count; i++)
                            {
                                rule.Add(dtR2.Rows[i][0].ToString());
                            }
                        }
                        else
                        {
                            MessageCategory = "Hostel Vacancy Closed";
                            Message = "Sorry! Hostel Seats Alloted To Your Course/Branch/Year Has Been Filled";
                        }
                    }
                    else
                    {
                        MessageCategory = "Hostel Vacancy Closed";
                        Message = "Sorry! Hostel Seats Alloted To Your Course/Branch/Year Has Been Filled";
                    }
                }
            }


            return Json(new { list = list, hlist = hlist, rule = rule, barred = barred, MsgCat = MessageCategory, MsgText = Message, time = time }, JsonRequestBehavior.DenyGet);
        }



        // For Hostel Limit Check
        protected string GetHostelName(string HostelName, string Course, string Branch, string MyYear, string GenderType)
        {
            string hostels = "";

            string cond = "";
            if (HostelName != "")
            {
                cond = " And A.hname='" + HostelName + "'";
            }
            Dictionary<string, string> BasicData = Session["BasicData"] as Dictionary<string, string>;

            string AdditionalHead = ""; int AnyGroupNo = 0;
            if (BasicData.ContainsKey("AnyGroupNo"))
            {
                AnyGroupNo = Convert.ToInt32(BasicData["AnyGroupNo"]);
            }
            if (BasicData.ContainsKey("AdditionalHead"))
            {
                AdditionalHead = BasicData["AdditionalHead"];
            }
            string subquery = "";
           
            if (false && AnyGroupNo > 0)
            {
                cond += " and  A.hname IN (SELECT `Name` FROM gla_student_management.hostel_name WHERE HostelGroupNo =" + AnyGroupNo + "  And IFNULL(PaymentGroupNo,'0')!='0' ORDER BY FIELD(Name,'" + AdditionalHead + "' ) DESC,`Name`)";
            }
            
            DataTable HostelSetting = ExecuteMe.Select("Select GROUP_CONCAT(DISTINCT CHAR(39),hname,CHAR(39)) 'Hostel' from (Select A.hname,A.GroupNo,MAX(Seat) 'Seat',SUM(occupied) 'Occupied' from hostelmaster_setting A,(Select DISTINCT hname,GroupNo from hostelmaster_setting where ((course='" + Course + "' or course='All') And (branch='" + Branch + "' or branch='All') And (`year`='" + MyYear + "' or `year`='All')) And htype='" + GenderType + "' And BookingAllowed=1 And (OnlyForHosteller=0 or OnlyForHosteller=" + Session["LastHosteller"] + ") GROUP BY hname,GroupNo ) B where A.hname=B.hname And A.GroupNo=B.GroupNo " + cond + " GROUP BY A.hname,A.GroupNo HAVING  MAX(Seat)>SUM(occupied)) A ", "Hostel");

            if (HostelSetting.Rows.Count > 0 && HostelSetting.Rows[0][0].ToString().Length > 0)
            {
                hostels = HostelSetting.Rows[0][0].ToString();
            }
            return hostels;
        }



        //Step 3 - For Seat Load

        [HttpPost]
        public ActionResult GetHostelSeat(HostelFilter f)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            List<HostelDetails> list = new List<HostelDetails>();
            Dictionary<string, string> BasicData = Session["BasicData"] as Dictionary<string, string>;
            string Hostels = GetHostelName(f.Hostel.Trim(), BasicData["HostCourse"], BasicData["HostBranch"], BasicData["ForYear"], BasicData["GenderType"]);
            string cond = " `Code`='" + BasicData["CourseCode"] + "' and year='" + BasicData["ForYear"] + "' and htype='" + BasicData["GenderType"] + "'";
            DataTable CourseSetting = ExecuteMe.Select("select CONCAT(CHAR(39),ctype1,CHAR(39),',',CHAR(39),ctype2,CHAR(39),',',CHAR(39),ctype3,CHAR(39),',',CHAR(39),ctype4,CHAR(39),',',CHAR(39),ctype5,CHAR(39)) as normal from course_master  where " + cond + ";", "Hostel");


            if (Hostels != "" && CourseSetting.Rows.Count > 0 && CourseSetting.Rows[0][0].ToString().Length > 0)
            {
                string subQ = "";
                if (f.HostelType == "AC" || f.HostelType == "NAC" || f.HostelType == "PRM" || f.HostelType == "PRMF")
                {
                    subQ = " And ctype='" + f.HostelType + "' And ctype in (" + CourseSetting.Rows[0][0].ToString() + ")";
                }
                else
                {
                    subQ = " And ctype not In('AC','NAC','PRM','PRMF') And ctype in (" + CourseSetting.Rows[0][0].ToString() + ")";
                }

                string query = "SELECT hname,floor,roomtype,ctype,hid,roomno,seatno,`Status`,`Name`,`year`,district,CAST(IF(Branch=course,course,CONCAT(course,'-',Branch)) AS CHAR) 'Course' FROM hostelmaster WHERE hname='" + f.Hostel.Trim() + "' AND roomtype='" + f.Seater + "' " + subQ + " AND `session`='" + BasicData["HostBookSes"].ToString() + "' and Status in ('Vacant','Booked') ORDER BY floor,roomno,roomtype";
                DataTable dt = ExecuteMe.Select(query, "Hostel");

                DataTable distinctTable = dt.DefaultView.ToTable(true, "roomno");
                for (int i = 0; i < distinctTable.Rows.Count; i++)
                {
                    HostelDetails hd = new HostelDetails();
                    List<RoomDetails> list2 = new List<RoomDetails>();


                    DataRow[] dr = dt.Select(" roomno='" + Convert.ToInt32(distinctTable.Rows[i]["roomno"].ToString()) + "'");
                    string htype = "";
                    if (dr[0]["ctype"].ToString() == "AC" || dr[0]["ctype"].ToString() == "NAC" || dr[0]["ctype"].ToString() == "PRM" || dr[0]["ctype"].ToString() == "PRMF")
                    {
                        htype = dr[0]["ctype"].ToString();
                    }
                    else
                    {
                        htype = "Normal";
                    }
                    hd.HostelType = htype;

                    hd.Hostel = dr[0]["hname"].ToString();
                    hd.Seater = Export.ToTitle(dr[0]["roomtype"].ToString());
                    hd.Floor = Export.ToTitle(dr[0]["floor"].ToString());
                    hd.RoomNo = dr[0]["roomno"].ToString();

                    int found = 0;
                    for (int j = 0; j < dr.Length; j++)
                    {
                        if (dr[j]["Status"].ToString() == "Vacant")
                        {
                            found++;
                        }
                        list2.Add(new RoomDetails
                        {
                            RoomNo = dr[j]["roomno"].ToString(),
                            SeatNo = dr[j]["seatno"].ToString(),
                            Status = dr[j]["Status"].ToString(),
                            StudentName = dr[j]["Name"].ToString(),
                            Year = dr[j]["year"].ToString(),
                            Course = dr[j]["Course"].ToString(),
                            City = dr[j]["district"].ToString(),
                            hid = dr[j]["hid"].ToString(),
                        });
                    }
                    hd.RoomDetails = list2;
                    if (found != 0)
                    {
                        list.Add(hd);
                    }
                }
            }
            else
            {

            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }


        // Step 4 For Fee Payment / Balance Amount Check
        [HttpPost]
        public ActionResult GetHostelFee(HostelFilter f)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            Dictionary<string, string> BasicData = Session["BasicData"] as Dictionary<string, string>;
            string Hostels = GetHostelName(f.Hostel.Trim(), BasicData["HostCourse"], BasicData["HostBranch"], BasicData["ForYear"], BasicData["GenderType"]);

            if (Hostels.Length > 0)
            {
                Dictionary<string, string> SeaterData = Session["SeaterData"] as Dictionary<string, string>;

                string Key = f.Seater.ToUpper() + "," + f.HostelType;

                if (SeaterData.ContainsKey(Key))
                {
                    int Fee = Convert.ToInt32(SeaterData[f.Seater.ToUpper() + "," + f.HostelType]);
                    int Deposit = Convert.ToInt32(BasicData["Deposit"]);
                    int PrevBal = Convert.ToInt32(BasicData["PreviousBalance"]);
                    int AmountPayable = Fee - (Deposit + (-PrevBal));

                    if (AmountPayable > 0 && Session["AddType"].ToString().ToUpper() == "OLD")
                    {
                        DataTable AllowPartial = ExecuteMe.Select("SELECT HostelPartBook from course_reg where Course_Code=" + BasicData["CourseCode"] + " and Semester='" + BasicData["ForSem"] + "' And HostelPartBook>0 " + Export.EmbedCampusCodeAndSubSession(), "Attendance");
                        if (AllowPartial.Rows.Count > 0)
                        {
                            AmountPayable = (Fee / 2) - (Deposit + (-PrevBal));
                        }
                    }

                    return Content(Fee + "$" + Deposit + "$" + PrevBal + "$" + AmountPayable);
                }
                else
                {
                    return Content("Sorry !! Fee Not Decided For Your Course/Branch/Year For Selected Seater Type.");
                }
            }
            else
            {
                return Content("Sorry !! Hostel Seats Alloted To Your Course/Branch/Year Has Been Filled");
            }
        }

        protected string nextsemFn(string CourseCode, string mySem, string Id)
        {
            string q = "select * from fee_management.current_fee_session where Extra!=Hostel and AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='" + Session["Campus"].ToString().Split('#')[1] + "'";
            DataTable dt211 = ExecuteMe.Select(q, "Student");
            if (dt211.Rows.Count > 0)
            {
                q = "Select * from gla_student_management.student_master A, (Select Hostel from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='" + Session["Campus"].ToString().Split('#')[1] + "') B where A.`Session`=B.Hostel And A.Student_ID='" + Id + "'";
                DataTable dt21111_ = ExecuteMe.Select(q, "Student");
                if (dt21111_.Rows.Count <= 0)
                {
                    q = "select Semester from semtocourse where Course_Code=" + CourseCode + " And Semester>'" + mySem + "' order by MyYearNum,Semester LIMIT 1";
                    DataTable dt21111 = ExecuteMe.Select(q, "Student");
                    if (dt21111.Rows.Count > 0)
                    {
                        return dt21111.Rows[0][0].ToString();
                    }
                    else
                    {
                        return "PO";
                    }
                }
            }
            return "";
        }


        // Step 5 Open For Balance Payment & Re Verification
        public ActionResult PayNow(HostelFilter f)
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Logout");
            }
            try
            {
                DataTable AlreadyBooked = ExecuteMe.Select("SELECT * FROM hostelmaster WHERE hid='" + f.hid + "' And `Status`='Vacant'", "Hostel");
                if (AlreadyBooked.Rows.Count <= 0)
                {
                    return Content("Sorry! Selected Room/Seat is Already Processed By Another Candidate. Please Select Another Room/Seat..");
                }
                else
                {
                    DataTable UnderProcess = ExecuteMe.Select("SELECT * FROM hostelmaster_temp WHERE Hid='" + f.hid + "'", "Hostel");
                    if (UnderProcess.Rows.Count <= 0)
                    {
                        Dictionary<string, string> BasicData = Session["BasicData"] as Dictionary<string, string>;
                        string Hostels = GetHostelName(f.Hostel.Trim(), BasicData["HostCourse"], BasicData["HostBranch"], BasicData["ForYear"], BasicData["GenderType"]);

                        if (Hostels.Length > 0)
                        {
                            Dictionary<string, string> SeaterData = Session["SeaterData"] as Dictionary<string, string>;

                            if (SeaterData.ContainsKey(f.Seater.ToUpper() + "," + f.HostelType))
                            {
                                int Fee = Convert.ToInt32(SeaterData[f.Seater.ToUpper() + "," + f.HostelType]);
                                int Deposit = Convert.ToInt32(BasicData["Deposit"]);
                                int PrevBal = Convert.ToInt32(BasicData["PreviousBalance"]);
                                int AmountPayable = Fee - (Deposit + (-PrevBal));

                                if (AmountPayable > 0 && Session["AddType"].ToString().ToUpper() == "OLD")
                                {
                                    DataTable AllowPartial = ExecuteMe.Select("SELECT HostelPartBook from course_reg where Course_Code=" + BasicData["CourseCode"] + " and Semester='" + BasicData["ForSem"] + "' And HostelPartBook>0 " + Export.EmbedCampusCodeAndSubSession(), "Attendance");
                                    if (AllowPartial.Rows.Count > 0)
                                    {
                                        AmountPayable = (Fee / 2) - (Deposit + (-PrevBal));
                                    }
                                }

                                string seater = "No";
                                if (f.Seater.Trim().ToUpper() == "1-SEATER")
                                {
                                    seater = "Single";
                                }
                                else if (f.Seater.Trim().ToUpper() == "2-SEATER")
                                {
                                    seater = "Double";
                                }
                                else if (f.Seater.Trim().ToUpper() == "3-SEATER" || f.Seater.Trim().ToUpper() == "4-SEATER" || f.Seater.Trim().ToUpper() == "5-SEATER")
                                {
                                    seater = "Triple";
                                }
                                if (f.HostelType.Trim().ToUpper() == "AC" || f.HostelType.Trim().ToUpper() == "NAC" || f.HostelType.Trim().ToUpper() == "PRM" || f.HostelType.Trim().ToUpper() == "PRMF")
                                {
                                    seater = f.HostelType.Trim().ToUpper() + "(" + seater + ")";
                                }

                                string Baseurl = "";
                                DataTable dt31 = Session["Base"] as DataTable;
                                DataRow[] DRS = dt31.Select("Tag='Secure Payment'");
                                if (DRS.Length > 0)
                                {
                                    Baseurl = DRS[0]["Site"].ToString();
                                }
                                string tempId = "0";

                                DataTable dtReCheck = ExecuteMe.Select("SELECT * FROM hostel.hostelmaster WHERE `session`=(SELECT CurSession FROM current_session) AND hid='" + f.hid + "' AND `Status`='Vacant'", "Hostel");
                                if (dtReCheck.Rows.Count > 0)
                                {
                                    ExecuteMe.DeleteInsertUpdate("insert into hostelmaster_temp (Hid,Univ_Roll,Name,SubmittedOn,SubmitedFrom,Student_ID,HostCourse,HostBranch,HostYear,HostGenderType,HostSes,HostCourseCode,HostSem,HostGender,HostSeater) values('" + f.hid + "','" + Session["Student_RNO"] + "','" + Session["Student_Name"] + "',now(),'" + Request.UserHostAddress + "','" + (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()) + "','" + BasicData["HostCourse"] + "','" + BasicData["HostBranch"] + "','" + BasicData["ForYear"] + "','" + BasicData["GenderType"] + "','" + BasicData["HostSes"] + "','" + BasicData["CourseCode"] + "','" + BasicData["ForSem"] + "','" + BasicData["Gender"] + "','" + seater + "')", "Hostel");
                                    DataTable dtId = ExecuteMe.Select("select Id from hostelmaster_temp where Univ_Roll='" + Session["Student_RNO"].ToString() + "' ORDER BY Id desc limit 1", "Hostel");
                                    tempId = dtId.Rows[0][0].ToString();

                                    int Security = 0, Fine = 0, Alumni = 0;
                                    string PaymentPart = "Full";
                                    DataTable dtFinalHost = ExecuteMe.Select("SELECT PaymentGroupNo,HostelGroupNo FROM gla_student_management.hostel_name WHERE `Name`='" + f.Hostel.Trim() + "'  And IFNULL(PaymentGroupNo,'0')!='0'", "Student");
                                    if (dtFinalHost.Rows.Count > 0)
                                    {
                                        Session["Redirect"] = "Hostel Fee Processing Request#Hostel#Booking#" + Session["Student_RNO"].ToString();
                                        string clubvalue = "Old$" + BasicData["ForSem"] + "|" + (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()) + "|Hostel|" + BasicData["HostBookSes"] + "|" + AmountPayable + "|" + AmountPayable + "|" + Security + "|" + Fine + "|Late Reg Fine" + "|" + PaymentPart + "|" + seater + "|" + (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()) + "|" + Alumni + "|0|0";
                                        string otherParam = "HostelId@" + f.hid + "|HostelBookingId@" + tempId + "|Block@DD,Cheque,Cash";
                                        otherParam += "|OtherLinkedMode@Unique Grouping|OtherUniqueNo@" + dtFinalHost.Rows[0]["HostelGroupNo"].ToString() + "|OtherSubUniqueNo@-1|OtherUniqueNoText@" + f.Hostel.Trim() + "|PaymentGroupNo@" + dtFinalHost.Rows[0]["PaymentGroupNo"].ToString();
                                        return Content("Ok: " + Baseurl + "?MyRequest=" + HttpUtility.HtmlEncode(Export.Encrypt(clubvalue)) + "&OtherData=" + HttpUtility.HtmlEncode(Export.Encrypt(otherParam)));
                                    }
                                    else
                                    {
                                        return Content("Sorry! Selected Hostel Payment Not Allowed.");
                                    }
                                }
                                else
                                {
                                    return Content("Sorry! Selected Room/Seat is Already Processed By Another Candidate. Please Select Another Room/Seat.");
                                }
                            }
                            else
                            {
                                return Content("Sorry! Fee Not Decided For Your Course/Branch/Year For Selected Seater Type.");
                            }
                        }
                        else
                        {
                            return Content("Sorry! Hostel Seats Alloted To Your Course/Branch/Year Has Been Filled");
                        }
                    }
                    else
                    {
                        return Content("Sorry! Selected Room/Seat is Already Processed By Another Candidate. Please Select Another Room/Seat.");
                    }
                }
            }
            catch (Exception ex)
            {
                return Content("Sorry! Error During Payment");
            }

        }

        [HttpPost]
        public ActionResult deleteTempRecord()
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Logout");
            }
            ExecuteMe.DeleteInsertUpdate("INSERT INTO hostelmaster_temp_backup SELECT *,'Deleted Because Pending Trancastion',NOW(),'" + Request.UserHostAddress + "','Student' FROM hostelmaster_temp WHERE TransactionRefNo is not NULL AND Univ_Roll='" + Session["Student_RNO"] + "'", "Hostel");
            ExecuteMe.DeleteInsertUpdate("delete from hostelmaster_temp where TransactionRefNo is not NULL AND Univ_Roll='" + Session["Student_RNO"] + "'", "Hostel");
            return Content("Your Request Is Proceed Successfully");
        }

        [HttpPost]
        public ActionResult GetWait()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<object> hlist = new List<object>();
            List<PayWait> wlist = new List<PayWait>();
            DataTable dtw = ExecuteMe.Select("SELECT * FROM hostel_waiting WHERE RollNo='" + Session["Student_RNO"].ToString() + "' and Display='Yes'", "Hostel");
            if (dtw.Rows.Count > 0)
            {
                for (int i = 0; i < dtw.Rows.Count; i++)
                {
                    wlist.Add(new PayWait
                    {
                        hostel = dtw.Rows[i]["Hostel"].ToString(),
                        type = dtw.Rows[i]["HostelType"].ToString(),
                        floor = dtw.Rows[i]["Floor"].ToString(),
                        seater = dtw.Rows[i]["Seater"].ToString(),
                        price = dtw.Rows[i]["Amount"].ToString(),
                    });
                }
            }
            else
            {
                string tag = Session["Details"].ToString().Split('#')[1];
                string course = "", branch = "";
                if (tag.Contains('-'))
                {
                    if (tag == "MBA - FB")
                    {
                        course = tag;
                        branch = tag;
                    }
                    else
                    {
                        string[] str = tag.Split('-');
                        course = str[0].Trim();
                        branch = str[1].Trim();
                    }
                }
                else
                {
                    course = tag;
                    branch = tag;
                }
                DataTable dtR = ExecuteMe.Select("SELECT Semester,IF(Gender='FEMALE','Girls','Boys') 'Gender' FROM gla_student_management.registrations WHERE RNo='" + Session["Student_RNO"] + "'", "Student");
                DataTable dtcm = ExecuteMe.Select("SELECT ctype1,ctype2,ctype3,ctype4,ctype5 FROM course_master WHERE `year`='" + dtR.Rows[0][0] + "' AND htype='" + dtR.Rows[0][1] + "' AND Code='" + Session["Details"].ToString().Split('#')[3] + "'", "Hostel");
                if (dtcm.Rows.Count > 0)
                {
                    DataTable dtSes = ExecuteMe.Select("SELECT CurSession FROM current_session", "Hostel");
                    string ctype = "'" + dtcm.Rows[0]["ctype1"] + "','" + dtcm.Rows[0]["ctype2"] + "','" + dtcm.Rows[0]["ctype3"] + "','" + dtcm.Rows[0]["ctype4"] + "','" + dtcm.Rows[0]["ctype5"] + "'";
                    DataTable dtH = ExecuteMe.Select("SELECT DISTINCT A.hname,A.floor,A.roomtype,A.seatno,A.ctype FROM hostelmaster A, (SELECT DISTINCT hname FROM `hostelmaster_setting` WHERE `year`='" + dtR.Rows[0][0] + "' AND htype='" + dtR.Rows[0][1] + "' AND (course='" + course + "' OR course='All') AND (branch='All' OR branch='" + branch + "')) B WHERE A.hname=B.hname  AND A.ctype IN (" + ctype + ")  AND `session`='" + dtSes.Rows[0][0] + "' AND A.hname NOT IN (SELECT DISTINCT A.hname FROM hostelmaster A WHERE A.hname=B.hname AND A.`Status`='Vacant'  AND A.ctype IN (" + ctype + ")  AND `session`='" + dtSes.Rows[0][0] + "')  GROUP BY A.hname,A.floor,A.roomtype,A.ctype ORDER BY A.hname,A.floor,A.roomtype", "Hostel");
                    for (int i = 0; i < dtH.Rows.Count; i++)
                    {
                        string htype = "";
                        if (dtH.Rows[i]["ctype"].ToString() == "AC" || dtH.Rows[i]["ctype"].ToString() == "NAC" || dtH.Rows[i]["ctype"].ToString() == "PRM" || dtH.Rows[i]["ctype"].ToString() == "PRMF")
                        {
                            htype = dtH.Rows[i]["ctype"].ToString();
                        }
                        else
                        {
                            htype = "Normal";
                        }
                        hlist.Add(new
                        {
                            Hostel = dtH.Rows[i]["hname"].ToString(),
                            Floor = Export.ToTitle(dtH.Rows[i]["floor"].ToString()),
                            Seater = Export.ToTitle(dtH.Rows[i]["roomtype"].ToString()),
                            HostelType = htype,
                            HostelF = true,
                            HostelTypeF = true,
                        });
                    }
                }
            }
            return Json(new { list = hlist, waitlist = wlist }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult PayWaitHostel(List<PayWait> pw)
        {
            try
            {
                string seat = "", tp = ""; int price = 0;
                for (int i = 0; i < pw.Count; i++)
                {
                    ExecuteMe.DeleteInsertUpdate("INSERT INTO hostel_waiting(Preference,RollNo,Hostel,HostelType,Floor,Seater,Amount,SubmitedOn,SubmitedFrom) VALUES('" + (i + 1) + "','" + Session["Student_RNO"].ToString() + "','" + pw[i].hostel + "','" + pw[i].type + "','" + pw[i].floor + "','" + pw[i].seater + "','" + pw[i].price + "',now(),'" + Request.UserHostAddress + "')", "Hostel");
                    if (Convert.ToInt32(pw[i].price) > price)
                    {
                        price = Convert.ToInt32(pw[i].price);
                        seat = pw[i].seater;
                        tp = pw[i].type;
                    }
                }

                string FeeFor, Ses = "", tot = "0", tut = "0", sec = "0", pmode = "Full", cat = "", alumni = "0", t6 = "0", t7 = "0", nextsem = "", fine = "0", senbch = "", t8 = "0";
                DataTable dt = ExecuteMe.Select("SELECT Hostel FROM current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='" + Session["Campus"].ToString().Split('#')[1] + "'", "Fee");
                Ses = dt.Rows[0][0].ToString();
                if (Session["Student_Name"] == null)
                {
                    return null;
                }
                string seater = "";
                if (seat.Trim().ToUpper() == "1-SEATER")
                {
                    seater = "Single";
                }
                else if (seat.Trim().ToUpper() == "2-SEATER")
                {
                    seater = "Double";
                }
                else if (seat.Trim().ToUpper() == "3-SEATER" || seat.Trim().ToUpper() == "4-SEATER" || seat.Trim().ToUpper() == "5-SEATER")
                {
                    seater = "Triple";
                }
                if (tp.Trim().ToUpper() == "AC" || tp.Trim().ToUpper() == "NAC" || tp.Trim().ToUpper() == "PRM" || tp.Trim().ToUpper() == "PRMF")
                {
                    seater = tp.Trim().ToUpper() + "(" + seater + ")";
                }

                string[] str = Session["Details"].ToString().Split('#');
                FeeFor = "Hostel";
                tot = price.ToString();
                tut = price.ToString();
                string nextsemester = nextsemFn(str[3], str[2], (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()));
                if (nextsemester == "")
                {
                    nextsem = str[2];
                }
                else
                {
                    nextsem = nextsemester;

                }

                string Baseurl = "";
                DataTable dt31 = Session["Base"] as DataTable;
                DataRow[] DRS = dt31.Select("Tag='Secure Payment'");
                if (DRS.Length > 0)
                {
                    Baseurl = DRS[0]["Site"].ToString();
                }
                cat = seater;
                Session["Redirect"] = "Hostel Fee Processing Request#FeeSubmit#FeeSubmit#" + Session["Student_RNO"].ToString();
                string clubvalue = "Old$" + nextsem + senbch + "|" + (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()) + "|" + FeeFor + "|" + Ses + "|" + tot + "|" + tut + "|" + sec + "|" + fine + "|Late Reg Fine" + "|" + pmode + "|" + cat + "|" + (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()) + "|" + alumni + "|" + t6 + "|" + t7;
                return Content("Ok: " + Baseurl + "?MyRequest=" + HttpUtility.HtmlEncode(Export.Encrypt(clubvalue)));

            }
            catch (Exception ex)
            {
                return Content("Sorry! Error During Payment");
            }

        }


        protected void UpdateHostelSetting(string Hostel, string Course, string Branch, string GenderType, string Year, string PlusOrMinus)
        {
            if (PlusOrMinus == "+")
            {
                ExecuteMe.DeleteInsertUpdate("update (Select A.hname,GroupNo from (Select A.hname,A.GroupNo,MAX(Seat) 'Seat',SUM(occupied) 'Occupied' from hostelmaster_setting A,(Select DISTINCT hname,GroupNo from hostelmaster_setting where ((course='" + Course + "' or course='All') And (branch='" + Branch + "' or branch='All') And (`year`='" + Year + "' or `year`='All')) And htype='" + GenderType + "' GROUP BY hname,GroupNo ) B where A.hname=B.hname And A.GroupNo=B.GroupNo And A.hname='" + Hostel + "' GROUP BY A.hname,A.GroupNo HAVING  MAX(Seat)>SUM(occupied)) A ORDER BY A.GroupNo DESC LIMIT 1) A,hostelmaster_setting B set occupied=occupied" + PlusOrMinus + "1 where A.hname=B.hname And A.GroupNo=B.GroupNo And ((course='" + Course + "' or course='All') And (branch='" + Branch + "' or branch='All') And (`year`='" + Year + "' or `year`='All')) And htype='" + GenderType + "';", "Hostel");
            }
            if (PlusOrMinus == "-")
            {
                ExecuteMe.DeleteInsertUpdate("update (Select DISTINCT id,hname,GroupNo from hostelmaster_setting where ((course='" + Course + "' or course='All') And (branch='" + Branch + "' or branch='All') And (`year`='" + Year + "' or `year`='All')) And htype='" + GenderType + "' And hname='" + Hostel + "' And occupied>0 ORDER BY GroupNo LIMIT 1) A, hostelmaster_setting B set occupied=occupied-1 where A.id=B.id;", "Hostel");
            }
        }


        // Step 5 Re Verification & Open For Direct Booking If Already Paid
        [HttpPost]
        public ActionResult BookHostelOffline(HostelFilter f)
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Logout");
            }


            DataTable AlreadyBooked = ExecuteMe.Select("SELECT hname FROM hostelmaster WHERE hid='" + f.hid + "' And `Status`='Vacant'", "Hostel");
            if (AlreadyBooked.Rows.Count > 0)
            {
                DataTable UnderProcess = ExecuteMe.Select("SELECT * FROM hostelmaster_temp WHERE Hid='" + f.hid + "'", "Hostel");
                if (UnderProcess.Rows.Count <= 0)
                {
                    Dictionary<string, string> BasicData = Session["BasicData"] as Dictionary<string, string>;

                    string Hostels = GetHostelName(f.Hostel.Trim(), BasicData["HostCourse"], BasicData["HostBranch"], BasicData["ForYear"], BasicData["GenderType"]);

                    if (Hostels.Length > 0)
                    {
                        Dictionary<string, string> SeaterData = Session["SeaterData"] as Dictionary<string, string>;

                        if (SeaterData.ContainsKey(f.Seater.ToUpper() + "," + f.HostelType))
                        {
                            int Fee = Convert.ToInt32(SeaterData[f.Seater.ToUpper() + "," + f.HostelType]);
                            int Deposit = Convert.ToInt32(BasicData["Deposit"]);
                            int PrevBal = Convert.ToInt32(BasicData["PreviousBalance"]);
                            int AmountPayable = Fee - (Deposit + (-PrevBal));

                            if (AmountPayable > 0 && Session["AddType"].ToString().ToUpper() == "OLD")
                            {
                                DataTable AllowPartial = ExecuteMe.Select("SELECT HostelPartBook from course_reg where Course_Code=" + BasicData["CourseCode"] + " and Semester='" + BasicData["ForSem"] + "' And HostelPartBook>0 " + Export.EmbedCampusCodeAndSubSession() + "", "Attendance");
                                if (AllowPartial.Rows.Count > 0)
                                {
                                    AmountPayable = (Fee / 2) - (Deposit + (-PrevBal));
                                }
                            }

                            if (AmountPayable <= 0)
                            {
                                if (checkAlreadyBooking())
                                {
                                    DataTable dtReCheck = ExecuteMe.Select("SELECT * FROM hostel.hostelmaster WHERE `session`=(SELECT CurSession FROM current_session) AND hid='" + f.hid + "' AND `Status`='Vacant'", "Hostel");
                                    if (dtReCheck.Rows.Count > 0)
                                    {
                                        ExecuteMe.DeleteInsertUpdate("update hostel.hostelmaster set b_date=now(),MyRemarks='Booking Done From Student Portal',BookingPortal='Student Portal Booking',`Status`='Booked',regno='" + Session["Student_RNO"] + "',userid='" + Session["Student_RNO"] + "',`Name`='" + Session["Student_Name"].ToString() + "',username='" + Session["Student_Name"].ToString() + "#" + Request.UserHostAddress + "',office='Student' where hid = '" + f.hid + "' And `session`='" + BasicData["HostBookSes"] + "'", "Attendance");
                                        ExecuteMe.DeleteInsertUpdate("update hostel.hostelmaster A, gla_student_management.registrations B set A.barcode=B.MyLibCode,A.district=B.MDistrict,A.univno=B.RNo,A.regno='" + Session["Student_RNO"] + "',A.`Name`=B.`Name`,A.fname=B.FatherName,A.studenttype='Old',A.`year`='" + BasicData["ForYear"].ToString() + "',A.Branch=TRIM(IF(B.Course like '%-%',SUBSTRING_INDEX(B.Course,'-',-1),B.Course)),A.Course=TRIM(IF(B.Course like '%-%',SUBSTRING_INDEX(B.Course,'-',1),B.Course)),A.gender=B.Gender,A.mbnoh=B.MobF,A.mbnos=B.MobS,A.glaregno=B.GLARegNo,A.code=B.MyCourseCode,A.tag=B.Course,A.glaregupdatestatus=1,A.glaemail=B.MEmail where A.hid = '" + f.hid + "' And A.`session`='" + BasicData["HostBookSes"] + "' And B.ID=" + (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()) + ";", "Attendance");
                                        ExecuteMe.DeleteInsertUpdate("insert into hostel.hostel_book_cancel (hid,hname, htype, floor, roomno, seatno, roomtype, Status, regno, Name, year, Branch, course, b_date, district, userid, username, office,event_userid,event_username,event_office,event_date,utype,cancel_remark,`session`,MyRemarks,BookingPortal,code,tag) select '0',hname, htype, floor, roomno, seatno, roomtype, Status, regno, Name, year, Branch, course, b_date, district, userid, username, office,'Auto Booking','Auto Booking','Employee',now(),'Employee','Booking From Management Seat Booking in ip " + Request.UserHostAddress + " ',`session`,MyRemarks,BookingPortal,code,tag from hostel.hostelmaster where hid='" + f.hid + "';", "Attendance");
                                        UpdateHostelSetting(AlreadyBooked.Rows[0]["hname"].ToString(), BasicData["HostCourse"], BasicData["HostBranch"], BasicData["GenderType"], BasicData["ForYear"], "+");
                                        string seater = "No";
                                        if (f.Seater.Trim().ToUpper() == "1-SEATER")
                                        {
                                            seater = "Single";
                                        }
                                        else if (f.Seater.Trim().ToUpper() == "2-SEATER")
                                        {
                                            seater = "Double";
                                        }
                                        else if (f.Seater.Trim().ToUpper() == "3-SEATER" || f.Seater.Trim().ToUpper() == "4-SEATER" || f.Seater.Trim().ToUpper() == "5-SEATER")
                                        {
                                            seater = "Triple";
                                        }
                                        if (f.HostelType.Trim().ToUpper() == "AC" || f.HostelType.Trim().ToUpper() == "NAC" || f.HostelType.Trim().ToUpper() == "PRM" || f.HostelType.Trim().ToUpper() == "PRMF")
                                        {
                                            seater = f.HostelType.Trim().ToUpper() + "(" + seater + ")";
                                        }
                                        //Fee Update As Per Seater
                                        {
                                            MySqlCommand mc = new MySqlCommand("CreateUpdateStudentSeaterFee", ExecuteMe.MyConnectionString("Fee"));
                                            mc.CommandTimeout = 12000;
                                            mc.CommandType = CommandType.StoredProcedure;
                                            mc.Parameters.AddWithValue("HostStudentID", (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()));
                                            mc.Parameters.AddWithValue("HostSes", BasicData["HostSes"].ToString());
                                            mc.Parameters.AddWithValue("HostSem", BasicData["ForSem"].ToString());
                                            mc.Parameters.AddWithValue("HostSeater", seater);
                                            mc.Parameters.AddWithValue("HostGender", BasicData["Gender"].ToString());
                                            mc.Parameters.AddWithValue("HostCourseCode", BasicData["CourseCode"].ToString());
                                            MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                                            DataSet dtuu1 = new DataSet();
                                            dauu1.Fill(dtuu1);
                                        }

                                        return Content("Congratulation! Your Selected Hostel/Room/Seat Booked Successfully");
                                    }
                                    else
                                    {
                                        return Content("Sorry! Selected Room/Seat is Already Processed By Another Candidate. Please Select Another Room/Seat..");
                                    }
                                }
                                else
                                {
                                    return Content("Sorry! You Have Already Booked Another Room.");
                                }
                            }
                            else
                            {
                                return Content("Sorry! You Have Not Deposited Complete Fees For The Selected Seat");
                            }
                        }
                        else
                        {
                            return Content("Sorry! Fee Not Decided For Your Course/Branch/Year For Selected Seater Type.");
                        }
                    }
                    else
                    {
                        return Content("Sorry! Hostel Seats Alloted To Your Course/Branch/Year Has Been Filled");
                    }
                }
                else
                {
                    return Content("Sorry! Selected Room/Seat is Already Processed By Another Candidate. Please Select Another Room/Seat.");
                }

            }
            else
            {
                return Content("Sorry! Selected Room/Seat is Already Processed By Another Candidate. Please Select Another Room/Seat..");
            }


        }

        public ActionResult HostelRegistration()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT * FROM hostel_inventory_issued_return_student WHERE Univroll='" + Session["Student_RNO"] + "' AND `Session`=(SELECT CurSession FROM hostel.current_session)", "HostelR");
                if (dt.Rows.Count > 0)
                {
                    ViewBag.FLAG = "Yes";
                }
                else
                {
                    ViewBag.FLAG = "No";
                }
                return View();
            }
        }



        [HttpPost]
        public JsonResult GetReceivedItems()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            List<HostelItem> list = new List<HostelItem>();
            List<string> rule = new List<string>();
            //string sid = (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString());
            //DataTable dtReg = ExecuteMe.Select("SELECT Semester,IF(gender='MALE','Boys','Girls') 'gender' FROM registrations WHERE ID='" + sid +"'", "Student");
            DataTable dtReg = ExecuteMe.Select("SELECT `year`,htype 'gender' FROM hostel.hostelmaster WHERE regno='" + Session["Student_RNO"] + "' AND `Status` IN('Booked','Reported')  AND `session`=(SELECT DataTransferSession FROM hostel.current_session)", "Student");
            if (dtReg.Rows.Count > 0)
            {
                DataTable dt = ExecuteMe.Select("SELECT ItemName FROM `hostel_inventory_item` WHERE `Year`='" + dtReg.Rows[0][0] + "' ORDER BY ItemName;", "HostelR");
                foreach (DataRow item in dt.Rows)
                {
                    list.Add(new HostelItem
                    {
                        Item = item["ItemName"].ToString(),
                        Sel = true,
                    });
                }

                DataTable dtR2 = ExecuteMe.Select("SELECT Text FROM  gla_student_management.`othervalues` WHERE Type='Hostel Rule' and SubText='" + dtReg.Rows[0]["gender"] + "'", "Student");
                for (int i = 0; i < dtR2.Rows.Count; i++)
                {
                    rule.Add(dtR2.Rows[i][0].ToString());
                }
            }

            return Json(new { list, rule }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ContentResult RegisterInHostel(List<HostelItem> mat)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                string sub = "";
                for (int i = 0; i < mat.Count; i++)
                {
                    if (mat[i].Sel == true)
                    {
                        sub += "((SELECT CurSession FROM hostel.current_session),'" + Session["Student_RNO"] + "','" + Session["Student_Name"] + "','" + mat[i].Item + "','1','" + Session["Student_RNO"] + "',now(),'" + Request.UserHostAddress + "','Self','Issued',now(),'" + (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()) + "','" + Request.UserHostAddress + "'),";
                    }
                }
                string query = "INSERT INTO hostel_inventory_issued_return_student(`Session`,Univroll,`Name`,ItemName,Quantity,IssuedBy,IssuedOn,IssuedIp,IssuedRemarks,IssuedStatus,ReceivedOn,ReceivedId,ReceivedIp) VALUES " + sub.Substring(0, sub.Length - 1) + "";
                ExecuteMe.DeleteInsertUpdate(query, "HostelR");
                return Content("You Are Successfully Registered In Hostel");
            }
            catch (Exception ex) { return Content("Sorry !! Something went wrong. Please try after some times"); }

        }

        public ActionResult SportIssueIndent()
        {

            if (Session["Student_Name"] == null || Session["Details"].ToString().Split('#')[2] == "PO")
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        [HttpPost]
        public JsonResult GetQuantity()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<object> item = new List<object>();
            string alItems = "";
            string returnStep = "Not Enter";
            DataTable dtCheck = ExecuteMe.Select("SELECT GROUP_CONCAT(DISTINCT itemname,'( Quantity - ',RequestQty,' )' SEPARATOR ',') FROM purchase.student_issue_masterdetail WHERE univroll='" + Session["Student_RNO"] + "' AND issuedquantity!=(returnedquantity+daimagequantity+lostquantity) GROUP BY itemid", "HostelR");
            DataTable dtHeadSt = ExecuteMe.Select("SELECT HeadStatus,DATE_FORMAT(RequestDate,'%d.%m.%Y') FROM purchase.student_issue_masterdetail WHERE univroll='" + Session["Student_RNO"] + "' ORDER BY id DESC LIMIT 1", "HostelR");
            if (dtCheck.Rows.Count > 0)
            {
                returnStep = "1";
                alItems = "Please Retured `" + dtCheck.Rows[0][0].ToString() + "` First ,Before New Request.";
                return Json(new { item, alItems, returnStep }, JsonRequestBehavior.DenyGet);
            }
            else if (dtHeadSt.Rows.Count > 0 && dtHeadSt.Rows[0][0].ToString().Equals("Pending"))
            {
                returnStep = "2";
                alItems = "Please Wait For New Indent Request Because Your Previous Request (" + dtHeadSt.Rows[0][1].ToString() + ") Still Pending ";
                return Json(new { item, alItems, returnStep }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                returnStep = "3";
                DataTable dt = ExecuteMe.Select("SELECT id,CAST(CONCAT(item_name,' (',IF((item_make='-' OR item_make='NA' OR item_make='' OR item_make='=='),'',CONCAT('Make - ',item_make)),IF((size='-' OR size='NA' OR size=''),'',CONCAT(',Size - ',size)),')') AS CHAR) 'Item',item_qty,item_code,categ_code,unit,item_name FROM purchase.stock_master_studentsports WHERE `status`='Update' AND item_qty>0 ORDER BY item_name", "HostelR");
                foreach (DataRow i in dt.Rows)
                {
                    item.Add(new
                    {
                        Text = i["Item"],
                        Id = i["id"],
                        Qty = i["item_qty"],
                        code = i["item_code"],
                        category = i["categ_code"],
                        unit = i["unit"],
                        name = i["item_name"]
                    });
                }
                return Json(new { item, alItems, returnStep }, JsonRequestBehavior.DenyGet);
            }
        }
        [HttpPost]
        public ContentResult SubmitSportIndent(List<SportIndent> pp)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                string str = "SELECT latefine FROM purchase.student_issue_masterdetail WHERE   latefine!=0 and FineStatus='Pending' and univroll=" + Session["Student_RNO"] + ";";
                DataTable dt = ExecuteMe.Select(str, "HostelR");
                if (dt.Rows.Count > 0)
                {
                    return Content("Sorry !! Please Pay Previous Rs. " + dt.Rows[0][0].ToString() + "/- Late Fine Then You Can Apply For New Item.");
                }
                str = "SELECT latefine FROM purchase.student_issue_masterdetail WHERE   latefine!=0 and FineStatus='Approved' and univroll=" + Session["Student_RNO"] + ";";
                dt = ExecuteMe.Select(str, "HostelR");
                if (dt.Rows.Count >= 2)
                {
                    return Content("Sorry !! You cannot apply for a new item because your performance in returning items has not been satisfactory.");
                }

                string refquery = "Select IFNULL(CAST(MAX(ReferenceNo)+1 as CHAR),CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'0001')) 'Id' from purchase.student_issue_masterdetail where ReferenceNo like CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'%');";
                DataTable dtRef = ExecuteMe.Select(refquery, "HostelR");
                string mob = "", email = "", lib = "", hostel = "", room = "";
                DataTable dtHostelR = ExecuteMe.Select("SELECT mbnoh,glaemail,barcode,hname,roomno FROM hostel.hostelmaster WHERE regno='" + Session["Student_RNO"] + "'", "HostelR");
                if (dtHostelR.Rows.Count > 0)
                {
                    mob = dtHostelR.Rows[0]["mbnoh"].ToString();
                    email = dtHostelR.Rows[0]["glaemail"].ToString();
                    lib = dtHostelR.Rows[0]["barcode"].ToString();
                    hostel = dtHostelR.Rows[0]["hname"].ToString();
                    room = dtHostelR.Rows[0]["roomno"].ToString();
                }
                else
                {
                    DataTable dtS = ExecuteMe.Select("SELECT MobS,MEmail,MyLibCode,IFNULL(SUBSTRING_INDEX(PaidAmount,':',-1),'Day Scholar') 'Room',IFNULL(SUBSTRING_INDEX(PaidAmount,':',2),'Day Scholar') 'Hostel' FROM registrations WHERE RNo='" + Session["Student_RNO"] + "'", "Student");
                    mob = dtS.Rows[0]["MobS"].ToString();
                    email = dtS.Rows[0]["MEmail"].ToString();
                    lib = dtS.Rows[0]["MyLibCode"].ToString();
                    hostel = "Day Scholar";
                    room = "Day Scholar";
                }
                string subquery = "";
                for (int i = 0; i < pp.Count; i++)
                {
                    subquery += "(now(),'" + dtRef.Rows[0][0] + "','" + Session["Student_RNO"] + "','" + Session["Student_Name"].ToString().ToUpper() + "','" + Session["Details"].ToString().Split('#')[1] + "','" + Session["Details"].ToString().Split('#')[2] + "','" + mob + "','" + email + "','" + lib + "','" + hostel + "','" + room + "','" + pp[i].category + "','" + pp[i].id + "','" + pp[i].code + "','" + pp[i].name + "','" + pp[i].unit + "','" + pp[i].issued + "',now(),'" + Request.UserHostAddress + "'),";
                }
                string query = "INSERT INTO purchase.student_issue_masterdetail(Validupto,approvalid,univroll,`name`,course,semester,mbnos,email,librarycode,hname,roomno,categorycode,itemid,itemcode,itemname,unit,RequestQty,RequestDate,RequestIp) VALUES " + subquery.Substring(0, subquery.Length - 1) + "";
                ExecuteMe.Select(query, "HostelR");
                return Content("Your Indent Submitted Successfully");
            }
            catch (Exception ex)
            {
                return Content("Sorry !! Some Problem Occured,Please Try After Some Times");
            }
        }
        [HttpPost]
        public JsonResult GetAllSportIndent()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("SELECT id,semester,itemname,issuedquantity,returnedquantity,daimagequantity,lostquantity,fine,RequestQty,DATE_FORMAT(RequestDate,'%d.%m.%Y') 'On',transationtype,HeadStatus,DATE_FORMAT(Validupto,'%d.%m.%Y') 'Upto',unit FROM purchase.student_issue_masterdetail WHERE univroll='" + Session["Student_RNO"] + "' ORDER BY RequestDate DESC", "HostelR");
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    id = item["id"],
                    sem = item["semester"],
                    name = item["itemname"],
                    issue = item["issuedquantity"],
                    retur = item["returnedquantity"],
                    daimage = item["daimagequantity"],
                    lost = item["lostquantity"],
                    fine = item["fine"],
                    Request = item["RequestQty"],
                    On = item["On"],
                    Upto = item["Upto"],
                    status = item["transationtype"],
                    approval = item["HeadStatus"],
                    unit = item["unit"]
                });
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ContentResult DeleteIndent(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                ExecuteMe.DeleteInsertUpdate("DELETE  FROM purchase.student_issue_masterdetail WHERE id=" + dd.Text + " and HeadStatus='Pending' and transationtype='Pending'", "HostelR");
                return Content("Your Indent Deleted Successfully");
            }
            catch (Exception ex)
            {
                return Content("Sorry !! Some Problem Occured,Please Try After Some Times");
            }
        }

        #region Dual Admission
        public ActionResult DualAdmission()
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
        public JsonResult GetDualElegibleCourse()
        {
            string Status = "Error"; string Message = "Sorry !! Some Problem Occured,Please Try After Some Times";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }
            DataTable dt = ExecuteMe.Select("select EnableDualAdmission from barriers", "Student");
            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString().ToUpper() == "NO")
            {
                return Json(new { Status = Status, Message = "This Utility Temporary Disabled" });
            }
            List<DropdownTextValue> courseList = new List<DropdownTextValue>();
            DataTable dtCr = ExecuteMe.Select("SELECT Sourse_Course_Code from lms.lead_master WHERE GLARegNo='" + Session["Student_RNO"] + "'", "Student");
            if (dtCr.Rows.Count > 0)
            {
                dtCr = ExecuteMe.Select("SELECT DualAdmissionGroup from lms.course WHERE `Code`=" + dtCr.Rows[0][0] + " AND CourseStatus='Active' AND Admission_Type='Regular'", "Student");
                dtCr = ExecuteMe.Select("SELECT CAST(CONCAT(`Code`,'#',Course_Name,'#',Branch,'#',Tag) as CHAR) 'Code' ,Tag FROM lms.course WHERE FIND_IN_SET(103,CampusCodes) AND `Code` IN (" + dtCr.Rows[0][0].ToString() + ") order by Tag", "Student");
                foreach (DataRow item in dtCr.Rows)
                {
                    courseList.Add(new DropdownTextValue
                    {
                        Text = item["Tag"].ToString(),
                        Value = item["Code"].ToString(),
                    });
                }
            }

            return Json(new { Status = "Success", Message = "Success", Courses = courseList });
        }

        [HttpPost]
        public JsonResult SubmitDualAdmission(string course, string remark)
        {
            string Status = "Error"; string Message = "Sorry !! Some Problem Occured,Please Try After Some Times";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }

            DataTable dtCheck = ExecuteMe.Select("SELECT * FROM lms.dual_admission_summary WHERE GLARegNo='" + Session["Student_RNO"] + "' AND FinalStatus!='Deleted'", "Lms");
            if (dtCheck.Rows.Count > 0)
            {
                return Json(new { Status = "Success", Message = "Dual Course Request Already In-Progress" });
            }
            DataTable dtDetails = ExecuteMe.Select("SELECT Student_FName,Course_Code,Father_Name,Tag,A.Student_ID FROM student_master A,student_semester B,course C WHERE A.Student_ID=B.Student_ID AND B.Course_Code=C.`Code` and A.Student_ID=" + Session["New_Student_ID"], "Student");

            ExecuteMe.DeleteInsertUpdate("INSERT INTO dual_admission_summary(StudentID,CourseCode,CourseCode_Dual,Name,GLARegNo,FatherName,Tag,Tag_Dual,SubmittedOn,SubmittedFrom,Remark) VALUES (" + Session["New_Student_ID"] + "," + dtDetails.Rows[0]["Course_Code"] + ",'" + course.Split('#')[0] + "','" + Export.ToTitle(dtDetails.Rows[0]["Student_FName"].ToString()) + "','" + Session["Student_RNO"] + "','" + Export.ToTitle(dtDetails.Rows[0]["Father_Name"].ToString()) + "','" + dtDetails.Rows[0]["Tag"] + "','" + course.Split('#')[3] + "',NOW(),'" + Request.UserHostAddress + "','" + remark.Replace("'", "`") + "')", "Lms");

            DataTable dtRefNo = ExecuteMe.Select("SELECT MAX(ReferenceNo) 'RefNo' FROM dual_admission_summary WHERE GLARegNo='" + Session["Student_RNO"] + "'", "Lms");

            List<DropdownTextValue> authList = new List<DropdownTextValue>();
            DataTable dtAuth = ExecuteMe.Select("SELECT Assigned_To,AssignedToName FROM lms.lead_master WHERE GLARegNo='" + Session["Student_RNO"] + "'", "Lms");
            if (dtAuth.Rows.Count > 0)
            {
                authList.Add(new DropdownTextValue
                {
                    Text = Export.ToTitle(dtAuth.Rows[0]["AssignedToName"].ToString()),
                    Value = dtAuth.Rows[0]["Assigned_To"].ToString(),
                });
            }
            dtAuth = ExecuteMe.Select("SELECT Type,Text FROM lms.other_values WHERE `Mode`='Dual Admission Authority'", "Lms");
            foreach (DataRow item in dtAuth.Rows)
            {
                authList.Add(new DropdownTextValue
                {
                    Text = item["Text"].ToString(),
                    Value = item["Type"].ToString(),
                });
            }
            foreach (var item in authList)
            {
                ExecuteMe.DeleteInsertUpdate("INSERT INTO lms.dual_admission_authority(ReferenceNo,EmployeeCode,EmployeeName) VALUES(" + dtRefNo.Rows[0][0] + ",'" + item.Value + "','" + item.Text + "')");
            }
            return Json(new { Status = "Success", Message = "Dual Course Request Submitted Successfully" });
        }

        [HttpPost]
        public JsonResult GetDualSummery()
        {
            string Status = "Error"; string Message = "Sorry !! Some Problem Occured,Please Try After Some Times";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }

            List<DualAdmitSummery> dualList = new List<DualAdmitSummery>();
            DataTable dtCr = ExecuteMe.Select("SELECT `Name`,FatherName,Tag,Tag_Dual,GLARegNo,GLARegNo_Dual,Remark,ReferenceNo,DATE_FORMAT(SubmittedOn,'%d.%m.%Y') 'ApplyOn',RejectedReason,FinalStatus FROM lms.dual_admission_summary WHERE GLARegNo='" + Session["Student_RNO"] + "' AND FinalStatus!='Deleted'", "Student");
            if (dtCr.Rows.Count > 0)
            {
                dualList = dtCr.AsEnumerable().Select(r => new DualAdmitSummery(r["Name"].ToString(), r["FatherName"].ToString(), r["GLARegNo"].ToString(), r["GLARegNo_Dual"].ToString(), r["Tag"].ToString(), r["Tag_Dual"].ToString(), r["Remark"].ToString(), r["RejectedReason"].ToString(), r["FinalStatus"].ToString(), r["ApplyOn"].ToString(), r["ReferenceNo"].ToString(), GetDualAuth(r["ReferenceNo"].ToString()))).ToList();
            }

            return Json(new { Status = "Success", Message = "Success", dualList = dualList });
        }
        public List<DualAdmiAuthority> GetDualAuth(string refNo)
        {
            List<DualAdmiAuthority> authList = new List<DualAdmiAuthority>();
            DataTable dtAuth = ExecuteMe.Select("SELECT EmployeeName,`Status`,DATE_FORMAT(ApprovedOn,'%d.%m.%Y') 'AppOn' FROM lms.dual_admission_authority WHERE ReferenceNo=" + refNo, "Lms");
            foreach (DataRow item in dtAuth.Rows)
            {
                authList.Add(new DualAdmiAuthority
                {
                    EmpName = item["EmployeeName"].ToString(),
                    Status = item["Status"].ToString(),
                    AppDate = item["AppOn"].ToString(),
                });
            }
            return authList;
        }

        [HttpPost]
        public JsonResult DeleteDualAdmission(string refNo)
        {
            string Status = "Error"; string Message = "Sorry !! Some Problem Occured,Please Try After Some Times";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }
            ExecuteMe.DeleteInsertUpdate("UPDATE dual_admission_summary SET FinalStatus='Deleted',DeletedOn=NOW(),DeletedFrom='" + Request.UserHostAddress + "' WHERE ReferenceNo=" + refNo, "Lms");

            return Json(new { Status = "Success", Message = "Dual Course Request Deleted Successfully" });
        }
        #endregion


        #region Hostel Exchange
        public ActionResult HostelExchange()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dt = ExecuteMe.Select($"SELECT `Status` FROM `hostelmaster` where `session`=(SELECT CurSession from current_session) AND regno='" + Session["Student_RNO"] + "' AND `Status` IN ('Booked','Reported')", "Hostel");
                if (dt.Rows.Count == 0)
                {
                    ViewBag.FLAG = "Not Booked";
                }

                string status = dt.Rows[0]["Status"].ToString();
                ViewBag.FLAG = status;
                return View();
            }
        }
        [HttpPost]
        public JsonResult GetStudentHostelDetails()
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }

            string Roll = Session["Student_RNO"].ToString();

            HostelDetailsExchange hostelDetails = new HostelDetailsExchange();
            string q = $"SELECT hname,floor,roomno,seatno,roomtype,regno,`Name`,ctype FROM `hostelmaster` where `session`= (SELECT CurSession from current_session) and regno='{Roll}' AND `Status` IN ('Booked','Reported');";

            DataTable dt = ExecuteMe.Select(q, "Hostel");

            if (dt.Rows.Count > 0)
            {
                hostelDetails = new HostelDetailsExchange(dt.Rows[0]);
                List<HostelExchangeHistory> exchangeHistory = GetExchangeHistory(Roll);
                bool CanExchange = GetCanExchange(Roll);
                return Json(new { Status = "Success", Message = "Success", hostelDetails = hostelDetails, exchangeHistory, CanExchange });
            }
            else
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Hostel Details Found..." });
            }
        }

        [HttpPost]
        public JsonResult VerifyDetailsExchangeWith(string RollNoExhangeWith)
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }
            if (string.IsNullOrEmpty(RollNoExhangeWith))
            {
                return Json(new { Status = "Error", Message = "Please Mention Roll No. To Exchange With" });
            }

            string SelfRollNo = Session["Student_RNO"].ToString();

            if (string.IsNullOrEmpty(SelfRollNo))
            {
                return Json(new { Status = "Error", Message = "Sorry!! Session Expired. Re-Login And Try Again...." });
            }

            bool CanExchange = GetCanExchange(SelfRollNo);

            if (!CanExchange)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Are Not Eligible For Hostel Exchange Request." });
            }

            if (SelfRollNo == RollNoExhangeWith)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange With Yourself" });
            }

            CanExchange = GetCanExchange(RollNoExhangeWith);

            if (!CanExchange)
            {
                return Json(new { Status = "Error", Message = "Sorry!! `" + RollNoExhangeWith + "` Is Not Eligible For Hostel Exchange Request." });
            }

            HostelDetailsExchange hostelDetails = new HostelDetailsExchange();

            string q = $"SELECT hname,floor,roomno,seatno,roomtype,regno,`Name`,ctype,`Status` FROM `hostelmaster` where `session`= (SELECT CurSession from current_session) and regno='{RollNoExhangeWith}' AND `Status` IN ('Booked','Reported');";

            DataTable dt = ExecuteMe.Select(q, "Hostel");

            if (dt.Rows.Count == 0)
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Hostel Details Found For Roll No. " + RollNoExhangeWith });
            }
            else if (dt.Rows[0]["Status"]?.ToString() == "Reported")
            {
                return Json(new { Status = "Error", Message = "Sorry!! Roll No. " + RollNoExhangeWith + " Is Already Reported.." });
            }

            hostelDetails = new HostelDetailsExchange(dt.Rows[0]);

            if (string.IsNullOrEmpty(hostelDetails.hname))
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Hostel Details Found For Roll No. " + RollNoExhangeWith });
            }

            q = $"SELECT hname,floor,roomno,seatno,roomtype,regno,`Name`,ctype,`Status` FROM `hostelmaster` where `session`= (SELECT CurSession from current_session) and regno='{SelfRollNo}' AND `Status` IN ('Booked','Reported');";

            dt = ExecuteMe.Select(q, "Hostel");

            if (dt.Rows.Count == 0)
            {
                return Json(new
                {
                    Status = "Error",
                    Message = "Sorry!! No Hostel Details Found For Your Roll No."
                });
            }
            else if (dt.Rows[0]["Status"]?.ToString() == "Reported")
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Are Already Reported.." });
            }

            HostelDetailsExchange selfHostelDetails = new HostelDetailsExchange(dt.Rows[0]);

            if (string.IsNullOrWhiteSpace(selfHostelDetails.hname))
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Hostel Details Found For Your Roll No." });
            }

            if (hostelDetails.hname != selfHostelDetails.hname)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange In Different Hostels." });
            }
            if (hostelDetails.roomtype != selfHostelDetails.roomtype)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange In Different Room Types." });
            }

            if (hostelDetails.ctype != selfHostelDetails.ctype)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange With Different Category." });
            }

            if (hostelDetails.hname == selfHostelDetails.hname && hostelDetails.roomtype == selfHostelDetails.roomtype && hostelDetails.roomno == selfHostelDetails.roomno)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange With In Same Room." });
            }

            return Json(new { Status = "Success", Message = "Success", hostelDetails = hostelDetails });
        }

        [HttpPost]
        public JsonResult ExchangeHostelSubmitRequest(string RollNoExhangeWith, string Application)
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }
            if (string.IsNullOrEmpty(RollNoExhangeWith))
            {
                return Json(new { Status = "Error", Message = "Please Mention Roll No. To Exchange With" });
            }

            string SelfRollNo = Session["Student_RNO"].ToString();

            bool CanExchange = GetCanExchange(SelfRollNo);

            if (!CanExchange)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Are Not Eligible For Hostel Exchange Request." });
            }

            CanExchange = GetCanExchange(RollNoExhangeWith);
            if (!CanExchange)
            {
                return Json(new { Status = "Error", Message = "Sorry!! `" + RollNoExhangeWith + "` Is Not Eligible For Hostel Exchange Request." });
            }


            #region Check For Hostel Details
            if (string.IsNullOrEmpty(SelfRollNo))
            {
                return Json(new { Status = "Error", Message = "Sorry!! Session Expired. Re-Login And Try Again...." });
            }

            if (SelfRollNo == RollNoExhangeWith)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange With Yourself" });
            }

            HostelDetailsExchange hostelDetails = new HostelDetailsExchange();

            string q = $"SELECT hname,floor,roomno,seatno,roomtype,regno,`Name`,ctype,`Status` FROM `hostelmaster` where `session`= (SELECT CurSession from current_session) and regno='{RollNoExhangeWith}' AND `Status` IN ('Booked','Reported');";

            DataTable dt = ExecuteMe.Select(q, "Hostel");

            if (dt.Rows.Count == 0)
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Hostel Details Found For Roll No. " + RollNoExhangeWith });
            }
            else if (dt.Rows[0]["Status"]?.ToString() == "Reported")
            {
                return Json(new { Status = "Error", Message = "Sorry!! Roll No. " + RollNoExhangeWith + " Is Already Reported.." });
            }

            hostelDetails = new HostelDetailsExchange(dt.Rows[0]);
            if (string.IsNullOrEmpty(hostelDetails.hname))
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Hostel Details Found For Roll No. " + RollNoExhangeWith });
            }

            q = $"SELECT hname,floor,roomno,seatno,roomtype,regno,`Name`,ctype,`Status` FROM `hostelmaster` where `session`= (SELECT CurSession from current_session) and regno='{SelfRollNo}' AND `Status` IN ('Booked','Reported');";

            dt = ExecuteMe.Select(q, "Hostel");

            if (dt.Rows.Count == 0)
            {
                return Json(new
                {
                    Status = "Error",
                    Message = "Sorry!! No Hostel Details Found For Your Roll No."
                });
            }
            else if (dt.Rows[0]["Status"]?.ToString() == "Reported")
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Are Already Reported.." });
            }

            HostelDetailsExchange selfHostelDetails = new HostelDetailsExchange(dt.Rows[0]);

            if (string.IsNullOrWhiteSpace(selfHostelDetails.hname))
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Hostel Details Found For Your Roll No." });
            }

            if (hostelDetails.hname != selfHostelDetails.hname)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange In Different Hostels." });
            }
            if (hostelDetails.roomtype != selfHostelDetails.roomtype)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange In Different Room Types." });
            }

            if (hostelDetails.ctype != selfHostelDetails.ctype)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange With Different Category." });
            }

            if (hostelDetails.hname == selfHostelDetails.hname && hostelDetails.roomtype == selfHostelDetails.roomtype && hostelDetails.roomno == selfHostelDetails.roomno)
            {
                return Json(new { Status = "Error", Message = "Sorry!! You Can't Exchange With In Same Room." });
            }

            #endregion

            string selfName = GetStudentName(SelfRollNo);
            string exchangeWithName = GetStudentName(RollNoExhangeWith);

            q = $"INSERT INTO  `hostel_exchange_requests` (`Session`,RRollNo,RHostel,RRoomType,RFloor,RRoomNo,RSeatNo,RCtype,ARollNo,AHostel,ARoomType,AFloor,ARoomNo,ASeatNo,ACtype,Application,SubmittedBy,SubmittedOn,SubmittedFrom,RName,AName,SubmittedByName) VALUES ((SELECT CurSession from hostel.current_session),'{SelfRollNo}','{selfHostelDetails.hname}','{selfHostelDetails.roomtype}','{selfHostelDetails.floor}','{selfHostelDetails.roomno}','{selfHostelDetails.seatno}','{selfHostelDetails.ctype}','{RollNoExhangeWith}','{hostelDetails.hname}','{hostelDetails.roomtype}','{hostelDetails.floor}','{hostelDetails.roomno}','{hostelDetails.seatno}','{hostelDetails.ctype}','{Application}','{SelfRollNo}',NOW(),'{Request.UserHostAddress}' ,'{selfName}','{exchangeWithName}', '{selfName}')";

            ExecuteMe.DeleteInsertUpdate(q, "Hostel");

            List<HostelExchangeHistory> exchangeHistory = GetExchangeHistory(SelfRollNo);

            CanExchange = GetCanExchange(SelfRollNo);

            return Json(new { Status = "Success", Message = "Success", exchangeHistory, CanExchange });
        }

        [HttpPost]
        public JsonResult DeleteExchangeRequest(string ID)
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }
            string SelfRollNo = Session["Student_RNO"].ToString();

            string q = $"SELECT FinalStatus FROM `hostel_exchange_requests` where `Session`=(SELECT CurSession from hostel.current_session) AND SubmittedBy='{SelfRollNo}' AND Id='{ID}' ";

            DataTable dt = ExecuteMe.Select(q, "Hostel");

            if (dt.Rows.Count == 0)
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Request Found For Deletion" });
            }
            if (dt.Rows[0]["FinalStatus"].ToString() != "Pending")
            {
                return Json(new { Status = "Error", Message = "Sorry!! Request Already `" + dt.Rows[0]["FinalStatus"].ToString() + "`" });
            }

            ExecuteMe.DeleteInsertUpdate($"UPDATE `hostel_exchange_requests` SET FinalStatus='Deleted',DeletedBy='{SelfRollNo}',DeletedOn=NOW(),DeletedFrom='{Request.UserHostAddress}' where `Session`=(SELECT CurSession from hostel.current_session) AND SubmittedBy='{SelfRollNo}' AND Id='{ID}'", "Hostel");

            List<HostelExchangeHistory> exchangeHistory = GetExchangeHistory(SelfRollNo);

            bool CanExchange = GetCanExchange(SelfRollNo);

            return Json(new { Status = "Success", Message = "Success", exchangeHistory, CanExchange });
        }

        [HttpPost]
        public JsonResult ApproveExchangeRequest(string ID)
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }
            string SelfRollNo = Session["Student_RNO"].ToString();

            string q = $"SELECT FinalStatus, StudentStatus FROM `hostel_exchange_requests` where `Session`=(SELECT CurSession from hostel.current_session) AND ARollNo='{SelfRollNo}' AND Id='{ID}' ";

            DataTable dt = ExecuteMe.Select(q, "Hostel");

            if (dt.Rows.Count == 0)
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Request Found For Approval" });
            }
            if (dt.Rows[0]["FinalStatus"].ToString() != "Pending")
            {
                return Json(new { Status = "Error", Message = "Sorry!! Request Already `" + dt.Rows[0]["FinalStatus"].ToString() + "`" });
            }
            if (dt.Rows[0]["StudentStatus"].ToString() != "Pending")
            {
                return Json(new { Status = "Error", Message = "Sorry!! Request Already `" + dt.Rows[0]["StudentStatus"].ToString() + "`" });
            }

            ExecuteMe.DeleteInsertUpdate($"UPDATE `hostel_exchange_requests` SET StudentApprovalBy='{SelfRollNo}',StudentApprovalOn=NOW(),StudentApprovalFrom='{Request.UserHostAddress}',StudentStatus='Approved' where `Session`=(SELECT CurSession from hostel.current_session) AND ARollNo='{SelfRollNo}' AND Id='{ID}'", "Hostel");

            List<HostelExchangeHistory> exchangeHistory = GetExchangeHistory(SelfRollNo);

            bool CanExchange = GetCanExchange(SelfRollNo);

            return Json(new { Status = "Success", Message = "Success", exchangeHistory, CanExchange });
        }
        [HttpPost]
        public JsonResult RejectExchangeRequest(string ID)
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }
            string SelfRollNo = Session["Student_RNO"].ToString();

            string q = $"SELECT FinalStatus, StudentStatus FROM `hostel_exchange_requests` where `Session`=(SELECT CurSession from hostel.current_session) AND ARollNo='{SelfRollNo}' AND Id='{ID}' ";

            DataTable dt = ExecuteMe.Select(q, "Hostel");

            if (dt.Rows.Count == 0)
            {
                return Json(new { Status = "Error", Message = "Sorry!! No Request Found For Approval" });
            }
            if (dt.Rows[0]["FinalStatus"].ToString() != "Pending")
            {
                return Json(new { Status = "Error", Message = "Sorry!! Request Already `" + dt.Rows[0]["FinalStatus"].ToString() + "`" });
            }
            if (dt.Rows[0]["StudentStatus"].ToString() != "Pending")
            {
                return Json(new { Status = "Error", Message = "Sorry!! Request Already `" + dt.Rows[0]["StudentStatus"].ToString() + "`" });
            }

            ExecuteMe.DeleteInsertUpdate($"UPDATE `hostel_exchange_requests` SET StudentApprovalBy='{SelfRollNo}',StudentApprovalOn=NOW(),StudentApprovalFrom='{Request.UserHostAddress}',StudentStatus='Rejected',FinalStatus='Rejected' where `Session`=(SELECT CurSession from hostel.current_session) AND ARollNo='{SelfRollNo}' AND Id='{ID}'", "Hostel");

            List<HostelExchangeHistory> exchangeHistory = GetExchangeHistory(SelfRollNo);

            bool CanExchange = GetCanExchange(SelfRollNo);

            return Json(new { Status = "Success", Message = "Success", exchangeHistory, CanExchange });
        }

        public static bool GetCanExchange(string rollNo)
        {
            string q = $"SELECT 1 FROM `hostel_exchange_requests` WHERE `Session`=(SELECT CurSession from hostel.current_session) AND FinalStatus!='Deleted' AND (RRollNo='{rollNo}' OR ARollNo='{rollNo}')  AND (FinalStatus='Pending' OR FinalStatus='Approved') ORDER BY SubmittedOn DESC; ";

            DataTable dt = ExecuteMe.Select(q, "Hostel");

            return dt.Rows.Count == 0;
        }

        public static string GetStudentName(string RollNo)
        {
            string q = $"SELECT B.Student_FName from gla_student_management.student_semester A, gla_student_management.student_master B WHERE A.Student_ID=B.Student_ID AND A.MRollNo='{RollNo}'";

            DataTable dt = ExecuteMe.Select(q, "Student");

            return dt.Rows.Count > 0 ? dt.Rows[0][0]?.ToString() ?? "" : "";
        }

        public static List<HostelExchangeHistory> GetExchangeHistory(string rollNo)
        {
            string q = $"SELECT id,`Session`,RRollNo,RHostel,RRoomType,RFloor,RRoomNo,RSeatNo,RCtype,ARollNo,AHostel,ARoomType,AFloor,ARoomNo,ASeatNo,ACtype,Application,FinalStatus,StudentStatus,WardenStatus,SubmittedBy, DATE_FORMAT(SubmittedOn,'%d.%m.%Y %r')'SubmittedOn',DATE_FORMAT(StudentApprovalOn,'%d.%m.%Y %r')'StudentApprovalOn',DATE_FORMAT(WardenApprovalOn,'%d.%m.%Y %r')'WardenApprovalOn',WardenRemark,RName,AName,SubmittedByName FROM `hostel_exchange_requests` WHERE `Session`=(SELECT CurSession from hostel.current_session) AND FinalStatus!='Deleted' AND (RRollNo='{rollNo}' OR ARollNo='{rollNo}') ORDER BY SubmittedOn DESC; ";

            DataTable dt = ExecuteMe.Select(q, "Hostel");

            List<HostelExchangeHistory> exchangeHistory = new List<HostelExchangeHistory>();

            foreach (DataRow item in dt.Rows)
            {
                exchangeHistory.Add(new HostelExchangeHistory(item, rollNo));
            }
            return exchangeHistory;
        }

        public class HostelDetailsExchange
        {
            public string hname { get; set; } = "";
            public string floor { get; set; } = "";
            public string roomno { get; set; } = "";
            public string seatno { get; set; } = "";
            public string roomtype { get; set; } = "";
            public string regno { get; set; } = "";
            public string Name { get; set; } = "";
            public string ctype { get; set; } = "";

            public HostelDetailsExchange()
            {

            }
            public HostelDetailsExchange(DataRow dr)
            {
                hname = dr["hname"]?.ToString();
                floor = dr["floor"]?.ToString();
                roomno = dr["roomno"]?.ToString();
                seatno = dr["seatno"]?.ToString();
                roomtype = dr["roomtype"]?.ToString();
                regno = dr["regno"]?.ToString();
                Name = dr["Name"]?.ToString();
                ctype = dr["ctype"]?.ToString();
            }

        }

        public class HostelExchangeHistory
        {
            public string id { get; set; } = "";
            public string Session { get; set; } = "";
            public string RRollNo { get; set; } = "";
            public string RHostel { get; set; } = "";
            public string RRoomType { get; set; } = "";
            public string RFloor { get; set; } = "";
            public string RRoomNo { get; set; } = "";
            public string RSeatNo { get; set; } = "";
            public string RCtype { get; set; } = "";
            public string ARollNo { get; set; } = "";
            public string AHostel { get; set; } = "";
            public string ARoomType { get; set; } = "";
            public string AFloor { get; set; } = "";
            public string ARoomNo { get; set; } = "";
            public string ASeatNo { get; set; } = "";
            public string ACtype { get; set; } = "";
            public string Application { get; set; } = "";
            public string FinalStatus { get; set; } = "";
            public string StudentStatus { get; set; } = "";
            public string WardenStatus { get; set; } = "";
            public string SubmittedBy { get; set; } = "";
            public string SubmittedOn { get; set; } = "";
            public string StudentApprovalOn { get; set; } = "";
            public string WardenApprovalOn { get; set; } = "";
            public string WardenRemark { get; set; } = "";
            public string RName { get; set; } = "";
            public string AName { get; set; } = "";
            public string SubmittedByName { get; set; } = "";
            public bool CanDelete { get; set; } = false;
            public bool CanApprove { get; set; } = false;

            public HostelExchangeHistory() { }

            public HostelExchangeHistory(DataRow dr, string curRoll)
            {
                id = dr["id"]?.ToString();
                Session = dr["Session"]?.ToString();
                RRollNo = dr["RRollNo"]?.ToString();
                RHostel = dr["RHostel"]?.ToString();
                RRoomType = dr["RRoomType"]?.ToString();
                RFloor = dr["RFloor"]?.ToString();
                RRoomNo = dr["RRoomNo"]?.ToString();
                RSeatNo = dr["RSeatNo"]?.ToString();
                RCtype = dr["RCtype"]?.ToString();
                ARollNo = dr["ARollNo"]?.ToString();
                AHostel = dr["AHostel"]?.ToString();
                ARoomType = dr["ARoomType"]?.ToString();
                AFloor = dr["AFloor"]?.ToString();
                ARoomNo = dr["ARoomNo"]?.ToString();
                ASeatNo = dr["ASeatNo"]?.ToString();
                ACtype = dr["ACtype"]?.ToString();
                Application = dr["Application"]?.ToString();
                FinalStatus = dr["FinalStatus"]?.ToString();
                StudentStatus = dr["StudentStatus"]?.ToString();
                WardenStatus = dr["WardenStatus"]?.ToString();
                SubmittedBy = dr["SubmittedBy"]?.ToString();
                SubmittedOn = dr["SubmittedOn"]?.ToString();
                StudentApprovalOn = dr["StudentApprovalOn"]?.ToString();
                WardenApprovalOn = dr["WardenApprovalOn"]?.ToString();
                WardenRemark = dr["WardenRemark"]?.ToString();
                RName = dr["RName"]?.ToString();
                AName = dr["AName"]?.ToString();
                SubmittedByName = dr["SubmittedByName"]?.ToString();
                CanDelete = FinalStatus == "Pending" && RRollNo == curRoll;
                CanApprove = FinalStatus == "Pending" && dr["StudentStatus"]?.ToString() == "Pending" && ARollNo == curRoll;
            }

        }
        #endregion

        #region Transport Booking
        public ActionResult TransportBooking(string Roll="")
        {
            if (!string.IsNullOrEmpty(Roll))
            {
                Export.SessionReAssign(Export.Decrypt(Roll));
            }

            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                //Delete Temporary Data Without Reference No
                {
                    ExecuteMe.DeleteInsertUpdate("INSERT INTO booking_master_temp_backup SELECT *,'Flush By Student',NOW(),'" + Request.UserHostAddress + "','Student' FROM booking_master_temp WHERE TransactionRefNo is NULL AND University_RollNo='" + Session["Student_RNO"] + "'", Connection.Bus.ToString());
                    ExecuteMe.DeleteInsertUpdate("delete from booking_master_temp where TransactionRefNo is NULL AND University_RollNo='" + Session["Student_RNO"] + "'", Connection.Bus.ToString());
                }

                ViewBag.AnyPending = "";
                DataTable dtOpenClosed = ExecuteMe.Select("SELECT * FROM mybarriers WHERE DATE(NOW())>=DATE(allowfrom)",Connection.Bus.ToString());
                if (dtOpenClosed.Rows.Count > 0)
                {
                    //Panel To Show And Confirm From User For Last Booking If Available
                    DataTable AnyPending = ExecuteMe.Select("Select A.University_RollNo,A.VehicleNo,A.SeatNo,DATE_FORMAT(A.SubmittedOn,'%d.%m.%Y %h:%i %p') 'On',B.`Status` from bus_management.booking_master_temp A, booking_master B where TransactionRefNo is NOT NULL And A.University_RollNo='" + Session["Student_RNO"] + "' And A.Bid=B.Id", Connection.Bus.ToString());
                    if (AnyPending.Rows.Count > 0)
                    {
                        if (AnyPending.Rows[0]["University_RollNo"].ToString() == Session["Student_RNO"].ToString() && AnyPending.Rows[0]["Status"].ToString() == "Booked")
                        {
                            ExecuteMe.DeleteInsertUpdate("INSERT INTO booking_master_temp_backup SELECT *,'Re-Verification Booked',NOW(),'" + Request.UserHostAddress + "','Student' FROM booking_master_temp WHERE TransactionRefNo is not NULL AND University_RollNo='" + Session["Student_RNO"] + "'", Connection.Bus.ToString());
                            ExecuteMe.DeleteInsertUpdate("delete from booking_master_temp where TransactionRefNo is not NULL AND University_RollNo='" + Session["Student_RNO"] + "'", Connection.Bus.ToString());
                        }
                        else
                        {
                            ViewBag.AnyPending = AnyPending.Rows[0]["VehicleNo"] + "$" + AnyPending.Rows[0]["SeatNo"].ToString() + "$" + (AnyPending.Rows[0]["Status"].ToString() == "Vacant" ? "Vacant" : "Processed By Other Student");
                        }
                    }
                   
                }
                else
                {
                    ViewBag.AnyPending = "Bus booking has not started yet";
                }

                ViewBag.IsBooked = "No";
                VehicleBooking vehicleBooking = new VehicleBooking();
                DataTable dtRecheck = ExecuteMe.Select($"SELECT VehicleId,VehicleNo,SeatNo,`Status`,DATE_FORMAT(BookedOn,'%d.%m.%Y') 'BookedOn',Stopage FROM bus_management.booking_master WHERE Student_ID='{Session["Student_ID"]}' AND University_RollNo={Session["Student_RNO"]} AND `Session`=(SELECT active_booking_session FROM bus_management.mybarriers)", Connection.Bus.ToString());
                if (dtRecheck.Rows.Count > 0)
                {
                    ViewBag.IsBooked = "Yes";
                    vehicleBooking.BookingStatus = dtRecheck.Rows[0]["Status"].ToString();
                    vehicleBooking.VehicleNo = dtRecheck.Rows[0]["VehicleNo"].ToString();
                    vehicleBooking.SeatNo = dtRecheck.Rows[0]["SeatNo"].ToString();
                    vehicleBooking.BookingDate = dtRecheck.Rows[0]["BookedOn"].ToString();
                    vehicleBooking.Stopage = dtRecheck.Rows[0]["Stopage"].ToString();
                }
                return View(vehicleBooking);
            }
        }

        [HttpPost]
        public JsonResult GetAllStopage()
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }

            List<Stopage> stopages = Transport.GetStopage();
            
            return Json(new { Status = "Success", Message = "Success", stopages});
        }
        [HttpPost]
        public JsonResult GetAllBusess(string stopage)
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }

            List<Vehicle> buses = Transport.GetVehicle(Session["Campus"].ToString().Split('#')[1], stopage);

            return Json(new { Status = "Success", Message = "Success", buses });
        }
        [HttpPost]
        public JsonResult GetAllSeats(string vehicleNo)
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }

            List<VehicleBooking> seats = Transport.GetVehicleBooking(vehicleNo,Session["Campus"].ToString().Split('#')[1]);

            return Json(new { Status = "Success", Message = "Success", seats });
        }

        [HttpPost]
        public JsonResult GetPreBusBookingDetails(string stopage)
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }

            List<string> rule = new List<string>();
            DataTable dtR2 = ExecuteMe.Select("SELECT Text FROM  gla_student_management.`othervalues` WHERE Type='Bus Rule' ", "Student");
            for (int i = 0; i < dtR2.Rows.Count; i++)
            {
                rule.Add(dtR2.Rows[i][0].ToString());
            }
            BusPreBooked busPreBooked = new BusPreBooked();
            DataTable dtFeeCheck = ExecuteMe.Select("SELECT CAST(`Full`+if(BroughtDown>0,BroughtDown,0)+IF(SecurityAmount is NULL,0,SecurityAmount)+IF(Extra1R is NULL,0,Extra1R)+IF(Extra2R is NULL,0,Extra2R) as CHAR) 'Fees',CAST(if((-BroughtDown)<0,0,(-BroughtDown))+IF(Paid is NULL,0,Paid)+IF(Security is NULL,0,Security)  - IFNULL(Excess,0)+IF(Extra1 is NULL,0,Extra1)+IF(Extra2 is NULL,0,Extra2) as CHAR) 'Paid'   FROM fee_management.fee_stored A,bus_management.stopages B WHERE A.Remarks=B.Stopages AND FeeOf='Bus' AND `Session`=(SELECT active_booking_session FROM bus_management.mybarriers) AND Student_ID=" + Session["Student_ID"], Connection.Fee.ToString());
            if (dtFeeCheck.Rows.Count > 0)
            {
                busPreBooked.Fee =Convert.ToInt16(dtFeeCheck.Rows[0]["Fees"].ToString());
                busPreBooked.Paid =Convert.ToInt16(dtFeeCheck.Rows[0]["Paid"].ToString());
                busPreBooked.Due =Convert.ToInt16(dtFeeCheck.Rows[0]["Fees"].ToString())- Convert.ToInt16(dtFeeCheck.Rows[0]["Paid"].ToString());
            }
            else
            {
                DataTable dtFee = ExecuteMe.Select($"SELECT Col1 FROM fee_management.stopages WHERE Col2=(SELECT active_booking_session FROM bus_management.mybarriers) AND Stopages='{stopage}'",Connection.Fee.ToString());
                if (dtFee.Rows.Count > 0)
                {
                    busPreBooked.Fee = Convert.ToInt16(dtFee.Rows[0]["Col1"].ToString());
                    busPreBooked.Paid = 0;
                    busPreBooked.Due = busPreBooked.Fee;
                }
                else
                {
                    return Json(new { Status = "Error", Message = "Sorry! Fee Strcture Not Found,Contact To Account Office." });
                }
            }
            Session["BusPreBooked"] = busPreBooked;

            return Json(new { Status = "Success", Message = "Success", rule,busPreBooked });
        }

        [HttpPost]
        public JsonResult BookBusOffline(VehicleBooking vo)
        {
            string Status = "Error"; string Message = "Sorry!! Session Expired. Re-Login And Try Again....";
            if (Session["Student_Name"] == null)
            {
                return Json(new { Status = Status, Message = Message });
            }
            //Re-check payment status
            DataTable dtFeeCheck = ExecuteMe.Select("SELECT CAST(`Full`+if(BroughtDown>0,BroughtDown,0)+IF(SecurityAmount is NULL,0,SecurityAmount)+IF(Extra1R is NULL,0,Extra1R)+IF(Extra2R is NULL,0,Extra2R) as CHAR) 'Fees',CAST(if((-BroughtDown)<0,0,(-BroughtDown))+IF(Paid is NULL,0,Paid)+IF(Security is NULL,0,Security)  - IFNULL(Excess,0)+IF(Extra1 is NULL,0,Extra1)+IF(Extra2 is NULL,0,Extra2) as CHAR) 'Paid'   FROM fee_management.fee_stored A,bus_management.stopages B WHERE A.Remarks=B.Stopages AND FeeOf='Bus' AND `Session`=(SELECT active_booking_session FROM bus_management.mybarriers) AND Student_ID=" + Session["Student_ID"], Connection.Fee.ToString());
            if (dtFeeCheck.Rows.Count > 0)
            {
                int Due = Convert.ToInt16(dtFeeCheck.Rows[0]["Fees"].ToString()) - Convert.ToInt16(dtFeeCheck.Rows[0]["Paid"].ToString());
                if (Due <= 0)
                {
                    DataTable dtRecheck = ExecuteMe.Select($"SELECT * FROM bus_management.booking_master WHERE VehicleNo='{vo.VehicleNo}' AND SeatNo={vo.SeatNo} AND `Status`='Vacant' AND `Session`=(SELECT active_booking_session FROM bus_management.mybarriers)",Connection.Bus.ToString());
                    if (dtRecheck.Rows.Count > 0)
                    {
                        ExecuteMe.DeleteInsertUpdate($"UPDATE bus_management.booking_master SET Student_ID='{Session["Student_ID"]}',University_RollNo='{Session["Student_RNO"]}',`Name`='{Session["Student_Name"].ToString().ToUpper()}',BookedOn=NOW(),BookedFrom='{Request.UserHostAddress}',BookedBy='{Session["Student_Name"].ToString().ToUpper()}',PassengerType='Student',`Status`='Booked',Stopage='{vo.Stopage}' WHERE VehicleNo='{vo.VehicleNo}' AND SeatNo={vo.SeatNo} AND `Status`='Vacant' AND `Session`=(SELECT active_booking_session FROM bus_management.mybarriers)",Connection.Bus.ToString());

                        return Json(new { Status = "Success", Message = $"Seat No {vo.SeatNo} Booked Successfully Of vehicle No {vo.VehicleNo}" });
                    }
                    else
                    {
                        return Json(new { Status = "Error", Message = "Sorry! This Seat Already Booked By Another Student" });
                    }
                }
            }

            return Json(new { Status = "Error", Message = "Sorry! Some Error Occured During Booking" });
        }

        [HttpPost]
        public ContentResult BusBookingPayment(VehicleBooking vo)
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Logout");
            }

            string Baseurl = "";
            DataTable dt31 = Session["Base"] as DataTable;
            DataRow[] DRS = dt31.Select("Tag='Secure Payment'");
            if (DRS.Length > 0)
            {
                Baseurl = DRS[0]["Site"].ToString();
            }

            DataTable dtRecheckTemp = ExecuteMe.Select($"SELECT * FROM bus_management.booking_master_temp WHERE VehicleNo='{vo.VehicleNo}' AND SeatNo={vo.SeatNo} AND `Session`='{vo.Session}' and TransactionRefNo is not NULL ", Connection.Bus.ToString());
            if(dtRecheckTemp.Rows.Count > 0)
            {
                return Content("Sorry! Selected SeatNo is Already Processed For Payment By Another Candidate. Please Select Another Seat.");
            }

            DataTable dtReCheck = ExecuteMe.Select($"SELECT * FROM  bus_management.booking_master WHERE `Session`='{vo.Session}' AND VehicleNo='{vo.VehicleNo}' AND SeatNo={vo.SeatNo} AND `Status`='Vacant'", Connection.Bus.ToString());
            if (dtReCheck.Rows.Count > 0)
            {
                
                string[] str = Session["Details"].ToString().Split('#');
                string nextsem =Export.nextsemBus(str[3], str[2], Session["Student_ID"].ToString());
                if (nextsem == "")
                {
                    nextsem = str[2];
                }

                ExecuteMe.DeleteInsertUpdate($"INSERT INTO booking_master_temp(Bid,Session,VehicleNo,SeatNo,Stopage,Student_ID,University_RollNo,Name,SubmittedOn,SubmittedFrom,CampusCode,PassengerType,Sem) VALUES ({vo.Bid},'{vo.Session}','{vo.VehicleNo}','{vo.SeatNo}','{vo.Stopage}','{Session["Student_ID"].ToString()}','{Session["Student_RNO"].ToString()}','{Session["Student_Name"]}',now(),'{Request.UserHostAddress}','{vo.CampusCode}','{vo.PassengerType}','{nextsem}')", Connection.Bus.ToString());

                DataTable dtFee = ExecuteMe.Select($"SELECT Col1 'Fee' FROM fee_management.stopages WHERE Col2='{vo.Session}' AND Stopages='{vo.Stopage}'", Connection.Bus.ToString());
                if (dtFee.Rows.Count == 0)
                {
                    return Content("Sorry! Invalid Request Found.");
                }

                string clubvalue = System.Web.HttpContext.Current.Session["AddType"].ToString() + "$" + nextsem + "|" + Session["Student_ID"].ToString() + "|Bus|" + vo.Session + "|" + dtFee.Rows[0][0].ToString() + "|" + dtFee.Rows[0][0].ToString() + "|0|0|Online Bus Booking|Full|" + vo.Stopage + "|" + Session["Student_ID"].ToString() + "|0|0|0";

                //clubvalue="Old$IV|1500231722|Bus|2024-25|30000|30000|0|0|Online Bus Booking|Full|Baldev|1500231722|0|0|0";
                Session["Redirect"] = "Bus Fee Processing Request#Hostel#TransportBooking#" + Session["Student_RNO"].ToString();
                return Content("Ok: " + Baseurl + "?MyRequest=" + HttpUtility.HtmlEncode(Export.Encrypt(clubvalue) + "&OtherData=" + HttpUtility.HtmlEncode(Export.Encrypt(""))));
            }
            else
            {
                return Content("Sorry! Selected SeatNo is Already Processed By Another Candidate. Please Select Another Seat.");
            }
        }

        [HttpPost]
        public ActionResult deleteTempBusRecord()
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Logout");
            }
            ExecuteMe.DeleteInsertUpdate("INSERT INTO booking_master_temp_backup SELECT *,'Deleted Because Pending Trancastion',NOW(),'" + Request.UserHostAddress + "','Student' FROM booking_master_temp WHERE TransactionRefNo is not NULL AND University_RollNo='" + Session["Student_RNO"] + "'", Connection.Bus.ToString());
            ExecuteMe.DeleteInsertUpdate("delete from booking_master_temp where TransactionRefNo is not NULL AND University_RollNo='" + Session["Student_RNO"] + "'", Connection.Bus.ToString());
            return Content("Your Request Is Proceed Successfully");
        }
        #endregion
    }
}