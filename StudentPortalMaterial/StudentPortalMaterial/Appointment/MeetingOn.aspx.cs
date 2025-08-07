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
    public partial class MeetingOn : System.Web.UI.Page
    {
        MySqlConnection conLinq;

        string[] dys = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        protected void load_details()
        {
            string[] ss = HttpContext.Current.Session["BookUserDetails"].ToString().Split('#');
            //"Type=0#Id=1#Rno/RegNo-2#Name-3#Father-4#CCode/Depart-5#Course/Depart-6#Branch/Desg-7#Sem/StaffType-8#Yr-9#Sec-10#MobNo-11#Email-12#Gen-13";
            string htm = "<li><span>Your Name</span><span class=\"sepra\">:</span>" + ss[3] + "</li><li><span>Mobile No.</span><span class=\"sepra\">:</span>" + ss[11] + "</li>";

            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);
            string q = "";
                            
            Session["BookByCode"] = ss[1];
            Session["BookType"] = ss[0];

            Session["MyStartHide"] = "";
            Session["MyEndHide"] = "";
            Session["MyTodayHide"] = "";
                      
            mydetail.InnerHtml = htm;

            MyType.Text = ss[0]; MyCode.Text = Session["BookFor"].ToString();

            q = "Select MeetToId,MeetToName,MeetToCno from meeting_request  where OTPReferenceNo=" + HttpContext.Current.Session["TempRefNo"].ToString();
            MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
            DataTable dt = new DataTable();
            da.Fill(dt);


            htm = "<li><span>Name</span><span class=\"sepra\">:</span>" + dt.Rows[0][1].ToString() + "</li><li><span>Mobile No.</span><span class=\"sepra\">:</span>" + dt.Rows[0][2].ToString() + "</li>";

            withdetail.InnerHtml = htm;

            load_chart(MyType.Text, MyCode.Text);
        }

        protected void load_chart(string cat,string by)
        {
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);
            string q = "";
            {
                q = "Select DATE_FORMAT(MIN(FromDate),'%m/%d/%Y') 'MyFrom',DATE_FORMAT(MAX(ToDate),'%m/%d/%Y') 'MyTo',DATE_FORMAT(now(),'%m/%d/%Y') 'Today' from meeting_slots where OwnerCode='" + by + "' And UserType in ('" + cat + "','All') And `Status`='Active'  And (FromDate>=DATE(now()) OR ToDate>=DATE(now()))";
                MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    MyStartHide.Text = dt.Rows[0][0].ToString();
                    MyEndHide.Text = dt.Rows[0][1].ToString();
                    MyTodayHide.Text = dt.Rows[0][2].ToString();
                    MyCurrent.Text = dt.Rows[0][2].ToString();

                    Session["MyStartHide"] = dt.Rows[0][0].ToString();
                    Session["MyEndHide"] = dt.Rows[0][1].ToString();
                    Session["MyTodayHide"] = dt.Rows[0][2].ToString();
                }
            }

            {
                q = "SELECT AreaName,AreaName as 'Value' from meeting_area ORDER BY AreaName";
                MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow DR = dt.NewRow();
                    DR[0] = "Select Area";
                    DR[1] = "";
                    dt.Rows.InsertAt(DR, 0);

                    meetinarea.DataSource = dt;
                    meetinarea.DataTextField = "AreaName";
                    meetinarea.DataValueField = "Value";
                    meetinarea.DataBind();

                    meetinarea.SelectedIndex = 0;
                }
            }
        }

        protected static void getweeks(out string start, out string end, DateTime mydat,out bool Back,out bool Next,string type)
        {
            DateTime now = mydat;
            int dayOfWeek = (int)now.DayOfWeek;
            dayOfWeek = dayOfWeek == 0 ? 7 : dayOfWeek;
            DateTime startOfWeek = now.AddDays(1 - (int)now.DayOfWeek);
            Back = true;
            Next= true;

            if (startOfWeek <= Convert.ToDateTime(HttpContext.Current.Session["MyStartHide"].ToString()))
            {
                Back= false;
            }
            DateTime lastDayOfWeek = startOfWeek.AddDays(6);
            if (lastDayOfWeek > Convert.ToDateTime(HttpContext.Current.Session["MyEndHide"].ToString()))
            {
                Next = false;
            }

            if (type == "1")
            {
                start = startOfWeek.Year + "-" + startOfWeek.Month.ToString().PadLeft(2, '0') + "-" + startOfWeek.Day.ToString().PadLeft(2, '0');
                end = lastDayOfWeek.Year + "-" + lastDayOfWeek.Month.ToString().PadLeft(2, '0') + "-" + lastDayOfWeek.Day.ToString().PadLeft(2, '0');
            }
            else
            {
                start = startOfWeek.Day.ToString().PadLeft(2, '0') + "." + startOfWeek.Month.ToString().PadLeft(2, '0') + "." + startOfWeek.Year;
                end = lastDayOfWeek.Day.ToString().PadLeft(2, '0') + "." + lastDayOfWeek.Month.ToString().PadLeft(2, '0') + "." + lastDayOfWeek.Year;
            }
        }

        protected static string load_time_table(DateTime mydates,out bool Back,out bool Next,out bool Today)
        {
            MySqlConnection conLinq;
            string mystart = "", myend = "";
            Back = true; Next = true; Today = true;
            getweeks(out mystart, out myend, mydates, out Back, out Next, "1");
            string mys = "", mye = "";
            getweeks(out mys, out mye, mydates, out Back, out Next, "2");


            string[] ssdet = HttpContext.Current.Session["BookUserDetails"].ToString().Split('#');
            //"Type=0#Id=1#Rno/RegNo-2#Name-3#Father-4#CCode/Depart-5#Course/Depart-6#Branch/Desg-7#Sem/StaffType-8#Yr-9#Sec-10#MobNo-11#Email-12#Gen-13";
            

            string[] spltstart = mys.Split('.');
            string[] spltend = mye.Split('.');


            string main = "<table class=\"timetable\"><tr><th rowspan=\"2\" style=\" line-height:60px;\" >Time</th><th>Mon</th><th>Tue</th><th>Wed</th><th>Thu</th><th>Fri</th><th>Sat</th><th>Sun</th></tr>";
            string bar = "";
            List<TimeTableStructure> lst = new List<TimeTableStructure>();

            DateTime thisdate = new DateTime(Convert.ToInt32(spltstart[2]), Convert.ToInt32(spltstart[1]), Convert.ToInt32(spltstart[0]));
            DateTime tilldate = new DateTime(Convert.ToInt32(spltend[2]), Convert.ToInt32(spltend[1]), Convert.ToInt32(spltend[0]));
            {
                for (; thisdate <= tilldate; thisdate = thisdate.AddDays(1))
                {
                    if (thisdate == Convert.ToDateTime(HttpContext.Current.Session["MyTodayHide"].ToString()))
                    {
                        Today = false;
                        if (HttpContext.Current.Session["OpenByPA"].ToString() != "Yes")
                        {
                            Back = false;
                        }
                    }

                    bar = bar + "<th>" + thisdate.Day.ToString().PadLeft(2, '0') + "-" + thisdate.ToString("MMM") + "</th>";

                    string ddmy = thisdate.Year + "-" + thisdate.Month.ToString().PadLeft(2, '0') + "-" + thisdate.Day.ToString().PadLeft(2, '0');
                    conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);

                    string q = "";
                    q = "Select DISTINCT TIME_FORMAT(SlotStart,'01/01/2017 %H:%i:%s') 'MyTimeFrom',TIME_FORMAT(SlotStart,'%h:%i %p') 'TimeFrom',TIME_FORMAT(SlotEnd,'%h:%i %p') 'TimeTill',MeetingSlotId from meeting_slots where OwnerCode='" + HttpContext.Current.Session["BookFor"] + "' And UserType in ('"+ssdet[0]+"','All') And `Status`='Active'  And (FromDate<='" + ddmy + "' And '" + ddmy + "'<=ToDate);";
                    MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    for (int ss = 0; ss < dt.Rows.Count; ss++)
                    {
                        TimeTableStructure tts = new TimeTableStructure();
                        tts.SlotDate = thisdate;
                        tts.MyDay = thisdate.ToString("MMM");
                        tts.MyColor = "green";
                        tts.MyTime = Convert.ToDateTime(dt.Rows[ss][0].ToString());
                        tts.SlotTime = (dt.Rows[ss][1].ToString() + " - " + dt.Rows[ss][2].ToString());
                        tts.SlotFrom = (dt.Rows[ss][1].ToString());
                        tts.SlotTo = (dt.Rows[ss][2].ToString());
                        tts.SlotId= (dt.Rows[ss][3].ToString());
                        lst.Add(tts);
                    }
                }
            }
            bar = "<tr>" + bar + "</tr>";

            

            string myinner = "";
            if (lst.Count>0)
            {

                string[] myslots = lst.OrderBy(p => p.MyTime).Select(p => p.SlotTime).Distinct().ToArray();
                foreach (string st in myslots)
                {
                    string[] arr=st.Split('-');
                    string inmyinner = "<th>" + st + "</th>";

                    thisdate = new DateTime(Convert.ToInt32(spltstart[2]), Convert.ToInt32(spltstart[1]), Convert.ToInt32(spltstart[0]));
                    tilldate = new DateTime(Convert.ToInt32(spltend[2]), Convert.ToInt32(spltend[1]), Convert.ToInt32(spltend[0]));

                    for (; thisdate <= tilldate; thisdate = thisdate.AddDays(1))
                    {

                        string ddmy = thisdate.Year + "-" + thisdate.Month.ToString().PadLeft(2, '0') + "-" + thisdate.Day.ToString().PadLeft(2, '0');

                        string stat = "N.A.";
                        string cls = "grey";
                        string tool = "Slot Not Allowed For Booking";

                        /*Check Booked Or Not First*/
                        //Select * from meeting_approval where `Status` not in ('Deleted','Cancelled') And MeetingDate='2017-08-08' And MeetingId=1

                        if (lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Count() > 0)
                        {
                            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);

                            string ss = lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Max(p => p.SlotId);
                            string qq = "Select * from meeting_approval where `Status` not in ('Deleted','Cancelled') And MeetingDate='" + ddmy + "' And MeetingId=" + ss + "";
                            MySqlDataAdapter da_1 = new MySqlDataAdapter(qq, conLinq);
                            DataTable dt_1 = new DataTable();
                            da_1.Fill(dt_1);

                            if (dt_1.Rows.Count > 0)
                            {
                                //stat = dt_1.Rows[0]["UserType"] "Booked";
                                stat = dt_1.Rows[0]["UserType"].ToString();
                                cls = "blue";
                                tool = "Already Booked"; // Set Booked By Details
                            }
                            else
                            {
                                string q = "";

                                {
                                    /*Check For Block*/


                                    q = "Select BlockReason,BlockType from meeting_block where MeetingSlotId=" + ss + " And OnDate='" + ddmy + "' And `Status`='Active'  And (OnDate='" + ddmy + "');";
                                    MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                                    DataTable dt = new DataTable();
                                    da.Fill(dt);

                                    if (dt.Rows.Count > 0)
                                    {
                                        if (dt.Rows[0][1].ToString() == "Holiday")
                                        {
                                            stat = "Holi.";
                                            cls = "orange";
                                            tool = dt.Rows[0][0].ToString();
                                        }
                                        else
                                        {
                                            stat = "Block";
                                            cls = "purple";
                                            tool = dt.Rows[0][0].ToString();
                                        }
                                    }
                                    else
                                    {
                                        if (thisdate < DateTime.Now.Date)
                                        {
                                            stat = "Exp.";
                                            cls = "gray";
                                            tool = "Date Passed For Booking";
                                        }
                                        else
                                        {
                                            if (thisdate == DateTime.Now.Date)
                                            {
                                                if (HttpContext.Current.Session["OpenByPA"].ToString() != "Yes")
                                                {
                                                    stat = "Today";
                                                    cls = "grey";
                                                    tool = "Today Booking Not Allowed";
                                                }
                                                else
                                                {
                                                    tool = "Available For Booking";
                                                    ss = lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Max(p => p.MyColor);
                                                    string ids = lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Max(p => p.SlotId);
                                                    stat = "<a onclick=\"return MyLoadModalDiv('" + ids + "','" + ddmy + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "')\">Avail.</a>";
                                                    cls = "green";
                                                }
                                            }
                                            else
                                            {
                                                tool = "Available For Booking";
                                                ss = lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Max(p => p.MyColor);
                                                string ids = lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Max(p => p.SlotId);
                                                stat = "<a onclick=\"return MyLoadModalDiv('" + ids + "','" + ddmy + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "')\">Avail.</a>";
                                                cls = "green";
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        inmyinner = inmyinner + "<td style=\"cursor:pointer\" class=\"class " + cls + "\" data-tooltip=\"" + tool + "\">" + stat + "</td>";

                    }
                    myinner = myinner + "<tr>" + inmyinner + "</tr>";
                }
            }
            main = main + bar + myinner + "</table>";
            return main;
            //timetable.InnerHtml = main;            
        }

        protected void Page_Load(object sender, EventArgs e)
        {            
            if (HttpContext.Current.Session["BookFor"] == null || HttpContext.Current.Session["BookUserDetails"] == null || HttpContext.Current.Session["TempRefNo"] == null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            if (IsPostBack == false)
            {                
                load_details();
            }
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

        public class TimeTableStructure
        {
            public DateTime SlotDate { get; set; }
            public DateTime MyTime { get; set; }
            public string SlotTime { get; set; }
            public string SlotFrom { get; set; }
            public string SlotTo { get; set; }
            public string SlotId { get; set; }
            public string MyDay { get; set; }
            public string MyStatus { get; set; }
            public string MyColor { get; set; }
            public string ShowDetails { get; set; }
            public string Details { get; set; }
            public string Back { get; set; }
            public string Next { get; set; }
        }


        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string ValidateMyReq()
        {

            if (HttpContext.Current.Session["BookUserDetails"] == null || HttpContext.Current.Session["TempRefNo"] == null || HttpContext.Current.Session["BookType"] == null || HttpContext.Current.Session["BookFor"] == null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();

            string q = "";
            if (HttpContext.Current.Request.QueryString["MyCurrent"] != null && HttpContext.Current.Request.QueryString["Step"] != null && HttpContext.Current.Session["BookFor"] != null && HttpContext.Current.Session["BookUserDetails"] != null && HttpContext.Current.Session["TempRefNo"] != null)
            {
                string respo = Export.CheckBookedOrOpen(HttpContext.Current.Request.QueryString["Step"].ToString(), HttpUtility.HtmlDecode(HttpContext.Current.Request.QueryString["MyCurrent"]));
                if (respo == "")
                {
                    string[] det = HttpUtility.HtmlDecode(HttpContext.Current.Request.QueryString["Det"]).Split('#');



                    string refno = "";
                    TextInfo myTI = new CultureInfo("en-US", false).TextInfo; ;
                    {
                        string sss = "Select CAST(IFNULL((MAX(ReferenceNo)+1),CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'0001')) as CHAR) 'RefNo' from meeting_approval where DATE(EntryOn)=DATE(now()) ";
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
                        refno = dt11.Tables[0].Rows[0][0].ToString();
                    }
                    {
                        string[] ddd = HttpContext.Current.Session["BookUserDetails"].ToString().Split('#');
                        string sss = "insert into meeting_approval (ReferenceNo,`Session`,MeetingDate,MeetingId,UserType,UserId,UserRegNo,UserName,UserFather,UserCCode,UserCourse,UserBranch,UserSemester,UserYear,UserSection,UserContactNo,UserEmailId,MeetToId,MeetToName,RequestType,MeetingRemark,MeetingArea,EntryBy,EntryByName,EntryOn,EntryFrom,OTPId) ";
                        sss = sss + "Select '" + refno + "',`Session`,'" + HttpUtility.HtmlDecode(HttpContext.Current.Request.QueryString["MyCurrent"]) + "','" + HttpContext.Current.Request.QueryString["Step"].ToString() + "',UserType,UserId,UserRegNo,UserName,UserFather,UserCCode,UserCourse,UserBranch,UserSemester,UserYear,UserSection,UserContactNo,UserEmailId,MeetToId,MeetToName,RequestType,'" + myTI.ToTitleCase(det[1].ToLower()).Trim() + "','" + det[0] + "',EntryBy,EntryByName,now(),EntryFrom,OTPEntryId from meeting_request where OTPReferenceNo=" + HttpContext.Current.Session["TempRefNo"];
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
                    }
                    {
                        string[] ddd = HttpContext.Current.Session["BookUserDetails"].ToString().Split('#');
                        if (ddd[0] == "External")
                        {
                            string sss = "update meeting_approval A, meeting_slots B set MeetingSlot=CAST(CONCAT(CAST(TIME_FORMAT(SlotStart,'%h:%i %p') as CHAR),' - ',CAST(TIME_FORMAT(SlotEnd,'%h:%i %p') AS CHAR)) as CHAR),MeetingStartOn=B.SlotStart,MeetingEndOn=B.SlotEnd,MeetingDuration=(TIME_TO_SEC(TIMEDIFF(SlotEnd,SlotStart))/60)+1,MeetToId=OwnerCode,MeetToName=OwnerName,MeetToDesgination=OwnerDesg,MeetToDepartment=OwnerDepart,MeetToContactNo=OwnerCno,MeetToEmail=OwnerEmail,PAId=PACode,A.PAName=B.PAName,A.PADepartment=B.PADepart,PAContactNo=PACno,PAEmailId=B.PAEmail,RecByCode=B.PACode,RecByName=B.PAName,RecByDesg='P.A.' where A.ReferenceNo=" + refno + " And A.MeetingId=B.MeetingSlotId";
                            MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                            DataSet dt11 = new DataSet();
                            da11.Fill(dt11);
                        }
                        else
                        {
                            string sss = "update meeting_approval A, meeting_slots B set MeetingSlot=CAST(CONCAT(CAST(TIME_FORMAT(SlotStart,'%h:%i %p') as CHAR),' - ',CAST(TIME_FORMAT(SlotEnd,'%h:%i %p') AS CHAR)) as CHAR),MeetingStartOn=B.SlotStart,MeetingEndOn=B.SlotEnd,MeetingDuration=(TIME_TO_SEC(TIMEDIFF(SlotEnd,SlotStart))/60)+1,MeetToId=OwnerCode,MeetToName=OwnerName,MeetToDesgination=OwnerDesg,MeetToDepartment=OwnerDepart,MeetToContactNo=OwnerCno,MeetToEmail=OwnerEmail,PAId=PACode,A.PAName=B.PAName,A.PADepartment=B.PADepart,PAContactNo=PACno,PAEmailId=B.PAEmail,RecByCode=B.PACode,RecByName=Concat(B.PAName,' : ','Auto'),RecByDesg='P.A.',ApprovedSMS=0,RecDoneOn=now(),RecDoneFrom='" + HttpContext.Current.Request.UserHostAddress + "',RecStatus='Approved',A.`Status`='Approved' where A.ReferenceNo=" + refno + " And A.MeetingId=B.MeetingSlotId";
                            MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                            DataSet dt11 = new DataSet();
                            da11.Fill(dt11);
                        }

                        //ApprovedSMS
                        
                    }
                    {
                        string sss = "update meeting_request Set `Status`='Booked',OTPStatus='" + refno + "' where OTPReferenceNo=" + HttpContext.Current.Session["TempRefNo"];
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
                    }
                    graphData = new OtherResult();
                    graphData.qsno = 1;
                    graphData.result = "Ok:Confirmation.aspx";
                    graphData.extra = refno;
                    HttpContext.Current.Session["TempRefNo"] = null;
                    HttpContext.Current.Session["BookRefNo"] = refno;
                    graphDataList.ListOfGraphData.Add(graphData);
                }
                else
                {
                    if (respo == "Error")
                    {
                        graphData = new OtherResult();
                        graphData.qsno = -1;
                        graphData.result = "";

                        graphData.extra = "";


                        graphDataList.ListOfGraphData.Add(graphData);
                    }
                    else
                    {
                        graphData = new OtherResult();
                        graphData.qsno = 1;
                        graphData.result = "Booked: Sorry! Your Selected Slot Has Already Been Booked In Mean Time.. Please Choose Another Available Slot...";
                        graphData.extra = "";
                        graphDataList.ListOfGraphData.Add(graphData);
                    }
                }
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
        public static string GetStatistics()
        {

            if (HttpContext.Current.Session["BookFor"] == null || HttpContext.Current.Session["BookByCode"] == null || HttpContext.Current.Session["BookType"] == null || HttpContext.Current.Session["MyTodayHide"]==null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx"); 
            }
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();

            string q = "";
            if (HttpContext.Current.Request.QueryString["MyCurrent"] != null && HttpContext.Current.Request.QueryString["Step"] != null && HttpContext.Current.Session["BookFor"] != null && HttpContext.Current.Session["BookByCode"] != null && HttpContext.Current.Session["BookType"] != null)
            {
                if (HttpContext.Current.Request.QueryString["MyCurrent"].Length > 0 && HttpContext.Current.Session["MyTodayHide"].ToString().Length > 0)
                {
                    DateTime mm = Convert.ToDateTime(HttpUtility.HtmlDecode(HttpContext.Current.Request.QueryString["MyCurrent"]));
                    if (HttpContext.Current.Request.QueryString["Step"] == "T")
                    {                        
                        mm = Convert.ToDateTime(HttpContext.Current.Session["MyTodayHide"]);
                    }
                    if (HttpContext.Current.Request.QueryString["Step"] == "F")
                    {
                        mm = mm.AddDays(7);
                    }
                    if (HttpContext.Current.Request.QueryString["Step"] == "B")
                    {
                        mm = mm.AddDays(-7);
                    }
                    bool Back = true, Next = true, Today = true;
                    string ret = load_time_table(mm, out  Back, out  Next, out  Today);

                    graphData = new OtherResult();
                    graphData.qsno = 1;
                    graphData.result = ret;
                    graphData.extra = (Back == false ? "No" : "Yes") + "#" + (Today == false ? "No" : "Yes") + "#" + (Next == false ? "No" : "Yes") + "#" + mm.Month.ToString().PadLeft(2, '0') + "/" + mm.Day.ToString().PadLeft(2, '0') + "/" + mm.Year;
                    graphDataList.ListOfGraphData.Add(graphData);
                }
                else
                {
                    graphData = new OtherResult();
                    graphData.qsno = -1;
                    graphData.result = "";
                    graphData.extra = "";
                    if (HttpContext.Current.Request.QueryString["MyCurrent"] != null)
                    {
                        graphData.extra = "No#No#No#" + HttpContext.Current.Request.QueryString["MyCurrent"];
                    }
                    else
                    {
                        graphData.extra = "No#No#No#";
                    }
                    graphDataList.ListOfGraphData.Add(graphData);
                }
            }
            else
            {
                graphData = new OtherResult();
                graphData.qsno = -1;
                graphData.result = "";

                if (HttpContext.Current.Request.QueryString["MyCurrent"] != null)
                {
                    graphData.extra = "No#No#No#" + HttpContext.Current.Request.QueryString["MyCurrent"];
                }
                else
                {
                    graphData.extra = "No#No#No#";
                }

                
                graphDataList.ListOfGraphData.Add(graphData);
            }
            var jsonSerializer = new JavaScriptSerializer();
            string data = jsonSerializer.Serialize(graphDataList.ListOfGraphData);
            return data;
        }
    }
}