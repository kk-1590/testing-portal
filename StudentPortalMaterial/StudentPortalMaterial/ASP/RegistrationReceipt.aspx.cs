using MySql.Data.MySqlClient;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentPortalMaterial.ASP
{
    public partial class RegistrationReceipt : System.Web.UI.Page
    {
        MySqlConnection conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
        


        protected void load_report()
        {
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            string full = ViewState["Student_Report_Type"].ToString();
            int cnt = 0;
            string typ = "", rgno = "";
            for (int i = 0; i < full.Length; i++)
            {
                if (full[i].ToString() == "#")
                {
                    cnt++;
                    continue;
                }
                if (cnt == 0) typ = typ + full[i].ToString();
                else
                {
                    rgno = rgno + full[i].ToString();
                }
            }
            Export.CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", rgno);
            if (CBC.Found)
            {


                
                string query;
                {
                    Label1.Text = "Univ. Roll No.";
                    Label2.Text = "Student Details";
                    query = "select *,Trim(Concat(if(Corr_HNO !='',Corr_HNO,''),if(Corr_Area!='',CONCAT(', ',Corr_Area),''),if(Corr_Post!='',CONCAT(', ',Corr_Post),''),if(Corr_District!='',CONCAT(', ',Corr_District),''),if(Corr_State!='',CONCAT(', ',Corr_State),''),if(Corr_Pin!='',CONCAT('-',Corr_Pin),''),if(Corr_Country!='',CONCAT(', ',Corr_Country),''))) as 'Corr Address',Trim(Concat(if(Per_HNO !='',Per_HNO,''),if(Per_Area!='',CONCAT(', ',Per_Area),''),if(Per_Post!='',CONCAT(', ',Per_Post),''),if(Per_District!='',CONCAT(', ',Per_District),''),if(Per_State!='',CONCAT(', ',Per_State),''),if(Per_Pin!='',CONCAT('-',Per_Pin),''),if(Per_Country!='',CONCAT(', ',Per_Country),''))) As 'Per Address' from student_master where Student_ID = '" + rgno + "'";
                    MySqlCommand cmd = new MySqlCommand(query, conLinq);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);





                    MySqlDataAdapter dae = new MySqlDataAdapter("select University_Roll_No from glauexam.student_master_exam where Student_ID = '" + dt.Rows[0][0].ToString() + "'", conLinq);
                    DataTable dte = new DataTable();
                    dae.Fill(dte);

                    if (dte.Rows.Count > 0)
                    {
                        BindImage(dte.Rows[0][0].ToString());


                        cmb_reg.Text = dte.Rows[0][0].ToString();
                        string qq = "select B.Name from glauexam.student_master_exam A, glauexam.student_master_hindi B where A.University_Roll_No=B.University_Roll_No And A.University_Roll_No = '" + dte.Rows[0][0].ToString() + "'";
                        MySqlDataAdapter daex1 = new MySqlDataAdapter(qq, conLinq);
                        DataSet dtex1 = new DataSet();
                        daex1.Fill(dtex1);

                        if (dtex1.Tables[0].Rows.Count > 0)
                        {
                            txt_fname_in_hindi.Text = dtex1.Tables[0].Rows[0][0].ToString();
                        }
                        else
                        {
                            txt_fname_in_hindi.Text = "----";
                        }
                    }
                    else
                    {
                        cmb_reg.Text = "----";
                    }
                    //cmb_session.Text = dt.Rows[0][1].ToString();
                    lst_nature_prg.Text = dt.Rows[0][2].ToString();
                    cmb_course.Text = dt.Rows[0][3].ToString();
                    if (dt.Rows[0][4].ToString().Trim() != "") cmb_course.Text = cmb_course.Text + " ( " + dt.Rows[0][4].ToString() + " ) ";
                    txt_fname.Text = textInfo.ToTitleCase(dt.Rows[0][5].ToString().ToLower());
                    gender.Text = textInfo.ToTitleCase(dt.Rows[0][8].ToString().ToLower());

                    if (dt.Rows[0][9].ToString().Trim().Length > 0)
                    {
                        DateTime DatePicker1 = Convert.ToDateTime(dt.Rows[0][9].ToString());
                        string y = DatePicker1.Year.ToString(), m = DatePicker1.Month.ToString(), d = DatePicker1.Day.ToString();
                        if (m.Length == 1) m.PadLeft(2, '0');
                        if (d.Length == 1) d.PadLeft(2, '0');
                        txt_dob.Text = d + "/" + m + "/" + y;
                    }
                    if (dt.Rows[0][10].ToString() == "Other")
                        lst_category1.Text = textInfo.ToTitleCase(dt.Rows[0][11].ToString().ToLower()).ToUpper();
                    else
                    {
                        lst_category1.Text = textInfo.ToTitleCase(dt.Rows[0][10].ToString().ToLower()).ToUpper();
                    }

                    txt_fathersname.Text = textInfo.ToTitleCase(dt.Rows[0][12].ToString().ToLower());
                    txt_mother_name.Text = textInfo.ToTitleCase(dt.Rows[0][15].ToString().ToLower());


                    txt_mob_student0.Text = dt.Rows[0][26].ToString();
                    txt_mob_father.Text = dt.Rows[0][27].ToString();


                    txt_corr_add.Text = textInfo.ToTitleCase(dt.Rows[0]["Corr Address"].ToString().ToLower());
                    txt_corr_add0.Text = textInfo.ToTitleCase(dt.Rows[0]["Per Address"].ToString().ToLower());




                    MySqlDataAdapter da2sec = new MySqlDataAdapter("Select Section_ID,Roll_No From section_master where Student_ID='" + rgno + "'", conLinq);
                    DataTable dt2sec = new DataTable();
                    da2sec.Fill(dt2sec);
                    if (dt2sec.Rows.Count > 0)
                    {
                        string[] sec = dt2sec.Rows[0][0].ToString().Split('#');
                        section.Text = sec[2] + "-" + dt2sec.Rows[0][1].ToString();
                    }
                    else
                    {
                        section.Text = "Not Alloted Yet";
                    }

                    high_board.Text = dt.Rows[0]["High_Board"].ToString();
                    high_year.Text = dt.Rows[0]["High_Year"].ToString();
                    high_per.Text = dt.Rows[0]["High_Per"].ToString();

                    inter_board.Text = dt.Rows[0]["Inter_Board"].ToString();
                    inter_year.Text = dt.Rows[0]["Inter_Year"].ToString();
                    inter_per.Text = dt.Rows[0]["Inter_Per"].ToString();

                    grad_board.Text = dt.Rows[0]["Grad_Board"].ToString();
                    grad_year.Text = dt.Rows[0]["Grad_Year"].ToString();
                    grad_per.Text = dt.Rows[0]["Grad_Per"].ToString();

                    email.Text = dt.Rows[0]["Sub_Category"].ToString();


                    cmb_session.Text = CBC.StudentSession;
                    cmb_sem.Text = CBC.Semester;


                    MySqlDataAdapter dae11 = new MySqlDataAdapter("select DATE_FORMAT(RegisterOn,'%M %d,%Y') as 'regdt',DATE_FORMAT(ApprovedOn,'%M %d,%Y') as 'appdt',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'AppBy' from student_payment_details where Student_ID = '" + dt.Rows[0][0].ToString() + "' And Semester='" + cmb_sem.Text + "' And Session='" + cmb_session.Text + "'", conLinq);
                    DataTable dte11 = new DataTable();
                    dae11.Fill(dte11);
                    if (dte11.Rows.Count > 0)
                    {
                        if (dte11.Rows[0]["regdt"].ToString().Trim() != "")
                        {
                            Label7.Text = "Registered On " + dte11.Rows[0]["regdt"].ToString();
                        }
                        if (dte11.Rows[0]["appdt"].ToString().Trim() != "")
                        {
                            Label8.Text = "Approved On " + dte11.Rows[0]["appdt"].ToString() + " By " + dte11.Rows[0]["AppBy"].ToString();
                            ApprovedBy.Text = "( " + dte11.Rows[0]["AppBy"].ToString() + " )";
                        }
                        else
                        {
                            ApprovedBy.Text = "Not Approved";
                            Label8.BackColor = System.Drawing.Color.Red;
                            Label8.ForeColor = System.Drawing.Color.White;
                        }
                        load_dues(dt.Rows[0][0].ToString());
                    }
                    else
                    {
                        ApprovedBy.Text = "Not Approved";
                        Label8.BackColor = System.Drawing.Color.Red;
                        Label8.ForeColor = System.Drawing.Color.White;
                    }
                }
            }
            else
            {
                form1.Visible = false;
            }
        }

        protected void load_dues(string id)
        {
            Export.CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", id);
            MySqlDataAdapter dae1111 = new MySqlDataAdapter("(select 'SNO','Academic' as 'Dues Type',ModiAcad 'Dues (Sem Wise)',if(AcadPermission is NULL or AcadPermission= '','--',AcadPermission) 'Per. Amt.',if(AcadPermissionBy is NULL or AcadPermissionBy= '','--',AcadPermissionBy) 'Per. By',if(IFNULL(AcadPermissionUpto,'')= '','--',DATE_FORMAT(AcadPermissionUpto,'%b %d')) 'Per. Upto',if(AcadBal=0,'Clear','Temp. Clear') 'Status' from student_payment_details  where Student_ID='" + id + "' And `Session`='" + CBC.StudentSession + "' And Semester='" + CBC.Semester + "') UNION (select 'SNO','Hostel' as 'Dues Type',ModiHost 'Dues (Sem Wise)',if(HostPermission is NULL or HostPermission= '','--',HostPermission) 'Per. Amt.',if(HostPermissionBy is NULL or HostPermissionBy= '','--',HostPermissionBy) 'Per. By',if(IFNULL(HostPermissionUpto,'')= '','--',DATE_FORMAT(HostPermissionUpto,'%b %d')) 'Per. Upto',if(HostBal=0,'Clear','Temp. Clear') 'Status' from student_payment_details  where Student_ID='" + id + "' And `Session`='" + CBC.StudentSession + "' And Semester='" + CBC.Semester + "') UNION (select 'SNO','Mess' as 'Dues Type',ModiMess 'Dues (Sem Wise)',if(MessPermission is NULL or MessPermission= '','--',MessPermission) 'Per. Amt.',if(MessPermissionBy is NULL or MessPermissionBy= '','--',MessPermissionBy) 'Per. By',if(IFNULL(MessPermissionUpto,'')= '','--',DATE_FORMAT(MessPermissionUpto,'%b %d')) 'Per. Upto',if(MessBal=0,'Clear','Temp. Clear') 'Status' from student_payment_details  where Student_ID='" + id + "' And `Session`='" + CBC.StudentSession + "' And Semester='" + CBC.Semester + "') UNION (select 'SNO','Bus' as 'Dues Type',ModiBus 'Dues (Sem Wise)',if(BusPermission is NULL or BusPermission= '','--',BusPermission) 'Per. Amt.',if(BusPermissionBy is NULL or BusPermissionBy= '','--',BusPermissionBy) 'Per. By',if(IFNULL(BusPermissionUpto,'')= '','--',DATE_FORMAT(BusPermissionUpto,'%b %d')) 'Per. Upto',if(BusBal=0,'Clear','Temp. Clear') 'Status' from student_payment_details  where Student_ID='" + id + "' And `Session`='" + CBC.StudentSession + "' And Semester='" + CBC.Semester + "')", conLinq);
            DataTable dte1111 = new DataTable();
            dae1111.Fill(dte1111);

            GridView3.DataSource = dte1111;
            GridView3.DataBind();
            for (int k = 0; k < GridView3.Rows.Count; k++)
            {
                GridView3.Rows[k].Cells[0].Text = (k + 1).ToString() + ".";
            }
        }

        private void BindImage(string rno)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("Photo", typeof(string)));
            DataRow dr;
            int i = 0;
            //fetching files from savedImages folder
            try
            {
                string baseurl = "glau.com:8080";
                DataTable baseurltab = HttpContext.Current.Session["Base"] as DataTable;
                DataRow[] DR = baseurltab.Select("Tag = 'BaseUrlExamPhoto'");
                if (DR.Length > 0)
                {
                    baseurl = DR[0][1].ToString();
                }
                dr = dt.NewRow();
                dt.Rows.Add(dr);
                dr["Photo"] = @"" + baseurl + "/" + rno + ".jpg";
            }
            catch
            {
                dr = dt.NewRow();
                dt.Rows.Add(dr);
                dr["Photo"] = "images/NoPhoto.png";
            }
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {
                if (Request.QueryString["Neeraj_ID"] == null)
                {

                    if (Request.QueryString["MyKey"] == null || Request.QueryString["MyKey"].Length <= 0)
                    {
                        Response.Redirect("/Main/Index");
                    }

                    try
                    {
                        string ss = Export.Decrypt(Request.QueryString["MyKey"].ToString());
                        string[] splt = ss.Split('#');
                        if (splt.Length != 2)
                        {
                            Response.Redirect("/Main/Index");
                        }

                        Session["Student_ID"] = splt[0];
                        Session["Student_RNO"] = splt[1];
                        Session["Student_Report_Type"] = "Main#" + splt[0];
                    }
                    catch (Exception E)
                    {
                        Response.Redirect("/Main/Index");
                    }

                    if (Session["Student_Report_Type"] != null)
                    {
                        //ViewState["Student_Report_Type"] = "Temp#15002013";
                        ViewState["Student_Report_Type"] = Session["Student_Report_Type"].ToString();
                        Session["Student_Report_Type"] = null;
                        load_report();
                        Session["Print"] = "Yes";
                    }
                    else
                    {
                        string ss = Session["Home"].ToString();
                        Session["Student_Report_Type"] = null;
                        Session["User_ID_Admission"] = null;
                        Session.Abandon();
                        Session.Clear();
                        Session.RemoveAll();
                        this.Dispose();
                        //Response.Redirect("AttendanceHome.aspx");
                        Response.Redirect("/Main/Index");
                    }
                }
                else
                {
                    Session["Student_ID"] = Request.QueryString["Neeraj_ID"];
                    Session["Student_RNO"] = get_rollNo(Request.QueryString["Neeraj_ID"]);
                    Session["Student_Report_Type"] = "Main#" + Request.QueryString["Neeraj_ID"];
                    if (Session["Student_Report_Type"] != null)
                    {
                        //ViewState["Student_Report_Type"] = "Temp#15002013";
                        ViewState["Student_Report_Type"] = Session["Student_Report_Type"].ToString();
                        Session["Student_Report_Type"] = null;
                        load_report();
                        Session["Print"] = "Yes";
                    }
                    else
                    {
                        string ss = Session["Home"].ToString();
                        Session["Student_Report_Type"] = null;
                        Session["User_ID_Admission"] = null;
                        Session.Abandon();
                        Session.Clear();
                        Session.RemoveAll();
                        this.Dispose();
                        //Response.Redirect("AttendanceHome.aspx");
                        Response.Redirect("/Main/Index");
                    }
                }
            }
        }

        protected string get_rollNo(string sid)
        {
            MySqlDataAdapter dae = new MySqlDataAdapter("select University_Roll_No from glauexam.student_master_exam where Student_ID = '" + sid + "'", conLinq);
            DataTable dte = new DataTable();
            dae.Fill(dte);

            if (dte.Rows.Count > 0)
                return dte.Rows[0][0].ToString();
            else
            {
                return "N/A";
            }
        }

        protected void btn_lock_Click(object sender, EventArgs e)
        {

        }

        protected void cmb_session_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void cmb_semester_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void lst_nature_prg_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btn_reset_Click(object sender, EventArgs e)
        {

        }

        protected void btn_submit_Click(object sender, EventArgs e)
        {

        }

        protected void lst_GLAUentrance_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void cmb_course_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void lst_category_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            string ss = Session["Home"].ToString();
            Session.Abandon();
            Session.Clear();
            Session.RemoveAll();
            this.Dispose();
            //Response.Redirect("AttendanceHome.aspx");
            Response.Redirect(ss);
        }

        protected void cmb_session_TextChanged(object sender, EventArgs e)
        {

        }
    }
}