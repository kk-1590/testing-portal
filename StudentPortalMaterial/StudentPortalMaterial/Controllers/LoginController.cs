using StudentPortal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System.Net;
using System.Net.Mail;
using System.Configuration;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Text;
using System.Drawing.Imaging;
using System.IO;
using System.Diagnostics;
using GlauLibrary;


namespace StudentPortalMaterial.Controllers
{
    
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            
            //if (Request.QueryString["MyRequest"] == null)
            //{
            //    Response.Redirect("/Main/Index");
            //}
            try
            {
                if (Request.QueryString["MyRequest"] != null && Request.QueryString["MyRequest"]?.ToString().Length > 0)
                {
                    string id = Export.DecryptWithKey(Request.QueryString["MyRequest"].ToString(), "GLAPAYMENTLINK");
                    if (string.IsNullOrWhiteSpace(id) || !Export.isValidPaymentLink(id))
                    {
                        Response.Redirect("/Main/Index");
                    }
                    Session["PaymentID"] = id;
                }

                //Direct Student Login By External User

                
                //string idd = Export.EncryptWithKey("2110230067", "GLASTUDENTLOGIN");
                //string empcodee2 = Export.EncryptWithKey("hemanta.kuiry@gla.ac.in", "GLASTUDENTLOGIN");

                if (Request.QueryString["RefStuId"] != null && Request.QueryString["RefStuId"]?.ToString().Length > 0 && Request.QueryString["RefEmailId"] != null && Request.QueryString["RefEmailId"]?.ToString().Length > 0)
                {
                    string id = Export.DecryptWithKey(Request.QueryString["RefStuId"].ToString(), "GLASTUDENTLOGIN");
                    string empcode = Export.DecryptWithKey(Request.QueryString["RefEmailId"].ToString(), "GLASTUDENTLOGIN");

                    if (!string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(empcode))
                    {
                        DataTable dt = ExecuteMe.Select("SELECT * FROM student_master WHERE Student_ID='" + id+"'", Connection.Attendance.ToString());
                        if (dt.Rows.Count > 0)
                        {
                            dt = ExecuteMe.Select("SELECT IFNULL(MRollNo,'') 'RollNo',User_ID,`Password` FROM student_master A,student_semester B,student_login C WHERE A.Student_ID=B.Student_ID AND B.MRollNo=C.User_ID and A.Student_ID=" + id, Connection.Attendance.ToString());
                            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString().Length > 0)
                            {
                                //Regular student login
                                Export.InsertMe(empcode.ToLower(), "External Access", "External Access", "LMS->STUDENT", dt.Rows[0]["RollNo"].ToString().ToUpper(), false, false, false, false, "Valid");
                                Authenticate aa = new Authenticate();
                                aa.Username = Export.Base64Encode(dt.Rows[0]["RollNo"].ToString().ToUpper());
                                aa.Password = Export.Base64Encode(Export.EncryptOrDecrypt(dt.Rows[0]["Password"].ToString()));
                                aa.UserType = Export.Base64Encode("Regular Student");
                                aa.LoginType = Export.Base64Encode("Login");
                                aa.Image = Export.Base64Encode("DirectLogin");
                                ContentResult st = NewLoginFunction(aa);
                                string content = st.Content;
                                if (st.Content.ToString().Contains("Ok:"))
                                {
                                    return RedirectToAction("IndexOnline", "Home");
                                }
                                else
                                {
                                    return RedirectToAction("Index", "Main");
                                }
                            }
                            else
                            {
                                //new admission student login
                                dt = ExecuteMe.Select("SELECT A.Mode_GLAU_Rgno,B.MyPassword FROM student_master A,lms.signup_student_master_temp B WHERE A.Mode_GLAU_Rgno=B.Mode_GLAU_Rgno AND A.Student_ID='" + id+"'", Connection.Attendance.ToString());
                                Export.InsertMe(empcode.ToLower(), "External Access", "External Access", "LMS->STUDENT", dt.Rows[0]["Mode_GLAU_Rgno"].ToString(), false, false, false, false, "Valid");
                                Authenticate aa = new Authenticate();
                                aa.Username = Export.Base64Encode(dt.Rows[0]["Mode_GLAU_Rgno"].ToString().ToUpper());
                                aa.Password = Export.Base64Encode(dt.Rows[0]["MyPassword"].ToString());
                                aa.UserType = Export.Base64Encode("New Admission");
                                aa.LoginType = Export.Base64Encode("Login");
                                aa.Image = Export.Base64Encode("DirectLogin");
                                ContentResult st = NewLoginFunction(aa);
                                string content = st.Content;
                                if (st.Content.ToString().Contains("Ok:"))
                                {
                                    return RedirectToAction("NoDues", "NewAdmission");
                                }
                                else
                                {
                                    return RedirectToAction("Index", "Main");
                                }
                            }
                        }
                    }
                }


                TempData["Load"] = Export.EncryptOrDecrypt("HomeLoad");
            }
            catch(Exception)
            {
                Response.Redirect("/Main/Index");
            }
            return View();
        }

        public ActionResult DirectLogin()
        {
            if (Request.QueryString.Count == 5)
            {
                int tot = DateTime.Now.Month + DateTime.Now.Year + DateTime.Now.Day + DateTime.Now.Hour;
                if (Request.QueryString["ECode"] != null && Request.QueryString["SCode"] != null && Request.QueryString["EType"] != null && Request.QueryString["EType"] == "MA" && Request.QueryString["EntrySes"] != null && Request.QueryString["EntrySes"].Length == 7 && Request.QueryString["ED"] != null)//&& Request.QueryString["ED"].ToString() == (tot).ToString()
                {
                    DataTable dt = ExecuteMe.Select("Select * from salary_management.mission_admission_mapping_permission where `Session`='" + Request.QueryString["EntrySes"].ToString() + "' And Employee_Code='" + Request.QueryString["ECode"].ToString() + "' And EnableSalaryLogin='Yes'", "Student");
                    if (dt.Rows.Count <= 0)
                    {
                        Response.Redirect("/Main/Index");
                    }
                    else
                    {
                        string empname = "Temporary";
                        string emprole = "Temporary";
                        {
                            DataTable dt1 = ExecuteMe.Select("Select first_name,Type from salary_management.emp_master A, salary_management.user_login B where A.employee_code=B.Employee_Code And UPPER(A.employee_code)='" + Request.QueryString["ECode"].Trim().ToUpper() + "'", "Student");
                            if (dt1.Rows.Count > 0)
                            {
                                empname = dt1.Rows[0][0].ToString();
                                emprole = dt1.Rows[0][1].ToString();
                            }
                            else
                            {
                                Response.Redirect("/Main/Index");

                            }
                        }
                        {
                            DataTable dtPass = ExecuteMe.Select("SELECT Field FROM lms.main_dir", "Lms");
                            if (dtPass.Rows.Count > 0)
                            {
                                Export.InsertMe(Request.QueryString["ECode"].Trim().ToUpper(), empname, emprole, "SALARY->STUDENT", Request.QueryString["SCode"].Trim().ToUpper(), false, false, false, false, "Valid");
                                Session["Employee_ID"] = Request.QueryString["ECode"].Trim().ToUpper();
                                Authenticate aa = new Authenticate();
                                
                                aa.Username = Export.Base64Encode(Request.QueryString["SCode"].Trim().ToUpper());
                                aa.Password = Export.Base64Encode(Export.EncryptOrDecrypt(dtPass.Rows[0][0].ToString()));
                                aa.UserType = Export.Base64Encode("New Admission");
                                aa.LoginType = Export.Base64Encode("Login");
                                aa.Image = Export.Base64Encode("DirectLogin");
                             
                                ContentResult st = NewLoginFunction(aa);
                                string content = st.Content;
                                if (st.Content.ToString().Contains("Ok:"))
                                {
                                    Response.Redirect(st.Content.Replace("Ok:", ""));
                                }
                                else
                                {
                                    Response.Redirect("/Main/Index");
                                }
                            }
                            else
                            {
                                Response.Redirect("/Main/Index");
                            }
                        }
                    }

                }
                else
                {
                    Response.Redirect("/Main/Index");
                }
            }
            else
            {
                if (Request.QueryString.Count == 2)
                {

                    if (Request.QueryString["ECode"] != null && Request.QueryString["SCode"] != null)
                    {
                        string query = "update hostel.employee set logintime = null where UPPER(employee_code) = '" + Request.QueryString["ECode"].Trim().ToUpper() + "' And logintime is not NULL";

                        DataTable dt = ExecuteMe.Select("Select if(NOW()<=ADDDATE(logintime,INTERVAL 60 SECOND),'1','0') 'Status' from hostel.employee where UPPER(employee_code)='" + Request.QueryString["ECode"].Trim().ToUpper() + "' And logintime is not NULL", "Student");
                        if (dt.Rows.Count <= 0)
                        {
                            Response.Redirect("/Main/Index");
                        }
                        else
                        {
                            if (dt.Rows[0][0].ToString() != "1")
                            {
                                Response.Redirect("/Main/Index");
                            }
                            else
                            {
                                {
                                    ExecuteMe.DeleteInsertUpdate(query, "Student");
                                }
                                string empname = "Temporary";
                                string emprole = "Temporary";
                                {
                                    DataTable dt1 = ExecuteMe.Select("Select first_name,Type from salary_management.emp_master A, salary_management.user_login B where A.employee_code=B.Employee_Code And UPPER(A.employee_code)='" + Request.QueryString["ECode"].Trim().ToUpper() + "'", "Student");
                                    if (dt1.Rows.Count > 0)
                                    {
                                        empname = dt1.Rows[0][0].ToString();
                                        emprole = dt1.Rows[0][1].ToString();
                                    }
                                    else
                                    {
                                        Response.Redirect("/Main/Index");

                                    }
                                }

                                DataTable dtPass = ExecuteMe.Select("SELECT Field FROM lms.main_dir", "Lms");
                                if (dtPass.Rows.Count > 0)
                                {
                                    Export.InsertMe(Request.QueryString["ECode"].Trim().ToUpper(), empname, emprole, "LMS->STUDENT", Request.QueryString["SCode"].Trim().ToUpper(), false, false, false, false, "Valid");

                                    Session["Employee_ID"] = Request.QueryString["ECode"].Trim().ToUpper();
                                    Authenticate aa = new Authenticate();
                                    aa.Username = Export.Base64Encode(Request.QueryString["SCode"].Trim().ToUpper());
                                    aa.Password = Export.Base64Encode(Export.EncryptOrDecrypt(dtPass.Rows[0][0].ToString()));
                                    aa.UserType = Export.Base64Encode("New Admission");
                                    aa.LoginType = Export.Base64Encode("Login");
                                    aa.Image = Export.Base64Encode("DirectLogin");
                                    ContentResult st = NewLoginFunction(aa);
                                    string content = st.Content;
                                    if (st.Content.ToString().Contains("Ok:"))
                                    {
                                        Response.Redirect(st.Content.Replace("Ok:", ""));
                                    }
                                    else
                                    {
                                        Response.Redirect("/Main/Index");
                                    }
                                }
                                else
                                {
                                    Response.Redirect("/Main/Index");
                                }
                            }
                        }
                    }
                    else
                    {
                        Response.Redirect("/Main/Index");
                    }
                }
                else
                {
                    Response.Redirect("/Main/Index");
                }
            }

            return View();
        }
        public ActionResult Index2()
        {
            TempData["Load"] = Export.EncryptOrDecrypt("HomeLoad");
            ViewBag.Slider = Export.GetPosters();

            return View();
        }
        public ActionResult Home()
        {
            TempData["Load"] = Export.EncryptOrDecrypt("HomeLoad");
            ViewBag.Slider = Export.GetPosters();
            return View();
        }

        [HttpPost]
        public ActionResult GetPoster()
        {
            if (!(TempData.Peek("Load") != null && Export.EncryptOrDecrypt("HomeLoad") == TempData.Peek("Load").ToString()))
            {
                return null;
            }
            else
            {
                return Json(Export.GetPosters(), JsonRequestBehavior.DenyGet);
            }
        }
        [HttpPost]
        public ActionResult GetSliderImage()
        {
            Session["FrontSlider"] = "";
            List<DropdownTextValue> list = new List<DropdownTextValue>();

            for (int i = 148429037; i < 148429060; i++)
            {
                list.Add(new DropdownTextValue
                {
                    Text = "http://glauniversity.in:8101/" + i + ".jpg",
                    Value = "dddd",
                });

            }
            Session["FrontSlider"] = list;
            return View("~/Views/Main/Index.cshtml"); ;
        }

        public ActionResult AfterLogin()
        {
            if (Session["Temp_User_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                ViewBag.LockPage = "";
                if(Export.LockPage("GLAMS Notification") == true)
                {
                    ViewBag.LockPage = "GLAMS Notification";
                } else if(Export.LockPage("Personal Details") == true)
                {
                    ViewBag.LockPage = "Personal Details";
                }
                else if (Export.LockPage("Club Registration") == true)
                {
                    ViewBag.LockPage = "Club Registration";
                }
                else if (Export.LockPage("Aadhar Validate") == true)
                {
                    Session["Feedback"] = "Aadhar Validate";
                    ViewBag.feedback = "Aadhar Validate";
                    ViewBag.LockPage = "Aadhar Validate";
                }
                else if (Export.LockPage("Previous Semester Subjects") == true)
                {
                    Session["Feedback"] = "Previous Semester Subjects";
                    ViewBag.feedback = "Previous Semester Subjects";
                    ViewBag.LockPage = "Previous Semester Subjects";
                }
                else if (Export.LockPage("Questionnaire") == true)
                {
                    Session["Feedback"] = "Questionnaire";
                    ViewBag.feedback = "Questionnaire";
                    ViewBag.LockPage = "Questionnaire";
                }
                else if (Export.LockPage("Subjects") == true)
                {
                    Session["Feedback"] = "Subjects";
                    ViewBag.feedback = "Subjects";
                    ViewBag.LockPage = "Subjects";
                }
                else if (Export.LockPage("Offer Letter") == true)
                {
                    Session["Feedback"] = "Offer Letter";
                    ViewBag.feedback = "Offer Letter";
                    ViewBag.LockPage = "Offer Letter";
                }
                
                else
                {
                    Session["Student_Name"] = Session["Temp_User_Name"];
                    return Redirect("/Home/Index");
                }
                return View();
            }
        }
        [HttpPost]
        public ActionResult loginfunction(Authenticate dd)//string userid, string password, string myop
        {

            if (!(TempData.Peek("Load") != null && Export.EncryptOrDecrypt("HomeLoad") == TempData.Peek("Load").ToString()))
            {
                return Content("Sorry! Invalid Service Access");
            }

            if (Session["CaptchaCode"] == null)
            {
                return Content("Sorry! You Have Not Entered Valid Captcha.");
            }
            else
            {
                if (dd.Image != Export.DecryptWithoutHour(Session["CaptchaCode"].ToString()))
                {
                    return Content("Sorry! You Have Entered Invalid Captcha.");
                }
            }

            if (dd.Username.Trim().Contains("GLA"))
            {
                dd.UserType = "New Admission";
            }
            else
            {
                dd.UserType = "Regular Student";
            }
            string mytype = dd.UserType;
            string userid = dd.Username.Trim();
            string password = dd.Password;
            string myop = dd.LoginType;


            userid = userid.ToUpper().Trim();

            if (Export.IsAlphaNumeric(userid) == false)
            {
                return Content("Sorry! You Have Entered Invalid User Id.");
            }

            MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            DataTable dtPrep = ExecuteMe.Select("SELECT * FROM `prepfeedbacktypes`", "Student");
            if (myop == "Login")
            {
                if (mytype == "Regular Student")
                {
                    DataTable dr3 = ExecuteMe.Select("select studnetcorner from barriers", "Student");
                    if (dr3.Rows.Count > 0)
                    {
                        if (dr3.Rows[0][0].ToString() == "Activated")
                        {
                            string query = "select * from student_login where User_ID = '" + userid.ToUpper() + "'";
                            MySqlCommand cmd = new MySqlCommand(query, conn);
                            MySqlDataAdapter adp = new MySqlDataAdapter(cmd);
                            DataTable dt1 = new DataTable();
                            adp.Fill(dt1);

                            if (dt1.Rows.Count > 0)
                            {
                                if (dt1.Rows[0]["WebActive"].ToString() != "1")
                                {
                                    return Content("Sorry! Your Student Corner Web Login Has Been Disabled.");
                                }


                                query = "select * from main_dir";
                                DataTable maint = ExecuteMe.Select(query, "Student");

                                string mp = "";
                                if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();

                                if (Export.EncryptOrDecrypt(dt1.Rows[0]["ParentPassword"].ToString()) == password || Export.EncryptOrDecrypt(dt1.Rows[0][1].ToString()) == password || mp == Export.EncryptOrDecrypt(password))
                                {
                                    string logtype = "Student";
                                    if (Export.EncryptOrDecrypt(dt1.Rows[0]["ParentPassword"].ToString()) == password)
                                    {
                                        logtype = "Student - Parent";
                                    }
                                    else
                                    {
                                        if (mp == Export.EncryptOrDecrypt(password))
                                        {
                                            logtype = "Student - Master Key";
                                        }
                                    }
                                    {
                                        query = "select Student_ID from student_master_exam where University_Roll_No = '" + userid + "'";
                                        DataTable dt2 = ExecuteMe.Select(query, "Exam");
                                        try
                                        {
                                            if (dt2.Rows.Count > 0)
                                            {
                                                query = "select Student_FName,Tag,B.Semester,B.Status,Session,C.Code,C.MinQual,MinPer,MinPCM,Relaxation,MinAge,C.Branch,A.Gender,Lib_Code,B.EStudent_ID from student_master A,student_semester B,course C where A.Student_ID=B.Student_ID And C.Code=B.Course_Code And A.Student_ID = '" + dt2.Rows[0][0].ToString() + "'";
                                                DataTable dt3 = ExecuteMe.Select(query, "Student");

                                                if (dt3.Rows[0]["Status"].ToString() == "LT")
                                                {
                                                    return Content("Sorry! This Utility Can Not Be Used By Left Students..");
                                                }
                                                if (dt3.Rows[0]["Status"].ToString() == "I")
                                                {
                                                    return Content("Sorry! This Utility Can Not Be Used By In-Active Students..");

                                                }

                                                query = "select * from homeurl";
                                                DataTable maint1 = ExecuteMe.Select(query, "Student");

                                                Session["Home"] = maint1.Rows[0][0].ToString();

                                                Session["Student_Name"] = Export.ToTitle(dt3.Rows[0][0].ToString());
                                                Session["LibCode"] = dt3.Rows[0]["Lib_Code"].ToString();
                                                Session["Student_ID"] = dt2.Rows[0][0].ToString();
                                                Session["Student_RNO"] = userid.Trim();

                                                Session["Type"] = "Student";
                                                Session["AddType"] = "Old";
                                                Session["Tag"] = dt3.Rows[0]["Tag"].ToString() + " : " + dt3.Rows[0]["Semester"].ToString() + (dt3.Rows[0]["Semester"].ToString() != "PO" ? " Sem." : "");
                                                Session["AddSession"] = dt3.Rows[0][4].ToString();
                                                Session["Details"] = Export.ToTitle(dt3.Rows[0]["Student_FName"].ToString()) + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt3.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt3.Rows[0]["Branch"].ToString() + "#" + dt2.Rows[0][0].ToString() + "#" + dt3.Rows[0]["Gender"].ToString();
                                                Session["KeepLogin"] = "Alive";

                                                //New Conditions For Details
                                                int dt33 = ExecuteMe.DeleteInsertUpdate("insert into login_logs values ('" + Session["Student_RNO"].ToString() + "','" + logtype + "',now(),'" + Request.UserHostAddress + "')", "Student");
                                                {
                                                    query = "SELECT Tag,Site from siteurls where Type='Tags' order by Tag";
                                                    DataTable dt31 = ExecuteMe.Select(query, "Student");
                                                    Session["Base"] = dt31;

                                                    DataRow[] DRS = dt31.Select("Tag='BaseUrlExamPhotoEncrypted'");
                                                    if (DRS.Length > 0)
                                                    {
                                                        Session["Student_Photo"] = DRS[0]["Site"] + "/" + dt3.Rows[0]["EStudent_ID"].ToString() + ".jpg";
                                                    }
                                                }
                                                HttpContext.Application.Lock();
                                                HttpContext.Application["NOF_USER"] = (int)HttpContext.Application["NOF_USER"] + 1;
                                                HttpContext.Application.UnLock();
                                                bool chk = Export.LockPage("GLAM");
                                                if (chk == true && dt3.Rows[0]["Semester"].ToString() != "PO")
                                                {
                                                    return Content("Ok:/Login/AfterLogin?direct=No");
                                                }
                                                else if (dtPrep.Rows[0]["StudentHome"].ToString() == "Yes")
                                                {
                                                    return Content("Ok:/Home/Index");
                                                }
                                                else
                                                {
                                                    return Content("Ok:/Home/TempHome");
                                                }
                                            }
                                            else
                                            {
                                                return Content("Sorry! Error During Login.");
                                            }
                                        }
                                        catch (Exception E)
                                        {
                                            string ss = E.ToString();
                                            return Content("Sorry! Error During Login..");
                                        }
                                    }
                                }
                                else
                                {
                                    return Content("Sorry! Student Login-Id And Password Mismatched..");
                                }
                            }
                            else
                            {
                                return Content("Sorry! Student Login-Id Not Exist..");
                            }
                        }

                        else
                        {
                            return Content("Sorry! This Feature Has Been Temporarily Disabled..");
                        }
                    }
                    else
                    {
                        return Content("Sorry! This Feature Has Been Temporarily Disabled..");
                    }
                }
                else
                {
                    if (mytype == "New Admission")
                    {
                        DataTable dr3 = ExecuteMe.Select("select * from barriers", "Lms");
                        if (dr3.Rows.Count > 0)
                        {
                            if (dr3.Rows[0][0].ToString() == "Activated")
                            {
                                {
                                    string query = "select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',IF(Session=(SELECT CurrentSession FROM gla_student_management.campus_session_mapping C WHERE C.CampusCode=B.CampusCode AND C.ApplicationCode=" + (int)Application.LMS + " AND IsActive=1 and AdmissionSubSession=A.AdmitSemMode),'Y','N') 'Ses'  from student_master_temp B where Mode_GLAU_Rgno = '" + userid.ToUpper() + "'";
                                    DataTable dt1 = ExecuteMe.Select(query, "Lms");

                                    if (dt1.Rows.Count > 0)
                                    {
                                        string mp = "";
                                        query = "select * from main_dir";
                                        DataTable maint = ExecuteMe.Select(query, "Lms");
                                        if (dt1.Rows[0]["Ses"].ToString() == "N")
                                        {
                                            if (maint.Rows.Count > 0) mp = maint.Rows[0][1].ToString();
                                            if (mp != Export.EncryptOrDecrypt(password))
                                            {
                                                return Content("Sorry! Student Login-Id Not Exist..");

                                            }
                                        }
                                        else
                                        {
                                            if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();
                                        }
                                        if (dt1.Rows[0]["MyPassword"].ToString() == password || mp == Export.EncryptOrDecrypt(password))
                                        {
                                            {
                                                //try
                                                {
                                                    {
                                                        query = "select Distinct Tag,Code,MinQual,MinPer,MinPCM,Relaxation,MinAge from course where Type='" + dt1.Rows[0]["Nature_Prog"].ToString() + "' And Course_Name='" + dt1.Rows[0]["Course"].ToString() + "' And Branch='" + dt1.Rows[0]["Branch"].ToString() + "'   And Semester='" + dt1.Rows[0]["Semester"].ToString() + "' And Admission_Type='" + dt1.Rows[0]["Admission_Type"].ToString() + "'";
                                                        DataTable dt3 = ExecuteMe.Select(query, "Lms");

                                                        if (dt1.Rows[0]["Status"].ToString() == "Student Withdrawn->LMS")
                                                        {
                                                            return Content("Sorry! This Utility Can Not Be Used By Left Students..");
                                                        }

                                                        Session["Student_Name"] = Export.ToTitle(dt1.Rows[0]["MyName"].ToString());
                                                        Session["Student_ID"] = dt1.Rows[0]["Student_ID"].ToString();
                                                        Session["Student_RNO"] = userid.Trim().ToUpper();
                                                        Session["Type"] = "Student";
                                                        Session["AddType"] = "New";
                                                        Session["MyType"] = "LMS";
                                                        Session["Tag"] = dt3.Rows[0]["Tag"].ToString() == "" ? "NA" : dt3.Rows[0]["Tag"].ToString() + " [ Sem.:NA ] ";
                                                        if (dt1.Rows[0]["LockMe"].ToString() == "Yes")
                                                            Session["LockMe"] = "Yes";
                                                        else
                                                        {
                                                            Session["LockMe"] = "No";
                                                        }
                                                        Session["AddSession"] = dt1.Rows[0]["Session"].ToString();


                                                        query = "Select  AllowRelax,ValidationPattern from lms.signup_student_eligibility where GLARegNo='" + Session["Student_RNO"].ToString() + "'";
                                                        DataTable dt3_ = ExecuteMe.Select(query, "Lms");
                                                        if (dt3_.Rows.Count > 0)
                                                        {
                                                            string rlx = dt3_.Rows[0][0].ToString();
                                                            string[] ss1 = dt3_.Rows[0][1].ToString().Split('#');
                                                            string pd = "";
                                                            if (rlx == "0")
                                                            {
                                                                pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#0#" + ss1[5];
                                                            }
                                                            else
                                                            {
                                                                pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#" + ss1[4] + "#" + ss1[5];
                                                            }
                                                            Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + pd + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                                        }
                                                        else
                                                        {
                                                            Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                                        }

                                                        ExecuteMe.DeleteInsertUpdate("insert into login_logs values ('" + Session["Student_RNO"].ToString() + "','New Student',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')", "Lms");

                                                        query = "select * from gla_student_management.homeurl";
                                                        DataTable maint1 = ExecuteMe.Select(query, "Lms");

                                                        Session["Home"] = maint1.Rows[0][0].ToString();
                                                        {
                                                            query = "SELECT Tag,Site from gla_student_management.siteurls where Type='Tags' order by Tag";
                                                            DataTable dt31 = ExecuteMe.Select(query, "Lms");

                                                            Session["Base"] = dt31;
                                                            Session["Student_Photo"]="";
                                                            DataRow[] DRS = dt31.Select("Tag='BaseUrlExamPhoto'");
                                                            if (DRS.Length > 0)
                                                            {
                                                                Session["Student_Photo"] = DRS[0]["Site"] + "/" + userid.Trim() + ".jpg";
                                                            }
                                                        }
                                                        if (!string.Equals(dt1.Rows[0]["Branch"].ToString(), "NOT YET DECIDED", StringComparison.OrdinalIgnoreCase))
                                                        {

                                                            if (dt1.Rows[0]["New_Student_ID"].ToString().Trim().Length <= 0)
                                                            {
                                                                return Content("Ok:../NewAdmissionPersonal.aspx");
                                                            }
                                                            else
                                                            {
                                                                return Content("Ok:../NewAdmissionNoDuesPanel.aspx");
                                                            }
                                                        }
                                                        else
                                                        {
                                                            return Content("Ok:../StudentExtraPage.aspx?Type=" + Export.EncryptOrDecrypt("ServiceMyBranchNotFoundService"));
                                                        }
                                                    }
                                                }
                                                //catch (Exception E)
                                                {
                                                    return Content("Sorry! Error During Login..");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            return Content("Sorry! Student Login-Id And Password Mismatched..");
                                        }
                                    }
                                }
                                {
                                    string query = "select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',IF(Session=(SELECT CurrentSession FROM gla_student_management.campus_session_mapping C WHERE C.CampusCode=B.CampusCode AND C.ApplicationCode=" + (int)Application.LMS + " AND IsActive=1 and AdmissionSubSession=A.AdmitSemMode),'Y','N') 'Ses'  from signup_student_master_temp B where Mode_GLAU_Rgno = '" + userid.ToUpper() + "'";
                                    DataTable dt1 = ExecuteMe.Select(query, "Lms");

                                    if (dt1.Rows.Count > 0)
                                    {
                                        string mp = "";
                                        query = "select * from main_dir";
                                        DataTable maint = ExecuteMe.Select(query, "Lms");
                                        if (dt1.Rows[0]["Ses"].ToString() == "N")
                                        {
                                            if (maint.Rows.Count > 0) mp = maint.Rows[0][1].ToString();
                                            if (mp != Export.EncryptOrDecrypt(password))
                                            {
                                                return Content("Sorry! Student Login-Id Not Exist For New Admission..");
                                            }
                                        }
                                        else
                                        {
                                            if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();
                                        }
                                        if (dt1.Rows[0]["MyPassword"].ToString() == password || mp == Export.EncryptOrDecrypt(password))
                                        {
                                            {
                                                //try
                                                {
                                                    {
                                                        if (dt1.Rows[0]["Status"].ToString() == "Student Withdrawn->LMS")
                                                        {
                                                            return Content("Sorry! This Utility Can Not Be Used By Left Students..");
                                                        }


                                                        Session["Student_Name"] = Export.ToTitle(dt1.Rows[0]["MyName"].ToString());
                                                        Session["Student_ID"] = dt1.Rows[0]["ReferenceNo"].ToString();
                                                        Session["Student_RNO"] = userid.Trim().ToUpper();
                                                        Session["Type"] = "Student";
                                                        Session["AddType"] = "Test";
                                                        Session["Tag"] = "Course : " + dt1.Rows[0]["Course"] + ",[Sem: " + dt1.Rows[0]["Semester"] + "]";
                                                        Session["MyType"] = "LMS";
                                                        if (dt1.Rows[0]["LockMe"].ToString() == "Yes")
                                                            Session["LockMe"] = "Yes";
                                                        else
                                                        {
                                                            Session["LockMe"] = "No";
                                                        }
                                                        Session["AddSession"] = dt1.Rows[0]["Session"].ToString();

                                                        ExecuteMe.Select("insert into login_logs values ('" + Session["Student_RNO"].ToString() + "','New Student - Test',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')", "Lms");

                                                        query = "select * from gla_student_management.homeurl";
                                                        DataTable maint1 = ExecuteMe.Select(query, "Lms");

                                                        Session["Home"] = maint1.Rows[0][0].ToString();
                                                        {
                                                            query = "SELECT Tag,Site,HomePage from gla_student_management.siteurls where Type in ('Tags','WebService') order by Tag";
                                                            DataTable dt31 = ExecuteMe.Select(query, "Lms");

                                                            Session["Base"] = dt31;
                                                            DataRow[] DRS = dt31.Select("Tag='BaseUrlExamPhoto'");
                                                            if (DRS.Length > 0)
                                                            {
                                                                Session["Student_Photo"] = DRS[0]["Site"] + "/" + userid.Trim() + ".jpg";
                                                            }
                                                        }

                                                        if (dt1.Rows[0]["Course"].ToString() == "")
                                                        {
                                                            Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#Course N/A#NA#NOT YET DECIDED#0#0#0#0#15#NOT YET DECIDED#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                                            return Content("Ok:/NewAdmission/EducationalSignUp");
                                                        }
                                                        else
                                                        {
                                                            query = "select Distinct Tag,Code,MinQual,MinPer,MinPCM,Relaxation,MinAge from course where Type='" + dt1.Rows[0]["Nature_Prog"].ToString() + "' And Course_Name='" + dt1.Rows[0]["Course"].ToString() + "' And Branch='" + dt1.Rows[0]["Branch"].ToString() + "'  And Semester='" + dt1.Rows[0]["Semester"].ToString() + "' And Admission_Type='" + dt1.Rows[0]["Admission_Type"].ToString() + "'";
                                                            DataTable dt3 = ExecuteMe.Select(query, "Lms");

                                                            query = "Select  AllowRelax,ValidationPattern from lms.signup_student_eligibility where GLARegNo='" + Session["Student_RNO"].ToString() + "'";
                                                            DataTable dt3_ = ExecuteMe.Select(query, "Lms");
                                                            if (dt3_.Rows.Count > 0)
                                                            {
                                                                string rlx = dt3_.Rows[0][0].ToString();
                                                                string[] ss1 = dt3_.Rows[0][1].ToString().Split('#');
                                                                string pd = "";
                                                                if (rlx == "0")
                                                                {
                                                                    pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#0#" + ss1[5];
                                                                }
                                                                else
                                                                {
                                                                    pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#" + ss1[4] + "#" + ss1[5];
                                                                }
                                                                Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + pd + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                                            }
                                                            else
                                                            {
                                                                Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                                            }



                                                            if (dt1.Rows[0]["Branch"].ToString().ToUpper() != "NOT YET DECIDED")
                                                            {
                                                                if (dt1.Rows[0]["Academic_Last"].ToString().Trim().Length > 0 && dt1.Rows[0]["Resident_Last"].ToString().Trim().Length > 0 && dt1.Rows[0]["Educational_Last"].ToString().Trim().Length > 0)
                                                                {
                                                                    return Content("Ok:/NewAdmission/PersonalDeatilsUpdate?step=3");
                                                                }
                                                                else
                                                                {
                                                                    if (dt1.Rows[0]["Academic_Last"].ToString().Trim().Length < 0)
                                                                    {
                                                                        return Content("Ok:/NewAdmission/EducationalSignUp?step=1");
                                                                    }
                                                                    else
                                                                    {
                                                                        if (dt1.Rows[0]["Resident_Last"].ToString().Trim().Length < 0)
                                                                        {
                                                                            return Content("Ok:/NewAdmission/EducationalSignUp?step=1");
                                                                        }
                                                                        else
                                                                        {
                                                                            if (dt1.Rows[0]["Educational_Last"].ToString().Trim().Length < 0)
                                                                            {
                                                                                return Content("Ok:/NewAdmission/EducationalSignUp?step=2");
                                                                            }
                                                                            else
                                                                            {
                                                                                return Content("Ok:/NewAdmission/EducationalSignUp?step=1");
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            else
                                                            {
                                                                return Content("Sorry! Invalid Branch Mapped With The Student..");
                                                            }
                                                        }
                                                    }
                                                }
                                                //catch (Exception E)
                                                {
                                                    return Content("Sorry! Error During Login..");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            return Content("Sorry! Student Login-Id And Password Mismatched..");
                                        }
                                    }
                                }
                                return Content("Sorry! Student Login-Id Not Exist..");
                            }

                            else
                            {
                                return Content("Sorry! This Feature Has Been Temporarily Disabled..");
                            }
                        }
                        else
                        {
                            return Content("Sorry! This Feature Has Been Temporarily Disabled..");
                        }
                    }

                    else
                    {
                        return Content("Wait! This Feature Would Be Available Soon..");
                    }
                }
            }

            return Content("Invalid Access Selected");
        }


        [HttpPost]
        public ContentResult NewLoginFunction(Authenticate dd)//string userid, string password, string myop
        {
            {
                dd.Username = Export.Base64Decode(dd.Username);
                dd.Password = Export.Base64Decode(dd.Password);
                dd.LoginType = Export.Base64Decode(dd.LoginType);
                dd.UserType = Export.Base64Decode(dd.UserType);
                dd.Image = Export.Base64Decode(dd.Image);
                dd.RedirectParam = Export.Base64Decode(dd.RedirectParam);
            }

            dd.Username = dd.Username.ToUpper();
            if (dd.Image != "DirectLogin")
            {
                if (!(TempData.Peek("Load") != null && Export.EncryptOrDecrypt("HomeLoad") == TempData.Peek("Load").ToString())) return Content("Sorry! Invalid Service Access");

                if (Session["AllowDirect"] == null)
                {
                    if (Session["CaptchaCode"] == null) return Content("Sorry! You Have Not Entered Valid Captcha.");
                    else if (dd.Image != Export.DecryptWithoutHour(Session["CaptchaCode"].ToString())) return Content("Sorry! You Have Entered Invalid Captcha.");
                }

                dd.UserType = "Regular Student";
                if (dd.Username.Trim().Contains("GLA")) dd.UserType = "New Admission";

            }

            string mytype = dd.UserType;
            string userid = dd.Username.Trim();
            string password = dd.Password;
            string myop = dd.LoginType;

            if (Session["AllowDirect"] != null) 
                password = Export.Decrypt(Session["AllowDirect"].ToString());

            Session["AllowDirect"] = null;

            userid = userid.ToUpper().Trim();

            if (Export.IsAlphaNumeric(userid) == false) return Content("Sorry! You Have Entered Invalid User Id.");


            MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);

            if (myop == "Login")
            {
                if (mytype == "Regular Student")
                {
                    Session["HideMenu"] = "No";

                    DataTable dr3 = ExecuteMe.Select("select studnetcorner from barriers", "Student");
                    if (dr3.Rows.Count <= 0 || dr3.Rows[0][0].ToString() != "Activated") return Content("Sorry! This Feature Has Been Temporarily Disabled");
                    {
                        DataTable dt1 = ExecuteMe.Select("select * from student_login where User_ID = '" + userid.ToUpper().Trim() + "'", "Attendance");
                        if (dt1.Rows.Count <= 0) return Content("Sorry! Regular Student Login-Id Not Exist..");
                        if (dt1.Rows[0]["WebActive"].ToString() != "1") return Content("Sorry! Your Student Corner Web Login Has Been Disabled.");

                        string mp = "";
                        DataTable maint = ExecuteMe.Select("select * from main_dir", "Student");
                        if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();

                        if (!(Export.EncryptOrDecrypt(dt1.Rows[0]["ParentPassword"].ToString()) == password || Export.EncryptOrDecrypt(dt1.Rows[0][1].ToString()) == password || mp == Export.EncryptOrDecrypt(password))) return Content("Sorry! Regular Student Login-Id And Password Mismatched..");
                        else
                        {
                            string logtype = "Student";
                            if (Export.EncryptOrDecrypt(dt1.Rows[0]["ParentPassword"].ToString()) == password) logtype = "Student - Parent";
                            if (mp == Export.EncryptOrDecrypt(password)) logtype = "Student - Master Key";

                            DataTable dt2 = ExecuteMe.Select("select Student_ID from student_master_exam where University_Roll_No = '" + userid + "'", "Exam");
                            if (dt2.Rows.Count <= 0) return Content("Sorry! Regular Student Login-Id With Roll No Not Exist..");
                            else
                            {
                                DataTable dt3 = ExecuteMe.Select("select Student_FName,Tag,B.Semester,B.Status,Session,C.Code,C.MinQual,MinPer,MinPCM,Relaxation,MinAge,C.Branch,A.Gender,Lib_Code,C.Type,B.AdmitSemMode,D.CampusName,D.CampusCode,A.Mode_GLAU_Rgno,B.AdmissionSubSession,B.EStudent_ID from student_master A,student_semester B,course C,campus_master D where A.Student_ID=B.Student_ID And C.Code=B.Course_Code AND B.CampusCode=D.CampusCode And A.Student_ID = '" + dt2.Rows[0][0].ToString() + "'", "Student");
                                if (dt3.Rows[0]["Status"].ToString() == "LT") return Content("Sorry! This Utility Can Not Be Used By Left Students..");
                                if (dt3.Rows[0]["Status"].ToString() == "I") return Content("Sorry! This Utility Can Not Be Used By In-Active Students..");


                                Session["Campus"] = dt3.Rows[0]["CampusName"].ToString() + "#" + dt3.Rows[0]["CampusCode"].ToString();
                                Session["AdmissionSubSession"] = dt3.Rows[0]["AdmissionSubSession"].ToString();

                                MetaDataExtensions metaDataExtensions = new MetaDataExtensions();
                                metaDataExtensions.InitStudentSessions();

                                Session["SemType"] = dt3.Rows[0]["AdmitSemMode"].ToString();
                                Session["AdmitMode"] = dt3.Rows[0]["Type"].ToString();
                                DataTable dtSemType = ExecuteMe.Select("SELECT MySemType from student_semester A, semtocourse B where Student_ID='" + dt2.Rows[0][0].ToString() + "'  And A.Course_Code=B.Course_Code And A.Semester=B.Semester;", "Student");
                                if (dtSemType.Rows.Count > 0) Session["SemType"] = dtSemType.Rows[0][0].ToString();

                                // Session["Student_Name"] = Export.ToTitle(dt3.Rows[0][0].ToString());
                                Session["Temp_User_Name"] = Export.ToTitle(dt3.Rows[0][0].ToString());
                                Session["LibCode"] = dt3.Rows[0]["Lib_Code"].ToString();
                                Session["Student_ID"] = dt2.Rows[0][0].ToString();
                                Session["Student_ID_PER"] = dt2.Rows[0][0].ToString();
                                Session["Student_RNO"] = userid.Trim();
                                Session["Type"] = "Student";
                                Session["AddType"] = "Old";
                                Session["Tag"] = dt3.Rows[0]["Tag"].ToString() + " : " + dt3.Rows[0]["Semester"].ToString() + (dt3.Rows[0]["Semester"].ToString() != "PO" ? " Sem." : "");
                                Session["AddSession"] = dt3.Rows[0][4].ToString();
                                Session["Details"] = Export.ToTitle(dt3.Rows[0]["Student_FName"].ToString()) + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt3.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt3.Rows[0]["Branch"].ToString() + "#" + dt2.Rows[0][0].ToString() + "#" + dt3.Rows[0]["Gender"].ToString();
                                Session["KeepLogin"] = "Alive";
                                Session["Student_RegNo"] = dt3.Rows[0]["Mode_GLAU_Rgno"].ToString();


                                ExecuteMe.DeleteInsertUpdate("insert into login_logs values ('" + Session["Student_RNO"].ToString() + "','" + logtype + "',now(),'" + Request.UserHostAddress + "')", "Student");

                                DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' order by Tag", "Student");
                                Session["Base"] = dt31;
                                Session["Student_Photo"] = "";
                                DataRow[] DRS = dt31.Select("Tag='BaseUrlExamPhotoEncrypted'");
                                if (DRS.Length > 0)
                                {
                                    Session["Student_Photo"] = DRS[0]["Site"] + "/" + dt3.Rows[0]["EStudent_ID"].ToString() + ".jpg";
                                }
                                DataTable dtPrep = ExecuteMe.Select("SELECT * FROM `prepfeedbacktypes`", "Student");

                                HttpContext.Application.Lock();
                                HttpContext.Application["NOF_USER"] = (int)HttpContext.Application["NOF_USER"] + 1;
                                HttpContext.Application.UnLock();

                                
                                Session["RedrectTo"] = "";
                                Session["HideMenu"] = "No";
                                Session["RegularDetailsUpdate"] = "No";
                                if (Session["Campus"].ToString().Split('#')[1] == "103" && RestrictToUpdateDetails(Session["Student_RNO"].ToString(), false) )
                                {
                                    Session["RegularDetailsUpdate"] = "Yes";
                                    Session["RedrectTo"] = string.Empty;
                                    Session["HideMenu"] = "Yes";
                                    Session["New_Student_ID"] = Session["Student_ID"];
                                    Session["Student_Name"] = Session["Temp_User_Name"];

                                    return Content("Ok:/Home/EditRegularDetailsStudent?direct=No");
                                }

                                DataTable dtBlock = ExecuteMe.Select("SELECT * FROM notice_block WHERE SeenID='" + Session["Student_RNO"] + "' AND Seen=0", "Salary");

                                //Restrict Multiple login
                                ExecuteMe.DeleteInsertUpdate("INSERT INTO usersessions (UserId, SessionId) VALUES ('" + Session["Student_RNO"] + "', '"+ HttpContext.Session.SessionID + "') ON DUPLICATE KEY UPDATE SessionId = '"+ HttpContext.Session.SessionID + "'", Connection.Attendance.ToString());

                                Session["RedrectTo"] = "/Home/Index";

                                if (dt3.Rows[0]["CampusCode"].ToString() == "103")
                                {
                                    Session["Student_Name"] = Session["Temp_User_Name"];
                                    return Content("Ok:/Home/IndexOnline");
                                }

                                if (Export.LockPage("Aadhar Validate") == true || Export.LockPage("Personal Details") == true || Export.LockPage("GLAMS Notification") == true || Export.LockPage("Club Registration") == true || Export.LockPage("Previous Semester Subjects") == true || Export.LockPage("Questionnaire") == true || Export.LockPage("Subjects") == true || Export.LockPage("Offer Letter") == true)
                                {
                                    return Content("Ok:/Login/AfterLogin?direct=No");
                                }
                                else if (dtPrep.Rows[0]["StudentHome"].ToString() == "Yes")
                                {
                                    Session["Student_Name"] = Session["Temp_User_Name"];
                                    return Content("Ok:/Home/Index");
                                }
                                else
                                {
                                    Session["Student_Name"] = Session["Temp_User_Name"];
                                    return Content("Ok:/Home/TempHome");
                                }

                                //if (dtBlock.Rows.Count > 0)
                                //{
                                //    Session["RedrectTo"] = "/Home/Index";
                                //    return Content("Ok:/Login/AfterLogin?direct=No");
                                //}
                                ////bool chk = Export.LockPage("Personal Details");
                                ////if (chk == true && dt3.Rows[0]["Semester"].ToString() != "PO")
                                ////{
                                ////    return Content("Ok:/Login/AfterLogin?direct=No");
                                ////}
                                //else if (dtPrep.Rows[0]["StudentHome"].ToString() == "Yes")
                                //{
                                //    return Content("Ok:/Home/Index");
                                //}
                                //else
                                //{
                                //    return Content("Ok:/Home/TempHome");
                                //}
                            }
                        }
                    }
                }


                if (mytype == "New Admission")
                {
                    DataTable dr3 = ExecuteMe.Select("select * from barriers", "Lms");
                    if (dr3.Rows.Count <= 0 || dr3.Rows[0][0].ToString() != "Activated") return Content("Sorry! This Feature Has Been Temporarily Disabled");

                    DataTable dt1 = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',B.CampusName,B.CampusCode,A.AdmitSemMode  from lms.student_master_temp A,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
                    if (dt1.Rows.Count > 0)
                    {
                        if (dd.Image != "DirectLogin")
                        {
                            if (dt1.Rows[0]["DisableCurrentLogin"].ToString() == "1") return Content("Sorry! New Admission Student Account Has Been Disabled.");
                            if (dt1.Rows[0]["Status"].ToString().Contains("Withdraw")) return Content("Sorry! This Utility Can Not Be Used By Left Students.");

                            if (dd.Image != "DirectLogin")
                            {
                                DataTable dtRollLogin = ExecuteMe.Select("SELECT Student_ID FROM glauexam.student_semester_exam WHERE Student_ID=(SELECT New_Student_ID FROM lms.student_master_temp WHERE Mode_GLAU_Rgno='" + userid.ToUpper() + "') and MCampusCode!=103;", "Lms");

                                if (dtRollLogin.Rows.Count > 0 && dt1.Rows[0]["LastSessionLogin"].ToString() == "0") return Content("Sorry! Please Use University Roll No. & Password To Login Your Account As New Admission Session Has Been Changed.");
                            }
                        }

                        string mp = "";
                        DataTable maint = ExecuteMe.Select("select * from main_dir", "Lms");
                        if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();
                        if (!(dt1.Rows[0]["MyPassword"].ToString() == password || mp == Export.EncryptOrDecrypt(password))) return Content("Sorry! New Admission Student Login-Id And Password Mismatched.");
                        else
                        {

                            Session["Campus"] = dt1.Rows[0]["CampusName"].ToString() + "#" + dt1.Rows[0]["CampusCode"].ToString();
                            Session["AdmissionSubSession"] = dt1.Rows[0]["AdmitSemMode"].ToString();

                            MetaDataExtensions metaDataExtensions = new MetaDataExtensions();
                            metaDataExtensions.InitStudentSessions();

                            Session["SemType"] = dt1.Rows[0]["AdmitSemMode"].ToString();
                            Session["AdmitMode"] = dt1.Rows[0]["Nature_Prog"].ToString();
                            Session["Student_Name"] = Export.ToTitle(dt1.Rows[0]["MyName"].ToString());
                            Session["Student_ID"] = dt1.Rows[0]["Student_ID"].ToString();
                            Session["Student_ID_PER"] = dt1.Rows[0]["Student_ID"].ToString();
                            Session["Student_RNO"] = userid.Trim().ToUpper();
                            Session["Type"] = "Student";
                            Session["AddType"] = "New";
                            Session["MyType"] = "LMS";
                            Session["LibCode"] = dt1.Rows[0]["Lib_Code"].ToString();
                            Session["New_Student_ID"] = "";
                            Session["Student_RegNo"] = dt1.Rows[0]["Mode_GLAU_Rgno"].ToString();
                            if (dt1.Rows[0]["LockMe"].ToString() == "Yes")
                                Session["LockMe"] = "Yes";
                            else
                            {
                                Session["LockMe"] = "No";
                            }
                            Session["AddSession"] = dt1.Rows[0]["Session"].ToString();
                            Session["AddOffice"] = dt1.Rows[0]["Admission_Office"].ToString();
                            Session["RegularDetailsUpdate"] = "No";

                            DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' order by Tag", "Student");
                            Session["Base"] = dt31;
                            DataRow[] DRS = dt31.Select("Tag='BaseUrlNewAdmissionPhoto'");
                            Session["Student_Photo"] = "";
                            if (DRS.Length > 0)
                            {
                                if (dt1.Rows[0]["New_Student_ID"].ToString().Length > 0)
                                {
                                    DataTable DocID = ExecuteMe.Select("SELECT EDoct_ID from gla_student_management.student_semester where Student_ID='" + dt1.Rows[0]["New_Student_ID"].ToString() + "'", "Attendance");
                                    if (DocID.Rows.Count > 0 && DocID.Rows[0][0].ToString().Length > 0)
                                    {
                                        Session["Student_Photo"] = DRS[0]["Site"] + "/" + DocID.Rows[0][0].ToString() + ".jpg";
                                    }
                                }
                            }

                            DataTable dt3 = ExecuteMe.Select("select Distinct Tag,Code,MinQual,MinPer,MinPCM,Relaxation,MinAge from course where Type='" + dt1.Rows[0]["Nature_Prog"].ToString() + "' And Course_Name='" + dt1.Rows[0]["Course"].ToString() + "' And Branch='" + dt1.Rows[0]["Branch"].ToString() + "'  And Semester='" + dt1.Rows[0]["Semester"].ToString() + "' And Admission_Type='" + dt1.Rows[0]["Admission_Type"].ToString() + "'", "Lms");
                            DataTable dt3_ = ExecuteMe.Select("Select  AllowRelax,ValidationPattern from lms.signup_student_eligibility where GLARegNo='" + Session["Student_RNO"].ToString() + "'", "Lms");
                            if (dt3_.Rows.Count > 0)
                            {
                                string rlx = dt3_.Rows[0][0].ToString();
                                string[] ss1 = dt3_.Rows[0][1].ToString().Split('#');
                                string pd = "";
                                if (rlx == "0")
                                {
                                    pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#0#" + ss1[5];
                                }
                                else
                                {
                                    pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#" + ss1[4] + "#" + ss1[5];
                                }
                                string details = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + pd + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString() + "#" + dt1.Rows[0]["Gender"].ToString();

                                string[] d = details.Split('#');
                                Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + pd + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString() + "#" + dt1.Rows[0]["Gender"].ToString();
                                Session["New_Student_ID"] = dt1.Rows[0]["New_Student_ID"].ToString();
                            }
                            else
                            {
                                Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString() + "#" + dt1.Rows[0]["Gender"].ToString();
                                Session["New_Student_ID"] = dt1.Rows[0]["New_Student_ID"].ToString();
                            }

                            Session["Tag"] = "Course : " + dt3.Rows[0]["Tag"].ToString() + ", [Sem: " + dt1.Rows[0]["Semester"].ToString() + "] Session : " + Session["AddSession"].ToString()+" | "+ Session["AdmissionSubSession"].ToString();
                            ExecuteMe.Select("insert into login_logs values ('" + Session["Student_RNO"].ToString() + "','New Student',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')", "Lms");

                            DataTable dtBlock = ExecuteMe.Select("SELECT * FROM notice_block WHERE SeenID='" + Session["Student_RNO"] + "' AND Seen=0", "Salary");

                            //Restrict Multiple login
                            ExecuteMe.DeleteInsertUpdate("INSERT INTO usersessions (UserId, SessionId) VALUES ('" + Session["Student_RNO"] + "', '" + HttpContext.Session.SessionID + "') ON DUPLICATE KEY UPDATE SessionId = '" + HttpContext.Session.SessionID + "'", Connection.Attendance.ToString());

                            Session["RedrectTo"] = "";
                            Session["HideMenu"] = "No";
                            if (Session["Campus"].ToString().Split('#')[1] == "103" && RestrictToUpdateDetails(Session["Student_RNO"].ToString(), true))
                            {
                                Session["RedrectTo"] = string.Empty;
                                Session["HideMenu"] = "Yes";
                                return Content("Ok:/NewAdmission/EditDetailsStudent?direct=No");
                            }

                            if (dtBlock.Rows.Count > 0)
                            {
                                Session["RedrectTo"] = "/NewAdmission/SinglePageStep2?" + dd.RedirectParam + "&step=1";
                                return Content("Ok:/Login/AfterLogin?direct=No");
                            }

                            if (Session["New_Student_ID"].ToString().Length > 0)
                                return Content("Ok:/NewAdmission/NoDues");
                            else
                                return Content("Ok:/NewAdmission/SinglePageStep2?" + dd.RedirectParam + "&step=1");

                        }
                    }
                    else
                    {
                        dt1 = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',IF(Session=(SELECT CurrentSession FROM gla_student_management.campus_session_mapping C WHERE C.CampusCode=B.CampusCode AND C.ApplicationCode=" + (int)Application.LMS + " AND IsActive=1 and AdmissionSubSession=A.AdmitSemMode),'Y','N') 'Ses',B.CampusName,B.CampusCode  from signup_student_master_temp A ,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
                        if (dt1.Rows.Count <= 0) return Content("Sorry! New Admission Student Login-Id Not Exist..");
                        if (dt1.Rows[0]["DisableLogin"].ToString() == "1") return Content("Sorry! New Admission Student Account Has Been Disabled.");

                        {
                            string mp = "";
                            DataTable maint = ExecuteMe.Select("select * from main_dir", "Lms");
                            if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();
                            if (dt1.Rows[0]["Ses"].ToString() == "N" && mp != Export.EncryptOrDecrypt(password)) return Content("Sorry! New Admission Student Account Not Valid For Current Session.");
                            if (!(dt1.Rows[0]["MyPassword"].ToString() == password || mp == Export.EncryptOrDecrypt(password))) return Content("Sorry! New Admission Student Login-Id And Password Mismatched..");
                            if (dt1.Rows[0]["Status"].ToString() == "Student Withdrawn->LMS") return Content("Sorry! This Utility Can Not Be Used By Left Students..");
                            else
                            {
                                Session["Campus"] = dt1.Rows[0]["CampusName"].ToString() + "#" + dt1.Rows[0]["CampusCode"].ToString();
                                Session["AdmissionSubSession"] = dt1.Rows[0]["AdmitSemMode"].ToString();

                                MetaDataExtensions metaDataExtensions = new MetaDataExtensions();
                                metaDataExtensions.InitStudentSessions();

                                Session["SemType"] = dt1.Rows[0]["AdmitSemMode"].ToString();
                                Session["AdmitMode"] = dt1.Rows[0]["Nature_Prog"].ToString();
                                Session["Student_Name"] = Export.ToTitle(dt1.Rows[0]["MyName"].ToString());
                                Session["Student_ID"] = dt1.Rows[0]["ReferenceNo"].ToString();
                                Session["Student_ID_PER"] = dt1.Rows[0]["ReferenceNo"].ToString();
                                Session["Student_RNO"] = userid.Trim().ToUpper();
                                Session["Type"] = "Student";
                                Session["AddType"] = "Test";
                                Session["Tag"] = "Course : NA,[Sem: NA]";
                                Session["MyType"] = "LMS";
                                Session["LockMe"] = (dt1.Rows[0]["LockMe"].ToString() == "Yes" ? "Yes" : "No");
                                Session["AddSession"] = dt1.Rows[0]["Session"].ToString();
                                Session["AddOffice"] = "";
                                Session["RegularDetailsUpdate"] = "No";
                                Session["Student_RegNo"] = dt1.Rows[0]["Mode_GLAU_Rgno"].ToString();

                                DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' order by Tag", "Student");
                                Session["Base"] = dt31;
                                DataRow[] DRS = dt31.Select("Tag='BaseUrlSignUpPhoto'");
                                Session["Student_Photo"] = "";
                                if (DRS.Length > 0)
                                {
                                    Session["Student_Photo"] = DRS[0]["Site"] + "/" + userid.Trim().Replace("-", "_") + ".jpg";
                                }

                                if (dt1.Rows[0]["Course"].ToString() == "") Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#Course N/A#NA#NOT YET DECIDED#0#0#0#0#15#NOT YET DECIDED#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                else
                                {
                                    if (dt1.Rows[0]["Branch"].ToString().ToUpper() == "NOT YET DECIDED") return Content("Sorry! Invalid Course/Branch Mapped In Student Account.");

                                    DataTable dt3 = ExecuteMe.Select("select Distinct Tag,Code,MinQual,MinPer,MinPCM,Relaxation,MinAge from course where Type='" + dt1.Rows[0]["Nature_Prog"].ToString() + "' And Course_Name='" + dt1.Rows[0]["Course"].ToString() + "' And Branch='" + dt1.Rows[0]["Branch"].ToString() + "'  And Semester='" + dt1.Rows[0]["Semester"].ToString() + "' And Admission_Type='" + dt1.Rows[0]["Admission_Type"].ToString() + "'", "Lms");
                                    DataTable dt3_ = ExecuteMe.Select("Select  AllowRelax,ValidationPattern from lms.signup_student_eligibility where GLARegNo='" + Session["Student_RNO"].ToString() + "'", "Lms");
                                    if (dt3_.Rows.Count > 0)
                                    {
                                        string rlx = dt3_.Rows[0][0].ToString();
                                        string[] ss1 = dt3_.Rows[0][1].ToString().Split('#');
                                        string pd = "";
                                        if (rlx == "0")
                                        {
                                            pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#0#" + ss1[5];
                                        }
                                        else
                                        {
                                            pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#" + ss1[4] + "#" + ss1[5];
                                        }
                                        Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + pd + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                    }
                                    else
                                    {
                                        Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                    }

                                    Session["Tag"] = "Course : " + dt3.Rows[0]["Tag"].ToString() + ", [Sem: " + dt1.Rows[0]["Semester"].ToString() + "] Session : " + Session["AddSession"].ToString()+" | "+ Session["AdmissionSubSession"].ToString();
                                }

                                int step = 1;
                                if (dt1.Rows[0]["Resident_Last"].ToString() != "") step = 3;
                                else
                                {
                                    if (dt1.Rows[0]["CourseRegistrationDoneOn"].ToString() != "") step = 2;
                                }

                                DataTable dt12 = ExecuteMe.Select("SELECT `Status`,ExamStatus FROM signup_payment_transactions WHERE Student_ID='" + Session["Student_RNO"] + "' and `Status`='Success' order by  BookedOn DESC,Col3 Desc", "Lms");
                                if (dt12.Rows.Count > 0 && dt1.Rows[0]["Resident_Last"].ToString() != "") step = 4;

                                TempData["fstep"] = step;
                                TempData.Keep();

                                ExecuteMe.Select("insert into login_logs values ('" + Session["Student_RNO"].ToString() + "','New Student - Test',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')", "Lms");

                                DataTable dtBlock = ExecuteMe.Select("SELECT * FROM notice_block WHERE SeenID='" + Session["Student_RNO"] + "' AND Seen=0", "Salary");

                                Session["HideMenu"] = "No";
                                Session["RedrectTo"] = "";

                                if (dtBlock.Rows.Count > 0)
                                {
                                    Session["RedrectTo"] = "/NewAdmission/SinglePage?" + dd.RedirectParam;
                                    return Content("Ok:/Login/AfterLogin?direct=No");
                                }

                                return Content("Ok:/NewAdmission/SinglePage?" + dd.RedirectParam);

                            }
                        }
                    }
                }
            }

            return Content("Sorry! Invalid Access Selected");
        }
        
        [HttpPost]
        public ActionResult LoginFunctionPayment(Authenticate dd)
        {
            if (Session["PaymentID"] == null)
            {
                return Content("Sorry! Invalid Service Access");
            }

            if (!(TempData.Peek("Load") != null && Export.EncryptOrDecrypt("HomeLoad") == TempData.Peek("Load").ToString()))
            {
                return Content("Sorry! Invalid Service Access");
            }

            if (Session["CaptchaCode"] == null)
            {
                return Content("Sorry! You Have Not Entered Valid Captcha.");
            }
            else
            {
                if (dd.Image != Export.DecryptWithoutHour(Session["CaptchaCode"].ToString()))
                {
                    return Content("Sorry! You Have Entered Invalid Captcha.");
                }
            }
            dd.Username = dd.Username.Replace("'", "").Replace("#", "");

            if (dd.Username.Trim().Contains("GLA"))
            {
                dd.UserType = "New Admission";
            }
            else
            {
                dd.UserType = "Regular Student";
            }

            string paymentId = Session["PaymentID"].ToString();
            string mytype = dd.UserType;
            string userid = dd.Username.Trim();
            string password = dd.Password;
            string myop = dd.LoginType;
            string studentid = Export.GetStudentIdOfPaymentLink(paymentId);
            userid = userid.ToUpper().Trim();


            if (Export.IsAlphaNumeric(userid) == false)
            {
                return Content("Sorry! You Have Entered Invalid User Id.");
            }

            DataTable dtisValidRegNo = MyConnections.Select("SELECT * FROM `payment_link_master` WHERE Student_ID='" + studentid + "' AND RollOrReg='" + userid + "' AND `From`<NOW() AND Till>NOW() AND `Status`='Pending';", "Student");

            if (dd.Username.Trim().Contains("GLA"))
            {
                DataTable dt1 = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',B.CampusName,B.CampusCode  from lms.student_master_temp A,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
                if (dt1.Rows.Count > 0)
                {

                    string mp = "";
                    DataTable maint = ExecuteMe.Select("select * from main_dir", "Lms");
                    if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();
                    if (!(dt1.Rows[0]["MyPassword"].ToString() == password || mp == Export.EncryptOrDecrypt(password)))
                        return Content("Sorry! Student Login-Id And Password Mismatched.");
                    else if (dtisValidRegNo.Rows.Count <= 0)
                    {
                        return Content("Sorry! You Have Entered Invalid User Id For This Payment.");
                    }
                    else
                    {
                        string paymentLink = Export.getPaymentLink(paymentId);
                        return Content("Ok:" + paymentLink);
                    }
                }
                else
                {
                    return Content("Sorry! This User Id Is Not Valid For Payment.");
                }
            }
            else
            {
                DataTable dt1 = ExecuteMe.Select("select * from student_login where User_ID = '" + userid.ToUpper().Trim() + "'", "Attendance");
                if (dt1.Rows.Count <= 0) return Content("Sorry! Regular Student Login-Id Not Exist..");
                string mp = "";
                DataTable maint = ExecuteMe.Select("select * from main_dir", "Student");
                if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();

                if (!(Export.EncryptOrDecrypt(dt1.Rows[0][1].ToString()) == password || mp == Export.EncryptOrDecrypt(password)))
                {
                    return Content("Sorry! Regular Student Login-Id And Password Mismatched..");
                }

                else if (dtisValidRegNo.Rows.Count <= 0)
                {
                    return Content("Sorry! You Have Entered Invalid User Id For This Payment.");
                }
                else
                {
                    DataTable dt2 = ExecuteMe.Select("select Student_ID from student_master_exam where University_Roll_No = '" + userid + "' AND Student_ID='" + studentid + "'", "Exam");
                    if (dt2.Rows.Count <= 0) return Content("Sorry! This User Id Is Not Valid For Payment.");
                    else
                    {
                        string paymentLink = Export.getPaymentLink(paymentId);
                        return Content("Ok:" + paymentLink);
                    }
                }
            }
        }


        private bool RestrictToUpdateDetails(string RegNo, bool IsNew)
        {
            if (IsNew)
            {
                DataTable dt = ExecuteMe.Select("SELECT New_Student_ID FROM student_master_temp WHERE Mode_GLAU_Rgno='" + RegNo + "' AND New_Student_ID is NOT NULL", "Lms");
                if (dt.Rows.Count > 0)
                {
                    dt = ExecuteMe.Select("SELECT * FROM `restrict_to_update_details` WHERE GLARegNo='" + RegNo + "' and ValidationType='Login';", "Lms");
                    if (dt.Rows.Count == 0)
                    {
                        return true;
                    }
                }
                return false;
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT * FROM `restrict_to_update_details` WHERE GLARegNo='" + RegNo + "' and ValidationType='Login';", "Lms");
                if (dt.Rows.Count == 0)
                {
                    return true;
                }
                return false;
            }
        }


        [HttpPost]
        public ActionResult NewRecoverFunction(Authenticate dd)//string userid, string password, string myop
        {
            if (!(TempData.Peek("Load") != null && Export.EncryptOrDecrypt("HomeLoad") == TempData.Peek("Load").ToString())) return Content("Sorry! Invalid Service Access");

            if (Session["AllowDirect"] == null)
            {
                if (Session["ForgotCaptchaCode"] == null) return Content("Sorry! You Have Not Entered Valid Captcha.");
                else if (dd.Image != Export.DecryptWithoutHour(Session["ForgotCaptchaCode"].ToString())) return Content("Sorry! You Have Entered Invalid Captcha.");
            }

            dd.UserType = "Regular Student";
            if (dd.Username.Trim().Contains("GLA")) dd.UserType = "New Admission";

            string mytype = dd.UserType;
            string userid = dd.Username.Trim();
            string password = dd.Password;
            string myop = dd.LoginType;


            userid = userid.ToUpper().Trim();

            if (Export.IsAlphaNumeric(userid) == false) return Content("Sorry! You Have Entered Invalid User Id.");


            MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);

            if (myop == "Recover")
            {
                if (mytype == "Regular Student")
                {
                    DataTable dr3 = ExecuteMe.Select("select studnetcorner from barriers", "Student");
                    if (dr3.Rows.Count <= 0 || dr3.Rows[0][0].ToString() != "Activated") return Content("Sorry! This Feature Has Been Temporarily Disabled");

                    {
                        DataTable dt1 = ExecuteMe.Select("select * from student_login where User_ID = '" + userid.ToUpper().Trim() + "'", "Attendance");
                        if (dt1.Rows.Count <= 0) return Content("Sorry! Regular Student Login-Id Not Exist..");
                        if (dt1.Rows[0]["WebActive"].ToString() != "1") return Content("Sorry! Your Student Corner Web Login Has Been Disabled.");

                        DataTable StudentRecord = ExecuteMe.Select("Select Student_FName,Email,Sub_Category from student_master A, glauexam.student_master_exam B  where A.Student_ID=B.Student_ID And B.University_Roll_No=" + userid.Trim().ToUpper(), "Student");

                        if (StudentRecord.Rows.Count <= 0) return Content("Sorry! Regular Student Login-Id Not Exist..");
                        else
                        {
                            if (StudentRecord.Rows[0]["Sub_Category"].ToString().ToUpper() != password.Trim().ToUpper() && StudentRecord.Rows[0]["Email"].ToString().ToUpper() != password.Trim().ToUpper()) return Content("Sorry! Regular Student Login-Id And Registered Official Email-ID Mismatched..");

                            ExecuteMe.DeleteInsertUpdate("insert into login_logs values ('" + userid.ToUpper().Trim() + "','Password Recover',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')", "Attendance");
                            return Content(CreateRecoveryEmail(mytype, StudentRecord.Rows[0]["Student_FName"].ToString(), userid.ToUpper(), Export.EncryptOrDecrypt(dt1.Rows[0]["Password"].ToString()), password.Trim().ToLower()));
                        }
                    }
                }

                if (mytype == "New Admission")
                {
                    DataTable dr3 = ExecuteMe.Select("select * from barriers", "Lms");
                    if (dr3.Rows.Count <= 0 || dr3.Rows[0][0].ToString() != "Activated") return Content("Sorry! This Feature Has Been Temporarily Disabled");

                    dr3 = ExecuteMe.Select("Select Student_FName,Email,Sub_Category from student_master A, glauexam.student_master_exam B  where A.Student_ID=B.Student_ID And Mode_GLAU_Rgno='" + userid.Trim().ToUpper() + "'", "Attendance");
                    if (dr3.Rows.Count > 0) return Content("Sorry! University Roll No. Has Been Alloted To You. Please Use University Roll No. & Official Email-ID To Recover Your Credentials.");


                    DataTable StudentRecord = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',IF(Session=(SELECT CurrentSession FROM gla_student_management.campus_session_mapping C WHERE C.CampusCode=B.CampusCode AND C.ApplicationCode="+(int)Application.LMS+ " AND IsActive=1 AND C.AdmissionSubSession=B.AdmitSemMode),'Y','N') 'Ses'  from student_master_temp where Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
                    if (StudentRecord.Rows.Count > 0)
                    {
                        if (StudentRecord.Rows[0]["DisableCurrentLogin"].ToString() == "1") return Content("Sorry! New Admission (Test Pass) Student Account Has Been Disabled.");
                        if (StudentRecord.Rows[0]["Ses"].ToString() == "N") return Content("Sorry! Please Use University Roll No. & Official/Perosnal Email-ID To Recover Your Credentials As New Admission Session Has Been Changed.");
                        if (StudentRecord.Rows[0]["Sub_Category"].ToString().ToUpper() != password.Trim().ToUpper() && StudentRecord.Rows[0]["Email"].ToString().ToUpper() != password.Trim().ToUpper()) return Content("Sorry! New Admission (Test Pass) Login-Id And Registered Official Email-ID / Personal Email-ID Mismatched..");

                        ExecuteMe.DeleteInsertUpdate("insert into login_logs values ('" + userid.ToUpper().Trim() + "','Password Recover',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')", "LMS");
                        return Content(CreateRecoveryEmail(mytype, StudentRecord.Rows[0]["MyName"].ToString(), userid.ToUpper(), StudentRecord.Rows[0]["MyPassword"].ToString(), password.Trim().ToLower()));
                    }
                    else
                    {
                        StudentRecord = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',IF(Session=(SELECT CurrentSession FROM gla_student_management.campus_session_mapping C WHERE C.CampusCode=B.CampusCode AND C.ApplicationCode=" + (int)Application.LMS + " AND IsActive=1 and AdmissionSubSession=B.AdmitSemMode),'Y','N') 'Ses'  from signup_student_master_temp where Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
                        if (StudentRecord.Rows.Count <= 0) return Content("Sorry! New Admission Student Login-Id Not Exist..");
                        if (StudentRecord.Rows[0]["DisableLogin"].ToString() == "1") return Content("Sorry! New Admission Student Account Has Been Disabled.");
                        if (StudentRecord.Rows[0]["Ses"].ToString() == "N") return Content("Sorry! Please Use University Roll No. & Official Email-ID To Recover Your Credentials As New Admission Session Has Been Changed.");
                        if (StudentRecord.Rows[0]["Sub_Category"].ToString().ToUpper() != password.Trim().ToUpper() && StudentRecord.Rows[0]["Email"].ToString().ToUpper() != password.Trim().ToUpper()) return Content("Sorry! New Admission Login-Id And Registered Official Email-ID / Personal Email-ID Mismatched..");

                        ExecuteMe.DeleteInsertUpdate("insert into login_logs values ('" + userid.ToUpper().Trim() + "','Password Recover',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')", "LMS");
                        return Content(CreateRecoveryEmail(mytype, StudentRecord.Rows[0]["MyName"].ToString(), userid.ToUpper(), StudentRecord.Rows[0]["MyPassword"].ToString(), password.Trim().ToLower()));
                    }
                }
            }

            return Content("Sorry! Invalid Access Selected");
        }


        public static string CreateRecoveryEmail(string mytype, string Name, string UserId, string Pass, string ToEmail)
        {
            string msg = "<div style=\"width: 720px; font-family:Trebuchet MS; font-size:11px;\"><table width=\"100%\"><tr><td><table width=\"100%\" ><tr><td style=\"text-align: left; width:150px\"><div style=\"background-image:url(cid:Logo); height:60px; width:141px; background-size:141px 60px; \" /></td><td class=\"style2\"><span class=\"style5\">17km Stone, NH-2, Mathura-Delhi Road<br />P.O. Chaumuhan, Mathura-281 406 (U.P.) INDIA</span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Tel.: </span></strong><span class=\"style4\">+91-5662-250900, 250909</span></span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Fax: </span></strong><span class=\"style4\">+91-5662-241687</span></span></td></tr></table></td></tr></table><hr size=\"1\" /><table width=\"100%\"><tr><td class=\"style16\"><br/><p style='font-size:12px' align=\"center\" class=\"MsoNormal\"><strong><u>GLA University / " + mytype + " Account / Password Recovery</u></strong></p></td></tr><tr><td class=\"style14\"><p class=\"MsoNormal\"><br/>Hi <strong style='line-height:1.6;'>" + Export.ToTitle(Name) + "</b>" + ",</strong></p></td></tr><tr><td class=\"style6\"><p class=\"MsoNormal\" style=\"text-align: justify;line-height: 150%; \"><br/><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; \">Your privacy and security are important to us. We've recently received your request for account password recovery. Please use <b>User-ID : `" + UserId + "` and Password : `" + Pass + "`</b> to login your requested account.</p><br /><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; \">Please take a moment to reset your password for more security with at least one uppercase letter, lowercase letter, number and special character.<br/><br/>Best Regards,</p></td></tr><tr><td align=\"center\" class=\"style6\"><table cellspacing=\"0\" cellpadding=\"0\" class=\"style1\" width=\"100%\"><tr><td style=\"text-align: left\"><strong>GLA University, Mathura</span></strong></td></tr><tr><td style=\"text-align: left\">&nbsp;</td></tr><tr><td style=\"text-align: left\">&nbsp;<br/><br/></td></tr><tr><td style=\"padding: 10px; text-align: center; background-color: #1a5448; color: #FFFFFF;\">*** This is an automatically generated email, please do not reply ***<br/>Website : <a href=\"https://glauniversity.in\"><span style=\"color:white\" >https://glauniversity.in</span></a></td></tr></table></td></tr></table></div>";
            string title = "GLA University / " + mytype + " Account / Password Recovery";
            string status = "Success";

            string FromEmail = "", FromPass = "";
            bool Find = Export.GetEMailDetails(mytype + " Password Recovery", out FromEmail, out FromPass);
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

        [HttpPost]
        public ActionResult RecoverPass(Recover rr)
        {
            if (!(TempData.Peek("Load") != null && Export.EncryptOrDecrypt("HomeLoad") == TempData.Peek("Load").ToString()))
            {
                return null;
            }
            {
                if (rr.Type == "Regular Student")
                {
                    if (Export.IsAlphaNumeric(rr.UserId.ToUpper()) == false)
                    {
                        return Content("Sorry! You Have Entered Invalid User Id.");
                    }


                    DataTable dr3 = ExecuteMe.Select("select studnetcorner from barriers", "Student");
                    if (dr3.Rows.Count > 0)
                    {
                        if (dr3.Rows[0][0].ToString() == "Activated")
                        {
                            string query = "select * from student_login where User_ID = '" + rr.UserId.ToUpper() + "'";
                            DataTable dt1 = ExecuteMe.Select(query, "Student");

                            if (dt1.Rows.Count > 0)
                            {
                                query = "Select Student_FName,Sub_Category,UPPER(Sub_Category) 'Email' from student_master A, glauexam.student_master_exam B where A.Student_ID=B.Student_ID And B.University_Roll_No='" + rr.UserId + "'";
                                DataTable maint = ExecuteMe.Select(query, "Student");

                                if (maint.Rows.Count > 0 && rr.Email.Trim().Replace(" ", "").ToUpper() == maint.Rows[0]["Email"].ToString())
                                {
                                    {
                                        try
                                        {
                                            string baseurl = "glau.com:8083";
                                            {
                                                query = "SELECT Site from siteurls where Type='Tags' And Tag='BaseUrlStudentCorner' order by Tag";
                                                DataTable dt31 = ExecuteMe.Select(query, "Student");

                                                if (dt31.Rows.Count > 0)
                                                    baseurl = dt31.Rows[0][0].ToString();
                                            }


                                            var fromAddress = "glausoftwaresupport@gla.ac.in";
                                            var toAddress = rr.Email.Trim().ToLower().Replace(" ", "");
                                            //var toAddress ="manoj.bansal@gla.ac.in";
                                            const string fromPassword = "glausoftwaresupport@1234";
                                            string subject = "GLA University Student Corner Password Recovery Information";
                                            string body = "<table width='580'  cellspacing='0' cellpadding='10' border='0' bgcolor='#F2FFE6'><tbody><tr><td align='left'  valign='top' ><center><p style='font-family:Times New Roman;font-size:20px;color:#55aadd;font-weight:normal;margin:5px;color:#339933'>Getting Started With GLA University Student Corner</p><b><p style='font-family:Monotype Corsiva;font-size:20px;color:#55aadd;margin:5px;color:#339933'>Feel The Difference With The GLA University</p></b></center><p>Hi Dear " + maint.Rows[0][0].ToString() + ",</p><p style='text-align:justify;'>Welcome and thank-you for using automated gla university account password recovery service.</p><p style='text-align:justify;'>To start locating, please go to the home page and enter your login details, shown below:</p><b><p> Username: " + rr.UserId + "</p> <p> <span class='il'>Password</span>: " + Export.EncryptOrDecrypt(dt1.Rows[0][1].ToString()) + "</p></b><p>Click " + baseurl + " to go to the Gla University Student Corner Home Page</p><p>Gla University, Mathura<br/>GLA University MIS Administrator</p></td></tr></tbody></table>";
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
                                            return Content("Congrats! Your Password Has Been Recovered & Sent To Your Email Sucessfully");
                                        }
                                        catch
                                        {
                                            return Content("Sorry! Error During Recovering Your Credentials..Please Try Later...");
                                        }
                                    }
                                }
                                else
                                {
                                    return Content("Sorry! Student Login-Id And Specified Email-ID Mismatched With Registered Details..");
                                }
                            }
                            else
                            {
                                return Content("Sorry! Student Login-Id Not Exist..");
                            }
                        }

                        else
                        {
                            return Content("Sorry! This Feature Has Been Temporarily Disabled..");
                        }
                    }
                    else
                    {
                        return Content("Sorry! This Feature Has Been Temporarily Disabled..");
                    }
                }
                else
                {
                    if (rr.Type == "New Admission")
                    {
                        DataTable dr3 = ExecuteMe.Select("select * from barriers", "Lms");
                        if (dr3.Rows.Count > 0)
                        {
                            if (dr3.Rows[0][0].ToString() == "Activated")
                            {
                                string query = "select * from student_master_temp where Mode_GLAU_Rgno = '" + rr.UserId.ToUpper() + "' ";
                                DataTable dt1 = ExecuteMe.Select(query, "Lms");

                                if (dt1.Rows.Count > 0)
                                {
                                    if (dt1.Rows[0]["Email"].ToString().Trim().ToUpper() == rr.Email.Trim().Replace(" ", "").ToUpper())
                                    {
                                        try
                                        {
                                            var fromAddress = "glausoftwaresupport@gla.ac.in";
                                            var toAddress = rr.Email.Trim().ToLower().Replace(" ", "");
                                            const string fromPassword = "glausoftwaresupport@1234";
                                            string subject = "GLA University Student Corner Password Recovery Information";
                                            string body = "<table width='580'  cellspacing='0' cellpadding='10' border='0' bgcolor='#F2FFE6'><tbody><tr><td align='left'  valign='top' ><center><p style='font-family:Times New Roman;font-size:20px;color:#55aadd;font-weight:normal;margin:5px;color:#339933'>Getting Started With GLA University Student Corner</p><b><p style='font-family:Monotype Corsiva;font-size:20px;color:#55aadd;margin:5px;color:#339933'>Feel The Difference With The GLA University</p></b></center><p>Hi Dear " + dt1.Rows[0]["Student_FName"].ToString() + ",</p><p style='text-align:justify;'>Welcome and thank-you for using automated gla university account password recovery service.</p><p style='text-align:justify;'>To start locating, please go to the home page and enter your login details, shown below:</p><b><p> Username: " + rr.UserId + "</p> <p> <span class='il'>Password</span>: " + (dt1.Rows[0]["MyPassword"].ToString()) + "</p></b><p>Go To the Gla University Student Corner Home Page To Login Again</p><p>Gla University, Mathura<br/>GLA University MIS Administrator</p></td></tr></tbody></table>";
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
                                            return Content("Congrats! Your Password Has Been Recovered & Sent To Your Email Sucessfully");
                                        }
                                        catch
                                        {
                                            return Content("Sorry! Error During Recovering Your Credentials..Please Try Later...");
                                        }
                                    }
                                    else
                                    {
                                        return Content("Sorry! Student Login-Id And Specified Email-ID Mismatched With Registered Details..");
                                    }
                                }
                                else
                                {
                                    return Content("Sorry! Student Login-Id Not Exist..");
                                }
                            }

                            else
                            {
                                return Content("Sorry! This Feature Has Been Temporarily Disabled..");
                            }
                        }
                        else
                        {
                            return Content("Sorry! This Feature Has Been Temporarily Disabled..");
                        }
                    }

                    else
                    {
                        return Content("Wait! This Feature Would Be Available Soon..");
                    }
                }
            }
        }


        public FileResult CreateCaptchaImage()

        {
            string Mode = "L";
            if (Request.QueryString["Mode"] != null && Request.QueryString["Mode"].ToString().Length > 0)
            {
                if (Request.QueryString["Mode"].ToString() == "L" || Request.QueryString["Mode"].ToString() == "N" || Request.QueryString["Mode"].ToString() == "F")
                    Mode = Request.QueryString["Mode"].ToString();
            }

            Random random = new Random();
            int digit = random.Next(4, 4);
            string code = GetRandomText(digit, Mode);

            Bitmap bitmap = new Bitmap(140, 60, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            Graphics g = Graphics.FromImage(bitmap);

            Pen pen = new Pen(Color.Transparent);

            Rectangle rect = new Rectangle(0, 0, 140, 60);

            SolidBrush blue = new SolidBrush(System.Drawing.ColorTranslator.FromHtml("#3ac47d"));

            SolidBrush black = new SolidBrush(Color.Black);

            int counter = 0;

            g.DrawRectangle(pen, rect);



            for (int i = 0; i < code.Length; i++)
            {
                g.DrawString(code[i].ToString(), new Font("Courier", 10 + rand.Next(15, 20), FontStyle.Italic), black, new PointF(10 + counter, 10));
                counter += 28;
            }

            MemoryStream ms = new MemoryStream();
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            g.Dispose();
            bitmap.Dispose();

            return File(ms.ToArray(), "image/png");

        }

        Random rand = new Random();

        private void DrawRandomLines(Graphics g)
        {

            SolidBrush yellow = new SolidBrush(Color.Yellow);

            for (int i = 0; i < 10; i++)

            { g.DrawLines(new Pen(yellow, 1), GetRandomPoints()); }

        }

        private Point[] GetRandomPoints()
        {

            Point[] points = { new Point(rand.Next(0, 150), rand.Next(1, 150)), new Point(rand.Next(0, 200), rand.Next(1, 190)) };

            return points;

        }

        private string GetRandomText(int num, string Mode)

        {

            StringBuilder randomText = new StringBuilder();

            string alphabets = "12345679QWERTYUIOPLKJHGFDSAZXCVBNM";

            Random r = new Random();

            for (int j = 0; j <= num - 1; j++)
            {
                randomText.Append(alphabets[r.Next(alphabets.Length)]);
            }
            if (Mode == "L")
            {
                Session["CaptchaCode"] = Export.EncryptWithoutHour(randomText.ToString());
            }
            if (Mode == "N")
            {
                Session["SignUpCaptchaCode"] = Export.EncryptWithoutHour(randomText.ToString());
            }
            if (Mode == "F")
            {
                Session["ForgotCaptchaCode"] = Export.EncryptWithoutHour(randomText.ToString());
            }

            return randomText.ToString();

        }

        public ActionResult SesOut()
        {
            return View();
        }
        public ActionResult Scholarship()
        {
            if (Request.QueryString["RefNo"] == null || Request.QueryString["RefNo"].Length == 0)
            {
                return Redirect("/MyAccount/Lock");
            }
            else
            {
                string[] quer = Export.Decrypt(Request.QueryString["RefNo"].ToString()).Split('|');
                Session["Student_ID"] = quer[0];
                Session["Student_RNO"] = quer[1];


                string query = "select Student_FName,Tag,B.Semester,B.Status,Session,C.Code,C.MinQual,MinPer,MinPCM,Relaxation,MinAge,C.Branch,A.Gender,Lib_Code from student_master A,student_semester B,course C where A.Student_ID=B.Student_ID And C.Code=B.Course_Code And A.Student_ID = '" + Session["Student_ID"] + "'";
                DataTable dt3 = ExecuteMe.Select(query, "Student");
                Session["Student_Name"] = Export.ToTitle(dt3.Rows[0][0].ToString());
                Session["LibCode"] = dt3.Rows[0]["Lib_Code"].ToString();
                Session["Type"] = "Student";
                Session["AddType"] = "New";
                Session["Tag"] = dt3.Rows[0]["Tag"].ToString() + " : " + dt3.Rows[0]["Semester"].ToString() + (dt3.Rows[0]["Semester"].ToString() != "PO" ? " Sem." : "");
                Session["AddSession"] = dt3.Rows[0][4].ToString();
                Session["Details"] = Export.ToTitle(dt3.Rows[0]["Student_FName"].ToString()) + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt3.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt3.Rows[0]["Branch"].ToString() + "##" + dt3.Rows[0]["Gender"].ToString();

                if (Session["Student_Name"] == null)
                {
                    return Redirect("/Main/Index");
                }
                else if (Export.CheckScholarship(dt3.Rows[0]["Semester"].ToString()))
                {
                    return View();
                }
                else
                {
                    return Redirect("/MyAccount/Lock");
                }
            }
        }

        #region App Pages 
        public ActionResult DirectLoginFromApp()
        {
            var queryString = Request.QueryString;
            var userId = queryString["userid"];
            if (userId != null && userId != "")
            {
                userId = Export.EncryptOrDecrypt(userId);
            }
            var RedirectFrpm = queryString["from"];
            if (userId != null && RedirectFrpm == "App")
            {
                Session["FromApp"] = "Yes";
                DataTable dt = ExecuteMe.Select("select * from main_dir", "Lms");
                if (dt.Rows.Count > 0)
                {
                    Authenticate aa = new Authenticate();
                    aa.Username = Export.Base64Encode(userId.ToUpper());
                    aa.Password = Export.Base64Encode(Export.EncryptOrDecrypt(dt.Rows[0]["Field"].ToString()));
                    aa.UserType = Export.Base64Encode("New Admission");
                    aa.LoginType = Export.Base64Encode("Login");
                    aa.Image = Export.Base64Encode("DirectLogin");
                    aa.RedirectParam = Export.Base64Encode("from=" + RedirectFrpm);
                    ContentResult st = NewLoginFunction(aa);
                    string content = st.Content;
                    if (st.Content.ToString().Contains("Ok:"))
                    {
                        Response.Redirect(st.Content.Replace("Ok:", ""));
                    }
                    else
                    {
                        Response.Redirect("/Main/Index");
                    }
                }
                else
                {
                    Response.Redirect("/Main/Index");
                }
            }

            return View();
        }
        #endregion

    }
    public class Recover
    {
        public string Type { get; set; }
        public string UserId { get; set; }
        public string Email { get; set; }
    }
    public class VerifyOtp
    {
        public string refNo { get; set; }
        public string Conatct { get; set; }
        public string Otp { get; set; }
    }
}