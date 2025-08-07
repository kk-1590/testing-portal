using DocumentFormat.OpenXml.Spreadsheet;
using iTextSharp.text;
using StudentPortal.Models;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static StudentPortalMaterial.Controllers.MainController;
using System.Web.UI;
using Newtonsoft.Json.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Web.UI.WebControls;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Ajax.Utilities;
using System.Web.Helpers;

namespace StudentPortalMaterial.Controllers
{
    public class NewSignUpForm
    {
        public string Session { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string FName { get; set; }
        public string MName { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string ContactNo { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Course { get; set; }
        public string Branch { get; set; }
        public string Level { get; set; }
        public string Mode { get; set; }
        public string Value { get; set; }
        public string Captcha { get; set; }
        public string Email { get; set; }
        public string GLARegNo { get; set; }
        public string Campus { get; set; }
        public string TenthPercantage { get; set; }
        public string RedirectFrom { get; set; } = "";
        public string SubSession { get; set; } 
    }
    public class MainController : Controller
    {

        protected void SetupGuest()
        {
            Session["Guest_ID"] = "Guest";
            Session["Role"] = "Guest";
            TempData["Guid"] = Export.EncryptWithoutHour("IndexLoad");
            TempData["Load"] = Export.EncryptOrDecrypt("HomeLoad");
        }

        public ActionResult Index()
        {
            
            SetupGuest();
            return View();
        }

        [HttpPost]
        public JsonResult SetupHome()
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if (!(TempData.Peek("Guid") != null && Export.EncryptWithoutHour("IndexLoad") == TempData.Peek("Guid").ToString()))
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    List<object> Clubs = new List<object>();
                    List<object> Events = new List<object>();
                    List<object> Events_Other = new List<object>();
                    List<object> Companies = new List<object>();
                    List<string> MPC = new List<string>();
                    List<object> Events_Exam = new List<object>();
                    string AdmSes = "", AllowSignUp = "", Student = "", Hostel = "", Club = "", Course = "";

                    DataTable dtCheckBlock = ExecuteMe.Select("SELECT BlockStudentCornerSetupHomeProcedure FROM barriers", "Student");
                    if (dtCheckBlock.Rows.Count > 0 && dtCheckBlock.Rows[0][0].ToString() == "No")
                    {
                        MPC.Add("MyType#Home");
                        MPC.Add("EmpCode#" + Session["Guest_ID"].ToString());
                        MPC.Add("MyRole#" + Session["Role"].ToString());
                        MPC.Add("AnyFilter#");
                        DataSet Setup = ExecuteMe.Select("SetupHome", "Attendance", MPC);

                        if (Setup.Tables.Count > 0)
                        {

                            DataTable D_Club = Setup.Tables[0];
                            DataTable D_Eve = Setup.Tables[1];
                            DataTable D_Eve_Count = Setup.Tables[3];
                            DataTable D_Eve_Other = Setup.Tables[4];

                            DataTable D_Urls = Setup.Tables[6];
                            DataTable D_AdmSes = Setup.Tables[7];

                            AdmSes = D_AdmSes.Rows[0][0].ToString();

                            AllowSignUp = D_AdmSes.Rows[0]["AllowSignUp"].ToString();

                            string ClubUrl = "";
                            {
                                DataRow[] DRS = D_Urls.Select("Tag='ClubLogo'");
                                if (DRS.Length > 0 && DRS[0]["Site"].ToString().Length > 0) ClubUrl = DRS[0]["Site"].ToString();
                            }

                            foreach (DataRow DR in D_Club.Rows)
                            {
                                Clubs.Add(new
                                {
                                    Key = Export.EncryptWithoutHour(DR["Id"].ToString()),
                                    Name = Export.ToUpper(DR["ClubName"].ToString().Length > 25 ? DR["ClubName"].ToString().Substring(0, 25) + ".." : DR["ClubName"].ToString()),
                                    Tag = DR["Tag"].ToString(),
                                    Description = (DR["Description"].ToString().Length > 100 ? DR["Description"].ToString().Substring(0, 100) + ".." : DR["Description"].ToString()),
                                    Logo = (ClubUrl != "" ? ClubUrl + "/" + DR["Logo"].ToString() : ""),
                                    Rating = DR["Rating"].ToString(),
                                    Event = (D_Eve_Count.Select("MasterId=" + DR["Id"].ToString()).Length > 0 ? D_Eve_Count.Select("MasterId=" + DR["Id"].ToString())[0]["Total"].ToString() : "0"),
                                    Rules = DR["Rules"].ToString(),
                                    FeeStructure = DR["FeeStructure"].ToString()
                                });
                            }

                            foreach (DataRow DR in D_Eve.Rows)
                            {
                                Events.Add(new
                                {
                                    Key = Export.EncryptWithoutHour(DR["Id"].ToString() + "#" + DR["MasterId"].ToString() + "#Data"),
                                    Id = DR["Id"].ToString(),
                                    ClubId = DR["MasterId"].ToString(),
                                    ClubName = Export.ToUpper(DR["ClubName"].ToString().Length > 25 ? DR["ClubName"].ToString().Substring(0, 25) + ".." : DR["ClubName"].ToString()),
                                    EventName = Export.ToUpper(DR["EventName"].ToString().Length > 25 ? DR["EventName"].ToString().Substring(0, 25) + ".." : DR["EventName"].ToString()),
                                    Description = (DR["Description"].ToString().Length > 100 ? DR["Description"].ToString().Substring(0, 100) + ".." : DR["Description"].ToString()),

                                    FileID = DR["FileID"].ToString(),
                                    FileType = DR["FileType"].ToString(),

                                    RegFrom = DR["RegFrom"].ToString(),
                                    RegTill = DR["RegTill"].ToString(),

                                    EveFrom = DR["EveFrom"].ToString(),
                                    EveTill = DR["EveTill"].ToString(),


                                    EveStatus = DR["EveStatus"].ToString(),
                                    RegStatus = DR["RegStatus"].ToString(),

                                    EveFromM = DR["EveFromM"].ToString(),

                                    GLAFee = Convert.ToInt32(DR["EntryFeeGlau"].ToString()),
                                    OtherFee = Convert.ToInt32(DR["EntryFeeOther"].ToString()),
                                    FeeStructure = "GLA Univerity Member : " + Convert.ToInt32(DR["EntryFeeGlau"].ToString()) + " ₹/Member ##External Member : " + DR["EntryFeeOther"].ToString() + " ₹/Member",
                                    Rules = DR["Rules"].ToString(),
                                });
                            }

                            foreach (DataRow DR in D_Eve_Other.Rows)
                            {
                                Events_Other.Add(new
                                {
                                    Key = Export.EncryptWithoutHour(DR["Id"].ToString() + "#" + DR["MasterId"].ToString() + "#Data"),
                                    Id = DR["Id"].ToString(),
                                    ClubId = DR["MasterId"].ToString(),
                                    ClubName = Export.ToUpper(DR["ClubName"].ToString().Length > 25 ? DR["ClubName"].ToString().Substring(0, 25) + ".." : DR["ClubName"].ToString()),
                                    EventName = Export.ToUpper(DR["EventName"].ToString().Length > 25 ? DR["EventName"].ToString().Substring(0, 25) + ".." : DR["EventName"].ToString()),
                                    Description = (DR["Description"].ToString().Length > 100 ? DR["Description"].ToString().Substring(0, 100) + ".." : DR["Description"].ToString()),

                                    FileID = DR["FileID"].ToString(),
                                    FileType = DR["FileType"].ToString(),

                                    RegFrom = DR["RegFrom"].ToString(),
                                    RegTill = DR["RegTill"].ToString(),

                                    EveFrom = DR["EveFrom"].ToString(),
                                    EveTill = DR["EveTill"].ToString(),


                                    EveStatus = DR["EveStatus"].ToString(),
                                    RegStatus = DR["RegStatus"].ToString(),

                                    EveFromM = DR["EveFromM"].ToString(),

                                    GLAFee = Convert.ToInt32(DR["EntryFeeGlau"].ToString()),
                                    OtherFee = Convert.ToInt32(DR["EntryFeeOther"].ToString()),
                                    FeeStructure = "GLA Univerity Member : " + Convert.ToInt32(DR["EntryFeeGlau"].ToString()) + " ₹/Member ##External Member : " + DR["EntryFeeOther"].ToString() + " ₹/Member",
                                    Rules = DR["Rules"].ToString(),
                                });
                            }

                            DataTable D_Comp = Setup.Tables[2];
                            foreach (DataRow DR in D_Comp.Rows)
                            {
                                Companies.Add(new
                                {
                                    Key = DR["EncDocId"].ToString(),
                                    Name = DR["CompanyName"].ToString(),
                                    Type = DR["RecuitmentType"].ToString(),
                                    VisitFromM = DR["VisitFromM"].ToString(),
                                    VisitFrom = DR["VisitFrom"].ToString(),
                                    VisitTill = DR["VisitTill"].ToString(),
                                    EveStatus = DR["EveStatus"].ToString(),
                                });
                            }

                            DataTable D_Count = Setup.Tables[5];
                            Student = D_Count.Rows[0]["Student"].ToString() + "|Appx.|Student Strength|" + (D_Count.Rows[0]["Student"].ToString().Contains("+") ? "More Than" : "Approx.");
                            Hostel = D_Count.Rows[0]["Hostel"].ToString() + "|Appx.|Hostelers|" + (D_Count.Rows[0]["Hostel"].ToString().Contains("+") ? "More Than" : "Approx.");
                            Club = D_Count.Rows[0]["Clubs"].ToString() + "|Appx.|Student Clubs|Join Now";
                            Course = D_Count.Rows[0]["Course"].ToString() + "|Appx.|Courses|View All";


                            DataTable D_ExamEvent = Setup.Tables[8];

                            foreach (DataRow DR in D_ExamEvent.Rows)
                            {
                                Events_Exam.Add(new
                                {
                                    Key = Export.EncryptWithoutHour(DR["Id"].ToString() + "#" + DR["MasterId"].ToString() + "#Data"),
                                    Id = DR["Id"].ToString(),
                                    ClubId = DR["MasterId"].ToString(),
                                    ClubName = Export.ToUpper(DR["ClubName"].ToString().Length > 25 ? DR["ClubName"].ToString().Substring(0, 25) + ".." : DR["ClubName"].ToString()),
                                    EventName = Export.ToUpper(DR["EventName"].ToString().Length > 25 ? DR["EventName"].ToString().Substring(0, 25) + ".." : DR["EventName"].ToString()),
                                    Description = (DR["Description"].ToString().Length > 100 ? DR["Description"].ToString().Substring(0, 100) + ".." : DR["Description"].ToString()),

                                    FileID = DR["FileID"].ToString(),
                                    FileType = DR["FileType"].ToString(),

                                    RegFrom = DR["RegFrom"].ToString(),
                                    RegTill = DR["RegTill"].ToString(),

                                    EveFrom = DR["EveFrom"].ToString(),
                                    EveTill = DR["EveTill"].ToString(),


                                    EveStatus = DR["EveStatus"].ToString(),
                                    RegStatus = DR["RegStatus"].ToString(),

                                    EveFromM = DR["EveFromM"].ToString(),

                                    GLAFee = Convert.ToInt32(DR["EntryFeeGlau"].ToString()),
                                    OtherFee = Convert.ToInt32(DR["EntryFeeOther"].ToString()),
                                    FeeStructure = "GLA Univerity Member : " + Convert.ToInt32(DR["EntryFeeGlau"].ToString()) + " ₹/Member ##External Member : " + DR["EntryFeeOther"].ToString() + " ₹/Member",
                                    Rules = DR["Rules"].ToString(),
                                });
                            }

                        }
                    }
                    return Json(new { RMsg = "Success", RStatus = "Success", Clubs = Clubs, Events = Events, Companies = Companies, Events_Other = Events_Other, Student = Student, Hostel = Hostel, Club = Club, Course = Course, AdmSes = AdmSes, AllowSignUp = AllowSignUp, Events_Exam = Events_Exam }, JsonRequestBehavior.DenyGet);
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult Course()
        {
            SetupGuest();
            if (Session["Guest_ID"] == null) Response.Redirect("/Main/Index");
            ViewBag.Message = "Courses";
            TempData["CId"] = "";
            if (Request.QueryString["Key"] != null && Request.QueryString["Key"].Length > 0)
            {
                try
                {
                    TempData["CId"] = HttpUtility.HtmlDecode(Request.QueryString["Key"]);
                }
                catch (Exception E)
                {

                }
            }
            return View();
        }

        [HttpPost]
        public JsonResult SetupCourse()
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("CId") == null) && TempData.Peek("Guid") == null)
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    List<string> MPC = new List<string>();
                    MPC.Add("MyType#Course");
                    MPC.Add("EmpCode#" + Session["Guest_ID"].ToString());
                    MPC.Add("MyRole#" + Session["Role"].ToString());
                    MPC.Add("AnyFilter#" + ((TempData.Peek("CId") == null) ? "" : TempData.Peek("CId").ToString()));
                    DataSet Setup = ExecuteMe.Select("SetupHome", "Attendance", MPC);

                    if (Setup.Tables.Count > 0)
                    {
                        List<object> Courses = new List<object>();
                        DataTable D_Courses = Setup.Tables[0];

                        foreach (DataRow DR in D_Courses.Rows)
                        {
                            Courses.Add(new
                            {
                                CCode = Convert.ToInt32(DR["Code"].ToString()),
                                Key = Export.EncryptWithoutHour(DR["Code"].ToString()),
                                Main = DR["Main"].ToString(),
                                Course = DR["Course_Name"].ToString(),
                                Branch = DR["Branch"].ToString(),
                                Duration = DR["Course_Duration"].ToString(),
                                Extra = DR["Extra"].ToString(),
                                Color = ""
                            });
                        }

                        return Json(new { RMsg = "Success", RStatus = "Success", Courses = Courses }, JsonRequestBehavior.DenyGet);
                    }
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult Placement()
        {
            SetupGuest();
            if (Session["Guest_ID"] == null) Response.Redirect("/Main/Index");
            ViewBag.Message = "Placement";
            TempData["PId"] = "";
            if (Request.QueryString["Key"] != null && Request.QueryString["Key"].Length > 0)
            {
                try
                {
                    TempData["PId"] = HttpUtility.HtmlDecode(Request.QueryString["Key"]);
                }
                catch (Exception E)
                {

                }
            }
            return View();
        }

        [HttpPost]
        public JsonResult SetupPlacement()
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("PId") == null) && TempData.Peek("Guid") == null)
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    List<string> MPC = new List<string>();
                    MPC.Add("MyType#Placement");
                    MPC.Add("EmpCode#" + Session["Guest_ID"].ToString());
                    MPC.Add("MyRole#" + Session["Role"].ToString());
                    MPC.Add("AnyFilter#" + ((TempData.Peek("PId") == null) ? "" : TempData.Peek("PId").ToString()));
                    DataSet Setup = ExecuteMe.Select("SetupHome", "Attendance", MPC);

                    if (Setup.Tables.Count > 0)
                    {
                        List<object> Placement = new List<object>();
                        DataTable D_Placement = Setup.Tables[0];

                        foreach (DataRow DR in D_Placement.Rows)
                        {
                            //ResultRequired,CompanyName,RecuitmentType
                            Placement.Add(new
                            {
                                RecuitmentType = DR["RecuitmentType"].ToString(),
                                SubType = DR["SubType"].ToString(),
                                CompanyName = DR["CompanyName"].ToString(),
                                VisitFromM = DR["VisitFromM"].ToString(),
                                EveStatus = DR["EveStatus"].ToString()
                            });
                        }

                        return Json(new { RMsg = "Success", RStatus = "Success", Placement = Placement }, JsonRequestBehavior.DenyGet);
                    }
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult Club()
        {
            SetupGuest();
            if (Session["Guest_ID"] == null) Response.Redirect("/Main/Index");
            TempData["QId"] = "-1";
            return View();
        }

        public ActionResult Event()
        {
            SetupGuest();
            bool AnyError = true;
            if (Session["Guest_ID"] == null)
            {
                Response.Redirect("/Main/Index");
            }
            else
            {
                if (Request.QueryString["Mode"] != null && Request.QueryString["Mode"].Length > 0)
                {
                    if (Request.QueryString["Mode"] == "University" || Request.QueryString["Mode"] == "Club" || Request.QueryString["Mode"] == "All")
                    {
                        TempData["EId"] = "-1#" + Request.QueryString["Mode"].ToString() + "#";
                        AnyError = false;
                    }
                }
            }

            if (AnyError)
            {
                Response.Redirect("/Main/Index");
            }
            return View();
        }

        public ActionResult ClubDetails()
        {
            SetupGuest();
            if (Session["Guest_ID"] == null)
            {
                Response.Redirect("/Main/Index");
            }

            TempData["QId"] = "";
            if (Request.QueryString["Key"] != null && Request.QueryString["Key"].Length > 0)
            {
                try
                {
                    TempData["QId"] = Export.DecryptWithoutHour(Request.QueryString["Key"]);
                }
                catch (Exception E)
                {

                }
            }

            if (TempData.Peek("QId").ToString().Length <= 0)
            {
                Response.Redirect("/Main/Index");
            }

            return View();
        }

        [HttpPost]
        public JsonResult SetupClub()
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";
            string email = "", mob = "";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("QId") == null || TempData.Peek("QId").ToString().Length <= 0))
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    List<string> MPC = new List<string>();

                    bool IsDetailed = false;

                    if (TempData.Peek("QId").ToString() == "-1") MPC.Add("MyType#All Club");
                    else
                    {
                        MPC.Add("MyType#Club");
                        IsDetailed = true;
                    }

                    MPC.Add("EmpCode#" + Session["Guest_ID"].ToString());
                    MPC.Add("MyRole#" + Session["Role"].ToString());
                    MPC.Add("AnyFilter#" + TempData.Peek("QId"));


                    DataSet Setup = ExecuteMe.Select("SetupHome", "Attendance", MPC);
                    if (Setup.Tables.Count > 0)
                    {
                        List<object> Clubs = new List<object>();
                        List<object> Events = new List<object>();


                        DataTable D_Club = Setup.Tables[0];
                        DataTable D_Eve = Setup.Tables[1];

                        DataTable D_Urls = Setup.Tables[2];

                        string ClubUrl = "", ClubSlider = "", StaffMem = "", StuMem = "";
                        {
                            DataRow[] DRS = D_Urls.Select("Tag='ClubLogo'");
                            if (DRS.Length > 0 && DRS[0]["Site"].ToString().Length > 0) ClubUrl = DRS[0]["Site"].ToString();
                            DRS = D_Urls.Select("Tag='ClubSlider'");
                            if (DRS.Length > 0 && DRS[0]["Site"].ToString().Length > 0) ClubSlider = DRS[0]["Site"].ToString();
                            DRS = D_Urls.Select("Tag='BaseUrlExamPhoto'");
                            if (DRS.Length > 0 && DRS[0]["Site"].ToString().Length > 0) StuMem = DRS[0]["Site"].ToString() + "/";
                            DRS = D_Urls.Select("Tag='BaseUrlPayroll'");
                            if (DRS.Length > 0 && DRS[0]["Site"].ToString().Length > 0) StaffMem = DRS[0]["Site"].ToString() + "/assets/profiles/";

                            ////,'BaseUrlExamPhoto','BaseUrlPayroll'
                        }
                        //ClubSlider = "http://localhost:50754/Content/assets/club_doc/ClubSlider";

                        DataTable D_SliderMember = new DataTable();
                        if (TempData.Peek("QId").ToString() != "-1")
                        {
                            D_SliderMember = Setup.Tables[3];
                        }

                        foreach (DataRow DR in D_Club.Rows)
                        {
                            List<object> Slider = new List<object>();
                            List<object> Member = new List<object>();

                            if (TempData.Peek("QId").ToString() != "-1")
                            {
                                DataRow[] DRS = D_SliderMember.Select("Type='Slider' And MasterId=" + DR["Id"].ToString());

                                if (DRS.Length > 4)
                                {
                                    var rand = new Random();
                                    DRS = DRS.CopyToDataTable().AsEnumerable().OrderBy(r => rand.Next()).Take(4).ToArray();
                                }

                                foreach (DataRow DRS1 in DRS)
                                {
                                    Slider.Add(new
                                    {
                                        Slogan = Export.ToTitle(DRS1["RoleDescription"].ToString()),
                                        Photo = (ClubSlider != "" ? ClubSlider + "/" + DRS1["Name"].ToString() : "")
                                    });
                                }

                                if (DRS.Length <= 0)
                                {
                                    Slider.Add(new
                                    {
                                        Slogan = "Join University Club",
                                        Photo = "/Static/images/slider/club0.jpg"
                                    });
                                }

                                if (DRS.Length <= 1)
                                {
                                    Slider.Add(new
                                    {
                                        Slogan = "Join University Club",
                                        Photo = "/Static/images/slider/club1.jpg"
                                    });
                                }

                                if (DRS.Length <= 2)
                                {
                                    Slider.Add(new
                                    {
                                        Slogan = "Join University Club",
                                        Photo = "/Static/images/slider/club2.jpg"
                                    });
                                }

                                if (DRS.Length <= 3)
                                {
                                    Slider.Add(new
                                    {
                                        Slogan = "Join University Club",
                                        Photo = "/Static/images/slider/club3.jpg"
                                    });
                                }

                                DRS = D_SliderMember.Select("Type='Member' And MasterId=" + DR["Id"].ToString());
                                foreach (DataRow DRS1 in DRS)
                                {
                                    email = ""; mob = "";
                                    string df = DRS1["Code"].ToString();
                                    if (DRS1["Code"].ToString().Contains("GLA"))
                                    {                                     
                                        DataTable dtCon = ExecuteMe.Select("SELECT contactno,emailid from salary_management.emp_master WHERE employee_code='" + DRS1["Code"] + "' and `status`='ACTIVE'", "Attendance");
                                        if (dtCon.Rows.Count > 0)
                                        {
                                            email = dtCon.Rows[0]["emailid"].ToString();
                                            mob = dtCon.Rows[0]["contactno"].ToString();
                                        }
                                    }
                                    else
                                    {
                                        DataTable dtCon = ExecuteMe.Select("SELECT MobS,MEmail from gla_student_management.registrations where RNo='" + DRS1["Code"] + "' and Gender !='FEMALE'", "Attendance");
                                        if (dtCon.Rows.Count > 0)
                                        {
                                            email = dtCon.Rows[0]["MEmail"].ToString();
                                            mob = dtCon.Rows[0]["MobS"].ToString();
                                        }                                        
                                    }
                                    Member.Add(new
                                    {
                                        Name = Export.ToTitle(DRS1["Name"].ToString()),
                                        Role = Export.ToTitle(DRS1["Role"].ToString()),
                                        MemberType = Export.ToTitle(DRS1["MemberType"].ToString()),
                                        RoleDescription = Export.ToTitle(DRS1["RoleDescription"].ToString()),
                                        Course = (DRS1["Course"].ToString().Contains("-") == false ? Export.ToTitle(DRS1["Course"].ToString()) : (Export.ToTitle(DRS1["Course"].ToString().Split('-')[0]) + DRS1["Course"].ToString().Replace(DRS1["Course"].ToString().Split('-')[0], ""))),
                                        Photo = (DRS1["MemberType"].ToString() == "Staff" && StaffMem != "" ? StaffMem + "/" + DRS1["Code"].ToString() + ".jpg" : (DRS1["MemberType"].ToString() == "Student" && StuMem != "" ? StuMem + "/" + DRS1["Code"].ToString() + ".jpg" : "")),
                                        email = email,
                                        mob = mob,
                                    });
                                }
                            }

                            Clubs.Add(new
                            {
                                Key = Export.EncryptWithoutHour(DR["Id"].ToString()),
                                Name = Export.ToUpper(DR["ClubName"].ToString().Length > 25 && IsDetailed == false ? DR["ClubName"].ToString().Substring(0, 25) + ".." : DR["ClubName"].ToString()),
                                Tag = DR["Tag"].ToString(),
                                Description = (DR["Description"].ToString().Length > 100 && IsDetailed == false ? DR["Description"].ToString().Substring(0, 100) + ".." : DR["Description"].ToString()),
                                Logo = (ClubUrl != "" ? ClubUrl + "/" + DR["Logo"].ToString() : ""),
                                Rating = DR["Rating"].ToString(),
                                Event = D_Eve.Select("MasterId=" + DR["Id"].ToString()).Length,
                                Rules = DR["Rules"].ToString(),
                                FeeStructure = DR["FeeStructure"].ToString(),
                                Slider = Slider,
                                Member = Member
                            });
                        }

                        foreach (DataRow DR in D_Eve.Rows)
                        {
                            Events.Add(new
                            {
                                Key = Export.EncryptWithoutHour(DR["Id"].ToString() + "#" + DR["MasterId"].ToString() + "#Data"),
                                Id = DR["Id"].ToString(),
                                ClubId = DR["MasterId"].ToString(),
                                ClubName = Export.ToUpper(DR["ClubName"].ToString().Length > 25 && IsDetailed == false ? DR["ClubName"].ToString().Substring(0, 25) + ".." : DR["ClubName"].ToString()),
                                EventName = Export.ToUpper(DR["EventName"].ToString().Length > 25 && IsDetailed == false ? DR["EventName"].ToString().Substring(0, 25) + ".." : DR["EventName"].ToString()),
                                Description = (DR["Description"].ToString().Length > 100 && IsDetailed == false ? DR["Description"].ToString().Substring(0, 100) + ".." : DR["Description"].ToString()),

                                RegFrom = DR["RegFrom"].ToString(),
                                RegTill = DR["RegTill"].ToString(),

                                EveFrom = DR["EveFrom"].ToString(),
                                EveTill = DR["EveTill"].ToString(),

                                EveStatus = DR["EveStatus"].ToString(),
                                RegStatus = DR["RegStatus"].ToString(),

                                EveFromM = DR["EveFromM"].ToString(),

                                GLAFee = Convert.ToInt32(DR["EntryFeeGlau"].ToString()),
                                OtherFee = Convert.ToInt32(DR["EntryFeeOther"].ToString()),
                                FeeStructure = "GLA Univerity Member : " + Convert.ToInt32(DR["EntryFeeGlau"].ToString()) + " ₹/Member ##External Member : " + DR["EntryFeeOther"].ToString() + " ₹/Member",
                                Rules = DR["Rules"].ToString(),
                            });
                        }


                        return Json(new { RMsg = "Success", RStatus = "Success", Clubs = Clubs, Events = Events }, JsonRequestBehavior.DenyGet);
                    }
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult EventDetails()
        {
            SetupGuest();
            if (Session["Guest_ID"] == null)
            {
                Response.Redirect("/Main/Index");
            }

            TempData["EId"] = "";
            if (Request.QueryString["Key"] != null && Request.QueryString["Key"].Length > 0)
            {
                try
                {
                    TempData["EId"] = Export.DecryptWithoutHour(Request.QueryString["Key"]);
                }
                catch (Exception E)
                {

                }
            }

            if (TempData.Peek("EId").ToString().Length <= 0)
            {
                Response.Redirect("/Main/Index");
            }

            return View();
        }

        [HttpPost]
        public JsonResult SetupEvent()
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("EId") == null || TempData.Peek("EId").ToString().Length <= 0))
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    string[] SpltEId = TempData.Peek("EId").ToString().Split('#');
                    string Type = "Event";
                    string Mode = "";
                    if (SpltEId[0] == "-1")
                    {
                        Type = Type + " " + SpltEId[1];
                        Mode = SpltEId[1];
                    }
                    else
                    {
                        if (SpltEId[1] == "-1")
                        {
                            Type = Type + " University Data";
                            Mode = "University";
                        }
                        else
                        {
                            Type = Type + " Club Data";
                            Mode = "Club";
                        }
                    }
                    List<string> MPC = new List<string>();

                    MPC.Add("MyType#" + Type);
                    MPC.Add("EmpCode#" + Session["Guest_ID"].ToString());
                    MPC.Add("MyRole#" + Session["Role"].ToString());
                    MPC.Add("AnyFilter#" + SpltEId[0]);


                    DataSet Setup = ExecuteMe.Select("SetupHome", "Attendance", MPC);
                    if (Setup.Tables.Count > 0)
                    {
                        List<object> Events = new List<object>();
                        bool IsDetailed = true;
                        DataTable D_Eve = Setup.Tables[0];

                        foreach (DataRow DR in D_Eve.Rows)
                        {
                            List<object> Slider = new List<object>();
                            List<object> Member = new List<object>();

                            Events.Add(new
                            {
                                Key = Export.EncryptWithoutHour(DR["Id"].ToString() + "#" + DR["MasterId"].ToString() + "#Data"),
                                Id = DR["Id"].ToString(),
                                ClubId = DR["MasterId"].ToString(),
                                ClubName = Export.ToUpper(DR["ClubName"].ToString().Length > 25 && IsDetailed == false ? DR["ClubName"].ToString().Substring(0, 25) + ".." : DR["ClubName"].ToString()),
                                EventName = Export.ToUpper(DR["EventName"].ToString().Length > 25 && IsDetailed == false ? DR["EventName"].ToString().Substring(0, 25) + ".." : DR["EventName"].ToString()),
                                Description = (DR["Description"].ToString().Length > 100 && IsDetailed == false ? DR["Description"].ToString().Substring(0, 100) + ".." : DR["Description"].ToString()),

                                FileID = DR["FileID"].ToString(),
                                FileType = DR["FileType"].ToString(),

                                RegFrom = DR["RegFrom"].ToString(),
                                RegTill = DR["RegTill"].ToString(),

                                EveFrom = DR["EveFrom"].ToString(),
                                EveTill = DR["EveTill"].ToString(),

                                EveStatus = DR["EveStatus"].ToString(),
                                RegStatus = DR["RegStatus"].ToString(),

                                EveFromM = DR["EveFromM"].ToString(),

                                GLAFee = Convert.ToInt32(DR["EntryFeeGlau"].ToString()),
                                OtherFee = Convert.ToInt32(DR["EntryFeeOther"].ToString()),

                                FeeStructure = "GLA Univerity Member : " + Convert.ToInt32(DR["EntryFeeGlau"].ToString()) + " ₹/Member ##External Member : " + DR["EntryFeeOther"].ToString() + " ₹/Member",

                                Rules = DR["Rules"].ToString(),

                                Slider = Slider,
                                Member = Member
                            });
                        }


                        return Json(new { RMsg = "Success", RStatus = "Success", Events = Events, Mode = Mode }, JsonRequestBehavior.DenyGet);
                    }
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult Contact()
        {
            SetupGuest();
            ViewBag.Message = "Contact Us";

            return View();
        }

        public ActionResult Admission()
        {
            SetupGuest();
            if (Session["Guest_ID"] == null)
            {
                Response.Redirect("/Main/Index");
            }
            TempData["AId"] = "";
           
            return View();
        }

        [HttpPost]
        public JsonResult CheckAllowSignUp()
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";
            string IsOtpRequired="YES";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("AId") == null))
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    List<object> Campus = new List<object>();
                    DataTable dtCm = ExecuteMe.Select("SELECT CampusName,CampusCode,CampusMode,OpenForAdmissionSubSession FROM campus_master WHERE IsActive=1 AND FIND_IN_SET('Lead',AllowFor)", "Student");
                    foreach (DataRow DR in dtCm.Rows)
                    {
                        Campus.Add(new
                        {
                            CampusName = DR["CampusName"].ToString(),
                            CampusCode = DR["CampusCode"].ToString(),
                            CampusMode = DR["CampusMode"].ToString(),
                            SubSession = GetSubSession(DR["CampusCode"].ToString(),DR["OpenForAdmissionSubSession"].ToString()),
                        });
                    }
                    DataTable dt = ExecuteMe.Select("Select showsignup from lms.barriers;", "Lms");
                    if (Session["QueryString"] != null)
                    {
                        Dictionary<string, string> keyValuePairs = Session["QueryString"] as Dictionary<string, string>;
                        DataTable dtOtpReq= ExecuteMe.Select("SELECT OTPRequired FROM lms.consultent_master WHERE EmpCode='"+ keyValuePairs["SubmittedByCode"].ToString() + "'", "Student");
                        if(dtOtpReq.Rows.Count > 0)
                        {
                            IsOtpRequired = dtOtpReq.Rows[0][0].ToString().ToUpper();
                        }
                    }

                    return Json(new { RMsg = "Success", RStatus = "Success",AllowSignUp = dt.Rows[0][0].ToString(), Campus= Campus, IsOtpRequired= IsOtpRequired }, JsonRequestBehavior.DenyGet);
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }
        protected string GetSubSession(string CampusCode,string subSessionString)
        {
            string SubSession = "";
            for (int i = 0; i < subSessionString.Split(',').Length; i++)
            {
                DataTable dt = ExecuteMe.Select("SELECT CurrentSession FROM `campus_session_mapping` WHERE CampusCode=" + CampusCode + " AND AdmissionSubSession='"+ subSessionString.Split(',')[i] + "' AND ApplicationCode=2;", "Student");
                if (dt.Rows.Count > 0)
                {
                    SubSession += subSessionString.Split(',')[i]+"#"+dt.Rows[0][0].ToString()+",";
                }
            }
            
            return SubSession.Substring(0, SubSession.Length-1);
        }

        [HttpPost]
        public JsonResult SetupAdmission(string AdmitMode,string SubSession)
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";
            
            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("AId") == null))
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    //AdmitMode = AdmitMode == "Online" ? "Online" : "Full Time,Part Time";
                  
                    List<string> MPC = new List<string>();
                    MPC.Add("MyType#Admission");
                    MPC.Add("EmpCode#" + SubSession);
                    MPC.Add("MyRole#" + Session["Role"].ToString());
                    MPC.Add("AnyFilter#"+AdmitMode);


                    DataSet Setup = ExecuteMe.Select("SetupHome", "Attendance", MPC);
                    if (Setup.Tables.Count > 0)
                    {
                        List<object> Courses = new List<object>();
                        List<object> Country = new List<object>();
                        
                        DataTable D_Ses = Setup.Tables[0];
                      
                     
                        string AllowSignUp = D_Ses.Rows[0]["AllowSignUp"].ToString();


                        DataTable D_Country = Setup.Tables[1];
                        foreach (DataRow DR in D_Country.Rows)
                        {
                            Country.Add(new
                            {
                                Country = DR["Country"].ToString(),
                                State = DR["State"].ToString(),
                                District = DR["District"].ToString(),
                            });
                        }

                        DataTable D_Courses = Setup.Tables[2];
                        DataTable D_Eligibility = Setup.Tables[3];
                       
                        foreach (DataRow DR in D_Courses.Rows)
                        {
                            DataRow[] DRS = D_Eligibility.Select("Code=" + DR["Code"].ToString() + " And Semester='" + DR["Semester"].ToString() + "'");
                            if (DRS.Length > 0)
                            {
                                List<object> Eligibility = new List<object>();
                                foreach (DataRow DRE in DRS)
                                {
                                    Eligibility.Add(new
                                    {
                                        MinQual = DRE["MinQualText"].ToString(),
                                        Qualification = DRE["Subjective"].ToString(),
                                        OverPer = Convert.ToDouble(DRE["MinPer"].ToString()),
                                        PCMPer = Convert.ToDouble(DRE["MinPCM"].ToString()),
                                        Relax = Convert.ToDouble(DRE["Relaxation"].ToString()),
                                        Age = Convert.ToDouble(DRE["MinAge"].ToString())
                                    });
                                }

                                Courses.Add(new
                                {
                                    CCode = Convert.ToInt32(DR["Code"].ToString()),
                                    Course = DR["Course"].ToString(),
                                    Branch = DR["Branch"].ToString(),
                                    Type = DR["Type"].ToString(),
                                    Mode = DR["Mode"].ToString(),
                                    Value = DR["Value"].ToString(),
                                    Eligibility = Eligibility
                                });
                            }
                        }
                        

                        return Json(new { RMsg = "Success", RStatus = "Success", Courses = Courses, Country = Country, AllowSignUp = AllowSignUp }, JsonRequestBehavior.DenyGet);
                    }
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult SignUpForm(NewSignUpForm NF)
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if (Session["SignUpCaptchaCode"] == null)
                {
                    RMsg = "Sorry! Invalid Registration Request Found. Please Re-Visit Registration Form";
                    RStatus = "Error";
                }
                else
                {
                    if (NF == null || NF.Captcha.Trim().Length <= 0 || NF.Name.Trim().Length <= 0 || NF.FName.Trim().Length <= 0 || NF.Email.Trim().Length <= 5 || NF.ContactNo.Trim().Length <= 9)
                    {
                        RMsg = "Sorry! Invalid Data Found In Registration Request. Please Fill Complete Registration Form Before Submit";
                        RStatus = "Error";
                    }
                    else
                    {
                        if (NF.Captcha != Export.DecryptWithoutHour(Session["SignUpCaptchaCode"].ToString()))
                        {
                            RMsg = "Sorry! You Have Entered Wrong Captcha. Please Enter Correct Captcha";
                            RStatus = "Error";
                        }
                        else
                        {
                            MetaDataExtensions metaDataExtensions = new MetaDataExtensions();
                            string subSession = NF.Value.Split('#')[4];
                            string activeSession = MetaDataExtensions.GetCurrentSession(Application.LMS, ConvertData.ToInt(NF.Campus.Split('#')[1]), subSession);
                            if (string.IsNullOrEmpty(activeSession))
                            {
                                RMsg = "Sorry! Session Not Active Of This Course For Registration, For Any Enquiry Call Given Contact Number ";
                                RStatus = "Error";

                                return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
                            }
                            NF.Session = activeSession;

                            NF.TenthPercantage = NF.TenthPercantage == null ? "" : NF.TenthPercantage;
                            //If try to re-signup same course on same session
                            DataTable dtCheckResignup = ExecuteMe.Select("SELECT Mode_GLAU_Rgno FROM signup_student_master_temp WHERE `Session`='"+ activeSession + "' AND CampusCode="+ NF.Campus.Split('#')[1] + " and Corr_Mob_Student='"+ NF.ContactNo.Trim() + "' AND Col1='"+ NF.Value.Split('#')[0] + "' and AdmitSemMode='"+ subSession + "'", "LMS");
                            DataTable dtCheckFail = ExecuteMe.Select("SELECT * FROM lms.lead_master WHERE ExamStatus='Failed' AND Sourse_Course_Code='"+ NF.Value.Split('#')[0] + "' AND Contact_1='"+ NF.ContactNo.Trim() + "' and `Session`='" + activeSession + "' AND CampusCode=" + NF.Campus.Split('#')[1] + " and SemType='"+ subSession + "'", "LMS");

                            if (dtCheckResignup.Rows.Count > 0 && dtCheckFail.Rows.Count <= 0)
                            {
                                RMsg = "Sorry! You Have Already Registered On This Course.Use "+dtCheckResignup.Rows[0][0].ToString()+ " For Login, For Any Enquiry Call Given Contact Number ";
                                RStatus = "Error";

                                return Json(new { RMsg = RMsg, RStatus = RStatus}, JsonRequestBehavior.DenyGet);
                            }

                            DataTable AllowSignUp = ExecuteMe.Select("SELECT showsignup,LoginSMS,TransferLead from barriers", "LMS");
                            if (AllowSignUp.Rows.Count > 0 && AllowSignUp.Rows[0][0].ToString().ToUpper() == "Yes".ToUpper())
                            {
                                DataTable NextRef = ExecuteMe.Select("Select CAST(IFNULL((MAX(ReferenceNo)+1),CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'0001')) as CHAR) 'RefNo' from lms.signup_request where DATE(EntryOn)=DATE(now())", "Lms");
                                if (NextRef.Rows.Count > 0)
                                {
                                    string RandPass = (new Random()).Next(100000, 1000000).ToString("D6");
                                    string RefNo = NextRef.Rows[0][0].ToString();
                                    string[] Office = NF.District.Split('#');

                                    string currentSession = activeSession;

                                    NF.Name = NF.Name.Trim().ToUpper();
                                    NF.FName = NF.FName.Trim().ToUpper();
                                    NF.District = Office[2];


                                    ExecuteMe.DeleteInsertUpdate("insert into lms.signup_request (ReferenceNo,Session,UserName,UserFather,UserContactNo,UserState,UserDistrict,UserAdmissionOffice,UserHighRoll,UserDOB,UserGender,EntryOn,EntryFrom,OTPCode,OTPSendOn,OTPAttempt,OTPValidTill,OTPStatus,DirectOTP,DirectFrom,DirectOn,CampusCode,MAdmitSemMode,RedirectFrom) values ('" + RefNo + "','" + currentSession + "','" + NF.Name + "','" + NF.FName + "','" + NF.ContactNo + "','" + NF.State + "','" + Office[2] + "','" + Office[3] + "','" + RefNo + "',NULL,'',now(),'" + HttpContext.Request.UserHostAddress + "','" + RandPass + "',now(),0,DATE_ADD(now(),INTERVAL 5 MINUTE),'Pending','Y','" + HttpContext.Request.UserHostAddress + "@ByPass',now()," + NF.Campus.Split('#')[1] + ",'" + NF.Value.Split('#')[4] + "','" + NF.RedirectFrom + "')", "LMS");

                                    List<string> MPC = new List<string>();
                                    MPC.Add("MyRefNo#" + RefNo);
                                    MPC.Add("AdmitType#"+NF.Value.Split('#')[3]);
                                    MPC.Add("AdmitSemMode#" + NF.Value.Split('#')[4]);
                                    DataSet Registration = ExecuteMe.Select("AssignRegistrationNo", "LMS", MPC);
                                    DataTable dtuu1 = Registration.Tables[0];

                                    if (dtuu1.Rows.Count > 0)
                                    {
                                        NF.GLARegNo = dtuu1.Rows[0][0].ToString();
                                        ExecuteMe.DeleteInsertUpdate("update signup_student_master_temp set Mother_Name = '" + NF.MName + "',Email='" + NF.Email+"',Nature_Prog= '" + NF.Value.Split('#')[3] + "', Course = '" + NF.Course + "', Branch = '" + NF.Branch + "', Col1 = '" + NF.Value.Split('#')[0] + "', Semester = '" + NF.Value.Split('#')[1] + "', Admission_Type = '" + NF.Value.Split('#')[2] + "',CampusCode='" + NF.Campus.Split('#')[1]+ "',High_Per='"+NF.TenthPercantage+"' where Mode_GLAU_Rgno = '" + dtuu1.Rows[0][0].ToString() + "';", "LMS");
                                        string Status = "Success";
                                        string SMS = AllowSignUp.Rows[0]["LoginSMS"].ToString().Replace("#Reg#", dtuu1.Rows[0][0].ToString()).Replace("#Pass#", dtuu1.Rows[0][1].ToString());

                                        //Transfer Lead To Lead Management
                                        if (AllowSignUp.Rows[0]["TransferLead"].ToString().ToUpper() == "YES")
                                        {
                                            try
                                            {

                                               TransferToLeadMgmt(NF);
                                            }
                                            catch (Exception ex)
                                            {
                                                string filePath = @"C:\\LeadManagement.txt";
                                                using (StreamWriter writer = new StreamWriter(filePath, true))
                                                {
                                                    writer.WriteLine("Error In Push Lead (8085 To 8070) : RegNo : " + dtuu1.Rows[0][0].ToString() + " : " + ex.Message + "<br/>" + Environment.NewLine + "StackTrace :" + ex.StackTrace +
                                                        "" + Environment.NewLine + "Date :" + DateTime.Now.ToString());
                                                    writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                                                }
                                            }
                                        }
                                        
                                        Status =Export.messagesenders(NF.ContactNo, AllowSignUp.Rows[0]["LoginSMS"].ToString().Replace("#Reg#", dtuu1.Rows[0][0].ToString()).Replace("#Pass#", dtuu1.Rows[0][1].ToString()),"GLAUNY");
                                        Session["AllowDirect"] = Export.Encrypt(dtuu1.Rows[0][1].ToString());
                                        if (Status.Contains("Success"))
                                        {
                                            return Json(new { RMsg = SMS, RStatus = "Success", Direct = dtuu1.Rows[0][0].ToString() }, JsonRequestBehavior.DenyGet);
                                        }
                                        else
                                        {
                                            if (Status.Contains("Sorry") == false)
                                            {
                                                return Json(new { RMsg = SMS, RStatus = "Success", Direct = dtuu1.Rows[0][0].ToString() }, JsonRequestBehavior.DenyGet);
                                            }
                                            else
                                            {
                                                //If SMS Not Send
                                                return Json(new { RMsg = SMS + " " + Status, RStatus = "Success", Direct = dtuu1.Rows[0][0].ToString() }, JsonRequestBehavior.DenyGet);
                                                //RMsg = SMS+" "+Status;
                                                //RStatus = "Success";
                                            }
                                        }
                                        
                                    }
                                    else
                                    {
                                        RMsg = "Sorry! Error Occurred During Registration. Please Try Later After Some Time";
                                        RStatus = "Error";
                                    }
                                }
                                else
                                {
                                    RMsg = "Sorry! Error Occurred During Registration. Please Try Later";
                                    RStatus = "Error";
                                }
                            }
                            else
                            {
                                RMsg = "Sorry! New Registration Window Has Been Closed";
                                RStatus = "Error";
                            }
                        }
                    }
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }
        public void TransferToLeadMgmt(NewSignUpForm NF)
        {
            string Lead_Source_Type = "GLAMS", Lead_Source_Name = "GLAMS", Source_Medium = "GLAMS", CampaignName="GLAMS",Counsellor="",submittedBy= "GLAUADMIN";
            if (Session["QueryString"] != null)
            {
                Dictionary<string,string> keyValuePairs= Session["QueryString"] as Dictionary<string,string>;
                Lead_Source_Type = "Online";
                Lead_Source_Name = keyValuePairs["Source"].ToString();
                Source_Medium = keyValuePairs["Medium"].ToString();
                CampaignName = keyValuePairs["Campaign"].ToString();
                submittedBy= keyValuePairs["SubmittedByCode"].ToString();
                //Counsellor = keyValuePairs["CounsellorCode"].ToString() + "#" + keyValuePairs["CounsellorName"].ToString();
            }
            //Assign Default Counsellor To Shiksha If Already Assign to siksha
            //DataTable dtCounsellor = ExecuteMe.Select("SELECT Assigned_To FROM lms.lead_master WHERE Assigned_To='EXT231611' AND AssignedToName='Shiksha' AND Contact_1='" + NF.ContactNo + "' and `Session`='" + NF.Session+"'", "Student");
            //if (dtCounsellor.Rows.Count > 0)
            //{
            //    Counsellor = dtCounsellor.Rows[0][0].ToString();
            //}

            DataTable dt = ExecuteMe.Select("SELECT `Password` FROM lms.permission WHERE EmpoyeeCode='"+submittedBy+"' ", "Student");
                TokenRequest T = Export.getToken(submittedBy, dt.Rows[0]["Password"].ToString());
                if (T.Message == "OK")
                {
                    PushLead lead = new PushLead();
                    lead.Session = NF.Session;
                    lead.Course_Name = NF.Course;
                    lead.Study_Mode = NF.Value.Split('#')[3]=="Online"?"Online":"Offline";
                    lead.Admision_Type = NF.Mode.Split('#')[2];
                    lead.Lead_Source_Type = Lead_Source_Type;
                    lead.Lead_Source_Name = Lead_Source_Name;
                    lead.Source_Medium = Source_Medium;
                    lead.Campaign = CampaignName;
                    lead.Counseller = Counsellor;
                    lead.Sourse_Course_Code = NF.Mode.Split('#')[0];
                    lead.Name = NF.Name;
                    lead.DOB = NF.DOB;
                    lead.Father_Name = NF.FName;
                    lead.Mother_Name = "";
                    lead.Country = NF.Country;
                    lead.State = NF.State;
                    lead.District = NF.District;
                    lead.Locality = "";
                    lead.Contact_1 = NF.ContactNo;
                    lead.Contact_2 = "";
                    lead.Email_1 = NF.Email;
                    lead.Email_2 = "";
                    lead.Address = "";
                    lead.GLARegNo = NF.GLARegNo;
                    lead.Course_Name = NF.Course + "#" + NF.Branch;
                    lead.Campus = NF.Campus; 
                    lead.SubSession = NF.SubSession; 
                    

                    PushLeadResponse P_Lead = Export.pushLead(lead, T.Token.access_token);
                    if (P_Lead.Response == "Success")
                    {
                        //Console.WriteLine(P_Lead.Message.Message);
                    }
                    else
                    {
                        //Console.WriteLine(P_Lead.Response);
                    }
            }
           
        }
        [HttpPost]
        public JsonResult GetValidateDirectSignupOtp(string ContactNo,string OprType)
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (OprType == "GetOtp")
            {
                string OTP = (new Random()).Next(100000, 1000000).ToString("D6");
                string OTPMessage = $"Your OTP-{OTP} for GLAMS Registration is valid for next 2 minutes. -GLA University";
                string Status = Export.messagesenders(ContactNo, OTPMessage, "GLAUNY");
                if (Status.Contains("Success"))
                {
                    RMsg = "OTP Sent Successfully To " + ContactNo + " Number";
                    RStatus = "Success";
                    Session["DirectSignupOTP"] = OTP;
                }
                else
                {
                    RMsg = "Sorry! Error Occurred During OTP Sending. Please Try Later";
                    RStatus = "Error";
                }

            }
            if (OprType =="Validate OTP")
            {
                if (Session["DirectSignupOTP"] != null)
                {
                    if (Session["DirectSignupOTP"].ToString() == ContactNo)
                    {
                        RMsg = "OTP Verified Successfully";
                        RStatus = "Success";
                    }
                    else
                    {
                        RMsg = "Sorry! You Have Entered Wrong OTP. Please Enter Correct OTP";
                        RStatus = "Error";
                    }
                }
                else
                {
                    RMsg = "Sorry! OTP Session Expired. Please Re-Generate OTP";
                    RStatus = "Error";
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }
        public ActionResult About()
        {
            SetupGuest();
            return View();
        }


        public ActionResult Department()
        {
            SetupGuest();
            TempData["DId"] = "";
            return View();
        }

        [HttpPost]
        public JsonResult SetupDepartment()
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("DId") == null))
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    List<string> MPC = new List<string>();
                    MPC.Add("MyType#Faculty");
                    MPC.Add("EmpCode#" + Session["Guest_ID"].ToString());
                    MPC.Add("MyRole#" + Session["Role"].ToString());
                    MPC.Add("AnyFilter#");

                    DataSet Setup = ExecuteMe.Select("SetupHome", "Attendance", MPC);
                    if (Setup.Tables.Count > 0)
                    {
                        List<string> Department = new List<string>();
                        List<object> Faculty = new List<object>();

                        DataTable D_Dep = Setup.Tables[0];
                        DataTable D_Fac = Setup.Tables[1];
                        DataTable D_Urls = Setup.Tables[2];

                        foreach (DataRow DR in D_Dep.Rows)
                        {
                            Department.Add((DR["santioneddeptt"].ToString().Contains("-") == false ? Export.ToTitle(DR["santioneddeptt"].ToString()) : (Export.ToTitle(DR["santioneddeptt"].ToString().Split('-')[0]) + DR["santioneddeptt"].ToString().Replace(DR["santioneddeptt"].ToString().Split('-')[0], ""))));
                        }

                        foreach (DataRow DR in D_Fac.Rows)
                        {
                            Faculty.Add(new
                            {
                                EId = DR["EncID"].ToString(),
                                Photo = (DR["EncID"].ToString() == "" ? "" : D_Urls.Rows[0][0].ToString() + "/assets/profiles/" + DR["EncID"].ToString() + ".jpg"),
                                Dep = (DR["santioneddeptt"].ToString().Contains("-") == false ? Export.ToTitle(DR["santioneddeptt"].ToString()) : (Export.ToTitle(DR["santioneddeptt"].ToString().Split('-')[0]) + DR["santioneddeptt"].ToString().Replace(DR["santioneddeptt"].ToString().Split('-')[0], ""))),
                                Desg = Export.ToTitle(DR["deisgnation"].ToString()),
                                Title = DR["NameTitle"].ToString(),
                                Name = Export.ToTitle(DR["first_name"].ToString()),
                                Email = Export.ToLower(DR["emailid"].ToString())
                            });
                        }

                        return Json(new { RMsg = "Success", RStatus = "Success", Department = Department, Faculty = Faculty }, JsonRequestBehavior.DenyGet);
                    }
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }


        public ActionResult Faculty()
        {
            SetupGuest();
            TempData["FId"] = "";
            if (Request.QueryString["Key"] != null && Request.QueryString["Key"].Length > 0)
            {
                try
                {
                    TempData["FId"] = (Request.QueryString["Key"]);
                }
                catch (Exception E)
                {

                }
            }

            if (TempData.Peek("FId").ToString().Length <= 0)
            {
                Response.Redirect("/Main/Index");
            }
            return View();
        }

        [HttpPost]
        public JsonResult SetupFaculty()
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("FId") == null || TempData.Peek("FId").ToString().Length <= 0))
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    DataTable E = ExecuteMe.Select("SELECT employee_code from emp_master where IFNULL(EncID,'')='" + TempData.Peek("FId") + "';", "Salary");
                    if (E.Rows.Count <= 0)
                    {
                        RMsg = "Sorry! Invalid Request Data Detected";
                        RStatus = "Error";
                    }
                    else
                    {
                        List<string> MPC = new List<string>();
                        MPC.Add("MyType#Faculty Details");
                        MPC.Add("EmpCode#" + Session["Guest_ID"].ToString());
                        MPC.Add("MyRole#" + Session["Role"].ToString());
                        MPC.Add("AnyFilter#" + E.Rows[0][0].ToString());

                        DataSet Setup = ExecuteMe.Select("SetupHome", "Attendance", MPC);
                        if (Setup.Tables.Count > 0)
                        {
                            List<object> Profile = new List<object>();
                            List<object> QualProfile = new List<object>();
                            List<object> ResearchProfile = new List<object>();
                            List<string> ResearchArea = new List<string>();
                            List<object> AwardMembership = new List<object>();

                            DataTable D_Base = Setup.Tables[0];
                            DataTable D_Exp = Setup.Tables[1];
                            DataTable D_Qual = Setup.Tables[2];
                            DataTable D_Research = Setup.Tables[3];
                            DataTable D_Urls = Setup.Tables[4];

                            DataTable D_RArea = Setup.Tables[5];
                            DataTable D_RAwardMem = Setup.Tables[6];

                            {
                                int Indus = 0, Other = 0, Teach = 0, GLA = 0;
                                string IndusExp = "", OtherExp = "", TeachExp = "", GLAExp = "";
                                DataRow DR = D_Base.Rows[0];

                                {

                                    GLA = Convert.ToInt32(DR["Days"].ToString());
                                    if (DR["staff_type"].ToString() == "TEACHING") Teach = Convert.ToInt32(DR["Days"].ToString());
                                    if (DR["staff_type"].ToString() != "TEACHING") Other = Convert.ToInt32(DR["Days"].ToString());

                                    DataRow[] DE = D_Exp.Select("exp_area='Education'");
                                    if (DE.Length > 0) Teach = Teach + Convert.ToInt32(DE[0]["Days"].ToString());

                                    DE = D_Exp.Select("exp_area='Industrial'");
                                    if (DE.Length > 0) Indus = Indus + Convert.ToInt32(DE[0]["Days"].ToString());

                                    DE = D_Exp.Select("exp_area='Others'");
                                    if (DE.Length > 0) Other = Other + Convert.ToInt32(DE[0]["Days"].ToString());

                                    if (GLA >= 183) GLAExp = ((Math.Floor(GLA / 365.00) + ((GLA % 365) >= 183 ? 1 : 0)) + ((GLA % 365) >= 183 ? " (Approx.)" : "+"));
                                    if (Teach >= 183) TeachExp = ((Math.Floor(Teach / 365.00) + ((Teach % 365) >= 183 ? 1 : 0)) + ((Teach % 365) >= 183 ? " (Approx.)" : "+"));
                                    if (Indus >= 183) IndusExp = ((Math.Floor(Indus / 365.00) + ((Indus % 365) >= 183 ? 1 : 0)) + ((Indus % 365) >= 183 ? " (Approx.)" : "+"));
                                    if (Other >= 183) OtherExp = ((Math.Floor(Other / 365.00) + ((Other % 365) >= 183 ? 1 : 0)) + ((Other % 365) >= 183 ? " (Approx.)" : "+"));
                                }

                                foreach (DataRow DR1 in D_RArea.Rows)
                                {
                                    ResearchArea.Add(DR1["ResearchArea"].ToString());
                                }

                                foreach (DataRow DR1 in D_Qual.Rows)
                                {
                                    QualProfile.Add(new
                                    {
                                        Degree = DR1["degree"].ToString(),
                                        Board = DR1["board"].ToString(),
                                        Year = DR1["year"].ToString(),
                                        Special = Export.ToTitle(DR1["specialization"].ToString())
                                    });
                                }

                                foreach (DataRow DR1 in D_Research.Rows)
                                {
                                    ResearchProfile.Add(new
                                    {
                                        ResearchType = DR1["ResearchType"].ToString(),
                                        DocumentType = DR1["DocumentType"].ToString(),
                                        Source = DR1["Source"].ToString(),
                                        Authors = DR1["Authors"].ToString(),
                                        Title = DR1["Title"].ToString(),
                                        Year = Convert.ToInt32(DR1["Year"].ToString()),
                                        PublicationDate = Convert.ToDateTime(DR1["PublicationDateNew"].ToString()),
                                        Publisher = DR1["Publisher"].ToString(),
                                        Link = DR1["Link"].ToString(),

                                        ConferenceName = DR1["ConferenceName"].ToString(),
                                        Issue = DR1["Issue"].ToString(),
                                        Volume = DR1["Volume"].ToString(),
                                        PageStart = DR1["PageStart"].ToString(),
                                        PageEnd = DR1["PageEnd"].ToString(),
                                        DOI = DR1["DOI"].ToString(),
                                    });
                                }
                                foreach (DataRow item in D_RAwardMem.Rows)
                                {
                                    AwardMembership.Add(new {
                                         Type=item["Type"],
                                         Year = item["AYear"],
                                        AwardLevel=item["AwardLevel"],
                                        AwardTitle = item["AwardTitle"],
                                        MemDuration = item["MembershipDuration"],
                                        MemNumber = item["MembershipNumber"],
                                        MemAgency = item["MembershipAgency"],
                                        SubSpecial=item["SubjectSpecialization"],
                                        MyArea = item["MyResearchArea"],
                                    });
                                }
                                Profile.Add(new
                                {
                                    EId = DR["EncID"].ToString(),
                                    Photo = (DR["EncID"].ToString() == "" ? "" : D_Urls.Rows[0][0].ToString() + "/assets/profiles/" + DR["EncID"].ToString() + ".jpg"),
                                    Name = DR["NameTitle"].ToString() != "" ? DR["NameTitle"].ToString() + " " + Export.ToTitle(DR["first_name"].ToString()) : Export.ToTitle(DR["first_name"].ToString()),
                                    Desg = Export.ToTitle(DR["deisgnation"].ToString()),
                                    Dep = (DR["santioneddeptt"].ToString().Contains("-") == false ? Export.ToTitle(DR["santioneddeptt"].ToString()) : (Export.ToTitle(DR["santioneddeptt"].ToString().Split('-')[0]) + DR["santioneddeptt"].ToString().Replace(DR["santioneddeptt"].ToString().Split('-')[0], ""))),
                                    Email = Export.ToLower(DR["emailid"].ToString()),
                                    Contact = (DR["contactno"].ToString()),
                                    GLAExp = GLAExp,
                                    TeachExp = TeachExp,
                                    IndusExp = IndusExp,
                                    OtherExp = OtherExp,
                                    QualProfile = QualProfile,
                                    ResearchProfile = ResearchProfile,
                                    ResearchArea = ResearchArea ,
                                    AwardMem= AwardMembership,
                                });
                            }

                            return Json(new { RMsg = "Success", RStatus = "Success", Profile = Profile }, JsonRequestBehavior.DenyGet);
                        }
                    }
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }

        #region Admission Single Page
        public ActionResult SignupDirect()
        {
            //return Redirect("Admission");
            // string msg = $"Your OTP-{OTP} for GLAMS Registration is valid for next 2 minutes. -GLA University";
            //http://sms.vrinfosoft.co.in/unified.php?key=nl57175ds2424NL5DS5717&sndr=GLAUNY
            Dictionary<string, string> valuePairs = Export.ParseQueryString(Request.QueryString.ToString());
            if (valuePairs != null && valuePairs.ContainsKey("Source") && valuePairs.ContainsKey("SubmittedByName"))
            {
                if (!valuePairs.ContainsKey("SubmittedByCode") || !valuePairs.ContainsKey("SubmittedByName"))
                {
                    return Redirect("Admission");
                }
                ViewBag.Name = Export.ToTitle(valuePairs["SubmittedByName"]);
                Session["QueryString"] = valuePairs;
                SetupGuest();
                TempData["AId"] = "";
                return View();
            }
            else
            {
                return Redirect("Admission");
            }
        }
        #endregion

        public ActionResult Pratham()
        {
            SetupGuest();
            return View();
        }
        [HttpPost]
        public JsonResult PrathamSummary()
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("PId") == null) && TempData.Peek("Guid") == null)
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    string FEE_EXPIRED_QUERY = "select ReferenceNo,UniversityName from pratham_summary where Status = 'Active';";

                    DataTable FeePerExQueryResult = ExecuteMe.Select(FEE_EXPIRED_QUERY, "Attendance");
                    List<PrathamSummaryMaster> list2 = FeePerExQueryResult.AsEnumerable().Select(x => new PrathamSummaryMaster(x["ReferenceNo"].ToString(), x["UniversityName"].ToString())).ToList();
                    return Json(new { RMsg = "Success", RStatus = "Success", list = list2 }, JsonRequestBehavior.DenyGet);
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult PrathamDetailed(string ReferenceNo)
        {
            string RMsg = "Sorry! Error During Data Fetch";
            string RStatus = "Error";

            if (Session["Guest_ID"] == null)
            {
                RMsg = "Sorry! Your Session Is Not Active. Please Re-Login To Perform Action";
                RStatus = "Error";
            }
            else
            {
                if ((TempData.Peek("PId") == null) && TempData.Peek("Guid") == null)
                {
                    RMsg = "Sorry! Invalid Request Detected";
                    RStatus = "Error";
                }
                else
                {
                    string FEE_EXPIRED_QUERY = "SELECT ReferenceNo, Head, Text from pratham_detailed where ReferenceNo = '" + ReferenceNo + "';";

                    DataTable FeePerExQueryResult = ExecuteMe.Select(FEE_EXPIRED_QUERY, "Attendance");

                    List<PrathamDetailedMaster> list2 = FeePerExQueryResult.AsEnumerable().Select(x => new PrathamDetailedMaster(x["ReferenceNo"].ToString(), x["Head"].ToString(), x["Text"].ToString())).ToList();
                    return Json(new { RMsg = "Success", RStatus = "Success", list = list2 }, JsonRequestBehavior.DenyGet);
                }
            }
            return Json(new { RMsg = RMsg, RStatus = RStatus }, JsonRequestBehavior.DenyGet);
        }

        #region Club Management
        public class Authenticate
        {
            public string Username { set; get; }
            public string Password { set; get; }
            public string LoginType { set; get; }
            public string UserType { get; set; }
            public string Image { get; set; }
        }
        public class AddSt
        {
            public string ClbName { get; set; }
            public string SrollNo { get; set; }
            public string StName { get; set; }
            public string Clbid { get; set; }
            public string Course { get; set; }
            public string Branch { get; set; }
            public string Rem { get; set; }
            public string AttachmentFile { get; set; }
        }

        public class Param
        {
            public string P1 { get; set; }
            public string P2 { get; set; }
            public string P3 { get; set; }
            public string P4 { get; set; }
            public string P5 { get; set; }
            public string P6 { get; set; }
            public string P7 { get; set; }
            public string P8 { get; set; }
            public string P9 { get; set; }
            public string P10 { get; set; }
            public string P11 { get; set; }
            public string P12 { get; set; }
        }
        public class EventDetailsClub
        {
            public string club { get; set; }
            public string eventName { get; set; }
            public string feeReq { get; set; }
            public string rstart { get; set; }
            public string rend { get; set; }
            public string estart { get; set; }
            public string eend { get; set; }
            public string entryFee { get; set; }
            public string desc { get; set; }
            public List<EventMember> Member { get; set; }

        }

        public class EventMember
        {
            public string Code { get; set; }
            public string RNo { get; set; }
            public string Name { get; set; }
            public string Sem { get; set; }
            public string Course { get; set; }
            public string Role { get; set; }
            public string MyProperty { get; set; }
        }
        public ActionResult ManageClub()
        {
            //Session["QSvalue"] = "GLA321547";
            //employeValidation(Session["QSvalue"].ToString());
            //return View();
            try
            {
                if (Request?.QueryString != null && !string.IsNullOrWhiteSpace(Request?.QueryString?["UCode"]?.ToString()))
                {
                    string qrValue = Decrypt(Request.QueryString["UCode"].ToString());
                    Session["QSvalue"] = qrValue;
                    employeValidation(Session["QSvalue"].ToString());
                }
                else
                {
                    if (Session["QSvalue"] == null)
                    {
                        return Redirect("/Main/Index");
                    }
                }
            }
            catch (Exception ex)
            {
                return Redirect("/Main/Index");
            }
            return View();
        }

        public ActionResult CreateClub()
        {
            if (Session["QSvalue"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        public ActionResult AddStudentInClub()
        {
            if (Session["QSvalue"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        public ActionResult ContactClub()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public void employeValidation(string empcode)
        {            
            string query = "select id,type,hostel,htype,name from hostel_attendaance.employee where id = '" + empcode + "'";
            DataTable dt = MyConnections.Select(query, "HostelR");
            if (dt.Rows.Count > 0)
            {
                Session["Euserid"] = dt.Rows[0][0].ToString();
                Session["Etype"] = dt.Rows[0][1].ToString();
                Session["Ehostel"] = dt.Rows[0][2].ToString();
                Session["Ehtype"] = dt.Rows[0][3].ToString();
                Session["Ename"] = dt.Rows[0][4].ToString();
            }
        }
        public string Decrypt(string cipherText)
        {
            string EncryptionKey = "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY" + DateTime.Now.Hour.ToString().PadLeft(2, '0');            
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        [HttpPost]
        public JsonResult LoadHome()
        {
            //Session["Student_ID"] = "191500367";
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            string ttt = Session["QSvalue"].ToString();
            List<object> club = new List<object>();
            List<object> upcomimg = new List<object>();
            List<object> held = new List<object>();
            DataTable dtTclub = MyConnections.Select("SELECT ClubName,Id,Logo,DATE_FORMAT(SubOn,'%b %Y') 'On' FROM club_master WHERE `Status`='Active' ORDER BY ClubName", "Student");
            foreach (DataRow item in dtTclub.Rows)  
            {
                club.Add(new
                {
                    Cid = item["Id"],
                    club = item["ClubName"],
                    Poster = item["Logo"],
                    On = item["On"],
                });
            }
            DataTable dtTactive = MyConnections.Select("SELECT EventName,Poster,DATE_FORMAT(ResStart,'%d %b, %Y') 'start',DATE_FORMAT(ResEnd,'%d %b, %Y') 'end',EntryFeeGlau,CAST(IF(EventStart=EventEnd,DATE_FORMAT(EventStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(EventStart,'%d %b'),'-',DATE_FORMAT(EventEnd,'%d %b,%Y'))) AS CHAR) 'event',CAST(IF(ResStart=ResEnd,DATE_FORMAT(ResStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(ResStart,'%d %b'),'-',DATE_FORMAT(ResEnd,'%d %b,%Y'))) AS CHAR) 'reg' FROM club_event WHERE DATE(EventEnd)>DATE(NOW())", "Student");
            foreach (DataRow item in dtTactive.Rows)
            {
                upcomimg.Add(new
                {
                    club = item["EventName"],
                    Poster = item["Poster"],
                    start = item["start"],
                    end = item["end"],
                    eventDT = item["event"],
                    regDT = item["reg"],
                    fee = item["EntryFeeGlau"]
                });
            }
            DataTable dtTheld = MyConnections.Select("SELECT EventName,Poster,DATE_FORMAT(EventStart,'%d %b, %Y') 'start',DATE_FORMAT(EventEnd,'%d %b, %Y') 'end',EntryFeeGlau,CAST(IF(EventStart=EventEnd,DATE_FORMAT(EventStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(EventStart,'%d %b'),'-',DATE_FORMAT(EventEnd,'%d %b,%Y'))) AS CHAR) 'event',CAST(IF(ResStart=ResEnd,DATE_FORMAT(ResStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(ResStart,'%d %b'),'-',DATE_FORMAT(ResEnd,'%d %b,%Y'))) AS CHAR) 'reg' FROM club_event WHERE DATE(EventEnd)<=DATE(NOW())", "Student");
            foreach (DataRow item in dtTheld.Rows)
            {
                held.Add(new
                {
                    club = item["EventName"],
                    Poster = item["Poster"],
                    start = item["start"],
                    end = item["end"],
                    eventDT = item["event"],
                    regDT = item["reg"],
                    fee = item["EntryFeeGlau"]
                });
            }
            string que = "SELECT SUM(IF(CurMonth=1,1,0)) 'Jan',SUM(IF(CurMonth=2,1,0)) 'Feb',SUM(IF(CurMonth=3,1,0)) 'March',SUM(IF(CurMonth=4,1,0)) 'April',SUM(IF(CurMonth=5,1,0)) 'May',SUM(IF(CurMonth=6,1,0)) 'June',SUM(IF(CurMonth=7,1,0)) 'July',SUM(IF(CurMonth=8,1,0)) 'Aug',SUM(IF(CurMonth=9,1,0)) 'Sep',SUM(IF(CurMonth=10,1,0)) 'Octo',SUM(IF(CurMonth=11,1,0)) 'Nov',SUM(IF(CurMonth=12,1,0)) 'Dec' FROM club_event WHERE EventStatus='Active' AND CurYear='" + DateTime.Now.Year + "' GROUP BY CurYear";
            DataTable dtGraph = MyConnections.Select(que, "Student");
            int[] gr = new int[12];
            if (dtGraph.Rows.Count > 0)
            {

                gr[0] = Convert.ToInt16(dtGraph.Rows[0][0]);
                gr[1] = Convert.ToInt16(dtGraph.Rows[0][1]);
                gr[2] = Convert.ToInt16(dtGraph.Rows[0][2]);
                gr[3] = Convert.ToInt16(dtGraph.Rows[0][3]);
                gr[4] = Convert.ToInt16(dtGraph.Rows[0][4]);
                gr[5] = Convert.ToInt16(dtGraph.Rows[0][5]);
                gr[6] = Convert.ToInt16(dtGraph.Rows[0][6]);
                gr[7] = Convert.ToInt16(dtGraph.Rows[0][7]);
                gr[8] = Convert.ToInt16(dtGraph.Rows[0][8]);
                gr[9] = Convert.ToInt16(dtGraph.Rows[0][9]);
                gr[10] = Convert.ToInt16(dtGraph.Rows[0][10]);
                gr[11] = Convert.ToInt16(dtGraph.Rows[0][11]);

            }
            return Json(new { club, upcomimg, held, msg, gr }, JsonRequestBehavior.DenyGet);
            //DataTable dtClender = MyConnections.Select("SELECT EventName,DATE_FORMAT(EventStart,'%Y-%m-%d') 'start',DATE_FORMAT(EventEnd,'%Y-%m-%d') 'end' FROM club_event WHERE EventStatus='Active'", "Attendance");
        }
        [HttpPost]
        public JsonResult ValidateStudent(Param p)
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            List<object> list = new List<object>();
            DataTable dt = MyConnections.Select("SELECT RNo,Course,MySem,`Name`,Gender,PaidAmount,MobS,MEmail FROM registrations  WHERE RNo='" + p.P1 + "'", "Attendance");
            if (dt.Rows.Count > 0)
            {
                string url = "";
                string query = "SELECT Tag,Site from siteurls where Type='Tags' order by Tag";
                DataTable dt31 = MyConnections.Select(query, "Attendance");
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
        public JsonResult AddClub(Param P)
        {
            string msg = "", courseCode = "NULL", Tag = ""; ;
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            if (P.P12 != "" && P.P12 != null)
            {
                courseCode = P.P12.Split('#')[0];
                Tag = P.P12.Split('#')[1];
            }
            DataTable dtAll = MyConnections.Select("SELECT * FROM club_master WHERE `Status`='Active' AND ClubName='" + P.P1.Replace("'", "").Replace("#", "").Replace("\\", "") + "'", "Student");
            if (dtAll.Rows.Count == 0)
            {
                MyConnections.DeleteInsertUpdate("INSERT INTO club_master(ClubName,Description,AdminCode,AdminName,AdminCourse,`Status`,SubOn,SubFrom,SubBy,SuperAdminCode,SuperAdminName,SuperAdminDesg,SuperAdminDept,Category,Rule,OpenTime,CloseTime,FeeRules,CourseCode,Tag) values('" + P.P1.Replace("'", "").Replace("#", "") + "','" + P.P5.Replace("'", "").Replace("#", "") + "','" + P.P2 + "','" + P.P3 + "','" + P.P4 + "','Active',NOW(),'" + Request.UserHostAddress + "','" + Session["QSvalue"] + "','" + P.P6.Split('#')[0] + "','" + P.P6.Split('#')[1] + "','" + P.P6.Split('#')[2] + "','" + P.P6.Split('#')[3] + "','" + P.P7 + "','" + P.P8.Replace("'", "").Replace("#", "") + "','" + Convert.ToDateTime(P.P9).ToString("hh:mm tt") + "','" + Convert.ToDateTime(P.P10).ToString("hh:mm tt") + "','" + P.P11.Replace("'", "").Replace("#", "") + "'," + courseCode + ",'" + Tag + "')", "Student");

                DataTable dtM = MyConnections.Select("SELECT contactno FROM salary_management.`emp_master` WHERE employee_code='" + P.P6.Split('#')[0] + "'","Attendance");
                string contactno = "";
                if(dtM.Rows.Count > 0)
                {
                    contactno = dtM.Rows[0][0].ToString();
                }
                MyConnections.DeleteInsertUpdate("INSERT into boyshostelattendance.clubdetails (Clubname,Authority,AuthorityName,MobileNo,StartTime,ClosedTime,ValidFrom,ValidTo) values ('" + P.P1.Replace("'", "").Replace("#", "") + "','" + P.P6.Split('#')[0] + "','" + P.P6.Split('#')[1] + "','"+ contactno + "','" + Convert.ToDateTime(P.P9).ToString("hh:mm tt") + "','" + Convert.ToDateTime(P.P10).ToString("hh:mm tt") + "',NOW(),DATE_ADD(NOW(),INTERVAL 30 YEAR))", "HostelR");
                DataTable dt = MyConnections.Select("SELECT MAX(Id) FROM club_master", "Student");
                return Json(new { msg = msg, Id = dt.Rows[0][0].ToString(), alt = "" }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                return Json(new { msg = msg, Id = "", alt = "Sorry " + dtAll.Rows[0]["ClubName"] + " Already Created" }, JsonRequestBehavior.DenyGet);
            }

        }
        [HttpPost]
        public JsonResult AddStudentInClb(AddSt user)
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            string query1 = "SELECT * FROM club_master_student WHERE  ClbName='" + user.ClbName.Split('#')[1].ToString() + "' and SrollNo='" + user.SrollNo + "'";
            DataTable dtAll = MyConnections.Select(query1, "Student");
            if (dtAll.Rows.Count == 0)
            {
                string query = "INSERT INTO club_master_student(Sname,SrollNo,ClubId,ClbName,Scourse,Sbranch,Sremark,SFileName,ApprovedBy,ApprovedOn,ApprovedFrom) values('" + user.StName + "','" + user.SrollNo + "','" + user.Clbid.Split('#')[0].ToString() + "','" + user.ClbName.Split('#')[1].ToString() + "','" + user.Course + "','" + user.Branch + "','" + user.Rem + "','" + user.AttachmentFile + "','" + Session["QSvalue"] + "',NOW(),'" + Request.UserHostAddress + "')";
                MyConnections.DeleteInsertUpdate(query, "Student");
                return Json(new { msg = msg, alt = "" }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                return Json(new { msg = msg, Id = "", alt = "Sorry " + dtAll.Rows[0]["Sname"] + " Already Added In This Club" }, JsonRequestBehavior.DenyGet);
            }

        }
        [HttpPost]
        public JsonResult fetchStudentDetails(string rollNumber)
        {
            string msg = "",Status="Error";
            if (Session["QSvalue"] == null)
            {
                msg = "Session-out, Pleae Try login again";                
                return Json(new { msg = msg,Status=Status }, JsonRequestBehavior.DenyGet);
            }
            List<object> list = new List<object>();
            DataTable dt = MyConnections.Select("SELECT RNo,Course,MySem,`Name`,Gender,PaidAmount,MobS,MEmail FROM registrations  WHERE RNo='" + rollNumber + "'", "Attendance");
            if(dt.Rows.Count > 0)
            {
                DataTable dtB = MyConnections.Select("SELECT Branch from gla_student_management.course WHERE Tag='" + dt.Rows[0][1].ToString() + "'", "Attendance");
                foreach (DataRow item in dt.Rows)
                {
                    list.Add(new 
                    {
                        name = item["Name"].ToString(),
                        course = item["Course"].ToString(),
                        branch = dtB.Rows[0][0].ToString()
                    });
                }
                Status = "Success";
            }
            return Json(new { msg = msg,list=list,Status=Status }, JsonRequestBehavior.DenyGet);

        }
        [HttpPost]
        public JsonResult GetClubDetails()
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            List<object> list = new List<object>();
            DataTable dt = MyConnections.Select("SELECT SuperAdminName,SuperAdminDept,Id,ClubName,Description,AdminName,AdminCourse,`Status`,Logo,DATE_FORMAT(SubOn,'%d %b,%Y') 'On',OpenTime,CloseTime,Rule,FeeRules,Tag,Category FROM club_master order By ClubName", "Student");
            foreach (DataRow item in dt.Rows)
            {
                string TEvents = "0";
                string Events = "";

                List<object> listEvent = new List<object>();
                DataTable dtEvent = MyConnections.Select("SELECT Venue,TransactionID,MasterId,ClubName,EventName,Description,DATE_FORMAT(ResStart,'%d %b,%Y') 'ResStart',DATE_FORMAT(ResEnd,'%d %b,%Y') 'ResEnd',DATE_FORMAT(EventStart,'%d %b,%Y') 'EventStart',DATE_FORMAT(EventEnd,'%d %b,%Y') 'EventEnd',TotalTeam,MemberInTeam,FoodFacility,StayFacility,CurYear,CurMonth,EntryFeeApply,EntryFeeOther,EntryFeeGlau,EventStatus,DATE_FORMAT(UploadedOn,'%d %b,%Y') 'On',Poster,CAST(IF(EventStart=EventEnd,DATE_FORMAT(EventStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(EventStart,'%d %b'),'-',DATE_FORMAT(EventEnd,'%d %b,%Y'))) AS CHAR) 'event',CAST(IF(ResStart=ResEnd,DATE_FORMAT(ResStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(ResStart,'%d %b'),'-',DATE_FORMAT(ResEnd,'%d %b,%Y'))) AS CHAR) 'reg',ParticipantsType FROM event_calendar WHERE EventStatus='Active' AND DATE(EventEnd)>=DATE(NOW()) and MasterId=" + item["Id"] + " ORDER BY EventStart DESC", "Attendance");
                foreach (DataRow itemEvent in dtEvent.Rows)
                {
                    List<object> listMem = new List<object>();
                    DataTable dtmem = MyConnections.Select("SELECT Role,`Name`,Course FROM club_event_member WHERE EventId=" + itemEvent["TransactionID"] + "", "Student");
                    foreach (DataRow mem in dtmem.Rows)
                    {
                        listMem.Add(new
                        {
                            Role = mem["Role"],
                            Name = mem["Name"],
                            Course = mem["Course"]
                        });
                    }
                    listEvent.Add(new
                    {
                        Member = listMem,
                        EventDt = itemEvent["event"],
                        RegtDt = itemEvent["reg"],
                        Id = itemEvent["TransactionID"],
                        MasterId = itemEvent["MasterId"],
                        ClubName = itemEvent["ClubName"],
                        EventName = itemEvent["EventName"],
                        Description = itemEvent["Description"],
                        TotalTeam = itemEvent["TotalTeam"],
                        PlayerInTeam = itemEvent["MemberInTeam"],
                        FoodFacility = itemEvent["FoodFacility"],
                        StayFacility = itemEvent["StayFacility"],
                        CurYear = itemEvent["CurYear"],
                        CurMonth = itemEvent["CurMonth"],
                        EntryFeeApply = itemEvent["EntryFeeApply"],
                        EntryFeeOther = itemEvent["EntryFeeOther"],
                        EntryFeeGlau = itemEvent["EntryFeeGlau"],
                        EventStatus = itemEvent["EventStatus"],
                        On = itemEvent["On"],
                        Poster = itemEvent["Poster"],
                        pType = itemEvent["ParticipantsType"],
                        Venue = itemEvent["Venue"],
                    });
                }


                list.Add(new
                {
                    eList = listEvent,
                    Id = item["Id"],
                    ClubName = item["ClubName"],
                    Description = item["Description"],
                    Rule = item["Rule"],
                    FeeRules = item["FeeRules"],
                    Tag = item["Tag"],
                    AdminName = Export.ToTitle(item["AdminName"].ToString()),
                    AdminCourse = item["AdminCourse"],
                    Status = item["Status"],
                    Logo = item["Logo"],
                    On = item["On"],
                    OpenTime = item["OpenTime"],
                    CloseTime = item["CloseTime"],
                    TEvents = TEvents,
                    Events = Events,
                    SuperAdminName = Export.ToTitle(item["SuperAdminName"].ToString()),
                    SuperAdminDept = item["SuperAdminDept"],
                    Category = item["Category"].ToString()
                });
            }
            List<string> role = new List<string>();
            dt = MyConnections.Select("SELECT Text FROM othervalues WHERE Type='Club Role'", "Attendance");
            foreach (DataRow item in dt.Rows)
            {
                role.Add(item["Text"].ToString());
            }
            List<string> ctype = new List<string>();
            dt = MyConnections.Select("SELECT Text FROM othervalues WHERE Type='Club Type'", "Attendance");
            foreach (DataRow item in dt.Rows)
            {
                ctype.Add(item["Text"].ToString());
            }
            return Json(new { msg, list, role, ctype }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetEmployee()
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            List<object> list = new List<object>();
            DataTable dt = MyConnections.Select("SELECT CAST(CONCAT(employee_code,'#',first_name,'#',deisgnation,'#',santioneddeptt) AS CHAR) 'Value',CAST(CONCAT(first_name,' @ ',deisgnation,' @ ',santioneddeptt) AS CHAR) 'Text' FROM salary_management.emp_master WHERE `status`='ACTIVE' ORDER BY first_name", "Attendance");
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    Value = item["Value"],
                    Text = item["Text"],
                });
            }
            return Json(new { msg, list }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult GetCourse()
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            DataTable dt = MyConnections.Select("SELECT distinct `Code`,Tag FROM course GROUP BY `Code` ORDER BY Tag", "Attendance");
            List<object> list = new List<object>();
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    Value = item["Code"],
                    Text = item["Tag"]
                });
            }

            return Json(list, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ContentResult AddClubMember(Param P)
        {
            string msg = "";
            if (string.IsNullOrEmpty(Session["QSvalue"].ToString()))
            {
                msg = "Session Out. Please Re-Login.";
                return Content(msg);
            
            }
            string code = "", name = "", course = "", Entry = "No", Mobs = "", MEmail ="";
            if (P.P1 == "Staff") { 
                DataTable dtCon = MyConnections.Select("SELECT contactno,emailid from salary_management.emp_master WHERE employee_code='"+ P.P2.Split('#')[0] + "' and `status`='ACTIVE'", "Attendance");
                if (dtCon.Rows.Count > 0)
                {
                    Mobs = dtCon.Rows[0]["contactno"].ToString();
                    MEmail = dtCon.Rows[0]["emailid"].ToString();
                }
            }
            if (P.P1 == "Staff")
            {                
                code = P.P2.Split('#')[0];
                name = P.P2.Split('#')[1];
                course = P.P2.Split('#')[3];
                Entry = "Yes";
            }
            if (P.P1 == "Student")
            {
                DataTable dt = MyConnections.Select("SELECT RNo,Course,MySem,`Name`,Gender,PaidAmount,MobS,MEmail FROM registrations  WHERE RNo='" + P.P3 + "'", "Attendance");
                if (dt.Rows.Count > 0)
                {
                    Entry = "Yes";
                    code = dt.Rows[0]["RNo"].ToString();
                    name = dt.Rows[0]["Name"].ToString();
                    course = dt.Rows[0]["Course"].ToString();
                    if (dt.Rows[0]["Gender"].ToString() != "FEMALE")
                    {
                        Mobs = dt.Rows[0]["MobS"].ToString();
                        MEmail = dt.Rows[0]["MEmail"].ToString();
                    }
                    
                }
                else
                {
                    msg = "Sorry !! Invalid University Roll Number";
                }
            }
            if (Entry == "Yes")
            {
                string query = "INSERT INTO club_member(MasterId,ClubName,Role,`Code`,`Name`,Course,MemberType,SubBy,SubOn,SubFrom,RoleDescription,MobS,MEmail) VALUES('" + P.P5 + "','" + P.P6 + "','" + P.P4 + "','" + code + "','" + name + "','" + course + "','" + P.P1 + "','" + Session["QSvalue"] + "',now(),'" + Request.UserHostAddress + "','" + P.P7.Replace("'", "`").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','"+ Mobs + "','" + MEmail + "')";
                MyConnections.DeleteInsertUpdate(query, "Student");
            }

            return Content(msg);
        }
        [HttpPost]
        public JsonResult GetClubMember(Param P)
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            string queryTag = "SELECT Tag,Site from siteurls where Type='Tags' order by Tag";
            DataTable dt31 = MyConnections.Select(queryTag, "Student");
            Session["Base"] = dt31;

            DataRow[] DRS1 = dt31.Select("Tag='BaseUrlExamPhoto'");
            if (DRS1.Length > 0)
            {
                //Session["Student_Photo"] = DRS1[0]["Site"] + "/" + Session["Student_ID"] + ".jpg";
            }
            List<object> list = new List<object>();
            string email = "", mob = "";
            if (P.P2 == "Member")
            {
                DataTable dt = MyConnections.Select("SELECT Id,Role,`Code`,`Name`,Course,MemberType,RoleDescription FROM club_member  WHERE MasterId='" + P.P1 + "' and `Status`='Active' and Type='Member'", "Student");
                DataTable dtU = (DataTable)Session["Base"];

                foreach (DataRow item in dt.Rows)
                {
                    string df = item["Code"].ToString();
                    email = ""; mob = "";
                    if (item["Code"].ToString().Contains("GLA"))
                    {
                        DataTable dtCon = ExecuteMe.Select("SELECT contactno,emailid from salary_management.emp_master WHERE employee_code='" + item["Code"].ToString() + "' and `status`='ACTIVE'", "Attendance");
                        if (dtCon.Rows.Count > 0)
                        {
                            email = dtCon.Rows[0]["emailid"].ToString();
                            mob = dtCon.Rows[0]["contactno"].ToString();
                        }
                    }
                    else
                    {
                        DataTable dtCon = ExecuteMe.Select("SELECT MobS,MEmail from gla_student_management.registrations where RNo='" + item["Code"].ToString() + "' and Gender !='FEMALE'", "Attendance");
                        if (dtCon.Rows.Count > 0)
                        {
                            email = dtCon.Rows[0]["MEmail"].ToString();
                            mob = dtCon.Rows[0]["MobS"].ToString();
                        }
                    }
                    string url = "";
                    if (item["MemberType"].ToString() == "Student")
                    {
                        DataRow[] DRS = dtU.Select("Tag='BaseUrlExamPhoto'");
                        if (DRS.Length > 0)
                        {
                            url = DRS[0]["Site"] + "/" + item["Code"] + ".jpg";
                        }
                    }
                    else
                    {
                        url = "https://glauniversity.in:8088/assets/profiles/" + item["Code"] + ".jpg";
                    }
                    list.Add(new
                    {
                        Url = url,
                        Id = item["Id"],
                        Role = item["Role"],
                        Code = item["Code"],
                        Name = item["Name"],
                        Course = item["Course"],
                        MemberType = item["MemberType"],
                        RoleDesc = item["RoleDescription"],
                        MEmail = email,
                        MobS = mob
                    });
                }
            }
            if (P.P2 == "Slider")
            {
                DataTable dt = MyConnections.Select("select Name,RoleDescription,Id from club_member where MasterId='" + P.P1 + "' and Type='Slider' and `Status`='Active'", "Student");
                foreach (DataRow item in dt.Rows)
                {
                    list.Add(new
                    {
                        Url = item["Name"],
                        Desc = item["RoleDescription"],
                        Id = item["Id"]
                    });
                }
            }
            return Json(new { msg, list }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ContentResult DelMember(Param P)
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Content(msg);
            }
            MyConnections.DeleteInsertUpdate("update club_member set `Status`='De-Active',DelOn=now(),DelBy='" + Session["QSvalue"] + "',DelFrom='" + Request.UserHostAddress + "',DelReason='" + P.P2.Replace("'", "") + "' where Id=" + P.P1 + "", "Student");
            msg = "Member Removed Successfully";
            return Content(msg);
        }
        [HttpPost]
        public ContentResult AddSlider(Param P)
        {
            string msg = "";
            if (string.IsNullOrEmpty(Session["QSvalue"].ToString()))
            {
                msg = "Session Out. Please Re-Login.";
                return Content(msg);

            }
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
            }
            MyConnections.DeleteInsertUpdate("insert into club_member(RoleDescription,Type,MasterId,SubBy,SubOn,SubFrom) Values('" + P.P1 + "','Slider','" + P.P2 + "','" + Session["QSvalue"] + "',now(),'" + Request.UserHostAddress + "')", "Student");
            DataTable dt = MyConnections.Select("select MAX(Id) from club_member", "Student");

            return Content(dt.Rows[0][0].ToString());
        }

        public ActionResult CreateEvent()
        {
            if (Session["QSvalue"] == null)
            {
                return Redirect("/Home/Login");
            }
            else
            {
                return View();
            }
        }
        [HttpPost]
        public JsonResult AddEvent(EventDetailsClub pp)
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            DataTable dtAll = MyConnections.Select("SELECT * FROM club_event WHERE EventStatus='Active' AND MasterId='" + pp.club.Split('#')[0] + "' and EventStart='" + Convert.ToDateTime(pp.estart).ToString("yyyy-MM-dd") + "' ", "Student");
            if (dtAll.Rows.Count == 0)
            {
                string fee = "0";
                if (pp.feeReq == "Yes") { fee = pp.entryFee; }
                MyConnections.DeleteInsertUpdate("INSERT INTO club_event(MasterId,ClubName,EventName,Description,ResStart,ResEnd,EventStart,EventEnd,CurYear,CurMonth,EntryFeeApply,EntryFeeGlau,SubOn,SubBy,SubFrom) VALUES(" + pp.club.Split('#')[0] + ",'" + pp.club.Split('#')[1] + "','" + pp.eventName.Replace("'", "") + "','" + pp.desc.Replace("'", "") + "','" + Convert.ToDateTime(pp.rstart).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(pp.rend).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(pp.estart).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(pp.eend).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(pp.estart).ToString("yyyy") + "','" + Convert.ToDateTime(pp.estart).ToString("MM") + "','" + pp.feeReq + "','" + fee + "',now(),'" + Session["QSvalue"] + "','" + Request.UserHostAddress + "')", "Attendance");
                DataTable dt = MyConnections.Select("SELECT MAX(Id) FROM club_event", "Student");
                string query = "", sub = "";
                for (int i = 0; i < pp.Member.Count; i++)
                {
                    sub += "(" + pp.club.Split('#')[0] + ",'" + pp.club.Split('#')[1] + "'," + dt.Rows[0][0].ToString() + ",'" + pp.eventName + "','" + pp.Member[i].Role + "','" + pp.Member[i].Code + "','" + pp.Member[i].Name + "','" + pp.Member[i].Course + "','Student','" + Session["QSvalue"] + "',now(),'" + Request.UserHostAddress + "'),";
                }
                query = "INSERT into event_member(MasterId,ClubName,EventId,EventName,Role,`Code`,`Name`,Course,MemberType,SubBy,SubOn,SubFrom) VALUES " + sub.Substring(0, sub.Length - 1) + "";
                MyConnections.DeleteInsertUpdate(query, "Attendance");
                return Json(new { msg = msg, Id = dt.Rows[0][0].ToString(), alt = "" }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                return Json(new { msg = msg, Id = "", alt = "Sorry " + pp.eventName + " Already Created" }, JsonRequestBehavior.DenyGet);
            }

        }
        [HttpPost]
        public JsonResult GetEventDetails()
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            List<object> list = new List<object>();
            DataTable dt = MyConnections.Select("SELECT Id,MasterId,ClubName,EventName,Description,DATE_FORMAT(ResStart,'%d %b,%Y') 'ResStart',DATE_FORMAT(ResEnd,'%d %b,%Y') 'ResEnd',DATE_FORMAT(EventStart,'%d %b,%Y') 'EventStart',DATE_FORMAT(EventEnd,'%d %b,%Y') 'EventEnd',TotalTeam,PlayerInTeam,FoodFacility,StayFacility,CurYear,CurMonth,EntryFeeApply,EntryFeeOther,EntryFeeGlau,EventStatus,DATE_FORMAT(SubOn,'%d %b,%Y') 'On',Poster FROM club_event WHERE EventStatus='Active' AND DATE(EventEnd)>=DATE(NOW()) ORDER BY EventStart DESC", "Student");
            foreach (DataRow item in dt.Rows)
            {
                DataTable dtmem = MyConnections.Select("SELECT IFNULL(GROUP_CONCAT(CAST(CONCAT(`Name`,'(',Course,')') AS CHAR)),'') 'Mem',COUNT(*) FROM event_member WHERE EventId=" + item["Id"] + "", "Attendance");
                list.Add(new
                {
                    MemCount = dtmem.Rows[0][1].ToString(),
                    Mem = Export.ToTitle(dtmem.Rows[0][0].ToString()),
                    Id = item["Id"],
                    MasterId = item["MasterId"],
                    ClubName = item["ClubName"],
                    EventName = item["EventName"],
                    Description = item["Description"],
                    ResStart = item["ResStart"],
                    ResEnd = item["ResEnd"],
                    EventStart = item["EventStart"],
                    EventEnd = item["EventEnd"],
                    TotalTeam = item["TotalTeam"],
                    PlayerInTeam = item["PlayerInTeam"],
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
                });
            }
            List<object> club = new List<object>();
            dt = MyConnections.Select("SELECT ClubName 'Text',CAST(CONCAT(Id,'#',ClubName) AS CHAR) 'Value' FROM club_master WHERE `Status`='Active' ORDER BY ClubName", "Student");
            foreach (DataRow item in dt.Rows)
            {
                club.Add(new
                {
                    Value = item["Value"].ToString(),
                    Text = item["Text"].ToString(),
                });
            }
            List<string> role = new List<string>();
            dt = MyConnections.Select("SELECT Text FROM othervalues WHERE Type='Event Role'", "Attendance");
            foreach (DataRow item in dt.Rows)
            {
                role.Add(item["Text"].ToString());
            }
            return Json(new { msg, list, club, role }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetEventExpiredDetails()
        {
            string msg = "";
            if (Session["Qsvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
            }
            List<object> list = new List<object>();
            DataTable dt = MyConnections.Select("SELECT Id,MasterId,ClubName,EventName,Description,DATE_FORMAT(ResStart,'%d %b,%Y') 'ResStart',DATE_FORMAT(ResEnd,'%d %b,%Y') 'ResEnd',DATE_FORMAT(EventStart,'%d %b,%Y') 'EventStart',DATE_FORMAT(EventEnd,'%d %b,%Y') 'EventEnd',TotalTeam,PlayerInTeam,FoodFacility,StayFacility,CurYear,CurMonth,EntryFeeApply,EntryFeeOther,EntryFeeGlau,EventStatus,DATE_FORMAT(SubOn,'%d %b,%Y') 'On',Poster FROM club_event WHERE EventStatus='Active' AND DATE(EventEnd)<DATE(NOW()) ORDER BY EventStart DESC", "Student");
            foreach (DataRow item in dt.Rows)
            {
                DataTable dtmem = MyConnections.Select("SELECT IFNULL(GROUP_CONCAT(CAST(CONCAT(`Name`,'(',Course,')') AS CHAR)),'') 'Mem',COUNT(*) FROM event_member WHERE EventId=" + item["Id"] + "", "Attendance");
                list.Add(new
                {
                    MemCount = dtmem.Rows[0][1].ToString(),
                    Mem = Export.ToTitle(dtmem.Rows[0][0].ToString()),
                    Id = item["Id"],
                    MasterId = item["MasterId"],
                    ClubName = item["ClubName"],
                    EventName = item["EventName"],
                    Description = item["Description"],
                    ResStart = item["ResStart"],
                    ResEnd = item["ResEnd"],
                    EventStart = item["EventStart"],
                    EventEnd = item["EventEnd"],
                    TotalTeam = item["TotalTeam"],
                    PlayerInTeam = item["PlayerInTeam"],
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
                });
            }

            return Json(new { msg, list }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult loginfunction(Authenticate dd)
        {
            if (!(TempData.Peek("Load") != null && Export.EncryptOrDecrypt("HomeLoad") == TempData.Peek("Load").ToString()))
            {
                return Content("Sorry! Invalid Service Access");
            }
            string mytype = "Regular Student"; //dd.UserType;
            string userid = dd.Username.Trim();
            string password = dd.Password;
            string myop = dd.LoginType;


            userid = userid.ToUpper().Trim();

            if (Export.IsAlphaNumeric(userid) == false)
            {
                return Content("Sorry! You Have Entered Invalid User Id.");
            }


            DataTable dtPrep = MyConnections.Select("SELECT * FROM `prepfeedbacktypes`", "Attendance");
            if (myop == "Login")
            {
                if (mytype == "Regular Student")
                {
                    DataTable dr3 = MyConnections.Select("select studnetcorner from barriers", "Attendance");
                    if (dr3.Rows.Count > 0)
                    {
                        if (dr3.Rows[0][0].ToString() == "Activated")
                        {
                            string query = "select * from student_login where User_ID = '" + userid.ToUpper() + "'";
                            DataTable dt1 = MyConnections.Select(query, "Attendance");


                            if (dt1.Rows.Count > 0)
                            {
                                if (dt1.Rows[0]["WebActive"].ToString() != "1")
                                {
                                    return Content("Sorry! Your Student Corner Web Login Has Been Disabled.");
                                }


                                query = "select * from main_dir";
                                DataTable maint = MyConnections.Select(query, "Attendance");

                                string mp = "";
                                if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();

                                if (dt1.Rows[0]["ParentPassword"].ToString() == password || dt1.Rows[0][1].ToString() == password || mp == Export.EncryptOrDecrypt(password))
                                {
                                    string logtype = "Student";
                                    if (dt1.Rows[0]["ParentPassword"].ToString() == password)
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
                                        DataTable dt2 = MyConnections.Select(query, "Exam");
                                        try
                                        {
                                            if (dt2.Rows.Count > 0)
                                            {
                                                query = "select Student_FName,Tag,B.Semester,B.Status,Session,C.Code,C.MinQual,MinPer,MinPCM,Relaxation,MinAge,C.Branch,A.Gender,Lib_Code from student_master A,student_semester B,course C where A.Student_ID=B.Student_ID And C.Code=B.Course_Code And A.Student_ID = '" + dt2.Rows[0][0].ToString() + "'";
                                                DataTable dt3 = MyConnections.Select(query, "Attendance");

                                                /*if (dt3.Tables[0].Rows[0]["Semester"].ToString() == "PO")
                                                {
                                                    return "Sorry! This Utility Can Not Be Used By Pass-Out Students..";
                                                }*/
                                                if (dt3.Rows[0]["Status"].ToString() == "LT")
                                                {
                                                    return Content("Sorry! This Utility Can Not Be Used By Left Students..");
                                                }
                                                if (dt3.Rows[0]["Status"].ToString() == "I")
                                                {
                                                    return Content("Sorry! This Utility Can Not Be Used By In-Active Students..");

                                                }

                                                query = "select * from homeurl";
                                                DataTable maint1 = MyConnections.Select(query, "Attendance");

                                                Session["Home"] = maint1.Rows[0][0].ToString();

                                                Session["User_Name"] = Export.ToTitle(dt3.Rows[0][0].ToString());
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
                                                int dt33 = MyConnections.DeleteInsertUpdate("insert into login_logs values ('" + Session["Student_RNO"].ToString() + "','" + logtype + "',now(),'" + Request.UserHostAddress + "')", "Attendance");
                                                {
                                                    query = "SELECT Tag,Site from siteurls where Type='Tags' order by Tag";
                                                    DataTable dt31 = MyConnections.Select(query, "Attendance");
                                                    Session["Base"] = dt31;

                                                    DataRow[] DRS = dt31.Select("Tag='BaseUrlExamPhoto'");
                                                    if (DRS.Length > 0)
                                                    {
                                                        Session["Student_Photo"] = DRS[0]["Site"] + "/" + userid.Trim() + ".jpg";
                                                    }
                                                }

                                                return Content("Ok:/Home/Index");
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

            }

            return Content("Invalid Access Selected");
        }

        #region Student Request 
        [HttpPost]
        public JsonResult loadBasicFilter()
        {
            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            string query = "SELECT distinct hostel as hname from hostel_attendaance.employee_login_permission";           
            List<hostal> list = new List<hostal>();
            DataTable dtHostal = ExecuteMe.Select(query, "HostelR");
            if(dtHostal.Rows.Count > 0)
            {
                foreach(DataRow item in dtHostal.Rows)
                {
                    list.Add(new hostal
                    {
                        hname = item["hname"].ToString()
                    });
                }
            }
            string query1 = "SELECT Distinct ClubName from boyshostelattendance.clubdetails";
            List<club> list1 = new List<club>();
            DataTable dtClub = ExecuteMe.Select(query1, "HostelR");
            if (dtClub.Rows.Count > 0)
            {
                foreach (DataRow item in dtClub.Rows)
                {
                    list1.Add(new club
                    {
                        cname = item["ClubName"].ToString()
                    });
                }
            }
            return Json(new { status="success", HostalData = list, ClubData = list1 }, JsonRequestBehavior.DenyGet);
        }
        public JsonResult searchdetails(string hostel, string club,string status)
        {

            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg}, JsonRequestBehavior.DenyGet);
            }
            List<studentData> list = new List<studentData>();
            string query = "SELECT id,Univroll,Name,Course,Branch,Year,Mbnos,Mbnoh,emailid,ClubName,hname,roomno,status from boyshostelattendance.clubmaster where TRUE ";

            if(!string.IsNullOrEmpty(status))
            {
                query = query + " AND status = '" + status + "'";
            }
            if (!string.IsNullOrEmpty(hostel))
            {
                query = query + " and hname='" + hostel + "'";
            }

            if (!string.IsNullOrEmpty(club))
            {
                query = query + " and ClubName='" + club + "'";
            }
            //if(string.IsNullOrEmpty(club) && string.IsNullOrEmpty(hostel))
            //{
            //    query = query;
            //}
            query += " ORDER BY GREATEST(WardenPermittedOn, AuthorityPermittedOn) DESC";
            DataTable dt = ExecuteMe.Select(query, "HostelR");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow item in dt.Rows)
                {
                    list.Add(new studentData
                    {
                        id= item["id"].ToString(),
                        Branch= item["Branch"].ToString(),
                        ClubName= item["ClubName"].ToString(),
                        Course= item["Course"].ToString(),
                        emailid= item["Id"].ToString(),
                        hname= item["hname"].ToString(),
                        Mbnoh= item["Mbnoh"].ToString(),
                        Mbnos= item["Mbnos"].ToString(),
                        Name= item["Name"].ToString(),
                        roomno= item["roomno"].ToString(),
                        status= item["status"].ToString(),
                        Univroll= item["Univroll"].ToString(),
                        Year= item["Year"].ToString(),
                        
                    });
                }
            }
            return Json(new { status = "success", list= list }, JsonRequestBehavior.DenyGet);
        }
        protected void updatedetails(string action, string type, selectedStu selectedRows)
        {

            string query = "", query2 = "";            
            if (!string.IsNullOrEmpty(action)) {
                foreach(var entry in selectedRows.selectedStus)
                {
                    query = "update boyshostelattendance.clubmaster set ";
                    if (type.ToString().Equals("Warden") && action.ToString().Equals("Approved"))
                    {
                        query = query + " Wstatus='Approved',status='Active',WardenPermittedOn=now(),WardenPermission='" + Session["Euserid"].ToString() + "-" + Session["Ename"].ToString() + "-" + HttpContext.Request.UserHostAddress + "' where id='" + entry.Value.id + "';";
                        query2 = query2 + " " + query;
                    }
                    else if (type.ToString().Equals("Warden") && action.ToString().Equals("Cancelled"))
                    {
                        query = query + "status='Cancelled',Wstatus='Cancelled',status='Cancelled',WardenPermittedOn=now(),WardenPermission='" + Session["Euserid"].ToString() + "-" + Session["Ename"].ToString() + "-" + HttpContext.Request.UserHostAddress + "' where id='" + entry.Value.id + "';";
                        query2 = query2 + " " + query;
                    }
                    else if (type.ToString().Equals("Club") && action.ToString().Equals("Approved"))
                    {
                        query = query + " Authstatus='Approved',AuthorityPermittedOn=now(),AuthorityPermission='" + Session["Euserid"].ToString() + "-" + Session["Ename"].ToString() + "-" + HttpContext.Request.UserHostAddress + "' where id='" + entry.Value.id + "';";
                        query2 = query2 + " " + query;
                    }
                    else if (type.ToString().Equals("Club") && action.ToString().Equals("Cancelled"))
                    {
                        query = query + " status='Cancelled',Authstatus='Cancelled',AuthorityPermittedOn=now(),AuthorityPermission='" + Session["Euserid"].ToString() + "-" + Session["Ename"].ToString() + "-" + HttpContext.Request.UserHostAddress + "' where id='" + entry.Value.id + "';";
                        query2 = query2 + " " + query;
                    }
                    else if (type.ToString().Equals("Club") && action.ToString().Equals("Delete"))
                    {
                        query = "NA";
                        ExecuteMe.DeleteInsertUpdate("INSERT INTO boyshostelattendance.`clubmaster_deleted` select * from boyshostelattendance.clubmaster WHERE id='" + entry.Value.id + "'; Delete from boyshostelattendance.clubmaster where id='" + entry.Value.id + "';","HostelR");
                    }
                }

                if (!query.ToString().Equals("NA"))
                {
                    if (query.ToString().Length > 2)
                    {
                        ExecuteMe.DeleteInsertUpdate(query2,"HostelR");
                    }
                }
                
            }
            

        }

       
        public JsonResult UpdateStatusOfRequest(string StatusRequested, selectedStu selectedRows)
        {

            string msg = "";
            if (Session["QSvalue"] == null)
            {
                msg = "Session Out.Please Re-Login";
                return Json(new { status = "error", msg = msg }, JsonRequestBehavior.DenyGet);
            }
            if(StatusRequested == "Approved")
            {
                if (Session["Etype"].ToString().Equals("Admin"))
                {
                    updatedetails("Approved", "Warden", selectedRows);
                    updatedetails("Approved", "Club", selectedRows);
                }
                else
                {
                    DataTable dt = ExecuteMe.Select("select count(*) from hostel_attendaance.employee_login_permission where userid='" + Session["QSvalue"].ToString() + "'", "HostelR");
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) > 0)
                    {
                        updatedetails("Approved", "Warden", selectedRows);
                    }
                    DataTable dt1 = ExecuteMe.Select("select count(*) from  boyshostelattendance.clubdetails where Authority='" + Session["QSvalue"].ToString() + "'", "HostelR");
                    if (Convert.ToInt32(dt1.Rows[0][0].ToString()) > 0)
                    {
                        updatedetails("Approved", "Club", selectedRows);
                    }
                    if (Convert.ToInt32(dt1.Rows[0][0].ToString()) != 0 && Convert.ToInt32(dt.Rows[0][0].ToString()) != 0)
                    {
                        return (Json(new { status = "error", msg = "Sorry ! You have not any club rights, kindly contact to concerned authority." }, JsonRequestBehavior.DenyGet));
                    }
                }
            }
            if(StatusRequested == "Delete")
            {
                if (Session["Etype"].ToString().Equals("Admin"))
                {
                    updatedetails("Delete", "Club", selectedRows);
                }
                else
                {
                    DataTable dt = ExecuteMe.Select("select count(*) from hostel_attendaance.employee_login_permission where userid='" + Session["QSvalue"].ToString() + "'");
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) > 0)
                    {
                        updatedetails("Delete", "Club", selectedRows);
                    }

                    DataTable dt1 = ExecuteMe.Select("select count(*) from boyshostelattendance.clubdetails where Authority='" + Session["QSvalue"].ToString() + "'");
                    if (Convert.ToInt32(dt1.Rows[0][0].ToString()) > 0)
                    {
                        updatedetails("Delete", "Club", selectedRows);
                    }

                    if (Convert.ToInt32(dt1.Rows[0][0].ToString()) == 0 && Convert.ToInt32(dt.Rows[0][0].ToString()) == 0)
                    {
                        return (Json(new { status = "error", msg = "Sorry ! You have not any club rights, kindly contact to concerned authority." }, JsonRequestBehavior.DenyGet));                        
                    }
                }
            }

            if(StatusRequested == "Cancel")
            {

                if (Session["Etype"].ToString().Equals("Admin"))
                {
                    updatedetails("Cancelled", "Warden",selectedRows);
                    updatedetails("Cancelled", "Club", selectedRows);
                }
                else
                {
                    DataTable dt = ExecuteMe.Select("select count(*) from hostel_attendaance.employee_login_permission where userid='" + Session["QSvalue"].ToString() + "'");
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) > 0)
                    {
                        updatedetails("Cancelled", "Warden",selectedRows);
                    }

                    DataTable dt1 = ExecuteMe.Select("select count(*) from clubdetails where Authority='" + Session["QSvalue"].ToString() + "'");
                    if (Convert.ToInt32(dt1.Rows[0][0].ToString()) > 0)
                    {
                        updatedetails("Cancelled", "Club",selectedRows);
                    }

                    if (Convert.ToInt32(dt1.Rows[0][0].ToString()) == 0 && Convert.ToInt32(dt.Rows[0][0].ToString()) == 0)
                    {
                        return (Json(new { status = "error", msg = "Sorry ! You have not any club rights, kindly contact to concerned authority." }, JsonRequestBehavior.DenyGet));                        
                    }
                }
            }
            return Json(new { status = "success",msg="Status Updated Successfully" }, JsonRequestBehavior.DenyGet);
        }
        public class hostal
        {
            public string hname { get; set; }
        }
        public class club
        {
            public string cname { get; set; }
        }
        public class studentData
        {
            public string id { get; set; }
            public string Univroll { get; set; }
            public string Name { get; set; }
            public string Course { get; set; }
            public string Branch { get; set; }
            public string Year { get; set; }
            public string Mbnos { get; set; }
            public string Mbnoh { get; set; }
            public string emailid { get; set; }
            public string ClubName { get; set; }
            public string hname { get; set; }
            public string roomno { get; set; }
            public string status { get; set; }
        }
        public class StuDetails
        {
            public string id { get; set; }
            public string roll { get; set; }
            public string name { get; set; }
        }
        public class selectedStu
        {
            public Dictionary<string, StuDetails> selectedStus { get; set; }
        }
        #endregion



        public ActionResult Logout()
        {
            Session["Student_ID"] = null;
            Session["Student_RNO"] = null;
            Session.Abandon();
            Session.RemoveAll();
            Session.Clear();
            this.Dispose();

            return Redirect("/Home/Index2");
        }
        #endregion

        #region Show Upcoming Event and help event on Club Details Page
        [HttpPost]
        public JsonResult LoadEvents()
        {   
            List<object> Events = new List<object>();
            List<object> held = new List<object>();
            DataTable dtTactive = MyConnections.Select("SELECT * from (SELECT Id,MasterId,ClubName,EventName,Description,DATE_FORMAT(ResStart,'%d.%m.%Y') 'RegFrom',DATE_FORMAT(ResEnd,'%d.%m.%Y') 'RegTill',DATE_FORMAT(EventStart,'%d.%b.%Y') 'EveFromM',DATE_FORMAT(EventStart,'%d.%m.%Y') 'EveFrom',DATE_FORMAT(EventEnd,'%d.%m.%Y') 'EveTill',EntryFeeGlau,EntryFeeOther,IF(ResStart>DATE(now()),'U',IF(ResEnd>=DATE(now()),'O','C')) 'RegStatus',IF(EventStart>DATE(now()),'U',IF(EventEnd>=DATE(now()),'O','C')) 'EveStatus',EventStart,Rule as Rules,REPLACE(Poster,'.jpg','') as 'FileID','.jpg' as 'FileType' from club_event where MasterId='"+ TempData["QId"].ToString() + "' and EventStatus='Active' And EventEnd>=DATE(now())) A ORDER BY A.EventStart", "Student");

            //DataTable dtTactive = MyConnections.Select("SELECT clubName,EventName,Poster,DATE_FORMAT(ResStart,'%d %b, %Y') 'start',DATE_FORMAT(ResEnd,'%d %b, %Y') 'end',EntryFeeGlau,CAST(IF(EventStart=EventEnd,DATE_FORMAT(EventStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(EventStart,'%d %b'),'-',DATE_FORMAT(EventEnd,'%d %b,%Y'))) AS CHAR) 'event',CAST(IF(ResStart=ResEnd,DATE_FORMAT(ResStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(ResStart,'%d %b'),'-',DATE_FORMAT(ResEnd,'%d %b,%Y'))) AS CHAR) 'reg' FROM club_event WHERE DATE(EventEnd)>DATE(NOW())", "Student");
            if (dtTactive.Rows.Count > 0)
            {
                foreach (DataRow DR in dtTactive.Rows)
                {
                    Events.Add(new
                    {
                        Key = Export.EncryptWithoutHour(DR["Id"].ToString() + "#" + DR["MasterId"].ToString() + "#Data"),
                        Id = DR["Id"].ToString(),
                        ClubId = DR["MasterId"].ToString(),
                        ClubName = Export.ToUpper(DR["ClubName"].ToString().Length > 25 ? DR["ClubName"].ToString().Substring(0, 25) + ".." : DR["ClubName"].ToString()),
                        EventName = Export.ToUpper(DR["EventName"].ToString().Length > 25 ? DR["EventName"].ToString().Substring(0, 25) + ".." : DR["EventName"].ToString()),
                        Description = (DR["Description"].ToString().Length > 100 ? DR["Description"].ToString().Substring(0, 100) + ".." : DR["Description"].ToString()),

                        FileID = DR["FileID"].ToString(),
                        FileType = DR["FileType"].ToString(),

                        RegFrom = DR["RegFrom"].ToString(),
                        RegTill = DR["RegTill"].ToString(),

                        EveFrom = DR["EveFrom"].ToString(),
                        EveTill = DR["EveTill"].ToString(),


                        EveStatus = DR["EveStatus"].ToString(),
                        RegStatus = DR["RegStatus"].ToString(),

                        EveFromM = DR["EveFromM"].ToString(),

                        GLAFee = Convert.ToInt32(DR["EntryFeeGlau"].ToString()),
                        OtherFee = Convert.ToInt32(DR["EntryFeeOther"].ToString()),
                        FeeStructure = "GLA Univerity Member : " + Convert.ToInt32(DR["EntryFeeGlau"].ToString()) + " ₹/Member ##External Member : " + DR["EntryFeeOther"].ToString() + " ₹/Member",
                        Rules = DR["Rules"].ToString(),
                    });
                }
            }
            
            DataTable dtTheld = MyConnections.Select("SELECT ClubName, EventName,Poster,DATE_FORMAT(EventStart,'%d %b, %Y') 'start',DATE_FORMAT(EventEnd,'%d %b, %Y') 'end',EntryFeeGlau,CAST(IF(EventStart=EventEnd,DATE_FORMAT(EventStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(EventStart,'%d %b'),'-',DATE_FORMAT(EventEnd,'%d %b,%Y'))) AS CHAR) 'event',CAST(IF(ResStart=ResEnd,DATE_FORMAT(ResStart,'%d %b,%Y'),CONCAT(DATE_FORMAT(ResStart,'%d %b'),'-',DATE_FORMAT(ResEnd,'%d %b,%Y'))) AS CHAR) 'reg' FROM club_event WHERE MasterId='"+TempData["QId"].ToString() + "' and DATE(EventEnd)<=DATE(NOW())", "Student");
            if(dtTheld.Rows.Count > 0)
            {
                foreach (DataRow item in dtTheld.Rows)
                {
                    held.Add(new
                    {
                        clubName = item["ClubName"],
                        club = item["EventName"],
                        Poster = item["Poster"],
                        start = item["start"],
                        end = item["end"],
                        eventDT = item["event"],
                        regDT = item["reg"],
                        fee = item["EntryFeeGlau"]
                    });
                }
            }
                   
            return Json(new { Events, held }, JsonRequestBehavior.DenyGet);            
        }
        #endregion
    }
}