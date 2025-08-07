using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using MySql.Data.MySqlClient;
using StudentPortal.Models;
using StudentPortalMaterial.ModelParam;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using static StudentPortalMaterial.Controllers.FeeSubmitController;

namespace StudentPortalMaterial.Controllers
{
    public class NewAdmissionController : Controller
    {
        // GET: NewAdmission
        //Step 1 Code
        public ActionResult EducationalSignUp()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["Menu"] = Export.GetMenu("New").ToList();
                return View();
            }
        }

        public ActionResult Dashboard1()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["Student_ID"] = Session["New_Student_ID"];
                Session["Menu"] = Export.GetMenu("New").ToList();
                return View();
            }
        }

        [HttpPost]
        public ActionResult LoadBasic()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            DataTable dtB = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from signup_student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And Session='" + Session["AddSession"] + "'", "Lms");
            List<object> basic = new List<object>();
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            string course = "";
            if (dtB.Rows[0]["Branch"].ToString().Trim().Length > 3)
            {
                course = dtB.Rows[0]["Course"].ToString() + " : " + dtB.Rows[0]["Branch"].ToString();
            }
            else
            {
                course = dtB.Rows[0]["Course"].ToString();
            }

            {
                basic.Add(new
                {
                    Course = course,
                    Nature = dtB.Rows[0]["Nature_Prog"].ToString(),
                    Name = textInfo.ToTitleCase(Session["Student_Name"].ToString().ToLower()),
                    FName = textInfo.ToTitleCase(dtB.Rows[0]["Father_Name"].ToString().ToLower()),
                    CourseType = dtB.Rows[0]["Semester"].ToString() == "III" ? "Lateral" : "Regular",
                    Sem = dtB.Rows[0]["Semester"].ToString().Length > 0 ? dtB.Rows[0]["Semester"].ToString() : "N.A.",
                    Office = dtB.Rows[0]["Admission_Office"].ToString(),
                    RegNo = dtB.Rows[0]["Mode_GLAU_Rgno"].ToString(),
                    AddType = dtB.Rows[0]["Admission_Type"].ToString(),
                    DOB = dtB.Rows[0]["DOB_Disp"].ToString(),
                    High_stream = dtB.Rows[0]["High_Stream"].ToString(),
                    High_year = dtB.Rows[0]["High_Year"].ToString(),
                    High_subjects = dtB.Rows[0]["High_Subjects"].ToString(),
                    High_max = dtB.Rows[0]["High_Max_Marks"].ToString(),
                    High_marks_obt = dtB.Rows[0]["High_Marks_Obt"].ToString(),
                    High_per = dtB.Rows[0]["High_Per"].ToString().Replace("NaN", ""),
                    Inter_stream = dtB.Rows[0]["Inter_Stream"].ToString(),
                    inter_board = dtB.Rows[0]["Inter_Board"].ToString(),
                    inter_year = dtB.Rows[0]["Inter_Year"].ToString(),
                    inter_subjects = dtB.Rows[0]["Inter_Subjects"].ToString(),
                    inter_max = dtB.Rows[0]["Inter_Max_Marks"].ToString(),
                    inter_marks_obt = dtB.Rows[0]["Inter_Marks_Obt"].ToString(),
                    inter_per = dtB.Rows[0]["Inter_Per"].ToString().Replace("NaN", ""),
                    grad_stream = dtB.Rows[0]["Grad_Stream"].ToString(),
                    grad_board = dtB.Rows[0]["Grad_Board"].ToString(),
                    grad_year = dtB.Rows[0]["Grad_Year"].ToString(),
                    grad_subjects = dtB.Rows[0]["Grad_Subjects"].ToString(),
                    grad_max = dtB.Rows[0]["Grad_Max_Marks"].ToString(),
                    grad_marks_obt = dtB.Rows[0]["Grad_Marks_Obt"].ToString(),
                    grad_per = dtB.Rows[0]["Grad_Per"].ToString().Replace("NaN", ""),
                    PG_stream = dtB.Rows[0]["PG_Stream"].ToString(),
                    PG_board = dtB.Rows[0]["PG_Board"].ToString(),
                    PG_year = dtB.Rows[0]["PG_Year"].ToString(),
                    txt_PG_subjects = dtB.Rows[0]["PG_Subjects"].ToString(),
                    PG_max = dtB.Rows[0]["PG_Max_Marks"].ToString(),
                    PG_marks_obt = dtB.Rows[0]["PG_Marks_Obt"].ToString(),
                    PG_per = dtB.Rows[0]["PG_Per"].ToString().Replace("NaN", ""),
                    phy = dtB.Rows[0]["For_Btech_Physics_Marks"].ToString(),
                    chem = dtB.Rows[0]["For_Btech_Chemistry_Marks"].ToString(),
                    maths = dtB.Rows[0]["For_Btech_Maths_Marks"].ToString(),
                    eng = dtB.Rows[0]["For_Btech_English_Marks"].ToString(),
                    other_sub = dtB.Rows[0]["For_Btech_Other_Marks"].ToString(),
                    pcm_per = dtB.Rows[0]["For_Btech_PCM_Per"].ToString(),
                    ovrall_per = dtB.Rows[0]["For_Btech_Over_Per"].ToString().Replace("NaN", ""),
                    High_School = dtB.Rows[0]["High_School"].ToString().Trim(),
                    Inter_School = dtB.Rows[0]["Inter_School"].ToString().Trim(),
                    Grad_School = dtB.Rows[0]["Grad_School"].ToString().Trim(),
                    PG_School = dtB.Rows[0]["PG_School"].ToString().Trim(),
                    High_District = dtB.Rows[0]["High_City"].ToString(),
                    Inter_District = dtB.Rows[0]["Inter_City"].ToString(),
                    Grad_District = dtB.Rows[0]["Grad_City"].ToString(),
                    PG_District = dtB.Rows[0]["PG_City"].ToString(),
                    high_rno = dtB.Rows[0]["High_RNo"].ToString(),
                    inter_rno = dtB.Rows[0]["Inter_RNo"].ToString(),
                    grad_rno = dtB.Rows[0]["Grad_RNo"].ToString(),
                    PG_rno = dtB.Rows[0]["PG_RNo"].ToString(),
                });
            }
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("Select DISTINCT Mode_GLAU_Rgno 'Reg',A.Course,A.Branch 'Branch',A.Semester 'Sem',DATE_FORMAT(CourseRegistrationDoneOn,'%d %b, %Y') 'DOR' from lms.signup_student_master_temp A, lms.course B where A.Course=B.Course_Name And IFNULL(A.Branch,'')=IFNULL(B.Branch,'') And A.Admission_Type=B.Admission_Type And A.Semester=B.Semester And A.Nature_Prog=B.Type And Mode_GLAU_Rgno='" + Session["Student_RNO"].ToString() + "'  And CourseRegistrationDoneOn is not NULL ORDER BY CourseRegistrationDoneOn", "Lms");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new
                {
                    RegNo = dt.Rows[i]["Reg"].ToString(),
                    Course = dt.Rows[i]["Course"].ToString(),
                    Branch = dt.Rows[i]["Branch"].ToString(),
                    Sem = dt.Rows[i]["Sem"].ToString(),
                    On = dt.Rows[i]["DOR"].ToString(),
                });
            }
           
            
            string stepD = TempData.Peek("fstep").ToString();

            return Json(new { lb = basic, lpre = list, step = stepD }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult StudyModeChange(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<string> course = new List<string>();
            DataTable dt = ExecuteMe.Select("Select DISTINCT Course_Name as 'Text',Course_Name as 'Value' from course where Branch!='Not Yet Decided' And CourseStatus='Active' And Type='" + dd.Text + "'  And BookingStartFrom is not NULL And BookingEndTill is not NULL And DATE(BookingStartFrom)<=DATE(now()) And DATE(BookingEndTill)>=DATE(now()) ORDER BY Course_Name ;", "Lms");
            course.Add("");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                course.Add(dt.Rows[i]["Text"].ToString());
            }
            return Json(course, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult CourseChange(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("Select DISTINCT TRIM(IFNULL(Branch,'')) as 'Text',TRIM(IFNULL(Branch,'')) as 'Value' from course where IFNULL(Branch,'')!='Not Yet Decided' And CourseStatus='Active' And Type='" + dd.Text + "' And Course_Name='" + dd.Value + "' And LENGTH(TRIM(IFNULL(Branch,'')))>0  And BookingStartFrom is not NULL And BookingEndTill is not NULL And DATE(BookingStartFrom)<=DATE(now()) And DATE(BookingEndTill)>=DATE(now()) ORDER BY Branch ;", "Lms");
            List<string> branch = new List<string>();
            List<DropdownTextValue> sem = new List<DropdownTextValue>();
            if (dt.Rows.Count > 0)
                branch.Add("");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    branch.Add(dt.Rows[i]["Text"].ToString());
                }
            }
            else
            {
                branch.Add("No Branch");
                DataTable dt2 = ExecuteMe.Select("Select DISTINCT DISTINCT CAST(IF(Semester = 'I',IF(Admission_Type='Regular','I Year','I Year - Sponsored'),'Lateral Entry (II - Year)') as CHAR) as 'Text',CONCAT(Semester,'#',Admission_Type) as 'Value' from course where IFNULL(Branch,'')!='Not Yet Decided' And CourseStatus='Active' And Type='" + dd.Text + "' And Course_Name='" + dd.Value + "' And LENGTH(TRIM(IFNULL(Semester,'')))>0  And BookingStartFrom is not NULL And BookingEndTill is not NULL And DATE(BookingStartFrom)<=DATE(now()) And DATE(BookingEndTill)>=DATE(now()) ORDER BY Semester;", "Lms");
                sem.Add(new DropdownTextValue { Text = "", Value = "" });
                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    sem.Add(new DropdownTextValue
                    {
                        Text = dt2.Rows[i]["Text"].ToString(),
                        Value = dt2.Rows[i]["Value"].ToString(),
                    });
                }
            }

            return Json(new { lbranch = branch, lsem = sem }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult BranchChange(BranchCH dd)
        {
            if (Session["Student_Name"] == null || dd.Branch == null || dd.Branch == "")
            {
                return null;
            }

            string br = "";
            if (dd.Branch.Length > 0 && dd.Branch != "No Branch")
            {
                br = " And Branch='" + dd.Branch + "' ";
            }
            DataTable dt = ExecuteMe.Select("Select DISTINCT DISTINCT Admission_Type,CAST(IF(Semester = 'I',IF(Admission_Type='Regular','I Year','I Year - Sponsored'),'Lateral Entry (II - Year)') as CHAR) as 'Text',CONCAT(Semester,'#',Admission_Type) as 'Value' from course where IFNULL(Branch,'')!='Not Yet Decided' And CourseStatus='Active' And Type='" + dd.Type + "' And Course_Name='" + dd.Course + "' " + br + " And LENGTH(TRIM(IFNULL(Semester,'')))>0  And BookingStartFrom is not NULL And BookingEndTill is not NULL And DATE(BookingStartFrom)<=DATE(now()) And DATE(BookingEndTill)>=DATE(now()) ORDER BY Semester;", "Lms");
            List<DropdownTextValue> sem = new List<DropdownTextValue>();
            sem.Add(new DropdownTextValue { Text = "", Value = "" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sem.Add(new DropdownTextValue
                {
                    Text = dt.Rows[i]["Text"].ToString(),
                    Value = dt.Rows[i]["Value"].ToString(),
                });
            }
            return Json(sem, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult AddTypeChange(BranchCH bb) //Semester Pass In Param
        {
            if (Session["Student_Name"] == null || bb.AddType == null || bb.AddType == "" || bb.Semester == "" || bb.Course == "" || bb.Course == null)
            {
                return null;
            }
            string br = "";
            if (bb.Branch != null && bb.Branch.Length > 0 && bb.Branch != "No Branch")
            {
                br = " And Branch='" + bb.Branch + "' ";
            }
            string[] splt = bb.AddType.Split('#');
            DataTable dt = ExecuteMe.Select("Select DISTINCT A.MinQualText 'Text',A.MinQual 'Value' from lms.course_eligibility A, lms.course B where A.`Code`=B.`Code` And A.Semester=B.Semester And IFNULL(Branch,'')!='Not Yet Decided' And CourseStatus='Active' And Type='" + bb.Type + "' And Course_Name='" + bb.Course + "' " + br + " And LENGTH(TRIM(IFNULL(A.Semester,'')))>0  And A.Semester='" + bb.Semester + "' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',A.CampusCodes) ORDER BY A.MinQual,A.MinQualText", "Lms");
            List<DropdownTextValue> minQua = new List<DropdownTextValue>();
            minQua.Add(new DropdownTextValue { Text = "", Value = "" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                minQua.Add(new DropdownTextValue
                {
                    Text = dt.Rows[i]["Text"].ToString(),
                    Value = dt.Rows[i]["Value"].ToString(),
                });
            }
            return Json(minQua, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult MinQualificationChange(BranchCH bb)
        {
            if (Session["Student_Name"] == null || bb.AddType == null || bb.AddType == "" || bb.MinQua == null || bb.MinQua == "")
            {
                return null;
            }
            string br = "";
            if (bb.Branch != null && bb.Branch.Length > 0 && bb.Branch != "No Branch")
            {
                br = " And Branch='" + bb.Branch + "' ";
            }
            string[] splt = bb.AddType.Split('#');
            DataTable dt = ExecuteMe.Select("Select DISTINCT A.Subjective as 'Text',CAST(CONCAT(A.Subjective,'#',A.MinQual,'#',A.MinPer,'#',A.MinPCM,'#',A.Relaxation,'#',A.MinAge) as CHAR) 'Value' from lms.course_eligibility A, lms.course B where A.`Code`=B.`Code` And A.Semester=B.Semester And IFNULL(Branch,'')!='Not Yet Decided' And CourseStatus='Active' And Type='" + bb.Type + "' And Course_Name='" + bb.Course + "' " + br + " And LENGTH(TRIM(IFNULL(A.Semester,'')))>0 And A.MinQualText='"+bb.MinQuaText2+"' And A.MinQual=" + bb.MinQua.Split('#')[0] + " And A.Semester='" + bb.Semester + "' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',A.CampusCodes)  ORDER BY A.Subjective", "Lms");
            List<DropdownTextValue> Disc = new List<DropdownTextValue>();
            Disc.Add(new DropdownTextValue { Text = "", Value = "" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                Disc.Add(new DropdownTextValue
                {
                    Text = dt.Rows[i]["Text"].ToString(),
                    Value = dt.Rows[i]["Value"].ToString(),
                });
            }
            return Json(Disc, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult CategoryChangeStep1(BranchCH bb)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<string> board = new List<string>();
            string ExamName = "", ElgDetails = "";
            bool pcm_per = false;
            string Label_93 = "0";
            if (bb.Discipline != null && bb.Discipline != "")
            {
                bb.MinQua = bb.MinQua.Split('#')[0];
                if (bb.Discipline.Contains("#"))
                {
                    string[] splt = bb.Discipline.Split('#');
                    string Label41 = splt[1];
                    string Label_91 = splt[2];
                    string Label_92 = splt[3];
                    Label_93 = splt[4];
                    string Label_94 = splt[5];
                    pcm_per = false;
                    if (splt[1] != "0")
                    {
                        ElgDetails = ElgDetails + "* Minimum Qualification Required `" + bb.MinQuaText.Replace("\n", "").Trim() + "`.<br/>";
                    }
                    if (splt[2] != "0")
                    {
                        ElgDetails = ElgDetails + "* Minimum %Age For Above Selected Exam Is `" + splt[2] + "%`.<br/>";

                    }
                    if (splt[3] != "0")
                    {
                        ElgDetails = ElgDetails + "* Minimum PCM %Age at 12th Level Is `" + splt[3] + "%`.<br/>";
                        pcm_per = true;
                    }
                    if ((bb.Category == "SC" || bb.Category == "ST") && splt[4] != "0")
                    {
                        ElgDetails = ElgDetails + "* Relaxation in Overall %Age Is `" + splt[4] + "%` Due To `" + bb.Category + "` Category.<br/>";
                    }
                    if (splt[5] != "0")
                    {
                        ElgDetails = ElgDetails + "* Minimum Age Required For This Course Till `31.12." + DateTime.Now.Year + "` Is `" + splt[5] + " Yrs.`.<br/>";
                    }

                    //txt_year.Items.Remove("Awaited");
                    //txt_year.Items.Insert(1, "Awaited");

                    if ((Convert.ToInt32(bb.MinQua)) == 1)
                    {
                        ExamName = "10th";
                        board = BoardandBindOnly("Board");
                    }
                    if ((Convert.ToInt32(bb.MinQua)) == 2)
                    {

                        ExamName = "12th";
                        if (bb.AddType.Contains("Lateral"))
                        {
                            ExamName = "Diploma";
                        }
                        board = BoardandBindOnly("Board");
                    }
                    if ((Convert.ToInt32(bb.MinQua)) == 3)
                    {
                        ExamName = "Graduation";
                        board = BoardandBindOnly("University");
                    }
                    if ((Convert.ToInt32(bb.MinQua)) == 4)
                    {
                        ExamName = "Post Grad.";
                        board = BoardandBindOnly("University");
                    }
                }
            }
            return Json(new { Exam = ExamName, lboard = board, ElgMsg = ElgDetails, pcmPer = pcm_per, relaxPer = Label_93 }, JsonRequestBehavior.DenyGet);
        }
        public List<string> BoardandBindOnly(string type)
        {
            List<string> board = new List<string>();
            try
            {
                DataTable dt = ExecuteMe.Select("Select DISTINCT Board from boardsanduniversity where Type='" + type + "'  ORDER BY Board;", "Student");
                board.Add("");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    board.Add(dt.Rows[i]["Board"].ToString());
                }

            }
            catch (Exception EE)
            {
                return null;
            }
            return board;
        }

        [HttpPost]
        public ActionResult RegisterInCourse(BranchCH bb)
        {
            //try
            {
                if (bb.PCMPercentage == null) bb.PCMPercentage = "";
                if (bb.Percentage == null) bb.Percentage = "";
                if (bb.ReferredBy == null) bb.ReferredBy = "";
                if (bb.RefferalCode == null) bb.RefferalCode = "";
                if (bb.ReferredByCode == null) bb.ReferredByCode = "";

                bb.MinQua = bb.MinQua.Split('#')[0];

                string RStatus = "", RMsg = "Ok";

                switch (bb.ReferredBy)
                {
                    case "Alumni":
                        DataTable dt = ExecuteMe.Select("SELECT University_Roll_No,`Name`,ReferralCode,Work_Mobile_Phone FROM alumni_management.alumni_master WHERE University_Roll_No='" + bb.ReferredByCode + "' and ReferralCode='"+ bb.RefferalCode + "'", "Student");
                        if (dt.Rows.Count > 0)
                        {
                            RStatus = "Ok";
                            RMsg = "Ok";
                        }
                        else
                        {
                            RStatus = "Error";
                            RMsg = "Sorry! Referral Code Missed Match";
                        }
                        break;
                    case "GLAU Staff":
                        DataTable dt1 = ExecuteMe.Select("SELECT first_name,contactno,ReferralCode FROM salary_management.emp_master WHERE employee_code='" + bb.ReferredByCode + "' and ReferralCode='" + bb.RefferalCode + "' AND `status`='Active'", "Student");
                        if (dt1.Rows.Count > 0)
                        {
                            RStatus = "Ok";
                            RMsg = "Ok";
                        }
                        else
                        {
                            RStatus = "Error";
                            RMsg = "Sorry! Referral Code Missed Match";
                        }
                        break;
                    case "Current Student":
                        DataTable dt2 = ExecuteMe.Select("SELECT B.`Name`,RNo,ReferralCode,MobS FROM gla_student_management.student_semester A,gla_student_management.registrations B WHERE A.Student_ID=B.ID AND RNo='" + bb.ReferredByCode + "' and ReferralCode='" + bb.RefferalCode + "'", "Student");
                        if (dt2.Rows.Count > 0)
                        {
                            RStatus = "Ok";
                            RMsg = "Ok";
                        }
                        else
                        {
                            RStatus = "Error";
                            RMsg = "Sorry! Referral Code Missed Match";
                        }
                        break;
                    case "None Of The Above":
                        break;
                }
                if (RMsg != "Ok")
                    return Content(RMsg);

                if (Session["MyType"].ToString() == "LMS")
                {
                    string checkC = CheckPreCourse(bb);
                    if (checkC != "")
                    {
                        return Content(checkC);
                    }
                    string Student_Rno = Session["Student_RNO"].ToString();
                    string[] ss = bb.AddType.Split('#');
                    {
                        string query = "update signup_student_master_temp set Nature_Prog='" + bb.Type + "', Category= '" + bb.Category + "',Course='" + bb.Course + "',Branch='" + (bb.Branch == "No Branch" ? "" : bb.Branch) + "',Semester='" + bb.Semester + "',Admission_Type='" + bb.AddType + "',ReferralBy='"+bb.ReferredBy+ "',ReferralCode='"+bb.RefferalCode.Trim()+"'";
                        query = query + ",CourseRegistrationDoneOn=now(),CourseRegistrationFoneFrom='" + Request.UserHostAddress + "' where Mode_GLAU_Rgno = '" + Student_Rno + "'";
                        ExecuteMe.DeleteInsertUpdate(query, "Lms");
                    }
                    {
                        string query = "update signup_student_master_temp set High_RNo=IF(High_RNo=ReferenceNo,'',High_RNo),For_Btech_PCM_Per='" + bb.PCMPercentage + "',Gender='" + bb.Gender + "',DOB='" + Convert.ToDateTime(bb.DOB).ToString("yyyy-MM-dd") + "',";

                        if ((Convert.ToInt32(bb.MinQua)) == 1)
                        {
                            query = query + "High_Board ='" + bb.BoardUniversity + "',High_Year ='" + bb.PassingYear + "',High_Per = '" + bb.Percentage + "',";
                        }
                        if ((Convert.ToInt32(bb.MinQua)) == 2)
                        {
                            query = query + "Inter_Board ='" + bb.BoardUniversity + "',Inter_Year ='" + bb.PassingYear + "',Inter_Per = '" + bb.Percentage + "',For_Btech_Over_Per='" + bb.Percentage + "',";
                        }
                        if ((Convert.ToInt32(bb.MinQua)) == 3)
                        {
                            query = query + "Grad_Board ='" + bb.BoardUniversity + "',Grad_Year ='" + bb.PassingYear + "',Grad_Per = '" + bb.Percentage + "',";
                        }
                        if ((Convert.ToInt32(bb.MinQua)) == 4)
                        {
                            query = query + "PG_Board ='" + bb.BoardUniversity + "',PG_Year ='" + bb.PassingYear + "',PG_Per = '" + bb.Percentage + "',";
                        }

                        query = query + "Educational_Last=now(),Educational_Status='Pending'";
                        query = query + "where Mode_GLAU_Rgno = '" + Student_Rno + "'";
                        ExecuteMe.DeleteInsertUpdate(query, "Lms");
                    }
                    string rlx = "0";
                    if (bb.Category == "SC" || bb.Category == "ST")
                    {
                        rlx = "1";
                    }
                    {
                        string query = "insert into signup_student_eligibility (GLARegNo,MinQualText,MinQualNum,MinDisciText,ValidationPattern,DoneOn,DoneFrom,AllowRelax) values ('" + Student_Rno + "','" + bb.MinQuaText + "','" + bb.MinQua + "','" + bb.DisciplineText + "','" + bb.Discipline + "',now(),'" + Request.UserHostAddress + "','" + rlx + "')";
                        ExecuteMe.DeleteInsertUpdate(query, "Lms");
                    }
                    {
                        string[] ss1 = bb.Discipline.Split('#');
                        string query = "select Distinct Tag,Code,MinQual,MinPer,MinPCM,Relaxation,MinAge,Branch,Semester from course where Type='" + bb.Type + "' And Course_Name='" + bb.Course + "' And Branch='" + (bb.Branch == "No Branch" ? "" : bb.Branch) + "' And Semester='" + bb.Semester + "' And Admission_Type='" + bb.AddType + "'";
                        DataTable dt3 = ExecuteMe.Select(query, "Lms");

                        Session["ReCheck"] = "Yes";
                        string pd = "";
                        if (rlx == "0")
                        {
                            pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#0#" + ss1[5];
                        }
                        else
                        {
                            pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#" + ss1[4] + "#" + ss1[5];
                        }

                        Session["Details"] = Session["Student_Name"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt3.Rows[0]["Semester"] + "#" + dt3.Rows[0]["Code"].ToString() + "#" + pd + "#" + dt3.Rows[0]["Branch"].ToString() + "#";

                    }

                    return Content("Ok:/NewAdmission/PersonalDeatilsUpdate");
                }
            }
            //catch(Exception ex)
            //{
            //    return Content("Something is Going Wrong.Please Try After Some Time");
            //}
            return Content("");
        }
        protected string CheckPreCourse(BranchCH bb)
        {
            DataTable dtHU = ExecuteMe.Select("select * from signup_request where UserGLARegNo='" + Session["Student_RNO"].ToString() + "'", "Lms");

            DataTable dt = ExecuteMe.Select("Select DISTINCT Mode_GLAU_Rgno 'Reg',A.Course,A.Branch 'Branch',A.Semester 'Sem',DATE_FORMAT(CourseRegistrationDoneOn,'%d %b, %Y') 'DOR' from lms.signup_student_master_temp A, lms.course B where A.Course=B.Course_Name And A.Branch=B.Branch And A.Admission_Type=B.Admission_Type And A.Semester=B.Semester And A.Nature_Prog=B.Type And High_RNo='" + dtHU.Rows[0]["UserHighRoll"].ToString() + "'  And  `Session`='"+Session[Application.LMS.ToString()]+"' And CourseRegistrationDoneOn is not NULL And Main=(Select DISTINCT Main from lms.course where Course_Name='" + bb.Course + "' LIMIT 1) ORDER BY CourseRegistrationDoneOn;", "Lms");
            if (dt.Rows.Count <= 0)
            {
                return "";
            }
            else
            {
                DataTable dt1 = ExecuteMe.Select("Select IFNULL(MAX(MaxCourseAttempt),1) from lms.course where Course_Name='" + bb.Course + "'", "Lms");
                if (dt1.Rows.Count <= 0)
                {
                    return "";
                }
                else
                {
                    if (dt.Rows.Count >= Convert.ToInt32(dt1.Rows[0][0].ToString()))
                    {
                        return "Sorry! You Have Already Registered For `" + bb.Course + "` Course " + dt.Rows.Count.ToString() + " Times. No More Registration Possible For The Same Course";
                    }
                    else
                    {
                        return "";
                    }
                }
            }
        }
        public ActionResult PersonalDeatilsUpdate()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["Menu"] = Export.GetMenu("New").ToList();
                DataTable cmd = ExecuteMe.Select("Select Academic_Last,Resident_Last,Educational_Last from signup_student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And Session='" + Session["AddSession"] + "'", "Lms");
                if (cmd.Rows.Count > 0)
                {
                    ViewBag.Open = "Yes";
                }
                else
                {
                    ViewBag.Open = "No";
                }
                if (Request.QueryString["step"] != null && Request.QueryString["step"].Length > 0)
                {
                    TempData["step"] = Request.QueryString["step"].ToString();
                }
                DataTable dtCheck = ExecuteMe.Select("SELECT * FROM signup_payment_transactions WHERE Student_ID='" + Session["Student_RNO"] + "' AND `Status`='Success' AND ExamStatus='Not Book'", "Lms");
                if (Session["ExamDetails"] != null && dtCheck.Rows.Count > 0)
                {
                    update_APTech_Status(Session["ExamDetails"].ToString());
                }
                return View();
            }
        }

        [HttpPost]
        public JsonResult GetStudentBasic()
        {
            if (Session["Student_RNO"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from signup_student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And Session='" + Session["AddSession"] + "'", "Lms");
            List<object> list = new List<object>();
            string course = "";
            if (dt.Rows[0]["Branch"].ToString().Trim().Length > 3)
            {
                course = dt.Rows[0]["Course"].ToString() + " : " + dt.Rows[0]["Branch"].ToString();
            }
            else
            {
                course = dt.Rows[0]["Course"].ToString();
            }
            list.Add(new
            {
                Course = course,
                CourseT = dt.Rows[0]["Course"].ToString(),
                Branch = dt.Rows[0]["Branch"].ToString(),
                Nature = dt.Rows[0]["Nature_Prog"].ToString(),
                Session = dt.Rows[0]["Session"].ToString(),
                Semester = dt.Rows[0]["Semester"].ToString(),
                CourseType = dt.Rows[0]["Semester"].ToString() == "III" ? "Lateral" : "Regular",
                AddOffice = dt.Rows[0]["Admission_Office"].ToString(),
                AddType = dt.Rows[0]["Admission_Type"].ToString(),
                FirstName = dt.Rows[0]["Student_FName"].ToString(),
                LastName = dt.Rows[0]["Student_LName"].ToString(),
                MiddleName = dt.Rows[0]["Student_MName"].ToString(),
                FName = dt.Rows[0]["Father_Name"].ToString(),
                DOB = dt.Rows[0]["DOB_Disp"].ToString(),
                Category = dt.Rows[0]["Category"].ToString(),
                SMobile = dt.Rows[0]["Corr_Mob_Student"].ToString(),
                FMobile = dt.Rows[0]["Corr_Mob_Father"].ToString(),
                Gender = dt.Rows[0]["Gender"].ToString(),
                SEmail = dt.Rows[0]["Email"].ToString(),
                SubCategory = dt.Rows[0]["Other_Category"].ToString(),
                RegNo = Session["Student_RNO"].ToString(),
                Address1 = dt.Rows[0]["Corr_HNO"].ToString(),
                Address2 = dt.Rows[0]["Corr_Post"].ToString(),
                Tehsil = dt.Rows[0]["Corr_Area"].ToString(),
                Pin = dt.Rows[0]["Corr_Pin"].ToString(),
                Telephone = dt.Rows[0]["Corr_Phno"].ToString(),
                Country = dt.Rows[0]["Corr_Country"].ToString(),
                District = dt.Rows[0]["Corr_District"].ToString(),
                State = dt.Rows[0]["Corr_State"].ToString(),
                Adhar=dt.Rows[0]["MyUUIDNo"].ToString(),
            });

            List<object> doc = new List<object>();
            for (int i = 0; i < 3; i++)
            {
                string str = "", doctype = "";
                if (i == 0) { str = " AND DocumentType='SIGN'"; doctype = "Signature"; }
                if (i == 1) { str = " AND DocumentType='PHOTO'"; doctype = "Photograph"; }
                if (i == 2) { str = " AND DocumentType='UUID'"; doctype = "Aadhar Card"; }
                DataTable dtd = ExecuteMe.Select("SELECT DocumentName,DATE_FORMAT(UploadedOn,'%d.%m.%Y') 'On',DocumentType FROM signup_student_documents WHERE GLARegistrationID='" + Session["Student_RNO"] + "' " + str + "", "Lms");
                if (dtd.Rows.Count > 0)
                {
                    string folder = dtd.Rows[0]["DocumentType"].ToString() == "PHOTO" ? "PHOTOS" : dtd.Rows[0]["DocumentType"].ToString();
                    string ext = dtd.Rows[0]["DocumentType"].ToString() == "UUID" ? ".pdf" : ".jpg";
                  
                    doc.Add(new
                    {
                        Doc = doctype,
                        On = dtd.Rows[0]["On"],
                        Url = "https://glauniversity.in:/Students/Admission/" + folder + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ext,
                    });
                }
                else
                {
                    doc.Add(new
                    {
                        Doc = doctype,
                        On = "",
                        Url = "",
                    });
                }
            }
            return Json(new { list = list, docList = doc }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult getSinglePageDocument()
        {
            List<object> doc = new List<object>();
            for (int i = 0; i < 3; i++)
            {
                string str = "", doctype = "";
                if (i == 0) { str = " AND DocumentType='SIGN'"; doctype = "Signature"; }
                if (i == 1) { str = " AND DocumentType='PHOTO'"; doctype = "Photograph"; }
                if (i == 2) { str = " AND DocumentType='UUID'"; doctype = "Aadhar Card"; }
                DataTable dtd = ExecuteMe.Select("SELECT DocumentName,DATE_FORMAT(UploadedOn,'%d.%m.%Y') 'On',DocumentType FROM signup_student_documents WHERE GLARegistrationID='" + Session["Student_RNO"] + "' " + str + "", "Lms");
                if (dtd.Rows.Count > 0)
                {
                    string folder = dtd.Rows[0]["DocumentType"].ToString() == "PHOTO" ? "PHOTOS" : dtd.Rows[0]["DocumentType"].ToString();
                    string ext = dtd.Rows[0]["DocumentType"].ToString() == "UUID" ? ".pdf" : ".jpg";
                    doc.Add(new
                    {
                        Doc = doctype,
                        On = dtd.Rows[0]["On"],
                        Url = "https://glauniversity.in:/Students/Admission/" + folder + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ext,
                    });
                }
                else
                {
                    doc.Add(new
                    {
                        Doc = doctype,
                        On = "",
                        Url = "",
                    });
                }
            }
            return Json(doc, JsonRequestBehavior.DenyGet);
        }

        public ActionResult PayCheck()
        {
            return Redirect("/NewAdmission/SinglePage");
        }

        [HttpPost]
        public ActionResult SavePersonalDetails(NewAddSavePersonalDe data)
        {
            if (Session["Student_RNO"] == null)
            {
                return null;
            }
            
            data.SEmail = data.SEmail == null ? "" : data.SEmail;
            ExecuteMe.DeleteInsertUpdate("update signup_student_master_temp set Other_Category='" + data.SubCategory + "',Corr_Mob_Student='" + data.SMobile + "',Corr_Mob_Father='" + data.FMobile + "',Academic_Last=now(),Academic_Status='Pending' where Mode_GLAU_Rgno = '" + Session["Student_RNO"].ToString() + "'", "Lms");
            data.Address2 = data.Address2 == null ? "" : data.Address2;
            data.Tehsil = data.Tehsil == null ? "" : data.Tehsil;
            data.Tehsil = data.Tehsil == null ? "" : data.Tehsil;
            data.Block = data.Block == null ? "" : data.Block;
            data.Aadhar = data.Aadhar == null ? "" : data.Aadhar;
            ExecuteMe.DeleteInsertUpdate("update signup_student_master_temp set MyUUIDNo='"+data.Aadhar+"',Corr_Phno='" + data.Telephone + "',Corr_HNO='" + data.Address1.ToUpper() + "',Corr_Area='" + data.Tehsil.Trim().ToUpper() + "',Corr_Block='" + data.Block.Trim().ToUpper() + "',Corr_Post='" + data.Address2.Trim().ToUpper() + "',Corr_Pin='" + data.Pin + "' where Mode_GLAU_Rgno = '" + Session["Student_RNO"].ToString() + "'", "Lms");

            //if (Session["AdmitMode"].ToString() == "Online")
            //{
            //    DataTable dt = ExecuteMe.Select("SELECT RequestBy FROM signup_payment_transactions WHERE Student_ID='" + Session["Student_RNO"].ToString() + "' AND `Status`='Success';", "Lms");
            //    if (dt.Rows.Count == 0)
            //    {
            //       //Check current session before run
            //        string q = "insert into lms.signup_payment_transactions (ReferenceNo,RequestType,RequestBy,RequestName,ChallanFor,`Session`,Course,`Name`,Father_Name,File_No,Student_ID,BankName,AccountNo,OfflineOnline,PaymentMode,FeeType,FeeCategory,Amount,Tution,`Security`,Exam,Excess,Misc,Remark,DoneOn,DoneFrom,`Status`,ProcessedOn,MaturedOn,TransactionStatus,TransactionAmount,TransactionDate,TransactionMode,TransferStatus,TransferOn,TransferBy,ServiceNo,Alumni,Extra1,Extra2,Col1,Col3,CCode,Fee,Discount,CouponCode) Select (Select IF(MAX(M.ReferenceNo) is null,CAST(DATE_FORMAT(now(),'99%y%m%d0001') as CHAR),(Select CAST(MAX(M.ReferenceNo)+1 as CHAR))) from signup_payment_transactions M where M.ReferenceNo like CAST(DATE_FORMAT(now(),'99%y%m%d%') as CHAR)),'LMS','" + Session["Student_RNO"].ToString().Trim().ToUpper() + "','" + Session["Student_Name"] + "','Academic',(Select * FROM lms.current_session),B.Tag,Concat(Student_FName,IF(Student_MName!='',CONCAT(' ',Student_MName),''),IF(Student_LName!='',CONCAT(' ',Student_LName),'')),Father_Name,A.ReferenceNo,Mode_GLAU_Rgno,'Center','N/A','Offline','Online GLAU','Full','Entrance Exam','0','0','0','0','0','0','',now(),'LMS','Success',DATE(NOW()),DATE(NOW()),'E000','0',DATE(NOW()),'','Transfer',now(),'" + Session["Student_RNO"] + "#" + Session["Student_Name"].ToString().Trim().ToUpper() + "','N/A','0','0','0',A.Semester,now(),B.`Code`,'0','0','' from lms.signup_student_master_temp A, lms.course B where A.Course=B.Course_Name And A.Branch=B.Branch And A.Nature_Prog=B.Type And A.Semester=B.Semester And A.Admission_Type=B.Admission_Type And `Session`=(Select * from lms.current_session) And Mode_GLAU_Rgno='" + Session["Student_RNO"].ToString() + "' And CourseRegistrationDoneOn is not NULL And Educational_Last is not NULL;";
            //        ExecuteMe.DeleteInsertUpdate(q, "Lms");

            //        //Exam Exempted for Online Admission
            //        ExecuteMe.DeleteInsertUpdate("UPDATE lms.lead_master SET ExamBooked='Yes',ExamClearedOn=now(),ExamStatus='Exempted',TotalScore=55,ScoreDetails='Mathematics@50@100#Physics@5@100',ExamAttempt=0 WHERE GLARegNo='" + Session["Student_RNO"].ToString() + "'", "Lms");
            //        ExecuteMe.DeleteInsertUpdate("UPDATE lms.lead_master_child SET ExamBooked='Yes',ExamClearedOn=now(),ExamStatus='Exempted',TotalScore=55,ScoreDetails='Mathematics@50@100#Physics@5@100',ExamAttempt=0 WHERE GLARegNo='" + Session["Student_RNO"].ToString() + "'", "Lms");
            //        ExecuteMe.DeleteInsertUpdate("insert into lms.general_log(Activity,Operation,Operation2,TaskFor,SubOn,SubBy,SubFrom,Remark) VALUES('Exempted','Exam Score','Total Score :55, Math Score : 50, Physics Score : 5',(SELECT Application_No FROM lms.lead_master WHERE GLARegNo='"+ Session["Student_RNO"].ToString() + "'),now(),'GLAMS#GLA University','" + Request.UserHostAddress + "','Admission Mode Online')", "Lms");
            //        ExecuteMe.Select("CALL lms.TransferPassCandaidate()","Lms");
            //    }
            //}

            return Content("");
        }

        [HttpPost]
        public ActionResult GetResidential()
        {
            if (Session["Student_RNO"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from signup_student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And Session='" + Session["AddSession"] + "'", "Lms");
            List<object> list = new List<object>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new
                {
                    Address1 = dt.Rows[0]["Corr_HNO"].ToString(),
                    Address2 = dt.Rows[0]["Corr_Post"].ToString(),
                    Tehsil = dt.Rows[0]["Corr_Area"].ToString(),
                    Pin = dt.Rows[0]["Corr_Pin"].ToString(),
                    Telephone = dt.Rows[0]["Corr_Phno"].ToString(),
                    Country = dt.Rows[0]["Corr_Country"].ToString(),
                    Block = dt.Rows[0]["Corr_Block"].ToString(),
                    District = dt.Rows[0]["Corr_District"].ToString(),
                    State = dt.Rows[0]["Corr_State"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult SaveResidentialDetails(NewAddResidentialD data)
        {
            if (Session["Student_RNO"] == null)
            {
                return null;
            }
            data.Address2 = data.Address2 == null ? "" : data.Address2;
            data.Tehsil = data.Tehsil == null ? "" : data.Tehsil;
            data.Tehsil = data.Tehsil == null ? "" : data.Tehsil;
            data.Block = data.Block == null ? "" : data.Block;
            ExecuteMe.DeleteInsertUpdate("update signup_student_master_temp set Corr_Phno='" + data.Telephone + "',Corr_HNO='" + data.Address1.ToUpper() + "',Corr_Area='" + data.Tehsil.Trim().ToUpper() + "',Corr_Block='" + data.Block.Trim().ToUpper() + "',Corr_Post='" + data.Address2.Trim().ToUpper() + "',Corr_Pin='" + data.Pin + "',Resident_Last=now(),Resident_Status='Pending' where Mode_GLAU_Rgno = '" + Session["Student_RNO"].ToString() + "'", "Lms");
            return Content("");
        }

        public ActionResult NewAddPayment()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable cmd = ExecuteMe.Select("Select Academic_Last,Resident_Last,Educational_Last from signup_student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And Session='" + Session["AddSession"] + "'", "Lms");
                if (cmd.Rows.Count > 0)
                {
                    ViewBag.Open = "Yes";
                }
                else
                {
                    ViewBag.Open = "No";
                }
                return View();
            }
        }

        protected void BookExamPanelStatus(out string sub, out string aptch, out string ExamDetails, out string NoPaymentAllowed, out string LabelInstructution, out string feeAmt, out string PaymentEnable)
        {
            Session["ExamDetails"] = "";
            sub = ""; aptch = ""; ExamDetails = ""; NoPaymentAllowed = ""; LabelInstructution = ""; feeAmt = "0"; PaymentEnable = "No";
            DataTable Elg = ExecuteMe.Select("Select EntranceSubjectMap,AptechSubjectMap from signup_student_eligibility where GLARegNo='" + Session["Student_RNO"] + "'", "Lms");
            if (Elg.Rows.Count > 0)
            {
                sub = Elg.Rows[0][0].ToString();
                aptch = Elg.Rows[0][1].ToString();
            }
            string[] sp = Session["Details"].ToString().Split('#');
            DataTable dtgetCode = ExecuteMe.Select("Select B.`Code`,A.Semester from signup_student_master_temp A,course B where A.Course=B.Course_Name AND A.Branch=B.Branch AND A.Admission_Type=B.Admission_Type AND A.Semester=B.Semester AND A.Nature_Prog=B.Type AND Mode_GLAU_Rgno='" + Session["Student_RNO"]+"' limit 1", "Lms");
            DataTable dt = ExecuteMe.Select("Select DATE_FORMAT(ExamFrom,'%m/%d/%Y') 'F',DATE_FORMAT(ExamTill,'%m/%d/%Y') 'T',SlotFrom,SlotTill,ExamDuration,TotalQuestions,EntranceSubjectMap,MaxCourseAttempt,FeeAmount,IF(ExamTill is NULL,'Y',IF(DATE(ExamTill)>=DATE(now()),'Y','N')) 'Allowed',NegativeMark,AptechSubjectMap  from lms.course A, (Select Admission_Type from signup_student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' limit 1) B where A.Admission_Type=B.Admission_Type And `Code`=" + dtgetCode.Rows[0]["Code"] + " And Semester='" + dtgetCode.Rows[0]["Semester"] + "';", "Lms");

            if (dt.Rows.Count > 0)
            {
                string ss = "";
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    if (dt.Columns[c].ColumnName == "EntranceSubjectMap")
                    {
                        if (dt.Rows[0][c].ToString() == "")
                        {
                            ss = ss + sub + "#";
                        }
                        else
                        {
                            ss = ss + dt.Rows[0][c].ToString() + "#";
                        }
                    }
                    else
                    {
                        if (dt.Columns[c].ColumnName == "AptechSubjectMap")
                        {
                            if (dt.Rows[0][c].ToString() == "")
                            {
                                ss = ss + aptch + "#";
                            }
                            else
                            {
                                ss = ss + dt.Rows[0][c].ToString() + "#";
                            }
                        }
                        else
                        {
                            ss = ss + dt.Rows[0][c].ToString() + "#";
                        }
                    }
                }

                ExamDetails = ss.Substring(0, ss.Length - 1);
                Session["ExamDetails"] = ExamDetails;
            }
            if (ExamDetails == "")
            {
                NoPaymentAllowed = "* Entrance Exam Fee Amount Would Be Uploaded Soon For Fee Payment.";
                //Panel4.Visible = true;
            }
            else
            {
                string[] splt = ExamDetails.Split('#');
                int amt = 0;
                int.TryParse(splt[8], out amt);
                if (amt <= 0)
                {
                    NoPaymentAllowed = "* Entrance Exam Fee Amount Would Be Uploaded Soon For Fee Payment.";
                    // Panel4.Visible = true;
                }
                else
                {
                    int pv = PreviousExamCounts();
                    int allow = 1;
                    //int.TryParse(splt[7], out allow);
                    if (allow == 0 || allow > pv)
                    {
                        // PaymentType.Enabled = true;
                        PaymentEnable = "Yes";
                        feeAmt = amt.ToString();
                    }
                    else
                    {
                        NoPaymentAllowed = "* You Can Have Atmost " + allow + " Attempts For Payments & Exam For The Same Registration No.";
                        //Panel4.Visible = true;
                    }
                }
            }


            LabelInstructution = "* You Can Pay The Exam Fee, Exam Slot Booking Panel Would Be Open Soon..";
            //Panel4.Visible = true;

            //load_fee_transaction();

            //if (PaymentType.Enabled == false)
            //{
            //    applinkrow.Style.Add("display", "none");
            //    applinkrow2.Style.Add("display", "none");
            //    applycode.Style.Add("display", "none");
            //    txt_coupon.Attributes.Add("readonly", "readonly");
            //}

            //From#Till#SlotF#SlotT#Duration#Question#SubjectMap#Attemp#Fee
        }
        protected int PreviousExamCounts()
        {
            DataTable dt = ExecuteMe.Select("Select * from signup_payment_transactions where Student_ID='" + Session["Student_RNO"] + "' And `Status`='Success'", "Lms");
            return dt.Rows.Count;
        }
        [HttpPost]
        public ActionResult PaymodeChange(DropdownTextValue dd)
        {
            string str = "";
            List<string> list = new List<string>();
            if (dd.Text != "Payment Type")
            {
                if (dd.Text == "Offline")
                {
                    if (Preoffline())
                    {
                        str = "Sorry! You Have Already Generate Offline Payment Request.. Please Submit Your Fee At Any Admission Office / Center ...";
                    }
                    else
                    {
                        list.Add("Payment Type");
                        list.Add("Cash");
                    }
                }
                if (dd.Text == "Online")
                {
                    list.Add("Payment Type");
                    list.Add("Net Banking");
                    list.Add("Debit Card");
                    list.Add("Credit Card");
                }
            }
            return Json(new { msg = str, tlist = list }, JsonRequestBehavior.DenyGet);
        }
        protected bool Preoffline()
        {
            DataTable dt = ExecuteMe.Select("Select * from lms.signup_payment_transactions where Student_ID='" + Session["Student_RNO"] + "' And OfflineOnline='Offline'", "Lms");
            if (dt.Rows.Count > 0)
                return true;
            return false;
        }
        [HttpPost]
        public ActionResult GetBasicPayment()
        {
            if (Session["Student_RNO"] == null || Session["Student_RNO"].ToString().Length <= 0)
            {
                return Redirect("/Main/Index");
            }

            DataTable cmd = ExecuteMe.Select("Select Academic_Last,Resident_Last,Educational_Last from signup_student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And Session='" + Session["AddSession"] + "'", "Lms");
            if (cmd.Rows.Count > 0)
            {
                ViewBag.Open = "Yes";
            }
            else
            {
                ViewBag.Open = "No";
            }

            string step = "1";/*TempData.Peek("step").ToString();*/
            string query = "select *  from signup_student_master_temp where Mode_GLAU_Rgno = '" + Session["Student_RNO"].ToString() + "'";
            DataTable dt = ExecuteMe.Select(query, "Lms");
            string[] splt3 = Session["Details"].ToString().Split('#');

            // DataTable D = ExecuteMe.Select("Select AppLink,FeeDiscount from course where `Code`='" + splt3[3] + "' And Semester='" + splt3[2] + "' And Admission_Type='" + dt.Rows[0]["Admission_Type"].ToString() + "'", "Lms");
          
            DataTable D = ExecuteMe.Select("select B.AppLink,B.FeeDiscount  from signup_request A,course B,signup_student_master_temp C where  A.UserGLARegNo=C.Mode_GLAU_Rgno and C.Col1=B.`Code` and C.Semester=B.Semester  and A.UserGLARegNo='" + Session["Student_RNO"] + "'", "Lms");

            List<GetBasicPaymentM> list = new List<GetBasicPaymentM>();
            GetBasicPaymentM obj = new GetBasicPaymentM();
            string discountAmt = "0";
            if (D.Rows.Count > 0 && D.Rows[0][1].ToString() != "0" && Session["FromApp"] != null && Session["FromApp"].ToString() == "Yes")
            {
                obj.DisAmt = Convert.ToInt32(D.Rows[0][1].ToString());
                obj.DisAmtFlag = "Yes";
                obj.AppLink = D.Rows[0][0].ToString();
                discountAmt = D.Rows[0][1].ToString();
                TempData["DiscountAllow"] = "Yes";
            }
            else
            {
                obj.DisAmtFlag = "No";
                TempData["DiscountAllow"] = "No";
            }

            string sub = "", aptch = "", ExamDetails = "", NoPaymentAllowed = "", LabelInstructution = "", feeAmt = "0", PaymentEnable = "No";
            BookExamPanelStatus(out sub, out aptch, out ExamDetails, out NoPaymentAllowed, out LabelInstructution, out feeAmt, out PaymentEnable);
            obj.PaymentEnable = PaymentEnable;
            obj.Sub = sub;
            obj.Aptech = aptch;

            obj.ExamFee = Convert.ToInt32(feeAmt);
            TempData["ExamFee"] = Convert.ToInt32(feeAmt);

            //obj.ExamFee = Convert.ToInt32(feeAmt) - Convert.ToInt32(discountAmt);
            //TempData["ExamFee"] = Convert.ToInt32(feeAmt) - Convert.ToInt32(discountAmt);

            TempData.Keep();
            TempData["Discount"] = discountAmt;
            TempData.Keep();
            obj.NoPaymentAllowed = NoPaymentAllowed;
            obj.LabelInstructution = LabelInstructution;
            //Load District and Exam Time 
            DataTable dr3 = ExecuteMe.Select("Select DISTINCT District 'Text',CONCAT(State,'#',District,'#',CityOffice,'#',ExamCenterCode) 'Value' from lms.signup_admission_test_center where OfficeStatus='Active' And ExamCenterStatus='Active' ORDER BY FIELD(District,'Online Interview','Online Exam') desc,District", "Lms");
            List<DropdownTextValue> ddDist = new List<DropdownTextValue>();
            for (int i = 0; i < dr3.Rows.Count; i++)
            {
                ddDist.Add(new DropdownTextValue
                {
                    Text = dr3.Rows[i]["Text"].ToString(),
                    Value = dr3.Rows[i]["Value"].ToString(),
                });
            }

            List<DropdownTextValue> ExamTime = new List<DropdownTextValue>();

            //'F'-0,'T'-1,SlotFrom-2,SlotTill-3,ExamDuration-4,TotalQuestions-5,EntranceSubjectMap-6,MaxCourseAttempt-7,FeeAmount-8,Allowed-9,NegativeMark-10

            string[] splt = ExamDetails.Split('#');
            if (ExamDetails != "")
            {
                string ExamDuration = splt[4] + " Minutes ( Tot. Ques. " + splt[5] + " )";

                string ExamNegative = "<font color='green'>No</font>";
                if (splt[10].Length > 0)
                {
                    if (Convert.ToDouble(splt[10]) > 0)
                    {
                        if (Convert.ToDouble(splt[10]) == .25)
                        {
                            ExamNegative = "<font color='red'>Yes (1/4)</font>";
                        }
                        if (Convert.ToDouble(splt[10]) == .50)
                        {
                            ExamNegative = "<font color='red'>Yes (2/4)</font>";
                        }
                        if (Convert.ToDouble(splt[10]) == .75)
                        {
                            ExamNegative = "<font color='red'>Yes (3/4)</font>";
                        }
                        if (Convert.ToDouble(splt[10]) == 1)
                        {
                            ExamNegative = "<font color='red'>Yes (1/1)</font>";
                        }
                    }
                }
                if (splt[2].Trim().Length > 0 && splt[3].Trim().Length > 0)
                {
                    string[] s1 = splt[2].Split(':');
                    TimeSpan T1 = new TimeSpan(Convert.ToInt32(s1[0]), Convert.ToInt32(s1[1]), Convert.ToInt32(s1[0]));
                    s1 = splt[3].Split(':');
                    TimeSpan T2 = new TimeSpan(Convert.ToInt32(s1[0]), Convert.ToInt32(s1[1]), Convert.ToInt32(s1[0]));
                    TimeSpan T3 = new TimeSpan(0, 5, 0);
                    for (; T1.Add(T3) <= T2; T1 = T1.Add(T3))
                    {
                        DateTime time1 = new DateTime(2000, 1, 1, T1.Hours, T1.Minutes, 0);
                        ExamTime.Add(new DropdownTextValue
                        {
                            Text = time1.ToString("hh:mm tt"),
                            Value = time1.ToString("HH:mm:ss"),
                        });
                    }
                }
                obj.ExamDuration = ExamDuration;
                obj.ExamNegetive = ExamNegative;
            }

            //End
            list.Add(obj);

            //Update APTech and fee trancation
            List<PaymentDetails> plist = new List<PaymentDetails>();
            TempData["ExamDetails"] = ExamDetails;
            plist = load_fee_transaction(ExamDetails);

            //end

            return Json(new { blist = list, ldist = ddDist, lpay = plist, ltime = ExamTime, step = step, EndExamDate = (ExamDetails!=""?ExamDetails.Split('#')[1]:"")}, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult GenerateCodeSMS(DropdownTextValue dd)
        {
            if (Session["Student_RNO"] == null || Session["Student_RNO"].ToString().Length <= 0)
            {
                return Content("Sorry! Session Logout. Please Login Again.");
            }
            string q = "";
            {
                DataTable D = ExecuteMe.Select("Select Corr_Mob_Student from signup_student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "'", "Lms");
                if (D.Rows.Count <= 0 || D.Rows[0][0].ToString().Length < 10)
                {
                    return Content("Sorry! We Do Not Have Your Valid Mobile No. To Send Coupon Code Link..");
                }
                {
                    string fr = Export.messagesenders(D.Rows[0][0].ToString(), "Welcome to GLA University. Download and Install the GLA University Mobile App. to get Discount Coupon Code from here https://play.google.com/store/apps/details?id=glau.com");
                    if (fr.Contains("Success"))
                    {
                        return Content("Congratulation! We have sent download link on your registered mobile number ********" + D.Rows[0][0].ToString().Substring(D.Rows[0][0].ToString().Length - 2, 2) + ". Download and Install the Android App. to get your discount coupon code.");
                    }
                    else
                    {
                        if (fr.Contains("Sorry") == false)
                        {
                            return Content("Sorry! Error During OTP Send...Please Check Firewall/Internet Connection");
                        }
                        else
                        {
                            return Content(fr);
                        }
                    }
                }
            }
        }

        protected void update_APTech_Status(string ExamDetails)
        {
            string[] spt = ExamDetails.Split('#');
            if (spt.Length >= 11 && spt[11].Length > 0)
            {
                DataTable BaseTab = ExecuteMe.Select("Select ReferenceNo from lms.signup_payment_transactions where Student_ID='" + Session["Student_RNO"].ToString() + "' And `Status`='Success' And ExamStatus='Not Book' And `Session`='"+Session[Application.LMS.ToString()]+"'", "Lms");
                if (BaseTab.Rows.Count > 0)
                {
                    string baseurl = "http://attest.co.in/glaws/booking.asmx/HallTicketData";
                    DataTable baseurltab = Session["Base"] as DataTable;
                    DataRow[] DR = baseurltab.Select("Tag = 'Attest HallTicket'");
                    if (DR.Length > 0)
                    {
                        baseurl = DR[0][1].ToString();
                        string mykey = DR[0][2].ToString();
                        if (baseurl.Length > 0 && mykey.Length > 0)
                        {

                            string ss = Export.CallWebService(baseurl, "RegId=" + Session["Student_RNO"].ToString() + "&SubjectId=" + spt[11] + "&AccessKey=" + mykey);
                            ss = ss.Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", "").Replace("<string xmlns=\"http://attest.co.in/glaws/\">", "").Replace("</string>", "").Trim();
                            if (ss.Length > 0)
                            {
                                string[] splt = ss.Split('|');
                                //GLA2018-01020006|GLA ET BTECH|3/28/2018 12:00:00 AM|09:00 AM|GLA2018-01020006|TC_AGR_NN|AGRA
                                if (splt.Length == 8)
                                {
                                    
                                    DataTable BaseTab1 = ExecuteMe.Select("Select DISTINCT Category,District,State from signup_admission_test_center  where ExamCenterCode like '%" + splt[5].Trim() + "%' And OfficeStatus='Active'", "Lms");
                                    if (BaseTab1.Rows.Count > 0)
                                    {
                                        try
                                        {
                                            DateTime BD = Convert.ToDateTime(splt[2]);
                                            DateTime BT = Convert.ToDateTime(splt[3]);

                                            DateTime BB = Convert.ToDateTime(splt[7]);
                                            ExecuteMe.DeleteInsertUpdate("update lms.signup_payment_transactions set ExamStatus='Booked',BookedOn='" + BB.Year + "-" + BB.Month.ToString().PadLeft(2, '0') + "-" + BB.Day.ToString().PadLeft(2, '0') + " " + BB.Hour.ToString().PadLeft(2, '0') + ":" + BB.Minute.ToString().PadLeft(2, '0') + ":" + BB.Second.ToString().PadLeft(2, '0') + "',BookedFrom='" + Request.UserHostAddress + "',BookedExamDate='" + BD.Year + "-" + BD.Month.ToString().PadLeft(2, '0') + "-" + BD.Day.ToString().PadLeft(2, '0') + "',BookedExamStartTime='" + BT.Hour.ToString().PadLeft(2, '0') + ":" + BT.Minute.ToString().PadLeft(2, '0') + ":" + BT.Second.ToString().PadLeft(2, '0') + "',BookedExamDistrictType='" + BaseTab1.Rows[0][0].ToString() + "',BookedExamDistrict='" + BaseTab1.Rows[0][1].ToString() + "',ExamDuration='" + spt[4] + "',ExamTotalQuestion='" + spt[5] + "',ActualExamDate='" + BD.Year + "-" + BD.Month.ToString().PadLeft(2, '0') + "-" + BD.Day.ToString().PadLeft(2, '0') + "',ActualExamTime='" + BT.Hour.ToString().PadLeft(2, '0') + ":" + BT.Minute.ToString().PadLeft(2, '0') + ":" + BT.Second.ToString().PadLeft(2, '0') + "',ActualExamDistrictType='" + BaseTab1.Rows[0][0].ToString() + "',ActualExamDistrict='" + BaseTab1.Rows[0][1].ToString() + "',ExamSubjects='" + spt[11] + "',BookedExamCenterCode='" + splt[5].Trim() + "',ActualExamCenterCode='" + splt[5].Trim() + "' where ReferenceNo='" + BaseTab.Rows[0][0].ToString() + "'", "Lms");

                                        }
                                        catch
                                        {
                                            ExecuteMe.DeleteInsertUpdate("insert into signupmylogs (Message,`On`) values ('ERROR$" + Session["Student_RNO"].ToString() + "$" + BaseTab.Rows[0][0].ToString() + "$APTECHEXAMCENTERUPDATIONERROR$" + splt[5] + "$',now())", "Lms");
                                        }
                                    }
                                    else
                                    {
                                        ExecuteMe.DeleteInsertUpdate("insert into signupmylogs (Message,`On`) values ('ERROR$" + Session["Student_RNO"].ToString() + "$" + BaseTab.Rows[0][0].ToString() + "$APTECHEXAMCENTERNOTFOUND$" + splt[5] + "$',now())", "Lms");
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        protected List<PaymentDetails> load_fee_transaction(string ExamDetails)
        {
            //update_APTech_Status(ExamDetails);
            List<PaymentDetails> list = new List<PaymentDetails>();
            DataTable dt = ExecuteMe.Select("Select '' as 'SNO',DATE_FORMAT(Col3,'%d.%m.%Y') 'INI',Course,PaymentMode as 'FEEMODE',BankName as 'BANK',Amount 'TOTAL',IFNULL(CAST(DATE_FORMAT(IF(MaturedOn is not null,MaturedOn,ProcessedOn),'%d.%m.%Y') as CHAR),'---') 'ON',`Status`,IF(`Status`='Success','success',IF(`Status`='In-Process','warning',IF(`Status`='In-Process','warning',IF(`Status`='Pending','info','danger'))))  as 'Class',Col2,ReferenceNo,ExamStatus,IF(`ExamStatus`='Not Book','info',IF(`ExamStatus`='Booked','warning','success')) as 'Class2',CCode,ActualExamDistrict 'District',CONCAT(CAST(DATE_FORMAT(ActualExamDate,'%d.%b.%Y') as CHAR),' ',CAST(DATE_FORMAT(ActualExamTime,'%h:%i %p') as CHAR)) 'ExamOn',ExamQuizNo,ExamPaperSetNo,BookedExamDistrictType,ExamSubjects,DATE_FORMAT(ActualExamDate,'%d.%m.%Y') 'ED',TIME_FORMAT(ActualExamTime,'%h:%i %p') 'EO',DATE_FORMAT(BookedOn,'%d.%m.%Y %h:%i %p') 'BO',ActualExamDistrictType as 'AEDT'  from lms.signup_payment_transactions where Student_ID ='" + Session["Student_RNO"] + "' And IF(OfflineOnline='Offline',`Status` in ('Pending','In-Process','Success','Aborted'),`Status` in ('In-Process','Success','Aborted')) ORDER BY BookedOn DESC,DoneOn ,ChallanFor", "Lms");
            string course_code = Session["Details"].ToString().Split('#')[3];
            for (int k = 0; k < dt.Rows.Count; k++)
            {
                PaymentDetails pd = new PaymentDetails();
                pd.Amt = dt.Rows[k]["TOTAL"].ToString();
                pd.ExamAt = dt.Rows[k]["ExamOn"].ToString();
                pd.ExamCity = dt.Rows[k]["District"].ToString();
                pd.PayOn = dt.Rows[k]["ON"].ToString();
                pd.Bank = dt.Rows[k]["BANK"].ToString();
                pd.Mode = dt.Rows[k]["FEEMODE"].ToString();
                pd.Bank = dt.Rows[k]["BANK"].ToString();
                pd.PayStatus = dt.Rows[k]["Status"].ToString();
                pd.PayClass = dt.Rows[k]["Class"].ToString();
                pd.PayTooltip = "";
                pd.RefNo = dt.Rows[k]["ReferenceNo"].ToString();
                pd.Enc = Export.Encrypt(dt.Rows[k]["ReferenceNo"].ToString());
                if (dt.Rows[k]["Class"].ToString() == "danger")
                    pd.PayTooltip = dt.Rows[k]["Col2"].ToString();


                pd.ExamStatus = dt.Rows[k]["ExamStatus"].ToString();
                pd.ExamClass = dt.Rows[k]["Class2"].ToString();
                pd.BookExam = "No";
                pd.ExamAlertText = "";
                if (pd.ExamStatus == "Not Book" && (pd.PayStatus == "Success" || pd.PayStatus == "In-Process"))
                {
                    if (dt.Rows[k]["CCode"].ToString() == course_code)
                    {
                        if (ExamDetails != "")
                        {
                            //F,T,ExamDuration,TotalQuestions,EntranceSubjectMap
                            //'F'-0,'T'-1,SlotFrom-2,SlotTill-3,ExamDuration-4,TotalQuestions-5,EntranceSubjectMap-6,MaxCourseAttempt-7,FeeAmount-8,Allowed-9,NegativeMark-10
                            string[] splt = ExamDetails.Split('#');
                            if (splt[0].Trim() == "")
                            {
                                pd.ExamAlertText = "<a class='btn btn-primary btn-sm' style='cursor:pointer;' onclick=\"alert('Exam Booking For This Course Would Be Starting Soon'); return false;\" >Book Now</a>";
                            }
                            else
                            {
                                if (splt[9].Trim() == "N")
                                {
                                    pd.ExamAlertText = "<a class='btn btn-primary btn-sm' style='cursor:pointer;' onclick=\"alert('Exam Booking For This Course Would Be Starting Soon'); return false;\" >Book Now</a>";
                                    //pd.ExamAlertText = "<a class='btn btn-primary btn-sm' style='cursor:pointer;' onclick=\"alert('Exam Booking For This Course Has Been Closed'); return false;\" >Book Now</a>";
                                }
                                else
                                {
                                    if (splt[4].Trim() == "" || splt[2].Trim() == "" || splt[3].Trim() == "" || splt[5].Trim() == "" || splt[6].Trim() == "" || splt[4].Trim() == "0" || splt[5].Trim() == "0")
                                    {
                                        pd.ExamAlertText = "<a class='btn btn-primary btn-sm' style='cursor:pointer;' onclick=\"alert('Exam Booking For This Course Is Under Processing... Wait For Some Time...'); return false;\" >Book Now</a>";
                                    }
                                    else
                                    {
                                        pd.BookExam = "Yes";
                                        pd.ExamAlertText = Export.Encrypt(dt.Rows[k]["ReferenceNo"].ToString());
                                        //Label3.Text = "<u style='cursor:pointer;' onclick=\"MyLoadModalDiv('" + Export.Encrypt(dt.Rows[k]["ReferenceNo"].ToString()) + "');\" >Book Now</u>";
                                    }
                                }
                            }
                            pd.ExamClass = "primary";
                        }
                        else
                        {
                            pd.ExamAlertText = "<a class='btn btn-primary btn-sm' style='cursor:pointer;' onclick=\"alert('Exam Booking For This Course Would Be Starting Soon'); return false;\" >Book Now</a>";
                            pd.ExamClass = "primary";
                        }
                    }
                }
                else
                {
                    if (dt.Rows[k]["CCode"].ToString() == course_code && dt.Rows[k]["ExamSubjects"].ToString().Length > 0)
                    {
                        if (dt.Rows[k]["BookedExamDistrictType"].ToString() == "Admission Office" || dt.Rows[k]["BookedExamDistrictType"].ToString() == "External Center")
                        {
                            if (pd.ExamStatus == "Finished")
                            {
                                string baseurl = "https://glauniversity.in:8092/student/EntranceQuizStatus.aspx";
                                DataTable baseurltab = Session["Base"] as DataTable;
                                DataRow[] DR = baseurltab.Select("Tag = 'Entrance Exam Status'");
                                if (DR.Length > 0)
                                {
                                    baseurl = DR[0][1].ToString();
                                }

                                string ss = Export.EncryptWithoutHour(Session["Student_RNO"].ToString() + "#" + dt.Rows[k]["ExamPaperSetNo"].ToString() + "#" + dt.Rows[k]["ExamQuizNo"].ToString() + "#" + dt.Rows[k]["ReferenceNo"].ToString());//ExamQuizNo,ExamPaperSetNo,ReferenceNo
                                pd.ExamAlertText = "<a class='btn btn-success btn-sm' style='cursor:pointer;' title='Click Here To View Your Entrance Exam Status'  onclick=\"openMyPayPopUp('" + baseurl + "?Key=" + ss + "','',0,0); return false;\" >Finished</a>";
                                pd.ExamClass = "success";
                            }
                            if (pd.ExamStatus == "Booked")
                            {
                                string baseurl = "https://glauniversity.in:8092/student/EntranceInstruction.aspx";
                                DataTable baseurltab = Session["Base"] as DataTable;
                                DataRow[] DR = baseurltab.Select("Tag = 'Entrance Exam Instruction'");
                                if (DR.Length > 0)
                                {
                                    baseurl = DR[0][1].ToString();
                                }

                                string ss = Export.EncryptWithoutHour(Session["Student_RNO"].ToString() + "#" + Session["Student_ID"].ToString() + "#" + dt.Rows[k]["ReferenceNo"].ToString());//ExamQuizNo,ExamPaperSetNo,ReferenceNo
                                pd.ExamAlertText = "<a class='btn btn-warning btn-sm' style='cursor:pointer;' title='Click Here To Attempt Your Entrance Exam' onclick=\"openMyPayPopUp('" + baseurl + "?Key=" + ss + "','',0,0); return false;\" >Start Exam</a>";
                                pd.ExamClass = "warning";
                            }
                        }
                        else
                        {
                            if (dt.Rows[k]["BookedExamDistrictType"].ToString() == "APTech")
                            {
                                string[] spt = ExamDetails.Split('#');
                                if (spt[11].Length > 0)
                                {
                                    DataTable baseurltab = Session["Base"] as DataTable;
                                    DataRow[] DR = baseurltab.Select("Tag = 'Attest Redirect'");
                                    if (DR.Length > 0)
                                    {
                                        if (pd.ExamStatus == "Finished")
                                        {
                                            string ss = Export.Encrypt(Session["Student_RNO"].ToString() + "#" + dt.Rows[k]["ExamPaperSetNo"].ToString() + "#" + dt.Rows[k]["ExamQuizNo"].ToString() + "#" + dt.Rows[k]["ReferenceNo"].ToString());//ExamQuizNo,ExamPaperSetNo,ReferenceNo
                                            pd.ExamAlertText = "<a class='btn btn-success btn-sm' style='cursor:pointer;' title='Click Here To Open Exam Status'  onclick=\"openMyPayPopUp('" + DR[0][1] + "?cid=" + Session["Student_RNO"].ToString() + "','APTech',0,0);\" >Finished</a>";
                                            pd.ExamStatus = "label label-success";
                                        }
                                        if (pd.ExamStatus == "Booked")
                                        {
                                            string ss = Export.Encrypt(Session["Student_RNO"].ToString() + "#" + Session["Student_ID"].ToString() + "#" + dt.Rows[k]["ReferenceNo"].ToString());//ExamQuizNo,ExamPaperSetNo,ReferenceNo
                                            pd.ExamAlertText = "<a class='btn btn-warning btn-sm' style='cursor:pointer;' title='Click Here To Open Exam Status' onclick=\"openMyPayPopUp('" + DR[0][1] + "?cid=" + Session["Student_RNO"].ToString() + "','APTech',0,0);\" >Booked</a>";
                                            pd.ExamClass = "warning";
                                        }
                                    }
                                    else
                                    {
                                        if (pd.ExamStatus == "Finished")
                                        {
                                            pd.ExamAlertText = "Finished";
                                            pd.ExamClass = "success";
                                        }
                                        if (pd.ExamStatus == "Booked")
                                        {
                                            pd.ExamAlertText = "Booked";
                                            pd.ExamClass = "warning";
                                        }
                                    }
                                }
                                else
                                {
                                    if (pd.ExamStatus == "Finished")
                                    {
                                        pd.ExamAlertText = "Finished";
                                        pd.ExamClass = "success";
                                    }
                                    if (pd.ExamStatus == "Booked")
                                    {
                                        pd.ExamAlertText = "Booked";
                                        pd.ExamClass = "warning";
                                    }
                                }
                            }
                            else
                            {
                                if (pd.ExamStatus == "Finished")
                                {
                                    pd.ExamAlertText = "Finished";
                                    pd.ExamClass = "success";
                                }
                                if (pd.ExamStatus == "Booked")
                                {
                                    pd.ExamAlertText = "Booked";
                                    pd.ExamClass = "warning";
                                }
                                //http://attest.co.in/glabookingsystem?cid=%3c%3cRegID
                            }
                        }
                    }
                }
                {
                    string baseurl = "https://glauniversity.in/Payment/EntrancePaymentReceipt.aspx";
                    DataTable baseurltab = Session["Base"] as DataTable;
                    DataRow[] DR = baseurltab.Select("Tag = 'Entrance Payment Receipt'");
                    if (DR.Length > 0)
                    {
                        baseurl = DR[0][1].ToString();
                    }

                    if (dt.Rows[k]["BookedExamDistrictType"].ToString() == "Admission Office" || dt.Rows[k]["BookedExamDistrictType"].ToString() == "" || dt.Rows[k]["BookedExamDistrictType"].ToString() == "External Center")
                    {
                        pd.Print = "<img src='../assets/images/Printer-Icon.png' onclick=\"return PrintPopUp('" + baseurl + "?RefID=" + Export.Encrypt(dt.Rows[k]["ReferenceNo"].ToString()) + "',0,0);\" style='width:20px; cursor:pointer;' alt='Print' />";
                    }
                }
                pd.ActualExamDistrictType = pd.FeedbackTill = pd.ExamTime = pd.ExamDate = pd.BookedOn = pd.MyCategory = pd.AttemptUrl = "";
                if (pd.ExamStatus != "Not Book")
                {
                    pd.ActualExamDistrictType = dt.Rows[k]["AEDT"].ToString();
                    pd.BookedOn = dt.Rows[k]["BO"].ToString();
                    pd.ExamDate = dt.Rows[k]["ED"].ToString();
                    pd.ExamTime = dt.Rows[k]["EO"].ToString();

                    DataTable F = ExecuteMe.Select("SELECT FeedbackDay,FeedbackDayText,FeedbackTill,MyCategory from interview_schedule where ReferenceNo=" + pd.RefNo + " And `Status`='Booked'", "LMS");
                    if (F.Rows.Count > 0)
                    {
                        pd.FeedbackTill = F.Rows[0]["FeedbackDayText"].ToString();
                        pd.MyCategory = F.Rows[0]["MyCategory"].ToString();

                        DataTable baseurltab = Session["Base"] as DataTable;
                        DataRow[] DR = baseurltab.Select("Tag = 'Entrance Exam Instruction'");
                        if (DR.Length > 0 && pd.ExamStatus != "Finished")
                        {
                            pd.AttemptUrl = DR[0][1] + "?Key=" + Export.EncryptWithoutHour(Session["Student_RNO"].ToString() + "#" + Session["Student_ID"].ToString() + "#" + pd.RefNo);
                        }
                    }
                }
                list.Add(pd);
            }
            return list;
        }

        [HttpPost]
        public ActionResult ExamDistrictChange(DropdownTextValue dd)
        {
            string[] ss1 = dd.Value.Split('#');
            DataTable dr3 = ExecuteMe.Select("Select DISTINCT Category 'Text',CONCAT(IFNULL(Address,''),'$',IFNULL(ContactNo,''),'$',IFNULL(OfficeTiming,'')) 'Value' from lms.signup_admission_test_center where OfficeStatus='Active' And ExamCenterStatus='Active' And District='" + dd.Text + "' And ExamCenterCode='" + ss1[3] + "' ORDER BY District", "Lms");
            DataRow DR = dr3.NewRow();
            DR[0] = "Exam Office";
            List<DropdownTextValue> list = new List<DropdownTextValue>();
            for (int i = 0; i < dr3.Rows.Count; i++)
            {
                list.Add(new DropdownTextValue
                {
                    Text = dr3.Rows[i]["Text"].ToString(),
                    Value = dr3.Rows[i]["Value"].ToString(),
                });
            }

            //if (ExamOffice.Items.Count > 1)
            //{
            //    System.Web.UI.WebControls.ListItem li = ExamOffice.Items.FindByText("Admission Office");
            //    if (li != null)
            //    {
            //        ExamOffice.SelectedIndex = ExamOffice.Items.IndexOf(li);
            //        Panel1.Visible = true;
            //    }
            //    else
            //    {
            //        ExamOffice.SelectedIndex = 1;
            //        Panel1.Visible = false;
            //    }
            //    string[] splt = ExamOffice.SelectedValue.Split('$');
            //    if (splt[0].Trim().Length > 0)
            //    {
            //        string ss = splt[0];
            //        if (splt[1].Length > 0)
            //        {
            //            ss = ss + "<br/>Contact No. : " + splt[1];
            //        }
            //        if (splt[2].Length > 0)
            //        {
            //            ss = ss + "<br/>Contact Hours : " + splt[2];
            //        }
            //        ExamAddress.Text = ss;
            //    }
            //    else
            //    {
            //        ExamAddress.Text = "<font color='red'>No Address Details Found</font>";
            //    }
            //}
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult ValidateDate(string dt)
        {
            if (Session["Student_ID"] == null)
            {
                return Content("Sorry! Please Open This Window Again.. You Session Is Not Active");
            }
            {
                string mydt = dt.Split('/')[2] + "-" + dt.Split('/')[0] + "-" + dt.Split('/')[1];
                DataTable D = ExecuteMe.Select("Select `Comment` from holiday_calender where Date='" + mydt + "'", "Lms");
                if (D.Rows.Count > 0)
                {
                    return Content(D.Rows[0][0].ToString());
                }
            }
            return Content("0");
        }
        [HttpPost]
        public ActionResult ValidateCouponCode(DropdownTextValue dd)
        {
            if (Session["Student_RNO"] == null || Session["Student_RNO"].ToString().Length <= 0)
            {
                return Content("Sorry! Session Logout. Please Login Again.");
            }
            {

                DataTable D = ExecuteMe.Select("Select CouponCode from signup_request where UserGLARegNo='" + Session["Student_RNO"] + "'", "Lms");
                if (D.Rows.Count > 0 && D.Rows[0][0].ToString().Length > 0)
                {
                    if (D.Rows[0][0].ToString().Trim().ToUpper() == dd.Text.Trim().ToUpper())
                    {
                        TempData["DiscountAllow"] = "Yes";
                        TempData.Keep();
                        return Content("Ok");
                    }
                    else
                    {
                        return Content("Sorry! Please Provide Valid Coupon Code Received Through App.");
                    }
                }
                else
                {
                    return Content("Sorry! Please Generate Coupon Code First Using Mentioned Link.");
                }
            }
        }

        [HttpPost]
        public ActionResult BookExam(Param P)
        {
            string type = "", value = "", success = "No";
            if (Session["ExamDetails"] == null || Session["Student_ID"] == null)
            {
                type = "MSG";
                value = "Session Out.Please Login Again";
            }
            Session["Redirect"] = "New Admission Processing Request#NewAdmission#SinglePage#"+ Session["Student_RNO"].ToString();

            MySqlConnection conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
            DataTable dtRef = ExecuteMe.Select("SELECT ReferenceNo FROM signup_student_master_temp WHERE Mode_GLAU_Rgno='" + Session["Student_RNO"] + "'", "Lms");
            DataTable DTB = ExecuteMe.Select("Select '' as 'SNO',Col1,DATE_FORMAT(Col3,'%d %b') 'INI',Course,if(LEFT(PaymentMode,4)='Net','Net B.',LEFT(PaymentMode,4)) as 'FEEMODE',BankName as 'BANK',Amount 'TOTAL',IFNULL(CAST(DATE_FORMAT(IF(MaturedOn is not null,MaturedOn,ProcessedOn),'%d %b') as CHAR),'---') 'ON',`Status`,IF(`Status`='Success','success',IF(`Status`='In-Process','warning',IF(`Status`='In-Process','warning',IF(`Status`='Pending','info','danger'))))  as 'Class',Col2,ReferenceNo,ExamStatus,IF(`ExamStatus`='Not Book','info',IF(`ExamStatus`='Booked','warning','success')) as 'Class2',CCode  from signup_payment_transactions where ReferenceNo='" + P.P6 + "'", "Lms");
            string ExamOtherdetails = DTB.Rows[0]["CCode"].ToString() + "#" + DTB.Rows[0]["Col1"].ToString();
            if (P.P3 == "Admission Office")
            {
                DateTime ex = Convert.ToDateTime(P.P4);
                //'F'-0,'T'-1,SlotFrom-2,SlotTill-3,ExamDuration-4,TotalQuestions-5,EntranceSubjectMap-6,MaxCourseAttempt-7,FeeAmount-8,Allowed-9,NegativeMark-10
                string[] splt = Session["ExamDetails"].ToString().Split('#');
                string exon = ex.Year + "-" + ex.Month.ToString().PadLeft(2, '0') + "-" + ex.Day.ToString().PadLeft(2, '0');

                //string[] ss1 = ExamDistrict.SelectedItem.Value.Split('#');
                string[] ss1 = P.P1.Split('#');
                {
                    MySqlCommand cmd = new MySqlCommand("update lms.signup_payment_transactions set ExamStatus='Booked',BookedOn=now(),BookedFrom='" + Request.UserHostAddress + "',BookedExamDate='" + exon + "',BookedExamStartTime='" + P.P5 + "',BookedExamDistrictType='" + P.P3 + "',BookedExamDistrict='" + P.P2 + "',ExamDuration='" + splt[4] + "',ExamTotalQuestion='" + splt[5] + "',ActualExamDate='" + exon + "',ActualExamTime='" + P.P5 + "',ActualExamDistrictType='" + P.P5 + "',ActualExamDistrict='" + P.P2 + "',ExamSubjects='" + splt[6] + "',BookedExamCenterCode='" + ss1[3] + "',ActualExamCenterCode='" + ss1[3] + "' where ReferenceNo='" + P.P6 + "'", conLinq);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                }

                string[] cdetails = ExamOtherdetails.Split('#');

                MySqlCommand mc = new MySqlCommand("onlineexam.SignUpAssignQuizToStudent", conLinq);
                mc.CommandTimeout = 120000;
                mc.CommandType = CommandType.StoredProcedure;
                mc.Parameters.AddWithValue("StudentRefNo", Session["Student_ID"].ToString());
                mc.Parameters.AddWithValue("UniNo", Session["Student_RNO"].ToString());
                mc.Parameters.AddWithValue("CCode", cdetails[0]);
                mc.Parameters.AddWithValue("MySem", cdetails[1]);
                mc.Parameters.AddWithValue("MyExamDate", exon);
                mc.Parameters.AddWithValue("MyExamTime", P.P5);
                mc.Parameters.AddWithValue("AmtReqNo", dtRef.Rows[0][0]);
                mc.Parameters.AddWithValue("PId", splt[6]);
                mc.Parameters.AddWithValue("NNo", splt[10]);

                MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                DataSet dtuu1 = new DataSet();
                dauu1.Fill(dtuu1);


                type = "MSG";
                value = "Your Examination Date & Slot Booked Successfully...";
                success = "Yes";
            }
            else
            {
                if (P.P3 == "External Center" || P.P3 == "Entrance Interview")
                {
                    if (P.P3 == "External Center")
                    {
                        string[] spt = Session["ExamDetails"].ToString().Split('#');
                        string[] ss1 = P.P1.Split('#');
                        if (spt[6].Length > 0)
                        {
                            string baseurl = "https://glauniversity.in/Report/ExamBooking.aspx";
                            DataTable baseurltab = Session["Base"] as DataTable;
                            DataRow[] DR = baseurltab.Select("Tag = 'External Center Booking'");
                            if (DR.Length > 0)
                            {
                                type = "URL";
                                value = DR[0][1] + "?RId=" + Export.Encrypt(dtRef.Rows[0][0].ToString()) + "&OId=" + Export.Encrypt(ss1[3]) + "&CId=" + Export.Encrypt(Session["Details"].ToString().Split('#')[3]);
                                //Content(typeof(Page), "MessagePopUp", "openMyPayPopUp('" + DR[0][1] + "?RId=" + Export.Encrypt(ExamRefNo.Text) + "&OId=" + Export.Encrypt(ss1[3]) + "&CId=" + Export.Encrypt(course_code.Text) + "','External',0,0); ", true);
                            }
                            else
                            {
                                type = "MSG";
                                value = "Sorry! Can Not Process Your Request... Processing Details Not Found...";
                            }
                        }
                        else
                        {
                            type = "MSG";
                            value = "Sorry! External Center Would Be Activated Soon *...";
                        }
                    }
                    if (P.P3 == "Entrance Interview")
                    {
                        string[] spt = Session["ExamDetails"].ToString().Split('#');
                        string[] ss1 = P.P1.Split('#');
                        if (spt[6].Length > 0)
                        {
                            string baseurl = "https://glauniversity.in/Report/ExamBooking.aspx";
                            DataTable baseurltab = Session["Base"] as DataTable;
                            DataRow[] DR = baseurltab.Select("Tag = 'Entrance Interview Booking'");
                            if (DR.Length > 0)
                            {
                                type = "URL";
                                value = DR[0][1] + "?RId=" + Export.Encrypt(dtRef.Rows[0][0].ToString()) + "&OId=" + Export.Encrypt(ss1[3]) + "&CId=" + Export.Encrypt(Session["Details"].ToString().Split('#')[3]);
                                //Content(typeof(Page), "MessagePopUp", "openMyPayPopUp('" + DR[0][1] + "?RId=" + Export.Encrypt(ExamRefNo.Text) + "&OId=" + Export.Encrypt(ss1[3]) + "&CId=" + Export.Encrypt(course_code.Text) + "','Entrance Interview',0,0); ", true);
                            }
                            else
                            {
                                type = "MSG";
                                value = "Sorry! Can Not Process Your Request... Processing Details Not Found...";
                            }
                        }
                        else
                        {
                            type = "MSG";
                            value = "Sorry! Entrance Interview Would Be Activated Soon *...";
                        }
                    }
                }
                else
                {
                    if (P.P3 == "APTech")
                    {
                        string[] spt = Session["ExamDetails"].ToString().Split('#');
                        if (spt[11].Length > 0)
                        {
                            string baseurl = "http://attest.co.in/glaws/booking.asmx/BookingData";
                            DataTable baseurltab = Session["Base"] as DataTable;
                            DataRow[] DR = baseurltab.Select("Tag = 'Attest Booking'");
                            if (DR.Length > 0)
                            {
                                baseurl = DR[0][1].ToString();
                                string mykey = DR[0][2].ToString();
                                if (baseurl.Length > 0 && mykey.Length > 0)
                                {
                                    string ss = Export.CallWebService(baseurl, "RegId=" + Session["Student_RNO"].ToString() + "&CanName=" + Session["Student_Name"] + "&SubjectId=" + spt[11] + "&AccessKey=" + mykey);
                                    ss = ss.Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", "").Replace("<string xmlns=\"http://attest.co.in/glaws/\">", "").Replace("</string>", "").Trim();
                                    string ExamAddress = ss;
                                    if (ss == "0")
                                    {
                                        DR = baseurltab.Select("Tag = 'Attest Redirect'");
                                        if (DR.Length > 0)
                                        {
                                            type = "URL";
                                            value = DR[0][1] + "?cid=" + Session["Student_RNO"].ToString();
                                            //Content(typeof(Page), "MessagePopUp", "openMyPayPopUp('" + DR[0][1] + "?cid=" + HttpContext.Current.Session["Student_RNO"].ToString() + "','APTech',0,0); ", true);
                                        }
                                        else
                                        {
                                            type = "MSG";
                                            value = "Sorry! Can Not Process Your Request... APTech Service Not Connetcted (Type-1)... Please Try Again Later...";
                                        }
                                    }
                                    else
                                    {
                                        if (ss == "3")
                                        {
                                            DR = baseurltab.Select("Tag = 'Attest Redirect'");
                                            if (DR.Length > 0)
                                            {
                                                type = "URL";
                                                value = DR[0][1] + "?cid=" + Session["Student_RNO"].ToString();
                                                //Content(typeof(Page), "MessagePopUp", "openMyPayPopUp('" + DR[0][1] + "?cid=" + HttpContext.Current.Session["Student_RNO"].ToString() + "','APTech',0,0); ", true);
                                            }
                                            else
                                            {
                                                type = "MSG";
                                                value = "Sorry! Can Not Process Your Request... APTech Service Not Connetcted (Type-2)... Please Try Again Later...";
                                            }
                                        }
                                        else
                                        {
                                            DR = baseurltab.Select("Tag = 'Attest Redirect'");
                                            if (DR.Length > 0)
                                            {
                                                type = "URL";
                                                value = DR[0][1] + "?cid=" + Session["Student_RNO"].ToString();
                                                //Content(typeof(Page), "MessagePopUp", "openMyPayPopUp('" + DR[0][1] + "?cid=" + HttpContext.Current.Session["Student_RNO"].ToString() + "','APTech',0,0); ", true);
                                            }
                                            else
                                            {
                                                type = "MSG";
                                                value = "Sorry! Can Not Process Your Request... APTech Service Not Connetcted (Type-3)... Please Try Again Later...";
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    type = "MSG";
                                    value = "Sorry! Can Not Process Your Request... Processing Details Key Not Found...";
                                }
                            }
                            else
                            {
                                type = "MSG";
                                value = "Sorry! Can Not Process Your Request... Processing Details Not Found...";
                            }
                        }
                        else
                        {
                            type = "MSG";
                            value = "Sorry! APTech Center Would Be Activated Soon...";
                        }
                    }
                    else
                    {
                        type = "MSG";
                        value = "Sorry! Can Not Process Your Request... Invalid Selection...";
                    }
                }
            }
            return Json(new { type, value, success }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult SinglePage(string Roll = "")
        {
            if (!string.IsNullOrEmpty(Roll))
            {
                Export.SessionReAssign(Export.Decrypt(Roll));
            }

            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {

                DataTable cmd = ExecuteMe.Select("Select Academic_Last,Resident_Last,Educational_Last from signup_student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And Session='" + Session["AddSession"] + "'", "Lms");
                if (cmd.Rows.Count > 0)
                {
                    ViewBag.Open = "Yes";
                }
                else
                {
                    ViewBag.Open = "No";
                }
                TempData["DiscountAllow"] = "No";
                TempData.Keep();
                DataTable dtCheck = ExecuteMe.Select("SELECT * FROM signup_payment_transactions WHERE Student_ID='" + Session["Student_RNO"] + "' AND `Status`='Success' AND ExamStatus='Not Book'", "Lms");
                if (Session["ExamDetails"] != null && dtCheck.Rows.Count > 0)
                {
                    update_APTech_Status(Session["ExamDetails"].ToString());
                }
                return View();
            }
        }
        [HttpPost]
        public ContentResult PayOtherDues()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            string[] str = Session["Details"].ToString().Split('#');
            //DataTable dtCheckPaymentAllow = ExecuteMe.Select("SELECT AllowPayment FROM course WHERE `Code`="+ str[3] + " AND Semester='"+str[2]+ "' AND CourseStatus='Active' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) AND Admission_Type=(SELECT Admission_Type FROM lms.signup_student_master_temp WHERE Mode_GLAU_Rgno='"+ Session["Student_RNO"] + "') ", "Lms");
            DataTable dtCheckPaymentAllow = ExecuteMe.Select("SELECT A.AllowEntrancePayment FROM course_campus_mapping A,course B WHERE A.CourseCode=B.`Code` AND A.AdmissionType=B.Admission_Type AND CourseCode='"+ str[3] + "'  AND A.CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "' AND B.CourseStatus='Active' AND AdmissionType=(SELECT Admission_Type FROM lms.signup_student_master_temp WHERE Mode_GLAU_Rgno='" + Session["Student_RNO"] + "') ", "Lms");
            if (dtCheckPaymentAllow.Rows.Count > 0)
            {
                if (dtCheckPaymentAllow.Rows[0][0].ToString() == "0")
                {
                    return Content("Sorry! No More Payment Is Allowed For This Course. For Any Help Please Contact To Help Desk.");
                }
            }
            else
            {
                return Content("Sorry! No More Payment Is Allowed For This Course. For Any Help Please Contact To Help Desk.");
            }

            Session["Redirect"] = "New Admission Fee Payment#NewAdmission#SinglePage#"+ Session["Student_RNO"].ToString();
            FeeSubmitController fs = new FeeSubmitController();
            int Fee = Convert.ToInt32(TempData.Peek("ExamFee").ToString());
            if (TempData.Peek("DiscountAllow").ToString() != "No")
            {
                if (TempData.Peek("DiscountAllow").ToString() == "Yes") { Fee = Fee - Convert.ToInt32(TempData.Peek("Discount").ToString()); }
            }
            return Content(fs.HandleOtherPayment("Academic", Session["Student_RNO"].ToString(), "New Admission Entrance", "Entrance Exam", Fee.ToString(), "", "", "", System.Web.HttpContext.Current.Session["AddSession"].ToString()));
        }

        //Step 1 Code End

        //Step 2 Code Start
        public ActionResult SinglePageStep2(string Roll = "")
        {
            if (!string.IsNullOrEmpty(Roll))
            {
                Export.SessionReAssign(Export.Decrypt(Roll));
            } 
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["Menu"] = Export.GetMenu("New").ToList();


                DataTable dt = ExecuteMe.Select("Select New_Student_ID,Gender from lms.student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And New_Student_ID is not null", "Lms");
                TempData["Count"] = dt.Rows.Count;
                TempData.Keep("Count");
                if (dt.Rows.Count > 0)
                {
                    Session["Student_ID"] = dt.Rows[0][0].ToString();
                    string[] myarr = Session["Details"].ToString().Split('#');
                    Session["Details"] = myarr[0] + "#" + myarr[1] + "#" + myarr[2] + "#" + myarr[3] + "#" + myarr[4] + "#" + myarr[5] + "#" + myarr[6] + "#" + myarr[7] + "#" + myarr[8] + "#" + myarr[9] + "#" + dt.Rows[0]["New_Student_ID"].ToString()+"#"+ dt.Rows[0]["Gender"].ToString();
                    Session["MyType"] = "FMS";
                }
                else
                {
                    Session["Student_ID"] = Session["Student_ID_PER"];
                    Session["MyType"] = "LMS";
                }

                //Added By Me
                TempData["step"] = 1;
                DataTable dt12 = ExecuteMe.Select("SELECT Academic_Last,Resident_Last,Educational_Last FROM student_master_temp WHERE Mode_GLAU_Rgno='" + Session["Student_RNO"] + "'", "Lms");
                if (dt12.Rows.Count > 0)
                {
                    if (dt12.Rows[0]["Academic_Last"].ToString() != "") { TempData["step"] = 2; }
                    if (dt12.Rows[0]["Resident_Last"].ToString() != "") { TempData["step"] = 3; }
                    if (dt12.Rows[0]["Educational_Last"].ToString() != "") { TempData["step"] = 4; }
                }
                TempData.Keep();
                //end
                if (Session["New_Student_ID"].ToString() != "")
                {
                    CheckDocID(Session["New_Student_ID"].ToString());
                }
                return View();
            }
        }

        #region Online Block Student
        public ActionResult _EDITDETAILS()
        {
           return View();
        }
        public ActionResult EditDetailsStudent()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dt = ExecuteMe.Select("Select New_Student_ID,Gender from lms.student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And New_Student_ID is not null", "Lms");
                if (dt.Rows.Count > 0)
                {
                    Session["Student_ID"] = dt.Rows[0][0].ToString();
                    Session["MyType"] = "FMS";
                }
                else
                {
                    Session["Student_ID"] = Session["Student_ID_PER"];
                    Session["MyType"] = "LMS";
                }

               
                return View();
            }
        }

     
        #endregion




        protected string CheckDocID(string NewStudentID)
        {
            string[] str = Session["Details"].ToString().Split('#');
            string nextsemester = nextsem(str[3], str[2], Session["New_Student_ID"].ToString());
            if (nextsemester == "")
            {
                TempData["NextSem"] = str[2];
            }
            else
            {
                TempData["NextSem"] = nextsemester;
            }
            {
                DataTable dtType = ExecuteMe.Select("Select A.Col1,B.`Session` from student_admission_extra_details A,student_master B where A.Student_ID=B.Student_ID AND A.Student_ID='" + Session["New_Student_ID"].ToString() + "'", "Student");
                TempData["AType"] = dtType.Rows[0]["Col1"].ToString();
                TempData["ASession"] = dtType.Rows[0]["Session"].ToString();
            }
            //For Doc ID
            {
                DataTable DID = ExecuteMe.Select("SELECT A.Student_ID as 'NID',A.File_No,B.Student_ID,EDoct_ID from student_master_temp A, student_semester B where A.New_Student_ID = B.Student_ID And A.New_Student_ID='" + NewStudentID + "'", "Attendance");
                foreach (DataRow DR in DID.Rows)
                {
                    if (DR["EDoct_ID"].ToString().Length <= 0)
                    {
                        ExecuteMe.DeleteInsertUpdate("Update student_semester set EDoct_ID='" + Export.GenerateEncrypterFileName(DR["NID"].ToString() + "_" + DR["File_No"].ToString()) + "' where Student_ID='" + DR["Student_ID"] + "'", "Attendance");
                    }
                }

                string SID = "", DocID = "", File = "", RegNo = "", RollNo = "";
                Export.GetEncryptedDataForStudent(DID.Rows[0]["Student_ID"].ToString(), out SID, out DocID, out File, out RegNo, out RollNo);
                Session["Doc_ID"] = DocID;
                return DocID;
            }

        }

        [HttpPost]
        public JsonResult GetPersonalEducation()
        {

            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            string extraCond = "";
            if (Session["RegularDetailsUpdate"]?.ToString()=="No" && Session["New_Student_ID"]?.ToString() != "")
            {
                extraCond = " OR New_Student_ID='" + Session["New_Student_ID"]?.ToString() + "'";
            }

            bool isNewStuId = false;
            if (!string.IsNullOrEmpty(Session["New_Student_ID"].ToString()))
            {
                isNewStuId = true;
            }

            DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from student_master_temp where ( Mode_GLAU_Rgno='" + Session["Student_RegNo"] + "' " + extraCond + ") And Session='" + Session["AddSession"] + "'", "Lms");
            List<object> list = new List<object>();
            string course = "", AadharNo = string.Empty,Locality=string.Empty;
            if (dt.Rows[0]["Branch"].ToString().Trim().Length > 3)
            {
                course = dt.Rows[0]["Course"].ToString() + " : " + dt.Rows[0]["Branch"].ToString();
            }
            else
            {
                course = dt.Rows[0]["Course"].ToString();
            }

            if (dt.Rows.Count > 0 && dt.Rows[0]["MyUUIDNo"].ToString().Length <= 0)
            {
                DataTable dtTemp = ExecuteMe.Select("SELECT MyUUIDNo FROM signup_student_master_temp WHERE Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And Session='" + Session["AddSession"] + "'", "Lms");
                if (dtTemp.Rows.Count > 0 && dtTemp.Rows[0]["MyUUIDNo"].ToString().Length > 0)
                {
                    AadharNo = dtTemp.Rows[0]["MyUUIDNo"].ToString();
                }
            }

            string EFile_No = "", IsDisability = "";
            DataTable dtSpe = ExecuteMe.Select("SELECT EFile_No,IsDisability FROM student_semester WHERE Student_ID='" + Session["New_Student_ID"].ToString()+"'", "Student");
            if(dtSpe.Rows.Count>0)
            {
                EFile_No = dtSpe.Rows[0]["EFile_No"].ToString();
                IsDisability = dtSpe.Rows[0]["IsDisability"].ToString();
            }
            dtSpe = ExecuteMe.Select("SELECT Col10 FROM student_admission_extra_details WHERE Student_ID='" + Session["New_Student_ID"].ToString() + "'", "Student");
            if (dtSpe.Rows.Count > 0)
            {
                Locality = dtSpe.Rows[0]["Col10"].ToString();
            }

            list.Add(new
            {
                Course = course,
                Nature = dt.Rows[0]["Nature_Prog"].ToString(),
                Session = dt.Rows[0]["Session"].ToString(),
                Semester = dt.Rows[0]["Semester"].ToString(),
                CourseType = dt.Rows[0]["Semester"].ToString() == "III" ? "Lateral" : "Regular",
                AddOffice = dt.Rows[0]["Admission_Office"].ToString(),
                AddType = dt.Rows[0]["Admission_Type"].ToString(),
                FirstName = dt.Rows[0]["Student_FName"].ToString(),
                LastName = dt.Rows[0]["Student_LName"].ToString(),
                MiddleName = dt.Rows[0]["Student_MName"].ToString(),
                FName = dt.Rows[0]["Father_Name"].ToString(),
                DOB = dt.Rows[0]["DOB_Disp"].ToString(),
                Category = dt.Rows[0]["Category"].ToString(),
                SMobile = dt.Rows[0]["Corr_Mob_Student"].ToString(),
                FMobile = dt.Rows[0]["Corr_Mob_Father"].ToString(),
                Gender = Export.ToTitle(dt.Rows[0]["Gender"].ToString()),
                SEmail = dt.Rows[0]["Email"].ToString(),
                SubCategory = dt.Rows[0]["Other_Category"].ToString(),
                RegNo = Session["Student_RNO"].ToString(),
                Address1 = dt.Rows[0]["Corr_HNO"].ToString(),
                Address2 = dt.Rows[0]["Corr_Post"].ToString(),
                Tehsil = dt.Rows[0]["Corr_Area"].ToString(),
                Pin = dt.Rows[0]["Corr_Pin"].ToString(),
                Country = dt.Rows[0]["Corr_Country"].ToString(),
                District = dt.Rows[0]["Corr_District"].ToString().Trim(),
                State = dt.Rows[0]["Corr_State"].ToString(),
                Fqualification = dt.Rows[0]["Father_Qualification"].ToString(),
                Foccupation = dt.Rows[0]["Father_Occupation"].ToString(),
                MName = dt.Rows[0]["Mother_Name"].ToString(),
                Mqualification = dt.Rows[0]["Mother_Qualification"].ToString(),
                Moccupation = dt.Rows[0]["Mother_Occupation"].ToString(),
                Blood = dt.Rows[0]["Blood_Group"].ToString(),
                FEmail = dt.Rows[0]["Father_Email"].ToString(),
                MEmail = dt.Rows[0]["Mother_Email"].ToString(),
                Religion = dt.Rows[0]["Religion"].ToString(),
                Adhar = (dt.Rows[0]["MyUUIDNo"].ToString().Length == 0 ? AadharNo : dt.Rows[0]["MyUUIDNo"].ToString()),
                Pan = dt.Rows[0]["ParentPANCard"].ToString(),
                Income = dt.Rows[0]["ParentAnnualIncome"].ToString(),
                MMobile = dt.Rows[0]["Corr_Mob_Mother"].ToString(),

                Address1Per = dt.Rows[0]["Per_HNO"].ToString(),
                Address2Per = dt.Rows[0]["Per_Post"].ToString(),
                TehsilPer = dt.Rows[0]["Per_Area"].ToString(),
                PinPer = dt.Rows[0]["Per_Pin"].ToString(),
                CountryPer = dt.Rows[0]["Per_Country"].ToString(),
                DistrictPer = dt.Rows[0]["Per_District"].ToString().Trim(),
                StatePer = dt.Rows[0]["Per_State"].ToString(),

                EmgName = dt.Rows[0]["Emergency_Person_Name"].ToString(),
                EmgRelation = dt.Rows[0]["Emergency_Person_Relationship"].ToString(),
                EmgCity = dt.Rows[0]["Emergency_Person_City"].ToString(),
                EmgMobile = dt.Rows[0]["Emergency_Person_Mbno"].ToString(),
                Mother_Department = dt.Rows[0]["Mother_Department"].ToString(),
                Mother_Designation = dt.Rows[0]["Mother_Designation"].ToString(),
                Father_Department = dt.Rows[0]["Father_Department"].ToString(),
                Father_Designation = dt.Rows[0]["Father_Designation"].ToString(),
                EFile_No = EFile_No,
                IsDisability = IsDisability,
                Locality= Locality,
            });

            DataTable dtC = ExecuteMe.Select("SELECT DISTINCT Country FROM signup_admission_office ORDER BY Country", "Lms");
            List<object> csd = new List<object>();
            foreach (DataRow item in dtC.Rows)
            {
                csd.Add(new
                {
                    Country = item["Country"],
                });
            }
            string isEmp = (Session["Employee_ID"] != null && Session["Employee_ID"].ToString().Length > 0) ? "Yes" : "No";


            string ABCID = "";

            DataTable dtABCId = ExecuteMe.Select("SELECT CAST(IFNULL(ABCId,'') AS CHAR) AS 'ABCId' FROM gla_student_management.`student_semester` where Student_ID='" + Session["New_Student_ID"].ToString() + "';", "Student");

            if (dtABCId.Rows.Count > 0 && dtABCId.Rows[0]["ABCId"] != null) 
            {
                ABCID = dtABCId.Rows[0]["ABCId"].ToString();
            }

            
            DataTable dtOtp = ExecuteMe.Select("Select * from lms.restrict_to_update_details where GLARegNo='" + Session["Student_RNO"].ToString() + "' and ValidationType='Email Contact Validated' ", "Student");
            string isValidationDoneEmail = "NO", isValidationDoneMob="NO";
            if(dtOtp.Rows.Count > 0 )
            {
                if (dtOtp.Rows[0]["ValidationType"].ToString() == "Email Contact Validated")
                {
                    if (Convert.ToInt32(dtOtp.Rows[0]["EmailValidate"].ToString()) == 1)
                    {
                        isValidationDoneEmail = "YES";
                    }
                        
                    if(Convert.ToInt32(dtOtp.Rows[0]["ContactNoValidate"].ToString()) == 1)
                    {
                        isValidationDoneMob = "YES";
                    }
                }
            }
            
            return Json(new { list = list, msg = msg, isValidationDoneEmail = isValidationDoneEmail, isValidationDoneMob= isValidationDoneMob, clist = csd, step = TempData.Peek("step"), isEmp, isOTPRequired = isOTPRequiredForOnlineDetailsEdit(), ABCID = ABCID, isNewStuId= isNewStuId,isParentOtpRequired=Export.IsByPass((Session["New_Student_ID"]?.ToString() ?? ""), "Academic Registration Parent OTP") }, JsonRequestBehavior.DenyGet);
        }


        [HttpPost]
        public ContentResult UpdatePersonalDetails(personalNew p)
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            if (p.memail == null) p.memail = ""; else p.memail = p.memail.Trim().Replace(" ", "");
            if (p.email == null) p.email = ""; else p.email = p.email.Trim().Replace(" ", "");
            if (p.memail == null) p.memail = ""; else p.memail = p.memail.Trim().Replace(" ", "");
            if (p.mmob == null) p.mmob = "";
            if (p.mdept == null) p.mdept = "";
            if (p.mdesg == null) p.mdesg = "";
            if (p.fdesg == null) p.fdesg = "";
            if (p.fdept == null) p.fdept = "";
            if (p.middleName == null) p.middleName = "";
            if (p.lastName == null) p.lastName = "";
            if (p.femail == null) p.femail = ""; else p.femail = p.femail.Trim().Replace(" ", "");
            string dateOfBirth = Convert.ToDateTime(p.dob).ToString("yyyy-MM-dd");

            string extraCond = "";
            if (Session["New_Student_ID"]?.ToString() != "")
            {
                extraCond = " OR New_Student_ID='" + Session["New_Student_ID"]?.ToString() + "'";
            }
            string CampusCode = "NULL";

            DataTable dtCm = ExecuteMe.Select("SELECT IFNULL(CampusCode,NULL) FROM signup_student_master_temp WHERE (Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' " + extraCond + ")", "Lms");
            if (dtCm.Rows.Count > 0)
            {
                CampusCode = dtCm.Rows[0][0].ToString();
            }
            else if (dtCm.Rows.Count == 0 && Session["New_Student_ID"]?.ToString() != "")
            {
                dtCm = MyConnections.Select("SELECT IFNULL(CampusCode,NULL) from student_master_temp where New_Student_ID=" + Session["New_Student_ID"]?.ToString(), "LMS");
                if (dtCm.Rows.Count > 0)
                {
                    CampusCode = dtCm.Rows[0][0].ToString();
                }
            }

            DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from student_master_temp where (Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' " + extraCond + " ) And Session='" + Session["AddSession"] + "'", "Lms");

            string query = "update student_master_temp set Gender='" + p.gender + "',Category='" + p.category + "',Father_Name='" + p.fname + "',DOB='" + dateOfBirth + "',Student_FName='" + p.firstName.ToUpper() + "',Student_MName='" + p.middleName.ToUpper() + "',Student_LName='" + p.lastName.ToUpper() + "',Religion='" + p.religion + "',Mother_Name = '" + p.mname.ToUpper().Trim() + "',";
            query = query + "Mother_Department='" + p.mdept.Replace("'", "") + "',Mother_Designation='" + p.mdesg.Replace("'", "") + "',Father_Designation='" + p.fdesg.Replace("'", "") + "',Father_Department='" + p.fdept.Replace("'", "") + "',Email='" + p.email.ToLower().Replace(" ", "") + "',Father_Qualification ='" + p.fqualification + "', Father_Occupation ='" + p.foccupation.Trim() + "',Mother_Qualification ='" + p.mqualification + "',Mother_Occupation ='" + p.moccupation + "',";
            query = query + "Father_Email ='" + p.femail + "', Mother_Email='" + p.memail + "',Blood_Group='" + p.blood + "',Other_Category='" + p.subCat + "',Corr_Mob_Student = '" + p.mobs.Trim() + "',Corr_Mob_Father = '" + p.fmob.Trim() + "',Corr_Mob_Mother = '" + p.mmob.Trim() + "',Academic_Last=now(),Resident_Status='Pending'";
            query = query + ",MyUUIDNo='" + p.adhar.Trim() + "',ParentPANCard='" + p.pan.Trim().ToUpper() + "',ParentAnnualIncome='" + p.income.Trim() + "',CampusCode=" + CampusCode + " where ( Mode_GLAU_Rgno = '" + Session["Student_RNO"] + "' " + extraCond + ")";

            ExecuteMe.DeleteInsertUpdate(query, "Lms");

            if (Session["New_Student_ID"]?.ToString() != "" && !string.IsNullOrWhiteSpace(p.ABCID))
            {
                ExecuteMe.DeleteInsertUpdate("UPDATE gla_student_management.`student_semester` SET ABCId='"+p.ABCID+"' where Student_ID='"+ Session["New_Student_ID"] + "';", "Student");
            }

            if (Session["MyType"].ToString() == "FMS")
            {
                {

                    query = "update student_master_temp set Gender='" + p.gender + "',Category='" + p.category + "',Father_Name='" + p.fname + "',DOB='" + dateOfBirth + "',Student_FName='" + p.firstName.ToUpper() + "',Student_MName='" + p.middleName.ToUpper() + "',Student_LName='" + p.lastName.ToUpper() + "',Religion='" + p.religion + "',Mother_Name = '" + p.mname.ToUpper().Trim() + "',";
                    query = query + "Email='" + p.email.ToLower().Replace(" ", "") + "',Father_Qualification ='" + p.fqualification + "', Father_Occupation ='" + p.fqualification.Trim() + "',Mother_Qualification ='" + p.mqualification + "',Mother_Occupation ='" + p.moccupation.Trim() + "',";
                    query = query + "Father_Email ='" + p.femail + "', Mother_Email='" + p.memail + "',Blood_Group='" + p.blood + "',Corr_Mob_Student = '" + p.mobs.Trim() + "',Corr_Mob_Father = '" + p.fmob + "'";

                    query = query + " where New_Student_ID = '" + dt.Rows[0]["New_Student_ID"] + "'";
                    ExecuteMe.DeleteInsertUpdate(query, "Student");
                }
                {

                    string Name = p.firstName.ToUpper() + (p.middleName.ToUpper().Length > 0 ? " " + p.middleName.ToUpper() : "") + (p.lastName.ToUpper().Length > 0 ? " " + p.lastName.ToUpper() : "");

                    query = "update student_master set Gender='" + p.gender + "',Category='" + p.category + "',Father_Name='" + p.fname.Trim().ToUpper() + "',DOB='" + dateOfBirth + "',Student_FName='" + Name + "',Religion='" + p.religion + "',Mother_Name = '" + p.mname.ToUpper().Trim() + "',";
                    query = query + "Email='" + p.email.ToLower().Replace(" ", "") + "',Father_Qualification ='" + p.fqualification + "', Father_Occupation ='" + p.foccupation + "',Mother_Qualification ='" + p.mqualification + "',Mother_Occupation ='" + p.moccupation + "',";
                    query = query + "Father_Email ='" + p.femail + "', Mother_Email='" + p.memail + "',Blood_Group='" + p.blood + "',Corr_Mob_Student = '" + p.mobs.Trim() + "',Corr_Mob_Father = '" + p.fmob.Trim() + "'";
                    query = query + " where Student_ID = '" + dt.Rows[0]["New_Student_ID"] + "'";
                    ExecuteMe.DeleteInsertUpdate(query, "Student");

                }
                {
                    query = "update student_admission_extra_details set Col4='" + p.mmob.Trim() + "',Col5='" + p.subCat + "'";
                    query = query + ",UUIDNo='" + p.adhar.Trim() + "',Col7='" + p.pan + "',Col8='" + p.income.Trim() + "' where Student_ID = '" + dt.Rows[0]["New_Student_ID"] + "'";
                    ExecuteMe.DeleteInsertUpdate(query, "Student");

                }
                {
                    ExecuteMe.DeleteInsertUpdate("UPDATE glauexam.student_master_exam SET Student_Fathers_Name='"+ p.fname.Trim().ToUpper() + "',Students_Mothers_Name='"+ p.mname.ToUpper().Trim() + "',UIDNumber='"+ p.adhar.Trim() + "' WHERE Student_ID='"+ dt.Rows[0]["New_Student_ID"] + "'", "Student");
                }
            }

            return Content(msg);
        }

        [HttpPost]
        public ContentResult UpdateResidentialDetails(residentialNew r)
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            if (r.corTehsil == null) r.corTehsil = "";
            if (r.perTehsil == null) r.perTehsil = "";
            if (r.emgCity == null) r.emgCity = "";
            if (r.corTehsil == null) r.emgCity = "";
            if (r.perTehsil == null) r.emgCity = "";

            string extraCond = "";
            if (Session["New_Student_ID"]?.ToString() != "")
            {
                extraCond = " OR New_Student_ID='" + Session["New_Student_ID"]?.ToString() + "'";
            }
            // try
            {
                if (Session["MyType"].ToString() == "LMS")
                {
                    string query = "update student_master_temp set Corr_HNO='" + r.corAddres.ToUpper() + "',Corr_Area='" + r.corTehsil.Trim().ToUpper() + "',Corr_District='" + r.corDistrict + "',Corr_State='" + r.corState + "',Corr_Country='" + r.corCountry + "',Per_HNO='" + r.perAddres.ToUpper() + "',Per_Area='" + r.perTehsil.ToUpper() + "',Per_District='" + r.perDistrict + "',Per_State='" + r.perState + "',Per_Country='" + r.perCountry + "',Corr_Pin='" + r.corPin + "',Per_Pin='" + r.perPin + "',";
                    query = query + "Emergency_Person_Name ='" + r.emgName.Trim().ToUpper() + "',Emergency_Person_City = '" + r.emgCity.Trim().ToUpper() + "', Emergency_Person_Relationship ='" + r.emgRel.Trim().ToUpper() + "', Emergency_Person_Mbno  ='" + r.empemgContact.Trim() + "',";
                    query = query + "Resident_Last=now(),Resident_Status='Pending'";
                    query = query + " where ( Mode_GLAU_Rgno = '" + Session["Student_RNO"] + "' "+ extraCond + " )";
                    ExecuteMe.DeleteInsertUpdate(query, "Lms");
                }
                if (Session["MyType"].ToString() == "FMS")
                {
                    DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from student_master_temp where ( Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' " + extraCond + " ) And Session='" + Session["AddSession"] + "'", "Lms");
                    
                    {
                        string query = "update student_master_temp set Corr_HNO='" + r.corAddres.ToUpper() + "',Corr_Area='" + r.corTehsil.Trim().ToUpper() + "',Corr_District='" + r.corDistrict + "',Corr_State='" + r.corState + "',Corr_Country='" + r.corCountry + "',Per_HNO='" + r.perAddres.ToUpper() + "',Per_Area='" + r.perTehsil.ToUpper() + "',Per_District='" + r.perDistrict + "',Per_State='" + r.perState + "',Per_Country='" + r.perCountry + "',Corr_Pin='" + r.corPin + "',Per_Pin='" + r.perPin + "',";
                        query = query + "Emergency_Person_Name ='" + r.emgName.Trim().ToUpper() + "',Emergency_Person_City = '" + r.emgCity.Trim().ToUpper() + "', Emergency_Person_Relationship ='" + r.emgRel.Trim().ToUpper() + "', Emergency_Person_Mbno  ='" + r.empemgContact.Trim() + "'";
                        query = query + " where New_Student_ID = '" + dt.Rows[0]["New_Student_ID"] + "'";

                        ExecuteMe.DeleteInsertUpdate(query, "Student");
                    }

                    {
                        string query = "update student_master_temp set Corr_HNO='" + r.corAddres.ToUpper() + "',Corr_Area='" + r.corTehsil.Trim().ToUpper() + "',Corr_District='" + r.corDistrict + "',Corr_State='" + r.corState + "',Corr_Country='" + r.corCountry + "',Per_HNO='" + r.perAddres.ToUpper() + "',Per_Area='" + r.perTehsil.ToUpper() + "',Per_District='" + r.perDistrict + "',Per_State='" + r.perState + "',Per_Country='" + r.perCountry + "',Corr_Pin='" + r.corPin + "',Per_Pin='" + r.perPin + "',";
                        query = query + "Emergency_Person_Name ='" + r.emgName.Trim().ToUpper() + "',Emergency_Person_City = '" + r.emgCity.Trim().ToUpper() + "', Emergency_Person_Relationship ='" + r.emgRel.Trim().ToUpper() + "', Emergency_Person_Mbno  ='" + r.empemgContact.Trim() + "',Resident_Last=now()";
                        query = query + " where ( Mode_GLAU_Rgno = '" + Session["Student_RNO"] + "' " + extraCond + " )";
                        ExecuteMe.DeleteInsertUpdate(query, "Lms");

                    }

                    {
                        string query = "update student_master set Corr_HNO='" + r.corAddres.ToUpper() + "',Corr_Area='" + r.corTehsil.Trim().ToUpper() + "',Corr_District='" + r.corDistrict + "',Corr_State='" + r.corState + "',Corr_Country='" + r.corCountry + "',Per_HNO='" + r.perAddres + "',Per_Area='" + r.perTehsil.Trim().ToUpper() + "',Per_District='" + r.perDistrict + "',Per_State='" + r.perState + "',Per_Country='" + r.perCountry + "',Corr_Pin='" + r.corPin + "',Per_Pin='" + r.perPin + "',";
                        query = query + "Emergency_Person_Name ='" + r.emgName.Trim().ToUpper() + "',Emergency_Person_City = '" + r.emgCity.ToUpper() + "', Emergency_Person_Relationship ='" + r.emgRel.Trim().ToUpper() + "', Emergency_Person_Mbno  ='" + r.empemgContact.Trim() + "'";
                        query = query + " where Student_ID = '" + dt.Rows[0]["New_Student_ID"] + "'";
                        ExecuteMe.DeleteInsertUpdate(query, "Student");
                    }

                    ExecuteMe.DeleteInsertUpdate($"update gla_student_management.student_admission_extra_details set Col10='{r.corResidentialArea}' WHERE Student_ID='{dt.Rows[0]["New_Student_ID"]}'", "Student");
                }
            }
            // catch (Exception ex) { return Content(ex.ToString());  }
            return Content(msg);
        }

        [HttpPost]
        public ActionResult LoadPaymentData()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            List<string> list2 = new List<string>();
            list2.Add("Academic");
            list2.Add("Hostel");
            list2.Add("Mess");
            list2.Add("Bus"); //uncomment to open BUS account

            if (Session["New_Student_ID"].ToString().Length <= 0)
            {
                list2.RemoveAt(1);
                list2.RemoveAt(1);
                list2.RemoveAt(1); //uncomment to open BUS account
            }
            else
            {
                if (Export.NewAdmissionStopOtherIfAcadNotPaid(Session["New_Student_ID"].ToString()) == false)
                {
                    list2.RemoveAt(1);
                    list2.RemoveAt(1);
                    list2.RemoveAt(1); //uncomment to open BUS account
                }
            }
            
           
            // If Hostel booked then Mess menu apear
            DataTable dtHostel = ExecuteMe.Select("SELECT * FROM hostel.hostelmaster WHERE `session`='"+Session[Application.LMS.ToString()]+"' AND regno='" + Session["Student_RNO"] + "' AND `Status` IN('Booked','Reported')", "Student");
            if (dtHostel.Rows.Count == 0)
            {
                list2.Remove("Mess");
            }

            //Block All Girls for Hostel Payment

            DataTable dtCheckHostelfee = ExecuteMe.Select("SELECT * FROM fee_management.fee_stored WHERE `Session`='" + Session[Application.LMS.ToString()] + "' AND FeeOf='Academic' AND Student_ID='" + Session["New_Student_ID"].ToString() + "'", "Student");
            if (dtCheckHostelfee.Rows.Count == 0)
            {
                list2.Remove("Hostel");
            }

            ////Block All Girls for Hostel Payment
            ////DataTable dtBlock = ExecuteMe.Select("SELECT Gender FROM lms.`signup_student_master_temp` WHERE `Session`='"+Session[Application.LMS.ToString()]+"' AND Mode_GLAU_Rgno='" + Session["Student_RNO"] + "'", "Student");
            ////if (dtBlock.Rows.Count > 0 && dtBlock.Rows[0]["Gender"].ToString().ToLower() == "female")
            ////{
            ////    DataTable dtCheckHostelfee = ExecuteMe.Select("SELECT * FROM fee_management.fee_stored WHERE `Session`='"+Session[Application.LMS.ToString()]+"' AND FeeOf='Hostel' AND Student_ID='"+ Session["New_Student_ID"].ToString() + "'","Student");
            ////    if (dtCheckHostelfee.Rows.Count == 0)
            ////    {
            ////        list2.Remove("Hostel");
            ////    }
            ////}
            
             // Stop Payment of newly passed students
            DataTable dtBlock = ExecuteMe.Select("SELECT * FROM gla_student_management.student_master WHERE Student_ID='" + Session["New_Student_ID"].ToString() + "'", "Student");
            if (dtBlock.Rows.Count == 0)
            {
                dtBlock=ExecuteMe.Select("SELECT Type FROM lms.other_values WHERE `Mode`='Temp First Payment Block Of New Admission'", "Student");
                if (dtBlock.Rows.Count > 0 && dtBlock.Rows[0]["Type"].ToString() == "Yes")
                {
                    list2.Remove("Academic");
                }
            }
            return Json(new { list2 = list2 }, JsonRequestBehavior.DenyGet);
        }
        protected string nextsem(string CourseCode, string mySem, string Id)
        {
            string q = "select * from fee_management.current_fee_session where Extra!=Hostel and AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "' ";
            DataTable dt211 = ExecuteMe.Select(q, "Student");
            if (dt211.Rows.Count > 0)
            {
                q = "Select * from gla_student_management.student_master A, (Select Hostel from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "') B where A.`Session`=B.Hostel And A.Student_ID='" + Id + "'";
                DataTable dt21111_ = ExecuteMe.Select(q, "Student");
                if (dt21111_.Rows.Count <= 0)
                {
                   
                    q = "Select B.Course_Code,B.Semester from (Select DISTINCT B.Course_Code,MyYearNum from student_semester A, semtocourse B where A.Course_Code=B.Course_Code And A.Semester=B.Semester And A.Student_ID=" + Id + ") A , semtocourse B where A.Course_Code=B.Course_Code And B.MyYearNum>A.MyYearNum ORDER BY B.MyYearNum,B.MySemNum LIMIT 1";
                    DataTable dt21111 = ExecuteMe.Select(q, "Student");
                    if (dt21111.Rows.Count > 0)
                    {
                        return dt21111.Rows[0][1].ToString();
                    }
                    else
                    {
                        return "PO";
                    }
                }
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
            string MyHostel = "", reMsg = "";
            {

                {
                    if (FeeType == "Academic")
                    {
                        feelist.Clear();
                        string q = "";
                        {
                            if (DateTime.Now.Month < 6 || DateTime.Now.Month > 9)
                            {
                                q = "Select if(Type like '%Full%','Full','Half') 'Type',Paid from fee_management.fee_stored where FeeOf='Academic' And Session in (Select Academic from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "') And Student_ID ='" + Session["New_Student_ID"].ToString() + "'";
                                DataTable dt1 = ExecuteMe.Select(q, "Student");
                                if (dt1.Rows.Count > 0 && Convert.ToInt32(dt1.Rows[0]["Paid"].ToString()) > 0)
                                {
                                    PaymentType.Add("");
                                    PaymentType.Add(dt1.Rows[0][0].ToString());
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
                    }
                    else
                    {
                        PaymentType.Add("Full Payment");
                    }

                }
            }
            Session["fList"] = FeeData;
            string sess2 = Session["AddSession"].ToString();
            TempData["FeeSession"] = Session["AddSession"].ToString();
            TempData.Keep();
            return Json(new { list = PaymentType, cate = category, reMsg, sess2, flist = feelist }, JsonRequestBehavior.AllowGet);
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
            string IsEmployee="No";
            
            if (Session["Employee_ID"] != null && Session["Employee_ID"].ToString() != "" && StudentPortalMaterial.MyClass.Export.IsAllowedForPaymentLink(Session["Employee_ID"].ToString()))
            {
                IsEmployee="Yes";
            }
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
            return Json(new { list = list, flist = feelist, IsEmployee= IsEmployee }, JsonRequestBehavior.AllowGet);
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
                            string amt = Export.GetLibFineAmount(Session["New_Student_ID"].ToString());
                            FeeData.Misc = amt;
                        }
                        else
                        {
                            FeeData.Misc = splt[3];
                        }
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Calc", "feeamounts();", true);
                }
            }
            feelist.Add(FeeData);
            return Json(new { flist = feelist }, JsonRequestBehavior.AllowGet);
        }
        protected List<MyDD> load_option(string FeeType, string FeeMode)
        {
            string[] str = Session["Details"].ToString().Split('#');
            string admtype = str[2] == "I" ? "Regular" : "Lateral";
            List<MyDD> Category = new List<MyDD>();
            if (FeeType == "Other")
            {
                Category.Add(new MyDD { Text = "Fee Of", Value = "" });
                DataTable Other = ExecuteMe.Select("(Select Head as 'Text',CAST(CONCAT(Account,'#',Head,'#',ForColumn,'#',CAST(FeeAmount as CHAR),'#',IF(Account!='Academic',HeadCategory,'" + admtype + "')) as CHAR) as 'Value' from otherfeestructure where `Status`='Active' And `Session`='" + TempData.Peek("FeeSession").ToString() + "' And FeeAmount>0 And (CourseCode='" + str[3] + "' And Semester='" + str[2] + "') and FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ORDER BY Account,Head) UNION (Select Head as 'Text',CAST(CONCAT(Account,'#',Head,'#',ForColumn,'#',CAST(FeeAmount as CHAR),'#',IF(Account!='Academic',HeadCategory,'" + admtype + "')) as CHAR) as 'Value' from otherfeestructure where `Status`='Active' And `Session`='" + TempData.Peek("FeeSession").ToString() + "' And FeeAmount>0 And (CourseCode='-1' And Semester='All') and FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) And Head not in (Select Head from otherfeestructure where `Status`='Active' And `Session`='" + TempData.Peek("FeeSession").ToString() + "' And FeeAmount>0 And (CourseCode='" + str[3] + "' And Semester='" + str[2] + "') and FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ORDER BY Account,Head) ORDER BY Account,Head);", "Fee");
                if (Other.Rows.Count > 0)
                {
                    foreach (DataRow DR in Other.Rows)
                    {
                        Category.Add(new MyDD { Text = DR["Text"].ToString(), Value = DR["Value"].ToString() });
                        //Category.Items.Add(new System.Web.UI.WebControls.ListItem(DR["Text"].ToString(), DR["Value"].ToString()));
                    }
                }
            }

            if (FeeType == "Academic")
            {
                Category.Add(new MyDD { Text = "Type", Value = "" });
                Category.Add(new MyDD { Text = admtype, Value = admtype });
            }
            if (FeeType == "Hostel")
            {
                string q = "";

                q = "Select Remarks,AdditionalHead from fee_management.fee_stored where FeeOf in ('Hostel') And `Session` in (Select Hostel from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "') And Student_ID ='" + Session["New_Student_ID"].ToString() + "'";
                DataTable dt11_ = ExecuteMe.Select(q, "Student");

                if (dt11_.Rows.Count > 0 && dt11_.Rows[0][0].ToString().Trim() != "" && dt11_.Rows[0][1].ToString().Trim() != "" && dt11_.Rows[0][0].ToString().Trim() != "No")
                {
                    Category.Add(new MyDD { Text = "Seater", Value = "" });
                    string seater = dt11_.Rows[0][0].ToString().Trim() != "" ? (dt11_.Rows[0][1].ToString().Trim() + " / " + dt11_.Rows[0][0].ToString().Trim()) : "Overall";
                    Category.Add(new MyDD { Text = seater, Value = dt11_.Rows[0][1].ToString().Trim() + "#" + dt11_.Rows[0][0].ToString().Trim() });
                }
                else
                {
                    {
                        q = "Select Hostel from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "'";
                        DataTable dt111 = ExecuteMe.Select(q, "Fee");

                        if (dt111.Rows.Count > 0)
                        {

                            string ss = GetAvailableSeater(str[3], TempData.Peek("NextSem").ToString(), dt111.Rows[0][0].ToString(), str[11].ToUpper());
                            string[] sslt = ss.Split(',');
                            Category.Clear();
                            Category.Add(new MyDD { Text = "Seater", Value = "" });
                            //Category.Add(new MyDD { Text = "No Hostel", Value = "No Hostel#No" });
                            if (ss.Trim().Length > 0)
                            {
                                /*for (int k = 0; k < dt111.Rows.Count; k++)
                                    Category.Items.Add(dt111.Rows[k][0].ToString());*/
                                for (int k = 0; k < sslt.Length; k++)
                                {
                                    Category.Add(new MyDD { Text = sslt[k], Value = sslt[k].Replace(" / ", "#") });
                                }
                            }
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
                string q = "";
                if (Session["New_Student_ID"].ToString().Trim().Length > 0)
                {
                    q = "Select Remarks from fee_management.fee_stored where FeeOf in ('Bus') And `Session` in (Select Bus from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "') And Student_ID ='" + Session["New_Student_ID"].ToString() + "'";
                    DataTable dt11 = ExecuteMe.Select(q, "Fee");

                    if (dt11.Rows.Count > 0)
                    {
                        //Category.Add(new MyDD { Text = "Stopage", Value = "Stopage" });
                        string st = dt11.Rows[0][0].ToString().Trim() != "" ? dt11.Rows[0][0].ToString().Trim() : "Overall";
                        Category.Add(new MyDD { Text = st, Value = st });
                    }
                    else
                    {
                        {
                            q = "Select Stopages from stopages where Col2='" + TempData.Peek("FeeSession").ToString() + "'  AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ORDER BY Stopages";
                            DataTable dt111 = ExecuteMe.Select(q, "Fee");

                            if (dt111.Rows.Count > 0)
                            {
                                Category.Add(new MyDD { Text = "Stopage", Value = "" });
                                for (int k = 0; k < dt111.Rows.Count; k++)
                                    Category.Add(new MyDD { Text = dt111.Rows[k][0].ToString(), Value = dt111.Rows[k][0].ToString() });
                            }
                        }
                    }
                }
                else
                {
                    {
                        q = "Select Stopages from stopages where Col2='" + TempData.Peek("FeeSession").ToString() + "'  AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ORDER BY Stopages";
                        DataTable dt111 = ExecuteMe.Select(q, "Fee");
                        if (dt111.Rows.Count > 0)
                        {
                            Category.Add(new MyDD { Text = "Stopage", Value = "" });
                            for (int k = 0; k < dt111.Rows.Count; k++)
                                Category.Add(new MyDD { Text = dt111.Rows[k][0].ToString(), Value = dt111.Rows[k][0].ToString() });
                        }
                    }
                }
            }
            return Category;
        }

        public FeeDetailsReturn SetExistingFeeStructure(string FeeType, string PaymentMode, string Category, string ForSem, string CCode, string Ses, string StudentID)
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

            bool NewStructureRequired = true;
            string Message = "Error";
            int NewMin = 0;

            if (FeeType != "" && PaymentMode != "" && Category != "" && ForSem != "")
            {
                DataTable D = ExecuteMe.Select("Select Type,`Full`,Half,ExtraRequired,Paid,IFNULL(Rebate,0) 'Rebate',SecurityAmount,`Security`,AlumniR,Alumni,Extra1R,Extra1,Extra2R,Extra2,Excess,BroughtDown,CarryForward from fee_management.fee_stored where Student_ID='" + StudentID + "' And `Session`='" + Ses + "' And FeeOf='" + FeeType + "';", "Attendance");
                if (D.Rows.Count > 0)
                {
                    //Mode
                    string Mode = D.Rows[0]["Full"].ToString();

                    //Fee Data
                    int FullFee = Convert.ToInt32(D.Rows[0]["Full"].ToString());
                    int HalfFee = Convert.ToInt32(D.Rows[0]["Half"].ToString());
                    int ExtraRequired = Convert.ToInt32(D.Rows[0]["ExtraRequired"].ToString());
                    int SecurityAmount = Convert.ToInt32(D.Rows[0]["SecurityAmount"].ToString());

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
                        if (DateTime.Now.Month >= 1 && DateTime.Now.Month <= 12)
                        {
                            CanBalance = HalfFee + (ExtraRequired / 2);
                        }

                        int TotalFee = (PaymentMode == "Half" ? (HalfFee * 2 + ExtraRequired) : FullFee) + (BroughtDown > 0 ? BroughtDown : 0) + SecurityAmount + Extra1R + Extra2R + AlumniR;
                        int FirstInstallmentPaid = Paid + Security + Extra1 + Extra2 + Alumni + Convert.ToInt32(Math.Round((double)Rebate / 2, 0)) + (BroughtDown < 0 ? -BroughtDown : 0) - Excess;
                        int OverallPaid = Paid + Security + Extra1 + Extra2 + Alumni + Rebate + (BroughtDown < 0 ? -BroughtDown : 0) - Excess;


                        int TotalBalance = 0;
                        if (PaymentMode == "Half" && (DateTime.Now.Month >= 1 && DateTime.Now.Month <= 12))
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



                        //For Minimum Amount
                        if ((Paid + Security + Extra1 + Extra2 + Alumni - Excess) <= 0)
                        {
                            Export.FeeStructure F = new Export.FeeStructure();
                            F.Found = false;
                            switch (FeeType)
                            {
                                case "Academic": F = (Export.GetAcademicFeeStructureForGivenSemNewAdmission(CCode, Ses, ForSem, (ForSem == "I" ? "Regular" : "Lateral"))); break;
                                case "Hostel": F = Export.GetHostelSeaterBasedFeeForGivenSem(StudentID, Ses, Category, ForSem); break;
                                case "Mess": F = Export.GetMessFeeStructureForGivenSem(StudentID, Ses, ForSem); break;
                                case "Bus": F = Export.GetBusFeeStructureForGivenSem(StudentID, Ses, Category, ForSem); break;
                            }
                            NewMin = (System.Web.HttpContext.Current.Session["Employee_ID"] != null && System.Web.HttpContext.Current.Session["Employee_ID"].ToString().Length > 0 ? Convert.ToInt32(F.MinEmpAmount) : Convert.ToInt32(F.MinAmount));
                            //New Admission Office Based Minimum Change  If New Min > Admission Base Minimum
                            DataTable dtAddBaseMin = ExecuteMe.Select("SELECT StudentMin,StaffMin from fee_management.feestructures_minimum where `Session`='" + Session["AddSession"] + "' And FeeType='" + FeeType + "' And AdmissionOffice='" + Session["AddOffice"] + "' And (FIND_IN_SET(" + Session["Details"].ToString().Split('#')[3] + ",CourseCode) or CourseCode='All' ) And (FIND_IN_SET('" + Session["Details"].ToString().Split('#')[2] + "',Semester) or Semester='All' ) And " + FullFee + ">=FeeFrom And " + FullFee + "<=FeeTo ORDER BY FIELD(CourseCode,'All'),FIELD(Semester,'All') LIMIT 1", "Fee");
                            if (dtAddBaseMin.Rows.Count > 0)
                            {
                                int AddNewMin = (System.Web.HttpContext.Current.Session["Employee_ID"] != null && System.Web.HttpContext.Current.Session["Employee_ID"].ToString().Length > 0 ? Convert.ToInt32(dtAddBaseMin.Rows[0]["StaffMin"].ToString()) : Convert.ToInt32(dtAddBaseMin.Rows[0]["StudentMin"].ToString()));
                                if (AddNewMin <= NewMin && AddNewMin>0)
                                {
                                    NewMin = AddNewMin;
                                }
                            }

                                 

                            if (tut >= NewMin && NewMin > 0 && (FeeType == "Hostel" || FeeType == "Academic"))
                            {
                                string ReqFrom = "Student";
                                if (System.Web.HttpContext.Current.Session["Employee_ID"] != null) ReqFrom = "Staff";
                                DataTable Br = ExecuteMe.Select("SELECT Allow" + FeeType + "Token" + ReqFrom + " from lms.barriers", "LMS");
                                if (Br.Rows.Count > 0 && Br.Rows[0][0].ToString() == "1")
                                {
                                    tut = NewMin;
                                    sec = 0;
                                    alumnifee = 0;
                                    examfee = 0;
                                    otherfee = 0;
                                }
                            }
                        }
                    }
                    else
                    {
                        int AnyOtherTotal = (Paid + Security + Extra1 + Extra2 + Alumni + Rebate - Excess);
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
                        case "Academic": F = (StudentID != "0" ? Export.GetAcademicFeeStructureForGivenSem(StudentID, Ses, ForSem) : Export.GetAcademicFeeStructureForGivenSemNewAdmission(CCode, Ses, ForSem, (ForSem == "I" ? "Regular" : "Lateral"))); break;
                        case "Hostel": F = Export.GetHostelSeaterBasedFeeForGivenSem(StudentID, Ses, Category, ForSem); break;
                        case "Mess": F = Export.GetMessFeeStructureForGivenSem(StudentID, Ses, ForSem); break;
                        case "Bus": F = Export.GetBusFeeStructureForGivenSem(StudentID, Ses, Category, ForSem); break;
                    }

                    if (F.Found)
                    {
                        NewMin = (System.Web.HttpContext.Current.Session["Employee_ID"] != null && System.Web.HttpContext.Current.Session["Employee_ID"].ToString().Length > 0 ? Convert.ToInt32(F.MinEmpAmount) : Convert.ToInt32(F.MinAmount));
                        //New Admission Office Based Minimum Change  If New Min > Admission Base Minimum
                        DataTable dtAddBaseMin = ExecuteMe.Select("SELECT StudentMin,StaffMin from fee_management.feestructures_minimum where `Session`='" + Session["AddSession"] + "' And FeeType='" + FeeType + "' And AdmissionOffice='" + Session["AddOffice"] + "' And (FIND_IN_SET(" + Session["Details"].ToString().Split('#')[3] + ",CourseCode) or CourseCode='All' ) And (FIND_IN_SET('" + Session["Details"].ToString().Split('#')[2] + "',Semester) or Semester='All' ) And " + F.Full + ">=FeeFrom And " + F.Full+ "<=FeeTo ORDER BY FIELD(CourseCode,'All'),FIELD(Semester,'All') LIMIT 1", "Fee");
                        if (dtAddBaseMin.Rows.Count > 0)
                        {
                            int AddNewMin = (System.Web.HttpContext.Current.Session["Employee_ID"] != null && System.Web.HttpContext.Current.Session["Employee_ID"].ToString().Length > 0 ? Convert.ToInt32(dtAddBaseMin.Rows[0]["StaffMin"].ToString()) : Convert.ToInt32(dtAddBaseMin.Rows[0]["StudentMin"].ToString()));
                            if (AddNewMin <= NewMin && AddNewMin > 0)
                            {
                                NewMin = AddNewMin;
                            }
                        }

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

                        if(tut>=NewMin && NewMin > 0 && (FeeType == "Hostel" || FeeType == "Academic"))
                        {
                            string ReqFrom = "Student";
                            if (System.Web.HttpContext.Current.Session["Employee_ID"] != null) ReqFrom = "Staff";
                            DataTable Br = ExecuteMe.Select("SELECT Allow" + FeeType + "Token" + ReqFrom + " from lms.barriers", "LMS");
                            if (Br.Rows.Count > 0 && Br.Rows[0][0].ToString() == "1")
                            {
                                tut = NewMin;
                                sec = 0;
                                alumnifee = 0;
                                examfee = 0;
                                otherfee = 0;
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
                    //fine = Convert.ToInt32(Export.RegistrationFine(StudentID, CCode, ForSem));
                }
                if (FeeType == "Other")
                {
                    Message = "Error For Other Fee Strcture";
                }

                MinAmount = (tut + sec + otherfee + examfee + alumnifee + fine);
                if (MinAmount > 1000)
                {
                    MinAmount = 1000;
                }
                if (NewMin > MinAmount)
                {
                    MinAmount = NewMin;
                }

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
            return FeeData;
        }

        protected FeeDetailsReturn mybal(string FeeType, string PaymentType, string Category)
        {
            string studentID = "0";
            if (Session["New_Student_ID"].ToString() == "") { studentID = "0"; } else { studentID = Session["New_Student_ID"].ToString(); }
            if (studentID == "0") { Category = "Regular"; }
            {
                string[] str = Session["Details"].ToString().Split('#');
                return SetExistingFeeStructure(FeeType, (PaymentType == "Two Installment" ? "Half" : (PaymentType == "Full Payment" ? "Full" : PaymentType)), Category, (FeeType == "Hostel" ? TempData.Peek("NextSem").ToString() : str[2]), str[3], TempData.Peek("FeeSession").ToString(), studentID);
            }

        }
        [HttpPost]
        public ContentResult PayNow(FeeDetailsReturn fee)
        {
            if (fee.FeeMode == "Full Payment")
            {
                fee.FeeMode = "Full";
            }
            else if (fee.FeeMode == "Two Installment")
            {
                fee.FeeMode = "Half";
            }
            //Further payment block
            string studentID = "1";
            if (Session["New_Student_ID"].ToString() == "") { studentID = "1"; } else { studentID = Session["New_Student_ID"].ToString(); }
            DataTable dt = ExecuteMe.Select("SELECT * FROM fee_management.payment_transactions WHERE (Student_ID='" + Session["Student_RNO"] + "' OR ConvertedId='" + studentID + "') AND `Status` IN ('Pending','Success')", "Student");
            if (dt.Rows.Count <= 0)
            {
                string[] str = Session["Details"].ToString().Split('#');
                dt = ExecuteMe.Select("SELECT * FROM lms.course_campus_mapping WHERE CourseCode='" + str[3] + "' AND CampusCode='" + Session["Campus"].ToString().Split('#')[1] + "' AND AllowMainPayment=0 AND AdmissionType=(SELECT Admission_Type FROM lms.signup_student_master_temp WHERE Mode_GLAU_Rgno='" + Session["Student_RNO"].ToString() + "')", "Student");
                if (dt.Rows.Count > 0)
                {
                    return Content("Sorry! The payment process is temporarily on hold. Please contact the Admission Cell or Help Desk for further assistance.");
                }
            }
            Session["Redirect"] = "New Admission Fee Payment#NewAdmission#SinglePageStep2#"+ Session["Student_RNO"].ToString();
            string ss = AddRecord(fee.FeeType, fee.FeeSession, fee.TotalAmount, fee.FeeAmmount, fee.Security, fee.FeeMode, fee.Category, fee.AlumniFee, fee.ExamSummer, fee.AnyOther, Session["Details"].ToString().Split('#')[2], fee.Fine, "", fee.Misc,fee.OprType);
            return Content(ss);
        }


        public string AddRecord(string FeeFor, string Ses, string tot, string tut, string sec, string pmode, string cat, string alumni, string t6, string t7, string nextsem, string fine, string senbch, string t8, string OprType)
        {
            int b = HttpContext.Session.Count;
            string a = HttpContext.Session["AddType"].ToString();
            try
            {
                if (senbch != "")
                {
                    senbch = "$" + senbch;
                }
                {
                    string query = "SELECT Tag,Site from siteurls where Type='Tags' And Tag='Secure Payment' order by Tag";
                    DataTable dt = ExecuteMe.Select(query, "Student");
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
                            DataTable dtFinalHost = ExecuteMe.Select("SELECT PaymentGroupNo,HostelGroupNo FROM gla_student_management.hostel_name WHERE `Name`='" + cat.Split('#')[0] + "' And IFNULL(PaymentGroupNo,'0')!='0'", "Student");
                            if (dtFinalHost.Rows.Count > 0)
                                strOtherParam = "OtherLinkedMode@Unique Grouping|OtherUniqueNo@" + dtFinalHost.Rows[0]["HostelGroupNo"].ToString() + "|OtherSubUniqueNo@-1|OtherUniqueNoText@" + cat.Split('#')[0] + "|PaymentGroupNo@" + dtFinalHost.Rows[0]["PaymentGroupNo"].ToString();
                            cat = cat.Split('#')[1];
                        }

                        /*Use Fine->Misc+Fine, Remarks->New String, Also Add New Column Value Affected One, Replace Other With Account Type*/

                        if (Ses == "")
                        {
                            DataTable dt1 = ExecuteMe.Select("Select " + FeeFor + " from fee_management.current_fee_session where AdmissionSubSession='" + Session["AdmissionSubSession"].ToString() + "' and CampusCode='"+ Session["Campus"].ToString().Split('#')[1] + "'", "Student");
                            if (dt1.Rows.Count > 0)
                                Ses = dt1.Rows[0][0].ToString();
                        }                      

                        int total = Convert.ToInt32(tut) + Convert.ToInt32(sec) + Convert.ToInt32(fine) + Convert.ToInt32(alumni) + Convert.ToInt32(t6) + Convert.ToInt32(t7);
                        if (Convert.ToInt32(tot) == total)
                        {
                            string sid = "";
                            if (Session["AddType"].ToString() == "New") sid = Session["Student_RNO"].ToString();
                            else
                            {
                                sid = Session["Student_ID"].ToString();
                            }
                            string clubvalue = Session["AddType"].ToString() + "$" + nextsem + senbch + "|" + sid + "|" + FeeFor + "|" + Ses + "|" + tot + "|" + tut + "|" + sec + "|" + fine + "|Late Reg Fine" + tranremark + "|" + pmode + "|" + cat + "|" + sid + "|" + alumni + "|" + t6 + "|" + t7;


                            if (OprType == "GenLink" && System.Web.HttpContext.Current.Session["Employee_ID"] != null)
                            {
                                string maxid = Export.GetMaxPaymentLinkId();
                                int LinkDays = Export.GetPaymentLinkDays();
                                string shortURL = Export.ShrinkURL(Export.GetPaymentLoginPage() + "?MyRequest=" + Export.EncryptWithKey(maxid, "GLAPAYMENTLINK"));

                                ExecuteMe.DeleteInsertUpdate("INSERT INTo  `payment_link_master` (id,Student_ID,Category,Purpose,`Host`,`Data`,OtherData,ShortLink,`From`,Till,`Status`,CreatedOn,CreatedBy,CreatedFrom,Amount,RollOrReg) VALUES ('" + maxid + "','" + sid + "','" + FeeFor + "','Fee Payment','" + dt.Rows[0][1].ToString() + "','" + clubvalue + "','" + strOtherParam + "','" + shortURL + "',NOW(),DATE_ADD(NOW(),INTERVAL " + LinkDays + " DAY),'Pending',NOW(),'" + (System.Web.HttpContext.Current.Session["Employee_ID"].ToString()) + "','" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + total + "','" + System.Web.HttpContext.Current.Session["Student_RNO"].ToString() + "');", "Student");

                                return "Ok: " + shortURL;
                            }
                            return "Ok: " + dt.Rows[0][1].ToString() + "?MyRequest=" + HttpUtility.HtmlEncode(Export.Encrypt(clubvalue) + "&OtherData=" + HttpUtility.HtmlEncode(Export.Encrypt(strOtherParam)));
                        }
                        else
                        {
                            return "Sorry! Error During Payment";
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

        public string GetAvailableSeater(string myccode, string mynextsem, string myses, string mygen)
        {
            string LastHosteller = "0";


            DataTable LastHostel = ExecuteMe.Select("SELECT * from student_hostel where Student_ID=" + Session["New_Student_ID"] + " And HostelSession='" + (((Convert.ToInt32(myses.Split('-')[0])) - 1) + "-" + ((Convert.ToInt32(myses.Split('-')[1])) - 1)) + "'", "Attendance");
            if (LastHostel.Rows.Count > 0)
            {
                LastHosteller = "1";
            }

            string seat = "";
            string query = "Select TRIM(SUBSTRING_INDEX(Tag,'-',1)) 'Course',TRIM(SUBSTRING_INDEX(Tag,'-',-1)) 'Branch',MyYear from gla_student_management.course A, gla_student_management.semtocourse B where A.`Code`=B.Course_Code And B.Semester='" + mynextsem + "' And A.`Code`=" + myccode;
            DataTable dt31 = ExecuteMe.Select(query, "Student");
            if (dt31.Rows.Count > 0)
            {
                string cond = " course='" + dt31.Rows[0][0].ToString() + "' and branch='" + dt31.Rows[0][1].ToString() + "' and year='" + dt31.Rows[0][2].ToString() + "' and htype='" + (mygen.Trim().ToUpper() == "FEMALE" ? "Girls" : "Boys") + "'";
                DataTable CourseSetting = ExecuteMe.Select("select CONCAT(CHAR(39),ctype1,CHAR(39),',',CHAR(39),ctype2,CHAR(39),',',CHAR(39),ctype3,CHAR(39),',',CHAR(39),ctype4,CHAR(39),',',CHAR(39),ctype5,CHAR(39)) as normal from course_master  where " + cond + ";", "Hostel");
                if (CourseSetting.Rows.Count > 0 && CourseSetting.Rows[0][0].ToString().Length > 0)
                {
                    cond = "";
                    DataTable GroupCond = ExecuteMe.Select("SELECT AdditionalHead,AnyGroupNo from fee_management.fee_stored where Student_ID=" + Session["New_Student_ID"] + " and FeeOf='Hostel' And `Session`='" + myses + "' And IFNULL(AnyGroupNo,0)!=0", "Attendance");
                    if (GroupCond.Rows.Count > 0)
                    {
                        cond = " and  A.hname IN (SELECT `Name` FROM gla_student_management.hostel_name WHERE HostelGroupNo =" + GroupCond.Rows[0]["AnyGroupNo"].ToString() + "  And IFNULL(PaymentGroupNo,'0')!='0' ORDER BY FIELD(Name,'" + GroupCond.Rows[0]["AnyGroupNo"].ToString() + "' ) DESC,`Name`)";
                    }
                    DataTable HostelSetting = ExecuteMe.Select("Select GROUP_CONCAT(DISTINCT CHAR(39),hname,CHAR(39)) 'Hostel' from (Select A.hname,A.GroupNo,MAX(Seat) 'Seat',SUM(occupied) 'Occupied' from hostel.hostelmaster_setting A,(Select DISTINCT hname,GroupNo from hostel.hostelmaster_setting where ((course='" + dt31.Rows[0][0].ToString() + "' or course='All') And (branch='" + dt31.Rows[0][1].ToString() + "' or branch='All') And (`year`='" + dt31.Rows[0][2].ToString() + "' or `year`='All')) And htype='" + (mygen.Trim().ToUpper() == "FEMALE" ? "Girls" : "Boys") + "'  And BookingAllowed=1 And (OnlyForHosteller=0 or OnlyForHosteller=" + LastHosteller + ")  GROUP BY hname,GroupNo ) B where A.hname=B.hname And A.GroupNo=B.GroupNo " + cond + " GROUP BY A.hname,A.GroupNo HAVING  MAX(Seat)>SUM(occupied)) A;", "Student");
                    if (HostelSetting.Rows.Count > 0 && HostelSetting.Rows[0][0].ToString().Length > 0)
                    {
                        //DataTable Final = ExecuteMe.Select("Select  CAST(GROUP_CONCAT(DISTINCT B.Type  ORDER BY FIELD(B.Type ,'Triple','Double','Single','NAC(Single)','AC(Single)')) as CHAR)  from (select DISTINCT IF(ctype='NAC' or ctype='AC',CONCAT(ctype,',',roomtype),roomtype) 'Details' from hostel.hostelmaster where ctype in (" + CourseSetting.Rows[0][0].ToString() + ") And hname in (" + HostelSetting.Rows[0][0].ToString() + ") And `Status`='Vacant' And `session`='" + myses + "') A, fee_management.seatermapping B where A.Details=B.SybType ORDER BY FIELD(B.Type ,'Triple','Double','Single','NAC(Single)','AC(Single)');", "Student");
                        DataTable Final = ExecuteMe.Select("Select  CAST(GROUP_CONCAT(DISTINCT hname,' / ',B.Type  ORDER BY hname,FIELD(B.Type ,'Triple','Double','Premium(Double)','PremiumF(Double)','Single','NAC(Single)','AC(Single)')) as CHAR)  from (select DISTINCT hname,IF(ctype='NAC' or ctype='AC' or ctype='PRM' or ctype='PRMF',CONCAT(ctype,',',roomtype),roomtype) 'Details' from hostel.hostelmaster where ctype in (" + CourseSetting.Rows[0][0].ToString() + ") And hname in (" + HostelSetting.Rows[0][0].ToString() + ") And `Status`='Vacant' And `session`='" + myses + "') A, fee_management.seatermapping B where A.Details=B.SybType ORDER BY FIELD(B.Type ,'Triple','Double','Premium(Double)','Single','NAC(Single)','AC(Single)');", "Student");
                        if (Final.Rows.Count > 0 && Final.Rows[0][0].ToString().Length > 0)
                        {
                            string[] newseat = Final.Rows[0][0].ToString().Split(',');
                            DataTable dtS = ExecuteMe.Select("SELECT `Name`,HostelSeater FROM gla_student_management.hostel_name WHERE `Name` in (" + HostelSetting.Rows[0][0].ToString() + ") And IFNULL(PaymentGroupNo,'0')!='0' ORDER BY `Name`", "Student");
                            if (dtS.Rows.Count > 0)
                            {
                                foreach (DataRow DR in dtS.Rows)
                                {
                                    string[] HostSeat = DR["HostelSeater"].ToString().Split(',');
                                    foreach (string HS in HostSeat)
                                    {
                                        if (Array.IndexOf(newseat, (DR["Name"] + " / " + HS)) >= 0)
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

        public class MyDD
        {
            public string Text { get; set; }
            public string Value { get; set; }
        }

        //Educational Details

        [HttpPost]
        public JsonResult GetCBCSSchool(DropdownTextValue dd)
        {
            string[] str = dd.Text.Split('/');
            DataTable dt = ExecuteMe.Select("SELECT CompanyName from school_management.company_master where CoreBranch is not NULL And CoreBranch='CBSE' And CompanyCountry='" + str[2] + "' And CompanyState='" + str[1] + "' And CompanyDistrict='" + str[0] + "' ORDER BY CompanyName", "Lms");
            List<string> list = new List<string>();
            foreach (DataRow item in dt.Rows)
            {
                list.Add(item["CompanyName"].ToString().Replace("'",""));
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }
        public List<ExamD> LoadEntranceSubmitted(List<ExamD> list,string regno,string studentId)
        {
            // conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            DataTable dt = ExecuteMe.Select("Select *,CONCAT(ExamType,'#',ExamName) 'Value' from lms.student_entranceexams where GLARegistrationID='" + regno + "' ORDER BY ExamType,MyOrder", "Lms");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ExamD
                    {
                        ExamDetail = dt.Rows[i]["ExamType"].ToString().Trim() + "#" + dt.Rows[i]["ExamName"].ToString().Trim(),
                        ExamType = dt.Rows[i]["ExamType"].ToString(),
                        ExamName = dt.Rows[i]["ExamName"].ToString(),
                        ExamYear = dt.Rows[i]["MyYear"].ToString(),
                        MyOrder = dt.Rows[i]["MyOrder"].ToString(),
                        ExamRank = dt.Rows[i]["MyRank"].ToString(),
                        UpDoc = dt.Rows[i]["UploadedDocument"].ToString(),
                        Url =( dt.Rows[i]["UploadedDocument"].ToString()=="1"?("http://glauniversity.in/Students/"+ dt.Rows[i]["ExamName"].ToString()+"/"+Export.GenerateEncrypterFileName(studentId) +".pdf") :"")
                    });
                }
            }
            return list;

        }

        [HttpPost]
        public JsonResult load_stream(string type)
        {
            List<object> list = new List<object>();
            List<object> list1 = new List<object>();
            List<object> list2 = new List<object>();
            List<object> list3 = new List<object>();
            List<object> list4 = new List<object>();
            string str = Session["Details"].ToString();
            DataTable dt = ExecuteMe.Select("select degree 'Text',degree 'Value',qualification_order from lms.signup_streams where qualification_order in ('10th - High School','12th - Intermediate','DIP - Diploma','UG - Under Graduate','PG - Post Graduate') ORDER BY qualification_order,degree", "Lms");
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    degree = item["Value"].ToString(),
                    qualification_order = item["qualification_order"].ToString()
                });
            }

            DataTable dt1 = ExecuteMe.Select("Select DISTINCT Board from gla_student_management.boardsanduniversity where Type='Board'  ORDER BY Board", "Lms");
            foreach (DataRow item in dt1.Rows)
            {
                list1.Add(new
                {
                    Board = item["Board"].ToString(),
                });
            }
            DataTable dt2 = ExecuteMe.Select("Select DISTINCT Board from gla_student_management.boardsanduniversity where Type='University'  ORDER BY Board", "Lms");
            foreach (DataRow item in dt2.Rows)
            {
                list2.Add(new
                {
                    Board = item["Board"].ToString(),
                });
            }
            DataTable dt3 = ExecuteMe.Select("Select NewAdmission,CAST(CONCAT(District,'/',State,'/',Country) as CHAR) 'Text',CAST(CONCAT(District,'/',State,'/',Country) as CHAR) 'Value',District from gla_student_management.stateanddistrict order by CONCAT(District,'/',State,'/',Country)", "Lms");
            foreach (DataRow item in dt3.Rows)
            {
                list3.Add(new
                {
                    School = item["Text"].ToString(),
                    IsCbcs = item["NewAdmission"],
                    Dist = item["District"].ToString(),
                });
            }
            DataTable dt4 = ExecuteMe.Select("Select CONCAT(ExamType,' : ',ExamName) 'Text',CONCAT(ExamType,'#',ExamName) 'Value' from lms.entranceexams ORDER BY ExamType,MyOrder", "Lms");
            foreach (DataRow item in dt4.Rows)
            {
                list4.Add(new
                {
                    ComPExamTxt = item["Text"].ToString(),
                    ComPExamVal = item["Value"].ToString(),
                    selected = false,
                    UpDoc = "0",
                    Url="",
                });
            }
            string minQualification= "";
            DataTable dtElegibility=ExecuteMe.Select("SELECT MinDisciText FROM lms.signup_student_eligibility WHERE GLARegNo='"+ Session["Student_RNO"].ToString() + "'", "Lms");
            if(dtElegibility.Rows.Count>0)
            {
                minQualification = dtElegibility.Rows[0]["MinDisciText"].ToString();
            }   
            return Json(new { list, list1, list2, list3, list4, str, minQualification }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ContentResult SubmitEducationDetails(SubmiTEducate user)
        {

            if (user.tenthYear == null)
            {
                user.tenthYear = "";
            }
            if (user.tenthSubjects == null)
            {
                user.tenthSubjects = "";
            }
            if (user.tenthMax == null)
            {
                user.tenthMax = "";
            }
            if (user.tenthObt == null)
            {
                user.tenthObt = "";
            }
            if (user.tenthAgre == null)
            {
                user.tenthAgre = "";
            }
            if (user.tenthAgre == null)
            {
                user.tenthAgre = "";
            }
            if (user.tenthSchoolCountry == null)
            {
                user.tenthSchoolCountry = "";
            }
            if (user.tenthSchoolState == null)
            {
                user.tenthSchoolState = "";
            }
            if (user.twelveStream == null)
            {
                user.twelveStream = "";
            }
            if (user.twelveCountry == null)
            {
                user.twelveCountry = "";
            }
            if (user.twelveState == null)
            {
                user.twelveState = "";
            }
            if (user.twelveBoard == null)
            {
                user.twelveBoard = "";
            }
            if (user.twelveYear == null)
            {
                user.twelveYear = "";
            }
            if (user.twelveSubjects == null)
            {
                user.twelveSubjects = "";
            }
            if (user.twelveMax == null)
            {
                user.twelveMax = "";
            }
            if (user.twelveObt == null)
            {
                user.twelveObt = "";
            }
            if (user.twelveSchName == null)
            {
                user.twelveSchName = "";
            }

            if (user.UGCountry == null)
            {
                user.UGCountry = "";
            }
            if (user.UGState == null)
            {
                user.UGState = "";
            }
            if (user.UGStream == null)
            {
                user.UGStream = "";
            }
            if (user.UGBoard == null)
            {
                user.UGBoard = "";
            }
            if (user.UGYear == null)
            {
                user.UGYear = "";
            }
            if (user.UGSubjects == null)
            {
                user.UGSubjects = "";
            }
            if (user.UGMax == null)
            {
                user.UGMax = "";
            }
            if (user.UGObt == null)
            {
                user.UGObt = "";
            }
            if (user.UGSchName == null)
            {
                user.UGSchName = "";
            }

            if (user.PGStream == null)
            {
                user.PGStream = "";
            }
            if (user.PGBoard == null)
            {
                user.PGBoard = "";
            }
            if (user.PGYear == null)
            {
                user.PGYear = "";
            }
            if (user.PGSubjects == null)
            {
                user.PGSubjects = "";
            }
            if (user.PGMax == null)
            {
                user.PGMax = "";
            }
            if (user.PGObt == null)
            {
                user.PGObt = "";
            }
            if (user.PGSchName == null)
            {
                user.PGSchName = "";
            }
            if (user.PGCountry == null)
            {
                user.PGCountry = "";
            }
            if (user.PGState == null)
            {
                user.PGState = "";
            }

            if (user.Physics == null)
            {
                user.Physics = "";
            }
            if (user.Chemistry == null)
            {
                user.Chemistry = "";
            }
            if (user.English == null)
            {
                user.English = "";
            }
            if (user.PCM == null)
            {
                user.PCM = "";
            }
            if (user.Other == null)
            {
                user.Other = "";
            }
            if (user.OverAll == null)
            {
                user.OverAll = "";
            }
            if (user.Math == null) {user.Math = "";}
            if (user.tenthAgre == null) user.tenthAgre = "";
            if (user.twelveAgre == null) user.twelveAgre = "";
            if (user.UGAgre == null) user.UGAgre = "";
            if (user.PGAgre == null) user.PGAgre = "";
            user.tenthSchool = user.tenthSchool + "/" + user.tenthSchoolState + "/" + user.tenthSchoolCountry;
            if (user.twelveSchool != "") { user.twelveSchool = user.twelveSchool + "/" + user.twelveState + "/" + user.twelveCountry; }
            if (user.UGSchool != "") { user.UGSchool = user.UGSchool + "/" + user.UGState + "/" + user.UGCountry; }
            if (user.PGSchool != "") { user.PGSchool = user.PGSchool + "/" + user.PGState + "/" + user.UGCountry; }
            //  try
            //  {
            if (true)
            {
                string query = "";
                string query1 = "";

                string extraCond = "";


                string Student_Rno = Session["Student_RNO"].ToString();
                query1 += "update student_master_temp set ";
                query1 += "High_RNo='" + user.tenthRno + "',Inter_RNo='" + user.twelveRno + "',Grad_RNo='" + user.UGRno + "',PG_RNo='" + user.PGRno + "',High_Stream ='" + user.tenthStream.Trim() + "',High_Board ='" + user.tenthBoard.Trim() + "',High_Year ='" + user.tenthYear.Trim() + "',High_Subjects ='" + user.tenthSubjects.Trim().Replace("'", "`") + "',High_Max_Marks ='" + user.tenthMax.Trim() + "',High_Marks_Obt ='" + user.tenthObt.Trim() + "',High_School='" + user.tenthSchName.Trim().ToUpper().Replace("'","`") + "',High_City='" + user.tenthSchool.Replace("'", "`") + "',High_Per = '" + user.tenthAgre.Trim() + "',";
                query1 += "Inter_Stream ='" + user.twelveStream.Trim() + "',Inter_Board ='" + user.twelveBoard.Trim() + "',Inter_Year ='" + user.twelveYear.Trim() + "',Inter_Subjects ='" + user.twelveSubjects.Trim().Replace("'", "`") + "',Inter_Max_Marks ='" + user.twelveMax.Trim() + "',Inter_Marks_Obt ='" + user.twelveObt.Trim() + "',Inter_School='" + user.twelveSchName.Trim().ToUpper().Replace("'","`") + "',Inter_City='" + user.twelveSchool + "',Inter_Per = '" + user.twelveAgre.Trim() + "',";
                query = query + "Grad_Stream ='" + user.UGStream.Trim() + "',Grad_Board ='" + user.UGBoard.Trim() + "',Grad_Year ='" + user.UGYear.Trim() + "',Grad_Subjects ='" + user.UGSubjects.Trim().Replace("'", "`") + "',Grad_Max_Marks ='" + user.UGMax.Trim() + "',Grad_Marks_Obt ='" + user.UGObt.Trim() + "',Grad_School='" + user.UGSchName.Trim().ToUpper().Replace("'","`") + "',Grad_City='" + user.UGSchool + "',Grad_Per = '" + user.UGAgre.Trim() + "',";
                query = query + "PG_Stream ='" + user.PGStream.Trim() + "',PG_Board ='" + user.PGBoard.Trim() + "',PG_Year ='" + user.PGYear.Trim() + "',PG_Subjects ='" + user.PGSubjects.Trim().Replace("'", "`") + "',PG_Max_Marks ='" + user.PGMax.Trim() + "',PG_Marks_Obt ='" + user.PGObt.Trim() + "',PG_School='" + user.PGSchName.Trim().ToUpper().Replace("'","`") + "',PG_City='" + user.PGSchool + "',PG_Per = '" + user.PGAgre.Trim() + "',";
                query1 += "For_Btech_Physics_Marks='" + user.Physics.Trim() + "',For_Btech_Chemistry_Marks='" + user.Chemistry.Trim() + "',For_Btech_Maths_Marks='" + user.Math.Trim() + "',For_Btech_English_Marks='" + user.English.Trim() + "',For_Btech_Other_Marks='" + user.Other.Trim() + "',For_Btech_Over_Per='" + user.OverAll.Trim() + "',";

                int p, c, mths;
                bool chk1 = int.TryParse(user.Physics.Trim(), out p);
                bool chk2 = int.TryParse(user.Chemistry.Trim(), out c);
                bool chk3 = int.TryParse(user.Math.Trim(), out mths);
                if (chk1 == true && chk2 == true && chk3 == true)
                {
                    //query1 = query1 + "For_Btech_PCM_Per='" + Math.Round((double)(p + c + mths) / 3, 2).ToString() + "',";
                    query1 = query1 + "For_Btech_PCM_Per='" + user.PCM + "',";
                }
                else
                {
                    query1 = query1 + "For_Btech_PCM_Per='',";
                }

                query1 = query1 + "Educational_Last=now(),Educational_Status='Pending'";
                query = query1 + "where Mode_GLAU_Rgno = '" + Student_Rno + "'";
                ExecuteMe.DeleteInsertUpdate(query, "Lms");
            }
            if (Session["MyType"].ToString() == "FMS" || (Session["HideMenu"] != null && Session["HideMenu"].ToString() == "Yes"))
            {
                string query = "update gla_student_management.student_master_temp set ";
                query += "High_RNo='" + user.tenthRno + "',Inter_RNo='" + user.twelveRno + "',Grad_RNo='" + user.UGRno + "',PG_RNo='" + user.PGRno + "',High_Stream ='" + user.tenthStream.Trim() + "',High_Board ='" + user.tenthBoard.Trim() + "',High_Year ='" + user.tenthYear.Trim() + "',High_Subjects ='" + user.tenthSubjects.Trim().Replace("'", "`") + "',High_Max_Marks ='" + user.tenthMax.Trim() + "',High_Marks_Obt ='" + user.tenthObt.Trim() + "',High_School='" + user.tenthSchName.Trim().ToUpper().Replace("'","`") + "',High_City='" + user.tenthSchool + "',High_Per = '" + user.tenthAgre.Trim() + "',";
                query += "Inter_Stream ='" + user.twelveStream.Trim() + "',Inter_Board ='" + user.twelveBoard.Trim() + "',Inter_Year ='" + user.twelveYear.Trim() + "',Inter_Subjects ='" + user.twelveSubjects.Trim().Replace("'", "`") + "',Inter_Max_Marks ='" + user.twelveMax.Trim() + "',Inter_Marks_Obt ='" + user.twelveObt.Trim() + "',Inter_School='" + user.twelveSchName.Trim().ToUpper().Replace("'", "`") + "',Inter_City='" + user.twelveSchool + "',Inter_Per = '" + user.twelveAgre.Trim() + "',";
                query = query + "Grad_Stream ='" + user.UGStream.Trim() + "',Grad_Board ='" + user.UGBoard.Trim() + "',Grad_Year ='" + user.UGYear.Trim() + "',Grad_Subjects ='" + user.UGSubjects.Trim().Replace("'", "`") + "',Grad_Max_Marks ='" + user.UGMax.Trim() + "',Grad_Marks_Obt ='" + user.UGObt.Trim() + "',Grad_School='" + user.UGSchName.Trim().ToUpper().Replace("'", "`") + "',Grad_City='" + user.UGSchool + "',Grad_Per = '" + user.UGAgre.Trim() + "',";
                query = query + "PG_Stream ='" + user.PGStream.Trim() + "',PG_Board ='" + user.PGBoard.Trim() + "',PG_Year ='" + user.PGYear.Trim() + "',PG_Subjects ='" + user.PGSubjects.Trim().Replace("'", "`") + "',PG_Max_Marks ='" + user.PGMax.Trim() + "',PG_Marks_Obt ='" + user.PGObt.Trim() + "',PG_School='" + user.PGSchName.Trim().ToUpper().Replace("'","") + "',PG_City='" + user.PGSchool + "',PG_Per = '" + user.PGAgre.Trim() + "',";
                query += "For_Btech_Physics_Marks='" + user.Physics.Trim() + "',For_Btech_Chemistry_Marks='" + user.Chemistry.Trim() + "',For_Btech_Maths_Marks='" + user.Math.Trim() + "',For_Btech_English_Marks='" + user.English.Trim() + "',For_Btech_Other_Marks='" + user.Other.Trim() + "',For_Btech_Over_Per='" + user.OverAll.Trim() + "',";

                int p, c, mths;
                bool chk1 = int.TryParse(user.Physics.Trim(), out p);
                bool chk2 = int.TryParse(user.Chemistry.Trim(), out c);
                bool chk3 = int.TryParse(user.Math.Trim(), out mths);
                if (chk1 == true && chk2 == true && chk3 == true)
                {
                    //query = query + "For_Btech_PCM_Per='" + Math.Round((double)(p + c + mths) / 3, 2).ToString() + "'";
                    query = query + "For_Btech_PCM_Per='" + user.PCM + "'";
                }
                else
                {
                    query = query + "For_Btech_PCM_Per=''";
                }
                query = query + " where New_Student_ID = '" + Session["Student_ID"] + "'";
                ExecuteMe.DeleteInsertUpdate(query, "Attendance");
                {
                    ExecuteMe.DeleteInsertUpdate(query.Replace("gla_student_management.student_master_temp", "student_master").Replace("New_Student_ID", "Student_ID"), "Student");
                }

            }
            if (user.Examdetails != null && user.Examdetails.Count > 0)
            {
                string Student_Rno = Session["Student_RNO"].ToString();
                ExecuteMe.DeleteInsertUpdate("delete from lms.student_entranceexams where GLARegistrationID = '" + Student_Rno + "'", "Lms");
                {
                    string ins = "insert into lms.student_entranceexams (GLARegistrationID,ExamType,ExamName,MyOrder,MyYear,MyRank,LastUpdatedOn,UploadedDocument) values ";
                    for (int s = 0; s < user.Examdetails.Count; s++)
                    {
                        ins = ins + "('" + Student_Rno + "','" + user.Examdetails[s].ExamType + "','" + user.Examdetails[s].ExamName + "',0,'" + user.Examdetails[s].ExamYear + "','" + user.Examdetails[s].ExamRank + "',now(),'"+ ((user.Examdetails[s].UpDoc==null)?"0": user.Examdetails[s].UpDoc) + "'),";
                    }
                    ExecuteMe.DeleteInsertUpdate(ins.Substring(0, ins.Length - 1), "Lms");
                }
            }

            if (user.SemD != null && user.SemD.Count > 0)
            {
                string Student_Rno = Session["Student_RNO"].ToString();
                ExecuteMe.DeleteInsertUpdate("delete from lms.student_graduationdetails where GLARegistrationID='" + Student_Rno + "'", "Lms");
                {
                    string ins = "insert into lms.student_graduationdetails (GLARegistrationID,ExamType,ExamSem,MyOrder,MaxM,ObtM,PerM,LastUpdatedOn) values ";
                    for (int s = 0; s < user.SemD.Count; s++)
                    {
                        double pr = Math.Round(Convert.ToDouble(user.SemD[s].Obt) / Convert.ToDouble(user.SemD[s].Max) * 100, 2);
                        ins = ins + "('" + Student_Rno + "','" + user.SemD[s].Category + "','" + user.SemD[s].Sem + "','" + (s + 1) + "','" + user.SemD[s].Max + "','" + user.SemD[s].Obt + "','" + pr + "',now()),";

                    }

                    ExecuteMe.DeleteInsertUpdate(ins.Substring(0, ins.Length - 1), "Lms");
                }
                if (Session["MyType"].ToString() == "FMS" || (Session["HideMenu"]!=null && Session["HideMenu"].ToString() == "Yes"))
                {
                    Export.Graducation_Marksheet(Session["Student_ID"].ToString(), Session["Details"].ToString().Split('#')[3], System.Web.HttpContext.Current.Session["AddSession"].ToString(), Student_Rno);
                }
            }

            //Code For Restrict To Update Online Student Details
            if (Session["HideMenu"]!=null && Session["HideMenu"].ToString() == "Yes" && Session["AddType"]?.ToString() != "Old")
            {
                Session["HideMenu"] = "No";

                ExecuteMe.DeleteInsertUpdate("INSERT INTO `restrict_to_update_details` (GLARegNo,UpdatedFrom,UpdatedOn) VALUES ('" + Session["Student_RNO"].ToString() + "','" + Request.UserHostAddress + "',NOW());", "Lms");

                return Content("Ok:/NewAdmission/SinglePageStep2?step=1");
            }
            return Content("Educational Details Saved Successfullly");
        }

        [HttpPost]
        public JsonResult Load_ProfileDetails()
        {
            List<SubmiTEducate> list2 = new List<SubmiTEducate>();
            List<ExamD> list3 = new List<ExamD>();
            if (Session["New_Student_ID"].ToString() != "")
            {
                load_profile_from_fms(list2, Session["Student_RNO"].ToString(), Session["New_Student_ID"].ToString(), Session["AddSession"].ToString(), "LMS");
            }
            else
            {
                load_profile_from_lms(list2);
            }

            LoadEntranceSubmitted(list3, Session["Student_RNO"].ToString(), Session["New_Student_ID"].ToString());
            List<SemDetails> exList = new List<SemDetails>();
            DataTable dt = ExecuteMe.Select("SELECT ExamType,ExamSem,MaxM,ObtM FROM student_graduationdetails WHERE GLARegistrationID='" + Session["Student_RNO"] + "' ORDER BY MyOrder", "Lms");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                exList.Add(new SemDetails
                {
                    Category = dt.Rows[i]["ExamType"].ToString(),
                    Sem = dt.Rows[i]["ExamSem"].ToString(),
                    Max = dt.Rows[i]["MaxM"].ToString(),
                    Obt = dt.Rows[i]["ObtM"].ToString(),
                });
            }

            DataTable dtC = ExecuteMe.Select("SELECT DISTINCT Country FROM signup_admission_office ORDER BY Country", "Lms");
            List<object> csd = new List<object>();
            foreach (DataRow item in dtC.Rows)
            {
                csd.Add(new
                {
                    Country = item["Country"],
                });
            }

            return Json(new { list2, list3, exList, csd }, JsonRequestBehavior.AllowGet);
        }
        protected List<SubmiTEducate> load_profile_from_lms(List<SubmiTEducate> list)
        {

            DataTable dt = ExecuteMe.Select("Select *, DATE_FORMAT(DOB, '%m/%d/%Y') as 'DOB_Disp', New_Student_ID, DATE_FORMAT(Academic_Last, '%d %b') 'Acad_Last', DATE_FORMAT(Resident_Last, '%d %b') 'Resi_Last', DATE_FORMAT(Educational_Last, '%d %b') 'Edu_Last' from lms.student_master_temp where Mode_GLAU_Rgno = '" + Session["Student_RNO"] + "' And Session = '" + Session["AddSession"] + "'", "Lms");

            if (dt.Rows[0]["Branch"].ToString().Trim().Length > 3)
            {
                string st1 = dt.Rows[0]["Course"].ToString() + " : " + dt.Rows[0]["Branch"].ToString() + " [ " + dt.Rows[0]["Nature_Prog"].ToString() + " ]";
            }
            else
            {
                string st2 = dt.Rows[0]["Course"].ToString() + " [ " + dt.Rows[0]["Nature_Prog"].ToString() + " ]";
            }
            string session = dt.Rows[0]["Session"].ToString();
            string semester = dt.Rows[0]["Semester"].ToString();
            string leteral = dt.Rows[0]["Semester"].ToString() == "III" ? "Lateral" : "Regular";
            string adofc = dt.Rows[0]["Admission_Office"].ToString();
            string GlauRno = dt.Rows[0]["Mode_GLAU_Rgno"].ToString();
            string adType = dt.Rows[0]["Admission_Type"].ToString();
            string NewStdId = dt.Rows[0]["New_Student_ID"].ToString();

            string Course = dt.Rows[0]["Course"].ToString();
            // List<SubmiTEducate> list = new List<SubmiTEducate>();
            list.Add(new SubmiTEducate
            {
                tenthBoard = dt.Rows[0]["High_Board"].ToString(),
                tenthYear = dt.Rows[0]["High_Year"].ToString(),
                tenthSubjects = dt.Rows[0]["High_Subjects"].ToString(),
                tenthMax = dt.Rows[0]["High_Max_Marks"].ToString(),
                tenthObt = dt.Rows[0]["High_Marks_Obt"].ToString(),
                tenthAgre = dt.Rows[0]["High_Per"].ToString().Replace("NaN", ""),
                twelveBoard = dt.Rows[0]["Inter_Board"].ToString(),
                twelveYear = dt.Rows[0]["Inter_Year"].ToString(),
                twelveSubjects = dt.Rows[0]["Inter_Subjects"].ToString(),
                twelveMax = dt.Rows[0]["Inter_Max_Marks"].ToString(),
                twelveObt = dt.Rows[0]["Inter_Marks_Obt"].ToString(),
                twelveAgre = dt.Rows[0]["Inter_Per"].ToString().Replace("NaN", ""),
                UGBoard = dt.Rows[0]["Grad_Board"].ToString(),
                UGYear = dt.Rows[0]["Grad_Year"].ToString(),
                UGSubjects = dt.Rows[0]["Grad_Subjects"].ToString(),
                UGMax = dt.Rows[0]["Grad_Max_Marks"].ToString(),
                UGObt = dt.Rows[0]["Grad_Marks_Obt"].ToString(),
                UGAgre = dt.Rows[0]["Grad_Per"].ToString().Replace("NaN", ""),
                PGBoard = dt.Rows[0]["PG_Board"].ToString(),
                PGYear = dt.Rows[0]["PG_Year"].ToString(),
                PGSubjects = dt.Rows[0]["PG_Subjects"].ToString(),
                PGMax = dt.Rows[0]["PG_Max_Marks"].ToString(),
                PGObt = dt.Rows[0]["PG_Marks_Obt"].ToString(),
                PGAgre = dt.Rows[0]["PG_Per"].ToString().Replace("NaN", ""),
                Physics = dt.Rows[0]["For_Btech_Physics_Marks"].ToString(),
                Chemistry = dt.Rows[0]["For_Btech_Chemistry_Marks"].ToString(),
                Math = dt.Rows[0]["For_Btech_Maths_Marks"].ToString(),
                English = dt.Rows[0]["For_Btech_English_Marks"].ToString(),
                Other = dt.Rows[0]["For_Btech_Other_Marks"].ToString(),
                PCM = dt.Rows[0]["For_Btech_PCM_Per"].ToString(),
                OverAll = dt.Rows[0]["For_Btech_Over_Per"].ToString().Replace("NaN", ""),
                tenthSchName = dt.Rows[0]["High_School"].ToString().Trim(),
                twelveSchName = dt.Rows[0]["Inter_School"].ToString().Trim(),
                UGSchName = dt.Rows[0]["Grad_School"].ToString().Trim(),
                PGSchName = dt.Rows[0]["PG_School"].ToString().Trim(),
                tenthSchool = dt.Rows[0]["High_City"].ToString(),
                twelveSchool = dt.Rows[0]["Inter_City"].ToString(),
                UGSchool = dt.Rows[0]["Grad_City"].ToString(),
                PGSchool = dt.Rows[0]["PG_City"].ToString(),
                tenthStream = dt.Rows[0]["High_Stream"].ToString(),
                twelveStream = dt.Rows[0]["Inter_Stream"].ToString(),
                UGStream = dt.Rows[0]["Grad_Stream"].ToString(),
                PGStream = dt.Rows[0]["PG_Stream"].ToString(),
                tenthRno = dt.Rows[0]["High_RNo"].ToString(),
                twelveRno = dt.Rows[0]["Inter_RNo"].ToString(),
                UGRno = dt.Rows[0]["Grad_RNo"].ToString(),
                PGRno = dt.Rows[0]["PG_RNo"].ToString(),
            });



            string per = "blankstar", edu = "blankstar", res = "blankstar";
            if (dt.Rows[0]["Acad_Last"].ToString().Length > 0)
            {
                per = "shiningstar";
            }
            if (dt.Rows[0]["Edu_Last"].ToString().Length > 0)
            {
                edu = "shiningstar";
            }
            if (dt.Rows[0]["Resi_Last"].ToString().Length > 0)
            {
                res = "shiningstar";
            }
            // edu_last_update.Text = "shiningstar";

            if (NewStdId.Length > 0)
            {
                DataTable dt11 = ExecuteMe.Select("Select Student_ID,File_No from lms.student_master_temp where New_Student_ID='" + NewStdId + "'", "Lms");

                if (dt11.Rows.Count > 0)
                {
                    string fileNo = dt11.Rows[0][0].ToString() + "_" + dt11.Rows[0][1].ToString();
                }
            }
            return list;
        }

        public List<SubmiTEducate> load_profile_from_fms(List<SubmiTEducate> list,string regNo,string studentId,string AddSession,string callFrom)
        {
            if (TempData["step"] != null && callFrom == "LMS")
            {
                if (Convert.ToInt32(TempData.Peek("step").ToString()) < 2) { return list; }
            }
            string query = "Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID from gla_student_management.student_master_temp where Mode_GLAU_Rgno='" + regNo + "' And Session='" + AddSession + "'";

            string extraCond = "";

            if(studentId!="" && !regNo.ToUpper().Contains("GLA"))
            {
                extraCond = " OR New_Student_ID='" + studentId + "'";
            }

            DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID from gla_student_management.student_master_temp where (Mode_GLAU_Rgno='" + regNo + "' " + extraCond + ") And Session='" + AddSession + "'", "Lms");
            if (dt.Rows[0]["Branch"].ToString().Trim().Length > 3)
            {
                string st1 = dt.Rows[0]["Course"].ToString() + " : " + dt.Rows[0]["Branch"].ToString() + " [ " + dt.Rows[0]["Nature_Prog"].ToString() + " ]";
            }
            else
            {
                string st2 = dt.Rows[0]["Course"].ToString() + " [ " + dt.Rows[0]["Nature_Prog"].ToString() + " ]";
            }
            string session = dt.Rows[0]["Session"].ToString();
            string semester = dt.Rows[0]["Semester"].ToString();
            string leteral = dt.Rows[0]["Semester"].ToString() == "III" ? "Lateral" : "Regular";
            string adofc = "No Office";
            string adType = "Regular";
            DataTable AdOff = ExecuteMe.Select("SELECT Admission_Office,Col1 from gla_student_management.student_admission_extra_details where Student_ID='" + studentId + "'", "Attendance");
            if (AdOff.Rows.Count > 0)
            {
                adofc = AdOff.Rows[0]["Admission_Office"].ToString();
                adType = AdOff.Rows[0]["Col1"].ToString();
            }

            string GlauRno = dt.Rows[0]["Mode_GLAU_Rgno"].ToString();
            string NewStdId = dt.Rows[0]["New_Student_ID"].ToString();




            string Course = dt.Rows[0]["Course"].ToString();
            // List<SubmiTEducate> list = new List<SubmiTEducate>();
            list.Add(new SubmiTEducate
            {
                tenthBoard = dt.Rows[0]["High_Board"].ToString(),
                tenthYear = dt.Rows[0]["High_Year"].ToString(),
                tenthSubjects = dt.Rows[0]["High_Subjects"].ToString(),
                tenthMax = dt.Rows[0]["High_Max_Marks"].ToString(),
                tenthObt = dt.Rows[0]["High_Marks_Obt"].ToString(),
                tenthAgre = dt.Rows[0]["High_Per"].ToString().Replace("NaN", ""),
                twelveBoard = dt.Rows[0]["Inter_Board"].ToString(),
                twelveYear = dt.Rows[0]["Inter_Year"].ToString(),
                twelveSubjects = dt.Rows[0]["Inter_Subjects"].ToString(),
                twelveMax = dt.Rows[0]["Inter_Max_Marks"].ToString(),
                twelveObt = dt.Rows[0]["Inter_Marks_Obt"].ToString(),
                twelveAgre = dt.Rows[0]["Inter_Per"].ToString().Replace("NaN", ""),
                UGBoard = dt.Rows[0]["Grad_Board"].ToString(),
                UGYear = dt.Rows[0]["Grad_Year"].ToString(),
                UGSubjects = dt.Rows[0]["Grad_Subjects"].ToString(),
                UGMax = dt.Rows[0]["Grad_Max_Marks"].ToString(),
                UGObt = dt.Rows[0]["Grad_Marks_Obt"].ToString(),
                UGAgre = dt.Rows[0]["Grad_Per"].ToString().Replace("NaN", ""),
                PGBoard = dt.Rows[0]["PG_Board"].ToString(),
                PGYear = dt.Rows[0]["PG_Year"].ToString(),
                PGSubjects = dt.Rows[0]["PG_Subjects"].ToString(),
                PGMax = dt.Rows[0]["PG_Max_Marks"].ToString(),
                PGObt = dt.Rows[0]["PG_Marks_Obt"].ToString(),
                PGAgre = dt.Rows[0]["PG_Per"].ToString().Replace("NaN", ""),
                Physics = dt.Rows[0]["For_Btech_Physics_Marks"].ToString(),
                Chemistry = dt.Rows[0]["For_Btech_Chemistry_Marks"].ToString(),
                Math = dt.Rows[0]["For_Btech_Maths_Marks"].ToString(),
                English = dt.Rows[0]["For_Btech_English_Marks"].ToString(),
                Other = dt.Rows[0]["For_Btech_Other_Marks"].ToString(),
                PCM = dt.Rows[0]["For_Btech_PCM_Per"].ToString(),
                OverAll = dt.Rows[0]["For_Btech_Over_Per"].ToString().Replace("NaN", ""),
                tenthSchName = dt.Rows[0]["High_School"].ToString().Trim(),
                twelveSchName = dt.Rows[0]["Inter_School"].ToString().Trim(),
                UGSchName = dt.Rows[0]["Grad_School"].ToString().Trim(),
                PGSchName = dt.Rows[0]["PG_School"].ToString().Trim(),
                tenthSchool = dt.Rows[0]["High_City"].ToString(),
                twelveSchool = dt.Rows[0]["Inter_City"].ToString(),
                UGSchool = dt.Rows[0]["Grad_City"].ToString(),
                PGSchool = dt.Rows[0]["PG_City"].ToString(),
                tenthStream = dt.Rows[0]["High_Stream"].ToString(),
                twelveStream = dt.Rows[0]["Inter_Stream"].ToString(),
                UGStream = dt.Rows[0]["Grad_Stream"].ToString(),
                PGStream = dt.Rows[0]["PG_Stream"].ToString(),
                tenthRno = dt.Rows[0]["High_RNo"].ToString(),
                twelveRno = dt.Rows[0]["Inter_RNo"].ToString(),
                UGRno = dt.Rows[0]["Grad_RNo"].ToString(),
                PGRno = dt.Rows[0]["PG_RNo"].ToString(),
                Category = dt.Rows[0]["Category"].ToString(),
            });
            string per = "shiningstar", edu = "shiningstar", res = "shiningstar";
            //edu_last_update.Text = edu;
            //if (Label40.Text != "")
            //{
            //    //Panel5.Enabled = false;
            //}

            //conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            //DataTable dt_=ExecuteMe.Select("Select * from gla_student_management.student_admission_extra_details where Student_ID='" + NewStdId + "'","Lms");

            //string AdOfc = dt_.Rows[0]["Admission_Office"].ToString();
            //string AdType= dt_.Rows[0]["Admission_type"].ToString();
            //if (NewStdId.Length > 0)
            //{
            //    DataTable dt11=ExecuteMe.Select("Select Student_ID,File_No from gla_student_management.student_master_temp where New_Student_ID='" + NewStdId + "'", "Lms");
            //    if (dt11.Rows.Count > 0)
            //    {
            //      string   myfileno = dt11.Rows[0][0].ToString() + "_" + dt11.Rows[0][1].ToString();
            //    }
            //}
            return list;
        }
        //End Of Educational Details

        [HttpPost]
        public ActionResult GetState(Country cc)
        {
            List<string> state = new List<string>();
            DataTable dt = GetCountryStateDistrict(cc.Countr, "", "State");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                state.Add(dt.Rows[i]["State"].ToString());
            }
            return Json(state, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult GetDistrict(Country cc)
        {
            List<string> dist = new List<string>();
            DataTable dt = GetCountryStateDistrict(cc.Countr, cc.State, "District");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dist.Add(dt.Rows[i]["District"].ToString());
            }
            return Json(dist, JsonRequestBehavior.DenyGet);
        }
        public static DataTable GetCountryStateDistrict(string Country, string State, string Get)
        {
            string cond = "";
            if (Get == "State")
            {
                cond = cond + " And Country='" + Country + "'";
            }
            if (Get == "District")
            {
                cond = cond + " And Country='" + Country + "' And State='" + State + "'";
            }
            string qry = "Select Distinct " + Get + " from gla_student_management.stateanddistrict where True " + cond + " Order By " + Get;

            DataTable dt = ExecuteMe.Select(qry, "Lms");

            return dt;
        }

        //End Step 2 Code

        public ActionResult UploadDocument()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["Menu"] = Export.GetMenu("New").ToList();
                Session["Doc_ID"] = "";
                if (Session["New_Student_ID"].ToString() != "")
                {
                    CheckDocID(Session["New_Student_ID"].ToString());
                }
                return View();
            }
        }

        [HttpPost]
        public JsonResult GetRejectedDocument()
        {
            DataTable dt = ExecuteMe.Select("SELECT DocumentName 'DOCNAME',DATE_FORMAT(UploadedOn,'%d.%m.%Y %h:%i %p') 'UPLOADON',DATE_FORMAT(IF(ApprovedType='Rejected',ApprovedOn,LockOn),'%d.%m.%Y %h:%i %p') 'ROn',IF(ApprovedType='Rejected',AComment,LComment) as AComment from lms.student_documents where `Status`='Rejected' And New_Student_ID='" + Session["New_Student_ID"] + "' ORDER BY IF(ApprovedType='Rejected',ApprovedOn,LockOn) DESC,DocumentName", "Lms");
            List<RejectDoc> list = new List<RejectDoc>();
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new RejectDoc
                {
                    Name = item["DOCNAME"].ToString(),
                    Uon = item["UPLOADON"].ToString(),
                    Ron = item["ROn"].ToString(),
                    Comment = item["AComment"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetAllDocument()
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            DataTable dtMinQqal = ExecuteMe.Select("SELECT MinQualNum,MinQualText FROM signup_student_eligibility WHERE GLARegNo='" + Session["Student_RNO"].ToString() + "';", "Lms");
            string tcMirg = "";
            List<string> highlight = new List<string>();
            highlight.Add("Transfer Certificate");
            highlight.Add("Migration");
            highlight.Add("Affidavid-A");
            highlight.Add("Affidavid-B");
            switch (Convert.ToInt32(dtMinQqal.Rows[0]["MinQualNum"]))
            {
                case 1:
                    highlight.Add("10th Marksheet");
                    highlight.Add("10th Certificate");
                    tcMirg = "Transfer Certificate";
                    break;
                case 2:
                    highlight.Add("12th/Diploma Marksheet");
                    highlight.Add("12th/Diploma Certificate");
                    tcMirg = "Transfer Certificate";
                    break;
                case 3:
                    highlight.Add("Graduation Marksheet (Final)");
                    tcMirg = "Migration";
                    break;
                case 4:
                    highlight.Add("Post-Graduation Marksheet (Final)");
                    tcMirg = "Migration";
                    break;
            }


            string[] DisableOptions = { "TC", "CHAR_CERT", "AFF_A", "AFF_B", "UNDERTAKING", "MED_CERT", "GAP_CERT", "CAST_CERT", "OTHER", "PHOTO", "FORM", "UUID" };

            string[] docs_text = { "10th Marksheet", "10th Certificate", "12th/Diploma Marksheet", "12th/Diploma Certificate", "Graduation Marksheet (Final)", "Post-Graduation Marksheet (Final)", tcMirg, "Character Certificate", "Affidavid-A", "Affidavid-B", "Undertaking", "Medical Certificate", "Gap Certificate", "Cast Certificate", "Any Other (Photostate+Document)", "Photograph", "Form", "Aadhar Card (Both Sided)" };
            string[] grad_text = { "Semester/Year - I", "Semester/Year - II", "Semester/Year - III", "Semester/Year - IV", "Semester/Year - V", "Semester/Year - VI", "Semester/Year - VII", "Semester/Year - VIII" };
            List<object> list = new List<object>();
            string baseurl = "https://glauniversity.in";

            string query = "SELECT Site from siteurls where Type='Tags' And Tag='BaseUrlAttendance'";
            DataTable dt31 = ExecuteMe.Select(query, "Student");
            if (dt31.Rows.Count > 0)
            {
                baseurl = dt31.Rows[0][0].ToString();
            }

            string q = "";
            DataTable dtl = new DataTable();
            dtl.Columns.Add("SNO");
            dtl.Columns.Add("DOCTYPE");
            dtl.Columns.Add("DOCNAME");
            dtl.Columns.Add("UPLOADON");
            dtl.Columns.Add("STATUS");
            dtl.Columns.Add("ID");
            dtl.Columns.Add("APPON");
            dtl.Columns.Add("TYPE");
            dtl.Columns.Add("DOC");

            int tot = 0;
            int totupl = 0;

            int cnt = 0;
            q = "Select  HIGHM,HIGHC,INTERM,INTERC,GRAD,POST_GRAD,TC,CHAR_CERT,AFF_A,AFF_B,UNDERTAKING,MED_CERT,GAP_CERT,CAST_CERT,OTHER,A.PHOTO,FORM,UUID from gla_student_management.student_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And Mode_GLAU_Rgno='" + Session["Student_RNO"].ToString() + "'";
            DataTable dt = ExecuteMe.Select(q, "Lms");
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

                        q = "Select  Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b'),'---') 'APP',Col1,LOCATE('#',UploadedFrom) 'Locate' from student_documents where GLARegistrationID='" + Session["Student_RNO"].ToString() + "' And DocumentType='" + dt.Columns[k].ColumnName + "' and `Status`!='Rejected'";
                        DataTable dt1 = ExecuteMe.Select(q, "Lms");
                        if (dt1.Rows.Count > 0)
                        {
                            DR[3] = dt1.Rows[0]["UPL"].ToString();
                            DR[4] = dt1.Rows[0]["Status"].ToString();
                            DR[5] = dt1.Rows[0]["Status"].ToString() == "Rejected" ? "-1" : dt1.Rows[0]["Id"].ToString();
                            DR[6] = dt1.Rows[0]["APP"].ToString();
                            DR[7] = "Fresh#"+ dt1.Rows[0]["Locate"].ToString();
                            DR[8] = dt1.Rows[0]["Col1"].ToString(); 
                        }
                        else
                        {
                            DR[3] = "---";
                            DR[4] = "Pending";
                            DR[5] = "-1";
                            DR[6] = "---";
                            DR[7] = "Fresh#0";
                            DR[8] = "---";
                        }
                        dtl.Rows.Add(DR);
                        tot++;
                    }
                }

                foreach (DataRow item in dtl.Rows)
                {
                    list.Add(new
                    {
                        SNO = item["SNO"],
                        DOCTYPE = item["DOCTYPE"],
                        DOCNAME = item["DOCNAME"],
                        UPLOADON = item["UPLOADON"],
                        STATUS = item["STATUS"],
                        APPON = item["APPON"],
                        ID = item["ID"],
                        TYPE = item["TYPE"],
                        DOC = item["DOC"],
                        NoOption = (Array.IndexOf(DisableOptions, item["DOCTYPE"].ToString()) >= 0 ? 1 : 0)
                    });
                }
            }

            //Additional Documents
            dtl.Clear();
            q = "Select  SEM_I,SEM_II,SEM_III,SEM_IV,SEM_V,SEM_VI,SEM_VII,SEM_VIII from gla_student_management.student_extra_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And Mode_GLAU_Rgno='" + Session["Student_RNO"].ToString() + "'";
            dt = ExecuteMe.Select(q, "Student");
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

                        q = "Select  Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b'),'---') 'APP',Col1,LOCATE('#',UploadedFrom) 'Locate' from student_documents where GLARegistrationID='" + Session["Student_RNO"].ToString() + "' And DocumentType='" + dt.Columns[k].ColumnName + "' and `Status`!='Rejected'";
                        DataTable dt1 = ExecuteMe.Select(q, "Lms");
                        if (dt1.Rows.Count > 0)
                        {
                            DR[3] = dt1.Rows[0]["UPL"].ToString();
                            DR[4] = dt1.Rows[0]["Status"].ToString();
                            DR[5] = dt1.Rows[0]["Status"].ToString() == "Rejected" ? "-1" : dt1.Rows[0]["Id"].ToString();
                            DR[6] = dt1.Rows[0]["APP"].ToString();
                            DR[7] = "Extra#"+ dt1.Rows[0]["Locate"].ToString(); ;
                            DR[8] = dt1.Rows[0]["Col1"].ToString(); 
                        }
                        else
                        {
                            DR[3] = "---";
                            DR[4] = "Pending";
                            DR[5] = "-1";
                            DR[6] = "---";
                            DR[7] = "Extra#0";
                            DR[8] = "---";
                        }
                        dtl.Rows.Add(DR);
                        tot++;
                    }
                }
                foreach (DataRow item in dtl.Rows)
                {
                    list.Add(new
                    {
                        SNO = item["SNO"],
                        DOCTYPE = item["DOCTYPE"],
                        DOCNAME = item["DOCNAME"],
                        UPLOADON = item["UPLOADON"],
                        STATUS = item["STATUS"],
                        APPON = item["APPON"],
                        ID = item["ID"],
                        TYPE = item["TYPE"] ,
                        DOC = item["DOC"],
                        NoOption = (Array.IndexOf(DisableOptions, item["DOCTYPE"].ToString()) >= 0 ? 1 : 0)
                    });
                }
            }
            return Json(new { list = list, baseurl = baseurl,highlight=highlight }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult GetReUploadDocument()
        {
            if (Session["Student_RNO"] == null)
            {
                return null;
            }
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("Select  Id,DocumentType,DocumentName,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b'),'---') 'APP',Col1 from student_documents where `Status`='Approved' AND Col1!='Original' AND GLARegistrationID='" + Session["Student_RNO"] + "'", "Lms");
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    DOCTYPE = item["DocumentType"],
                    DOCNAME = item["DocumentName"],
                    UPLOADON = item["UPL"],
                    STATUS = "Pending",
                    APPON = "---",
                    ID = "-1",
                    TYPE = "",
                    DOC = item["Col1"]
                });
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ContentResult DeleteDocument(Param p)
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            if (p.P1 != "PHOTO")
            {
                if (System.IO.File.Exists(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".pdf")) == true)
                    System.IO.File.Delete(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".pdf"));
            }
            else
            {
                if (System.IO.File.Exists(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".jpg")) == true)
                    System.IO.File.Delete(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".jpg"));
            }
            ExecuteMe.DeleteInsertUpdate("Delete from student_documents where Id='" + p.P2 + "'", "Lms");
            return Content(p.P3 + " Deleted Successfully");
        }

        
        public ActionResult KnowUs()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
                return View();
        }
        [HttpPost]
        public JsonResult GetQuestion()
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            string ans1 = "", ans2 = "", ans3 = "", ans4 = "", ans5 = "", ans6 = "", ans = "No";
            DataTable dtChech = ExecuteMe.Select("SELECT Answer1,Answer2,Answer3,Answer4,Answer5,Answer6,DATE_FORMAT(UploadedOn,'%d %b,%Y %r') 'On' FROM knowaboutus WHERE GLARegistrationID='" + Session["Student_RNO"] + "'", "Lms");
            if (dtChech.Rows.Count > 0)
            {
                ans1 = dtChech.Rows[0]["Answer1"].ToString().Substring(0, dtChech.Rows[0]["Answer1"].ToString().Length - 1);
                ans2 = dtChech.Rows[0]["Answer2"].ToString().Substring(0, dtChech.Rows[0]["Answer2"].ToString().Length - 1);
                ans3 = dtChech.Rows[0]["Answer3"].ToString().Substring(0, dtChech.Rows[0]["Answer3"].ToString().Length - 1);
                ans4 = dtChech.Rows[0]["Answer4"].ToString().Substring(0, dtChech.Rows[0]["Answer4"].ToString().Length - 1);
                ans5 = dtChech.Rows[0]["Answer5"].ToString().Substring(0, dtChech.Rows[0]["Answer5"].ToString().Length - 1);
                ans6 = dtChech.Rows[0]["Answer6"].ToString().Substring(0, dtChech.Rows[0]["Answer6"].ToString().Length - 1);
                ans = "Yes";
            }
            string[] Q1 = new string[] { "Infrastructure", "Placement", "Academic Quality", "Campus Life", "Faculty", "Sports", "Nearness to home" };
            string[] Q2 = new string[] { "LPU", "Amity", "Galgotia", "UPTU Colleges", "Agra University", "Sports", "Other" };
            string[] Q3 = new string[] { "Friends/Relative who have already studies in GLA.", "News Paper Advertisement", "Hoarding", "TV Advertisement", "Internet Search" };
            List<MyCheckBox> QL1 = new List<MyCheckBox>();
            List<MyCheckBox> QL2 = new List<MyCheckBox>();
            List<MyCheckBox> QL3 = new List<MyCheckBox>();
            List<MyCheckBox> QL4 = new List<MyCheckBox>();
            List<MyCheckBox> QL5 = new List<MyCheckBox>();
            List<MyCheckBox> QL6 = new List<MyCheckBox>();
            for (int i = 0; i < Q1.Length; i++)
            {
                bool gans = false;
                if (ans == "Yes") { if (ans1.Contains(Q1[i]) == true) gans = true; }
                QL1.Add(new MyCheckBox
                {
                    Text = Q1[i],
                    Value = gans
                });
            }
            for (int i = 0; i < Q2.Length; i++)
            {
                bool gans = false;
                if (ans == "Yes") { if (ans2.Contains(Q2[i]) == true) gans = true; }
                QL2.Add(new MyCheckBox
                {
                    Text = Q2[i],
                    Value = gans
                });
            }
            for (int i = 0; i < Q3.Length; i++)
            {
                bool gans = false;
                if (ans == "Yes") { if (ans3.Contains(Q3[i]) == true) gans = true; }
                QL3.Add(new MyCheckBox
                {
                    Text = Q3[i],
                    Value = gans
                });
            }
            {
                DataTable dt = ExecuteMe.Select("select Distinct Title from advances.mediatypes where Media='News Paper' order by Title", "Student");
                DataRow DR = dt.NewRow();
                DR[0] = "Other";
                dt.Rows.Add(DR);
                DR = dt.NewRow();
                DR[0] = "Not Seen";
                dt.Rows.Add(DR);
                foreach (DataRow item in dt.Rows)
                {
                    bool gans = false;
                    if (ans == "Yes") { if (ans4.Contains(item["Title"].ToString()) == true) gans = true; }
                    QL4.Add(new MyCheckBox
                    {
                        Text = item["Title"].ToString(),
                        Value = gans
                    });
                }

            }
            {
                DataTable dt = ExecuteMe.Select("select Distinct Title from advances.mediatypes where Media='Electronic Media' order by Title", "Student");
                DataRow DR = dt.NewRow();
                DR[0] = "Other";
                dt.Rows.Add(DR);
                DR = dt.NewRow();
                DR[0] = "Not Seen";
                dt.Rows.Add(DR);
                foreach (DataRow item in dt.Rows)
                {
                    bool gans = false;
                    if (ans == "Yes") { if (ans5.Contains(item["Title"].ToString()) == true) gans = true; }
                    QL5.Add(new MyCheckBox
                    {
                        Text = item["Title"].ToString(),
                        Value = gans
                    });
                }
            }
            {
                DataTable dt = ExecuteMe.Select("select Distinct Title from advances.mediatypes where Media='Education Fair' order by Title", "Student");
                DataRow DR = dt.NewRow();
                DR[0] = "Other";
                dt.Rows.Add(DR);
                DR = dt.NewRow();
                DR[0] = "Not Seen";
                dt.Rows.Add(DR);
                foreach (DataRow item in dt.Rows)
                {
                    bool gans = false;
                    if (ans == "Yes") { if (ans6.Contains(item["Title"].ToString()) == true) gans = true; }
                    QL6.Add(new MyCheckBox
                    {
                        Text = item["Title"].ToString(),
                        Value = gans
                    });
                }

            }
            return Json(new { QL1, QL2, QL3, QL4, QL5, QL6, ans }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ContentResult SaveKnowUs(Param P)
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            string q = "delete from knowaboutus where GLARegistrationID='" + Session["Student_RNO"] + "'";
            ExecuteMe.Select(q, "Lms");
            q = "insert into knowaboutus (New_Student_ID,GLARegistrationID,Answer1,Answer2,Answer3,Answer4,Answer5,Answer6,UploadedOn,UploadedFrom,Session) values ('" + Session["New_Student_ID"] + "','" + Session["Student_RNO"] + "','" + P.P1 + "','" + P.P2 + "','" + P.P3 + "','" + P.P4 + "','" + P.P5 + "','" + P.P6 + "',now(),'" + Request.UserHostAddress + "','" + System.Web.HttpContext.Current.Session["AddSession"].ToString() + "')";
            ExecuteMe.Select(q, "Lms");
            return Content("Your Data Submitted Successfully");
        }

        public ActionResult NoDues()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["Menu"] = Export.GetMenu("New").ToList();
                return View();
            }
        }
        [HttpPost]
        public JsonResult GetNoDues()
        {
            DataTable dtPer = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from student_master_temp where Mode_GLAU_Rgno='" + Session["Student_RNO"] + "' And Session='" + Session["AddSession"] + "'", "Lms");
            List<object> listPer = new List<object>();
            string course = "", session = "";
            session = dtPer.Rows[0]["Session"].ToString();
            if (dtPer.Rows[0]["Branch"].ToString().Trim().Length > 3)
            {
                course = dtPer.Rows[0]["Course"].ToString() + " : " + dtPer.Rows[0]["Branch"].ToString();
            }
            else
            {
                course = dtPer.Rows[0]["Course"].ToString();
            }

            listPer.Add(new
            {
                Course = course,
                LibCode=dtPer.Rows[0]["Lib_Code"].ToString(),
                RegNo = Session["Student_RNO"].ToString(),
                Nature = dtPer.Rows[0]["Nature_Prog"].ToString(),
                Session = dtPer.Rows[0]["Session"].ToString(),
                Semester = dtPer.Rows[0]["Semester"].ToString(),
                CourseType = dtPer.Rows[0]["Semester"].ToString() == "III" ? "Lateral" : "Regular",
                AddOffice = dtPer.Rows[0]["Admission_Office"].ToString(),
                AddType = dtPer.Rows[0]["Admission_Type"].ToString(),
            });

            string alertRequired = "", alertColor = "text-success", alertMsg = "";
            string q = "SELECT '' as 'SNO',A.Admission_Office 'Office',A.Mode_GLAU_Rgno 'GLAReg',E.Student_FName 'Name',CONCAT(Tag,' : ',A.Semester) 'Course',B.*,IF(E.For_Btech_PCM_Per is NULL,'--',IF(E.For_Btech_PCM_Per='','--',E.For_Btech_PCM_Per)) 'PCM_Per',IF(E.High_Per is NULL,'--',IF(E.High_Per='','--',E.High_Per)) 'High_Per',IF(E.Inter_Per is NULL,'--',IF(E.Inter_Per='','--',E.Inter_Per)) 'Inter_Per',IF(E.Grad_Per is NULL,'--',IF(E.Grad_Per='','--',E.Grad_Per)) 'Grad_Per',IF(E.PG_Per is NULL,'--',IF(E.PG_Per='','--',E.PG_Per)) 'PG_Per','0' as 'Req','0' as 'Upl','0' as 'Bal',A.New_Student_ID,E.File_No,A.Mode_GLAU_Rgno as 'GLAET_Code',CAST(DATE_FORMAT(E.DOB,'%d %b,%Y') as CHAR) as 'DOB',E.Father_Name,ROUND((IF(E.Student_FName is NULL or LENGTH(E.Student_FName )<=0,0,1)+IF(E.DOB is NULL or LENGTH(E.DOB)<=0,0,1)+IF(E.Father_Name is NULL or LENGTH(E.Father_Name)<=0,0,1)+IF(E.Mother_Name is NULL or LENGTH(E.Mother_Name)<=0,0,1)+IF(E.Corr_HNO is NULL or LENGTH(E.Corr_HNO)<=0,0,1)+IF(E.Corr_District is NULL or LENGTH(E.Corr_District)<=0,0,1)+IF(E.Corr_Pin is NULL or LENGTH(E.Corr_Pin)<=0,0,1)+IF(E.Corr_Mob_Student is NULL or LENGTH(E.Corr_Mob_Student)<=0,0,1)+IF(E.Corr_Mob_Father is NULL or LENGTH(E.Corr_Mob_Father)<=0,0,1)+IF(E.Emergency_Person_Name is NULL or LENGTH(E.Emergency_Person_Name)<=0,0,1)+IF(E.Emergency_Person_Relationship is NULL or LENGTH(E.Emergency_Person_Relationship)<=0,0,1)+IF(E.Emergency_Person_Mbno is NULL or LENGTH(E.Emergency_Person_Mbno)<=0,0,1)+IF(C.MinQual>=1 ,if((E.High_Board is NULL or LENGTH(E.High_Board)<=0),0,1),0)+IF(C.MinQual>=1 ,if((E.High_Year is NULL or LENGTH(E.High_Year)<=0 or E.High_Year='Awaited'),0,1),0)+IF(C.MinQual>=1 ,if((E.High_Per is NULL or LENGTH(E.High_Per)<=0),0,1),0)+IF(C.MinQual>=2 ,if((E.Inter_Board is NULL or LENGTH(E.Inter_Board)<=0),0,1),0)+IF(C.MinQual>=2 ,if((E.Inter_Year is NULL or LENGTH(E.Inter_Year)<=0 or E.Inter_Year='Awaited'),0,1),0)+IF(C.MinQual>=2 ,if((E.Inter_Per is NULL or LENGTH(E.Inter_Per)<=0),0,1),0)+IF(C.MinQual>=3 ,if((E.Grad_Board is NULL or LENGTH(E.Grad_Board)<=0),0,1),0)+IF(C.MinQual>=3 ,if((E.Grad_Year is NULL or LENGTH(E.Grad_Year)<=0 or E.Grad_Year='Awaited'),0,1),0)+IF(C.MinQual>=3 ,if((E.Grad_Per is NULL or LENGTH(E.Grad_Per)<=0),0,1),0)+IF(C.MinQual>=4 ,if((E.PG_Board is NULL or LENGTH(E.PG_Board)<=0),0,1),0)+IF(C.MinQual>=4 ,if((E.PG_Year is NULL or LENGTH(E.PG_Year)<=0 or E.PG_Year='Awaited'),0,1),0)+IF(C.MinQual>=4 ,if((E.PG_Per is NULL or LENGTH(E.PG_Per)<=0),0,1),0)+IF(C.MinPCM!=0 ,if((E.For_Btech_Physics_Marks is NULL or LENGTH(E.For_Btech_Physics_Marks)<=0),0,1),0)+IF(C.MinPCM!=0 ,if((E.For_Btech_Chemistry_Marks is NULL or LENGTH(E.For_Btech_Chemistry_Marks)<=0),0,1),0)+IF(C.MinPCM!=0 ,if((E.For_Btech_Maths_Marks is NULL or LENGTH(E.For_Btech_Maths_Marks)<=0),0,1),0)+IF(C.MinPCM!=0 ,if((E.For_Btech_PCM_Per is NULL or LENGTH(E.For_Btech_PCM_Per)<=0),0,1),0))*100/(12+(C.MinQual*3)+IF(C.MinPCM!=0,4,0)),2) 'Required',CAST(CONCAT(IF(E.Student_FName is NULL or LENGTH(E.Student_FName )<=0,'Name,',''),IF(E.DOB is NULL or LENGTH(E.DOB)<=0,'DOB,',''),IF(E.Father_Name is NULL or LENGTH(E.Father_Name)<=0,'Father Name,',''),IF(E.Mother_Name is NULL or LENGTH(E.Mother_Name)<=0,'Mother Name,',''),IF(E.Corr_HNO is NULL or LENGTH(E.Corr_HNO)<=0,'Address,',''),IF(E.Corr_District is NULL or LENGTH(E.Corr_District)<=0,'District,',''),IF(E.Corr_Pin is NULL or LENGTH(E.Corr_Pin)<=0,'Pincode,',''),IF(E.Corr_Mob_Student is NULL or LENGTH(E.Corr_Mob_Student)<=0,'Mob-S,',''),IF(E.Corr_Mob_Father is NULL or LENGTH(E.Corr_Mob_Father)<=0,'Mob-F,',''),IF(E.Emergency_Person_Name is NULL or LENGTH(E.Emergency_Person_Name)<=0,'Emergency Name,',''),IF(E.Emergency_Person_Relationship is NULL or LENGTH(E.Emergency_Person_Relationship)<=0,'Emergency Relation,',''),IF(E.Emergency_Person_Mbno is NULL or LENGTH(E.Emergency_Person_Mbno)<=0,'Energency Contact,',''),IF(C.MinQual>=1 ,if((E.High_Board is NULL or LENGTH(E.High_Board)<=0),'10th Board,',''),''),IF(C.MinQual>=1 ,if((E.High_Year is NULL or LENGTH(E.High_Year)<=0 or E.High_Year='Awaited'),'10th Year,',''),''),IF(C.MinQual>=1 ,if((E.High_Per is NULL or LENGTH(E.High_Per)<=0),'10%,',''),0),IF(C.MinQual>=2 ,if((E.Inter_Board is NULL or LENGTH(E.Inter_Board)<=0),'12th Board,',''),''),IF(C.MinQual>=2 ,if((E.Inter_Year is NULL or LENGTH(E.Inter_Year)<=0 or E.Inter_Year='Awaited'),'12th Year,',''),''),IF(C.MinQual>=2 ,if((E.Inter_Per is NULL or LENGTH(E.Inter_Per)<=0),'12%,',''),''),IF(C.MinQual>=3 ,if((E.Grad_Board is NULL or LENGTH(E.Grad_Board)<=0),'Grad Univ.,',''),''),IF(C.MinQual>=3 ,if((E.Grad_Year is NULL or LENGTH(E.Grad_Year)<=0 or E.Grad_Year='Awaited'),'Grad Year,',''),''),IF(C.MinQual>=3 ,if((E.Grad_Per is NULL or LENGTH(E.Grad_Per)<=0),'Grad%,',''),''),IF(C.MinQual>=4 ,if((E.PG_Board is NULL or LENGTH(E.PG_Board)<=0),'PG Univ.,',''),''),IF(C.MinQual>=4 ,if((E.PG_Year is NULL or LENGTH(E.PG_Year)<=0 or E.PG_Year='Awaited'),'PG Year,',''),''),IF(C.MinQual>=4 ,if((E.PG_Per is NULL or LENGTH(E.PG_Per)<=0),'PG%,',''),''),IF(C.MinPCM!=0 ,if((E.For_Btech_Physics_Marks is NULL or LENGTH(E.For_Btech_Physics_Marks)<=0),'Phy-Marks,',''),''),IF(C.MinPCM!=0 ,if((E.For_Btech_Chemistry_Marks is NULL or LENGTH(E.For_Btech_Chemistry_Marks)<=0),'Chem-Marks,',''),''),IF(C.MinPCM!=0 ,if((E.For_Btech_Maths_Marks is NULL or LENGTH(E.For_Btech_Maths_Marks)<=0),'Math-Marks,',''),''),IF(C.MinPCM!=0 ,if((E.For_Btech_PCM_Per is NULL or LENGTH(E.For_Btech_PCM_Per)<=0),'PCM%,',''),'')) as CHAR) 'Missing',E.Corr_Mob_Student 'MobS',E.Corr_Mob_Father 'MobF',REPLACE(A.Employee_Login,'#','\n') 'Calls' FROM lms.student_master_temp A, gla_student_management.student_documents B,gla_student_management.course C,gla_student_management.student_semester D,gla_student_management.student_master E where D.Status not in ('LT','I') And  A.New_Student_ID=E.Student_ID And A.New_Student_ID=B.Student_ID And D.Course_Code=C.`Code` And A.New_Student_ID=D.Student_ID And E.Student_ID='" + Session["New_Student_ID"] + "' Order By A.Admission_Office,E.Student_FName";
            DataTable dt = ExecuteMe.Select(q, "Lms");
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToDouble(dt.Rows[0]["Required"].ToString()) >= 100.00)
                {
                    alertRequired = dt.Rows[0]["Required"].ToString();
                    alertColor = "text-success";
                }
                else
                {
                    alertMsg = dt.Rows[0]["Missing"].ToString();
                    alertColor = "text-danger";
                    alertRequired = dt.Rows[0]["Required"].ToString();
                }
            }
            else
            {
                alertMsg = "Unable To Set Your Profile Status";
                alertColor = "text-danger";
                alertRequired = "0.00";
            }

            DataTable dtMinQqal = ExecuteMe.Select("SELECT MinQualNum,MinQualText FROM signup_student_eligibility WHERE GLARegNo='" + Session["Student_RNO"].ToString() + "';", "Lms");
            string tcMirg = "";
            List<string> highlight = new List<string>();
            highlight.Add("Transfer Certificate");
            highlight.Add("Migration");
            highlight.Add("Affidavid-A");
            highlight.Add("Affidavid-B");
            switch (Convert.ToInt32(dtMinQqal.Rows[0]["MinQualNum"]))
            {
                case 1:
                    highlight.Add("10th Marksheet");
                    highlight.Add("10th Certificate");
                    tcMirg = "Transfer Certificate";
                    break;
                case 2:
                    highlight.Add("12th/Diploma Marksheet");
                    highlight.Add("12th/Diploma Certificate");
                    tcMirg = "Transfer Certificate";
                    break;
                case 3:
                    highlight.Add("Graduation Marksheet (Final)");
                    tcMirg = "Migration";
                    break;
                case 4:
                    highlight.Add("Post-Graduation Marksheet (Final)");
                    tcMirg = "Migration";
                    break;
            }

            //get all documents
            string[] docs_text = { "10th Marksheet", "10th Certificate", "12th/Diploma Marksheet", "12th/Diploma Certificate", "Graduation Marksheet (Final)", "Post-Graduation Marksheet (Final)", tcMirg, "Character Certificate", "Affidavid-A", "Affidavid-B", "Undertaking", "Medical Certificate", "Gap Certificate", "Cast Certificate", "Any Other (Photostate+Document)", "Photograph", "Form", "Aadhar Card" };
            string[] grad_text = { "Semester/Year - I", "Semester/Year - II", "Semester/Year - III", "Semester/Year - IV", "Semester/Year - V", "Semester/Year - VI", "Semester/Year - VII", "Semester/Year - VIII" };
            List<object> list = new List<object>();

            q = "";
            DataTable dtl = new DataTable();
            dtl.Columns.Add("SNO");
            dtl.Columns.Add("DOCTYPE");
            dtl.Columns.Add("DOCNAME");
            dtl.Columns.Add("UPLOADON");
            dtl.Columns.Add("STATUS");
            dtl.Columns.Add("ID");
            dtl.Columns.Add("APPON");
            dtl.Columns.Add("TYPE");

            int tot = 0;
            
            int cnt = 0;
            q = "Select  HIGHM,HIGHC,INTERM,INTERC,GRAD,POST_GRAD,TC,CHAR_CERT,AFF_A,AFF_B,UNDERTAKING,MED_CERT,GAP_CERT,CAST_CERT,OTHER,A.PHOTO,FORM,UUID from gla_student_management.student_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And Mode_GLAU_Rgno='" + Session["Student_RNO"].ToString() + "'";
            dt = ExecuteMe.Select(q, "Lms");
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

                        q = "Select  Col1,Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b,%Y'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b,%Y'),'---') 'APP' from student_documents where GLARegistrationID='" + Session["Student_RNO"].ToString() + "' And DocumentType='" + dt.Columns[k].ColumnName + "' and `Status`!='Rejected'";
                        DataTable dt1 = ExecuteMe.Select(q, "Lms");
                        if (dt1.Rows.Count > 0)
                        {
                            DR[3] = dt1.Rows[0]["UPL"].ToString();
                            DR[4] = dt1.Rows[0]["Status"].ToString();
                            DR[5] = dt1.Rows[0]["Id"].ToString();
                            DR[6] = dt1.Rows[0]["APP"].ToString();
                            DR[7] = dt1.Rows[0]["Col1"].ToString();
                        }
                        else
                        {
                            DR[3] = "---";
                            DR[4] = "Pending";
                            DR[5] = "-1";
                            DR[6] = "---";
                            DR[7] = "";
                        }
                        dtl.Rows.Add(DR);
                        tot++;
                    }
                }

                foreach (DataRow item in dtl.Rows)
                {
                    list.Add(new
                    {
                        SNO = item["SNO"],
                        DOCTYPE = item["DOCTYPE"],
                        DOCNAME = item["DOCNAME"],
                        UPLOADON = item["UPLOADON"],
                        STATUS = item["STATUS"],
                        APPON = item["APPON"],
                        ID = item["ID"],
                        TYPE = item["TYPE"],
                    });
                }
            }

            //Additional Documents
            dtl.Clear();
            q = "Select  SEM_I,SEM_II,SEM_III,SEM_IV,SEM_V,SEM_VI,SEM_VII,SEM_VIII from gla_student_management.student_extra_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And Mode_GLAU_Rgno='" + Session["Student_RNO"].ToString() + "'";
            dt = ExecuteMe.Select(q, "Student");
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

                        q = "Select  Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b,%Y'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b,%Y'),'---') 'APP' from student_documents where GLARegistrationID='" + Session["Student_RNO"].ToString() + "' And DocumentType='" + dt.Columns[k].ColumnName + "' and `Status`!='Rejected'";
                        DataTable dt1 = ExecuteMe.Select(q, "Lms");
                        if (dt1.Rows.Count > 0)
                        {
                            DR[3] = dt1.Rows[0]["UPL"].ToString();
                            DR[4] = dt1.Rows[0]["Status"].ToString();
                            DR[5] = dt1.Rows[0]["Id"].ToString();
                            DR[6] = dt1.Rows[0]["APP"].ToString();
                            DR[7] = "Extra";
                        }
                        else
                        {
                            DR[3] = "---";
                            DR[4] = "Pending";
                            DR[5] = "-1";
                            DR[6] = "---";
                            DR[7] = "Extra";
                        }
                        dtl.Rows.Add(DR);
                        tot++;
                    }
                }
                foreach (DataRow item in dtl.Rows)
                {
                    list.Add(new
                    {
                        SNO = item["SNO"],
                        DOCTYPE = item["DOCTYPE"],
                        DOCNAME = item["DOCNAME"],
                        UPLOADON = item["UPLOADON"],
                        STATUS = item["STATUS"],
                        APPON = item["APPON"],
                        ID = item["ID"],
                        TYPE = item["TYPE"]
                    });
                }
            }

            //Fee Details
            q = "";
            dtl = new DataTable();
            dtl.Columns.Add("SNO");
            dtl.Columns.Add("Type");
            dtl.Columns.Add("Mode");
            dtl.Columns.Add("Required");
            dtl.Columns.Add("Deposit");
            dtl.Columns.Add("Scholarship");
            dtl.Columns.Add("Balance");
            dtl.Columns.Add("Status");
            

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
                        //DR[5] = F.CanBalanceAllowed != "1" ? F.Scholership : (Convert.ToInt32(F.Scholership) / 2).ToString(); 
                        DR[5] = F.CanBalanceAllowed != "1" ? F.Scholership : F.Scholership; 
                        DR[6] = F.SemBalance.ToString();
                        DR[7] = F.SemStatus;
                        dtl.Rows.Add(DR);
                        fcnt++;
                    }
                }
            }
            List<object> feeList = new List<object>();
            foreach (DataRow item in dtl.Rows)
            {
                feeList.Add(new
                {
                    SNO = item["SNO"],
                    Type = item["Type"],
                    Mode = item["Mode"],
                    Required = item["Required"],
                    Deposit = item["Deposit"],
                    Scholarship = item["Scholarship"],
                    Balance = item["Balance"],
                    Status = item["Status"],
                });
            }
            string eid = Export.EncryptWithoutHour(Session["New_Student_ID"].ToString());
            return Json(new { listPer, alertRequired, alertColor, alertMsg, list, feeList, eid }, JsonRequestBehavior.DenyGet);
        }
        public ActionResult Dashboard()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                Session["Student_ID"] = Session["New_Student_ID"];
                Session["Menu"] = Export.GetMenu("New").ToList();
                return View();
            }
        }

           
        [HttpPost]
        public ActionResult LoadBasicDetails(Param P)
        {
            StudentData Student = new StudentData();
            if (System.Web.HttpContext.Current.Session["Student_ID"] == null || P == null)
            {
                Student.RStatus = "Error";
                Student.RMsg = "Sorry! Your session Is Not Active Please Re-Login";
            }
            else
            {
                string CenterID = P.P1, PaymentRefNo = P.P2;
                System.Web.HttpContext.Current.Session["RefNo"] = PaymentRefNo;
                try
                {
                    DataTable D = ExecuteMe.Select("Select Category,District ,OfficeTiming,Address,ContactNo,ExamCenterCode,CONCAT(State,'#',District,'#',CityOffice,'#',ExamCenterCode,'#',Category) 'Value' from signup_admission_test_center where ExamCenterCode='" + CenterID + "'", "LMS");
                    if (D.Rows.Count > 0)
                    {
                        System.Web.HttpContext.Current.Session["Category"] = D.Rows[0]["Category"].ToString();
                        Student.CenterId = CenterID;
                        Student.ExamDistrictDetails = D.Rows[0]["Value"].ToString();
                        Student.ExamDistrict = D.Rows[0]["District"].ToString();
                        Student.Center = D.Rows[0]["Category"].ToString() + " @ " + D.Rows[0]["ExamCenterCode"].ToString();
                        Student.Address = D.Rows[0]["Address"].ToString();
                        Student.Contact = D.Rows[0]["ContactNo"].ToString();
                        Student.Timings = D.Rows[0]["OfficeTiming"].ToString();
                        Student.Category = D.Rows[0]["Category"].ToString();
                        Student.CourseCode = System.Web.HttpContext.Current.Session["Details"].ToString().Split('#')[3];


                        DateTime StartDate = DateTime.Now.Date;
                        DateTime EndDate = DateTime.Now.Date;

                        if (Student.Category == "Entrance Interview")
                        {
                            Student.StartDate = StartDate.ToString("yyyy-MM-dd");
                        }
                        else
                        {
                            StartDate = DateTime.Now.Date.AddDays(1);
                            Student.StartDate = StartDate.ToString("yyyy-MM-dd");
                        }

                        EndDate = StartDate;

                        DataTable D1 = ExecuteMe.Select("Select DATE_FORMAT(DateOpen,'%m/%d/%Y') 'S',DATE_FORMAT(DateClose,'%m/%d/%Y') 'E' from signup_admission_test_center where ExamCenterCode='" + Student.CenterId + "'", "LMS");
                        if (D1.Rows.Count > 0)
                        {
                            if (D1.Rows[0][0].ToString().Length > 0 && StartDate.Date < Convert.ToDateTime(D1.Rows[0][0].ToString()))
                            {
                                StartDate = Convert.ToDateTime(D1.Rows[0][0].ToString());
                                Student.StartDate = StartDate.ToString("yyyy-MM-dd");
                            }
                            if (D1.Rows[0][1].ToString().Length > 0)
                            {
                                EndDate = Convert.ToDateTime(D1.Rows[0][1].ToString());
                                Student.EndDate = EndDate.ToString("yyyy-MM-dd");
                            }
                        }

                        Student.Slots = new List<SlotSummary>();
                        SlotSummary Slot = new SlotSummary();
                        Student.StartYear = StartDate.Year;
                        Student.StartMonth = StartDate.Month;

                        Student.NextMonths = 0;
                        Student.PrvMonths = 0;
                        if (EndDate > StartDate)
                        {
                            Student.NextMonths = ((EndDate.Year - StartDate.Year) * 12) + EndDate.Month - StartDate.Month;
                        }

                        D = ExecuteMe.Select("Select Col1,File_No,Student_ID,`Name`,Father_Name,ReferenceNo,`Session`,Course,ExamStatus,DATE_FORMAT(ActualExamDate,'%d.%m.%Y') 'ED',TIME_FORMAT(ActualExamTime,'%h:%i %p') 'EO',DATE_FORMAT(BookedOn,'%d.%m.%Y %h:%i %p') 'BO' from signup_payment_transactions where ReferenceNo='" + PaymentRefNo + "' And `Status`='Success'", "LMS");
                        if (D.Rows.Count > 0)
                        {
                            Student.MobS = "";
                            DataTable S = ExecuteMe.Select("Select Corr_Mob_Student from signup_student_master_temp where ReferenceNo=" + D.Rows[0]["File_No"].ToString(), "LMS");
                            if (S.Rows.Count > 0)
                            {
                                Student.MobS = S.Rows[0][0].ToString();
                            }
                            Student.FileNo = D.Rows[0]["File_No"].ToString();
                            Student.RegNo = D.Rows[0]["Student_ID"].ToString();
                            Student.Sem = D.Rows[0]["Col1"].ToString();

                            Student.Name = Export.ToTitle(D.Rows[0]["Name"].ToString());
                            Student.FatherName = Export.ToTitle(D.Rows[0]["Father_Name"].ToString());
                            Student.Course = D.Rows[0]["Course"].ToString();

                            Student.PaymentId = Convert.ToInt64(D.Rows[0]["ReferenceNo"].ToString());
                            Student.Ses = D.Rows[0]["Session"].ToString();

                            System.Web.HttpContext.Current.Session["Ses"] = D.Rows[0]["Session"].ToString();

                            Student.Status = D.Rows[0]["ExamStatus"].ToString();

                            if (D.Rows[0]["ExamStatus"].ToString() != "Not Book")
                            {
                                Student.BookedOn = D.Rows[0]["BO"].ToString();
                                Student.ExamDate = D.Rows[0]["ED"].ToString();
                                Student.ExamTime = D.Rows[0]["EO"].ToString();

                                DataTable F = ExecuteMe.Select("SELECT FeedbackDay,FeedbackDayText,FeedbackTill from interview_schedule where ReferenceNo=" + Student.PaymentId + " And `Status`='Booked'", "LMS");
                                if (F.Rows.Count > 0)
                                {
                                    Student.FeedbackTill = F.Rows[0]["FeedbackDayText"].ToString();
                                }
                            }




                            string sub = "", aptch = "";
                            DataTable Elg = ExecuteMe.Select("Select EntranceSubjectMap,AptechSubjectMap from signup_student_eligibility where GLARegNo='" + Student.RegNo + "'", "LMS");
                            if (Elg.Rows.Count > 0)
                            {
                                sub = Elg.Rows[0][0].ToString();
                                aptch = Elg.Rows[0][1].ToString();
                            }

                            Student.MaxMarks = "0";

                            DataTable dt = ExecuteMe.Select("Select DATE_FORMAT(ExamFrom, '%m/%d/%Y') 'F', DATE_FORMAT(ExamTill, '%m/%d/%Y') 'T', SlotFrom, SlotTill, ExamDuration, TotalQuestions, EntranceSubjectMap, MaxCourseAttempt, FeeAmount, IF(ExamTill is NULL, 'Y', IF(DATE(ExamTill) >= DATE(now()), 'Y', 'N')) 'Allowed', NegativeMark, AptechSubjectMap,A.Code,(TotalQuestions*MultipleObtained) 'MaxMarks'  from lms.course A, (Select Admission_Type,Semester from signup_student_master_temp where Mode_GLAU_Rgno = '" + Student.RegNo + "' limit 1) B where A.Admission_Type = B.Admission_Type And `Code`= " + Student.CourseCode + " And A.Semester = B.Semester", "LMS");

                            if (dt.Rows.Count > 0)
                            {
                                Student.MaxMarks = dt.Rows[0]["MaxMarks"].ToString();
                                string ss = "";
                                for (int c = 0; c < dt.Columns.Count; c++)
                                {
                                    if (dt.Columns[c].ColumnName == "EntranceSubjectMap")
                                    {
                                        if (dt.Rows[0][c].ToString() == "") ss = ss + sub + "#";
                                        else ss = ss + dt.Rows[0][c].ToString() + "#";
                                    }
                                    else
                                    {
                                        if (dt.Columns[c].ColumnName == "AptechSubjectMap")
                                        {
                                            if (dt.Rows[0][c].ToString() == "") ss = ss + aptch + "#";
                                            else ss = ss + dt.Rows[0][c].ToString() + "#";
                                        }
                                        else
                                        {
                                            ss = ss + dt.Rows[0][c].ToString() + "#";
                                        }
                                    }
                                }
                                Student.ExamDetails = ss.Substring(0, ss.Length - 1);

                                //F-0#T-1#SF-2#ST-3#Duration-4#Question-5#SubjectMap-6#Attemp-7#Fee-8#Allow-9#Neg-10#SubMap-11
                                string[] arr = Student.ExamDetails.Split('#');
                                Student.Question = arr[5];
                                Student.Negative = arr[10];
                                Student.Duration = arr[4];



                                if (EndDate >= StartDate)
                                {
                                    if (Student.Category == "Entrance Interview" || Student.Category == "Admission Office" || Student.Category == "Online Exam")
                                    {
                                        //D1 = ExecuteMe.Select("Select DATE_FORMAT(BDate,'%Y-%m-%d') as 'BDate',COUNT(*) 'Total',SUM(IF(`Status`='Pending',1,0)) 'Open',COUNT(*)-SUM(IF(`Status`='Pending',1,0)) 'Booked' from interview_schedule where (CourseCode like '%All%' or FIND_IN_SET(" + Student.CourseCode + ",CourseCode))  And `Status`!='Deleted' And  CenterId='" + Student.CenterId + "' And `Session`='" + Student.Ses + "' And BDate>='" + Student.StartDate + "' And BDate<='" + Student.EndDate + "' GROUP BY BDate;", "LMS");
                                        D1 = ExecuteMe.Select("Select DATE_FORMAT(BDate,'%Y-%m-%d') as 'BDate',COUNT(*) 'Total',SUM(IF(`Status`='Pending',1,0)) 'Open',COUNT(*)-SUM(IF(`Status`='Pending',1,0)) 'Booked' from interview_schedule where (CourseCode like '%All%' or FIND_IN_SET(" + Student.CourseCode + ",CourseCode)) and (MyAdmissionType like '%All%' or FIND_IN_SET('" + System.Web.HttpContext.Current.Session["AdmitMode"] + "',MyAdmissionType)) AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) And `Status`!='Deleted' And  CenterId='" + Student.CenterId + "' And `Session`='" + Student.Ses + "' And BDate>='" + Student.StartDate + "' And BDate<='" + Student.EndDate + "' GROUP BY BDate;", "LMS");
                                        DataTable Holi = ExecuteMe.Select("Select DATE_FORMAT(`Date`,'%Y-%m-%d') as 'BDate',Comment from holiday_calender_external where CenterId='" + Student.CenterId + "' And `Date`>='" + Student.StartDate + "' And `Date`<='" + Student.EndDate + "';", "LMS");
                                        if (D1.Rows.Count > 0)
                                        {
                                            for (DateTime Started = StartDate; Started <= EndDate; Started = Started.AddDays(1))
                                            {
                                                DataRow[] DRB = D1.Select("BDate='" + Started.ToString("yyyy-MM-dd") + "'");
                                                if (DRB.Length > 0)
                                                {
                                                    DataRow[] Hol = Holi.Select("BDate='" + Started.ToString("yyyy-MM-dd") + "'");
                                                    if (Hol.Length > 0)
                                                    {
                                                        Slot = new SlotSummary();
                                                        Slot.classname = "orange";
                                                        Slot.badge = true;
                                                        Slot.date = Started.ToString("yyyy-MM-dd");
                                                        Slot.title = Hol[0]["Comment"].ToString();
                                                        Slot.footer = Hol[0]["Comment"].ToString();
                                                        Slot.body = "";
                                                        Slot.RStatus = "0";
                                                    }
                                                    else
                                                    {
                                                        Slot = new SlotSummary();
                                                        Slot.classname = (DRB[0]["Open"].ToString() == "0" ? "red" : (Started == DateTime.Now.Date ? "blue" : "green"));
                                                        Slot.badge = true;
                                                        Slot.date = Started.ToString("yyyy-MM-dd");
                                                        Slot.title = "Total Slots : " + (DRB[0]["Total"]).ToString() + "\nBooked Slots : " + (DRB[0]["Booked"]).ToString() + "\nVacant Slots : " + (DRB[0]["Open"]).ToString();
                                                        Slot.footer = "";
                                                        Slot.body = "";
                                                        Slot.RStatus = "1";
                                                    }
                                                    Student.Slots.Add(Slot);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                Student.Question = "0";
                                Student.Negative = "0";
                                Student.Duration = "0";
                            }
                            
                            System.Web.HttpContext.Current.Session["RefNo"] = PaymentRefNo;
                        }
                        else
                        {
                            Student.RStatus = "Error";
                            Student.RMsg = "Sorry! Invalid Student Reference Received From Request";
                        }
                    }

                    else
                    {
                        Student.RStatus = "Error";
                        Student.RMsg = "Sorry! Invalid Center Code Received From Request";
                    }
                }
                catch (Exception E)
                {
                    Student.RStatus = "Error";
                    Student.RMsg = E.Message;
                }
            }
            System.Web.HttpContext.Current.Session["Student"] = Student;
            return Json(Student, JsonRequestBehavior.DenyGet);
        }
        
        [HttpPost]
        public ActionResult SlotDetails(Param P)
        {
            string RStatus = "";
            string RMsg = "";
            List<SlotRecord> Student = new List<SlotRecord>();
            if (System.Web.HttpContext.Current.Session["Student"] == null || P == null)
            {
                RStatus = "Error";
                RMsg = "Sorry! Your session Is Not Active Please Re-Login";
            }
            else
            {
                string searchParam = P.P1, CenterId = P.P2;
                bool IsValidDate = true;
                if (searchParam.Split('-').Length != 3)
                {
                    IsValidDate = false;
                    RStatus = "Error";
                    RMsg = "Sorry! Passed Date Is Not Valid For Processing";
                }
                else
                {
                    DateTime PD = DateTime.Now;
                    IsValidDate = DateTime.TryParse(searchParam.Split('-')[1] + "/" + searchParam.Split('-')[2] + "/" + searchParam.Split('-')[0], out PD);
                    if (IsValidDate == false)
                    {
                        RStatus = "Error";
                        RMsg = "Sorry! Passed Date Is Not Valid For Processing";
                    }
                }
                if (IsValidDate)
                {
                    try
                    {
                        string BookBefore = "02:00:00";
                        DataTable BF = ExecuteMe.Select("Select  bookbefore from barriers", "LMS");
                        if (BF.Rows.Count > 0 && BF.Rows[0][0].ToString().Length > 0)
                        {
                            BookBefore = BF.Rows[0][0].ToString();
                        }
                        //DataTable D = ExecuteMe.Select("Select TransactionId,DATE_FORMAT(BDate,'%d.%m.%Y') 'BD',DATE_FORMAT(TimeFrom,'%h:%i %p') 'From',DATE_FORMAT(TimeTill,'%h:%i %p') 'Till',`Status`,IF(BDate<DATE(now()),'N',IF(BDate=DATE(now()),IF(TimeFrom>=ADDTIME(TIME(now()),'" + BookBefore + "'),'Y','N'),'Y')) 'AllowStatus' from interview_schedule where (CourseCode like '%All%' or FIND_IN_SET(" + System.Web.HttpContext.Current.Session["Details"].ToString().Split('#')[3] + ",CourseCode))  And `Status`!='Deleted' And  CenterId='" + CenterId + "' And `Session`='" + System.Web.HttpContext.Current.Session["Ses"].ToString() + "' And BDate='" + searchParam + "' ORDER BY  BDate,TimeFrom", "LMS");
                        DataTable D = ExecuteMe.Select("Select TransactionId,DATE_FORMAT(BDate,'%d.%m.%Y') 'BD',DATE_FORMAT(TimeFrom,'%h:%i %p') 'From',DATE_FORMAT(TimeTill,'%h:%i %p') 'Till',`Status`,IF(BDate<DATE(now()),'N',IF(BDate=DATE(now()),IF(TimeFrom>=ADDTIME(TIME(now()),'" + BookBefore + "'),'Y','N'),'Y')) 'AllowStatus' from interview_schedule where (CourseCode like '%All%' or FIND_IN_SET(" + System.Web.HttpContext.Current.Session["Details"].ToString().Split('#')[3] + ",CourseCode))  And (MyAdmissionType like '%All%' or FIND_IN_SET('" + System.Web.HttpContext.Current.Session["AdmitMode"].ToString() + "',MyAdmissionType)) AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes)   And `Status`!='Deleted' And  CenterId='" + CenterId + "' And `Session`='" + System.Web.HttpContext.Current.Session["Ses"].ToString() + "' And BDate='" + searchParam + "' ORDER BY  BDate,TimeFrom", "LMS");
                        foreach (DataRow DR in D.Rows)
                        {
                            SlotRecord S = new SlotRecord();

                            S.TId = DR["TransactionId"].ToString();
                            S.date = DR["BD"].ToString();
                            S.slot = DR["From"].ToString() + " - " + DR["Till"].ToString();
                            S.booked = (DR["Status"].ToString() == "Pending" && DR["AllowStatus"].ToString() == "Y") ? false : true;
                            S.StatusRemark = (DR["Status"].ToString() == "Pending" ? (DR["AllowStatus"].ToString() == "Y" ? "Book Now" : "Not Allowed") : "Booked");
                            Student.Add(S);
                        }
                    }
                    catch (Exception E)
                    {
                        RStatus = "Error";
                        RMsg = E.Message;
                    }
                }
            }
            return Json(new { RStatus = RStatus, RMsg = RMsg, Student = Student }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult BookSlot(Param P)
        {
            string RStatus = "";
            string RMsg = "";
            if (System.Web.HttpContext.Current.Session["Student"] == null)
            {
                RStatus = "Error";
                RMsg = "Sorry! Your session Is Not Active Please Re-Login";
            }
            else
            {
                string searchParam = P.P1, WhatsAppOn = P.P2, Feed = P.P3;
                StudentData Student = System.Web.HttpContext.Current.Session["Student"] as StudentData;
                long Tid = 0;
                bool IsValid = Int64.TryParse(searchParam, out Tid);
                if (IsValid == false)
                {
                    RStatus = "Error";
                    RMsg = "Sorry! Booking Id Is Invalid";
                }
                if (IsValid)
                {
                    try
                    {
                        DataTable D = ExecuteMe.Select("Select `Status`,ReferenceNo from interview_schedule where TransactionId=" + Tid, "LMS");
                        if (D.Rows.Count > 0)
                        {
                            if (D.Rows[0]["Status"].ToString() == "Pending")
                            {
                                //Feebback option enable when this query 
                                //ExecuteMe.DeleteInsertUpdate("update interview_schedule set FeedbackDay=" + Feed.Split('#')[0] + ",FeedbackDayText='" + Feed.Split('#')[1] + "',FeedbackTill=DATE_ADD(BDate,INTERVAL " + Feed.Split('#')[0] + " DAY),WhatsAppNo ='" + WhatsAppOn + "',MaxMarks=" + Student.MaxMarks + ",GLARegNo='" + Student.RegNo + "',`Status`='Booked',ReferenceNo='" + System.Web.HttpContext.Current.Session["RefNo"].ToString() + "',BookedOn=now(),BookedBy='" + System.Web.HttpContext.Current.Session["RefNo"].ToString() + "',BookedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "' where TransactionId =" + Tid + " And `Status`='Pending'", "LMS");

                                ExecuteMe.DeleteInsertUpdate("update interview_schedule set MaxMarks=" + Student.MaxMarks + ",GLARegNo='" + Student.RegNo + "',`Status`='Booked',ReferenceNo='" + System.Web.HttpContext.Current.Session["RefNo"].ToString() + "',BookedOn=now(),BookedBy='" + System.Web.HttpContext.Current.Session["RefNo"].ToString() + "',BookedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "' where TransactionId =" + Tid + " And `Status`='Pending'", "LMS");
                                D = ExecuteMe.Select("Select ReferenceNo,MyCategory,DATE_FORMAT(BDate,'%Y-%m-%d') 'BD',TimeFrom,ContactNo,DATE_FORMAT(BDate,'%d.%m.%Y') 'BS',DATE_FORMAT(TimeFrom,'%h:%i %p') 'TS',StudentSMSRequired,FacultySMSRequired from interview_schedule where TransactionId=" + Tid, "LMS");
                                if (D.Rows[0]["ReferenceNo"].ToString() == System.Web.HttpContext.Current.Session["RefNo"].ToString())
                                {
                                    RStatus = "Booked";
                                    RMsg = "Congratulations! Your Slot Booked Successfully";

                                    string[] splt = Student.ExamDetails.Split('#');
                                    ExecuteMe.DeleteInsertUpdate("update lms.signup_payment_transactions set ExamStatus='Booked',BookedOn=now(),BookedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',BookedExamDate='" + D.Rows[0]["BD"].ToString() + "',BookedExamStartTime='" + D.Rows[0]["TimeFrom"].ToString() + "',BookedExamDistrictType='" + Student.Category + "',BookedExamDistrict='" + Student.ExamDistrict + "',ExamDuration='" + Student.Duration + "',ExamTotalQuestion='" + Student.Question + "',ActualExamDate='" + D.Rows[0]["BD"].ToString() + "',ActualExamTime='" + D.Rows[0]["TimeFrom"].ToString() + "',ActualExamDistrictType='" + Student.Category + "',ActualExamDistrict='" + Student.ExamDistrict + "',ExamSubjects='" + splt[6] + "',BookedExamCenterCode='" + Student.CenterId + "',ActualExamCenterCode='" + Student.CenterId + "' where ReferenceNo='" + Student.PaymentId + "'", "LMS");

                                    if (D.Rows[0]["MyCategory"].ToString() != "Entrance Interview")
                                    {
                                        try
                                        {
                                            MySqlCommand mc = new MySqlCommand("question_bank.SignUpAssignQuizToStudent", ExecuteMe.MyConnectionString("Student"));
                                            mc.CommandTimeout = 120000;
                                            mc.CommandType = CommandType.StoredProcedure;
                                            mc.Parameters.AddWithValue("StudentRefNo", Student.FileNo);

                                            mc.Parameters.AddWithValue("UniNo", Student.RegNo);
                                            mc.Parameters.AddWithValue("CCode", Student.CourseCode);
                                            mc.Parameters.AddWithValue("MySem", Student.Sem);
                                            mc.Parameters.AddWithValue("MyExamDate", D.Rows[0]["BD"].ToString());
                                            mc.Parameters.AddWithValue("MyExamTime", D.Rows[0]["TimeFrom"].ToString());
                                            mc.Parameters.AddWithValue("AmtReqNo", Student.PaymentId);

                                            mc.Parameters.AddWithValue("PId", splt[6]);
                                            mc.Parameters.AddWithValue("NNo", splt[10]);

                                            MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                                            DataSet dtuu1 = new DataSet();
                                            dauu1.Fill(dtuu1);
                                        }
                                        catch (Exception E)
                                        {
                                            MySqlCommand mc = new MySqlCommand("question_bank.SignUpAssignQuizToStudent", ExecuteMe.MyConnectionString("Student"));
                                            mc.CommandTimeout = 120000;
                                            mc.CommandType = CommandType.StoredProcedure;
                                            mc.Parameters.AddWithValue("StudentRefNo", Student.FileNo);

                                            mc.Parameters.AddWithValue("UniNo", Student.RegNo);
                                            mc.Parameters.AddWithValue("CCode", Student.CourseCode);
                                            mc.Parameters.AddWithValue("MySem", Student.Sem);
                                            mc.Parameters.AddWithValue("MyExamDate", D.Rows[0]["BD"].ToString());
                                            mc.Parameters.AddWithValue("MyExamTime", D.Rows[0]["TimeFrom"].ToString());
                                            mc.Parameters.AddWithValue("AmtReqNo", Student.PaymentId);

                                            mc.Parameters.AddWithValue("PId", splt[6]);
                                            mc.Parameters.AddWithValue("NNo", splt[10]);

                                            MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                                            DataSet dtuu1 = new DataSet();
                                            dauu1.Fill(dtuu1);
                                        }
                                    }

                                    DataTable Msg = ExecuteMe.Select("Select stusms,facsms from barriers", "LMS");
                                    if (Msg.Rows.Count > 0)
                                    {
                                        string upd = "", status = "", validornot = "";
                                        if (Student.MobS != "" && Msg.Rows[0]["stusms"].ToString().Length > 0 && D.Rows[0]["StudentSMSRequired"].ToString() == "1")
                                        {
                                            //Export.SendSMS(Msg.Rows[0]["stusms"].ToString().Replace("#Mode#", D.Rows[0]["MyCategory"].ToString() != "Entrance Interview" ? "Online Exam" : D.Rows[0]["MyCategory"].ToString()).Replace("#Date#", D.Rows[0]["BS"].ToString()).Replace("#Time#", D.Rows[0]["TS"].ToString()), Student.MobS, out status, out validornot);
                                            upd = upd + "StudentSMSOn=now(),StudentSMSStatus='" + status + "',StudentNoStatus='" + validornot + "',";

                                        }
                                        if (D.Rows[0]["ContactNo"].ToString() != "" && Msg.Rows[0]["facsms"].ToString().Length > 0 && D.Rows[0]["FacultySMSRequired"].ToString() == "1")
                                        {
                                            status = "";
                                            validornot = "";
                                            Export.SendSMS(Msg.Rows[0]["facsms"].ToString().Replace("#Mode#", D.Rows[0]["MyCategory"].ToString() != "Entrance Interview" ? "Online Exam" : D.Rows[0]["MyCategory"].ToString()).Replace("#Date#", D.Rows[0]["BS"].ToString()).Replace("#Time#", D.Rows[0]["TS"].ToString()), D.Rows[0]["ContactNo"].ToString(), out status, out validornot);
                                            upd = upd + "FacultySMSOn=now(),FacultySMSStatus='" + status + "',FacultyNoStatus='" + validornot + "',";
                                        }
                                        if (upd.Length > 0)
                                        {
                                            upd = " update interview_schedule set " + upd.Substring(0, upd.Length - 1) + " where TransactionId=" + Tid;
                                            ExecuteMe.DeleteInsertUpdate(upd, "LMS");
                                        }
                                    }

                                    //Marked as primary lead 
                                    Export.UpdateLeadMasterAccordingExamBooked(Student.RegNo);
                                }
                                else
                                {
                                    RStatus = "Error";
                                    RMsg = "Sorry! This Slot Has Been Booked By Some Other Student Mean While.. Please Select Another Slot";
                                }
                            }
                            else
                            {
                                if (D.Rows[0]["Status"].ToString() == "Booked" && D.Rows[0]["ReferenceNo"].ToString() == System.Web.HttpContext.Current.Session["RefNo"].ToString())
                                {
                                    RStatus = "Booked";
                                    RMsg = "Congratulations! Your Slot Booked Successfully";
                                }
                                else
                                {
                                    RStatus = "Error";
                                    RMsg = "Sorry! This Slot Has Been Booked By Some Other Student Mean While. Please Select Another Slot";
                                }
                            }
                        }
                        else
                        {
                            RStatus = "Error";
                            RMsg = "Sorry! Booking Id Not Exist";
                        }
                    }
                    catch (Exception E)
                    {
                        RStatus = "Error";
                        RMsg = E.Message;
                    }
                }
            }
            return Json(new { RStatus = RStatus, RMsg = RMsg }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult RegisterMe()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public JsonResult GetNewRegistrationData()
        {
            string RStatus = "",FinalStatus="No";
            string RMsg = "",AlertStr="";
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                RStatus = "Error";
                RMsg = "Sorry! Your session Is Not Active Please Re-Login";
            }
            else
            {
                bool Already = false;
                DataTable dt = ExecuteMe.Select("SELECT ApprovedOn,RegisterOn FROM gla_student_management.student_payment_details WHERE Student_ID='" + Session["New_Student_ID"] + "' AND `Session`='"+Session[Application.LMS.ToString()]+"' AND Semester='" + Session["Details"].ToString().Split('#')[2] + "'", "Lms");
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["ApprovedOn"].ToString() != "")
                    {
                        AlertStr += "<div class='alert alert-success mb-2<span class='pr-2'><i class='fa fa-check-circle'></i></span> Already Completed Both Steps Of Registration</div>";
                        Already = true;
                    }
                    if (dt.Rows[0]["ApprovedOn"].ToString() == "" && dt.Rows[0]["RegisterOn"].ToString() != "")
                    {
                        AlertStr += "<div class='alert alert-success mb-2'><span class='pr-2'><i class='fa fa-check-circle'></i></span> Step 1 : Form Submission Completed <br /><span class='pr-2'><i class='fa fa-question-circle'></i></span> Step 2 : Document Physical Verification Pending </div>";
                        Already = true;
                    }                    
                }
                if(!Already)
                {
                    Export.CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", Session["New_Student_ID"].ToString(),AdmitType:"New");
                    if (CBC.Found == false || CBC.StudentSession == "" || CBC.StudentSession == "NA" || CBC.StudentSession != CBC.CourseSession)
                    {
                        FinalStatus = "No";
                        AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> Sorry! Your Status Is Not Valid For Registration Till Now</div>";
                    }
                   

                    if (CBC.RegStatus == "Closed")
                    {
                        FinalStatus = "No";
                        AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> Sorry! Your Registration Date Has Been Closed On `" + CBC.RegClose + "`. Please Contact To Concern Head of Department.</div>";
                    }


                    if (CBC.RegStatus == "NF")
                    {
                        FinalStatus = "No";
                        AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> &nbsp;Wait! Your Registration Start Date Not Finalized Till Now.</div>";
                    }

                    if (CBC.RegStatus == "Soon")
                    {
                        FinalStatus = "No";
                        AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> &nbsp;Wait! Your Registration Window Will Start On `" + CBC.RegStart + "`.</div>";                        
                    }

                    if (CBC.RegStatus == "Open")
                    {
                        FinalStatus = "Yes";
                    }
                                            
                    dt = ExecuteMe.Select("SELECT Academic_Last,Resident_Last,Educational_Last FROM student_master_temp WHERE Mode_GLAU_Rgno='" + Session["Student_RNO"] + "';", "Lms");
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["Academic_Last"].ToString().Trim().Length <= 0)
                        {
                            AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> Update Your Personal Details <a class='badge badge-info text-white pull-right' href='/NewAdmission/SinglePageStep2' style='cursor:pointer'>Update<a> </div>";
                            FinalStatus = "No";
                        }
                        if (dt.Rows[0]["Resident_Last"].ToString().Trim().Length <= 0)
                        {
                            AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> Update Your Residentian Details <a class='badge badge-info text-white pull-right' href='/NewAdmission/SinglePageStep2' style='cursor:pointer'>Update<a></div>";
                            FinalStatus = "No";
                        }
                        if (dt.Rows[0]["Educational_Last"].ToString().Trim().Length <= 0)
                        {
                            AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> Update Your Educational Details <a class='badge badge-info text-white pull-right' href='/NewAdmission/SinglePageStep2' style='cursor:pointer'>Update <a></div>";
                            FinalStatus = "No";
                        }
                    }
                    else
                    {
                        AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> Update Your Personal Details <a class='badge badge-info text-white pull-right' href='/NewAdmission/SinglePageStep2' style='cursor:pointer'>Update<a> </div>";
                        AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> Update Your Residentian Details <a class='badge badge-info text-white pull-right' href='/NewAdmission/SinglePageStep2' style='cursor:pointer'>Update<a></div>";
                        AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> Update Your Educational Details <a class='badge badge-info text-white pull-right' href='/NewAdmission/SinglePageStep2' style='cursor:pointer'>Update <a></div>";
                        FinalStatus = "No";
                    }
                    dt = ExecuteMe.Select("SELECT * FROM fee_management.payment_transactions WHERE (Student_ID='" + Session["New_Student_ID"] + "' or ConvertedId=" + Session["New_Student_ID"] + ") and ChallanFor='Academic' AND `Status` in ('Success','In-Process')", "Lms");
                    if (dt.Rows.Count == 0)
                    {
                        AlertStr += "<div class='alert alert-danger mb-2'><span class='pr-2'><i class='fa fa-question-circle'></i></span> Pay Your Academic Fee First To Proceed <a class='badge badge-info text-white pull-right' href='/NewAdmission/SinglePageStep2'>Pay Now</a></div>";
                        FinalStatus = "No";
                    }
                }
               
                RStatus = "Success";
            }
            return Json(new { RStatus , RMsg , AlertStr, FinalStatus });
        }

        [HttpPost]
        public JsonResult RegesterNewStudent(Param p)
        {
            string RStatus = "";
            string RMsg = "";
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                RStatus = "Error";
                RMsg = "Sorry! Your session Is Not Active Please Re-Login";
            }
            else                                                                         
            {

                if (p.P1 == "No")
                {
                    ExecuteMe.DeleteInsertUpdate("delete from siblings where Student_ID='" + Session["New_Student_ID"].ToString() + "' and Sibling='No'", "Student");
                    ExecuteMe.DeleteInsertUpdate("INSERT into siblings(Student_ID,Sibling,DoneOn) VALUES('" + Session["New_Student_ID"].ToString() + "','No',NOW())", "Student");
                }

                string apprequired = "R", query = "", sec = "";
                string Student_ID = Session["New_Student_ID"].ToString();
                DataTable dtC = ExecuteMe.Select("select A.Course_Code,A.Semester,B.Tag,B.Main, AppType from student_semester A, course B, course_reg C  where A.Course_Code=B.`Code` And Student_ID = " + Session["New_Student_ID"].ToString() + " And A.Course_Code=C.Course_Code and A.Semester=C.Semester and A.CampusCode=C.CampusCode and A.AdmissionSubSession=C.AdmissionSubSession AND A.CampusCode=" + Session["Campus"].ToString().Split('#')[1] + " AND A.AdmissionSubSession='"+ Session["AdmissionSubSession"].ToString() + "'", "Student");
                string cou = dtC.Rows[0]["Course_Code"].ToString();
                string tag = dtC.Rows[0]["Tag"].ToString();
                string main = dtC.Rows[0]["Main"].ToString();   
                apprequired = dtC.Rows[0]["AppType"].ToString();
                string sem = dtC.Rows[0]["Semester"].ToString();

                ////Block Registration if Half Required Amount Not Paid
                //if (Export.IsHalfRequiredFeeSubmitted(Student_ID, Session[Application.LMS.ToString()].ToString(), sem) == false)
                //{
                //    RStatus = "Error";
                //    RMsg = "Sorry! Please Clear Academic Dues For Proceed Academic Registration. Scholarship Amount Depends On Payment Mode. FYI";
                //    return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
                //}


                DataTable dt111sec = ExecuteMe.Select("select SUBSTRING_INDEX(Section_ID,'#',-1) from section_master where Student_ID='" + Session["New_Student_ID"].ToString() + "'", "Student");
                if (dt111sec.Rows.Count > 0)
                {
                    sec = dt111sec.Rows[0][0].ToString();
                }
                DataTable dtSM = ExecuteMe.Select("SELECT * FROM student_master WHERE Student_ID='" + Student_ID + "'", "Student");
                
                string session = dtSM.Rows[0]["Session"].ToString();
                DataTable dtGetPayment = ExecuteMe.Select("SELECT * FROM gla_student_management.student_payment_details WHERE Student_ID='"+Student_ID+"' And Semester='"+sem+"' AND `Session`='"+  session+ "'", "Student");
                if (dtGetPayment.Rows.Count==0)
                {
                    if (apprequired == "R")
                    {
                        query = "insert into student_payment_details (Student_ID,Session,AddSession,Main,Course,Semester,Name,FatherName,MobS,MobF,Gender,AcadBal,ModiAcad,HostBal,ModiHost,MessBal,ModiMess,BusBal,ModiBus,RegisterOn,RegisterFrom) values ('" + Student_ID + "','" + session + "','" + dtSM.Rows[0]["Session"].ToString() + "','" + main + "','" + tag + "','" + sem + "','" + dtSM.Rows[0]["Student_FName"].ToString() + "','" + dtSM.Rows[0]["Father_Name"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Student"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Father"].ToString() + "','" + dtSM.Rows[0]["Gender"].ToString() + "',0,0,0,0,0,0,0,0,now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')";
                    }
                    else
                    {
                        query = "insert into student_payment_details (Student_ID,Session,AddSession,Main,Course,Semester,Name,FatherName,MobS,MobF,Gender,AcadBal,ModiAcad,HostBal,ModiHost,MessBal,ModiMess,BusBal,ModiBus,RegisterOn,RegisterFrom,ApprovedOn,ApprovedBy,ApprovedFrom) values ('" + Student_ID + "','" + session + "','" + dtSM.Rows[0]["Session"].ToString() + "','" + main + "','" + tag + "','" + sem + "','" + dtSM.Rows[0]["Student_FName"].ToString() + "','" + dtSM.Rows[0]["Father_Name"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Student"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Father"].ToString() + "','" + dtSM.Rows[0]["Gender"].ToString() + "',0,0,0,0,0,0,0,0,now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "',now(),'AutoApproval#AutoApproval','" + System.Web.HttpContext.Current.Request.UserHostAddress + "')";
                    }
                }
                else
                {
                    if (apprequired == "R")
                    {
                        query = "update student_payment_details set RegisterOn=now(),RegisterFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "' where Student_ID='" + Student_ID + "' And Session='" + session + "' And Semester='" + sem + "'";
                    }
                    else
                    {
                        query = "update student_payment_details set RegisterOn=now(),RegisterFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',ApprovedOn=now(),ApprovedBy='AutoApproval#AutoApproval',ApprovedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "' where Student_ID='" + Student_ID + "' And Session='" + session + "' And Semester='" + sem + "'";
                    }
                }
                DataTable dtP = ExecuteMe.Select(query, "Student");

                query = "select * from registrations where ID='" + Student_ID + "'";
                DataTable dtnp_1 = ExecuteMe.Select(query, "Student");

                if (dtnp_1.Rows.Count > 0)
                {
                    if (apprequired == "R")
                    {
                        query = "update registrations set SubmitOn=now() where ID='" + Student_ID + "'";
                    }
                    else
                    {
                        query = "update registrations set SubmitOn=now(),AppOn=DATE_FORMAT(now(),'%b %d,%y'),AppBy=DATE_FORMAT(now(),'%m/%d/%Y'),RegOn=now() where ID='" + Student_ID + "'";
                    }
                    DataTable dtnp_ = ExecuteMe.Select(query, "Student");
                }
                else
                {
                    DataTable dtY = ExecuteMe.Select("SELECT MyYear FROM semtocourse WHERE Course_Code='" + cou + "' AND Semester='" + sem + "'" , "Student");
                    string myyr = dtY.Rows[0][0].ToString();

                    if (apprequired == "R")
                    {
                        query = "insert into registrations (Main,Course,Semester,Section,ID,Name,FatherName,Gender,SubmitOn,MobS,MobF) values ('" + main + "','" + tag + "','" + myyr + "','" + sec + "','" + Student_ID + "','" + dtSM.Rows[0]["Student_FName"].ToString() + "','" + dtSM.Rows[0]["Father_Name"].ToString() + "','" + dtSM.Rows[0]["Gender"].ToString() + "',now(),'" + dtSM.Rows[0]["Corr_Mob_Student"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Father"].ToString() + "')";
                    }
                    else
                    {
                        query = "insert into registrations (Main,Course,Semester,Section,ID,Name,FatherName,Gender,SubmitOn,MobS,MobF,AppOn,AppBy,RegOn) values ('" + main + "','" + tag + "','" + myyr + "','" + sec + "','" + Student_ID + "','" + dtSM.Rows[0]["Student_FName"].ToString() + "','" + dtSM.Rows[0]["Father_Name"].ToString() + "','" + dtSM.Rows[0]["Gender"].ToString() + "',now(),'" + dtSM.Rows[0]["Corr_Mob_Student"].ToString() + "','" + dtSM.Rows[0]["Corr_Mob_Father"].ToString() + "',DATE_FORMAT(now(),'%b %d,%y'),DATE_FORMAT(now(),'%m/%d/%Y'),now())";
                    }
                    DataTable dtnp_ = ExecuteMe.Select(query, "Student");
                }
               

                RStatus = "Success";
                RMsg = "Your Academic Registration Successfully Completed";
            }
            return Json(new { RStatus,RMsg },JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult VerifyReferralCode(MyParameter P)
        {
            string RStatus = "";
            string RMsg = "";
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                RStatus = "Error";
                RMsg = "Sorry! Your session Is Not Active Please Re-Login";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                switch (P.P1)
                {
                    case "Alumni":
                        DataTable dt = ExecuteMe.Select("SELECT University_Roll_No,`Name`,ReferralCode,Work_Mobile_Phone FROM alumni_management.alumni_master WHERE University_Roll_No='" + P.P2.Trim()+"'", "Student");
                        if (dt.Rows.Count > 0)
                        {
                            string SendMessage = "Dear, Your Admission Referral Code Is "+ dt.Rows[0]["ReferralCode"].ToString() + " . GLAU";
                            string fr =Export.messagesenders(dt.Rows[0]["Work_Mobile_Phone"].ToString(), SendMessage);
                            if (fr.Contains("Sorry"))
                            {
                                RStatus = "Error";
                                RMsg= fr;
                            }
                            if (fr.Contains("Success"))
                            {
                                RStatus = "Success";
                                RMsg = "Your Admission Referral Code Has Send To Their Registered Mobile Number ******"+ dt.Rows[0]["Work_Mobile_Phone"].ToString().Substring(dt.Rows[0]["Work_Mobile_Phone"].ToString().Length-4,4);
                            }
                           
                        }
                        else
                        {
                            RStatus = "Error";
                            RMsg = "Sorry! Invalid University Roll Number";
                        }
                        break;
                    case "GLAU Staff":
                        DataTable dt1 = ExecuteMe.Select("SELECT first_name,contactno,ReferralCode FROM salary_management.emp_master WHERE employee_code='"+P.P2.Trim()+"' AND `status`='Active'", "Student");
                        if (dt1.Rows.Count > 0)
                        {
                            string SendMessage = "Dear, Your Admission Referral Code Is " + dt1.Rows[0]["ReferralCode"].ToString() + " . GLAU";
                            string fr = Export.messagesenders(dt1.Rows[0]["contactno"].ToString(), SendMessage);
                            if (fr.Contains("Sorry"))
                            {
                                RStatus = "Error";
                                RMsg = fr;
                            }
                            if (fr.Contains("Success"))
                            {
                                RStatus = "Success";
                                RMsg = "Your Admission Referral Code Has Send To Their Registered Mobile Number ******" + dt1.Rows[0]["contactno"].ToString().Substring(dt1.Rows[0]["contactno"].ToString().Length-4,4);
                            }
                          
                        }
                        else
                        {
                            RStatus = "Error";
                            RMsg = "Sorry! Invalid Employee Code";
                        }
                        break;
                    case "Current Student":
                        DataTable dt2 = ExecuteMe.Select("SELECT B.`Name`,RNo,ReferralCode,MobS FROM gla_student_management.student_semester A,gla_student_management.registrations B WHERE A.Student_ID=B.ID AND RNo='"+P.P2.Trim()+"'", "Student");
                        if (dt2.Rows.Count > 0)
                        {
                            string SendMessage = "Dear, Your Admission Referral Code Is " + dt2.Rows[0]["ReferralCode"].ToString() + " . GLAU";
                            string fr = Export.messagesenders(dt2.Rows[0]["MobS"].ToString(), SendMessage);
                            if (fr.Contains("Sorry"))
                            {
                                RStatus = "Error";
                                RMsg = fr;
                            }
                            if (fr.Contains("Success"))
                            {
                                RStatus = "Success";
                                RMsg = "Your Admission Referral Code Has Send To Their Registered Mobile Number ******" + dt2.Rows[0]["MobS"].ToString().Substring(dt2.Rows[0]["MobS"].ToString().Length-4,4);
                            }
                           
                        }
                        else
                        {
                            RStatus = "Error";
                            RMsg = "Sorry! Invalid University Roll Number";
                        }
                        break;
                    case "None Of The Above":
                        break;
                }
               
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
        }

        public bool isOTPRequiredForOnlineDetailsEdit()
        {
            DataTable dt = MyConnections.Select("SELECT Text FROM `othervalues` WHERE Type='Required OTP For Online Edit';", "Student");
            if(dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "Yes")
                {
                    return true;
                }
            }
            return false;
        }


        #region OTP

        public ActionResult SendOTPDetailsUpdate(string no)
        {
            string RStatus = "";
            string RMsg = "";
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                RStatus = "Error";
                RMsg = "Sorry! Your session Is Not Active Please Re-Login";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
            
            Random generator = new Random();
            String r = generator.Next(100000, 1000000).ToString("D6").PadLeft(6, '0').Substring(0, 6);
            string fr = Export.messagesenders(no.Trim(), "Dear, Your OTP is " + r + " for update the information at GLAMS");
            if (fr.Contains("Sorry"))
            {
                RStatus = "Error";
                RMsg = "Sorry! OTP Service Is Under Maintinace. Try After Some Time..";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
            else if (fr.Contains("Success"))
            {
                TempData["EditDetailsOTP"] = r;
                RStatus = "Success";
                RMsg = no;                             
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                RStatus = "Error";
                RMsg = "Sorry! Some Problem Occured.Please Try After Some Time.";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
        }

        public ActionResult SendOTPDetailsUpdateEmail(string no)
        {
            string RStatus = "";
            string RMsg = "";
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                RStatus = "Error";
                RMsg = "Sorry! Your session Is Not Active Please Re-Login";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
            try
            {
              var r = new MailAddress(no);
            }
            catch(FormatException)
            {
                RStatus = "Error";
                RMsg = "Sorry! Invalid Email Address";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }

            try
            {
                Random generator = new Random();
                String r = generator.Next(100000, 1000000).ToString("D6").PadLeft(6, '0').Substring(0, 6);
                string Message = "Dear, Your OTP is " + r + " for update the information at GLAMS";

                string FromEmail = "", FromPass = "";
                bool Find = Export.GetEMailDetails("Details Update Email", out FromEmail, out FromPass);
               
                if (!Find)
                {
                    RStatus = "Error";
                    RMsg = "Sorry! Email Service Is In Under Maintinace. Try After Some Time.";
                    return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
                
                }
                string retStatus = SendEmailDetailsUpdate(no, FromEmail, FromPass, Message);

                if (retStatus== "Success")
                {
                    TempData["EditDetailsOTPEmail"] = r;
                    RStatus = "Success";
                    RMsg = no;
                    
                    return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
                }
                else
                {
                    RStatus = "Error";
                    RMsg = "Sorry! Some Problem Occured.Please Try After Some Time.";
                    return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
                }
            }
            catch(Exception e)
            {
                return Json(new { RStatus = "Error", RMsg = "Sorry!! Error Occurred During Mail Send. Try After Some Time.." }, JsonRequestBehavior.DenyGet);
            }

          
        }

        public static string SendEmailDetailsUpdate(string SendTo,string FromEmail, string FromPass,string OTPMessage)
        {
            string msg = "<div style=\"width: 720px; font-family:Trebuchet MS; font-size:11px;\"><table width=\"100%\"><tr><td><table width=\"100%\"><tr><td class=\"style16\"><br/><p style='font-size:12px' align=\"center\" class=\"MsoNormal\"><strong><u>OTP For Update Information @ GLA University</u></strong></p></td></tr><tr><td class=\"style6\"><p class=\"MsoNormal\" style=\"text-align: justify;line-height: 150%; \"><br/><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; \">" + OTPMessage + "<br />Do not share OTP with anyone.<br /></p><br /><br /><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; \">Best Regards,</p></td></tr><tr><td align=\"center\" class=\"style6\"><table cellspacing=\"0\" cellpadding=\"0\" class=\"style1\" width=\"100%\"><tr><td style=\"text-align: left\"><strong>GLA University, Mathura</span></strong></td></tr><tr><td style=\"text-align: left\">&nbsp;</td></tr><tr><td style=\"text-align: left\">&nbsp;<br/><br/></td></tr><tr><td style=\"padding: 10px; text-align: center; background-color: #1a5448; color: #FFFFFF;\">*** This is an automatically generated email, please do not reply ***<br/>Website : <a href=\"https://glauniversity.in:8085\"><span style=\"color:white\" >https://glauniversity.in:8085</span></a></td></tr></table></td></tr></table></div>";
            string title = "OTP For Update Information @ GLA University";

            // string status = Export.SendEmailWithLogo("adesh.upadhyay@gla.ac.in", FromEmail, FromPass, title, msg, false);

            string status = Export.SendEmailWithLogo(SendTo, FromEmail, FromPass, title, msg, false);

            return status;
        }


        public ActionResult ValidateOTPUpdateDDetails(string otp,string no)
        {
            string RStatus = "";
            string RMsg = "";
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                RStatus = "Error";
                RMsg = "Sorry! Your session Is Not Active Please Re-Login";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
            if (TempData.Peek("EditDetailsOTP").ToString() == otp)
            {
                RStatus = "Success";
                RMsg = "Success";
                DataTable dt = ExecuteMe.Select("Select * from lms.restrict_to_update_details where GLARegNo='" + System.Web.HttpContext.Current.Session["Student_RNO"] + "'", "Student");
                if (dt.Rows.Count == 0)
                {
                    ExecuteMe.DeleteInsertUpdate("insert into lms.restrict_to_update_details (GLARegNo,UpdatedOn,UpdatedFrom,ValidationType,ContactNoValidate,ContactNo) values ('" + System.Web.HttpContext.Current.Session["Student_RNO"] + "',now(), '" + HttpContext.Request.UserHostAddress + "','Email Contact Validated','1','" + no.ToString() + "')","Student");
                }
                else
                {
                    ExecuteMe.DeleteInsertUpdate("update lms.restrict_to_update_details set UpdatedOn=now(),UpdatedFrom='" + HttpContext.Request.UserHostAddress + "',ValidationType='Email Contact Validated',ContactNoValidate='1',ContactNo='" + no.ToString() + "' where GLARegNo='" + System.Web.HttpContext.Current.Session["Student_RNO"] + "'", "Student");
                }
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                TempData.Keep("EditDetailsOTP");
                RStatus = "Error";
                RMsg = "Sorry!! Invalid OTP Found.";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }

        }

        public ActionResult ValidateOTPUpdateDDetailsEmail(string otp, string email)
        {
            string RStatus = "";
            string RMsg = "";
            if (System.Web.HttpContext.Current.Session["Student_Name"] == null)
            {
                RStatus = "Error";
                RMsg = "Sorry! Your session Is Not Active Please Re-Login";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
            if (TempData.Peek("EditDetailsOTPEmail").ToString() == otp)
            {
                RStatus = "Success";
                RMsg = "Success";
                DataTable dt = ExecuteMe.Select("Select * from lms.restrict_to_update_details where GLARegNo='" + System.Web.HttpContext.Current.Session["Student_RNO"] + "'", "Student");
                if (dt.Rows.Count == 0)
                {
                    ExecuteMe.DeleteInsertUpdate("insert into lms.restrict_to_update_details (GLARegNo,UpdatedOn,UpdatedFrom,ValidationType,EmailValidate,EmailId) values ('" + System.Web.HttpContext.Current.Session["Student_RNO"] + "',now(), '" + HttpContext.Request.UserHostAddress + "','Email Contact Validated','1','" + email.ToString() + "')", "Student");
                }
                else
                {
                    ExecuteMe.DeleteInsertUpdate("update lms.restrict_to_update_details set UpdatedOn=now(),UpdatedFrom='" + HttpContext.Request.UserHostAddress + "',ValidationType='Email Contact Validated',EmailValidate='1',EmailId='" + email.ToString() + "' where GLARegNo='" + System.Web.HttpContext.Current.Session["Student_RNO"] + "'", "Student");
                }
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                TempData.Keep("EditDetailsOTPEmail");
                RStatus = "Error";
                RMsg = "Sorry!! Invalid OTP Found.";
                return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
            }

        }


        [HttpPost]
        public JsonResult PushParentOtp()
        {
            if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
            {
                Response.Redirect("/Main/Index");
            }
            try
            {
                var otp = new Random().Next(100000, 999999).ToString();
                Session["ParentOTP"] = otp;
                ExecuteMe.DeleteInsertUpdate($"insert into notice_logs_external (`Session`,ServerId,UniversityRollNo,ComeFrom,Type,Caption,Message,MessageOn,UpdatedOn,VisibleTo) values((SELECT CurSession FROM gla_student_management.current_session),{otp},'{System.Web.HttpContext.Current.Session["Student_RNO"]}','Student Portal','Validate Registration OTP','Validate Registration OTP','Dear Parents,<br/><br/>Your OTP for Academic Registration is {otp}. Please share it with your ward to complete <b>Academic</b> registraion.<br/>Use mobile app for regular update and stay connected<br/><br/>Regards,<br/>GLA University',now(),now(),'Parent')", Connection.Attendance.ToString());

                ExecuteMe.DeleteInsertUpdate("insert into app_login_otp_sender(userid,otp,updated_on,update_from,phone_no) VALUES('" + System.Web.HttpContext.Current.Session["Student_RNO"] + "','" + otp + "',NOW(),'" + System.Web.HttpContext.Current.Request.UserHostAddress+"#StudentRegistrationValidateParentOTP" + "','');", Connection.Attendance.ToString());

                return Json(new { Status = "Success", Message = "" });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }
        [HttpPost]
        public JsonResult ValidatePushParentOtp(string otp)
        {
            if (System.Web.HttpContext.Current.Session["Student_RNO"] == null)
            {
                Response.Redirect("/Main/Index");
            }
            try
            {
                DataTable dt = ExecuteMe.Select($"SELECT otp FROM `app_login_otp_sender` WHERE Userid='{System.Web.HttpContext.Current.Session["Student_RNO"]}' ORDER BY seq_no DESC LIMIT 1;", "Attendance");
                if (dt.Rows.Count > 0 && dt.Rows[0]["otp"].ToString() == otp)
                {
                    return Json(new { Status = "Success", Message = "Success" });
                }
                else
                {
                    return Json(new { Status = "Error", Message = "The OTP you entered is incorrect. Please check and enter correct OTP" });
                }
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error", Message = e.Message });
            }
        }
        #endregion

    }
}

