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
    public partial class MeetingViewer : System.Web.UI.Page
    {
        MySqlConnection conLinq;

        string[] dys = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        protected void load_details()
        {
            string[] ss = HttpContext.Current.Session["MeetingDetails"].ToString().Split('#');
            //OwnerCode|OwnerName|OwnerContact|OpenType-Owner/PA|OpenCode|TimeValidation|Booking-A/NA|Cancellation-A/NA;
            string htm = "<li><span>Name</span><span class=\"sepra\">:</span>" + ss[1] + "</li><li><span>Mobile No.</span><span class=\"sepra\">:</span>" + ss[2] + "</li>";

            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);
            string q = "";

            MyCode.Text = ss[0];

            Session["MyStartHide"] = "";
            Session["MyEndHide"] = "";
            Session["MyTodayHide"] = "";            

            withdetail.InnerHtml = htm;

            load_chart(MyCode.Text);
        }

        protected void load_chart(string by)
        {
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);
            string q = "";
            {
                q = "Select DATE_FORMAT(MIN(FromDate),'%m/%d/%Y') 'MyFrom',DATE_FORMAT(MAX(ToDate),'%m/%d/%Y') 'MyTo',DATE_FORMAT(now(),'%m/%d/%Y') 'Today' from meeting_slots where OwnerCode='" + by + "'";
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
        }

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

        protected static void getweeks(out string start, out string end, DateTime mydat, out bool Back, out bool Next, string type)
        {
            DateTime now = mydat;
            int dayOfWeek = (int)now.DayOfWeek;
            dayOfWeek = dayOfWeek == 0 ? 7 : dayOfWeek;
            DateTime startOfWeek = now.AddDays(1 - (int)now.DayOfWeek);
            Back = true;
            Next = true;

            if (startOfWeek <= Convert.ToDateTime(HttpContext.Current.Session["MyStartHide"].ToString()))
            {
                Back = false;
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

        protected static string load_time_table(DateTime mydates, out bool Back, out bool Next, out bool Today)
        {
            MySqlConnection conLinq;
            string mystart = "", myend = "";
            Back = true; Next = true; Today = true;
            getweeks(out mystart, out myend, mydates, out Back, out Next, "1");
            string mys = "", mye = "";
            getweeks(out mys, out mye, mydates, out Back, out Next, "2");


            string[] spltstart = mys.Split('.');
            string[] spltend = mye.Split('.');


            string[] ss1 = HttpContext.Current.Session["MeetingDetails"].ToString().Split('#');
            //OwnerCode|OwnerName|OwnerContact|OpenType-Owner/PA|OpenCode|TimeValidation|Booking-A/NA|Cancellation-A/NA;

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
                    }

                    bar = bar + "<th>" + thisdate.Day.ToString().PadLeft(2, '0') + "-" + thisdate.ToString("MMM") + "</th>";

                    string ddmy = thisdate.Year + "-" + thisdate.Month.ToString().PadLeft(2, '0') + "-" + thisdate.Day.ToString().PadLeft(2, '0');
                    conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);

                    string q = "";
                    q = "Select DISTINCT TIME_FORMAT(SlotStart,'01/01/2017 %H:%i:%s') 'MyTimeFrom',TIME_FORMAT(SlotStart,'%h:%i %p') 'TimeFrom',TIME_FORMAT(SlotEnd,'%h:%i %p') 'TimeTill',MeetingSlotId from meeting_slots where OwnerCode='" + ss1[0] + "' And UserType in ('Student','Staff','External','All') And `Status`='Active'  And (FromDate<='" + ddmy + "' And '" + ddmy + "'<=ToDate);";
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
                        tts.SlotId = (dt.Rows[ss][3].ToString());
                        lst.Add(tts);
                    }
                }
            }
            bar = "<tr>" + bar + "</tr>";



            string myinner = "";
            if (lst.Count > 0)
            {

                string[] myslots = lst.OrderBy(p => p.MyTime).Select(p => p.SlotTime).Distinct().ToArray();
                foreach (string st in myslots)
                {
                    string[] arr = st.Split('-');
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
                                tool = "Already Booked"; 
                                //stat = dt_1.Rows[0]["UserType"] "Booked";
                                if (ss1[7] == "A" && (dt_1.Rows[0]["Status"].ToString() == "Pending" || dt_1.Rows[0]["Status"].ToString() == "Passed" || dt_1.Rows[0]["Status"].ToString() == "Approved"))
                                {
                                    if (dt_1.Rows[0]["Status"].ToString() == "Pending")
                                    {
                                        stat = "<a onclick=\"return MyLoadModalDiv('" + dt_1.Rows[0]["MeetingEntryId"].ToString() + "','" + ddmy + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "',1,1)\">" + dt_1.Rows[0]["UserType"].ToString().Replace("Staff", "Member") + "</a>";
                                    }
                                    else
                                    {
                                        if (ss1[3] == "Owner")
                                        {
                                            stat = "<a onclick=\"return MyLoadModalDiv('" + dt_1.Rows[0]["MeetingEntryId"].ToString() + "','" + ddmy + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "',0,1)\">" + dt_1.Rows[0]["UserType"].ToString().Replace("Staff", "Member") + "</a>";
                                        }
                                        else
                                        {
                                            stat = "<a onclick=\"return MyLoadModalDiv('" + dt_1.Rows[0]["MeetingEntryId"].ToString() + "','" + ddmy + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "',0,1)\">" + dt_1.Rows[0]["UserType"].ToString().Replace("Staff", "Member") + "</a>";
                                        }
                                    }
                                }
                                else
                                {
                                    stat = "<a onclick=\"return MyLoadModalDiv('" + dt_1.Rows[0]["MeetingEntryId"].ToString() + "','" + ddmy + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "',0,0)\">" + dt_1.Rows[0]["UserType"].ToString().Replace("Staff", "Member") + "</a>";
                                }

                                if (dt_1.Rows[0]["Status"].ToString() == "Approved" || dt_1.Rows[0]["Status"].ToString() == "Passed")
                                {
                                    cls = "turquoise";
                                    tool = "Already Approved & Not Performed Yet";
                                }

                                if (dt_1.Rows[0]["Status"].ToString() == "Performed")
                                {
                                    cls = "turquoise";
                                    tool = "Already Booked & Performed"; 
                                }
                                if (dt_1.Rows[0]["Status"].ToString() == "Pending")
                                {
                                    cls = "yellow";
                                    tool = "Already Booked & Not Passed Yet By P.A.";
                                }
                                if (dt_1.Rows[0]["Status"].ToString() == "Expired")
                                {
                                    cls = "red";
                                    tool = "Already Booked & Not Passed ..i.e Expired By System";
                                }  
                            }
                            else
                            {
                                string q = "";

                                {
                                    /*Check For Block*/


                                    q = "Select BlockReason,BlockType,MeetingBlockId  from meeting_block where MeetingSlotId=" + ss + " And OnDate='" + ddmy + "' And `Status`='Active'  And (OnDate='" + ddmy + "');";
                                    MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                                    DataTable dt = new DataTable();
                                    da.Fill(dt);

                                    if (dt.Rows.Count > 0)
                                    {
                                        if (thisdate < DateTime.Now.Date)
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
                                            if (dt.Rows[0][1].ToString() == "Holiday")
                                            {
                                                stat = "Holi.";
                                                cls = "orange";
                                                tool = dt.Rows[0][0].ToString();

                                                stat = "<a onclick=\"return MyLoadModalDiv2('" + dt.Rows[0]["MeetingBlockId"].ToString() + "','" + dt.Rows[0][0].ToString() + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "','Holiday')\">" + stat + "</a>";
                                            }
                                            else
                                            {
                                                stat = "Block";
                                                cls = "purple";
                                                tool = dt.Rows[0][0].ToString();
                                                stat = "<a onclick=\"return MyLoadModalDiv2('" + dt.Rows[0]["MeetingBlockId"].ToString() + "','" + dt.Rows[0][0].ToString() + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "','Blocked')\">" + stat + "</a>";
                                            }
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
                                                /*if (HttpContext.Current.Session["OpenByPA"].ToString() != "Yes")
                                                {
                                                    stat = "Today";
                                                    cls = "grey";
                                                    tool = "Today Booking Not Allowed";
                                                }
                                                else*/
                                                {
                                                    tool = "Available For Booking";
                                                    ss = lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Max(p => p.MyColor);
                                                    string ids = lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Max(p => p.SlotId);
                                                    //stat = "<a onclick=\"return MyLoadModalDiv('" + ids + "','" + ddmy + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "')\">Avail.</a>";
                                                    stat = "Avail.";
                                                    cls = "green";
                                                }
                                            }
                                            else
                                            {
                                                tool = "Available For Booking";
                                                ss = lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Max(p => p.MyColor);
                                                string ids = lst.Where(p => p.SlotDate == thisdate && p.SlotTime == st).Max(p => p.SlotId);
                                                //stat = "<a onclick=\"return MyLoadModalDiv('" + ids + "','" + ddmy + "','" + thisdate.ToString("dd MMMM, yyyy") + "','" + st + "')\">Avail.</a>";
                                                stat = "Avail.";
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
            if (Request.QueryString["QRT"] == null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");                
            }
            if (IsPostBack == false)
            {
                string[] arr = { "" };
                try
                {
                    string ss = Export.Decrypt(HttpUtility.HtmlDecode(Request.QueryString["QRT"].ToString()));
                    //string ss = "GLA115065|Neeraj Singh|8126193636|Owner|GLA115065|2017-08-30 16:00:00|NA|A|Neeraj Singh|Treasurer";
                    //OwnerCode|OwnerName|OwnerContact|OpenType-Owner/PA|OpenCode|TimeValidation|Booking-A/NA|Cancellation-A/NA|OpenByName|OwnerDesg;
                    arr = ss.Split('|');
                    HttpContext.Current.Session["MeetingDetails"] = ss.Replace("|", "#");

                }
                catch (Exception E)
                {
                    HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                }
                if (arr.Length != 10)
                {
                    HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
                }
                else
                {                    
                    //checkSlot(arr[5]);
                    load_details();
                }                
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
                        string sss = "insert into meeting_approval (ReferenceNo,`Session`,MeetingDate,MeetingId,UserType,UserId,UserRegNo,UserName,UserFather,UserCCode,UserCourse,UserBranch,UserSemester,UserYear,UserSection,UserContactNo,UserEmailId,MeetToId,MeetToName,RequestType,MeetingRemark,MeetingArea,EntryBy,EntryByName,EntryOn,EntryFrom,OTPId) ";
                        sss = sss + "Select '" + refno + "',`Session`,'" + HttpUtility.HtmlDecode(HttpContext.Current.Request.QueryString["MyCurrent"]) + "','" + HttpContext.Current.Request.QueryString["Step"].ToString() + "',UserType,UserId,UserRegNo,UserName,UserFather,UserCCode,UserCourse,UserBranch,UserSemester,UserYear,UserSection,UserContactNo,UserEmailId,MeetToId,MeetToName,RequestType,'" + myTI.ToTitleCase(det[1].ToLower()).Trim() + "','" + det[0] + "',EntryBy,EntryByName,now(),EntryFrom,OTPEntryId from meeting_request where OTPReferenceNo=" + HttpContext.Current.Session["TempRefNo"];
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
                    }
                    {
                        string sss = "update meeting_approval A, meeting_slots B set MeetingSlot=CAST(CONCAT(CAST(TIME_FORMAT(SlotStart,'%h:%i %p') as CHAR),' - ',CAST(TIME_FORMAT(SlotEnd,'%h:%i %p') AS CHAR)) as CHAR),MeetingStartOn=B.SlotStart,MeetingEndOn=B.SlotEnd,MeetingDuration=(TIME_TO_SEC(TIMEDIFF(SlotEnd,SlotStart))/60)+1,MeetToId=OwnerCode,MeetToName=OwnerName,MeetToDesgination=OwnerDesg,MeetToDepartment=OwnerDepart,MeetToContactNo=OwnerCno,MeetToEmail=OwnerEmail,PAId=PACode,A.PAName=B.PAName,A.PADepartment=B.PADepart,PAContactNo=PACno,PAEmailId=B.PAEmail,RecByCode=B.PACode,RecByName=B.PAName,RecByDesg='P.A.' where A.ReferenceNo=" + refno + " And A.MeetingId=B.MeetingSlotId";
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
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
        public static string AppReq()
        {

            if (HttpContext.Current.Session["MeetingDetails"] == null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();

            string q = "";
            if (HttpContext.Current.Request.QueryString["MyCurrent"] != null && HttpContext.Current.Request.QueryString["Step"] != null && HttpContext.Current.Session["MeetingDetails"] != null)
            {
                {
                    string[] det = HttpUtility.HtmlDecode(HttpContext.Current.Session["MeetingDetails"].ToString()).Split('#');

                    //OwnerCode|OwnerName|OwnerContact|OpenType-Owner/PA|OpenCode|TimeValidation|Booking-A/NA|Cancellation-A/NA|OpenByName|OwnerDesg;

                    string refno = "";
                    TextInfo myTI = new CultureInfo("en-US", false).TextInfo; ;
                    if (det[3] == "Owner")
                    {
                        string sss = "update meeting_approval  set RecByName=CONCAT(RecByName,' - By Pass'),RecDoneOn=now(),RecDoneFrom='" + HttpContext.Current.Request.UserHostAddress + "',RecStatus='Approved',`Status`='Approved',AppByCode='" + det[0] + "',AppByDesg='" + det[9] + "',AppByName='" + det[1] + "',AppDoneFrom='" + HttpContext.Current.Request.UserHostAddress + "',AppDoneOn=now(),AppStatus='Approved'  where MeetingEntryId=" + HttpContext.Current.Request.QueryString["Step"].ToString();
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
                    }
                    if (det[3] == "PA")
                    {
                        string sss = "update meeting_approval  set RecDoneOn=now(),RecDoneFrom='" + HttpContext.Current.Request.UserHostAddress + "',RecStatus='Approved',`Status`='Approved'  where MeetingEntryId=" + HttpContext.Current.Request.QueryString["Step"].ToString();
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
                    }                    
                    graphData = new OtherResult();
                    graphData.qsno = 1;
                    graphData.result = "Ok";
                    graphData.extra = "";
                    graphDataList.ListOfGraphData.Add(graphData);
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
        public static string OpenSlotReq()
        {

            if (HttpContext.Current.Session["MeetingDetails"] == null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();

            string q = "";
            if (HttpContext.Current.Request.QueryString["MyCurrent"] != null && HttpContext.Current.Request.QueryString["Step"] != null && HttpContext.Current.Session["MeetingDetails"] != null)
            {
                {
                    string[] det = HttpUtility.HtmlDecode(HttpContext.Current.Session["MeetingDetails"].ToString()).Split('#');

                    //OwnerCode|OwnerName|OwnerContact|OpenType-Owner/PA|OpenCode|TimeValidation|Booking-A/NA|Cancellation-A/NA|OpenByName|OwnerDesg;

                    string refno = "";
                    TextInfo myTI = new CultureInfo("en-US", false).TextInfo; ;
                    {
                        string sss = "update meeting_block  set `Status`='De-Active',DeletedBy='" + det[0] +"#"+ det[1] + "',DeletedFrom='" + HttpContext.Current.Request.UserHostAddress + "',DeletedOn=now()  where MeetingBlockId=" + HttpContext.Current.Request.QueryString["Step"].ToString();
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
                    }                    
                    graphData = new OtherResult();
                    graphData.qsno = 1;
                    graphData.result = "Ok";
                    graphData.extra = "";
                    graphDataList.ListOfGraphData.Add(graphData);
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
        public static string CanReq()
        {

            if (HttpContext.Current.Session["MeetingDetails"] == null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();

            string q = "";
            if (HttpContext.Current.Request.QueryString["MyCurrent"] != null && HttpContext.Current.Request.QueryString["Step"] != null && HttpContext.Current.Session["MeetingDetails"] != null && HttpContext.Current.Request.QueryString["MyType"] != null)
            {
                string extracol = "";
                string exxdata = "";
                if (HttpContext.Current.Request.QueryString["MyType"].ToString() == "1")
                {
                    exxdata = AutoBook(HttpContext.Current.Request.QueryString["Step"].ToString());
                }
                {

                    string sss = "Select if(AppByCode is not NULL,CAST(CONCAT(AppByName,' : ',CAST(DATE_FORMAT(AppDoneOn,'%d %b, %Y %h:%i %p') as CHAR)) as CHAR),CAST(CONCAT(RecByName,' : ',CAST(DATE_FORMAT(RecDoneOn,'%d %b, %Y %h:%i %p') as CHAR)) as CHAR)) from meeting_approval where `Status`='Approved' And MeetingEntryId=" + HttpContext.Current.Request.QueryString["Step"].ToString();
                    MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                    DataSet dt11 = new DataSet();
                    da11.Fill(dt11);
                    if (dt11.Tables[0].Rows.Count > 0)
                    {
                        extracol = ",ExtraData='" + dt11.Tables[0].Rows[0][0].ToString() + "'";
                    }
                }

                {
                    TextInfo myTI = new CultureInfo("en-US", false).TextInfo; ;
                    string pur = myTI.ToTitleCase(HttpUtility.HtmlDecode(HttpContext.Current.Request.QueryString["MyCurrent"]).ToLower());

                    string[] det = HttpUtility.HtmlDecode(HttpContext.Current.Session["MeetingDetails"].ToString()).Split('#');

                    //OwnerCode|OwnerName|OwnerContact|OpenType-Owner/PA|OpenCode|TimeValidation|Booking-A/NA|Cancellation-A/NA|OpenByName|OwnerDesg;

                    string refno = "";

                    if (det[3] == "Owner")
                    {
                        string sss = "update meeting_approval  set CancelBy='" + det[0] + "#" + det[1] + "'" + extracol + ",CancelFrom='" + HttpContext.Current.Request.UserHostAddress + "',CancelOn=now(),CancelReason='" + pur.Replace("\"", "\\\"").Replace("'", "\\'") + exxdata + "',RecByName=CONCAT(RecByName,' - By Pass'),RecDoneOn=now(),RecDoneFrom='" + HttpContext.Current.Request.UserHostAddress + "',RecStatus='Cancelled',`Status`='Cancelled',AppByCode='" + det[0] + "',AppByDesg='" + det[9] + "',AppByName='" + det[1] + "',AppDoneFrom='" + HttpContext.Current.Request.UserHostAddress + "',AppDoneOn=now(),AppStatus='Cancelled'  where MeetingEntryId=" + HttpContext.Current.Request.QueryString["Step"].ToString();
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
                    }
                    if (det[3] == "PA")
                    {
                        string sss = "update meeting_approval  set CancelBy=CONCAT(RecByCode,'#',RecByName)" + extracol + ",CancelFrom='" + HttpContext.Current.Request.UserHostAddress + "',CancelOn=now(),CancelReason='" + pur.Replace("\"", "\\\"").Replace("'", "\\'") + exxdata + "',RecDoneOn=now(),RecDoneFrom='" + HttpContext.Current.Request.UserHostAddress + "',RecStatus='Cancelled',`Status`='Cancelled'  where MeetingEntryId=" + HttpContext.Current.Request.QueryString["Step"].ToString();
                        MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataSet dt11 = new DataSet();
                        da11.Fill(dt11);
                    }
                    graphData = new OtherResult();
                    graphData.qsno = 1;
                    graphData.result = "Ok";
                    graphData.extra = "";
                    graphDataList.ListOfGraphData.Add(graphData);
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

        public static string AutoBook(string meetid)
        {
            string bookon = " [ Not Found Similar Slot To Auto-Book Next Slot]";

            string sss = "Select MeetingId,DATE_FORMAT(MeetingDate,'%m/%d/%Y') 'F',DATE_FORMAT(B.ToDate,'%m/%d/%Y') 'T' from meeting_approval A, meeting_slots B where MeetingEntryId="+meetid+" And A.MeetingId=B.MeetingSlotId";
            MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
            DataSet dt11 = new DataSet();
            da11.Fill(dt11);
            if (dt11.Tables[0].Rows.Count > 0)
            {
                DateTime thisdate = Convert.ToDateTime(dt11.Tables[0].Rows[0][1].ToString());
                DateTime tilldate = Convert.ToDateTime(dt11.Tables[0].Rows[0][2].ToString());

                for (; thisdate <= tilldate; thisdate = thisdate.AddDays(1))
                {
                    string ddmy = thisdate.Year + "-" + thisdate.Month.ToString().PadLeft(2, '0') + "-" + thisdate.Day.ToString().PadLeft(2, '0');

                    string qq = "Select * from meeting_approval where `Status` not in ('Deleted','Cancelled') And MeetingDate='" + ddmy + "' And MeetingId=" + dt11.Tables[0].Rows[0][0].ToString() + "";
                    MySqlDataAdapter da_1 = new MySqlDataAdapter(qq, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                    DataTable dt_1 = new DataTable();
                    da_1.Fill(dt_1);
                    if (dt_1.Rows.Count <= 0)
                    {
                        qq = "Select BlockReason,BlockType,MeetingBlockId  from meeting_block where MeetingSlotId=" + dt11.Tables[0].Rows[0][0].ToString() + " And OnDate='" + ddmy + "' And `Status`='Active'  And (OnDate='" + ddmy + "');";
                        MySqlDataAdapter da = new MySqlDataAdapter(qq, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count <= 0)
                        {
                            string refno = "";
                            TextInfo myTI = new CultureInfo("en-US", false).TextInfo; ;

                            {
                                sss = "Select CAST(IFNULL((MAX(ReferenceNo)+1),CONCAT(CAST(DATE_FORMAT(now(),'%y%m%d') as CHAR),'0001')) as CHAR) 'RefNo' from meeting_approval where DATE(EntryOn)=DATE(now()) ";
                                MySqlDataAdapter daref = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                                DataSet dtref = new DataSet();
                                daref.Fill(dtref);
                                refno = dtref.Tables[0].Rows[0][0].ToString();
                            }
                            {
                                sss = "insert into meeting_approval (ReferenceNo,`Session`,MeetingDate,MeetingId,MeetingSlot,MeetingStartOn,MeetingEndOn,MeetingDuration,UserType,UserId,UserRegNo,UserName,UserFather,UserCCode,UserCourse,UserBranch,UserSemester,UserYear,UserSection,UserContactNo,UserEmailId,MeetToId,MeetToName,MeetToDesgination,MeetToDepartment,MeetToContactNo,MeetToEmail,PAId,PAName,PADepartment,PAContactNo,PAEmailId,`Status`,RequestType,RecByCode,RecByName,RecByDesg,RecStatus,RecDoneOn,RecDoneFrom,MeetingRemark,MeetingArea,EntryBy,EntryByName,EntryOn,EntryFrom,RequestSMS,CancelledSMS,OTPId,ExtraData) Select '" + refno + "' as ReferenceNo,`Session`,'" + ddmy + "',MeetingId,MeetingSlot,MeetingStartOn,MeetingEndOn,MeetingDuration,UserType,UserId,UserRegNo,UserName,UserFather,UserCCode,UserCourse,UserBranch,UserSemester,UserYear,UserSection,UserContactNo,UserEmailId,MeetToId,MeetToName,MeetToDesgination,MeetToDepartment,MeetToContactNo,MeetToEmail,PAId,PAName,PADepartment,PAContactNo,PAEmailId,`Status`,RequestType,RecByCode,RecByName,RecByDesg,RecStatus,now() as 'RecDoneOn','" + HttpContext.Current.Request.UserHostAddress + "' as 'RecDoneFrom',CONCAT(MeetingRemark,' [Re-Scheduled From :',CAST(DATE_FORMAT(MeetingDate,'%d %b %Y') as CHAR),' & Ref. No. : ',CAST(ReferenceNo as CHAR),'] ')  as 'MeetingRemark',MeetingArea,EntryBy,EntryByName,now() as 'EntryOn','" + HttpContext.Current.Request.UserHostAddress + "',1 as 'RequestSMS',1 as 'CancelledSMS',OTPId,ExtraData from meeting_approval where MeetingEntryId=" + meetid;
                                MySqlDataAdapter daref = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                                DataSet dtref = new DataSet();
                                daref.Fill(dtref);

                                bookon = " [Re-Scheduled On : " + thisdate.Day.ToString().PadLeft(2, '0') + "." + thisdate.Month.ToString().PadLeft(2, '0') + "." + thisdate.Year + " & Reference No. : " + refno + " ] ";
                                break;
                            }
                        }
                    }
                }
            }
            return bookon;
        }
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string GetStatistics()
        {
            /*
            if (HttpContext.Current.Session["MeetingDetails"] == null )
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }*/
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();

            string q = "";
            if (HttpContext.Current.Request.QueryString["MyCurrent"] != null && HttpContext.Current.Request.QueryString["Step"] != null && HttpContext.Current.Session["MeetingDetails"] != null)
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

        

        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string GetBookDetails()
        {
            /*
            if (HttpContext.Current.Session["MeetingDetails"] == null )
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }*/
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();

            string q = "";
            if (HttpContext.Current.Request.QueryString["MyCurrent"] != null && HttpContext.Current.Request.QueryString["Step"] != null && HttpContext.Current.Session["MeetingDetails"] != null)
            {
                if (HttpContext.Current.Request.QueryString["MyCurrent"].Length > 0 && HttpContext.Current.Session["MyTodayHide"].ToString().Length > 0)
                {
                    string sss = "Select RequestType,SUBSTRING_INDEX(CancelBy,'#',-1) as 'CBy',CancelReason as 'CR',DATE_FORMAT(CancelOn,'%d %b, %y %h:%i %p') 'CO',UserFather,UserContactNo,UserEmailId,UserType,UserCourse,UserBranch,UserSemester,IF(LENGTH(UserSection)>0,CONCAT(', Sec - ',UserSection),'') 'Sec',UserName,UserContactNo,DATE_FORMAT(MeetingDate,'%d %b, %y') 'FromDate',MeetingSlot,MeetingArea,MeetingRemark,DATE_FORMAT(EntryOn,'%d %b, %y %h:%i %p') 'AppDate',RecByCode,RecStatus,RecByName,IFNULL(DATE_FORMAT(RecDoneOn,'%d %b'),'NA') 'RecOn',AppByCode,AppStatus,AppByName,IFNULL(DATE_FORMAT(AppDoneOn,'%d %b'),'NA') 'AppOn',MeetToName,MeetToDesgination,PAName,PAContactNo,if(`Status` in ('Expired','Cancelled','Expired'),CONCAT(`Status`,' By : ',SUBSTRING_INDEX(CancelBy,'#',-1),'<br/>',CancelReason),'') 'CancelReason',IF(MeetingDate=DATE(now()),1,0) 'Td',`Status`,IF(MeetingFeedbackSubmitOn is not NULL,MeetingFeedback,'Not Avaiable') 'Feedback',IFNULL(DATE_FORMAT(MeetingFeedbackSubmitOn,'%d %b, %Y %h:%i %p'),'NA') 'FeedOn' from meeting_approval where MeetingEntryId=" + HttpContext.Current.Request.QueryString["Step"].ToString() + " And `Status`!='Deleted'  ORDER BY MeetingDate desc,MeetingStartOn DESC;";
                    MySqlDataAdapter da11 = new MySqlDataAdapter(sss, new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString));
                    DataSet dt11 = new DataSet();
                    da11.Fill(dt11);


                    string htm = "<li><span>Date</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["FromDate"] + "</li>";
                    htm = htm + "<li><span>Time</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["MeetingSlot"] + "</li>";
                    htm = htm + "<li><span>Name</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["UserName"] + "( " + dt11.Tables[0].Rows[0]["UserType"].ToString().Replace("Staff","Member") + " )" + "</li>";
                    if (dt11.Tables[0].Rows[0]["UserType"].ToString() == "Student")
                    {
                        htm = htm + "<li><span>Father</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["UserFather"] + "</li>";
                        htm = htm + "<li><span>Course</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["UserBranch"] + " ( Sem - " + dt11.Tables[0].Rows[0]["UserSemester"] + "" + dt11.Tables[0].Rows[0]["Sec"] + " ) " + "</li>";
                    }
                    else
                    {
                        htm = htm + "<li><span>Depart.</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["UserCourse"] + "</li>";
                        htm = htm + "<li><span>Desg.</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["UserBranch"] + " ( " + dt11.Tables[0].Rows[0]["UserSemester"] + " ) " + "</li>";
                    }
                    htm = htm + "<li><span>Mob. No.</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["UserContactNo"] + "</li>";
                    htm = htm + "<li><span>Email-ID</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["UserEmailId"] + "</li>";

                    htm = htm + "<li><span>Req. On.</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["AppDate"] + " ( " + dt11.Tables[0].Rows[0]["RequestType"] + " )" + "</li>";
                    htm = htm + "<li><span>Purpose</span><span class=\"sepra\">:</span>" + dt11.Tables[0].Rows[0]["MeetingRemark"] + "</li>";

                    if (dt11.Tables[0].Rows[0]["Status"].ToString() == "Passed" || dt11.Tables[0].Rows[0]["Status"].ToString() == "Approved" || dt11.Tables[0].Rows[0]["Status"].ToString() == "Performed")
                    {
                        htm = htm + "<li><span>Status</span><span class=\"sepra\">:</span><font style=\"color:green;\">" + dt11.Tables[0].Rows[0]["Status"] + "</font></li>";
                        htm = htm + "<li><span>Pass On</span><span class=\"sepra\">:</span><font style=\"color:green;\">" + dt11.Tables[0].Rows[0]["RecByName"] + " ( " + dt11.Tables[0].Rows[0]["RecOn"] + " ) - " + dt11.Tables[0].Rows[0]["PAContactNo"] + "</font></li>";
                        if (dt11.Tables[0].Rows[0]["FeedOn"].ToString().Length > 0)
                        {
                            htm = htm + "<li><span>Feedback</span><span class=\"sepra\">:</span><font style=\"color:green;\">" + dt11.Tables[0].Rows[0]["Feedback"] + " ( " + dt11.Tables[0].Rows[0]["FeedOn"] + " ) " + "</font></li>";
                        }
                        else
                        {
                            htm = htm + "<li><span>Feedback</span><span class=\"sepra\">:</span><font style=\"color:red;\">Not Given Yet</font></li>";
                        }
                    }
                    else
                    {
                        if (dt11.Tables[0].Rows[0]["Status"].ToString() == "Expired" || dt11.Tables[0].Rows[0]["Status"].ToString() == "Cancelled" )
                        {
                            htm = htm + "<li><span>Status</span><span class=\"sepra\">:</span><font style=\"color:red;\">" + dt11.Tables[0].Rows[0]["Status"] + "</font></li>";
                            htm = htm + "<li><span>Cancel By</span><span class=\"sepra\">:</span><font style=\"color:red;\">" + dt11.Tables[0].Rows[0]["CBy"] + " on " + dt11.Tables[0].Rows[0]["CO"] + " ( " + dt11.Tables[0].Rows[0]["CR"] + " ) </font></li>";
                        }
                        else
                        {
                            htm = htm + "<li><span>Status</span><span class=\"sepra\">:</span><font style=\"color:blue;\">" + dt11.Tables[0].Rows[0]["Status"] + "</font></li>";
                            htm = htm + "<li><span>Pass By</span><span class=\"sepra\">:</span><font style=\"color:blue;\">" + dt11.Tables[0].Rows[0]["RecByName"] + " ( Not Yet ) - " + dt11.Tables[0].Rows[0]["PAContactNo"] + "</font></li>";
                        }
                    }

                    if (htm.Length > 0)
                    {
                        string[] sm = HttpContext.Current.Request.QueryString["MyCurrent"].ToString().Split('_');
                        if (sm[1] == "1" && sm[0] == "1") //Can
                        {
                            htm = htm + "<li style='text-align:right;'><input type=\"button\" class=\"button button-small resetbtn\" style=\" margin:0px; \" value=\"Cancel Meeting\" id=\"c_btn\" name=\"c_btn\"  onclick=\"javascript:CancelBooking('0'); return false;\"/>&nbsp;&nbsp;<li  style='text-align:right;'><input type=\"button\" class=\"button button-small\" style=\" margin:0px; \" value=\"Cancel & Auto-Book Next\" id=\"c_b_btn\" name=\"c_btn\"  onclick=\"javascript:CancelBooking('1'); return false;\"/>&nbsp;&nbsp;&nbsp;<input type=\"button\" class=\"button button-small\" style=\" margin:0px; \" value=\"Approve Meeting\" id=\"a_btn\" name=\"a_btn\"  onclick=\"javascript:ApproveBooking(); return false;\"/></li>";
                        }
                        else
                        {
                            if (sm[0] == "1") //App
                            {
                                htm = htm + "<li style='text-align:right;'><input type=\"button\" class=\"button button-small\" style=\" margin:0px; \" value=\"Approve Meeting\" id=\"a_btn\" name=\"a_btn\"  onclick=\"javascript:ApproveBooking(); return false;\"/></li>";
                            }
                            if (sm[1] == "1") //Can
                            {
                                htm = htm + "<li  style='text-align:right;'><input type=\"button\" class=\"button button-small\" style=\" margin:0px; \" value=\"Cancel & Auto-Book Next\" id=\"c_b_btn\" name=\"c_btn\"  onclick=\"javascript:CancelBooking('1'); return false;\"/>&nbsp;&nbsp;&nbsp;";
                                htm = htm + "<input type=\"button\" class=\"button button-small resetbtn\" style=\" margin:0px; \" value=\"Cancel Meeting\" id=\"c_btn\" name=\"c_btn\"  onclick=\"javascript:CancelBooking('0'); return false;\"/></li>";
                            }
                        }                        
                    }

                    graphData = new OtherResult();
                    graphData.qsno = 1;
                    graphData.result = htm;
                    graphData.extra = "1";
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
    }
}