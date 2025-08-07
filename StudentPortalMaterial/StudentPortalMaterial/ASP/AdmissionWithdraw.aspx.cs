using MySql.Data.MySqlClient;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentPortalMaterial.ASP
{
    public partial class AdmissionWithdraw : System.Web.UI.Page
    {
        MySqlConnection conLinq;
        string studentID;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            //HttpContext.Current.Session["stuID"] = "1500240002";
            //HttpContext.Current.Session["RequestBy"] = "Self";
            //return;

            if (IsPostBack == false)
            {
                withdraw_status.Visible = false;
                if (Request.QueryString["RefNo"] != null && Request.QueryString["RequestBy"] != null)
                {
                    HttpContext.Current.Session["stuID"] = Export.DecryptWithoutHour(Request.QueryString["RefNo"].ToString());
                    HttpContext.Current.Session["RequestBy"] = Request.QueryString["RequestBy"].ToString();

                    //GetReasonList();
                    // Withdraw.Text = Export.DecryptWithoutHour(Request.QueryString["reason"].ToString());

                }
            }
        }

        [WebMethod]
        public static object getStudent()
        {
            if (HttpContext.Current.Session["stuID"] == null)
            {
                return (new { Message = "Error", JsonRequestBehavior.AllowGet });
            }
            DataTable dt = ExecuteMe.Select("Select *, DATE_FORMAT(DOB,'%Y-%m-%d') as 'DOB1' from student_master where Student_ID = '" + HttpContext.Current.Session["stuID"] + "'",Connection.Attendance.ToString());
            DataTable dt1 = ExecuteMe.Select("Select * from fee_stored where Student_ID = '" + HttpContext.Current.Session["stuID"] + "' and Session='"+dt.Rows[0]["Session"]+"'",Connection.Fee.ToString());
            studentDetails studentDetails = new studentDetails();
          
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    int diposite= Convert.ToInt32(dt1.Rows[0]["Paid"].ToString()) + Convert.ToInt32(dt1.Rows[0]["Security"].ToString()) + Convert.ToInt32(dt1.Rows[0]["Alumni"].ToString()) + Convert.ToInt32(dt1.Rows[0]["Extra2"].ToString()) + Convert.ToInt32(dt1.Rows[0]["Extra1"].ToString());
                    if (dt1.Rows[0]["FeeOf"].ToString() == "Academic")
                    {
                        studentDetails.academic_fee = diposite;
                    }
                    if (dt1.Rows[0]["FeeOf"].ToString() == "Hostel")
                    {
                        studentDetails.hostel_fee = diposite;
                    }
                    if (dt1.Rows[0]["FeeOf"].ToString() == "Mess")
                    {
                        studentDetails.mess_fee = diposite;
                    }
                    if (dt1.Rows[0]["FeeOf"].ToString() == "Bus")
                    {
                        studentDetails.bus_fee = diposite;
                    }
                }
            }
            if (dt.Rows.Count > 0)
            {

                studentDetails.student_id = dt.Rows[0]["Student_ID"].ToString();
                studentDetails.sregno = dt.Rows[0]["Mode_GLAU_Rgno"].ToString();
                studentDetails.student_name = dt.Rows[0]["Student_FName"].ToString();
                studentDetails.student_email = dt.Rows[0]["Email"].ToString();
                studentDetails.student_phone = dt.Rows[0]["Corr_Mob_Student"].ToString();
                studentDetails.student_course = dt.Rows[0]["Course"].ToString();
                studentDetails.student_branch = dt.Rows[0]["Branch"].ToString();
                studentDetails.student_father = dt.Rows[0]["Father_Name"].ToString();
                studentDetails.student_mother = dt.Rows[0]["Mother_Name"].ToString();
                studentDetails.student_dob = dt.Rows[0]["DOB1"].ToString();
                studentDetails.father_mobile = dt.Rows[0]["Corr_Mob_Father"].ToString();
                studentDetails.student_File = dt.Rows[0]["File_No"].ToString();
                return (new { Message = "Success", list = studentDetails, JsonRequestBehavior.AllowGet });
            }
            else
            {
                return (new { Message = "Error", JsonRequestBehavior.AllowGet });
            }

        }

        public class authorityDetails
        {
            public string CounsellorCode { get; set; }
            public string CounsellorName { get; set; }

        }

        [WebMethod]
        public static string getParent(string empCode)
        {
            if (HttpContext.Current.Session["stuID"] == null)
            {
                return "Error";
            }
            string immediateParent="";
            DataTable dt = ExecuteMe.Select("select Parent_Id,Child_Id,MemberCode,Node_Name from office_master where MemberCode = '" + empCode + "'", Connection.LMS.ToString());
            if (dt.Rows.Count > 0)
            {
               immediateParent = getImmediateParent(dt.Rows[0][0].ToString(), dt.Rows[0][1].ToString());
            }
            //return Json(new { immediateParent = immediateParent });
            return immediateParent;
        }

        [WebMethod]
        public static string getImmediateParent(string parent_id, string child_id)
        {
            if (HttpContext.Current.Session["stuID"] == null)
            {
                return "Error";
            }

            DataTable dt = ExecuteMe.Select("select Parent_Id,Child_Id,Node_Name,MemberCode from office_master where Parent_Id = " + child_id + "", Connection.LMS.ToString());

            if (dt.Rows[0][1].ToString() == "1")
            {
                return dt.Rows[0][2].ToString() + ',' + dt.Rows[0][3].ToString();
            }
            else
            {
                return getImmediateParent(dt.Rows[0][0].ToString(), dt.Rows[0][1].ToString());
            }

        }

        [WebMethod]
        public static string submitRequest(string AcHolderType, string AcHolderName, string AcNumber, string BranchName, string IFSCCode, string BankName, string Reason, string RequestBy, string MotherName,string Remark)
        {
            if (HttpContext.Current.Session["stuID"] == null)
            {
                return "Session Expired,To Continue Please Reopen Same Window";
            }
            try
            {

                if (MotherName != null && MotherName != "")
                {
                    string query2 = "update student_master set Mother_Name='" + MotherName + "' where Student_ID = '" + HttpContext.Current.Session["stuID"] + "'";
                    ExecuteMe.DeleteInsertUpdate(query2, "Student");
                }
                List<authorityDetails> authorityList = new List<authorityDetails>();
                DataTable dt1 = ExecuteMe.Select("Select Assigned_To,AssignedToName,CampusCode,Sourse_Course_Code,Tag,GLARegNo,SemType from lms.lead_master where Student_ID ='" + HttpContext.Current.Session["stuID"] + "'", Connection.LMS.ToString());
                
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    authorityList.Add(new authorityDetails
                    {
                        CounsellorCode = dt1.Rows[i]["Assigned_To"].ToString(),
                        CounsellorName = dt1.Rows[i]["AssignedToName"].ToString()
                    });
                }

                DataTable dtHOD = ExecuteMe.Select("SELECT Employee_Code,Employee_Name FROM gla_student_management.student_semester A,gla_student_management.myhierarchy B WHERE A.Course_Code=B.Course_Code  AND A.Semester=B.Semester AND ForPost='HOD' AND Student_ID=" + HttpContext.Current.Session["stuID"]);
                if (dtHOD.Rows.Count > 0)
                {
                    authorityList.Add(new authorityDetails
                    {
                        CounsellorCode = dtHOD.Rows[0]["Employee_Code"].ToString(),
                        CounsellorName =Export.ToTitle(dtHOD.Rows[0]["Employee_Name"].ToString())
                    });
                }
                //string obj = getParent(dt1.Rows[0][0].ToString());

                //if (!string.IsNullOrEmpty(obj))
                //{
                //    authorityList.Add(new authorityDetails
                //    {
                //        CounsellorCode = obj.Split(',')[1],
                //        CounsellorName = obj.Split(',')[0]
                //    });
                //}

               DataTable dtAuth = ExecuteMe.Select("SELECT Type,Text FROM other_values WHERE `Mode`='Admission Withdrwar Authority'", Connection.LMS.ToString());
                for (int i = 0; i < dtAuth.Rows.Count; i++)
                {
                    authorityList.Add(new authorityDetails
                    {
                        CounsellorCode = dtAuth.Rows[i]["Type"].ToString(),
                        CounsellorName = dtAuth.Rows[i]["Text"].ToString()
                    });
                }

                string query = "Insert into admission_withdraw_request (Session,InitiatedByName,InitiatedBy,Type,CurrentStatus,ContactNo,Email,InitiatedOn,AcHolderType,AcHolderName,AcNumber,BranchName,IFSCCode,BankName,Reason,Student_ID,FinalStatus,StudentRemark,Course,GLARegNo,CampusCode) Values((SELECT CurrentSession FROM gla_student_management.campus_session_mapping WHERE CampusCode=" + dt1.Rows[0]["CampusCode"].ToString() + " AND ApplicationCode=2 AND IsActive=1 and AdmissionSubSession='" + dt1.Rows[0]["SemType"].ToString() +"'),'" + RequestBy + "','" + HttpContext.Current.Session["stuID"] + "','Student','Requested','','',NOW(),'" + AcHolderType + "','" + AcHolderName + "','" + AcNumber + "','" + BranchName + "','" + IFSCCode + "','" + BankName + "','" + Reason + "','" + HttpContext.Current.Session["stuID"] + "','Requested','"+Remark.Replace("'","`")+"','"+dt1.Rows[0]["Tag"].ToString()+"','"+dt1.Rows[0]["GLARegNo"].ToString() + "','" + dt1.Rows[0]["CampusCode"].ToString() + "')";

                DataTable dt2 = ExecuteMe.Select(query, Connection.LMS.ToString());

                DataTable dt = ExecuteMe.Select("select Max(ReferenceNo) from admission_withdraw_request where Student_ID='" + HttpContext.Current.Session["stuID"] + "'", Connection.LMS.ToString());

                string insertedID = dt.Rows[0][0].ToString();

                authorityList.ForEach((authorityTemp =>
                {
                    string query1 = "Insert into admission_withdraw_authority (ReferenceNo,EmpCode,EmpName,AssignedOn) Values('" + insertedID + "','" + authorityTemp.CounsellorCode + "','" + authorityTemp.CounsellorName + "', NOW()) ";
                    ExecuteMe.DeleteInsertUpdate(query1, Connection.LMS.ToString());
                }));

                return "Success:"+ insertedID;
            }
            catch (Exception ex)
            {
                return "Some Error Occured,Please Try After Some Time";
            }

        }

        

        [WebMethod]
        public static object CheckRequest()
        {
            if (HttpContext.Current.Session["stuID"] == null)
            {
                return (new { Status = "Error", JsonRequestBehavior.AllowGet });
            }
            try
            {
                DataTable dt = ExecuteMe.Select("Select *, DATE_FORMAT(InitiatedOn,'%D %M %y') as 'CreatedOn' from admission_withdraw_request A,student_master_temp B where A.Student_ID=B.New_Student_ID and InitiatedBy = '" + HttpContext.Current.Session["stuID"] + "' and FinalStatus!='Deleted'", Connection.LMS.ToString());
                List<withdrawlRequest> withdrawlRequests = new List<withdrawlRequest>();
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        List<withdrawAuthority> authorityList = new List<withdrawAuthority>();
                        DataTable dt1 = ExecuteMe.Select("Select *, DATE_FORMAT(DoneOn,'%D %M') as 'ApprovedOn' from admission_withdraw_authority where ReferenceNo ='" + dt.Rows[i]["ReferenceNo"].ToString() + "'", Connection.LMS.ToString());
                        for (int j = 0; j < dt1.Rows.Count; j++)
                        {
                            authorityList.Add(new withdrawAuthority
                            {
                                ReferenceNo = dt1.Rows[j]["ReferenceNo"].ToString(),
                                EmpCode = dt1.Rows[j]["EmpCode"].ToString(),
                                EmpName = dt1.Rows[j]["EmpName"].ToString(),
                                AssignedOn = dt1.Rows[j]["AssignedOn"].ToString(),
                                ApprovedOn = dt1.Rows[j]["ApprovedOn"].ToString(),
                                Status = dt1.Rows[j]["Status"].ToString(),
                                Comment = dt1.Rows[j]["Comment"].ToString()
                            });
                        }

                        withdrawlRequests.Add(new withdrawlRequest
                        {
                            ReferenceNo = dt.Rows[i]["ReferenceNo"].ToString(),
                            RejectedReason = dt.Rows[i]["RejectedReason"].ToString(),
                            status = dt.Rows[i]["FinalStatus"].ToString(),
                            reason = dt.Rows[i]["Reason"].ToString(),
                            requestBy =Export.ToTitle(dt.Rows[i]["InitiatedByName"].ToString()),
                            requestDate = dt.Rows[i]["CreatedOn"].ToString(),
                            amountApproved = dt.Rows[i]["AmountApproved"].ToString(),
                            AcHolderType = dt.Rows[i]["AcHolderType"].ToString(),
                            AcHolderName =Export.ToTitle(dt.Rows[i]["AcHolderName"].ToString()),
                            AcNumber = dt.Rows[i]["AcNumber"].ToString(),
                            BranchName = dt.Rows[i]["BranchName"].ToString(),
                            IFSCCode = dt.Rows[i]["IFSCCode"].ToString(),
                            BankName = dt.Rows[i]["BankName"].ToString(),
                            GLARegNo = dt.Rows[i]["Mode_GLAU_Rgno"].ToString(),
                            Remark = dt.Rows[i]["StudentRemark"].ToString(),
                            MyFile =dt.Rows[i]["FileName"].ToString(),
                            authorityList= authorityList
                        });
                    }

                    
                    return (new { Request = withdrawlRequests, Status = "Success", JsonRequestBehavior.AllowGet });
                }
                else
                {
                    return (new { Status = "NoRequest", JsonRequestBehavior.AllowGet });
                }
            }
            catch (Exception ex)
            {
                return (new { Status = "Error", JsonRequestBehavior.AllowGet });
            }
        }
        

        [WebMethod]
        public static object GetReasonList()
        {
            List<reasonList> reasonList = new List<reasonList>();
            if (HttpContext.Current.Session["stuID"] == null)
            {
                return (new { message = "Error", list = reasonList });
            }
            DataTable dt = ExecuteMe.Select("SELECT Type FROM other_values WHERE `Mode`='Withdraw Reason' AND Text='Active' ORDER BY Type", Connection.LMS.ToString());
            
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    reasonList.Add(new reasonList
                    {
                        reason_name = dt.Rows[i]["Type"].ToString()
                    });
                }
                return (new { Message = "Success", list = reasonList, JsonRequestBehavior.AllowGet });

            }
            else
            {
                return (new { message = "Error" });
            }


        }

        [WebMethod]
        public static object RemoveRequest(string refno)
        {
            if (HttpContext.Current.Session["stuID"] == null || string.IsNullOrEmpty(refno))
            {
                return (new { message = "Error" });
            }
            try
            {
                ExecuteMe.DeleteInsertUpdate("UPDATE admission_withdraw_request SET FinalStatus='Deleted',IsDelete='Yes',DeletedOn=now(),DeletedBy='" + HttpContext.Current.Session["stuID"] + "' where ReferenceNo = " + refno, Connection.LMS.ToString());
                return (new { Message = "Success", JsonRequestBehavior.AllowGet });
            }
            catch (Exception ex)
            {
                return (new { message = "Error" });
            }
        }
        public class withdrawAuthority
        {
            public string ReferenceNo { get; set; }
            public string EmpCode { get; set; }
            public string EmpName { get; set; }
            public string AssignedOn { get; set; }
            public string ApprovedOn { get; set; }

            public string Status { get; set; }
            public string Comment { get; set; }
        }
        public class reasonList
        {
            public string reason_id { get; set; }
            public string reason_name { get; set; }
            public string reason_status { get; set; }
        }

        public class studentDetails
        {
            public string student_id { get; set; }
            public string student_name { get; set; }
            public string student_email { get; set; }
            public string student_phone { get; set; }
            public string student_address { get; set; }
            public string student_course { get; set; }
            public string student_branch { get; set; }
            public string student_semester { get; set; }
            public string student_section { get; set; }
            public string student_status { get; set; }
            public string student_father { get; set; }
            public string student_mother { get; set; }
            public string student_dob { get; set; }
            public string father_mobile { get; set; }
            public int academic_fee { get; set; } = 0;
            public int hostel_fee { get; set; } = 0;
            public int bus_fee { get; set; } = 0;
            public int mess_fee { get; set; } = 0;
            public int deduction_fee { get; set; } = 0;
            public string student_File { get; set; }
            public string sregno { get; set; }
        }

        public class withdrawlRequest
        {
            public string ReferenceNo { get; set; }
            public string RejectedReason { get; set; }
            public string status { get; set; }
            public string reason { get; set; }
            public string requestBy { get; set; }
            public string requestDate { get; set; }
            public string amountApproved { get; set; }
            public string contactFather { get; set; }
            public string AcHolderType { get; set; }
            public string AcHolderName { get; set; }
            public string AcNumber { get; set; }

            public string BranchName { get; set; }
            public string IFSCCode { get; set; }
            public string BankName { get; set; }
            public List<withdrawAuthority> authorityList { get; set; }
            public string GLARegNo { get; set; }
            public string Remark { get; set; }
            public string MyFile { get; set; }

        }
    }
}