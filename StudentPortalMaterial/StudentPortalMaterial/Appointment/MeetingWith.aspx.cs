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
    public partial class MeetingWith : System.Web.UI.Page
    {
        MySqlConnection conLinq;

        protected void load_details()
        {
            string[] ss = HttpContext.Current.Session["BookUserDetails"].ToString().Split('#');
            //"Type=0#Id=1#Rno/RegNo-2#Name-3#Father-4#CCode/Depart-5#Course/Depart-6#Branch/Desg-7#Sem/StaffType-8#Yr-9#Sec-10#MobNo-11#Email-12#Gen-13";
            string htm ="";
            if (ss[0] == "Student")
            {
                htm = "<li><span>Your Name</span><span class=\"sepra\">:</span>" + ss[3] + "</li><li><span>Reg No.</span><span class=\"sepra\">:</span>" + ss[2] + "</li><li><span>Course</span><span class=\"sepra\">:</span>" + ss[7] + " ( Sem : " + ss[8] + " )</li><li><span>Mobile No.</span><span class=\"sepra\">:</span>" + ss[11] + "</li><li ><span>Email-Id</span><span class=\"sepra\">:</span>" + ss[12] + "</li>";
            }
            else
            {
                htm = "<li><span>Your Name</span><span class=\"sepra\">:</span>" + ss[3] + "</li><li><span>Code </span><span class=\"sepra\">:</span>" + ss[2] + "</li><li><span>Depart. </span><span class=\"sepra\">:</span>" + ss[6] + "</li><li><span>Desg. </span><span class=\"sepra\">:</span>" + ss[7] + "</li><li><span>Mobile No.</span><span class=\"sepra\">:</span>" + ss[11] + "</li><li ><span>Email-Id</span><span class=\"sepra\">:</span>" + ss[12] + "</li>";
            }

            mydetail.InnerHtml = htm;
            load_persons(ss[0]);
        }

        protected void load_persons(string cat)
        {
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);
            string q = "";
            DataTable dtl = new DataTable();
            q = "Select DISTINCT OwnerCode 'Value',CAST(CONCAT(OwnerName ,' [ ',OwnerDesg,' ]') as CHAR) 'Text' from meeting_slots where `Status`='Active' And UserType in ('" + cat + "','All')";
            MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DataRow DR = dt.NewRow();
            DR[0] = "";
            DR[1] = "Select Meeting With";
            dt.Rows.InsertAt(DR, 0);

            state.DataSource = dt;
            state.DataTextField = "Text";
            state.DataValueField = "Value";
            state.DataBind();
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["BookUserDetails"] == null || HttpContext.Current.Session["TempRefNo"] == null)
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

        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string ProcessWith()
        {

            if (HttpContext.Current.Session["BookUserDetails"] == null || HttpContext.Current.Session["TempRefNo"] == null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            OtherResult graphData = null;
            MyResultList graphDataList = new MyResultList();
            graphDataList.ListOfGraphData = new List<OtherResult>();


            string[] ss = HttpContext.Current.Session["BookUserDetails"].ToString().Split('#');
            //"Type=0#Id=1#Rno/RegNo-2#Name-3#Father-4#CCode/Depart-5#Course/Depart-6#Branch/Desg-7#Sem/StaffType-8#Yr-9#Sec-10#MobNo-11#Email-12#Gen-13";

            string q = "";
            if (HttpContext.Current.Session["BookUserDetails"] != null && HttpContext.Current.Session["TempRefNo"] != null)
            {
                bool res = Export.MeetingWithRequest(HttpContext.Current.Session["TempRefNo"].ToString(), HttpContext.Current.Request.QueryString["CT"].ToString());
                string fr = "";
                if (res == true)
                {                    
                    HttpContext.Current.Session["BookFor"] = HttpContext.Current.Request.QueryString["CT"];
                    fr = "Ok:MeetingOn.aspx";
                }
                else
                {                    
                    fr = "Sorry! Error During Meeting Schedule Updation...Please Try Again...";
                }

                graphData = new OtherResult();
                graphData.qsno = 1;
                graphData.result = fr;
                graphData.extra = "1";
                graphDataList.ListOfGraphData.Add(graphData);
            }
            else
            {
                graphData = new OtherResult();
                graphData.qsno = 1;
                graphData.result = "Sorry! Your Session Has Been Expired ...Please Start Your Process Again...";
                graphData.extra = "1";
                graphDataList.ListOfGraphData.Add(graphData);
            }
            var jsonSerializer = new JavaScriptSerializer();
            string data = jsonSerializer.Serialize(graphDataList.ListOfGraphData);
            return data;
        }

    }
}