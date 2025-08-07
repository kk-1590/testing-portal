using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Globalization;
using MySql.Data.MySqlClient;
using System.Configuration;
using StudentPortalMaterial.MyClass;
using System.Data;
using StudentPortalMaterial.Models;

namespace StudentPortalMaterial.ASP
{
    public partial class RegistrationAck : System.Web.UI.Page
    {
        MySqlConnection conLinq;

        string[] shortname = { "10th(M)", "10th(C)", "12th(M)", "12th(C)", "UG(M)", "PG(M)", "TC", "CC", "Aff(A)", "Aff(B)", "UNDER", "Med(C)", "Gap(C)", "Cast(C)", "Oth", "Photo", "Form", "UId" };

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
                        if (GridView2.Rows[k].Cells[7].Text == "No Dues")
                        {
                            GridView2.Rows[k].Cells[7].BackColor = System.Drawing.Color.LightGreen;
                        }
                        if (GridView2.Rows[k].Cells[7].Text == "Dues")
                        {
                            GridView2.Rows[k].Cells[7].BackColor = System.Drawing.Color.Red;
                            GridView2.Rows[k].Cells[7].ForeColor = System.Drawing.Color.White;
                        }
                        if (GridView2.Rows[k].Cells[7].Text == "Permit")
                        {
                            GridView2.Rows[k].Cells[7].BackColor = System.Drawing.Color.Orange;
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

        protected bool loaddocgrid(GridView HV, string id, out bool lockit, string sem)
        {
            lockit = false;

            bool mystat = false;

            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            string q = "";
            DataTable dtl = new DataTable();
            dtl.Columns.Add("SNO");
            dtl.Columns.Add("DOCTYPE");
            dtl.Columns.Add("DOCNAME");
            dtl.Columns.Add("UPLOADON");
            dtl.Columns.Add("APPON");
            dtl.Columns.Add("PHY");
            dtl.Columns.Add("STATUS");


            int tot = 0;
            int totupl = 0;

            int cnt = 0;
            {
                q = "Select  HIGHM,HIGHC,INTERM,INTERC,GRAD,POST_GRAD,TC,CHAR_CERT,AFF_A,AFF_B,UNDERTAKING,MED_CERT,GAP_CERT,CAST_CERT,OTHER,A.PHOTO,FORM,UUID from gla_student_management.student_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And B.New_Student_ID='" + id + "'";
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

                            q = "Select  Id,IFNULL(DATE_FORMAT(UploadedOn,'%d %b'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Approved',LockOn,NULL),'%d %b'),'---')  'APP',IFNULL(if(PhyType='Approved',DATE_FORMAT(PhyOn,'%d %b'),if(PhyType='Permit',CONCAT(CAST(DATE_FORMAT(PhyTill,'%d %b') as CHAR),' (P)'),'---')),'---') 'PHY' from lms.student_documents where New_Student_ID='" + id + "' And DocumentType='" + dt.Columns[k].ColumnName + "' And Status!='Rejected'";
                            MySqlDataAdapter da1 = new MySqlDataAdapter(q, conLinq);
                            DataTable dt1 = new DataTable();
                            da1.Fill(dt1);
                            if (dt1.Rows.Count > 0)
                            {
                                DR[3] = dt1.Rows[0]["UPL"].ToString();
                                DR[4] = dt1.Rows[0]["APP"].ToString();
                                DR[5] = dt1.Rows[0]["PHY"].ToString();

                                if (dt1.Rows[0]["UPL"].ToString() == "---")
                                {
                                    q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + sem + "' And New_Student_ID='" + id + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + DR[2] + "' ";
                                    MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                    DataTable dt11 = new DataTable();
                                    da11.Fill(dt11);

                                    if (dt11.Rows.Count > 0)
                                    {
                                        DR[3] = dt11.Rows[0]["Till"].ToString() + " (P)";
                                        DR[6] = "Permit";
                                    }
                                    else
                                    {
                                        mystat = true;
                                        DR[6] = "Not Upl.";
                                    }
                                }
                                else
                                {
                                    if (dt1.Rows[0]["APP"].ToString() == "---")
                                    {
                                        q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + sem + "' And New_Student_ID='" + id + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + DR[2] + "' ";
                                        MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                        DataTable dt11 = new DataTable();
                                        da11.Fill(dt11);

                                        if (dt11.Rows.Count > 0)
                                        {
                                            DR[4] = dt11.Rows[0]["Till"].ToString() + " (P)";
                                            DR[6] = "Permit";
                                        }
                                        else
                                        {
                                            mystat = true;
                                            DR[6] = "Not App.";
                                        }
                                    }
                                    else
                                    {
                                        if (dt1.Rows[0]["PHY"].ToString() != "---")
                                        {
                                            lockit = true;
                                            if (dt1.Rows[0]["PHY"].ToString().Contains("(P)"))
                                            {
                                                DR[6] = "Permit";
                                            }
                                            else
                                            {
                                                DR[6] = "Verified";
                                            }
                                        }
                                        else
                                        {
                                            DR[6] = "Not Ver.";
                                        }
                                    }
                                }
                            }
                            else
                            {
                                DR[3] = "---";
                                DR[4] = "---";
                                DR[5] = "---";
                                DR[6] = "Not Upl.";
                                q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + sem + "' And New_Student_ID='" + id + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + DR[2] + "' ";
                                MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                DataTable dt11 = new DataTable();
                                da11.Fill(dt11);

                                if (dt11.Rows.Count > 0)
                                {
                                    DR[3] = dt11.Rows[0]["Till"].ToString() + " (P)";
                                    DR[6] = "Permit";
                                }
                                else
                                {
                                    mystat = true;
                                    DR[6] = "Not Upl.";
                                }

                            }
                            dtl.Rows.Add(DR);
                            tot++;
                        }
                    }

                    HV.DataSource = dtl;
                    HV.DataBind();
                    for (int k = 0; k < HV.Rows.Count; k++)
                    {
                        HV.Rows[k].Cells[1].Visible = false;
                        HV.HeaderRow.Cells[1].Visible = false;

                        string DOCTYPE = HV.Rows[k].Cells[1].Text;
                        int myindex = Array.IndexOf(docs_title, DOCTYPE);
                        string geinto = docs_inside[myindex];

                        for (int c = 3; c <= HV.HeaderRow.Cells.Count - 1; c++)
                        {
                            if (HV.Rows[k].Cells[c].Text.Contains("(P)") || HV.Rows[k].Cells[c].Text.Contains("Permit"))
                            {
                                HV.Rows[k].Cells[c].BackColor = System.Drawing.Color.Orange;
                            }
                            if (HV.Rows[k].Cells[c].Text.Contains("Verified"))
                            {
                                HV.Rows[k].Cells[c].BackColor = System.Drawing.Color.LightGreen;
                            }
                            if (HV.Rows[k].Cells[c].Text.Contains("Not App.") || HV.Rows[k].Cells[c].Text.Contains("Not Upl."))
                            {
                                HV.Rows[k].Cells[c].BackColor = System.Drawing.Color.Red;
                                HV.Rows[k].Cells[c].ForeColor = System.Drawing.Color.White;
                            }
                            if (HV.Rows[k].Cells[c].Text.Contains("Not Ver."))
                            {
                                HV.Rows[k].Cells[c].BackColor = System.Drawing.Color.LightBlue;

                            }
                            HV.Rows[k].Cells[c].Text = HV.Rows[k].Cells[c].Text.Replace("---", "");
                        }

                    }
                }
            }
            return mystat;
        }

        string[] grad_title = { "SEM_I", "SEM_II", "SEM_III", "SEM_IV", "SEM_V", "SEM_VI", "SEM_VII", "SEM_VIII" };
        string[] grad_inside = { "GRADUATION/SEM_I", "GRADUATION/SEM_II", "GRADUATION/SEM_III", "GRADUATION/SEM_IV", "GRADUATION/SEM_V", "GRADUATION/SEM_VI", "GRADUATION/SEM_VII", "GRADUATION/SEM_VIII" };
        string[] grad_text = { "Semester/Year - I", "Semester/Year - II", "Semester/Year - III", "Semester/Year - IV", "Semester/Year - V", "Semester/Year - VI", "Semester/Year - VII", "Semester/Year - VIII" };

        protected bool setupadditionaldocs(GridView HV, string id, out bool lockit, string sem)
        {
            lockit = false;

            bool mystat = false;

            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            string q = "";
            DataTable dtl = new DataTable();
            dtl.Columns.Add("SNO");
            dtl.Columns.Add("DOCTYPE");
            dtl.Columns.Add("DOCNAME");
            dtl.Columns.Add("UPLOADON");
            dtl.Columns.Add("APPON");
            dtl.Columns.Add("PHY");
            dtl.Columns.Add("STATUS");


            int tot = 0;
            int totupl = 0;

            int cnt = 0;
            {
                q = "Select  SEM_I,SEM_II,SEM_III,SEM_IV,SEM_V,SEM_VI,SEM_VII,SEM_VIII from gla_student_management.student_extra_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And B.New_Student_ID='" + id + "'";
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

                            q = "Select  Id,IFNULL(DATE_FORMAT(UploadedOn,'%d %b'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Approved',LockOn,NULL),'%d %b'),'---')  'APP',IFNULL(if(PhyType='Approved',DATE_FORMAT(PhyOn,'%d %b'),if(PhyType='Permit',CONCAT(CAST(DATE_FORMAT(PhyTill,'%d %b') as CHAR),' (P)'),'---')),'---') 'PHY' from lms.student_documents where New_Student_ID='" + id + "' And DocumentType='" + dt.Columns[k].ColumnName + "' And Status!='Rejected'";
                            MySqlDataAdapter da1 = new MySqlDataAdapter(q, conLinq);
                            DataTable dt1 = new DataTable();
                            da1.Fill(dt1);
                            if (dt1.Rows.Count > 0)
                            {
                                DR[3] = dt1.Rows[0]["UPL"].ToString();
                                DR[4] = dt1.Rows[0]["APP"].ToString();
                                DR[5] = dt1.Rows[0]["PHY"].ToString();

                                if (dt1.Rows[0]["UPL"].ToString() == "---")
                                {
                                    q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + sem + "' And New_Student_ID='" + id + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + DR[2] + "' ";
                                    MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                    DataTable dt11 = new DataTable();
                                    da11.Fill(dt11);

                                    if (dt11.Rows.Count > 0)
                                    {
                                        DR[3] = dt11.Rows[0]["Till"].ToString() + " (P)";
                                        DR[6] = "Permit";
                                    }
                                    else
                                    {
                                        mystat = true;
                                        DR[6] = "Not Upl.";
                                    }
                                }
                                else
                                {
                                    if (dt1.Rows[0]["APP"].ToString() == "---")
                                    {
                                        q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + sem + "' And New_Student_ID='" + id + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + DR[2] + "' ";
                                        MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                        DataTable dt11 = new DataTable();
                                        da11.Fill(dt11);

                                        if (dt11.Rows.Count > 0)
                                        {
                                            DR[4] = dt11.Rows[0]["Till"].ToString() + " (P)";
                                            DR[6] = "Permit";
                                        }
                                        else
                                        {
                                            mystat = true;
                                            DR[6] = "Not App.";
                                        }
                                    }
                                    else
                                    {
                                        if (dt1.Rows[0]["PHY"].ToString() != "---")
                                        {
                                            lockit = true;
                                            if (dt1.Rows[0]["PHY"].ToString().Contains("(P)"))
                                            {
                                                DR[6] = "Permit";
                                            }
                                            else
                                            {
                                                DR[6] = "Verified";
                                            }
                                        }
                                        else
                                        {
                                            DR[6] = "Not Ver.";
                                        }
                                    }
                                }
                            }
                            else
                            {
                                DR[3] = "---";
                                DR[4] = "---";
                                DR[5] = "---";
                                DR[6] = "Not Upl.";
                                q = "Select IF(PermissionTill is NULL,'Cleared',DATE_FORMAT(PermissionTill,'%d %b')) 'Till',SUBSTRING_INDEX(ApprovedBy,'#',-1) 'By' from lms.student_permission where PermissionSession='" + Label39.Text + "' And PermissionSemester='" + sem + "' And New_Student_ID='" + id + "' And `Status`!='Deleted' And PermissionType='Document' And PermissionFor='" + DR[2] + "' ";
                                MySqlDataAdapter da11 = new MySqlDataAdapter(q, conLinq);
                                DataTable dt11 = new DataTable();
                                da11.Fill(dt11);

                                if (dt11.Rows.Count > 0)
                                {
                                    DR[3] = dt11.Rows[0]["Till"].ToString() + " (P)";
                                    DR[6] = "Permit";
                                }
                                else
                                {
                                    mystat = true;
                                    DR[6] = "Not Upl.";
                                }

                            }
                            dtl.Rows.Add(DR);
                            tot++;
                        }
                    }

                    HV.DataSource = dtl;
                    HV.DataBind();
                    for (int k = 0; k < HV.Rows.Count; k++)
                    {
                        HV.Rows[k].Cells[1].Visible = false;
                        HV.HeaderRow.Cells[1].Visible = false;

                        string DOCTYPE = HV.Rows[k].Cells[1].Text;
                        int myindex = Array.IndexOf(grad_title, DOCTYPE);
                        string geinto = grad_inside[myindex];

                        for (int c = 3; c <= HV.HeaderRow.Cells.Count - 1; c++)
                        {
                            if (HV.Rows[k].Cells[c].Text.Contains("(P)") || HV.Rows[k].Cells[c].Text.Contains("Permit"))
                            {
                                HV.Rows[k].Cells[c].BackColor = System.Drawing.Color.Orange;
                            }
                            if (HV.Rows[k].Cells[c].Text.Contains("Verified"))
                            {
                                HV.Rows[k].Cells[c].BackColor = System.Drawing.Color.LightGreen;
                            }
                            if (HV.Rows[k].Cells[c].Text.Contains("Not App.") || HV.Rows[k].Cells[c].Text.Contains("Not Upl."))
                            {
                                HV.Rows[k].Cells[c].BackColor = System.Drawing.Color.Red;
                                HV.Rows[k].Cells[c].ForeColor = System.Drawing.Color.White;
                            }
                            if (HV.Rows[k].Cells[c].Text.Contains("Not Ver."))
                            {
                                HV.Rows[k].Cells[c].BackColor = System.Drawing.Color.LightBlue;

                            }
                            HV.Rows[k].Cells[c].Text = HV.Rows[k].Cells[c].Text.Replace("---", "");
                        }

                    }
                }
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
                DataTable dtLmsSession = ExecuteMe.Select("SELECT A.CurrentSession as CurrentSession FROM gla_student_management.campus_session_mapping A,gla_student_management.student_semester B WHERE A.CampusCode=B.CampusCode AND ApplicationCode=2 AND A.AdmissionSubSession=B.AdmissionSubSession AND A.IsActive=1 AND Student_ID='" + StuID.Text + "'", Connection.Attendance.ToString());

                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
                string q = "(SELECT '' as 'SNO',DATE_FORMAT(now(),'%d %b, %y') 'Abhi',A.Admission_Office 'Office',A.Mode_GLAU_Rgno 'GLAReg',E.Student_FName 'Name',Tag as  'Course',Tag as 'MyTag',A.Semester as 'MySem',A.Semester as 'MySem',A.Session as 'Session',C.MinQual,E.Father_Name,E.Mother_Name,DATE_FORMAT(E.DOB,'%d/%m/%Y') 'DOB',E.Father_Occupation,E.Mother_Occupation,Trim(Concat(if(E.Corr_HNO !='',E.Corr_HNO,''),if(E.Corr_Area!='',CONCAT(', ',E.Corr_Area),''),if(E.Corr_Post!='',CONCAT(', ',E.Corr_Post),''),if(E.Corr_District!='',CONCAT(', ',E.Corr_District),''),if(E.Corr_State!='',CONCAT(', ',E.Corr_State),''),if(E.Corr_Pin!='',CONCAT('-',E.Corr_Pin),''),if(E.Corr_Country!='',CONCAT(', ',E.Corr_Country),''))) 'Address',Trim(Concat(if(E.Per_HNO !='',E.Per_HNO,''),if(E.Per_Area!='',CONCAT(', ',E.Per_Area),''),if(E.Per_Post!='',CONCAT(', ',E.Per_Post),''),if(E.Per_District!='',CONCAT(', ',E.Per_District),''),if(E.Per_State!='',CONCAT(', ',E.Per_State),''),if(E.Per_Pin!='',CONCAT('-',E.Per_Pin),''),if(E.Per_Country!='',CONCAT(', ',E.Per_Country),''))) 'PerAddress',C.Course_Duration,C.Code,E.High_Board,E.High_Year,E.Inter_Board,E.Inter_Year,E.Grad_Board,E.Grad_Year,E.PG_Board,E.PG_Year,E.Mode_GLAU_Marks_Obt as 'GLAET',E.Corr_Mob_Student,E.Corr_Mob_Father,E.Email,if(UPPER(E.Gender)='MALE','Male','Female') 'Sex' FROM lms.student_master_temp A, gla_student_management.student_documents B,gla_student_management.course C,gla_student_management.student_semester D,gla_student_management.student_master E where  D.Status not in ('LT','I') And  A.New_Student_ID=E.Student_ID And A.New_Student_ID=B.Student_ID And D.Course_Code=C.`Code` And A.New_Student_ID=D.Student_ID And A.New_Student_ID='" + StuID.Text + "' And A.`Session`='"+ dtLmsSession.Rows[0][0].ToString() + "'  Order By A.Admission_Office,E.Student_FName)";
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
                if (Request.QueryString["RequestFor"] != null && Request.QueryString["RequestBy"] != null)
                {
                    try
                    {
                        StuID.Text = Request.QueryString["RequestFor"].ToString();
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
                                bool lockme = false;
                                bool lockme2 = false;
                                bool docdues = loaddocgrid(GridView1, StuID.Text, out lockme, mysem.Text);
                                bool adddocdues = setupadditionaldocs(GridView3, StuID.Text, out lockme2, mysem.Text);
                                bool feedues = loadfeedues();

                                string q = "Select CAST(DATE_FORMAT(SubmitOn,'%b %d, %Y') AS CHAR) as 'SubmitOn',AppOn from gla_student_management.registrations where ID='" + StuID.Text + "'";
                                MySqlDataAdapter da1 = new MySqlDataAdapter(q, conLinq);
                                DataTable dt1 = new DataTable();
                                da1.Fill(dt1);
                                if (dt1.Rows.Count > 0)
                                {
                                    if (dt1.Rows[0][0].ToString().Length > 0)
                                    {
                                        Label41.Text = "Submitted On " + dt1.Rows[0][0].ToString();
                                        Label41.ForeColor = System.Drawing.Color.Black;
                                        Label41.BackColor = System.Drawing.Color.LightGreen;
                                    }
                                    if (dt1.Rows[0][1].ToString().Length > 0)
                                    {
                                        Label42.Text = "Registered On " + dt1.Rows[0][1].ToString();
                                        Label42.ForeColor = System.Drawing.Color.Black;
                                        Label42.BackColor = System.Drawing.Color.LightGreen;
                                    }
                                }
                                setresident();
                            }
                            {
                                string baseurl = "https://glauniversity.in";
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
                        }

                        else
                        {
                            my.Visible = false;
                        }
                    }
                    catch (Exception E)
                    {
                        Label39.Text = E.Message;
                    }
                }
                else
                {
                    my.Visible = false;
                }
            }
        }
    }
}