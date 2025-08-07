using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.Odbc;
using MySql.Data.MySqlClient;
using MySql.Data.Types;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Threading;
using System.Globalization;
using System.Drawing;
using AjaxControlToolkit;
using System.Drawing.Imaging;
using System.Web.Services;
using System.Web.Script.Services;
using System.Web.Script.Serialization;
using StudentPortalMaterial.MyClass;

namespace WebApplication2.Appointment
{
    public partial class appointment : System.Web.UI.Page
    {
        MySqlConnection conLinq;

        protected void checkSlot(string reqtime)
        {
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);
            string q = "";
            {
                q = "Select '" + reqtime + "'>DATE_ADD(now(),INTERVAL -15 MINUTE) 'ReqTime'";
                MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][0].ToString() != "1")
                    {
                        HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                    }
                }
                else
                {
                    HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                }
            }
        }

        

        protected bool load_details(string id, string type)
        {                       

            TextInfo myTI = new CultureInfo("en-US", false).TextInfo; ;
            bool ret = false;
            if (type == "Student")
            {
                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);
                string q = "Select Mode_GLAU_Rgno,A.Student_ID,Student_FName,Father_Name,Corr_Mob_Student,Sub_Category,Gender,Course_Code,Main,Tag,Semester,`Status` from gla_student_management.student_master A, gla_student_management.student_semester B,gla_student_management.course C where A.Student_ID='" + id + "' And A.Student_ID=B.Student_ID And B.Course_Code=C.`Code`;";
                MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    Label1.Text= UType.Text = "Student";
                    UType2.Text = "Student";
                    UName.Text = myTI.ToTitleCase(dt.Rows[0]["Student_FName"].ToString().ToLower());

                    {
                        q = "Select * from glauexam.student_master_exam where Student_ID='" + id + "'";
                        MySqlDataAdapter da1 = new MySqlDataAdapter(q, conLinq);
                        DataTable dt1 = new DataTable();
                        da1.Fill(dt1);
                        if (dt1.Rows.Count > 0)
                        {
                            uid.Text = dt1.Rows[0]["University_Roll_No"].ToString();
                        }
                        else
                        {
                            uid.Text = dt.Rows[0]["Mode_GLAU_Rgno"].ToString().Trim().ToUpper();
                        }
                    }
                    ucno.Text = dt.Rows[0]["Corr_Mob_Student"].ToString();
                    string myyr = "NA";
                    string sec = "";
                    string gen = dt.Rows[0]["Gender"].ToString().Trim().ToUpper();
                    if (gen == "FEMALE")
                    {
                        gen = "F";
                    }
                    else
                    {
                        gen = "M";
                    }
                    {
                        q = "Select MyYear from gla_student_management.semtocourse where Course_Code=" + dt.Rows[0]["Course_Code"].ToString() + " And Semester='" + dt.Rows[0]["Semester"].ToString() + "'";
                        MySqlDataAdapter da1 = new MySqlDataAdapter(q, conLinq);
                        DataTable dt1 = new DataTable();
                        da1.Fill(dt1);
                        if (dt1.Rows.Count > 0)
                        {
                            myyr = dt1.Rows[0][0].ToString();
                        }
                    }
                    {
                        q = "Select SUBSTRING_INDEX(Section_ID,'#',-1) FROM gla_student_management.section_master where Student_ID='" + id + "'";
                        MySqlDataAdapter da1 = new MySqlDataAdapter(q, conLinq);
                        DataTable dt1 = new DataTable();
                        da1.Fill(dt1);
                        if (dt1.Rows.Count > 0)
                        {
                            sec = dt1.Rows[0][0].ToString();
                        }
                    }
                    if (dt.Rows[0]["Status"].ToString() == "LT")
                    {
                        Error.Text = "Sorry! This Utility Can Not Be Used By Left Students";
                        Panel2.Visible = true;
                    }
                    else
                    {
                        if (dt.Rows[0]["Status"].ToString() == "I")
                        {
                            Error.Text = "Sorry! This Utility Can Not Be Used By In-Active Students";
                            Panel2.Visible = true;
                        }
                        else
                        {
                            if (dt.Rows[0]["Semester"].ToString() == "PO")
                            {
                                Error.Text = "Sorry! This Utility Can Not Be Used By Pass-Out Students";
                                Panel2.Visible = true;
                            }
                            else
                            {
                                int ccnt = Export.CountPrevOTPs(id);
                                /*if (ccnt >= 2)
                                {
                                    Error.Text = "Sorry! You Have Already Generated OTP Twice Today";
                                    Panel2.Visible = true;
                                }
                                else*/
                                {
                                    Panel1.Visible = true;
                                    Session["BookUserDetails"] = UType.Text + "#" + id + "#" + uid.Text + "#" + UName.Text + "#" + myTI.ToTitleCase(dt.Rows[0]["Father_Name"].ToString().ToLower()) + "#" + dt.Rows[0]["Course_Code"].ToString() + "#" + dt.Rows[0]["Main"].ToString() + "#" + dt.Rows[0]["Tag"].ToString() + "#" + dt.Rows[0]["Semester"].ToString() + "#" + myyr + "#" + sec + "#" + ucno.Text + "#" + dt.Rows[0]["Sub_Category"].ToString() + "#" + gen;
                                    ret = true;
                                }
                            }
                        }
                    }                    
                }
                else
                {
                    HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                }
            }
            else
            {
                if (type == "Staff")
                {
                    conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);
                    string q = "Select employee_code,first_name,fatherhusbandname,contactno,emailid,deisgnation,gender,santioneddeptt,staff_type,`status` from salary_management.emp_master where employee_code='" + id + "';";
                    MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        string gen = dt.Rows[0]["gender"].ToString().Trim().ToUpper();
                        if (gen == "FEMALE")
                        {
                            gen = "F";
                        }
                        else
                        {
                            gen = "M";
                        }

                        Label1.Text = UType.Text = "Staff";
                        UType2.Text = "Staff";
                        UType.Text = "Member";
                        UName.Text = myTI.ToTitleCase(dt.Rows[0]["first_name"].ToString().ToLower());
                        uid.Text = dt.Rows[0]["employee_code"].ToString().Trim().ToUpper();
                        ucno.Text = dt.Rows[0]["contactno"].ToString();
                        string myyr = "---";
                        string sec = "---";
                        if (dt.Rows[0]["Status"].ToString() == "INACTIVE")
                        {
                            Error.Text = "Sorry! This Utility Can Not Be Used By Left Staff";
                            Panel2.Visible = true;
                        }
                        else
                        {
                            int ccnt = Export.CountPrevOTPs(id);
                            /*if (ccnt >= 2)
                            {
                                Error.Text = "Sorry! You Have Already Generated OTP Twice Today";
                                Panel2.Visible = true;
                            }
                            else*/
                            {
                                Panel1.Visible = true;
                                Session["BookUserDetails"] = "Staff#" + id + "#" + uid.Text + "#" + UName.Text + "#" + myTI.ToTitleCase(dt.Rows[0]["fatherhusbandname"].ToString().ToLower()) + "#" + myTI.ToTitleCase(dt.Rows[0]["santioneddeptt"].ToString().ToLower()) + "#" + myTI.ToTitleCase(dt.Rows[0]["santioneddeptt"].ToString().ToLower()) + "#" + myTI.ToTitleCase(dt.Rows[0]["deisgnation"].ToString().ToLower()) + "#" + myTI.ToTitleCase(dt.Rows[0]["Staff_Type"].ToString().ToLower()) + "#" + myyr + "#" + sec + "#" + ucno.Text + "#" + dt.Rows[0]["emailid"].ToString() + "#" + gen;
                                ret = true;
                            }
                        }
                    }
                    else
                    {
                        HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                    }
                }
                else
                {
                    if (type == "External")
                    {
                    }
                    else
                    {
                        HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                    }
                }
            }

            return ret;
        }


        //Check Open For Booking Or Not

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["QRT"] == null)
            {
                //return;
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }

            if (IsPostBack == false)
            {

                HttpContext.Current.Session["BookRefNo"] = null;
                HttpContext.Current.Session["TempRefNo"] = null;
                HttpContext.Current.Session["BookFor"] = null;
                HttpContext.Current.Session["BookByCode"] = null;
                HttpContext.Current.Session["BookType"] = null;
                HttpContext.Current.Session["OpenByPA"] = null;
                Session["BookUserDetails"] = null;
                if (Request.QueryString["QRT"] != null)
                {
                    string[] arr = { "" };
                    try
                    {
                        string ss = Export.Decrypt(HttpUtility.HtmlDecode(Request.QueryString["QRT"].ToString()));
                        arr = ss.Split('|');


                    }
                    catch (Exception E)
                    {
                        HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                    }
                    if (arr.Length != 5)
                    {
                        HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                    }
                    string BF = arr[0]; //StudentId/Code
                    string BBC = arr[1]; //Self/PACode
                    string BT = arr[2]; //Student/Staff
                    string OBC = arr[3]; //Self-No,PA=Yes
                    HttpContext.Current.Session["OpenByPA"] = OBC;
                    string OT = arr[4]; //Open Date&Time - 15 Min GracePeriod

                    checkSlot(OT);
                    {
                        bool bt = Export.BookingAllowedorNot(BT);
                        if (bt == true)
                        {
                            bool ret = load_details(BF, BT);
                        }
                        else
                        {
                            HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                        }
                    }
                }
            }

            /*
             if (IsPostBack == false)
             {

                 HttpContext.Current.Session["BookRefNo"] = null;
                 HttpContext.Current.Session["TempRefNo"] = null;
                 HttpContext.Current.Session["BookFor"] = null;
                 HttpContext.Current.Session["BookByCode"] = null;
                 HttpContext.Current.Session["BookType"] = null;
                 HttpContext.Current.Session["OpenByPA"] = null;
                 Session["BookUserDetails"] = null;
                 {
                     string[] arr = { "" };
                     string ss = "GLA213012|Self|Staff|No|2017-09-15 13:15:00";
                     arr = ss.Split('|');

                     string BF = arr[0]; //StudentId/Code
                     string BBC = arr[1]; //Self/PACode
                     string BT = arr[2]; //Student/Staff
                     string OBC = arr[3]; //Self-No,PA=Yes
                     HttpContext.Current.Session["OpenByPA"] = OBC;
                     string OT = arr[4]; //Open Date&Time - 15 Min GracePeriod

                     //AtReuqest Only One Parameneter With Hash Seprator - BF#BBC#BT#OBC#OT

                     checkSlot(OT);
                     {
                         bool bt = Export.BookingAllowedorNot(BT);
                         if (bt == true)
                         {
                             bool ret = load_details(BF, BT);
                         }
                         else
                         {
                             HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                         }
                     }
                 }
             }*/
        }

        public class MyResultList
        {
            public List<OtherResult> ListOfGraphData { get; set; }
        }

        public class OtherResult
        {
            public int qsno { get; set; }
            public string result { get; set; }
            public string extra { get; set; }
        }

        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string GetMyOTP()
        {

            if (HttpContext.Current.Session["BookUserDetails"] == null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();


            string[] ss =HttpContext.Current.Session["BookUserDetails"].ToString().Split('#');
            //"Type=0#Id=1#Rno/RegNo-2#Name-3#Father-4#CCode/Depart-5#Course/Depart-6#Branch/Desg-7#Sem/StaffType-8#Yr-9#Sec-10#MobNo-11#Email-12#Gen-13";

            string q = "";
            if (HttpContext.Current.Session["BookUserDetails"] != null)
            {
                Random generator = new Random();
                String r = generator.Next(100000, 1000000).ToString("D6");
                string exx = "0";

                string fr = "Success";

                if (ss[0] == "External" || ss[0] == "Student")
                {
                    fr = Export.messagesenders(ss[11], "Dear, Your 6-Digit OTP For Meeting Booking is " + r + " valid for next 2 Minutes. GLAU");
                    
                    if (fr.Contains("Success"))
                    {
                        fr = "Ok:";

                        string sss = "";
                        {
                            string refno = "";

                            {
                                sss = "Select CAST(IFNULL((MAX(OTPReferenceNo)+1),CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'0001')) as CHAR) 'RefNo' from meeting_request where DATE(EntryOn)=DATE(now()) ";
                                MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                                DataSet dt11 = new DataSet();
                                da11.Fill(dt11);
                                refno = dt11.Tables[0].Rows[0][0].ToString();
                            }
                            {
                                sss = "insert into meeting_request (OTPReferenceNo,Session,UserType,UserId,UserRegNo,UserName,UserFather,UserCCode,UserCourse,UserBranch,UserSemester,UserYear,UserSection,UserContactNo,UserEmailId,RequestType,EntryBy,EntryByName,EntryOn,EntryFrom,OTPCode,OTPSendOn,OTPAttempt,OTPValidTill,OTPStatus) values ";
                                sss = sss + " ('" + refno + "',YEAR(now()),'" + ss[0] + "','" + ss[1] + "','" + ss[2] + "','" + ss[3] + "','" + ss[4] + "','" + ss[5] + "','" + ss[6] + "','" + ss[7] + "','" + ss[8] + "','" + ss[9] + "','" + ss[10] + "','" + ss[11] + "','" + ss[12] + "','Self','" + ss[1] + "','" + ss[3] + "',now(),'" + HttpContext.Current.Request.UserHostAddress + "','" + r + "',now(),0,DATE_ADD(now(),INTERVAL 5 MINUTE),'Pending')";
                                MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                                DataSet dt11 = new DataSet();
                                da11.Fill(dt11);
                            }
                            {
                                exx = Convert.ToString(Export.CountPrevOTPs(ss[1]));
                            }
                            HttpContext.Current.Session["TempRefNo"] = refno;
                        }

                    }
                    else
                    {
                        if (fr.Contains("Sorry") == false)
                        {
                            fr = "Sorry! Error During OPT Send...Please Check Firewall/Internet Connection";
                        }
                    }
                }
                else
                {
                    /*ByPass OTP*/
                    r = "111111";
                    if (fr.Contains("Success"))
                    {
                        fr = "Ok:";

                        string sss = "";
                        {
                            string refno = "";

                            {
                                sss = "Select CAST(IFNULL((MAX(OTPReferenceNo)+1),CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'0001')) as CHAR) 'RefNo' from meeting_request where DATE(EntryOn)=DATE(now()) ";
                                MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                                DataSet dt11 = new DataSet();
                                da11.Fill(dt11);
                                refno = dt11.Tables[0].Rows[0][0].ToString();
                            }
                            {
                                sss = "insert into meeting_request (OTPReferenceNo,Session,UserType,UserId,UserRegNo,UserName,UserFather,UserCCode,UserCourse,UserBranch,UserSemester,UserYear,UserSection,UserContactNo,UserEmailId,RequestType,EntryBy,EntryByName,EntryOn,EntryFrom,OTPCode,OTPSendOn,OTPAttempt,OTPValidTill,OTPStatus) values ";
                                sss = sss + " ('" + refno + "',YEAR(now()),'" + ss[0] + "','" + ss[1] + "','" + ss[2] + "','" + ss[3] + "','" + ss[4] + "','" + ss[5] + "','" + ss[6] + "','" + ss[7] + "','" + ss[8] + "','" + ss[9] + "','" + ss[10] + "','" + ss[11] + "','" + ss[12] + "','Self','" + ss[1] + "','" + ss[3] + "',now(),'" + HttpContext.Current.Request.UserHostAddress + "','" + r + "',now(),0,DATE_ADD(now(),INTERVAL 5 MINUTE),'Pending')";
                                MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                                DataSet dt11 = new DataSet();
                                da11.Fill(dt11);
                            }
                            {
                                exx = Convert.ToString(Export.CountPrevOTPs(ss[1]));
                            }
                            HttpContext.Current.Session["TempRefNo"] = refno;
                            int exx1 = 0;
                            int ccnt = 0;
                            int acnt = 0;
                            int lcnt = 0;
                
                            bool res = Export.ValidateOTP(HttpContext.Current.Session["TempRefNo"].ToString(),r, out ccnt, out exx1, out lcnt);
                            if (res == true)
                            {
                                fr = "Send:MeetingWith.aspx";
                            }
                            else
                            {
                                fr = "Sorry! Error During OPT Send...Please Check Firewall/Internet Connection";
                            }
                        }

                    }
                    else
                    {
                        if (fr.Contains("Sorry") == false)
                        {
                            fr = "Sorry! Error During OPT Send...Please Check Firewall/Internet Connection";
                        }
                    }
                }
                
                                
                

                graphData = new OtherResult();
                graphData.qsno = 1;
                graphData.result = fr;
                graphData.extra= exx;               
                graphDataList.ListOfGraphData.Add(graphData);
            }
            else
            {
                graphData = new OtherResult();
                graphData.qsno = -1;
                graphData.result = "";
                graphData.extra = "";
                graphDataList.ListOfGraphData.Add(graphData);
            }
            var jsonSerializer = new JavaScriptSerializer();
            string data = jsonSerializer.Serialize(graphDataList.ListOfGraphData);
            return data;
        }


        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string ValidateMyOTP()
        {

            if (HttpContext.Current.Session["BookUserDetails"] == null || HttpContext.Current.Session["TempRefNo"]==null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();


            string[] ss = HttpContext.Current.Session["BookUserDetails"].ToString().Split('#');
            //"Type=0#Id=1#Rno/RegNo-2#Name-3#Father-4#CCode/Depart-5#Course/Depart-6#Branch/Desg-7#Sem/StaffType-8#Yr-9#Sec-10#MobNo-11#Email-12#Gen-13";

            string q = "";
            if (HttpContext.Current.Session["BookUserDetails"] != null && HttpContext.Current.Session["TempRefNo"]!=null)
            {
                int exx = 0;
                int ccnt = 0;
                int acnt=0;
                int lcnt=0;
                bool res = Export.ValidateOTP(HttpContext.Current.Session["TempRefNo"].ToString(), HttpContext.Current.Request.QueryString["CT"].ToString(), out ccnt, out exx,out lcnt);
                string fr = "";
                if (res == true)
                {
                    fr = "Ok:MeetingWith.aspx";
                }
                else
                {
                    if (exx != 0)
                    {
                        fr = "Sorry! Your OTP Duration Has Been Expired...Please Start Your Process Again...";
                    }
                    else
                    {
                        fr = "Sorry! Your Have Entered Wrong OTP " + ccnt + " Times ...Only " + lcnt + " Attempt(s) Left...";
                    }
                }

                graphData = new OtherResult();
                graphData.qsno = 1;
                graphData.result = fr;
                graphData.extra = ccnt.ToString();
                graphDataList.ListOfGraphData.Add(graphData);
            }
            else
            {
                graphData = new OtherResult();
                graphData.qsno = 1;
                graphData.result = "Sorry! Your Session Has Been Expired ...Please Start Your Process Again...";
                graphData.extra = "3";
                graphDataList.ListOfGraphData.Add(graphData);
            }
            var jsonSerializer = new JavaScriptSerializer();
            string data = jsonSerializer.Serialize(graphDataList.ListOfGraphData);
            return data;
        }
        
    }
}