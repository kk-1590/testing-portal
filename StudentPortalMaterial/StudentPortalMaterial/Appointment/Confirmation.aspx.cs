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


namespace WebApplication2.Appointment
{
    public partial class Confirmation : System.Web.UI.Page
    {
        MySqlConnection conLinq;

        protected void load_details(string refno)
        {
            string[] ss = HttpContext.Current.Session["BookUserDetails"].ToString().Split('#');
            //"Type=0#Id=1#Rno/RegNo-2#Name-3#Father-4#CCode/Depart-5#Course/Depart-6#Branch/Desg-7#Sem/StaffType-8#Yr-9#Sec-10#MobNo-11#Email-12#Gen-13";
            string htm = "<li><span>Your Name</span><span class=\"sepra\">:</span>" + ss[3] + "</li><li><span>Mobile No.</span><span class=\"sepra\">:</span>" + ss[11] + "</li>";

            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Diary"].ConnectionString);
            string q = "";

            mydetail.InnerHtml = htm;
            ReqType.Text = "Member";
            if (ss[0] != "External")
            {
                Label2.Text = "You can also check this meeting status from your account.";
            }
            q = "Select MeetToId,MeetToName,MeetToContactNo,DATE_FORMAT(MeetingDate,'%D %M, %Y') 'OnDate',MeetingSlot,MeetingDuration,MeetingRemark from meeting_approval  where ReferenceNo=" + refno;
            MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
            DataTable dt = new DataTable();
            da.Fill(dt);


            htm = "<li><span>Name</span><span class=\"sepra\">:</span>" + dt.Rows[0][1].ToString() + "</li><li><span>Mobile No.</span><span class=\"sepra\">:</span>" + dt.Rows[0][2].ToString() + "</li>";

            withdetail.InnerHtml = htm;
            Label1.Text = refno;
            MeetingDetail.Text = "Date : " + dt.Rows[0]["OnDate"].ToString() + " ( " + dt.Rows[0]["MeetingSlot"].ToString() + " ) for `" + dt.Rows[0]["MeetingRemark"].ToString() + "`";

        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["BookRefNo"] == null)
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }

            if (IsPostBack == false)
            {
                HttpContext.Current.Session["BookFor"] = null;
                HttpContext.Current.Session["BookByCode"] = null;
                HttpContext.Current.Session["BookType"] = null;
                load_details(HttpContext.Current.Session["BookRefNo"].ToString());
            }
        }
    }
}