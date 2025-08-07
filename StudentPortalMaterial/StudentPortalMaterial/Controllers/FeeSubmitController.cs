using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentPortalMaterial.Models;
using StudentPortal.Models;
using StudentPortalMaterial.ModelParam;
using Org.BouncyCastle.Asn1.Ocsp;
using StudentPortalMaterial.WebApi;
using System.Runtime.InteropServices;
using DocumentFormat.OpenXml.Bibliography;
using System.IO;

namespace StudentPortalMaterial.Controllers
{
    public class FeeSubmitController : Controller
    {
        // GET: FeeSubmit
        public ActionResult FeeSubmit(string Roll="")
        {
            if (!string.IsNullOrEmpty(Roll))
            {
                Export.SessionReAssign(Export.Decrypt(Roll));
            }

            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("AllowStudentChallan"))
            {
                string[] str = Session["Details"].ToString().Split('#');
                string nextsemester = nextsem(str[3], str[2], Session["Student_ID"].ToString());
                if (nextsemester == "")
                {
                    TempData["NextSem"] = str[2];
                }
                else
                {
                    TempData["NextSem"] = nextsemester;
                }
                {
                    DataTable dtType = ExecuteMe.Select("Select A.Col1,B.`Session` from student_admission_extra_details A,student_master B where A.Student_ID=B.Student_ID AND A.Student_ID='" + Session["Student_ID"].ToString() + "'", "Student");
                    TempData["AType"] = dtType.Rows[0]["Col1"].ToString();
                    TempData["ASession"] = dtType.Rows[0]["Session"].ToString();
                }
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
            
        }

        [HttpPost]
        public ActionResult LoadBasicData()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            List<string> list = new List<string>();
            List<string> list2 = new List<string>();
            list.Add("Academic");
            list.Add("Hostel");
            list.Add("Mess");
            list.Add("Bus");
            list.Add("Other");
            DataTable dtCha = ExecuteMe.Select("SELECT HostelChallan,MessChallan,BusChallan,OtherChallan,AcademicChallan FROM prepfeedbacktypes", "Student");
            foreach (string s in list)
            {
                if (dtCha.Rows[0][s + "Challan"].ToString() == "Yes")
                {
                    DataTable dt = ExecuteMe.Select("SELECT * FROM `barredme` where University_RollNo='" + Session["Student_RNO"] + "' AND `Status`='Block' AND Type='" + s + "';", "Student");
                    if (dt.Rows.Count <= 0) list2.Add(s);
                }
            }
            DataTable dtD = ExecuteMe.Select("SELECT Employee_Name,Email_ID,ContactNo,ForType FROM fee_contact_heads", "Fee");
            List<object> listD = new List<object>();
            for (int i = 0; i < dtD.Rows.Count; i++)
            {
                listD.Add(new
                {
                    Name = dtD.Rows[i]["Employee_Name"],
                    Email = dtD.Rows[i]["Email_ID"],
                    Mob = dtD.Rows[i]["ContactNo"],
                    Type = dtD.Rows[i]["ForType"],
                });
            }
            return Json(new { list2 = list2,listD= listD },JsonRequestBehavior.DenyGet);
        }
        public string nextsem(string CourseCode,string mySem,string Id)
        {
            string q = "select * from fee_management.current_fee_session where Extra!=Hostel and AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "'";            
            DataTable dt211 = ExecuteMe.Select(q, "Student");
            if (dt211.Rows.Count > 0)
            {
                string ForSem = "", CCourseCode = "", Gender = "", MyAdmitMode = "";
                int CampusCode = 0;
                Export.GetHostelBasicInfo(Id, dt211.Rows[0]["Hostel"].ToString(), out ForSem, out MyAdmitMode, out CCourseCode, out Gender,out CampusCode);
                return ForSem;             
            }
            return "";
        }

        [HttpPost]
        public ActionResult FeeTypeChange(Authenticate Auth)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string FeeType = Auth.Username;
            string sem = Session["Details"].ToString().Split('#')[2];
            List<string> PaymentType = new List<string>();
            List<MyDD> category = new List<MyDD>();
            List<FeeDetailsReturn> feelist = new List<FeeDetailsReturn>();
            FeeDetailsReturn FeeData = new FeeDetailsReturn();
            string reMsg = "";
            {
                string stat = current_fee_session(FeeType, sem);
                if (stat != "Success")
                {
                    reMsg = stat;
                }
                else
                {
                    if (FeeType == "Academic")
                    {
                        feelist.Clear();
                        DataTable dt1 = ExecuteMe.Select("Select if(Type like '%Full%','Full','Half') 'Type',Paid from fee_management.fee_stored where FeeOf='" + FeeType + "' And Session='" + TempData.Peek("FeeSession").ToString() + "' And Student_ID ='" + Session["Student_ID"].ToString() + "'", "Student");
                        if (dt1.Rows.Count > 0 && Convert.ToInt32(dt1.Rows[0]["Paid"].ToString()) > 0)
                        {

                            DataTable dtCheckAacd = ExecuteMe.Select("SELECT * FROM payment_transactions A,gla_student_management.student_semester B WHERE  A.`Session`=B.MySes And B.MySes>='" + Session[Application.AMS.ToString()] + "' and (A.Student_ID=B.Student_ID or A.ConvertedId=B.Student_ID) AND B.Student_ID='" + Session["Student_ID"] + "'   AND A.Status in ('Success','In-Process')", "Fee");

                            if (dtCheckAacd.Rows.Count > 0)
                            {
                                if (dt1.Rows[0][0].ToString() == "Full")
                                {
                                    DataTable dtStu = MyConnections.Select($"SELECT 1 FROM gla_student_management.student_semester A,gla_student_management.course_reg B WHERE A.CampusCode=B.CampusCode AND A.AdmissionSubSession=B.AdmissionSubSession AND A.Course_Code=B.Course_Code AND A.Semester=B.Semester AND B.DisableFullFeeTypeIf80NotSubmitted=1 AND  A.Student_ID='{Session["Student_ID"]}';", "Fee");
                                    // if block for 80% fee submission check
                                    if (dtStu.Rows.Count > 0)
                                    {
                                        DataTable dtStored = MyConnections.Select("SELECT CAST(IF(`Full` IS NULL,0, FULL) + IF(AlumniR IS NULL,0,AlumniR) + IF(Extra1R IS NULL,0,Extra1R)+ IF(Extra2R IS NULL, 0,Extra2R) + IF(BroughtDown IS NULL,0,BroughtDown)-IF(CarryForward IS NULL,0,CarryForward) + IF(SecurityAmount is NULL,0,SecurityAmount) as CHAR) 'Required',CAST(IF(Paid is NULL,0,Paid) + IF(Security is NULL,0,Security)+IF(Alumni is NULL,0,Alumni)+IF(Extra1 is NULL,0,Extra1) + IF(Rebate IS NULL OR Rebate=0,0,Rebate) +IF(Extra2 is NULL,0,Extra2)-IF(Excess is NULL,0,Excess) AS CHAR) ' Submitted' FROM `fee_stored` where Student_ID=" + Session["Student_ID"].ToString() + " AND `Session`='" + TempData.Peek("FeeSession").ToString() + "' AND FeeOf='Academic';", "Fee");

                                        if (dtStored.Rows.Count > 0)
                                        {
                                            double Required = Convert.ToDouble(dtStored.Rows[0]["Required"].ToString());
                                            double Submitted = Convert.ToDouble(dtStored.Rows[0]["Submitted"].ToString());

                                            double Percent = Required <= 0.0 ? 0 : (Submitted / Required) * 100;

                                            if (Percent >= 80)
                                            {
                                                PaymentType.Add("");
                                                PaymentType.Add(dt1.Rows[0][0].ToString());
                                            }
                                            else
                                            {
                                                PaymentType.Add("");
                                                PaymentType.Add("Two Installment");
                                            }
                                        }
                                        else
                                        {
                                            PaymentType.Add("");
                                            PaymentType.Add(dt1.Rows[0][0].ToString());
                                        }
                                    }
                                    else
                                    {
                                        PaymentType.Add("");
                                        PaymentType.Add(dt1.Rows[0][0].ToString());
                                    }
                                }
                                else
                                {
                                    PaymentType.Add("");
                                    PaymentType.Add(dt1.Rows[0][0].ToString());
                                }
                            }
                            else
                            {
                                PaymentType.Add("");
                                PaymentType.Add("Full Payment");
                                PaymentType.Add("Two Installment");
                            }
                        }
                        else
                        {
                            PaymentType.Add("");
                            PaymentType.Add("Full Payment");
                            PaymentType.Add("Two Installment");
                        }
                    }
                    else
                    {
                        PaymentType.Add("Full Payment");
                    }
                }
            }
            Session["fList"] = FeeData;
            string sess2 = TempData.Peek("FeeSession").ToString();
            return Json(new { list = PaymentType, cate = category, reMsg, sess2, flist = feelist }, JsonRequestBehavior.AllowGet);
        }
        protected string current_fee_session(string FeeType, string mysem)
        {
            string sess = "";
            string q = "";

            Export.CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", Session["Student_ID"].ToString());

            TempData["AllowAcadSem"] = "0";

            if (CBC.Found && CBC.StudentSession != "" && CBC.StudentSession != "NA")
            {
                sess = CBC.StudentSession;
                TempData["AllowAcadSem"] = CBC.AllowAcadSem;
                TempData.Keep("AllowAcadSem");
            }

            if (sess == "" || (mysem != "PO" && FeeType == "Hostel"))
            {
                var stuID = (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString());
                var Balance = 0;
                var BalanceSes = string.Empty;

                var prevDues = Export.GetPreviousDues(stuID, Session["AddType"].ToString(), out BalanceSes, out Balance);

                if (!prevDues)
                {
                    if(sess=="")
                    {
                        q = "Select " + FeeType + " from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "' ";
                    }
                    else
                    {
                        q = "Select " + FeeType + " from fee_management.current_fee_session where " + FeeType + " >'" + sess + "' and AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "'";
                    }
                    
                    DataTable dt1 = ExecuteMe.Select(q, "Student");
                    if (dt1.Rows.Count > 0) sess = dt1.Rows[0][0].ToString();
                }
                else
                {
                    sess = BalanceSes;
                }
            }

            if (FeeType != "Hostel" && mysem != "PO" && FeeType != "Other")
            {
                q = "Select * from student_semester where MySes is not null And Student_ID='" + Session["Student_ID"].ToString() + "' And MySes='" + sess + "'";
                DataTable dt1 = ExecuteMe.Select(q, "Student");
                if (dt1.Rows.Count > 0)
                {
                    TempData["FeeSession"] = sess;
                    return "Success";
                }
                else
                {
                    //If block added for student who are not promoted to next session but still trying to pay fee (Anshy Sir : 12-11-2024)
                    DataTable dtSemSession=ExecuteMe.Select("Select IFNULL(MySes,'') 'MySes' from student_semester where Student_ID='" + Session["Student_ID"].ToString() + "'", "Student");
                    if (dtSemSession.Rows.Count > 0 && dtSemSession.Rows[0]["MySes"].ToString().Length > 0)
                    {
                        TempData["FeeSession"] = dtSemSession.Rows[0]["MySes"].ToString();
                        TempData.Keep("FeeSession");
                        return "Success";
                    }
                    else
                    {
                        TempData["FeeSession"] = "---";
                        return "Sorry! Your Are Not Promoted To Session " + sess + ". So You Can Not Print " + FeeType + " Fee Challan Now... Kindly Contact To Concerned A/C Office";
                    }
                }
            }
            else
            {
                TempData["FeeSession"] = sess;
                TempData.Keep("FeeSession");
                return "Success";
            }

        }

        [HttpPost]
        public ActionResult FeeModeChange(Authenticate auth)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<MyDD> list = new List<MyDD>();
            List<FeeDetailsReturn> feelist = new List<FeeDetailsReturn>();
            FeeDetailsReturn FeeData = new FeeDetailsReturn();
            FeeData.Message = "Success";
            string PayMode = auth.Username;
            if (PayMode != "")
            {

                list = load_option(auth.LoginType, auth.Username);                

                if (auth.LoginType != "Other")
                {
                    FeeData = mybal(auth.LoginType, PayMode, "");                    
                    feelist.Add(FeeData);
                    Session["fList"] = FeeData;
                }
                else
                {
                    FeeData.Message = "Error";
                    feelist.Add(FeeData);
                }
            }
            return Json(new { list = list, flist = feelist }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult CategoryChange(Authenticate auth)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string FeeType = auth.Password;
            string FeeMode = auth.LoginType;
            string Category = auth.Username;
            List<FeeDetailsReturn> feelist = new List<FeeDetailsReturn>();
            FeeDetailsReturn FeeData = new FeeDetailsReturn();
            FeeData.FeeAmmount = "0";
            FeeData.Security = "0";
            FeeData.PrevBal = "0";
            FeeData.AnyOther = "0";
            FeeData.ExamSummer = "0";
            FeeData.AlumniFee = "0";
            FeeData.Fine = "0";
            FeeData.Misc = "0";
            FeeData.MinAmount = "0";
            if (Category != "")
            {
                if (FeeType != "Other")
                {
                    FeeData = mybal(FeeType, FeeMode, Category);
                }
                else
                {
                   
                    string[] splt = Category.Split('#');
                    if (splt[2] == "Extra1")
                    {
                        FeeData.ExamSummer = splt[3];
                    }
                    else
                    {
                        if (Category.Contains("Academic#Library Fine#Miss#1"))
                        {
                            string amt =Export.GetLibFineAmount(Session["Student_ID"].ToString());
                            FeeData.Misc = amt;
                        }
                        else
                        {
                            FeeData.Misc = splt[3];
                        }
                    }                    
                }
            }
            feelist.Add(FeeData);
            return Json(new { flist = feelist },JsonRequestBehavior.AllowGet);
        }
        protected List<MyDD> load_option(string FeeType,string FeeMode)
        {
            string[] str = Session["Details"].ToString().Split('#');
            string admtype = TempData.Peek("AType").ToString();
            List<MyDD> Category = new List<MyDD>();
            if (FeeType == "Other")
            {
                Category.Add(new MyDD {Text= "Fee Of", Value= "" });
                DataTable Other = ExecuteMe.Select("(Select Head as 'Text',CAST(CONCAT(Account,'#',Head,'#',ForColumn,'#',CAST(FeeAmount as CHAR),'#',IF(Account!='Academic',HeadCategory,'" + admtype + "')) as CHAR) as 'Value' from otherfeestructure where `Status`='Active' And `Session`='" + TempData.Peek("FeeSession").ToString() + "' And FeeAmount>0 And (CourseCode='" + str[3] + "' And Semester='" + str[2] + "') and FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ORDER BY Account,Head) UNION (Select Head as 'Text',CAST(CONCAT(Account,'#',Head,'#',ForColumn,'#',CAST(FeeAmount as CHAR),'#',IF(Account!='Academic',HeadCategory,'" + admtype + "')) as CHAR) as 'Value' from otherfeestructure where `Status`='Active' And `Session`='" + TempData.Peek("FeeSession").ToString() + "' And FeeAmount>0 And (CourseCode='-1' And Semester='All') and FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) And Head not in (Select Head from otherfeestructure where `Status`='Active' And `Session`='" + TempData.Peek("FeeSession").ToString() + "' And FeeAmount>0 And (CourseCode='" + str[3] + "' And Semester='" + str[2] + "') and FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ORDER BY Account,Head) ORDER BY Account,Head);", "Fee");
                if (Other.Rows.Count > 0)
                {
                    foreach (DataRow DR in Other.Rows)
                    {
                        Category.Add(new MyDD { Text = DR["Text"].ToString(), Value = DR["Value"].ToString() });                        
                    }
                }
            }

            if (FeeType == "Academic")
            {
                Category.Add(new MyDD { Text = "Type", Value = "" });
                Category.Add(new MyDD {Text= admtype, Value= admtype});
            }
            if (FeeType == "Hostel")
            {
                string q = "Select Remarks,AdditionalHead from fee_management.fee_stored where FeeOf='Hostel' And `Session` = '" + TempData.Peek("FeeSession").ToString() + "' And Student_ID ='" + Session["Student_ID"].ToString() + "'";
                DataTable dt11_ = ExecuteMe.Select(q,"Student");
                
                if (dt11_.Rows.Count > 0 && dt11_.Rows[0][0].ToString().Trim() != "" && dt11_.Rows[0][1].ToString().Trim() != "" && dt11_.Rows[0][0].ToString().Trim() != "No")
                {
                    Category.Add(new MyDD { Text = "Seater", Value = "" });
                    string seater = dt11_.Rows[0][0].ToString().Trim() != "" ? (dt11_.Rows[0][1].ToString().Trim()+" / "+dt11_.Rows[0][0].ToString().Trim()) : "Overall";
                    Category.Add(new MyDD { Text = seater, Value = dt11_.Rows[0][1].ToString().Trim() + "#" + dt11_.Rows[0][0].ToString().Trim() });
                }
                else
                {
                    string ss = GetAvailableSeater(str[3], TempData.Peek("NextSem").ToString(), TempData.Peek("FeeSession").ToString(), str[11].ToUpper());
                    string[] sslt = ss.Split(',');
                    Category.Clear();
                    Category.Add(new MyDD { Text = "Seater", Value = "" });
                    Category.Add(new MyDD { Text = "No Hostel", Value = "No Hostel#No" });
                    if (ss.Trim().Length > 0)
                    {
                        for (int k = 0; k < sslt.Length; k++)
                        {
                            Category.Add(new MyDD { Text = sslt[k], Value = sslt[k].Replace(" / ", "#") });
                        }
                    }
                }

            }
            if (FeeType == "Mess")
            {
                Category.Add(new MyDD { Text = "Type", Value = "" });
                Category.Add(new MyDD { Text = "Overall", Value = "Overall" });
            }
            if (FeeType == "Bus")
            {
                DataTable dt11 = ExecuteMe.Select("Select Remarks from fee_management.fee_stored where FeeOf='Bus' And `Session`='" + TempData.Peek("FeeSession").ToString() + "' And Student_ID ='" + Session["Student_ID"].ToString() + "'", "Fee");

                if (dt11.Rows.Count > 0)
                {
                    string st = dt11.Rows[0][0].ToString().Trim() != "" ? dt11.Rows[0][0].ToString().Trim() : "Overall";
                    Category.Add(new MyDD { Text = st, Value = st });
                }
                else
                {
                    DataTable dt111 = ExecuteMe.Select("Select Stopages from stopages where Col2='" + TempData.Peek("FeeSession").ToString() + "' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ORDER BY Stopages", "Fee");
                    if (dt111.Rows.Count > 0)
                    {
                        Category.Add(new MyDD { Text = "Stopage", Value = "" });
                        for (int k = 0; k < dt111.Rows.Count; k++)
                            Category.Add(new MyDD { Text = dt111.Rows[k][0].ToString(), Value = dt111.Rows[k][0].ToString() });
                    }
                }
            }
            return Category;
        }


        public FeeDetailsReturn SetExistingFeeStructure(string FeeType, string PaymentMode, string Category,string ForSem,string CCode,string Ses,string StudentID)
        {
            int AnyPreBalance = 0;
            int MinAmount = 0;
            int sec = 0;
            int tut = 0;
            int prevbal = 0;
            int alumnifee = 0;

            int examfee = 0;
            int otherfee = 0;

            int fine = 0;

            bool NewStructureRequired  = true;
            string Message = "Error";

            if (FeeType != "" && PaymentMode != "" && Category != "" && ForSem != "")
            {
                //DataTable D = ExecuteMe.Select("Select Type,`Full`,Half,ExtraRequired,Paid,IFNULL(Rebate,0) 'Rebate',SecurityAmount,`Security`,AlumniR,Alumni,Extra1R,Extra1,Extra2R,Extra2,Excess,BroughtDown,CarryForward from fee_management.fee_stored where Student_ID='" + StudentID + "' And `Session`='" + Ses + "' And FeeOf='" + FeeType + "';", "Attendance");

                 DataTable D = ExecuteMe.Select("Select Type,`Full`,Half,ExtraRequired,Paid,IFNULL(Rebate,0) 'Rebate',SecurityAmount,`Security`,AlumniR,Alumni,IFNULL((SELECT MAX(Amount) from fee_management.emmersion_mess_fee_mapping WHERE `Code`="+CCode+ " AND FeeFor='"+FeeType+ "' And `Session`='" + Ses + "' AND Sem=(SELECT Semester FROM gla_student_management.student_semester WHERE Student_ID='" + StudentID + "') AND Active=1 AND Amount>0 AND EndDate>=NOW()),Extra1R) as Extra1R,Extra1,Extra2R,Extra2,Excess,BroughtDown,CarryForward from fee_management.fee_stored where Student_ID='" + StudentID + "' And `Session`='" + Ses + "' And FeeOf='" + FeeType + "';", "Attendance");

                if (D.Rows.Count > 0)
                {
                    //Mode
                    string Mode = D.Rows[0]["Full"].ToString();

                    //Fee Data
                    int FullFee = Convert.ToInt32(D.Rows[0]["Full"].ToString());
                    int HalfFee = Convert.ToInt32(D.Rows[0]["Half"].ToString());
                    int ExtraRequired = Convert.ToInt32(D.Rows[0]["ExtraRequired"].ToString());
                    int SecurityAmount = Convert.ToInt32(D.Rows[0]["SecurityAmount"].ToString());

                    //int Extra1R = Convert.ToInt32(D.Rows[0]["Extra1R"].ToString()); original code before online exam fee submission sem wise

                    //Remove this line to withdraw online exam fee submission sem wise
                    if (FeeType == "Academic" && Session["Campus"].ToString().Split('#')[1]=="103" && Convert.ToInt32(D.Rows[0]["Extra1R"].ToString())>0 && Convert.ToInt32(D.Rows[0]["Paid"].ToString())<=0)
                    {
                        DataTable dtExam = ExecuteMe.Select($"SELECT Extra1 FROM fee_management.feestructures WHERE `Session`='{Ses}' AND Course_Code={Session["Details"].ToString().Split('#')[3]} AND Semester='{Session["Details"].ToString().Split('#')[2]}'", "Fee");
                        if(dtExam.Rows.Count > 0) 
                        {
                            if (PaymentMode == "Full")
                            {
                                D.Rows[0]["Extra1R"] = dtExam.Rows[0]["Extra1"].ToString();
                            }
                            else
                            {
                                D.Rows[0]["Extra1R"] = Convert.ToInt32(dtExam.Rows[0]["Extra1"].ToString())/2;
                            }
                            ExecuteMe.DeleteInsertUpdate($"update fee_management.fee_stored set Extra1R='{D.Rows[0]["Extra1R"].ToString()}' WHERE `Session`='{Ses}' AND Student_ID={StudentID}", "Fee");
                        }
                    }

                    int Extra1R = Convert.ToInt32(D.Rows[0]["Extra1R"].ToString());
                    int Extra2R = Convert.ToInt32(D.Rows[0]["Extra2R"].ToString());
                    int AlumniR = Convert.ToInt32(D.Rows[0]["AlumniR"].ToString());

                    //Other Heads
                    int Excess = Convert.ToInt32(D.Rows[0]["Excess"].ToString());
                    int BroughtDown = Convert.ToInt32(D.Rows[0]["BroughtDown"].ToString());
                    int CarryForward = Convert.ToInt32(D.Rows[0]["CarryForward"].ToString());    //Not To Use For Current Session


                    //Deposit+Rebate
                    int Paid = Convert.ToInt32(D.Rows[0]["Paid"].ToString());
                    int Security = Convert.ToInt32(D.Rows[0]["Security"].ToString());
                    int Extra1 = Convert.ToInt32(D.Rows[0]["Extra1"].ToString());
                    int Extra2 = Convert.ToInt32(D.Rows[0]["Extra2"].ToString());
                    int Alumni = Convert.ToInt32(D.Rows[0]["Alumni"].ToString());

                    int Rebate = Convert.ToInt32(D.Rows[0]["Rebate"].ToString());


                    AnyPreBalance = BroughtDown;

                    int TotalBaseFee = (PaymentMode == "Half" ? (HalfFee * 2 + ExtraRequired) : FullFee) + SecurityAmount + Extra1R + Extra2R + AlumniR;
                    if (TotalBaseFee > 0)
                    {
                        int CanBalance = 0;
                        Export.CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", StudentID);
                        if (CBC.Found && CBC.StudentSession != "" && CBC.StudentSession != "NA" && CBC.AllowAcadSem == "1")
                        {
                            CanBalance = HalfFee + (ExtraRequired / 2);
                        }

                        int TotalFee = (PaymentMode == "Half" ? (HalfFee * 2 + ExtraRequired) : FullFee) + (BroughtDown > 0 ? BroughtDown : 0) + SecurityAmount + Extra1R + Extra2R + AlumniR;
                        int FirstInstallmentPaid = Paid + Security + Extra1 + Extra2 + Alumni + Convert.ToInt32(Math.Round((double)Rebate / 2, 0)) + (BroughtDown < 0 ? -BroughtDown : 0) - Excess;
                        int OverallPaid = Paid + Security + Extra1 + Extra2 + Alumni + Rebate + (BroughtDown < 0 ? -BroughtDown : 0) - Excess;


                        int TotalBalance = 0;
                        if (PaymentMode == "Half" && CBC.Found && CBC.StudentSession != "" && CBC.StudentSession != "NA" && CBC.AllowAcadSem == "1")
                        {
                            TotalBalance = TotalFee - FirstInstallmentPaid - CanBalance;

                        }
                        if (TotalBalance <= 0)
                        {
                            TotalBalance = TotalFee - OverallPaid;
                            if (TotalBalance < 0)
                            {
                                TotalBalance = 0;
                            }
                        }


                        //Divide Total Balance Into Difference Heads

                        //Security
                        if (TotalBalance > 0)
                        {
                            int Diff = (SecurityAmount - Security);
                            if (SecurityAmount > 0 && Diff > 0)
                            {
                                if (TotalBalance > Diff)
                                {
                                    sec = Diff;
                                    TotalBalance -= Diff;
                                }
                                else
                                {
                                    sec = TotalBalance;
                                    TotalBalance = 0;
                                }
                            }
                        }

                        //Alumni
                        if (TotalBalance > 0)
                        {
                            int Diff = (AlumniR - Alumni);
                            if (AlumniR > 0 && Diff > 0)
                            {
                                if (TotalBalance > Diff)
                                {
                                    alumnifee = Diff;
                                    TotalBalance -= Diff;
                                }
                                else
                                {
                                    alumnifee = TotalBalance;
                                    TotalBalance = 0;
                                }
                            }
                        }

                        //ExamOrSummer
                        if (TotalBalance > 0)
                        {
                            int Diff = (Extra1R - Extra1);
                            if (Extra1R > 0 && Diff > 0)
                            {
                                if (TotalBalance > Diff)
                                {
                                    examfee = Diff;
                                    TotalBalance -= Diff;
                                }
                                else
                                {
                                    examfee = TotalBalance;
                                    TotalBalance = 0;
                                }
                            }
                        }

                        //AnyOther
                        if (TotalBalance > 0)
                        {
                            int Diff = (Extra2R - Extra2);
                            if (Extra2R > 0 && Diff > 0)
                            {
                                if (TotalBalance > Diff)
                                {
                                    otherfee = Diff;
                                    TotalBalance -= Diff;
                                }
                                else
                                {
                                    otherfee = TotalBalance;
                                    TotalBalance = 0;
                                }
                            }
                        }


                        if (TotalBalance > 0)
                        {
                            tut = TotalBalance;
                        }
                        NewStructureRequired = false;
                    }
                    else
                    {
                        int AnyOtherTotal = (Paid + Security + Extra1 + Extra2 + Alumni +  Rebate - Excess);
                        if (Excess > 0)
                        {
                            AnyPreBalance -= AnyOtherTotal;
                        }
                    }
                }

                if (NewStructureRequired)
                {
                    Export.FeeStructure F = new Export.FeeStructure();
                    F.Found = false;
                    switch (FeeType)
                    {
                        case "Academic": F = Export.GetAcademicFeeStructureForGivenSem(StudentID, Ses, ForSem); break;
                        case "Hostel": F = Export.GetHostelSeaterBasedFeeForGivenSem(StudentID, Ses, (Category.Contains('#') ? Category.Split('#')[1] : Category), ForSem); break;
                        case "Mess": F = Export.GetMessFeeStructureForGivenSem(StudentID, Ses, ForSem); break;
                        case "Bus": F = Export.GetBusFeeStructureForGivenSem(StudentID, Ses, Category, ForSem); break;
                    }

                    if (F.Found)
                    {
                        if (PaymentMode == "Full")
                        {
                            tut = Convert.ToInt32(F.Full);
                            sec = Convert.ToInt32(F.SecurityAmount);
                            alumnifee = Convert.ToInt32(F.AlumniR);
                            examfee = Convert.ToInt32(F.Extra1R);
                            otherfee = Convert.ToInt32(F.Extra2R);
                        }
                        else
                        {
                            tut = Convert.ToInt32(F.Half) + (Convert.ToInt32(F.PartPayment) / 2);
                            sec = Convert.ToInt32(F.SecurityAmount);
                            alumnifee = Convert.ToInt32(F.AlumniR);
                            examfee = Convert.ToInt32(F.Extra1R);
                            otherfee = Convert.ToInt32(F.Extra2R);

                            int CanBal = Convert.ToInt32(F.Half) + (Convert.ToInt32(F.PartPayment) / 2);
                            if (CanBal < tut)
                            {
                                tut = tut - CanBal;
                            }
                        }

                        //Prev Balance Added Into New Fee
                        if (AnyPreBalance > 0)
                        {
                            tut += AnyPreBalance;
                        }


                        //Minus Balance If Already Paid Fee In Advance
                        if (AnyPreBalance < 0)
                        {
                            int TotalBalance = -AnyPreBalance;

                            //Base Fee
                            if (TotalBalance > 0 && tut > 0)
                            {
                                if (tut > TotalBalance)
                                {
                                    tut -= TotalBalance;
                                    TotalBalance = 0;
                                }
                                else
                                {
                                    TotalBalance -= tut;
                                    tut = 0;
                                }
                            }

                            //Security
                            if (TotalBalance > 0 && sec > 0)
                            {
                                if (sec > TotalBalance)
                                {
                                    sec -= TotalBalance;
                                    TotalBalance = 0;
                                }
                                else
                                {
                                    TotalBalance -= sec;
                                    sec = 0;
                                }
                            }

                            //Alumni
                            if (TotalBalance > 0 && alumnifee > 0)
                            {
                                if (alumnifee > TotalBalance)
                                {
                                    alumnifee -= TotalBalance;
                                    TotalBalance = 0;
                                }
                                else
                                {
                                    TotalBalance -= alumnifee;
                                    alumnifee = 0;
                                }
                            }

                            //ExamOrSummer
                            if (TotalBalance > 0 && examfee > 0)
                            {
                                if (examfee > TotalBalance)
                                {
                                    examfee -= TotalBalance;
                                    TotalBalance = 0;
                                }
                                else
                                {
                                    TotalBalance -= examfee;
                                    examfee = 0;
                                }
                            }

                            //AnyOther
                            if (TotalBalance > 0 && otherfee > 0)
                            {
                                if (otherfee > TotalBalance)
                                {
                                    otherfee -= TotalBalance;
                                    TotalBalance = 0;
                                }
                                else
                                {
                                    TotalBalance -= otherfee;
                                    otherfee = 0;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (AnyPreBalance > 0 && FeeType == "Hostel" && Category.Split('#')[1] == "No")
                        {
                            tut += AnyPreBalance;
                        }
                        else
                        {

                            Message = "Sorry! `" + FeeType + "` Fee Structure Not Found For `" + Ses + "`. Kindly Contact To Admission Office/Fee Department";
                        }
                    }
                }

                prevbal = AnyPreBalance;
                if (FeeType == "Academic")
                {
                    fine = Convert.ToInt32(Export.RegistrationFine(StudentID, CCode, ForSem));
                }
                if (FeeType == "Other")
                {
                    Message = "Error For Other Fee Strcture";
                }

                MinAmount = (tut + sec + otherfee + examfee + alumnifee + fine);
                if (MinAmount > 50)
                {
                    MinAmount = 50;
                }
            }

            string studentID = "0", IsFullFeeZero = "No";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }
            DataTable dtgetFullfee = ExecuteMe.Select($"SELECT * FROM fee_management.fee_stored WHERE Student_ID={studentID} AND `Session`='{Ses}' AND FeeOf='{FeeType}' and Full=0", "Fee");
            if (dtgetFullfee.Rows.Count > 0)
            {
                IsFullFeeZero = "Yes";
            }

            FeeDetailsReturn FeeData = new FeeDetailsReturn();
            FeeData.Message = Message;

            FeeData.FeeAmmount = tut.ToString();
            FeeData.Security = sec.ToString();
            FeeData.AlumniFee = alumnifee.ToString();
            FeeData.ExamSummer = examfee.ToString();
            FeeData.AnyOther = otherfee.ToString();
            FeeData.Fine = fine.ToString();
            FeeData.Misc = "0";
            FeeData.MinAmount = MinAmount.ToString();
            FeeData.PrevBal = prevbal.ToString();
            FeeData.IsFullFeeZeroInTable = IsFullFeeZero;

            return FeeData;
        }

        protected FeeDetailsReturn mybal(string FeeType, string PaymentType, string Category)
        {
            string[] str = Session["Details"].ToString().Split('#');
            return SetExistingFeeStructure(FeeType, (PaymentType == "Two Installment" ? "Half" : (PaymentType == "Full Payment" ? "Full" : PaymentType)), Category, (FeeType == "Hostel" ? TempData.Peek("NextSem").ToString() : str[2]), str[3], TempData.Peek("FeeSession").ToString(), (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString()));
        }
        public ActionResult PayNow(FeeDetailsReturn fee)
        {
            if (fee.FeeMode == "Full Payment")
            {
                fee.FeeMode = "Full";
            }
            else if (fee.FeeMode == "Two Installment")
            {
                fee.FeeMode = "Half";
            }
          
            string ss = AddRecord(fee.FeeType, fee.FeeSession, fee.TotalAmount, fee.FeeAmmount, fee.Security, fee.FeeMode, fee.Category, fee.AlumniFee, fee.ExamSummer, fee.AnyOther, TempData.Peek("NextSem").ToString(), fee.Fine, "", fee.Misc,fee.OprType,fee.PrevBal,fee.IsFullFeeZeroInTable);
            Session["Redirect"] = "Payment Processing Request#FeeSubmit#FeeSubmit#"+ Session["Student_RNO"].ToString();
            return Content(ss);
        }

        public string GetAvailableSeater(string myccode, string mynextsem, string myses, string mygen)
        {
            string LastHosteller = "0";


            DataTable LastHostel = ExecuteMe.Select("SELECT * from student_hostel where Student_ID=" + Session["Student_ID"]+ " And HostelSession='" + (((Convert.ToInt32(myses.Split('-')[0])) - 1) + "-" + ((Convert.ToInt32(myses.Split('-')[1])) - 1)) + "'", "Attendance");
            if (LastHostel.Rows.Count > 0)
            {
                LastHosteller = "1";
            }

            bool wasOutSiderPreviosYear =Export.WasOutSideHostellerPreviosYear();
            bool wasInSiderPreviosYear = Export.WasInSideHostellerPreviosYear();
            bool getChallanHostelsOnly = Export.ChallanHostelOnly();

            string seat = "";
            string query = "Select TRIM(SUBSTRING_INDEX(Tag,'-',1)) 'Course',TRIM(SUBSTRING_INDEX(Tag,'-',-1)) 'Branch',MyYear from gla_student_management.course A, gla_student_management.semtocourse B where A.`Code`=B.Course_Code And B.Semester='" + mynextsem + "' And A.`Code`=" + myccode +" ";
            DataTable dt31 = ExecuteMe.Select(query, "Student");
            if (dt31.Rows.Count > 0)
            {
                string cond = " course='" + dt31.Rows[0][0].ToString() + "' and branch='" + dt31.Rows[0][1].ToString() + "' and year='" + dt31.Rows[0][2].ToString() + "' and htype='" + (mygen.Trim().ToUpper() == "FEMALE" ? "Girls" : "Boys") + "'";
                DataTable CourseSetting = ExecuteMe.Select("select CONCAT(CHAR(39),ctype1,CHAR(39),',',CHAR(39),ctype2,CHAR(39),',',CHAR(39),ctype3,CHAR(39),',',CHAR(39),ctype4,CHAR(39),',',CHAR(39),ctype5,CHAR(39)) as normal from course_master  where " + cond + ";", "Hostel");
                if (CourseSetting.Rows.Count > 0 && CourseSetting.Rows[0][0].ToString().Length > 0)
                {
                    cond = "";
                    DataTable GroupCond= ExecuteMe.Select("SELECT AdditionalHead,AnyGroupNo from fee_management.fee_stored where Student_ID=" + Session["Student_ID"] + " and FeeOf='Hostel' And `Session`='" + myses + "' And IFNULL(AnyGroupNo,0)!=0", "Attendance");
                    if (GroupCond.Rows.Count > 0)
                    {
                        cond = " and  A.hname IN (SELECT `Name` FROM gla_student_management.hostel_name WHERE HostelGroupNo =" + GroupCond.Rows[0]["AnyGroupNo"].ToString() + "  And IFNULL(PaymentGroupNo,'0')!='0' ORDER BY FIELD(Name,'" + GroupCond.Rows[0]["AnyGroupNo"].ToString() + "' ) DESC,`Name`)";
                    }

                    if (wasOutSiderPreviosYear)
                    {
                        cond += " AND A.hname IN (SELECT DISTINCT hname FROM hostel.hostels_location) ";
                    }
                    if (wasInSiderPreviosYear)
                    {
                        cond += " AND A.hname NOT IN (SELECT DISTINCT hname FROM hostel.hostels_location) ";
                    }

                    string challanCond = "", challanHostel = "";
                    if (Session["AddType"].ToString() != "New" && getChallanHostelsOnly)
                    {
                        string hostel="", seater="";
                        Export.GetChallanPaymentHostel(Session["Student_ID"].ToString(),out hostel,out seater);

                        if (!string.IsNullOrWhiteSpace(hostel) && !string.IsNullOrWhiteSpace(seater))
                        {
                            string roomType="", ctYpe="";
                            Export.IsAllSeatsFilled(hostel, seater,out roomType,out ctYpe);
                            if (!string.IsNullOrWhiteSpace(roomType) && !string.IsNullOrWhiteSpace(ctYpe))
                            {
                                challanCond += " AND hname  ='" + hostel + "' AND roomtype='" + roomType + "'  AND  ctype ='" + ctYpe + "' ";
                                challanHostel += " AND `Name`  ='" + hostel + "'";
                            }
                        }
                    }

                    DataTable HostelSetting = ExecuteMe.Select("Select GROUP_CONCAT(DISTINCT CHAR(39),hname,CHAR(39)) 'Hostel' from (Select A.hname,A.GroupNo,MAX(Seat) 'Seat',SUM(occupied) 'Occupied' from hostel.hostelmaster_setting A,(Select DISTINCT hname,GroupNo from hostel.hostelmaster_setting where ((course='" + dt31.Rows[0][0].ToString() + "' or course='All') And (branch='" + dt31.Rows[0][1].ToString() + "' or branch='All') And (`year`='" + dt31.Rows[0][2].ToString() + "' or `year`='All')) And htype='" + (mygen.Trim().ToUpper() == "FEMALE" ? "Girls" : "Boys") + "'  And BookingAllowed=1 And (OnlyForHosteller=0 or OnlyForHosteller=" + LastHosteller + ")  GROUP BY hname,GroupNo ) B where A.hname=B.hname And A.GroupNo=B.GroupNo "+ cond + " GROUP BY A.hname,A.GroupNo HAVING  MAX(Seat)>SUM(occupied)) A;", "Student");                    
                    if (HostelSetting.Rows.Count > 0 && HostelSetting.Rows[0][0].ToString().Length > 0)
                    {
                        //DataTable Final = ExecuteMe.Select("Select  CAST(GROUP_CONCAT(DISTINCT B.Type  ORDER BY FIELD(B.Type ,'Triple','Double','Single','NAC(Single)','AC(Single)')) as CHAR)  from (select DISTINCT IF(ctype='NAC' or ctype='AC',CONCAT(ctype,',',roomtype),roomtype) 'Details' from hostel.hostelmaster where ctype in (" + CourseSetting.Rows[0][0].ToString() + ") And hname in (" + HostelSetting.Rows[0][0].ToString() + ") And `Status`='Vacant' And `session`='" + myses + "') A, fee_management.seatermapping B where A.Details=B.SybType ORDER BY FIELD(B.Type ,'Triple','Double','Single','NAC(Single)','AC(Single)');", "Student");
                        DataTable Final = ExecuteMe.Select("Select  CAST(GROUP_CONCAT(DISTINCT hname,' / ',B.Type  ORDER BY hname,FIELD(B.Type ,'Triple','Double','Premium(Double)','PremiumF(Double)','Single','NAC(Single)','AC(Single)')) as CHAR)  from (select DISTINCT hname,IF(ctype='NAC' or ctype='AC' or ctype='PRM' or ctype='PRMF',CONCAT(ctype,',',roomtype),roomtype) 'Details' from hostel.hostelmaster where ctype in (" + CourseSetting.Rows[0][0].ToString() + ") And hname in (" + HostelSetting.Rows[0][0].ToString() + ") And `Status`='Vacant' And `session`='" + myses + "' "+ challanCond + ") A, fee_management.seatermapping B where A.Details=B.SybType ORDER BY FIELD(B.Type ,'Triple','Double','Premium(Double)','Single','NAC(Single)','AC(Single)');", "Student");
                      
                        if (Final.Rows.Count > 0 && Final.Rows[0][0].ToString().Length > 0)
                        {
                            string[] newseat = Final.Rows[0][0].ToString().Split(',');

                            DataTable dtS = ExecuteMe.Select("SELECT `Name`,HostelSeater FROM gla_student_management.hostel_name WHERE `Name` in (" + HostelSetting.Rows[0][0].ToString() + ") And IFNULL(PaymentGroupNo,'0')!='0' "+ challanHostel + " ORDER BY `Name`", "Student");

                            if (dtS.Rows.Count > 0)
                            {
                                foreach(DataRow DR in dtS.Rows)
                                {
                                    string[] HostSeat = DR["HostelSeater"].ToString().Split(',');
                                    foreach (string HS in HostSeat)
                                    {
                                        if (Array.IndexOf(newseat, (DR["Name"] + " / " + HS)) >=0)
                                        {
                                            seat = seat + DR["Name"] + " / " + HS + ",";
                                        }
                                    }
                                }
                                if (seat.Length > 0)
                                {
                                    seat = seat.Substring(0, seat.Length - 1);
                                }
                            }
                        }
                       
                    }
                }
            }
            return seat;
        }
        public static string GetLibFineAmount(string Id)
        {
            DataTable SIds = ExecuteMe.Select("Select Lib_Code from student_master where Student_ID='" + Id + "';", "Student_ID");
            if (SIds.Rows.Count > 0)
            {
                DataTable Fines = ExecuteMe.Select("Select B.Amount from borrowers A, (Select borrowernumber,ROUND(SUM(IFNULL(amountoutstanding,0)),0) 'Amount' from accountlines GROUP BY borrowernumber HAVING SUM(IFNULL(amountoutstanding,0))>0) B where A.borrowernumber=B.borrowernumber And A.cardnumber='" + SIds.Rows[0][0].ToString() + "';", "Library");
                if (Fines.Rows.Count > 0 && Fines.Rows[0][0].ToString().Length > 0)
                {
                    return Fines.Rows[0][0].ToString();
                }
            }
            return "0";
        }
        public class MyDD
        {
            public string Text { get; set; }
            public string Value { get; set; }
        }

        public static string AddRecord(string FeeFor, string Ses, string tot, string tut, string sec, string pmode, string cat, string alumni, string t6, string t7, string nextsem, string fine, string senbch, string t8,string OprType,string PrevBal,string IsFullFeeZeroInTable)
        {            
            try
            {                
                if (senbch != "")
                {                    
                    senbch = "$" + senbch;
                }
                {
                    string query = "SELECT Tag,Site from siteurls where Type='Tags' And Tag='Secure Payment' order by Tag";
                    DataTable dt= ExecuteMe.Select(query,"Student");                    
                    if (dt.Rows.Count <= 0)
                        return "Sorry! ";
                    else
                    {

                        string tranremark = "";
                        if (FeeFor == "Other")
                        {
                            string[] splt = cat.Split('#');
                            FeeFor = splt[0];
                            tranremark = "$" + splt[1] + "$" + splt[2];
                            cat = splt[4];
                            fine = (Convert.ToInt32(fine) + Convert.ToInt32(t8)).ToString();
                        }
                        string strOtherParam = "";
                        if (FeeFor == "Hostel")
                        {
                            DataTable dtFinalHost = ExecuteMe.Select("SELECT PaymentGroupNo,HostelGroupNo FROM gla_student_management.hostel_name WHERE `Name`='"+cat.Split('#')[0]+ "' And IFNULL(PaymentGroupNo,'0')!='0'", "Student");
                            if(dtFinalHost.Rows.Count>0)
                             strOtherParam = "OtherLinkedMode@Unique Grouping|OtherUniqueNo@" + dtFinalHost.Rows[0]["HostelGroupNo"].ToString() + "|OtherSubUniqueNo@-1|OtherUniqueNoText@" + cat.Split('#')[0] + "|PaymentGroupNo@" + dtFinalHost.Rows[0]["PaymentGroupNo"].ToString();
                            cat = cat.Split('#')[1];
                        }

                        /*Use Fine->Misc+Fine, Remarks->New String, Also Add New Column Value Affected One, Replace Other With Account Type*/

                        if (Ses == "")
                        {
                            string stuID = (System.Web.HttpContext.Current.Session["AddType"].ToString() == "New" ? System.Web.HttpContext.Current.Session["New_Student_ID"].ToString() : System.Web.HttpContext.Current.Session["Student_ID"].ToString());

                            FeeType feeTypeenum;
                            Enum.TryParse(FeeFor, out feeTypeenum);

                            string feeSes=Export.GetStudentFeeSession(StudentInputType.StudentID,stuID, feeTypeenum);
                            if (feeSes != "")
                            {
                                Ses = feeSes;
                            }
                        }

                        //Payment previous dues
                        if (Convert.ToInt32(PrevBal) > 0 && Convert.ToInt32(tut)==0 && IsFullFeeZeroInTable=="Yes")
                        {
                            tut= (Convert.ToInt32(tut) + Convert.ToInt32(PrevBal)).ToString();
                        }

                        int total = Convert.ToInt32(tut) + Convert.ToInt32(sec) + Convert.ToInt32(fine) + Convert.ToInt32(alumni) + Convert.ToInt32(t6) + Convert.ToInt32(t7);
                        if (Convert.ToInt32(tot) == total)
                        {
                            
                            string sid = "";
                            if (System.Web.HttpContext.Current.Session["AddType"].ToString() == "New") sid = System.Web.HttpContext.Current.Session["Student_RNO"].ToString();
                            else
                            {
                                sid = System.Web.HttpContext.Current.Session["Student_ID"].ToString();
                            }
                            string clubvalue = System.Web.HttpContext.Current.Session["AddType"].ToString() + "$" + nextsem + senbch + "|" + sid + "|" + FeeFor + "|" + Ses + "|" + tot + "|" + tut + "|" + sec + "|" + fine + "|Late Reg Fine" + tranremark + "|" + pmode + "|" + cat + "|" + sid + "|" + alumni + "|" + t6 + "|" + t7;
                           
                            string Url=dt.Rows[0][1].ToString() + "?MyRequest=" + HttpUtility.HtmlEncode(Export.Encrypt(clubvalue) + "&OtherData=" + HttpUtility.HtmlEncode(Export.Encrypt(strOtherParam)));


                            if (OprType== "GenLink" && System.Web.HttpContext.Current.Session["Employee_ID"] != null)
                            {
                                string maxid = Export.GetMaxPaymentLinkId();
                                int LinkDays = Export.GetPaymentLinkDays();
                                string shortURL = Export.ShrinkURL(Export.GetPaymentLoginPage() + "?MyRequest="+ Export.EncryptWithKey(maxid,"GLAPAYMENTLINK"));

                                ExecuteMe.DeleteInsertUpdate("INSERT INTo  `payment_link_master` (id,Student_ID,Category,Purpose,`Host`,`Data`,OtherData,ShortLink,`From`,Till,`Status`,CreatedOn,CreatedBy,CreatedFrom,Amount,RollOrReg) VALUES ('" + maxid + "','" + sid + "','" + FeeFor + "','Fee Payment','" + dt.Rows[0][1].ToString() + "','" + clubvalue + "','" + strOtherParam + "','" + shortURL + "',NOW(),DATE_ADD(NOW(),INTERVAL " + LinkDays + " DAY),'Pending',NOW(),'" + (System.Web.HttpContext.Current.Session["Employee_ID"].ToString()) + "','" + System.Web.HttpContext.Current.Request.UserHostAddress + "','"+ total + "','"+ System.Web.HttpContext.Current.Session["Student_RNO"].ToString() + "');", "Student");

                                return "Ok: " + shortURL;
                            }

                            //string url = dt.Rows[0][1].ToString() + "?MyRequest=" + HttpUtility.HtmlEncode(Export.Encrypt(clubvalue) + "&OtherData=" + HttpUtility.HtmlEncode(Export.Encrypt(strOtherParam)));
                            
                            //return "Ok: " +url.Replace("&amp;","&");
                            return "Ok: " + dt.Rows[0][1].ToString() + "?MyRequest=" + HttpUtility.HtmlEncode(Export.Encrypt(clubvalue) + "&OtherData=" + HttpUtility.HtmlEncode(Export.Encrypt(strOtherParam)));
                        }
                        else
                        {
                            return "Oops! Something went wrong.";
                        }
                    }
                }
            }
            catch (Exception E)
            {
                string s = E.ToString();
                return "Sorry! Error During Payment";
            }
        }
    

        [HttpPost]
        public ActionResult FeeStructureAndStatus()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<FeeStructureAndStatus> sList = Export.StudentCurrentFeeStructureWithStatus(Session["Student_ID"].ToString());            
            List<OtherDues> olist = OtherPending();
            return Json(new { sList = sList, oList = olist, ofeeallow = (Export.BarrierStatus("OtherFeePayment") ? 1 : 0) }, JsonRequestBehavior.AllowGet);
        }
        protected List<OtherDues> OtherPending()
        {            
            DataTable OPen = new DataTable();
            OPen.Columns.Add("SNo");
            OPen.Columns.Add("Session");
            OPen.Columns.Add("Category");
            OPen.Columns.Add("Remark");
            OPen.Columns.Add("Comment");
            OPen.Columns.Add("AddOn");
            OPen.Columns.Add("Status");
            OPen.Columns.Add("Balance");
            OPen.Columns.Add("PaidOn");
            OPen.Columns.Add("AddOn1");
            OPen.Columns.Add("AddBy");            
            OPen.Columns.Add("TID");
            OPen.Columns.Add("Cat");

            int cnt = 1;


            //Reg Fine
            {
                string[] ss = Session["Details"].ToString().Split('#');
                int fn = Convert.ToInt32(Export.RegistrationFine(Session["Student_ID"].ToString(), ss[3], ss[2]));
                if (fn > 0)
                {
                    DataRow DR = OPen.NewRow();
                    DR[0] = cnt.ToString() + ".";
                    DR[1] = "Current";
                    DR[2] = "Registration";
                    DR[3] = "Late Reg Fine";
                    DR[4] = "Late Reg Fine Pay Before Registration";
                    DR[5] = "Running";
                    DR[6] = "Pending";
                    DR[7] = fn;
                    DR[8] = "--";

                    DR[9] = "Auto Running";
                    DR[10] = "Auto Calculated";
                    DR[11] = "-1";
                    DR[12] = "Miss";

                    OPen.Rows.Add(DR);
                    cnt++;
                }
            }

            //Lib Fine & Book
            string libamt = "0", libbook = "0";
            Export.GetLibFineAmountWithBooks(Session["Student_ID"].ToString(), out libbook, out libamt);
            if (libamt != "0")
            {
                DataRow DR = OPen.NewRow();
                DR[0] = cnt.ToString() + ".";
                DR[1] = "Current";
                DR[2] = "Library";
                DR[3] = "Library Fine";
                DR[4] = "Current Library Fine";
                DR[5] = "Running";
                DR[6] = "Pending";
                DR[7] = libamt;
                DR[8] = "--";

                DR[9] = "Auto Running";
                DR[10] = "Auto Calculated";
                DR[11] = "-1";
                DR[12] = "Miss";
                OPen.Rows.Add(DR);
                cnt++;
            }
            if (libbook != "0")
            {
                DataRow DR = OPen.NewRow();
                DR[0] = cnt.ToString() + ".";
                DR[1] = "Current";
                DR[2] = "Library";
                DR[3] = "Books Pending";
                DR[4] = "Current Books Pending";
                DR[5] = "Running";
                DR[6] = "Pending";
                DR[7] = libbook;
                DR[8] = "--";
                DR[9] = "Auto Running";
                DR[10] = "Auto Calculated";
                DR[11] = "0";
                DR[12] = "0";
                OPen.Rows.Add(DR);
                cnt++;
            }

            DataTable D = ExecuteMe.Select("Select TransactionID,ActivityFrom,`Session`,Remark,Amount,Description,DATE_FORMAT(StoredOn,'%d.%m.%y') 'On',DATE_FORMAT(ClearedOn,'%d.%m.%y') 'PaidOn',DATE_FORMAT(StoredOn,'%d.%m.%y') 'GenOn',`Status`,StoredByName from fee_management.fee_stored_other  where `Status`!='Delete' And Student_ID=" + Session["Student_ID"].ToString() + " and Amount>0 ORDER BY ActivityFrom,`Session`,Remark", "Attendance");
            foreach (DataRow DRO in D.Rows)
            {
                DataRow DR = OPen.NewRow();
                DR[0] = cnt.ToString() + ".";
                DR[1] = DRO["Session"];
                DR[2] = DRO["ActivityFrom"];
                DR[3] = DRO["Remark"];
                DR[4] = DRO["Description"];
                DR[5] = DRO["On"];
                DR[6] = DRO["Status"];
                DR[7] = DRO["Amount"];
                DR[8] = DRO["PaidOn"];

                DR[9] = DRO["GenOn"];
                DR[10] = Export.ToTitle(DRO["StoredByName"].ToString());
                DR[11] = (DRO["Status"].ToString() == "Pending" && Convert.ToInt32(DRO["Amount"].ToString())>0  ? DRO["TransactionID"].ToString() : "0");
                DR[12] = "Other Payment";
                OPen.Rows.Add(DR);
                cnt++;
            }


            List<OtherDues> list = new List<OtherDues>();
            //if (OPen.Rows.Count > 0)
            //    list = OPen.AsEnumerable().ToList();
            for (int i = 0; i < OPen.Rows.Count; i++)
            {                                                                                                                      
                list.Add(new OtherDues {
                   AddBy=OPen.Rows[i]["AddBy"].ToString(),
                   AddOn = OPen.Rows[i]["AddOn"].ToString(),
                    AddOn1 = OPen.Rows[i]["AddOn1"].ToString(),
                    Balance = OPen.Rows[i]["Balance"].ToString(),
                    Cat = OPen.Rows[i]["Cat"].ToString(),
                    Category = OPen.Rows[i]["Category"].ToString(),
                    Comment = OPen.Rows[i]["Comment"].ToString(),
                    PaidOn = OPen.Rows[i]["PaidOn"].ToString(),
                    Remark = OPen.Rows[i]["Remark"].ToString(),
                    Session = OPen.Rows[i]["Session"].ToString(),
                    Status = OPen.Rows[i]["Status"].ToString(),
                    TID = OPen.Rows[i]["TID"].ToString(),
                });
            }
                                                    
            return list;

        }

        public static bool IsOnlineCampus()
        {
            //string ses = System.Web.HttpContext.Current.Session["Campus"].ToString();
            //bool ses1 = string.Equals(System.Web.HttpContext.Current.Session["Campus"].ToString(), "ONLINE CAMPUS#103", StringComparison.OrdinalIgnoreCase);
            return (System.Web.HttpContext.Current.Session["Campus"] != null && string.Equals(System.Web.HttpContext.Current.Session["Campus"].ToString(), "ONLINE CAMPUS#103", StringComparison.OrdinalIgnoreCase));
        }
        [HttpPost]
        public ActionResult TransactionHistory()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            bool IsOnlineCampusFlag = IsOnlineCampus();
         
           
            List<FeeDetailsReturn> Flist = new List<FeeDetailsReturn>();
           
            string cond= "";            
            if (Session["AddType"].ToString() == "New")
            {
                DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',Student_ID as 'New_Student_ID' from student_master where Mode_GLAU_Rgno='" + Session["Student_RNO"].ToString() + "'", "Student");

                if(dt.Rows.Count>0)
                {
                    if (IsOnlineCampusFlag) 
                    {
                        cond = "Student_ID  in ('" + Session["Student_RNO"].ToString() + "','" + dt.Rows[0]["New_Student_ID"].ToString() + "') OR ConvertedId = " + dt.Rows[0]["New_Student_ID"].ToString() + "";
                    }
                    else
                    {
                        string addSession = System.Web.HttpContext.Current.Session["AddSession"] != null ? System.Web.HttpContext.Current.Session["AddSession"].ToString() : Session[Application.AMS.ToString()].ToString();
                        if (addSession.Split('-').Length == 2)
                        {
                            addSession = (Convert.ToInt32(addSession.Split('-')[0]) - 1) + "-" + (Convert.ToInt32(addSession.Split('-')[1]) - 1).ToString();
                        }

                        cond = " `Session`>='" + addSession + "' And (Student_ID  in ('" + Session["Student_RNO"].ToString() + "','"+ dt.Rows[0]["New_Student_ID"].ToString() + "') OR ConvertedId = " + dt.Rows[0]["New_Student_ID"].ToString() + ")";
                    }
                }
                else
                {
                    if (IsOnlineCampusFlag)
                    {
                        cond = "Student_ID ='" + Session["Student_RNO"].ToString() + "'";
                    }
                    else
                    {
                        string addSession = System.Web.HttpContext.Current.Session["AddSession"] != null ? System.Web.HttpContext.Current.Session["AddSession"].ToString() : Session[Application.AMS.ToString()].ToString();
                        if (addSession.Split('-').Length == 2)
                        {
                            addSession = (Convert.ToInt32(addSession.Split('-')[0]) - 1) + "-" + (Convert.ToInt32(addSession.Split('-')[1]) - 1).ToString();
                        }

                        cond = " `Session`>='" + addSession + "' And (Student_ID ='" + Session["Student_RNO"].ToString() + "')";
                    }
                }
            }
            else
            {
                Export.CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", Session["Student_ID"].ToString());
                if (CBC.Found && CBC.StudentSession != "" && CBC.StudentSession != "NA")
                {
                    if (IsOnlineCampusFlag)
                    {
                        cond = "Student_ID ='" + Session["Student_ID"].ToString() + "' OR ConvertedId = " + Session["Student_ID"].ToString() + "";
                    }
                    else
                    {
                        string feeSession = CBC.StudentSession;
                        if (feeSession.Split('-').Length == 2)
                        {
                            feeSession = (Convert.ToInt32(feeSession.Split('-')[0]) - 1) + "-" + (Convert.ToInt32(feeSession.Split('-')[1]) - 1).ToString();
                        }


                        cond = " `Session`>='" + feeSession + "' And (Student_ID ='" + Session["Student_ID"].ToString() + "' OR ConvertedId = " + Session["Student_ID"].ToString() + ")";
                    }
                }
                else
                {
                    if (IsOnlineCampusFlag)
                    {
                        cond = "(Student_ID ='" + Session["Student_ID"].ToString() + "' OR ConvertedId = " + Session["Student_ID"].ToString() + ")";
                    }
                    else
                    {
                        string feeSession = Session[Application.AMS.ToString()].ToString();
                        if (feeSession.Split('-').Length == 2)
                        {
                            feeSession = (Convert.ToInt32(feeSession.Split('-')[0]) - 1) + "-" + (Convert.ToInt32(feeSession.Split('-')[1]) - 1).ToString();
                        }

                        cond = " `Session`>='" + feeSession + "' And (Student_ID ='" + Session["Student_ID"].ToString() + "' OR ConvertedId = " + Session["Student_ID"].ToString() + ")";
                    }
                }

                if (IsOnlineCampusFlag)
                {
                    cond = "(Student_ID ='" + Session["Student_ID"].ToString() + "' OR ConvertedId = " + Session["Student_ID"].ToString() + ")";
                }
                else
                {
                    string feeSession = Session[Application.AMS.ToString()].ToString();
                    if (feeSession.Split('-').Length == 2)
                    {
                        feeSession = (Convert.ToInt32(feeSession.Split('-')[0]) - 1) + "-" + (Convert.ToInt32(feeSession.Split('-')[1]) - 1).ToString();
                    }

                    cond = " `Session`>='" + feeSession + "' And (Student_ID ='" + Session["Student_ID"].ToString() + "' OR ConvertedId = " + Session["Student_ID"].ToString() + ")";
                }                
            }            
           
            {
                string query = "Select `Session`,'' as 'SNO',ChallanFor 'FFETYPE',PaymentMode as 'FEEMODE',BankName as 'BANK',Tution 'TUTION',`Security` 'SECURITY',Misc 'MISC',Amount 'TOTAL',IFNULL(CAST(DATE_FORMAT(IF(MaturedOn is not null,MaturedOn,ProcessedOn),'%d.%m.%Y') as CHAR),'---') 'ON',IF(`Status`='Success','Success',IF(`Status`='In-Process','In-Proc.',IF(`Status`='Pending','Pending','Reject')))  as 'Status',IF(`Status`='Success','success',IF(`Status`='In-Process','warning',IF(`Status`='Pending','primary','danger')))  as 'Class',Col2,ReferenceNo,Alumni,Extra1,Extra2,IFNULL(DATE_FORMAT(Col3,'%d.%m.%Y'),'----') 'Sattel',`Status` as FinalStatus from fee_management.payment_transactions where " + cond + " And (`Status` in ('In-Process','Success','Aborted') or (`Status`='Pending' And now()<=DATE_ADD(Col3,INTERVAL 3 HOUR))) ORDER BY Col3 DESC,ChallanFor";                                        

                DataTable dtR = ExecuteMe.Select(query, "Student");
              
                for (int i = 0; i < dtR.Rows.Count; i++)
                {
                    Flist.Add(new FeeDetailsReturn
                    {
                        Paymode = dtR.Rows[i]["Session"].ToString(),
                        FeeType = dtR.Rows[i]["FFETYPE"].ToString(),
                        FeeMode = dtR.Rows[i]["FEEMODE"].ToString(),
                        Category = dtR.Rows[i]["BANK"].ToString(),
                        FeeAmmount = dtR.Rows[i]["TUTION"].ToString(),
                        Security = dtR.Rows[i]["SECURITY"].ToString(),
                        AlumniFee = dtR.Rows[i]["Alumni"].ToString(),
                        ExamSummer = dtR.Rows[i]["Extra1"].ToString(),
                        AnyOther = dtR.Rows[i]["Extra2"].ToString(),
                        Misc = dtR.Rows[i]["MISC"].ToString(),
                        TotalAmount = dtR.Rows[i]["TOTAL"].ToString(),
                        FeeSession = dtR.Rows[i]["ON"].ToString(),
                        Message = dtR.Rows[i]["STATUS"].ToString(),
                        Settle = dtR.Rows[i]["Sattel"].ToString(),
                        RefNo = dtR.Rows[i]["ReferenceNo"].ToString(),
                        FinalStatus = dtR.Rows[i]["FinalStatus"].ToString(),
                        PrevBal = Export.Encrypt(dtR.Rows[i]["ReferenceNo"].ToString()),
                    });
                }
            }
            return Json(Flist,JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult FeeDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            int partPayment = 1500;
            string[] str = Session["Details"].ToString().Split('#');
            //DataTable dt = ExecuteMe.Select("SELECT CAST(CONCAT(FeeType,', ',IF(`Year`='I','First',IF(`Year`='II','Second',IF(`Year`='III','Third','Fourth'))),' - Year') AS CHAR) 'FeeType',`Full`,`Security`,Alumni,Extra1 'ExamFee' FROM fee_management.feestructures_sessionwise WHERE Course_Code='" + str[3]+"' AND AdmitType='"+ TempData.Peek("AType").ToString() + "' and AdmissionSession='"+ TempData.Peek("ASession").ToString() + "' ORDER BY `Year`", "Student");
            DataTable dt = ExecuteMe.Select("SELECT CAST(CONCAT(FeeOf,', ',IF(`FeeYear`='I','First',IF(`FeeYear`='II','Second',IF(`FeeYear`='III','Third','Fourth'))),' - Year') AS CHAR) 'FeeType',`Full`,`Security`,Alumni,Extra1 'ExamFee',Extra FROM fee_management.feestructures_to_update WHERE Course_Code='" + str[3] + "' AND Col1='" + TempData.Peek("AType").ToString() + "' and AdmitSession='"+ TempData.Peek("ASession").ToString() + "' AND CampusCode="+ Session["Campus"].ToString().Split('#')[1] + " and AdmissionSubSession='"+ Session["AdmissionSubSession"].ToString() + "' GROUP BY FeeYear ORDER BY FeeYear", "Fee");
            List<FeeDetailsReturn> DList = new List<FeeDetailsReturn>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DList.Add(new FeeDetailsReturn
                {
                    FeeType = dt.Rows[i]["FeeType"].ToString(),
                    FeeAmmount = dt.Rows[i]["Full"].ToString(),
                    Security = dt.Rows[i]["Security"].ToString(),
                    ExamSummer = dt.Rows[i]["ExamFee"].ToString(),
                    AlumniFee = dt.Rows[i]["Alumni"].ToString(),
                });
            }
            if(dt.Rows.Count > 0)
            {
                partPayment = Convert.ToInt32(dt.Rows[dt.Rows.Count-1]["Extra"]) / 2;
            }
            return Json(new { DList, partPayment }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult RedirectRequest()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                string[] str = Session["Redirect"].ToString().Split('#');
                ViewBag.Heading=str[0];
                ViewBag.Controller = str[1];
                ViewBag.Action = str[2];
                ViewBag.RollNo = Session["Student_RNO"].ToString();
                ExecuteMe.DeleteInsertUpdate("INSERT into session_manager(UniversityRollNo,PaymentOn,Heading,Controller,Action) VALUES ('"+ Session["Student_RNO"].ToString() + "',NOW(),'" + str[0] + "','" + str[1] + "','" + str[2] +"')", "Student");
                return View();
            }
        }


        public ActionResult PayOtherDues(MyParameter P)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            Session["Redirect"] = "Other Dues Processing Request#FeeSubmit#FeeSubmit#"+Session["Student_RNO"].ToString();
            return Content(HandleOtherPayment(P.P1,Session["Student_ID"].ToString(),P.P2,P.P3,P.P4));
        }
        public string HandleOtherPayment(string Cat,string StuID,string TID, string Remark, string Amt,string LocalId="",string MapAccount="",string MapAccountColumn="",string Ses="",string RequestType="")
        {

            if (TID == "New Admission Entrance")
            {
                return PaymentRequest(StuID, "Academic", Ses, Amt, Amt, "0", "0", "Entrance Exam", "", "Entrance Exam", "Entrance Exam", "0", "0", "0", "", "", "", "New Admission", "|Block@DD,Cheque,Cash");
            }
            if (TID == "-1")
            {
                return PaymentRequest(StuID, "", "", Amt, "0", "0", Amt, Remark, "Miss", "", "", "0", "0", "0");
            }
            else
            {
                if (Cat == "Other Payment")
                {
                    DataTable D = ExecuteMe.Select("SELECT MapRemark,TransactionID,LocalId,MapAccount,MapAccountColumn,(Amount-Paid-Rebate) 'Amount' from fee_stored_other where TransactionID=" + TID, "Fee");
                    if (D.Rows.Count > 0 && Convert.ToInt32(D.Rows[0]["Amount"].ToString()) > 0)
                    {
                        return PaymentRequest(StuID, D.Rows[0]["MapAccount"].ToString(), "", D.Rows[0]["Amount"].ToString(), (D.Rows[0]["MapAccountColumn"].ToString() == "Tution" ? D.Rows[0]["Amount"].ToString() : "0"), (D.Rows[0]["MapAccountColumn"].ToString() == "Security" ? D.Rows[0]["Amount"].ToString() : "0"), (D.Rows[0]["MapAccountColumn"].ToString() == "Miss" ? D.Rows[0]["Amount"].ToString() : "0"), D.Rows[0]["MapRemark"].ToString(), D.Rows[0]["MapAccountColumn"].ToString(), "", "", (D.Rows[0]["MapAccountColumn"].ToString() == "Alumni" ? D.Rows[0]["Amount"].ToString() : "0"), (D.Rows[0]["MapAccountColumn"].ToString() == "Extra1" ? D.Rows[0]["Amount"].ToString() : "0"), (D.Rows[0]["MapAccountColumn"].ToString() == "Extra2" ? D.Rows[0]["Amount"].ToString() : "0"), Cat, D.Rows[0]["TransactionID"].ToString(), D.Rows[0]["LocalId"].ToString());
                    }
                    else
                    {
                        return "Sorry! Invalid Payment Request Received";
                    }
                }
                else
                {
                    return PaymentRequest(StuID, MapAccount, "", Amt, (MapAccountColumn == "Tution" ? Amt : "0"), (MapAccountColumn == "Security" ? Amt : "0"), (MapAccountColumn == "Miss" ? Amt : "0"), Remark, MapAccountColumn, "", "", (MapAccountColumn == "Alumni" ? Amt : "0"), (MapAccountColumn == "Extra1" ? Amt : "0"), (MapAccountColumn == "Extra2" ? Amt : "0"), Cat, TID, LocalId);
                    //if (Cat == "ID Card Payment")
                    //{
                    //    return PaymentRequest(StuID, MapAccount, "", Amt, (MapAccountColumn == "Tution" ? Amt : "0"), (MapAccountColumn == "Security" ? Amt : "0"), (MapAccountColumn == "Miss" ? Amt : "0"), Remark, MapAccountColumn, "", "", (MapAccountColumn == "Alumni" ? Amt : "0"), (MapAccountColumn == "Extra1" ? Amt : "0"), (MapAccountColumn == "Extra2" ? Amt : "0"), Cat, TID, LocalId);
                    //}
                    //else
                    //{
                    //    return "Sorry! Invalid Request Received";
                    //}
                }
            }
        }


        //For Library Case Book Pending Not Required 

        //For Library Fine Case 
        //Tution,Security,Extra1,Extra2,Alumni=0   , TotalFee=Misc=OverallAmount,   ForColumn='Miss'     , Remark=Remark   ,


        //Other Payments
        //FeeFor=MapAccount,  ForColumn=MapAccountColumn , Remark=MapRemark   ,Tution,Security,Extra1,Extra2,Alumni=0   , TotalFee=Misc=OverallAmount,   OtherLinkedMode='Other Payment',OtherUniqueNo=TID, OtherSubUniqueNo=LocalID


        //MapAccountColumn 
        //Extra1 Send Amount In Same Parameter
        //Extra2 Send Amount In Same Parameter
        //Miss Send Amount In Same Parameter
        //Tution Send Amount In Same Parameter
        //Security Send Amount In Same Parameter
        //Alumni Send Amount In Same Parameter
        

        public string PaymentRequest(string StuId,string FeeFor, string Ses,string TotalFee, string Tution, string Security, string Misc, string Remark,string ForColumn,string PayMode, string AdmType,string Alumni,string Extra1, string Extra2, string OtherLinkedMode="", string OtherUniqueNo="-1", string OtherSubUniqueNo="-1", string RequestType = "Old", string BlockPayment = "")
        {            
            if (FeeFor == "")
            {
                FeeFor = "Academic";
            }
            if (Ses == "")
            {
                if (System.Web.HttpContext.Current.Session["Details"].ToString().Split('#')[2] == "PO")
                {
                    if (Session[Application.AMS.ToString()]!=null && Session[Application.AMS.ToString()].ToString().Length>0)
                    {
                        Ses = Session[Application.AMS.ToString()].ToString();
                    }
                    else
                    {
                        return "Sorry! Unable To Find Session";
                    }
                }
                else
                {
                    DataTable Mode = ExecuteMe.Select("SELECT MySes from student_semester where Student_ID=" + StuId, "Student");
                    if (Mode.Rows.Count > 0 && Mode.Rows[0][0].ToString().Length > 0)
                    {
                        Ses = Mode.Rows[0][0].ToString();
                    }
                    else
                    {
                        return "Sorry! Unable To Find Session";
                    }
                }
            }
            if (PayMode == "")
            {
                DataTable Mode = ExecuteMe.Select("SELECT IF(Type like '%Full%','Full','Half') 'Mode' from fee_management.fee_stored where Student_ID=" + StuId + " And `Session`='" + Ses + "' And FeeOf='" + FeeFor + "'", "Fee");
                PayMode = "Full";
                if (Mode.Rows.Count > 0 && Mode.Rows[0][0].ToString().Length>0)
                {
                    PayMode = Mode.Rows[0][0].ToString();
                }
            }
            if (AdmType== "")
            {
                AdmType = "Overall";
                if (FeeFor == "Academic")
                {
                    DataTable Mode = ExecuteMe.Select("SELECT Col1 from gla_student_management.student_admission_extra_details where Student_ID=" + StuId, "Fee");
                    if (Mode.Rows.Count > 0 && Mode.Rows[0][0].ToString().Length > 0)
                    {
                        AdmType = Mode.Rows[0][0].ToString();
                    }
                }      
            }
            //SELECT Col1 from gla_student_management.student_admission_extra_details where Student_ID=150018353 


            string query = "SELECT Tag,Site from siteurls where Type='Tags' And Tag='Secure Payment' order by Tag";
            DataTable dt = ExecuteMe.Select(query, "Student");
            if (dt.Rows.Count <= 0)
                return "Sorry! Please Process After Some Time";
            else
            {
                string tranremark = "$" + Remark + "$" + ForColumn;
                string Cat = AdmType;
                string clubvalue = RequestType+"|" + StuId + "|" + FeeFor + "|" + Ses + "|" + TotalFee + "|" + Tution + "|" + Security + "|" + Misc + "|" + Remark + tranremark + "|" + PayMode + "|" + Cat + "|" + StuId + "|" + Alumni + "|" + Extra1 + "|" + Extra2;
                string otherParam = "OtherLinkedMode@" + OtherLinkedMode + "|OtherUniqueNo@" + OtherUniqueNo + "|OtherSubUniqueNo@" + OtherSubUniqueNo + BlockPayment;
                string PaymentThrough = dt.Rows[0]["Site"].ToString();
                return "Ok:" + PaymentThrough + "?MyRequest=" + HttpUtility.HtmlEncode(Export.Encrypt(clubvalue)) + "&OtherData=" + HttpUtility.HtmlEncode(Export.Encrypt(otherParam));
            }
        }

        [HttpPost]
        public ActionResult SendMailMessage(MyParameter P)
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Invalid Service Access");
            }
            if(string.IsNullOrWhiteSpace(P.P1) || string.IsNullOrWhiteSpace(P.P2))
            {
                return Content("Sorry!! Invalid Details Found."); 
            }

            DataTable isEx = MyConnections.Select("SELECT Id,Student_ID,Category,Amount,ShortLink,RollOrReg FROM `payment_link_master` WHERE ShortLink='" + P.P1.Trim() + "' ;", "Student");
            if (isEx.Rows.Count <= 0)
            {
                return Content("Sorry!! Invalid Details Found.");
            }

            DataTable studentDet = MyConnections.Select("SELECT Corr_Mob_Student,Email from lms.student_master_temp WHERE Student_ID='"+ isEx.Rows[0]["Student_ID"].ToString() + "'", "Lms");
            if(studentDet.Rows.Count <= 0) 
            {
                return Content("Sorry!! Student Details Not Found.");
            }

            if(P.P2== "Message")
            {
                string Message = "Dear, pay your " + Export.ToTitle(isEx.Rows[0]["Category"].ToString().ToLower()) + " fee amount " + isEx.Rows[0]["Amount"].ToString() + " via click on " + P.P1.Trim() + " for id : " + isEx.Rows[0]["RollOrReg"].ToString() + ". Do not share this link. GLAU";

                string StatusSend = "Pending",ValidOrNot="No";
                Export.SendSMS(Message, studentDet.Rows[0][0].ToString(), out StatusSend, out ValidOrNot);
                
                MyConnections.DeleteInsertUpdate("INSERT INTO payment_mail_message_send ( PaymentId,Type,`Status`,SendOn,SendFrom,SendBy) VALUES ( '"+ isEx.Rows[0]["Id"].ToString() + "','Message','"+StatusSend+"',NOW(),'"+System.Web.HttpContext.Current.Request.UserHostAddress+"','"+ System.Web.HttpContext.Current.Session["Employee_ID"].ToString() + "')", "Student");

                return Content("Ok: Message Send Successfully");
            }
            if(P.P2== "Mail")
            {
           

                string msg = "<div style=\"width: 720px; font-family:Trebuchet MS; font-size:11px;\"><table width=\"100%\"><tr><td><table width=\"100%\" ><tr><td style=\"text-align: left; width:150px\"><div style=\"background-image:url(cid:Order); height:60px; width:141px \" /></td><td class=\"style2\"><span class=\"style5\">17km Stone, NH-2, Mathura-Delhi Road<br />P.O. Chaumuhan, Mathura-281 406 (U.P.) INDIA</span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Tel.: </span></strong><span class=\"style4\">+91-5662-250900, 250909</span></span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Fax: </span></strong><span class=\"style4\">+91-5662-241687</span></span></td></tr></table></td></tr></table><hr size=\"1\" /><table width=\"100%\"><tr><td class=\"style16\"><br/><p style='font-size:12px' align=\"center\" class=\"MsoNormal\"><strong><u>Pay Your "+ Export.ToTitle(isEx.Rows[0]["Category"].ToString().ToLower()) + " Fee</u></strong></p><br/></td></tr><tr><td class=\"style14\"><p class=\"MsoNormal\"><b style='font-weight:bold'>Dear, </b><br/><br/>Please pay your <b>" + Export.ToTitle(isEx.Rows[0]["Category"].ToString().ToLower()) + "<b> fee amount of " + isEx.Rows[0]["Amount"].ToString() + " via click on <b><a href='"+ P.P1.Trim() + "' target=\"_blank\">Pay</a></b> For student Login Id/Roll No. : " + isEx.Rows[0]["RollOrReg"].ToString() + ".<br/><br/><sapn >Do not share this link.</span></td></tr><tr><td align=\"center\" class=\"style6\"><table cellspacing=\"0\" cellpadding=\"0\" class=\"style1\" width=\"100%\"><tr><td style=\"text-align: left\"><strong><span class=\"style4\"><br/>Fee Department<br/>GLA University, <br>Mathura</span></strong></td></tr><tr><td style=\"text-align: left\">&nbsp;</td></tr><tr><td style=\"text-align: left\">&nbsp;</td></tr><tr><td style=\"padding: 10px; text-align: center; background-color: #1a5448; color: #FFFFFF;\">*** This is an automatically generated email, please do not reply ***<br/>Website : <a href=\"https://http://glauniversity.in\"><span style=\"color:white\" >https://glauniversity.in</span></a></td></tr></table></td></tr></table></div>";

                string FromEmail="", FromPass="";

                bool Find = Export.GetEMailDetails("Payment Link", out FromEmail, out FromPass);
                if(Find)
                {
                    string status =  Export.SendEmailWithLogo(studentDet.Rows[0][1].ToString().ToLower().Trim(), FromEmail, FromPass, Export.ToTitle(isEx.Rows[0]["Category"].ToString().ToLower()) +" Fee Payment - GLAU", msg);
                    MyConnections.DeleteInsertUpdate("INSERT INTO payment_mail_message_send ( PaymentId,Type,`Status`,SendOn,SendFrom,SendBy) VALUES ( '" + isEx.Rows[0]["Id"].ToString() + "','Mail','" + status + "',NOW(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + System.Web.HttpContext.Current.Session["Employee_ID"].ToString() + "')", "Student");
                    
                    if(status=="Success")
                        return Content("Ok: Mail Send Successfully");
                    else
                        return Content("Sorry!! Error During Mail Send. Try After Some Time..");

                }
                else
                {
                    return Content("Sorry!! Error During Mail Send. Try After Some Time..");
                }
                
            }
            return Content("Invalid Service Access");

        }

        [HttpPost]
        public ActionResult getCashChallanFeeDetail()
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Invalid Service Access");
            }
            string s = Session["Student_ID"].ToString();
            DataTable d = ExecuteMe.Select("select MRollNo from gla_student_management.student_semester where Student_ID='" + s + "'", Connection.Attendance.ToString());
            List<FeeDetailList> result = new List<FeeDetailList>();
            if (d.Rows.Count > 0)
            {
                result = StudentRepository.GetCashChallanDetail(d.Rows[0][0].ToString());
            }

            return Json(result, JsonRequestBehavior.AllowGet);
            //GetCashChallanDetail
        }

        [HttpPost]
        public ActionResult DeleteChallanDetail(string id)
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Invalid Service Access");
            }
            ExecuteMe.DeleteInsertUpdate("delete from fee_management.payment_challan_approval where id='" + id + "'", Connection.Attendance.ToString());
            return Content("Success");
        }

        [HttpPost]
        public ActionResult RecheckPaymentTransaction(string refNo,string bankname)
        {
            string paymentStatus="",message="";
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            try
            {
                if(bankname== "HDFCRO")
                {
                    RazorPayHDFC razorPayHDFC = new RazorPayHDFC();
                    razorPayHDFC.ProcessHDFCRO(refNo);
                    
                }
                DataTable dataTable = ExecuteMe.Select("SELECT `Status` from fee_management.payment_transactions where ReferenceNo='" + refNo + "'", "Fee");
                if (dataTable.Rows.Count > 0)
                {
                    paymentStatus= dataTable.Rows[0][0].ToString();
                }
                switch (paymentStatus)
                {
                    case "Success":
                        message = "Payment Success";
                        break;
                   case "In-Process":
                        message = "Payment In-Process";
                        break;
                    case "Pending":
                        message = "Payment Pending";
                        break;
                    case "Cancelled":
                        message = "Payment Reject";
                        break;
                    case "Aborted":
                        message = "Payment Aborted";
                        break;
                    default:
                        message = "Payment Status Not Found";
                        break;
                }
                return Json(new { Status = "Success", Message=message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = "Error", Message = ex.Message });
            }
        }

    }
}