
using StudentPortalMaterial.MyClass;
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
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using System.Net.NetworkInformation;
using System.Globalization;
using System.Threading;
using StudentPortalMaterial.Models;

namespace StudentPortalMaterial.ASP
{
    public partial class NoDuesPrint : System.Web.UI.Page
    {
        string[] ins ={
                         "● Verfiy your details and submit your form online.",
                         "● For pending documents contact to document upload section.",
                         "● In case, payment is being done through Cheque/DD, get your balance fee challan from Challan Counter & submit it at Cheque/DD Receiving Counter.",
                         "● In case of payment is being done through Cash, get your balance fee challan from Cash Challan Counter, deposit the fee amount in concern bank,and submit your receipt to the same counter.",
                         "● Proceed for physical document verfication."
                     };


        MySqlConnection conLinq;


        string[] docs_title = { "HIGHM", "HIGHC", "INTERM", "INTERC", "GRAD", "POST_GRAD", "TC", "CHAR_CERT", "AFF_A", "AFF_B", "UNDERTAKING", "MED_CERT", "GAP_CERT", "CAST_CERT", "OTHER", "PHOTO", "FORM", "UUID" };
        string[] docs_inside = { "HIGHSCHOOL/MARKSHEET", "HIGHSCHOOL/CERTIFICATE", "INTERMEDIATE/MARKSHEET", "INTERMEDIATE/CERTIFICATE", "GRADUATION", "POST_GRADUATION", "TC", "CHARACTER_CERTIFICATE", "AFF_A", "AFF_B", "AFF_C", "AFF_D", "AFF_E", "CASTE_CERT", "OTHER", "PHOTOS", "ADD_FORM", "UUID" };
        string[] docs_text = { "10th Marksheet", "10th Certificate", "12th/Diploma Marksheet", "12th/Diploma Certificate", "Graduation Marksheet (Final)", "Post-Graduation Marksheet (Final)", "Transfer Certificate/Migration", "Character Certificate", "Affidavid-A", "Affidavid-B", "Undertaking", "Medical Certificate", "Gap Certificate", "Cast Certificate", "Any Other (Photostate+Document)", "Photograph", "Form", "Aadhar Card" };


        protected void setresident()
        {
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            string sin = "'" + Label37.Text + "'";

            DataTable E = ExecuteMe.Select("Select University_Roll_No from student_master_exam where Student_ID='" + Label40.Text + "'", "Exam");
            if (E.Rows.Count > 0)
            {
                sin = "'" + Label37.Text + "','" + E.Rows[0][0].ToString() + "'";
            }
            {
                string q = "Select hname,roomno,seatno from hostel.hostelmaster where regno in (" + sin + ") and `session`='" + Label39.Text + "'";
                MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    resident.Text = "Hosteller at " + dt.Rows[0][0].ToString() + " ( RoomNo : " + dt.Rows[0][1].ToString() + ", SeatNo : " + dt.Rows[0][2].ToString() + ")";
                    return;
                }
            }
            {
                string q = "Select Remarks from fee_management.fee_stored where Student_ID='" + Label40.Text + "' And FeeOf='Bus' And `Session`='" + Label39.Text + "'";
                MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    resident.Text = "Bus Service Availed ( Stopage : " + dt.Rows[0][0].ToString() + " )";
                    return;
                }
            }

        }

        protected bool loadfeedues()
        {
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            string q = "";
            DataTable dtl = new DataTable();
            dtl.Columns.Add("SNO");
            dtl.Columns.Add("Type");
            dtl.Columns.Add("Mode");
            dtl.Columns.Add("Required");
            dtl.Columns.Add("Deposit");
            dtl.Columns.Add("Scholarship");
            dtl.Columns.Add("Balance");
            dtl.Columns.Add("Status");
            dtl.Columns.Add("By");
            dtl.Columns.Add("Till");
            bool mystat = false;

            {
                                
                {
                    int fcnt = 1;
                    List<FeeStructureAndStatus> sList = Export.StudentCurrentFeeStructureWithStatus(Session["New_Student_ID"].ToString());
                    foreach (FeeStructureAndStatus F in sList)
                    {
                        DataRow DR = dtl.NewRow();
                        DR[0] = (fcnt) + ".";
                        DR[1] = F.FeeType;
                        DR[2] = (F.FeeMode.ToString() == "Full Payment" ? "Full" : "Half");
                        DR[3] = F.CanBalanceAllowed != "1" ? F.Required : (Convert.ToInt32(F.Required) - Convert.ToInt32(F.CanDues)).ToString();
                        DR[4] = F.Deposite;
                        DR[5] = F.CanBalanceAllowed != "1" ? F.Scholership : (Convert.ToInt32(F.Scholership) / 2).ToString(); 
                        DR[6] = F.SemBalance.ToString();
                        DR[7] = F.SemStatus;


                        if (DR[7].ToString() == "Dues")
                        {
                            q = "Select CAST(IF(PermissionTill is NULL,Submit,Permitted) as CHAR) 'Amt',IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Fee' And PermissionFor='" + DR[1] + "' ";
                            MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                            DataTable dt11 = new DataTable();
                            da11.Fill(dt11);
                            if (dt11.Rows.Count > 0)
                            {
                                if (dt11.Rows[0][1].ToString() == "Cleared")
                                {
                                    DR[7] = "No Dues";
                                }
                                else
                                {
                                    DR[7] = "Permit";
                                }
                                DR[8] = dt11.Rows[0][0].ToString() + " Rs./-";
                                DR[9] = dt11.Rows[0][1].ToString();
                            }
                            else
                            {
                                mystat = true;
                                DR[8] = "";
                                DR[9] = "";
                            }
                        }

                        dtl.Rows.Add(DR);
                        fcnt++;
                    }
                    
                    GridView2.DataSource = dtl;
                    GridView2.DataBind();
                    int sch = 0;
                    for (int k = 0; k < GridView2.Rows.Count; k++)
                    {
                        if (GridView2.Rows[k].Cells[5].Text != "0")
                        {
                            sch++;
                        }
                        if (GridView2.Rows[k].Cells[7].Text == "Dues" || GridView2.Rows[k].Cells[7].Text == "Permit")
                        {
                            GridView2.Rows[k].Cells[7].BackColor = System.Drawing.Color.LightGray;
                        }
                    }
                    if (sch == 0)
                    {
                        for (int k = 0; k < GridView2.Rows.Count; k++)
                        {
                            GridView2.HeaderRow.Cells[5].Visible = false;
                            GridView2.Rows[k].Cells[5].Visible = false;
                        }
                    }
                }
            }
            return mystat;
        }

        protected bool setupdocs()
        {
            bool mystat = false;

            try
            {
                string baseurl = "http://glauniversity.in";
                if (Label40.Text.Length > 0)
                {
                    conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                    string query = "SELECT Site from siteurls where Type='Tags' And Tag='BaseUrlAttendance'";
                    MySqlDataAdapter da211 = new MySqlDataAdapter(query, conLinq);
                    DataSet dt31 = new DataSet();
                    da211.Fill(dt31);


                    if (dt31.Tables[0].Rows.Count > 0)
                    {
                        baseurl = dt31.Tables[0].Rows[0][0].ToString();
                    }
                }


                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
                string q = "";
                DataTable dtl = new DataTable();
                dtl.Columns.Add("SNO");
                dtl.Columns.Add("DOCTYPE");
                dtl.Columns.Add("DOCNAME");
                dtl.Columns.Add("UPLOADON");
                dtl.Columns.Add("STATUS");
                dtl.Columns.Add("ID");
                dtl.Columns.Add("APPON");
                dtl.Columns.Add("APPBY");
                dtl.Columns.Add("PHYON");
                dtl.Columns.Add("PHYBY");

                int tot = 0;
                int totupl = 0;



                int cnt = 0;
                {
                    q = "Select  HIGHM,HIGHC,INTERM,INTERC,GRAD,POST_GRAD,TC,CHAR_CERT,AFF_A,AFF_B,UNDERTAKING,MED_CERT,GAP_CERT,CAST_CERT,OTHER,A.PHOTO,FORM,UUID from gla_student_management.student_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And B.New_Student_ID='" + StuID.Text + "'";
                    MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt.Columns.Count; k++)
                        {
                            if (dt.Rows[0][k].ToString() == "Y" || dt.Rows[0][k].ToString() == "N")
                            {
                                DataRow DR = dtl.NewRow();
                                DR[0] = ++cnt + ".";
                                DR[1] = dt.Columns[k].ColumnName;
                                DR[2] = docs_text[k];

                                q = "Select  Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Approved',LockOn,NULL),'%d %b'),'---') 'APP',IFNULL(IF(`Status`='Approved',SUBSTRING_INDEX(LockBy,'#',-1),NULL),'---') 'APPBY',IFNULL(DATE_FORMAT(IF(`PhyType`='Approved',PhyOn,NULL),'%d %b'),'---') 'PHY',IFNULL(IF(`PhyType`='Approved',SUBSTRING_INDEX(PhyBy,'#',-1),NULL),'---') 'PHYBY',IFNULL(DATE_FORMAT(PhyOn,'%d %b'),'---') 'PHY1',IFNULL(SUBSTRING_INDEX(PhyBy,'#',-1),'---') 'PHYBY1',`PhyType` from student_documents where New_Student_ID='" + StuID.Text + "' And DocumentType='" + dt.Columns[k].ColumnName + "' And Status!='Rejected'";
                                MySqlDataAdapter da1 = new MySqlDataAdapter(q, conLinq);
                                DataTable dt1 = new DataTable();
                                da1.Fill(dt1);
                                if (dt1.Rows.Count > 0)
                                {
                                    DR[3] = dt1.Rows[0]["UPL"].ToString();
                                    if (dt1.Rows[0]["Status"].ToString() == "Approved")
                                    {
                                        if (dt1.Rows[0]["PhyType"].ToString() == "Approved")
                                        {
                                            DR[4] = dt1.Rows[0]["Status"].ToString();
                                            DR[8] = dt1.Rows[0]["PHY"].ToString();
                                            DR[9] = dt1.Rows[0]["PHYBY"].ToString();
                                        }
                                        else
                                        {
                                            if (dt1.Rows[0]["PhyType"].ToString() == "Permit")
                                            {
                                                DR[4] = "Phy. Permit<br/>(" + dt1.Rows[0]["PHYBY1"].ToString() + ")#" + dt1.Rows[0]["PHY1"].ToString();
                                                //DR[8] = dt1.Rows[0]["PHY"].ToString();
                                                //DR[9] = dt1.Rows[0]["PHYBY"].ToString();
                                            }
                                            else
                                            {
                                                DR[4] = "Phy. Pending";
                                            }
                                        }
                                        DR[6] = dt1.Rows[0]["APP"].ToString();
                                        DR[7] = dt1.Rows[0]["APPBY"].ToString();
                                    }
                                    else
                                    {
                                        DR[4] = dt1.Rows[0]["Status"].ToString();
                                        //DR[6] = dt1.Rows[0]["APP"].ToString();
                                        //DR[7] = dt1.Rows[0]["APPBY"].ToString();
                                    }
                                    DR[5] = dt1.Rows[0]["Id"].ToString();


                                }
                                else
                                {
                                    DR[3] = "---";
                                    DR[4] = "Not Submitted";
                                    DR[5] = "-1";
                                    DR[6] = "---";

                                    DR[7] = "---";
                                    DR[8] = "---";
                                    DR[9] = "---";
                                }
                                dtl.Rows.Add(DR);
                                tot++;
                            }
                        }
                        GridView1.DataSource = dtl;
                        GridView1.DataBind();
                        for (int k = 0; k < GridView1.Rows.Count; k++)
                        {
                            //GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 2].Visible = false;
                            //GridView1.HeaderRow.Cells[GridView1.HeaderRow.Cells.Count - 2].Visible = false;

                            GridView1.Rows[k].Cells[1].Visible = false;
                            GridView1.HeaderRow.Cells[1].Visible = false;

                            string DOCTYPE = GridView1.Rows[k].Cells[1].Text;
                            int myindex = Array.IndexOf(docs_title, DOCTYPE);
                            string geinto = docs_inside[myindex];

                            if (GridView1.Rows[k].Cells[8].Text == "Not Submitted")
                            {
                                GridView1.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;

                                q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView1.Rows[k].Cells[2].Text + "' ";
                                MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                DataTable dt11 = new DataTable();
                                da11.Fill(dt11);
                                if (dt11.Rows.Count > 0)
                                {
                                    GridView1.Rows[k].Cells[8].Text = "Permitted<br/>(" + dt11.Rows[0]["By"].ToString() + ")";
                                    GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                }
                                else
                                {
                                    mystat = true;
                                }
                            }
                            else
                            {
                                if (myfileno.Text != "---")
                                {
                                    if (DOCTYPE != "PHOTO")
                                    {
                                        if (System.IO.File.Exists(Directory.GetParent(Directory.GetParent(Server.MapPath("")).FullName) + ("/Students/office_docs/" + geinto + "/" + HttpUtility.HtmlEncode(myfileno.Text) + ".pdf")) == true)
                                        {

                                            if (GridView1.Rows[k].Cells[8].Text != "Rejected")
                                            {
                                                if (GridView1.Rows[k].Cells[8].Text == "Approved")
                                                {
                                                    GridView1.Rows[k].Cells[8].Text = "Approved";
                                                }
                                                else
                                                {
                                                    GridView1.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                    if (GridView1.Rows[k].Cells[8].Text.Contains("Phy. Pending"))
                                                    {
                                                        mystat = true;
                                                    }
                                                    else
                                                    {
                                                        if (GridView1.Rows[k].Cells[8].Text.Contains("Phy. Permit"))
                                                        {
                                                            string s = HttpUtility.HtmlDecode(GridView1.Rows[k].Cells[8].Text);
                                                            string[] ss = s.Split('#');
                                                            GridView1.Rows[k].Cells[8].Text = ss[0];
                                                            GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 1].Text = ss[1];
                                                        }
                                                        else
                                                        {
                                                            GridView1.Rows[k].Cells[8].Text = "Not Approved";
                                                            GridView1.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                            q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView1.Rows[k].Cells[2].Text + "' ";
                                                            MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                                            DataTable dt11 = new DataTable();
                                                            da11.Fill(dt11);
                                                            if (dt11.Rows.Count > 0)
                                                            {
                                                                GridView1.Rows[k].Cells[8].Text = "NA-Permitted<br/>(" + dt11.Rows[0]["By"].ToString() + ")";
                                                                GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                                            }
                                                            else
                                                            {
                                                                mystat = true;
                                                            }
                                                        }
                                                    }
                                                }
                                                totupl++;
                                            }
                                            else
                                            {
                                                GridView1.Rows[k].Cells[8].Text = "Rejected";
                                                GridView1.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView1.Rows[k].Cells[2].Text + "' ";
                                                MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                                DataTable dt11 = new DataTable();
                                                da11.Fill(dt11);
                                                if (dt11.Rows.Count > 0)
                                                {
                                                    GridView1.Rows[k].Cells[8].Text = "Permitted";
                                                    GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                                }
                                                else
                                                {
                                                    mystat = true;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            GridView1.Rows[k].Cells[8].Text = "Not Submitted";
                                            GridView1.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                            q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView1.Rows[k].Cells[2].Text + "' ";
                                            MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                            DataTable dt11 = new DataTable();
                                            da11.Fill(dt11);
                                            if (dt11.Rows.Count > 0)
                                            {
                                                GridView1.Rows[k].Cells[8].Text = "Permitted";
                                                GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                            }
                                            else
                                            {
                                                mystat = true;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (System.IO.File.Exists(Directory.GetParent(Directory.GetParent(Server.MapPath("")).FullName) + ("/Students/office_docs/" + geinto + "/" + HttpUtility.HtmlEncode(myfileno.Text) + ".jpg")) == true)
                                        {
                                            if (GridView1.Rows[k].Cells[8].Text != "Rejected")
                                            {
                                                if (GridView1.Rows[k].Cells[8].Text == "Approved")
                                                {
                                                    GridView1.Rows[k].Cells[8].Text = "Approved";
                                                }
                                                else
                                                {
                                                    GridView1.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                    if (GridView1.Rows[k].Cells[8].Text.Contains("Phy. Pending"))
                                                    {
                                                        mystat = true;
                                                    }
                                                    else
                                                    {
                                                        if (GridView1.Rows[k].Cells[8].Text.Contains("Phy. Permit"))
                                                        {
                                                            string s = HttpUtility.HtmlDecode(GridView1.Rows[k].Cells[8].Text);
                                                            string[] ss = s.Split('#');
                                                            GridView1.Rows[k].Cells[8].Text = ss[0];
                                                            GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 1].Text = ss[1];
                                                        }
                                                        else
                                                        {
                                                            GridView1.Rows[k].Cells[8].Text = "Not Approved";
                                                            GridView1.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                            q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView1.Rows[k].Cells[2].Text + "' ";
                                                            MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                                            DataTable dt11 = new DataTable();
                                                            da11.Fill(dt11);
                                                            if (dt11.Rows.Count > 0)
                                                            {
                                                                GridView1.Rows[k].Cells[8].Text = "NA-Permitted<br/>(" + dt11.Rows[0]["By"].ToString() + ")";
                                                                GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                                            }
                                                            else
                                                            {
                                                                mystat = true;
                                                            }
                                                        }
                                                    }
                                                }
                                                totupl++;
                                            }
                                            else
                                            {
                                                GridView1.Rows[k].Cells[8].Text = "Rejected";
                                                GridView1.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView1.Rows[k].Cells[2].Text + "' ";
                                                MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                                DataTable dt11 = new DataTable();
                                                da11.Fill(dt11);
                                                if (dt11.Rows.Count > 0)
                                                {
                                                    GridView1.Rows[k].Cells[8].Text = "Permitted";
                                                    GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                                }
                                                else
                                                {
                                                    mystat = true;
                                                }
                                            }

                                            MyPhoto.ImageUrl = Directory.GetParent(Directory.GetParent(Server.MapPath("")).FullName) + ("/Students/office_docs/" + geinto + "/" + HttpUtility.HtmlEncode(myfileno.Text) + ".jpg");
                                        }
                                        else
                                        {
                                            GridView1.Rows[k].Cells[8].Text = "Not Submitted";
                                            GridView1.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                            q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView1.Rows[k].Cells[2].Text + "' ";
                                            MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                            DataTable dt11 = new DataTable();
                                            da11.Fill(dt11);
                                            if (dt11.Rows.Count > 0)
                                            {
                                                GridView1.Rows[k].Cells[8].Text = "Permitted";
                                                GridView1.Rows[k].Cells[GridView1.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                            }
                                            else
                                            {
                                                mystat = true;
                                            }
                                        }
                                    }
                                }
                            }

                            GridView1.Rows[k].Cells[3].Text = GridView1.Rows[k].Cells[3].Text.Replace("---", "");
                            GridView1.Rows[k].Cells[4].Text = GridView1.Rows[k].Cells[4].Text.Replace("---", "");
                            GridView1.Rows[k].Cells[5].Text = GridView1.Rows[k].Cells[5].Text.Replace("---", "");
                            GridView1.Rows[k].Cells[6].Text = GridView1.Rows[k].Cells[6].Text.Replace("---", "");
                            GridView1.Rows[k].Cells[7].Text = GridView1.Rows[k].Cells[7].Text.Replace("---", "");
                            GridView1.Rows[k].Cells[8].Text = GridView1.Rows[k].Cells[8].Text.Replace("---", "");

                        }


                        bool adddoc = setupadditionaldocs();
                        if (adddoc == true)
                        {
                            mystat = true;
                        }
                    }
                }
            }
            catch (Exception E)
            {
                Address.Text = E.Message;
                mystat = true;

            }
            return mystat;
        }

        string[] grad_title = { "SEM_I", "SEM_II", "SEM_III", "SEM_IV", "SEM_V", "SEM_VI", "SEM_VII", "SEM_VIII" };
        string[] grad_inside = { "GRADUATION/SEM_I", "GRADUATION/SEM_II", "GRADUATION/SEM_III", "GRADUATION/SEM_IV", "GRADUATION/SEM_V", "GRADUATION/SEM_VI", "GRADUATION/SEM_VII", "GRADUATION/SEM_VIII" };
        string[] grad_text = { "Semester/Year - I", "Semester/Year - II", "Semester/Year - III", "Semester/Year - IV", "Semester/Year - V", "Semester/Year - VI", "Semester/Year - VII", "Semester/Year - VIII" };

        protected bool setupadditionaldocs()
        {
            bool mystat = false;

            try
            {
                string baseurl = "http://glauniversity.in";
                if (Label40.Text.Length > 0)
                {
                    conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                    string query = "SELECT Site from siteurls where Type='Tags' And Tag='BaseUrlAttendance'";
                    MySqlDataAdapter da211 = new MySqlDataAdapter(query, conLinq);
                    DataSet dt31 = new DataSet();
                    da211.Fill(dt31);


                    if (dt31.Tables[0].Rows.Count > 0)
                    {
                        baseurl = dt31.Tables[0].Rows[0][0].ToString();
                    }
                }


                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
                string q = "";
                DataTable dtl = new DataTable();
                dtl.Columns.Add("SNO");
                dtl.Columns.Add("DOCTYPE");
                dtl.Columns.Add("DOCNAME");
                dtl.Columns.Add("UPLOADON");
                dtl.Columns.Add("STATUS");
                dtl.Columns.Add("ID");
                dtl.Columns.Add("APPON");
                dtl.Columns.Add("APPBY");
                dtl.Columns.Add("PHYON");
                dtl.Columns.Add("PHYBY");

                int tot = 0;
                int totupl = 0;



                int cnt = 0;
                {
                    q = "Select  SEM_I,SEM_II,SEM_III,SEM_IV,SEM_V,SEM_VI,SEM_VII,SEM_VIII from gla_student_management.student_extra_documents A,  student_master_temp B where A.Student_ID=B.New_Student_ID And B.New_Student_ID='" + StuID.Text + "'";
                    MySqlDataAdapter da = new MySqlDataAdapter(q, conLinq);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt.Columns.Count; k++)
                        {
                            if (dt.Rows[0][k].ToString() == "Y" || dt.Rows[0][k].ToString() == "N")
                            {
                                DataRow DR = dtl.NewRow();
                                DR[0] = ++cnt + ".";
                                DR[1] = dt.Columns[k].ColumnName;
                                DR[2] = grad_text[k];

                                q = "Select  Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Approved',LockOn,NULL),'%d %b'),'---') 'APP',IFNULL(IF(`Status`='Approved',SUBSTRING_INDEX(LockBy,'#',-1),NULL),'---') 'APPBY',IFNULL(DATE_FORMAT(IF(`PhyType`='Approved',PhyOn,NULL),'%d %b'),'---') 'PHY',IFNULL(IF(`PhyType`='Approved',SUBSTRING_INDEX(PhyBy,'#',-1),NULL),'---') 'PHYBY',IFNULL(DATE_FORMAT(PhyOn,'%d %b'),'---') 'PHY1',IFNULL(SUBSTRING_INDEX(PhyBy,'#',-1),'---') 'PHYBY1',`PhyType` from student_documents where New_Student_ID='" + StuID.Text + "' And DocumentType='" + dt.Columns[k].ColumnName + "' And Status!='Rejected'";
                                MySqlDataAdapter da1 = new MySqlDataAdapter(q, conLinq);
                                DataTable dt1 = new DataTable();
                                da1.Fill(dt1);
                                if (dt1.Rows.Count > 0)
                                {
                                    DR[3] = dt1.Rows[0]["UPL"].ToString();
                                    if (dt1.Rows[0]["Status"].ToString() == "Approved")
                                    {
                                        if (dt1.Rows[0]["PhyType"].ToString() == "Approved")
                                        {
                                            DR[4] = dt1.Rows[0]["Status"].ToString();
                                            DR[8] = dt1.Rows[0]["PHY"].ToString();
                                            DR[9] = dt1.Rows[0]["PHYBY"].ToString();
                                        }
                                        else
                                        {
                                            if (dt1.Rows[0]["PhyType"].ToString() == "Permit")
                                            {
                                                DR[4] = "Phy. Permit<br/>(" + dt1.Rows[0]["PHYBY1"].ToString() + ")#" + dt1.Rows[0]["PHY1"].ToString();
                                                //DR[8] = dt1.Rows[0]["PHY"].ToString();
                                                //DR[9] = dt1.Rows[0]["PHYBY"].ToString();
                                            }
                                            else
                                            {
                                                DR[4] = "Phy. Pending";
                                            }
                                        }
                                        DR[6] = dt1.Rows[0]["APP"].ToString();
                                        DR[7] = dt1.Rows[0]["APPBY"].ToString();
                                    }
                                    else
                                    {
                                        DR[4] = dt1.Rows[0]["Status"].ToString();
                                        //DR[6] = dt1.Rows[0]["APP"].ToString();
                                        //DR[7] = dt1.Rows[0]["APPBY"].ToString();
                                    }
                                    DR[5] = dt1.Rows[0]["Id"].ToString();


                                }
                                else
                                {
                                    DR[3] = "---";
                                    DR[4] = "Not Submitted";
                                    DR[5] = "-1";
                                    DR[6] = "---";

                                    DR[7] = "---";
                                    DR[8] = "---";
                                    DR[9] = "---";
                                }
                                dtl.Rows.Add(DR);
                                tot++;
                            }
                        }
                        GridView3.DataSource = dtl;
                        GridView3.DataBind();
                        for (int k = 0; k < GridView3.Rows.Count; k++)
                        {
                            //GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 2].Visible = false;
                            //GridView3.HeaderRow.Cells[GridView3.HeaderRow.Cells.Count - 2].Visible = false;

                            GridView3.Rows[k].Cells[1].Visible = false;
                            GridView3.HeaderRow.Cells[1].Visible = false;

                            string DOCTYPE = GridView3.Rows[k].Cells[1].Text;
                            int myindex = Array.IndexOf(grad_title, DOCTYPE);
                            string geinto = grad_inside[myindex];

                            if (GridView3.Rows[k].Cells[8].Text == "Not Submitted")
                            {
                                GridView3.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;

                                q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView3.Rows[k].Cells[2].Text + "' ";
                                MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                DataTable dt11 = new DataTable();
                                da11.Fill(dt11);
                                if (dt11.Rows.Count > 0)
                                {
                                    GridView3.Rows[k].Cells[8].Text = "Permitted<br/>(" + dt11.Rows[0]["By"].ToString() + ")";
                                    GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                }
                                else
                                {
                                    mystat = true;
                                }
                            }
                            else
                            {
                                if (myfileno.Text != "---")
                                {
                                    if (DOCTYPE != "PHOTO")
                                    {
                                        if (System.IO.File.Exists(Directory.GetParent(Directory.GetParent(Server.MapPath("")).FullName) + ("/Students/office_docs/" + geinto + "/" + HttpUtility.HtmlEncode(myfileno.Text) + ".pdf")) == true)
                                        {

                                            if (GridView3.Rows[k].Cells[8].Text != "Rejected")
                                            {
                                                if (GridView3.Rows[k].Cells[8].Text == "Approved")
                                                {
                                                    GridView3.Rows[k].Cells[8].Text = "Approved";
                                                }
                                                else
                                                {
                                                    GridView3.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                    if (GridView3.Rows[k].Cells[8].Text.Contains("Phy. Pending"))
                                                    {
                                                        mystat = true;
                                                    }
                                                    else
                                                    {
                                                        if (GridView3.Rows[k].Cells[8].Text.Contains("Phy. Permit"))
                                                        {
                                                            string s = HttpUtility.HtmlDecode(GridView3.Rows[k].Cells[8].Text);
                                                            string[] ss = s.Split('#');
                                                            GridView3.Rows[k].Cells[8].Text = ss[0];
                                                            GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 1].Text = ss[1];
                                                        }
                                                        else
                                                        {
                                                            GridView3.Rows[k].Cells[8].Text = "Not Approved";
                                                            GridView3.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                            q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView3.Rows[k].Cells[2].Text + "' ";
                                                            MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                                            DataTable dt11 = new DataTable();
                                                            da11.Fill(dt11);
                                                            if (dt11.Rows.Count > 0)
                                                            {
                                                                GridView3.Rows[k].Cells[8].Text = "NA-Permitted<br/>(" + dt11.Rows[0]["By"].ToString() + ")";
                                                                GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                                            }
                                                            else
                                                            {
                                                                mystat = true;
                                                            }
                                                        }
                                                    }
                                                }
                                                totupl++;
                                            }
                                            else
                                            {
                                                GridView3.Rows[k].Cells[8].Text = "Rejected";
                                                GridView3.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView3.Rows[k].Cells[2].Text + "' ";
                                                MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                                DataTable dt11 = new DataTable();
                                                da11.Fill(dt11);
                                                if (dt11.Rows.Count > 0)
                                                {
                                                    GridView3.Rows[k].Cells[8].Text = "Permitted";
                                                    GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                                }
                                                else
                                                {
                                                    mystat = true;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            GridView3.Rows[k].Cells[8].Text = "Not Submitted";
                                            GridView3.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                            q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView3.Rows[k].Cells[2].Text + "' ";
                                            MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                            DataTable dt11 = new DataTable();
                                            da11.Fill(dt11);
                                            if (dt11.Rows.Count > 0)
                                            {
                                                GridView3.Rows[k].Cells[8].Text = "Permitted";
                                                GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                            }
                                            else
                                            {
                                                mystat = true;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (System.IO.File.Exists(Directory.GetParent(Directory.GetParent(Server.MapPath("")).FullName) + ("/Students/office_docs/" + geinto + "/" + HttpUtility.HtmlEncode(myfileno.Text) + ".jpg")) == true)
                                        {
                                            if (GridView3.Rows[k].Cells[8].Text != "Rejected")
                                            {
                                                if (GridView3.Rows[k].Cells[8].Text == "Approved")
                                                {
                                                    GridView3.Rows[k].Cells[8].Text = "Approved";
                                                }
                                                else
                                                {
                                                    GridView3.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                    if (GridView3.Rows[k].Cells[8].Text.Contains("Phy. Pending"))
                                                    {
                                                        mystat = true;
                                                    }
                                                    else
                                                    {
                                                        if (GridView3.Rows[k].Cells[8].Text.Contains("Phy. Permit"))
                                                        {
                                                            string s = HttpUtility.HtmlDecode(GridView3.Rows[k].Cells[8].Text);
                                                            string[] ss = s.Split('#');
                                                            GridView3.Rows[k].Cells[8].Text = ss[0];
                                                            GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 1].Text = ss[1];
                                                        }
                                                        else
                                                        {
                                                            GridView3.Rows[k].Cells[8].Text = "Not Approved";
                                                            GridView3.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                            q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView3.Rows[k].Cells[2].Text + "' ";
                                                            MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                                            DataTable dt11 = new DataTable();
                                                            da11.Fill(dt11);
                                                            if (dt11.Rows.Count > 0)
                                                            {
                                                                GridView3.Rows[k].Cells[8].Text = "NA-Permitted<br/>(" + dt11.Rows[0]["By"].ToString() + ")";
                                                                GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                                            }
                                                            else
                                                            {
                                                                mystat = true;
                                                            }
                                                        }
                                                    }
                                                }
                                                totupl++;
                                            }
                                            else
                                            {
                                                GridView3.Rows[k].Cells[8].Text = "Rejected";
                                                GridView3.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                                q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView3.Rows[k].Cells[2].Text + "' ";
                                                MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                                DataTable dt11 = new DataTable();
                                                da11.Fill(dt11);
                                                if (dt11.Rows.Count > 0)
                                                {
                                                    GridView3.Rows[k].Cells[8].Text = "Permitted";
                                                    GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                                }
                                                else
                                                {
                                                    mystat = true;
                                                }
                                            }

                                            MyPhoto.ImageUrl = Directory.GetParent(Directory.GetParent(Server.MapPath("")).FullName) + ("/Students/office_docs/" + geinto + "/" + HttpUtility.HtmlEncode(myfileno.Text) + ".jpg");
                                        }
                                        else
                                        {
                                            GridView3.Rows[k].Cells[8].Text = "Not Submitted";
                                            GridView3.Rows[k].Cells[8].BackColor = System.Drawing.Color.LightGray;
                                            q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + mysem.Text + "' And New_Student_ID='" + Label40.Text + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + GridView3.Rows[k].Cells[2].Text + "' ";
                                            MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                            DataTable dt11 = new DataTable();
                                            da11.Fill(dt11);
                                            if (dt11.Rows.Count > 0)
                                            {
                                                GridView3.Rows[k].Cells[8].Text = "Permitted";
                                                GridView3.Rows[k].Cells[GridView3.HeaderRow.Cells.Count - 1].Text = dt11.Rows[0][0].ToString();
                                            }
                                            else
                                            {
                                                mystat = true;
                                            }
                                        }
                                    }
                                }
                            }

                            GridView3.Rows[k].Cells[3].Text = GridView3.Rows[k].Cells[3].Text.Replace("---", "");
                            GridView3.Rows[k].Cells[4].Text = GridView3.Rows[k].Cells[4].Text.Replace("---", "");
                            GridView3.Rows[k].Cells[5].Text = GridView3.Rows[k].Cells[5].Text.Replace("---", "");
                            GridView3.Rows[k].Cells[6].Text = GridView3.Rows[k].Cells[6].Text.Replace("---", "");
                            GridView3.Rows[k].Cells[7].Text = GridView3.Rows[k].Cells[7].Text.Replace("---", "");
                            GridView3.Rows[k].Cells[8].Text = GridView3.Rows[k].Cells[8].Text.Replace("---", "");

                        }
                    }
                }
            }
            catch (Exception E)
            {
                Address.Text = E.Message;
                mystat = true;

            }
            return mystat;
        }

        protected bool load_profile_from_fms()
        {
            {
                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                MySqlCommand cmd = new MySqlCommand("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID from student_master_temp where New_Student_ID='" + StuID.Text + "'", conLinq);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count <= 0)
                {
                    return false;
                }

                if (dt.Rows[0]["Branch"].ToString().Trim().Length > 3)
                {
                    Label35.Text = dt.Rows[0]["Course"].ToString() + " : " + dt.Rows[0]["Branch"].ToString() + " [ " + dt.Rows[0]["Nature_Prog"].ToString() + " ]";
                }
                else
                {
                    Label35.Text = dt.Rows[0]["Course"].ToString() + " [ " + dt.Rows[0]["Nature_Prog"].ToString() + " ]";
                }

                Label39.Text = dt.Rows[0]["Session"].ToString();
                mysem.Text = dt.Rows[0]["Semester"].ToString();
                mycat.Text = dt.Rows[0]["Semester"].ToString() == "III" ? "Lateral" : "Regular";

                Label37.Text = dt.Rows[0]["Mode_GLAU_Rgno"].ToString();
                Label40.Text = dt.Rows[0]["New_Student_ID"].ToString();

                System.Web.UI.WebControls.ListItem li = null;

                CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
                TextInfo textInfo = cultureInfo.TextInfo;



                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                MySqlCommand cmd_ = new MySqlCommand("Select * from student_admission_extra_details where Student_ID='" + Label40.Text + "'", conLinq);
                MySqlDataAdapter da_ = new MySqlDataAdapter(cmd_);
                DataTable dt_ = new DataTable();
                da_.Fill(dt_);

                Label36.Text = dt_.Rows[0]["Admission_Office"].ToString();
                Label38.Text = dt_.Rows[0]["Admission_type"].ToString();
                if (Label40.Text.Length > 0)
                {
                    conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                    MySqlCommand cmd11 = new MySqlCommand("Select Student_ID,File_No from student_master_temp where New_Student_ID='" + Label40.Text + "'", conLinq);
                    MySqlDataAdapter da11 = new MySqlDataAdapter(cmd11);
                    DataTable dt11 = new DataTable();
                    da11.Fill(dt11);

                    if (dt11.Rows.Count > 0)
                    {
                        string SID = "", DocID = "", File = "", RegNo = "", RollNo = "";

                        Export.GetEncryptedDataForStudent(Label40.Text, out SID, out DocID, out File, out RegNo, out RollNo);
                        myfileno.Text = DocID;

                        //myfileno.Text = dt11.Rows[0][0].ToString() + "_" + dt11.Rows[0][1].ToString();
                        FileNo.Text = dt11.Rows[0][1].ToString();
                    }
                }
            }
            {

                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);

                DataTable dtLmsSession = ExecuteMe.Select("SELECT A.CurrentSession as CurrentSession FROM gla_student_management.campus_session_mapping A,gla_student_management.student_semester B WHERE A.CampusCode=B.CampusCode AND A.AdmissionSubSession=B.AdmissionSubSession AND ApplicationCode=2 AND A.IsActive=1 AND Student_ID='" + StuID.Text + "'",Connection.Attendance.ToString());

                string q = "(SELECT '' as 'SNO',DATE_FORMAT(now(),'%d %b, %y') 'Abhi',A.Admission_Office 'Office',A.Mode_GLAU_Rgno 'GLAReg',E.Student_FName 'Name',Tag as  'Course',Tag as 'MyTag',A.Semester as 'MySem',A.Semester as 'MySem',A.Session as 'Session',C.MinQual,E.Father_Name,E.Mother_Name,DATE_FORMAT(E.DOB,'%d/%m/%Y') 'DOB',E.Father_Occupation,E.Mother_Occupation,Trim(Concat(if(E.Corr_HNO !='',E.Corr_HNO,''),if(E.Corr_Area!='',CONCAT(', ',E.Corr_Area),''),if(E.Corr_Post!='',CONCAT(', ',E.Corr_Post),''),if(E.Corr_District!='',CONCAT(', ',E.Corr_District),''),if(E.Corr_State!='',CONCAT(', ',E.Corr_State),''),if(E.Corr_Pin!='',CONCAT('-',E.Corr_Pin),''),if(E.Corr_Country!='',CONCAT(', ',E.Corr_Country),''))) 'Address',Trim(Concat(if(E.Per_HNO !='',E.Per_HNO,''),if(E.Per_Area!='',CONCAT(', ',E.Per_Area),''),if(E.Per_Post!='',CONCAT(', ',E.Per_Post),''),if(E.Per_District!='',CONCAT(', ',E.Per_District),''),if(E.Per_State!='',CONCAT(', ',E.Per_State),''),if(E.Per_Pin!='',CONCAT('-',E.Per_Pin),''),if(E.Per_Country!='',CONCAT(', ',E.Per_Country),''))) 'PerAddress',C.Course_Duration,C.Code,E.High_Board,E.High_Year,E.Inter_Board,E.Inter_Year,E.Grad_Board,E.Grad_Year,E.PG_Board,E.PG_Year,E.Mode_GLAU_Marks_Obt as 'GLAET',E.Corr_Mob_Student,E.Corr_Mob_Father,E.Email,if(UPPER(E.Gender)='MALE','Male','Female') 'Sex' FROM lms.student_master_temp A, gla_student_management.student_documents B,gla_student_management.course C,gla_student_management.student_semester D,gla_student_management.student_master E where  D.Status not in ('LT','I') And  A.New_Student_ID=E.Student_ID And A.New_Student_ID=B.Student_ID And D.Course_Code=C.`Code` And A.New_Student_ID=D.Student_ID And A.New_Student_ID='" + StuID.Text + "' And A.`Session`='"+dtLmsSession.Rows[0][0].ToString()+"'  Order By A.Admission_Office,E.Student_FName)";
                MySqlCommand cmd = new MySqlCommand(q, conLinq);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count <= 0)
                {
                    return false;
                }
                else
                {
                    Name.Text = dt.Rows[0]["Name"].ToString();
                    DOB.Text = dt.Rows[0]["DOB"].ToString();
                    FatherName.Text = dt.Rows[0]["Father_Name"].ToString();
                    FatherOccupation.Text = dt.Rows[0]["Father_Occupation"].ToString();
                    MotherName.Text = dt.Rows[0]["Mother_Name"].ToString();
                    MotherOccupation.Text = dt.Rows[0]["Mother_Occupation"].ToString();
                    StuMob.Text = dt.Rows[0]["Corr_Mob_Student"].ToString();
                    FathMob.Text = dt.Rows[0]["Corr_Mob_Father"].ToString();
                    Address.Text = dt.Rows[0]["PerAddress"].ToString();
                    CorrAddress.Text = dt.Rows[0]["Address"].ToString();
                    StuGender.Text = dt.Rows[0]["Sex"].ToString();
                    if (dt.Rows[0]["Email"].ToString().Length > 0)
                    {
                        StuEmail.Text = dt.Rows[0]["Email"].ToString().ToLower();
                    }
                }
            }
            return true;
        }


        protected void loademployee(string ss)
        {
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            MySqlCommand cmd = new MySqlCommand("Select first_name from salary_management.emp_master where employee_code='" + ss + "'", conLinq);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                PrintBy.Text = dt.Rows[0][0].ToString();
            }
            else
            {
                PrintBy.Text = "Other";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {
                if (Request.QueryString["RefNo"] != null && Request.QueryString["RequestBy"] != null)
                {

                    StuID.Text =Export.DecryptWithoutHour(Request.QueryString["RefNo"].ToString());
                    PrintOn.Text = DateTime.Now.ToLongDateString();
                    if (Request.QueryString["RequestBy"].ToString() == "Self")
                    {
                        PrintBy.Text = "Self";
                    }
                    else
                    {
                        loademployee(Request.QueryString["RequestBy"].ToString());
                    }
                    bool stat = load_profile_from_fms();
                    if (stat == true)
                    {
                        {
                            bool docdues = setupdocs();
                            bool feedues = loadfeedues();
                            bool regdone = Export.LockIfRegistered(Export.DecryptWithoutHour(Request.QueryString["RefNo"].ToString()), mysem.Text);

                            if (regdone == true)
                            {
                                if (docdues == false && feedues == false)
                                {
                                    Instructions.Text = ins[4];
                                }
                                if (docdues == true && feedues == false)
                                {
                                    Instructions.Text = ins[1] + "<br/>" + ins[4];
                                }
                                if (docdues == false && feedues == true)
                                {
                                    Instructions.Text = ins[2] + "<br/>" + ins[3] + "<br/>" + ins[4];
                                }
                                if (docdues == true && feedues == true)
                                {
                                    Instructions.Text = ins[1] + "<br/>" + ins[2] + "<br/>" + ins[3] + "<br/>" + ins[4];
                                }
                            }
                            else
                            {
                                if (docdues == false && feedues == false)
                                {
                                    Instructions.Text = ins[0] + "<br/>" + ins[4];
                                }
                                if (docdues == true && feedues == false)
                                {
                                    Instructions.Text = ins[0] + "<br/>" + ins[1] + "<br/>" + ins[4];
                                }
                                if (docdues == false && feedues == true)
                                {
                                    Instructions.Text = ins[0] + "<br/>" + ins[2] + "<br/>" + ins[3] + "<br/>" + ins[4];
                                }
                                if (docdues == true && feedues == true)
                                {
                                    Instructions.Text = ins[0] + "<br/>" + ins[1] + "<br/>" + ins[2] + "<br/>" + ins[3] + "<br/>" + ins[4];
                                }
                            }

                            setresident();
                        }
                        {
                            string baseurl = "http://glauniversity.in";
                            {
                                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                                string query = "SELECT Site from siteurls where Type='Tags' And Tag='BaseUrlAttendance'";
                                MySqlDataAdapter da211 = new MySqlDataAdapter(query, conLinq);
                                DataSet dt31 = new DataSet();
                                da211.Fill(dt31);


                                if (dt31.Tables[0].Rows.Count > 0)
                                {
                                    baseurl = dt31.Tables[0].Rows[0][0].ToString();
                                }
                            }

                            MyPhoto.ImageUrl = baseurl + "/Students/office_docs/PHOTOS/" + HttpUtility.HtmlEncode(myfileno.Text) + ".jpg";
                        }


                        SetInternetStatus();
                    }

                    else
                    {
                        my.Visible = false;
                    }
                }
                else
                {
                    my.Visible = false;
                }
            }
        }



        protected void SetInternetStatus()
        {
            for (int i = 0; i < GridView2.Rows.Count; i++)
            {
                DataTable D = ExecuteMe.Select("Select  AIsICopy,LIsICopy from lms.student_documents where New_Student_ID='" + StuID.Text + "' And DocumentType='" + GridView2.Rows[i].Cells[1].Text + "' And (IFNULL(AIsICopy,'')='Yes' OR IFNULL(LIsICopy,'')='Yes') And Status!='Rejected'", "Attendance");
                if (D.Rows.Count > 0)
                {
                    GridView2.Rows[i].Cells[2].Text = GridView2.Rows[i].Cells[2].Text + " **";
                }
            }
            for (int i = 0; i < GridView3.Rows.Count; i++)
            {
                DataTable D = ExecuteMe.Select("Select  AIsICopy,LIsICopy from lms.student_documents where New_Student_ID='" + StuID.Text + "' And DocumentType='" + GridView3.Rows[i].Cells[1].Text + "' And (IFNULL(AIsICopy,'')='Yes' OR IFNULL(LIsICopy,'')='Yes') And Status!='Rejected'", "Attendance");
                if (D.Rows.Count > 0)
                {
                    GridView3.Rows[i].Cells[2].Text = GridView3.Rows[i].Cells[2].Text + " **";
                }
            }
        }
    }
}
