using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using iTextSharp.text;
using Microsoft.Ajax.Utilities;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;

namespace StudentPortalMaterial.WebApi
{
    public class StudentRepository
    {
        public static string GetCurrentPercentage(string rollNo)
        {
            DataTable dtBarrier = ExecuteMe.Select("Select * from prepfeedbacktypes", Connection.Attendance.ToString());
            string percentage = "NA";
            if (dtBarrier.Rows[0]["Exam"].ToString().Equals("Yes"))
            {
                DataTable dtC = ExecuteMe.Select("SELECT ROUND(CGP/CCredit,2)*10 'Per'  FROM result_cpi WHERE University_Roll_No='" + rollNo + "' ORDER BY SemNum DESC LIMIT 0,1 ", Connection.Exam.ToString());
                if (dtC.Rows.Count > 0)
                {
                    percentage = dtC.Rows[0][0].ToString();

                }
                else
                {
                    DataTable dtP = ExecuteMe.Select("SELECT ROUND((Total/MaxMarks)*100,2) 'Per' FROM percentage_based_result WHERE University_Roll_No='" + rollNo + "' AND Subject_Code='OP' ORDER BY SemNum DESC LIMIT 0,1", Connection.Exam.ToString());
                    if (dtP.Rows.Count > 0)
                    {
                        percentage = dtP.Rows[0][0].ToString();
                    }
                }
            }
            else
            {
                percentage = "NA";
            }
            return percentage;
        }
        public static string GetCurrentAttendance(string rollNo)
        {
            DataTable dtBarrier = ExecuteMe.Select("Select * from prepfeedbacktypes", Connection.Attendance.ToString());
            string attendance = "NA";
            if (dtBarrier.Rows[0]["Attendance"].ToString().Equals("Yes"))
            {
                //DataTable dtC = ExecuteMe.Select("SELECT ROUND(SUM(IF(A.`Status`!='L',A.`Status`,0))/SUM(IF(A.`Status`!='L',B.`Weight`,0))*100,2) 'LecPer' from lecture_master B, lecture_attendance A where A.Lecture_ID=B.Lecture_ID And A.Student_ID="+GetStudentIdByRollNo(rollNo)+" GROUP BY A.Student_ID ", Connection.Attendance.ToString());
                DataTable dtC = ExecuteMe.Select("SELECT ROUND(SUM(CASE WHEN A.`Status` != 'L' THEN A.`Status` ELSE 0 END)/SUM(CASE WHEN A.`Status` != 'L' THEN B.`Weight` ELSE 0 END) * 100,2) AS 'LecPer' FROM lecture_master B INNER JOIN lecture_attendance A ON A.Lecture_ID = B.Lecture_ID WHERE A.Student_ID = '" + GetStudentIdByRollNo(rollNo) + "'; ", Connection.Attendance.ToString());
                if (dtC.Rows.Count > 0)
                {
                    attendance = dtC.Rows[0][0].ToString();

                }
            }
            return attendance;
        }
        public static string GetCurrentSection(string rollNo)
        {
            DataTable dt = ExecuteMe.Select("SELECT SUBSTRING_INDEX(Section_ID,'#',-1) FROM section_master  where Student_ID=" + GetStudentIdByRollNo(rollNo), Connection.Attendance.ToString());
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else
            {
                return "NA";
            }
        }

        public static StudentHomeApp HomeSetup(string rollNumber)
        {
            StudentHomeApp stu = new StudentHomeApp();
            if (!string.IsNullOrEmpty(rollNumber))
            {
                if (rollNumber.Contains("GLA") && rollNumber.Contains("-"))
                {
                    string MotherContactNo = string.Empty, Registration = "NA";
                    DataTable dt = ExecuteMe.Select("SELECT B.Semester,CONCAT(Student_FName,' ',Student_LName) 'Name',A.Course,A.Branch,MRollNo,A.Student_ID,Corr_Mob_Student,Sub_Category 'OffEmail',Email 'PersonalEmail',Tag,D.CampusName,Gender,DATE_FORMAT(DOB,'%d.%m.%Y') 'DOB',Category,Father_Name,Father_Email,Corr_Mob_Father,Father_Occupation,Father_Qualification,Mother_Name,Mother_Email,Mother_Occupation,Mother_Qualification,Blood_Group,Lib_Code,File_No,Religion,Inter_Board,Inter_City,Inter_Marks_Obt,Inter_Max_Marks,Inter_Per,Inter_RNo,Inter_School,Inter_Stream,Inter_Subjects,Inter_Year ,High_Board,High_City,High_Marks_Obt,High_Max_Marks,High_Per,High_RNo,High_School,High_Stream,High_Subjects,High_Year ,Grad_Board,Grad_City,Grad_Marks_Obt,Grad_Max_Marks,Grad_Per,Grad_RNo,Grad_School,Grad_Stream,Grad_Subjects,Grad_Year ,PG_Board,PG_City,PG_Marks_Obt,PG_Max_Marks,PG_Per,PG_RNo,PG_School,PG_Stream,PG_Subjects,PG_Year,Emergency_Person_Name,Emergency_Person_City,Emergency_Person_Mbno,Emergency_Person_Relationship,Corr_Area,Corr_Country,Corr_District,Corr_HNO,Corr_Phno,Corr_Pin,Corr_Post,Corr_State,Per_Area,Per_Country,Per_District,Per_HNO,Per_Phno,Per_Pin,Per_Post,Per_State FROM student_master A,student_semester B,course C,campus_master D WHERE A.Student_ID=B.Student_ID AND B.Course_Code=C.`Code` AND B.CampusCode=D.CampusCode AND A.Mode_GLAU_Rgno='" + rollNumber + "'", Connection.Attendance.ToString());

                    if (dt.Rows.Count > 0)
                    {
                        DataTable dt2 = ExecuteMe.Select("SELECT Corr_Mob_Mother FROM lms.student_master_temp WHERE Student_ID=" + dt.Rows[0]["Student_ID"].ToString() + "", Connection.LMS.ToString());
                        if (dt2.Rows.Count > 0) MotherContactNo = dt2.Rows[0][0].ToString();

                        dt2 = ExecuteMe.Select("SELECT DATE_FORMAT(RegisterOn,'%d.%m.%Y') 'RegNo' FROM student_payment_details WHERE Student_ID=" + dt.Rows[0]["Student_ID"].ToString() + " AND Semester='" + dt.Rows[0]["Semester"].ToString() + "' AND RegisterOn is NOT NULL", Connection.Attendance.ToString());
                        if (dt2.Rows.Count > 0) Registration = "Registered On " + dt2.Rows[0][0].ToString();

                        stu.RegistrationStatus = Registration;
                        stu.Name = Export.ToTitle(dt.Rows[0]["Name"].ToString());
                        stu.UniversityRoll = dt.Rows[0]["MRollNo"].ToString();
                        stu.StudentID = dt.Rows[0]["Student_ID"].ToString();
                        stu.PersonalEmail = dt.Rows[0]["PersonalEmail"].ToString();
                        stu.OfficialEmail = dt.Rows[0]["OffEmail"].ToString();
                        stu.Campus = dt.Rows[0]["CampusName"].ToString();
                        stu.Category = dt.Rows[0]["Category"].ToString();
                        stu.Course = dt.Rows[0]["Course"].ToString();
                        stu.DOB = dt.Rows[0]["DOB"].ToString();
                        stu.Gender = dt.Rows[0]["Gender"].ToString();
                        stu.BG = dt.Rows[0]["Blood_Group"].ToString();
                        stu.Branch = dt.Rows[0]["Branch"].ToString();
                        stu.Tag = dt.Rows[0]["Tag"].ToString();
                        stu.LibCode = dt.Rows[0]["Lib_Code"].ToString();
                        stu.ContactNo = dt.Rows[0]["Corr_Mob_Student"].ToString();
                        stu.Religion = dt.Rows[0]["Religion"].ToString();
                        stu.Semester = dt.Rows[0]["Semester"].ToString();
                        //stu.CurrentPercentage = GetCurrentPercentage(rollNumber);
                        stu.CurrentAttendance = GetCurrentAttendance(rollNumber);
                        stu.CurrentSection = GetCurrentSection(rollNumber);
                        stu.IsHosteler = Export.CheckHosteler(rollNumber, Export.GetHostelSession(HostelSessionType.CurSession)) ? "Yes" : "No";
                        stu.IsLogout = Export.CheckLogout(rollNumber) == true ? "Yes" : "No";
                        stu.TextSlider = Export.GetPostersForApp("App. Poster - Text Slide", true);
                        stu.ImageSlider = Export.GetPostersForApp("App. Poster - Events", false);

                        stu.FatherDetails = new ParentsDetails(Export.ToTitle(dt.Rows[0]["Father_Name"].ToString()), dt.Rows[0]["Father_Email"].ToString(), dt.Rows[0]["Corr_Mob_Father"].ToString(), dt.Rows[0]["Father_Occupation"].ToString(), dt.Rows[0]["Father_Qualification"].ToString());

                        stu.MotherDetails = new ParentsDetails(Export.ToTitle(dt.Rows[0]["Mother_Name"].ToString()), dt.Rows[0]["Mother_Email"].ToString(), MotherContactNo, dt.Rows[0]["Mother_Occupation"].ToString(), dt.Rows[0]["Mother_Qualification"].ToString());

                        stu.PerpanentAddress = new Address(dt.Rows[0]["Per_Area"].ToString(), dt.Rows[0]["Per_Country"].ToString(), dt.Rows[0]["Per_District"].ToString(), dt.Rows[0]["Per_HNO"].ToString(), dt.Rows[0]["Per_Phno"].ToString(), dt.Rows[0]["Per_Pin"].ToString(), dt.Rows[0]["Per_Post"].ToString(), dt.Rows[0]["Per_State"].ToString());

                        stu.CorrAddress = new Address(dt.Rows[0]["Corr_Area"].ToString(), dt.Rows[0]["Corr_Country"].ToString(), dt.Rows[0]["Corr_District"].ToString(), Export.ToTitle(dt.Rows[0]["Corr_HNO"].ToString()), dt.Rows[0]["Corr_Phno"].ToString(), dt.Rows[0]["Corr_Pin"].ToString(), dt.Rows[0]["Corr_Post"].ToString(), dt.Rows[0]["Corr_State"].ToString());

                        stu.EmergencyConact = new EmergencyConact(Export.ToTitle(dt.Rows[0]["Emergency_Person_Name"].ToString()), dt.Rows[0]["Emergency_Person_City"].ToString(), dt.Rows[0]["Emergency_Person_Relationship"].ToString(), dt.Rows[0]["Emergency_Person_Mbno"].ToString());


                        stu.Educations = new List<Education>() {
                        new Education("10th",dt.Rows[0]["High_RNo"].ToString(),dt.Rows[0]["High_Stream"].ToString(),dt.Rows[0]["High_Board"].ToString(),dt.Rows[0]["High_School"].ToString(),dt.Rows[0]["High_Year"].ToString(),dt.Rows[0]["High_Subjects"].ToString(),dt.Rows[0]["High_Max_Marks"].ToString(),dt.Rows[0]["High_Marks_Obt"].ToString(),dt.Rows[0]["High_Per"].ToString(),Export.GetCouStateDistrict(dt.Rows[0]["High_City"].ToString(),"Country"),Export.GetCouStateDistrict(dt.Rows[0]["High_City"].ToString(),"State"),Export.GetCouStateDistrict(dt.Rows[0]["High_City"].ToString(),"District")),

                        new Education("12th",dt.Rows[0]["Inter_RNo"].ToString(),dt.Rows[0]["Inter_Stream"].ToString(),dt.Rows[0]["Inter_Board"].ToString(),dt.Rows[0]["Inter_School"].ToString(),dt.Rows[0]["Inter_Year"].ToString(),dt.Rows[0]["Inter_Subjects"].ToString(),dt.Rows[0]["Inter_Max_Marks"].ToString(),dt.Rows[0]["Inter_Marks_Obt"].ToString(),dt.Rows[0]["Inter_Per"].ToString(),Export.GetCouStateDistrict(dt.Rows[0]["Inter_City"].ToString(),"Country"),Export.GetCouStateDistrict(dt.Rows[0]["Inter_City"].ToString(),"State"),Export.GetCouStateDistrict(dt.Rows[0]["Inter_City"].ToString(),"District")),

                         new Education("Graduation",dt.Rows[0]["Grad_RNo"].ToString(),dt.Rows[0]["Grad_Stream"].ToString(),dt.Rows[0]["Grad_Board"].ToString(),dt.Rows[0]["Grad_School"].ToString(),dt.Rows[0]["Grad_Year"].ToString(),dt.Rows[0]["Grad_Subjects"].ToString(),dt.Rows[0]["Grad_Max_Marks"].ToString(),dt.Rows[0]["Grad_Marks_Obt"].ToString(),dt.Rows[0]["Grad_Per"].ToString(),Export.GetCouStateDistrict(dt.Rows[0]["Grad_City"].ToString(),"Country"),Export.GetCouStateDistrict(dt.Rows[0]["Grad_City"].ToString(),"State"),Export.GetCouStateDistrict(dt.Rows[0]["Grad_City"].ToString(),"District")),

                         new Education("Post Graduation",dt.Rows[0]["PG_RNo"].ToString(),dt.Rows[0]["PG_Stream"].ToString(),dt.Rows[0]["PG_Board"].ToString(),dt.Rows[0]["PG_School"].ToString(),dt.Rows[0]["PG_Year"].ToString(),dt.Rows[0]["PG_Subjects"].ToString(),dt.Rows[0]["PG_Max_Marks"].ToString(),dt.Rows[0]["PG_Marks_Obt"].ToString(),dt.Rows[0]["PG_Per"].ToString(),Export.GetCouStateDistrict(dt.Rows[0]["PG_City"].ToString(),"Country"),Export.GetCouStateDistrict(dt.Rows[0]["PG_City"].ToString(),"State"),Export.GetCouStateDistrict(dt.Rows[0]["PG_City"].ToString(),"District"))
                        };
                    }


                }
                else
                {
                    string MotherContactNo = string.Empty, Registration = "NA";
                    DataTable dt = ExecuteMe.Select("SELECT B.Semester,CONCAT(Student_FName,' ',Student_LName) 'Name',A.Course,A.Branch,MRollNo,A.Student_ID,Corr_Mob_Student,Sub_Category 'OffEmail',Email 'PersonalEmail',Tag,D.CampusName,Gender,DATE_FORMAT(DOB,'%d.%m.%Y') 'DOB',Category,Father_Name,Father_Email,Corr_Mob_Father,Father_Occupation,Father_Qualification,Mother_Name,Mother_Email,Mother_Occupation,Mother_Qualification,Blood_Group,Lib_Code,File_No,Religion,Inter_Board,Inter_City,Inter_Marks_Obt,Inter_Max_Marks,Inter_Per,Inter_RNo,Inter_School,Inter_Stream,Inter_Subjects,Inter_Year ,High_Board,High_City,High_Marks_Obt,High_Max_Marks,High_Per,High_RNo,High_School,High_Stream,High_Subjects,High_Year ,Grad_Board,Grad_City,Grad_Marks_Obt,Grad_Max_Marks,Grad_Per,Grad_RNo,Grad_School,Grad_Stream,Grad_Subjects,Grad_Year ,PG_Board,PG_City,PG_Marks_Obt,PG_Max_Marks,PG_Per,PG_RNo,PG_School,PG_Stream,PG_Subjects,PG_Year,Emergency_Person_Name,Emergency_Person_City,Emergency_Person_Mbno,Emergency_Person_Relationship,Corr_Area,Corr_Country,Corr_District,Corr_HNO,Corr_Phno,Corr_Pin,Corr_Post,Corr_State,Per_Area,Per_Country,Per_District,Per_HNO,Per_Phno,Per_Pin,Per_Post,Per_State FROM student_master A,student_semester B,course C,campus_master D WHERE A.Student_ID=B.Student_ID AND B.Course_Code=C.`Code` AND B.CampusCode=D.CampusCode AND MRollNo='" + rollNumber + "'", Connection.Attendance.ToString());

                    if (dt.Rows.Count > 0)
                    {
                        DataTable dt2 = ExecuteMe.Select("SELECT Corr_Mob_Mother FROM lms.student_master_temp WHERE Student_ID=" + dt.Rows[0]["Student_ID"].ToString() + "", Connection.LMS.ToString());
                        if (dt2.Rows.Count > 0) MotherContactNo = dt2.Rows[0][0].ToString();

                        dt2 = ExecuteMe.Select("SELECT DATE_FORMAT(RegisterOn,'%d.%m.%Y') 'RegNo' FROM student_payment_details WHERE Student_ID=" + dt.Rows[0]["Student_ID"].ToString() + " AND Semester='" + dt.Rows[0]["Semester"].ToString() + "' AND RegisterOn is NOT NULL", Connection.Attendance.ToString());
                        if (dt2.Rows.Count > 0) Registration = "Registered On " + dt2.Rows[0][0].ToString();

                        stu.RegistrationStatus = Registration;
                        stu.Name = Export.ToTitle(dt.Rows[0]["Name"].ToString());
                        stu.UniversityRoll = dt.Rows[0]["MRollNo"].ToString();
                        stu.StudentID = dt.Rows[0]["Student_ID"].ToString();
                        stu.PersonalEmail = dt.Rows[0]["PersonalEmail"].ToString();
                        stu.OfficialEmail = dt.Rows[0]["OffEmail"].ToString();
                        stu.Campus = dt.Rows[0]["CampusName"].ToString();
                        stu.Category = dt.Rows[0]["Category"].ToString();
                        stu.Course = dt.Rows[0]["Course"].ToString();
                        stu.DOB = dt.Rows[0]["DOB"].ToString();
                        stu.Gender = dt.Rows[0]["Gender"].ToString();
                        stu.BG = dt.Rows[0]["Blood_Group"].ToString();
                        stu.Branch = dt.Rows[0]["Branch"].ToString();
                        stu.Tag = dt.Rows[0]["Tag"].ToString();
                        stu.LibCode = dt.Rows[0]["Lib_Code"].ToString();
                        stu.ContactNo = dt.Rows[0]["Corr_Mob_Student"].ToString();
                        stu.Religion = dt.Rows[0]["Religion"].ToString();
                        stu.Semester = dt.Rows[0]["Semester"].ToString();
                        stu.CurrentPercentage = GetCurrentPercentage(rollNumber);
                        stu.CurrentAttendance = GetCurrentAttendance(rollNumber);
                        stu.CurrentSection = GetCurrentSection(rollNumber);
                        stu.IsHosteler = Export.CheckHosteler(rollNumber, Export.GetHostelSession(HostelSessionType.DataTransferSession)) ? "Yes" : "No";
                        stu.IsLogout = Export.CheckLogout(rollNumber) == true ? "Yes" : "No";
                        stu.TextSlider = Export.GetPostersForApp("App. Poster - Text Slide", true);
                        stu.ImageSlider = Export.GetPostersForApp("App. Poster - Events", false);

                        stu.FatherDetails = new ParentsDetails(Export.ToTitle(dt.Rows[0]["Father_Name"].ToString()), dt.Rows[0]["Father_Email"].ToString(), dt.Rows[0]["Corr_Mob_Father"].ToString(), dt.Rows[0]["Father_Occupation"].ToString(), dt.Rows[0]["Father_Qualification"].ToString());

                        stu.MotherDetails = new ParentsDetails(Export.ToTitle(dt.Rows[0]["Mother_Name"].ToString()), dt.Rows[0]["Mother_Email"].ToString(), MotherContactNo, dt.Rows[0]["Mother_Occupation"].ToString(), dt.Rows[0]["Mother_Qualification"].ToString());

                        stu.PerpanentAddress = new Address(dt.Rows[0]["Per_Area"].ToString(), dt.Rows[0]["Per_Country"].ToString(), dt.Rows[0]["Per_District"].ToString(), dt.Rows[0]["Per_HNO"].ToString(), dt.Rows[0]["Per_Phno"].ToString(), dt.Rows[0]["Per_Pin"].ToString(), dt.Rows[0]["Per_Post"].ToString(), dt.Rows[0]["Per_State"].ToString());

                        stu.CorrAddress = new Address(dt.Rows[0]["Corr_Area"].ToString(), dt.Rows[0]["Corr_Country"].ToString(), dt.Rows[0]["Corr_District"].ToString(), Export.ToTitle(dt.Rows[0]["Corr_HNO"].ToString()), dt.Rows[0]["Corr_Phno"].ToString(), dt.Rows[0]["Corr_Pin"].ToString(), dt.Rows[0]["Corr_Post"].ToString(), dt.Rows[0]["Corr_State"].ToString());

                        stu.EmergencyConact = new EmergencyConact(Export.ToTitle(dt.Rows[0]["Emergency_Person_Name"].ToString()), dt.Rows[0]["Emergency_Person_City"].ToString(), dt.Rows[0]["Emergency_Person_Relationship"].ToString(), dt.Rows[0]["Emergency_Person_Mbno"].ToString());


                        stu.Educations = new List<Education>() {
                        new Education("10th",dt.Rows[0]["High_RNo"].ToString(),dt.Rows[0]["High_Stream"].ToString(),dt.Rows[0]["High_Board"].ToString(),dt.Rows[0]["High_School"].ToString(),dt.Rows[0]["High_Year"].ToString(),dt.Rows[0]["High_Subjects"].ToString(),dt.Rows[0]["High_Max_Marks"].ToString(),dt.Rows[0]["High_Marks_Obt"].ToString(),dt.Rows[0]["High_Per"].ToString(),Export.GetCouStateDistrict(dt.Rows[0]["High_City"].ToString(),"Country"),Export.GetCouStateDistrict(dt.Rows[0]["High_City"].ToString(),"State"),Export.GetCouStateDistrict(dt.Rows[0]["High_City"].ToString(),"District")),

                        new Education("12th",dt.Rows[0]["Inter_RNo"].ToString(),dt.Rows[0]["Inter_Stream"].ToString(),dt.Rows[0]["Inter_Board"].ToString(),dt.Rows[0]["Inter_School"].ToString(),dt.Rows[0]["Inter_Year"].ToString(),dt.Rows[0]["Inter_Subjects"].ToString(),dt.Rows[0]["Inter_Max_Marks"].ToString(),dt.Rows[0]["Inter_Marks_Obt"].ToString(),dt.Rows[0]["Inter_Per"].ToString(),Export.GetCouStateDistrict(dt.Rows[0]["Inter_City"].ToString(),"Country"),Export.GetCouStateDistrict(dt.Rows[0]["Inter_City"].ToString(),"State"),Export.GetCouStateDistrict(dt.Rows[0]["Inter_City"].ToString(),"District")),

                         new Education("Graduation",dt.Rows[0]["Grad_RNo"].ToString(),dt.Rows[0]["Grad_Stream"].ToString(),dt.Rows[0]["Grad_Board"].ToString(),dt.Rows[0]["Grad_School"].ToString(),dt.Rows[0]["Grad_Year"].ToString(),dt.Rows[0]["Grad_Subjects"].ToString(),dt.Rows[0]["Grad_Max_Marks"].ToString(),dt.Rows[0]["Grad_Marks_Obt"].ToString(),dt.Rows[0]["Grad_Per"].ToString(),Export.GetCouStateDistrict(dt.Rows[0]["Grad_City"].ToString(),"Country"),Export.GetCouStateDistrict(dt.Rows[0]["Grad_City"].ToString(),"State"),Export.GetCouStateDistrict(dt.Rows[0]["Grad_City"].ToString(),"District")),

                         new Education("Post Graduation",dt.Rows[0]["PG_RNo"].ToString(),dt.Rows[0]["PG_Stream"].ToString(),dt.Rows[0]["PG_Board"].ToString(),dt.Rows[0]["PG_School"].ToString(),dt.Rows[0]["PG_Year"].ToString(),dt.Rows[0]["PG_Subjects"].ToString(),dt.Rows[0]["PG_Max_Marks"].ToString(),dt.Rows[0]["PG_Marks_Obt"].ToString(),dt.Rows[0]["PG_Per"].ToString(),Export.GetCouStateDistrict(dt.Rows[0]["PG_City"].ToString(),"Country"),Export.GetCouStateDistrict(dt.Rows[0]["PG_City"].ToString(),"State"),Export.GetCouStateDistrict(dt.Rows[0]["PG_City"].ToString(),"District"))
                        };
                    }
                }

            }
            return stu;
        }

        public static string GetCurrentSessin(string rollNo)
        {
            DataTable dt = ExecuteMe.Select("SELECT B.CurrentSession FROM student_semester A,campus_session_mapping B WHERE A.CampusCode=B.CampusCode and A.AdmissionSubSession=B.AdmissionSubSession AND A.MRollNo='" + rollNo + "' AND ApplicationCode=0 AND IsActive=1;", Connection.Attendance.ToString());
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else
            {
                return string.Empty;
            }
        }
        public static List<TimeTable> GetTimeTable(string roll, string date)
        {
            string studentId = GetStudentIdByRollNo(roll);
            if (roll.Contains("GLA"))
            {
                string query = "SELECT * from ((Select lectureno,extra1,CONCAT(extra3,'/',extra5,'/',buildingname,'/',roomno,' / ',classmode) 'building',extra4,employeename,batchid,C.Student_ID,IF(start_date>now(),'Y','N') 'IsFuture',start_date  from student_batch A, mytimetable B,student_master C where A.Batch_ID=B.batchid And A.Student_ID=C.Student_ID And C.Mode_GLAU_Rgno='" + roll + "' And end_date='" + date + "' ORDER BY start_date) UNION (Select lectureno,extra1,CONCAT(extra3,'/',extra5,'/',buildingname,'/',roomno,' / ',classmode) 'building',extra4,employeename,batchid,C.Student_ID,IF(start_date>now(),'Y','N') 'IsFuture',start_date  from emersion.student_batch A, emersion.mytimetable B,glauexam.student_master_exam C where A.Batch_ID=B.batchid And A.Student_ID=C.Student_ID And C.Student_ID='" + studentId + "' And end_date='" + date + "' ORDER BY start_date)) A  ORDER BY A.start_date;";
                DataTable dt = ExecuteMe.Select(query, Connection.Attendance.ToString());

                List<TimeTable> timeTables = dt.AsEnumerable().Select(x => new TimeTable(x["extra1"].ToString(), x["building"].ToString(), x["extra4"].ToString(), x["employeename"].ToString(), x["IsFuture"].ToString(), x["batchid"].ToString(), x["Student_ID"].ToString(), string.Empty, x["lectureno"].ToString(), date)).ToList();

                return timeTables;
            }
            else
            {
                string query = "SELECT * from ((Select lectureno,extra1,CONCAT(extra3,'/',extra5,'/',buildingname,'/',roomno,' / ',classmode) 'building',extra4,employeename,batchid,C.Student_ID,IF(start_date>now(),'Y','N') 'IsFuture',start_date  from student_batch A, mytimetable B,glauexam.student_master_exam C where A.Batch_ID=B.batchid And A.Student_ID=C.Student_ID And C.University_Roll_No='" + roll + "' And end_date='" + date + "' ORDER BY start_date) UNION (Select lectureno,extra1,CONCAT(extra3,'/',extra5,'/',buildingname,'/',roomno,' / ',classmode) 'building',extra4,employeename,batchid,C.Student_ID,IF(start_date>now(),'Y','N') 'IsFuture',start_date  from emersion.student_batch A, emersion.mytimetable B,glauexam.student_master_exam C where A.Batch_ID=B.batchid And A.Student_ID=C.Student_ID And C.Student_ID='" + studentId + "' And end_date='" + date + "' ORDER BY start_date)) A  ORDER BY A.start_date;";
                DataTable dt = ExecuteMe.Select(query, Connection.Attendance.ToString());

                List<TimeTable> timeTables = dt.AsEnumerable().Select(x => new TimeTable(x["extra1"].ToString(), x["building"].ToString(), x["extra4"].ToString(), x["employeename"].ToString(), x["IsFuture"].ToString(), x["batchid"].ToString(), x["Student_ID"].ToString(), string.Empty, x["lectureno"].ToString(), date)).ToList();

                return timeTables;
            }


        }
        /// <summary>
        /// Get Fee Stucture of Student by passing University Roll NO
        /// </summary>
        /// <param name="roll">Its accept</param>
        /// <returns>Return Academic Fee Details</returns>
        public static List<FeeStructure> GetFeeStructures(string roll)
        {
            List<FeeStructure> feeStructures = new List<FeeStructure>();
            DataTable dtId = ExecuteMe.Select("Select Student_ID from glauexam.student_master_exam where Student_ID=" + GetStudentIdByRollNo(roll), Connection.Attendance.ToString());
            if (dtId.Rows.Count <= 0)
            {
                return feeStructures;
            }
            else
            {
                List<FeeStructureAndStatus> FeeList = Export.StudentCurrentFeeStructureWithStatus(dtId.Rows[0][0].ToString());
                feeStructures = FeeList.Select(x => new FeeStructure(x.FeeType, x.FeeMode, x.Required, x.Deposite, x.Scholership, x.SemBalance, x.SemStatus)).ToList();
                return feeStructures;
            }
        }

        public static List<PaymentHistory> GetPaymentHistory(string roll, string feeOf = "All")
        {
            List<PaymentHistory> paymentHistories = new List<PaymentHistory>();
            string id = string.Empty, rgno = string.Empty, cond = string.Empty;
            DataTable dt = ExecuteMe.Select("Select A.Student_ID,Mode_GLAU_Rgno from glauexam.student_master_exam A, gla_student_management.student_master B where A.Student_ID=" + GetStudentIdByRollNo(roll) + " And A.Student_ID=B.Student_ID", Connection.Attendance.ToString());
            if (dt.Rows.Count <= 0)
            {
                return paymentHistories;
            }
            else
            {
                id = dt.Rows[0][0].ToString();
                rgno = dt.Rows[0][1].ToString();
            }
            if (feeOf != "All") { cond = " and ChallanFor='" + feeOf + "'"; }
            dt = ExecuteMe.Select("Select ChallanFor 'FFETYPE',CAST(if(LEFT(PaymentMode,4)='Net','Net B.',LEFT(PaymentMode,4)) as CHAR) as 'FEEMODE',BankName,CAST(Amount as CHAR) 'TOTAL',CAST(IFNULL(CAST(DATE_FORMAT(IF(MaturedOn is not null,MaturedOn,ProcessedOn),'%d %b') as CHAR),'---') as CHAR) 'ON',CAST(IF(A.`Status`='Success','Success',CAST(IF(A.`Status`='In-Process','In-Proc.','Reject') as CHAR)) as CHAR)  as 'Status' from fee_management.payment_transactions A, student_semester B where A.Student_ID in ('" + id + "','" + rgno + "') " + cond + " And A.Student_Id=B.Student_ID And A.`Status` in ('In-Process','Success','Aborted') And A.`Session`>=B.MySes ORDER BY DoneOn ,ChallanFor", Connection.Attendance.ToString());
            if (dt.Rows.Count > 0)
            {
                paymentHistories = dt.AsEnumerable().Select(x => new PaymentHistory(x["FFETYPE"].ToString(), x["FEEMODE"].ToString(), x["TOTAL"].ToString(), x["ON"].ToString(), x["Status"].ToString())).ToList();
            }
            return paymentHistories;
        }
        public static List<StudentCurrentSubject> GetStudentCurrentSubject(string roll)
        {
            List<StudentCurrentSubject> studentCurrentSubjects = new List<StudentCurrentSubject>();
            string studentId = GetStudentIdByRollNo(roll);
            DataTable dataTable = ExecuteMe.Select("SELECT A.*,IFNULL(B.Attended,0) 'Attended',IFNULL(B.Held,0) 'Held',IFNULL(B.`Leave`,0) 'Leave',IFNULL(B.Total,0) 'Total',IFNULL(B.LecPer,0) 'LecPer' from (Select A.Student_ID,A.Batch_ID,A.Subject_Code,A.Subject_Name,A.Employee_ID,A.Type,IF(SUBSTRING_INDEX(A.Batch_ID,'#',-1)='All','Lecture',IF(SUBSTRING_INDEX(A.Batch_ID,'#',-1) like 'L%','Lab','Tutorial'))'LecType',A.Credit,GROUP_CONCAT(DISTINCT REPLACE(A.Employee_Name,'  ',' ') SEPARATOR ',') 'EmpName' from (Select B.Subject_Code,Student_ID,A.Batch_ID,D.Subject_Name,D.Type,D.Credit,C.Employee_Name,C.Employee_ID from student_batch A, employee_section_subject_mapping B,employee_master C,subject_master D where Student_ID='" + studentId + "' And A.Batch_ID=B.Batch_ID And B.Employee_ID=C.Employee_ID And B.Subject_Code=D.Subject_Code) A GROUP BY A.Subject_Code ORDER BY A.Type DESC,A.Subject_Code) A LEFT JOIN (SELECT SUBSTRING_INDEX(SUBSTRING_INDEX(B.Batch_ID,'#',4),'#',-1) 'Sub',SUM(IF(A.`Status`!='L',A.`Status`,0)) 'Attended',SUM(IF(A.`Status`!='L',B.`Weight`,0)) 'Held',SUM(IF(A.`Status`='L',1,0)) 'Leave',SUM(B.Weight) 'Total',ROUND(SUM(IF(A.`Status`!='L',A.`Status`,0))/SUM(IF(A.`Status`!='L',B.`Weight`,0))*100,2) 'LecPer' from lecture_master B, lecture_attendance A where A.Lecture_ID=B.Lecture_ID And A.Student_ID='" + studentId + "' GROUP BY SUBSTRING_INDEX(SUBSTRING_INDEX(B.Batch_ID,'#',4),'#',-1)) B on A.Subject_Code=B.Sub;", Connection.Attendance.ToString());
            if (dataTable.Rows.Count > 0)
            {
                studentCurrentSubjects = dataTable.AsEnumerable().Select(x => new StudentCurrentSubject(x["Student_ID"].ToString(), x["Batch_ID"].ToString(), x["Subject_Code"].ToString(), x["Subject_Name"].ToString(), x["Employee_ID"].ToString(), x["EmpName"].ToString(), x["Type"].ToString(), x["lecType"].ToString(), x["Credit"].ToString(), Convert.ToInt32(x["Attended"].ToString()), Convert.ToInt32(x["Held"].ToString()), Convert.ToInt32(x["Leave"].ToString()), Convert.ToInt32(x["Total"].ToString()), Convert.ToDouble(x["LecPer"].ToString()))).ToList();
            }

            return studentCurrentSubjects;
        }

        public static List<Hierarchy> GetAcademicHierarchy(string roll)
        {
            List<Hierarchy> hierarchy = new List<Hierarchy>();

            string id = GetStudentIdByRollNo(roll);
            DataTable dataTable = ExecuteMe.Select("Select A.ForPost,A.first_name,A.emailid,A.contactno,A.subject,A.EmpCode,Gender from ((select Distinct PostName 'ForPost',first_name,'' as 'emailid','' as 'contactno','No' as 'subject',ForLevel,C.employee_code 'EmpCode',C.gender  from student_semester A, myhierarchy B,salary_management.emp_master C where B.Employee_Code=C.employee_code And A.CampusCode=B.CampusCode And A.Student_ID='" + id + "' And B.HierarchyType='Academic' And ForLevel>2 And A.Course_Code=B.Course_Code And A.Semester=B.Semester ORDER BY ForLevel) UNION (select 'Class Advisor' As 'post',UPPER(Employee_Name) 'Name',CAST(IFNULL(Email_ID,'---') as CHAR) 'email',CAST(IFNULL(Contact_No,'---') as CHAR) 'Contacts','Class Advisor' as 'subject',98,C.Employee_ID 'EmpCode',C.Gender from classadvisor_section A, section_master B,employee_master C where A.Employee_ID=C.Employee_ID AND A.Section_ID=B.Section_ID And B.Student_ID='" + id + "') UNION (select 'Faculty' aS 'post',UPPER(Employee_Name) 'Name',CAST(IFNULL(Email_ID,'---') as CHAR) 'email',CAST(IFNULL(Contact_No,'---') as CHAR) 'Contacts',CAST(GROUP_CONCAT(DISTINCT SUBSTRING_INDEX(SUBSTRING_INDEX(A.Subject_Name,'#',4),'#',-1) SEPARATOR '\n') as CHAR) 'Subjects',99,C.Employee_ID 'EmpCode',C.Gender from employee_section_subject_mapping A,student_batch  B,employee_master C where A.Employee_ID=C.Employee_ID AND A.Batch_ID=B.Batch_ID And B.Student_ID='" + id + "' GROUP BY A.Employee_ID ORDER BY A.Batch_ID)) A ORDER BY A.ForLevel", Connection.Attendance.ToString());
            if (dataTable.Rows.Count > 0)
            {
                hierarchy = dataTable.AsEnumerable().Select(x => new Hierarchy("Academic", x["ForPost"].ToString(), x["first_name"].ToString(), x["EmpCode"].ToString(), x["emailid"].ToString(), (x["Gender"].ToString().ToUpper() == "MALE" ? x["contactno"].ToString() : "**********"), x["subject"].ToString())).ToList();
            }
            return hierarchy;
        }

        public static string GetStudentIdByRollNo(string UniversityRollNo)
        {
            string studentId = string.Empty;
            if (UniversityRollNo.Contains("GLA"))
            {
                DataTable dt1 = ExecuteMe.Select("select Student_ID from student_master WHERE Mode_GLAU_Rgno='" + UniversityRollNo + "'", Connection.Attendance.ToString());
                if (dt1.Rows.Count > 0)
                {
                    studentId = dt1.Rows[0][0].ToString();
                }
            }
            else
            {
                DataTable dataTable = ExecuteMe.Select("SELECT Student_ID FROM student_semester WHERE MRollNo='" + UniversityRollNo + "'", Connection.Attendance.ToString());
                if (dataTable.Rows.Count > 0)
                {
                    studentId = dataTable.Rows[0][0].ToString();
                }
            }
            return studentId;
        }

        public static List<Notification> GetDashBoardNotification(string UniversityRollNo)
        {
            List<Notification> notifications = new List<Notification>();

            DataTable dataTable = ExecuteMe.Select("SELECT A.*,B.employee_code,B.first_name,B.deisgnation FROM (Select UniversityRollNo,TransactionID, ComeFrom as  'Category', SeenStatus , DATE_FORMAT(MessageOn,'%d %b') 'Start',DATE_FORMAT(MessageOn,'%d %b') 'End',Caption,Message,IF(Attachment=0,'No',CONCAT('http://glauniversity.in/Students/EventCalendar/Advertisement/',FileName,AttachmentType)) as 'Image',IF((VideoLink is NULL or VideoLink=''),'No',VideoLink) 'Video',MessageOn as 'StartOn',DATE_FORMAT(MessageOn,'%d.%m.%Y') as 'UploadedOn',UploadedBy,AttachmentType from notice_logs_external where UniversityRollNo='" + UniversityRollNo + "'  ORDER BY MessageOn DESC, UpdatedOn Desc LIMIT 150) A LEFT JOIN salary_management.emp_master B on  A.UploadedBy=B.employee_code;", Connection.Attendance.ToString());

            if (dataTable.Rows.Count > 0)
            {
                notifications = dataTable.AsEnumerable().Select(x => new Notification(Convert.ToInt32(x["TransactionID"].ToString()), x["Category"].ToString(), Convert.ToInt16(x["SeenStatus"].ToString()), x["Start"].ToString(), x["End"].ToString(), x["Caption"].ToString(), x["Message"].ToString(), x["Image"].ToString(), "", x["Video"].ToString(), x["StartOn"].ToString(), x["UploadedOn"].ToString(), x["AttachmentType"].ToString())).ToList();

                string query = string.Empty;
                string curSession = Export.GetCurrentSessionByStidOrRollNo(UniversityRollNo, Application.AMS);
                foreach (Notification row in notifications)
                {
                    query = query + " ('" + curSession + "','" + UniversityRollNo + "','" + row.Id + "',now(),'" + HttpContext.Current.Request.UserHostAddress + "@172" + "','Notice'),";
                }
                if (query.Length > 0)
                {
                    ExecuteMe.DeleteInsertUpdate("insert into notice_logs (`Session`,UniversityRollNo,NoticeId,SeenOn,SeenFrom,NoticeType) values " + query.Substring(0, query.Length - 1), Connection.Attendance.ToString());

                    ExecuteMe.DeleteInsertUpdate("update notice_logs_external set SeenStatus=1,SeenOn=now(),SeenFrom='" + HttpContext.Current.Request.UserHostAddress + "' where UniversityRollNo='" + UniversityRollNo + "' And SeenStatus=0;", Connection.Attendance.ToString());
                }
            }
            return notifications;
        }

        public static string GetNotifications(string UniversityRollNo)
        {
            string curentSession = Export.GetCurrentSession(UniversityRollNo, Application.AMS);

            string query = "Select * from ((Select DISTINCT TransactionID, UploadedByID, UploadedByName, DATE_FORMAT(StartOn,'%d %b') 'Start',DATE_FORMAT(ExpireOn,'%d %b') 'End',Caption,Message,IF(IsContainImage= 'No','', CAST(CONCAT('http://glauniversity.in/Students/Notices/', CAST(GroupNo as CHAR) ,IsContainImage) as CHAR)) 'Image',StartOn,UploadedOn from glauexam.student_master_exam A, section_master B , notice C where A.University_Roll_No='" + UniversityRollNo + "' And C.`Session`='" + curentSession + "' And A.Student_ID=B.Student_ID And B.Section_ID= C.Section And C.`Status`!='Deleted' And (DATE(now())>=C.StartOn And DATE(now())<=C.ExpireOn) ORDER BY StartOn DESC, UploadedOn Desc) UNION (Select TransactionID, UploadedByID, UploadedByName, DATE_FORMAT(StartOn,'%d %b') 'Start',DATE_FORMAT(ExpireOn,'%d %b') 'End',Caption,Message,IF(IsContainImage= 'No','', CONCAT('http://glauniversity.in/Students/Notices/', GroupNo, IsContainImage)) 'Image',StartOn,UploadedOn from glauexam.student_master_exam A, student_semester B, course C, notice D where A.University_Roll_No='" + UniversityRollNo + "' And A.Student_ID=B.Student_ID And B.Course_Code= C.`Code` And C.Main= D.Course And C.Tag= D.Branch And B.Semester= D.Semester And D.Section= 'All' And D.`Session`='" + curentSession + "' And D.`Status`!='Deleted' And (DATE(now())>=D.StartOn And DATE(now())<=D.ExpireOn) ORDER BY D.StartOn DESC, D.UploadedOn Desc)) A where A.TransactionID not in (Select NoticeId from notice_logs where `Session`='" + curentSession + "' And UniversityRollNo = '" + UniversityRollNo + "' And NoticeType='Notice')";
            DataTable dt1 = ExecuteMe.Select(query, Connection.Attendance.ToString());

            DataTable D = ExecuteMe.Select("(Select TransactionID, ComeFrom as  'UploadedByID', ComeFrom as 'UploadedByName', DATE_FORMAT(MessageOn,'%d %b') 'Start',DATE_FORMAT(MessageOn,'%d %b') 'End',Caption,Message,'No' as 'Image',MessageOn as 'StartOn',UpdatedOn as 'UploadedOn' from notice_logs_external where UniversityRollNo='" + UniversityRollNo + "' And SeenStatus=0)", Connection.Attendance.ToString());

            DataTable D1 = ExecuteMe.Select("Select Id as 'TransactionID', 'GLA University' as  'UploadedByID', 'GLA University' as 'UploadedByName', DATE_FORMAT(AddedOn,'%d %b') 'Start',DATE_FORMAT(EventDate,'%d %b') 'End','Highlights' as 'Caption',Title as 'Message','Yes' as 'Image',DATE(AddedOn) as 'StartOn',DATE(AddedOn) as 'UploadedOn'  from wall_summary where `Status`='Active' And Type='Poster' And Id not in (Select NoticeId from notice_logs where UniversityRollNo = '" + UniversityRollNo + "' And NoticeType='Highlight')", Connection.Attendance.ToString());

            if (dt1.Rows.Count > 0 || D.Rows.Count > 0 || D1.Rows.Count > 0)
            {
                return "You have " + (dt1.Rows.Count + D.Rows.Count + D1.Rows.Count) + " new notification" + ((dt1.Rows.Count + D.Rows.Count + D1.Rows.Count) > 1 ? "s" : "");
            }
            else
            {
                return "No";
            }
        }

        public static ResultHead GetResultSemester(string rollno)
        {
            ResultHead resultHead = new ResultHead();
            ResultBasic res = new ResultBasic();

            Controllers.MyAccountController myAccountController = new Controllers.MyAccountController();
            res = myAccountController.details_bind(rollno);
            resultHead.Message = res.Message;
            if (res.Message == "No")
            {
                resultHead.Semester = myAccountController.loadSemester(rollno, res.ResultType, res.ResultMode, res.SemesterType);
            }
            return resultHead;
        }

        public static object GetResultSemWise(string value, string rollNumber)
        {
            Controllers.MyAccountController myAccountController = new Controllers.MyAccountController();
            return myAccountController.GetResultSememsterWise(rollNumber, value);
        }

        public static List<LibraryTransaction> GetLibraryTransactions(string rollno)
        {
            List<LibraryTransaction> libraryTransactions = new List<LibraryTransaction>();

            string q = "Select D.title as 'Title', author 'Author', copyrightdate 'Pub', CONCAT(IF(B.type= 'issue','Issued on ','Return On '),CAST(DATE_FORMAT(B.datetime,'%d %b, %Y') as CHAR)) 'Issued','NA' as 'Due','NA' as 'Status' from borrowers A, statistics B, items C, biblio D where A.userid='" + rollno + "' And A.borrowernumber= B.borrowernumber And B.itemnumber= C.itemnumber And C.biblionumber= D.biblionumber And datetime>=DATE_SUB(now(),INTERVAL 3 MONTH) ORDER BY datetime DESC;";
            DataTable dt = ExecuteMe.Select(q, Connection.Library.ToString());

            q = "Select D.title as 'Title', author 'Author', IFNULL(copyrightdate,0) 'Pub', DATE_FORMAT(B.issuedate,'%d %b, %Y') 'Issued',DATE_FORMAT(B.date_due,'%d %b, %Y') 'Due',if(DATE(B.date_due)>=DATE(now()),'Ok','Nok') 'Status' from borrowers A, issues B, items C, biblio D where A.userid='" + rollno + "' And A.borrowernumber= B.borrowernumber And B.itemnumber= C.itemnumber And C.biblionumber= D.biblionumber  ORDER BY issuedate, date_due;";
            DataTable dt1 = ExecuteMe.Select(q, Connection.Library.ToString());

            if (dt1.Rows.Count > 0)
            {
                for (int k = 0; k < dt1.Rows.Count; k++)
                {
                    DataRow DR = dt.NewRow();
                    for (int s = 0; s < dt1.Columns.Count; s++)
                    {
                        DR[s] = dt1.Rows[k][s].ToString();
                    }
                    dt.Rows.Add(DR);
                }
            }

            if (dt.Rows.Count > 0)
            {
                libraryTransactions = dt.AsEnumerable().Select(x => new LibraryTransaction(x["Title"].ToString(), x["Author"].ToString(), x["Pub"].ToString(), x["Due"].ToString(), x["Status"].ToString(), x["Issued"].ToString())).ToList();
            }

            return libraryTransactions;
        }

        public static List<HomeAttendance> GetSubjectWiseAttendance(string batchId, string rollNo)
        {
            List<HomeAttendance> alist = new List<HomeAttendance>();
            bool attend = Export.BarrierStatus("Attendance");
            if (attend)
            {
                DataTable dt = ExecuteMe.Select("select CAST(DATE_FORMAT(Lecture_Date,'%d %b') as CHAR) 'Subjects',IF(`Status`='0','A',IF(`Status`='L','L','P')) 'Per',Topics,A.Lecture_ID,FeedbackComment,FeedbackRate  from lecture_master A, lecture_attendance B where A.Lecture_ID=B.Lecture_ID And B.Student_ID='" + GetStudentIdByRollNo(rollNo) + "' and Batch_ID like '%#" + batchId + "#%' ORDER BY Lecture_Date desc", "Student");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    alist.Add(new HomeAttendance
                    {
                        LecDate = dt.Rows[i]["Subjects"].ToString(),
                        Lec = dt.Rows[i]["Per"].ToString().ToUpper().Split(',').ToList(),
                        FeedbackRate = dt.Rows[i]["FeedbackRate"].ToString(),
                        FeedbackComment = dt.Rows[i]["FeedbackComment"].ToString(),
                        LecID = dt.Rows[i]["Lecture_ID"].ToString(),
                        Topic = dt.Rows[i]["Topics"].ToString().Split('@')[1],

                    });
                }
            }
            return alist;
        }

        public static List<TermMarks> GetTermMarks(string subjectCode, string rollNo)
        {
            List<TermMarks> list = new List<TermMarks>();
            string session = string.Empty, sid = string.Empty; string sem = string.Empty;
            if (Export.BarrierStatus("Exam"))
            {
                DataTable dtBasic = ExecuteMe.Select("SELECT Semester,Student_ID,CurrentSession FROM gla_student_management.student_semester A,gla_student_management.campus_session_mapping B  WHERE A.CampusCode=B.CampusCode and A.AdmissionSubSession=B.AdmissionSubSession AND B.ApplicationCode=0 and B.IsActive=1 AND MRollNo='" + rollNo + "'", Connection.Attendance.ToString());
                if (dtBasic.Rows.Count > 0)
                {
                    session = dtBasic.Rows[0]["CurrentSession"].ToString();
                    sid = dtBasic.Rows[0]["Student_ID"].ToString();
                    sem = dtBasic.Rows[0]["Semester"].ToString();
                }
                else
                {
                    return list;
                }
                int min1 = 20, min2 = 20, min3 = 40;
                int[] maxmarks = new int[] { 3 };
                DataTable dt_11 = ExecuteMe.Select("Select Mid1,Mid2,`End` from course_marks_structure A, student_semester B where A.`Code`=B.Course_Code And A.Semester=B.Semester And A.`Session`='" + session + "' And B.Student_ID=" + GetStudentIdByRollNo(rollNo), "Student");
                if (dt_11.Rows.Count > 0)
                {
                    min1 = Convert.ToInt32(dt_11.Rows[0]["Mid1"].ToString());
                    min2 = Convert.ToInt32(dt_11.Rows[0]["Mid2"].ToString());
                    min3 = Convert.ToInt32(dt_11.Rows[0]["End"].ToString());
                }

                DataTable dt = ExecuteMe.Select("Select * from term_lock", "Student");

                DataTable Marks = ExecuteMe.Select("Select 'First Term' as 'Term','" + min1 + "' as 'Max',Marks,SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',-2),'#',1) 'SuCode' from glauexam.marks_first_term WHERE `Session`='" + session + "'  AND University_Roll_No='" + rollNo + "' And Register_ID like '____#" + sem + "#" + subjectCode + "#%' UNION Select 'Mid Term' as 'Term','" + min2 + "' as 'Max',Marks,SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',-2),'#',1) 'SuCode' from glauexam.marks_mid_term WHERE `Session`='" + session + "'  AND University_Roll_No='" + rollNo + "' And Register_ID like '____#" + sem + "#" + subjectCode + "#%' UNION Select 'End Term' as 'Term','" + min3 + "' as 'Max',Marks,SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',-2),'#',1) 'SuCode' from glauexam.marks_end_term WHERE `Session`='" + session + "'  AND University_Roll_No='" + rollNo + "' And Register_ID like '____#" + sem + "#" + subjectCode + "#%'", "Exam");

                if (Marks.Rows.Count > 0)
                {
                    string[] Subs = Marks.AsEnumerable().Select(r => r.Field<string>("SuCode")).Distinct().ToArray();
                    Array.Sort(Subs);
                    foreach (string s in Subs)
                    {
                        TermMarks T = new Models.TermMarks();
                        T.M1 = "--";
                        T.M2 = "--";
                        T.M3 = "--";
                        T.SuCode = s;
                        T.M1Max = min1.ToString();
                        T.M2Max = min2.ToString();
                        T.M3Max = min3.ToString();

                        if (dt.Rows[0]["Hide_First_Term"].ToString() != "Activated")
                        {
                            DataRow[] DR = Marks.Select("Term='First Term' And SuCode='" + s + "'");
                            if (DR.Length > 0)
                            {
                                T.M1 = DR[0]["Marks"].ToString();
                            }
                        }

                        if (dt.Rows[0]["Hide_Mid_Term"].ToString() != "Activated")
                        {
                            DataRow[] DR = Marks.Select("Term='Mid Term' And SuCode='" + s + "'");
                            if (DR.Length > 0)
                            {
                                T.M2 = DR[0]["Marks"].ToString();
                            }
                        }

                        if (dt.Rows[0]["Hide_End_Term"].ToString() != "Activated")
                        {
                            DataRow[] DR = Marks.Select("Term='End Term' And SuCode='" + s + "'");
                            if (DR.Length > 0)
                            {
                                T.M3 = DR[0]["Marks"].ToString();
                            }
                        }

                        list.Add(T);
                    }

                }

            }
            return list;
        }

        public static List<PlacementRecord> GetPlacementRecords(string rollNo)
        {
            string studentId = GetStudentIdByRollNo(rollNo);
            DataTable dt = ExecuteMe.Select("Select A.ResultDeclaredOn,A.ResultRequired,A.`Status`, SUBSTRING_INDEX(B.`Session`,'-',1) 'Session',B.ReferenceNo,A.RecuitmentType,B.CompanyName,B.CompanyId,RelativePersonName,DATE_FORMAT(VisitFrom,'%d.%m.%Y') 'On',IF(RoundText='Selected',IF(PublishStatus='Published',RoundText,'Final Round'),RoundText) 'Round',RoundNo from placement_management.recruitment_approval_summary A, placement_management.recruitment_approval_participants B where A.ReferenceNo=B.ReferenceNo And A.`Status` in ('Pending','Approved') And  Student_ID='" + studentId + "' And A.ResultRequired='Yes' And A.RecuitmentType!='Internship' ORDER BY VisitFrom DESC", "Placement");
            List<PlacementRecord> list = new List<PlacementRecord>();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                PlacementRecord pR = new PlacementRecord();
                DataTable dt2 = ExecuteMe.Select("SELECT RoundName,RoundNo FROM recruitment_approval_rounds WHERE ReferenceNo='" + dt.Rows[i]["ReferenceNo"].ToString() + "' order By RoundNo", "Placement");
                pR.GoRoundName = dt.Rows[i]["Round"].ToString();
                int round = 0;

                if (dt.Rows[i]["RoundNo"].ToString() == "99" && dt.Rows[i]["ResultDeclaredOn"].ToString() != "" && dt.Rows[i]["ResultRequired"].ToString() == "Yes" && dt.Rows[i]["Status"].ToString() == "Approved")
                {
                    round = Convert.ToInt32(dt.Rows[i]["RoundNo"].ToString() + "9");
                }

                else
                {
                    round = Convert.ToInt32(dt.Rows[i]["RoundNo"].ToString());
                }
                pR.Enc = Export.Encrypt(studentId + "$" + dt.Rows[i]["ReferenceNo"].ToString());
                pR.GoRoundNo = round;
                pR.CompanyName = dt.Rows[i]["CompanyName"].ToString();
                pR.CompanyId = dt.Rows[i]["CompanyId"].ToString();
                pR.RelativePerson = dt.Rows[i]["RelativePersonName"].ToString();
                pR.Date = dt.Rows[i]["On"].ToString();
                pR.RefNo = dt.Rows[i]["ReferenceNo"].ToString();
                pR.Session = dt.Rows[i]["Session"].ToString();

                List<PlacementRound> pRou = new List<PlacementRound>();
                for (int j = 0; j < dt2.Rows.Count; j++)
                {
                    pRou.Add(new PlacementRound
                    {
                        RoundName = dt2.Rows[j]["RoundName"].ToString(),
                        RoundNo = Convert.ToInt32(dt2.Rows[j]["RoundNo"].ToString()),
                    });
                }
                pR.Round = pRou;
                if (round == 999)
                {
                    pR.Alumni = GetAlumni(pR.CompanyId, pR.Session);
                }
                list.Add(pR);
            }

            return list;
        }

        public static List<Alumni> GetAlumni(string companyId, string placementSession)
        {
            DataTable dt = ExecuteMe.Select("Select Year_Of_Passing,Tag,`Name`,Work_Email from alumni_management.company_list A, alumni_management.alumni_master B where A.Company_id=" + companyId + " And B.Work_Org is not NULL And A.Company_name=B.Work_Org  And B.Work_Org is not NULL And LENGTH(IFNULL(Work_Email,''))>5 And CAST(Year_Of_Passing as UNSIGNED)<" + placementSession + "  ORDER BY CAST(Year_Of_Passing as UNSIGNED) DESC,Tag,Name ", "Student");
            List<Alumni> list = new List<Alumni>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new Alumni
                {
                    Course = dt.Rows[i]["Tag"].ToString(),
                    Email = dt.Rows[i]["Work_Email"].ToString(),
                    Name = dt.Rows[i]["Name"].ToString(),
                    YOP = dt.Rows[i]["Year_Of_Passing"].ToString(),
                });
            }
            return list;
        }

        public static List<SyllabusM> GetSyllabus(string studentId)
        {
            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='Subject PDF'", Connection.Attendance.ToString());

            DataTable dt = ExecuteMe.Select("SELECT DISTINCT A.Subject_Code,A.Subject_Name,A.Credit,A.Type FROM subject_master A,student_batch B WHERE SUBSTRING_INDEX(SUBSTRING_INDEX(Batch_ID,'#',-2),'#',1)=A.Subject_Code AND B.Student_ID='" + studentId + "'", "Student");
            List<SyllabusM> list = new List<SyllabusM>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new SyllabusM
                {
                    SubCode = dt.Rows[i]["Subject_Code"].ToString(),
                    SubName = Export.ToTitle(dt.Rows[i]["Subject_Name"].ToString()),
                    SubTitle = dt.Rows[i]["Type"].ToString(),
                    Credit = dt.Rows[i]["Credit"].ToString(),
                    Url = dtUrl.Rows[0][0].ToString() + dt.Rows[i]["Subject_Code"].ToString().Trim().Replace(" ", "_") + ".pdf",
                });
            }

            return list;
        }

        public static List<ModuleApi> GetCourseContent(string BatchId, string studentId)
        {
            string[] splt = BatchId.Split('#');
            List<ModuleApi> mList = new List<ModuleApi>();
            string currentSession = Export.GetCurrentSession(studentId, Application.AMS);
            DataTable dt = ExecuteMe.Select("SELECT LDPId,Module,Topics,SUBSTRING_INDEX(UpdatedBy,'#',1) 'Code',SUBSTRING_INDEX(UpdatedBy,'#',-1) 'Name',GROUP_CONCAT(Subtopics SEPARATOR '#') 'subtopic' FROM section_ldp where  ParentKey!='-1'  And  Subject_Code='" + splt[3] + "' And Session ='" + currentSession + "' And Course_Code='" + splt[0] + "' And Semester='" + splt[1] + "' GROUP BY Topics order by MyOrder,UpdatedOn", "Student");

            List<ModuleApi> moduleList = dt.AsEnumerable().Select(x => x["Module"].ToString()).OrderBy(x => x).Distinct().ToList().
                Select(y =>
                new ModuleApi(currentSession, BatchId, y, (dt.AsEnumerable().Where(z => z["Module"].ToString() == y).Select(t => new TopicAPI(t["Topics"].ToString(), t["subtopic"].ToString().Split('#').ToArray())).ToList()))
                ).ToList();

            return moduleList;
        }

        #region Hostel
        public static List<HostelAttendance> GetHostelAttendance(string rollNo)
        {
            List<HostelAttendance> list = new List<Models.HostelAttendance>();
            DataTable dt = ExecuteMe.Select("SELECT hname,floor,roomno,roomtype,`Name`,DATE_FORMAT(date,'%d. %m .%Y') 'date',Attendance FROM boyshostelattendance.boyshostelattendance WHERE regno='" + rollNo + "' AND MONTH(date)=MONTH(NOW()) AND YEAR(date)=YEAR(NOW())", "HostelR");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new Models.HostelAttendance
                {
                    Date = dt.Rows[i]["date"].ToString(),
                    Floor = Export.ToTitle(dt.Rows[i]["floor"].ToString()),
                    Hostel = dt.Rows[i]["hname"].ToString(),
                    Name = Export.ToTitle(dt.Rows[i]["Name"].ToString()),
                    RoomNo = dt.Rows[i]["roomno"].ToString(),
                    RoomType = dt.Rows[i]["roomtype"].ToString(),
                    Status = dt.Rows[i]["Attendance"].ToString(),
                });
            }

            return list;
        }

        public static List<MessMenu> GetMessMenu(string rollNo)
        {
            List<MessMenu> list = new List<Models.MessMenu>();
            DataTable dt = ExecuteMe.Select("SELECT mess,MenuType,GROUP_CONCAT(MenuItem SEPARATOR '#') 'Item',DATE_FORMAT(menudate,'%d %b, %Y') 'dt',DAYNAME(menudate) 'dayName' FROM messstock.menumaster WHERE mess=(SELECT mess FROM hostelmaster WHERE regno='" + rollNo + "') AND MONTH(menudate)=MONTH(NOW()) AND YEAR(menudate)=YEAR(NOW()) GROUP BY MenuType,menudate ORDER BY mess,menudate,FIELD(MenuType,'Breakfast','Lunch','Snacks','Dinner');", "HostelR");

            string[] DTS = dt.AsEnumerable().Select(p => p.Field<string>("dt")).Distinct().ToArray();

            foreach (string s in DTS)
            {
                DataTable DRS = dt.AsEnumerable().Where(p => p.Field<string>("dt") == s).CopyToDataTable();
                for (int i = 0; i < DRS.Rows.Count; i++)
                {
                    Models.MessMenuSub MS = new MessMenuSub();
                    MS.MenuType = DRS.Rows[i]["MenuType"].ToString();
                    MS.Items = DRS.Rows[i]["Item"].ToString();

                    int ind = list.FindLastIndex(p => p.Date == s);
                    if (ind >= 0)
                    {
                        list[ind].Items.Add(MS);
                    }
                    else
                    {
                        MessMenu M = new Models.MessMenu();
                        M.Mess = DRS.Rows[i]["mess"].ToString();
                        M.Date = DRS.Rows[i]["dt"].ToString();
                        M.DayName = DRS.Rows[i]["dayName"].ToString();

                        M.Items = new List<MessMenuSub>();

                        M.Items.Add(MS);

                        list.Add(M);
                    }
                }

            }

            return list;
        }

        public static List<MessAcountBasic> GetMessAccount(string rollNo)
        {
            List<MessAcountBasic> list = new List<MessAcountBasic>();
            string studentId = GetStudentIdByRollNo(rollNo);
            DataTable dt = ExecuteMe.Select("Select A.*,MyYear from (select DISTINCT `Session`,Min(Semester) 'Sem' from fee_management.bills where Student_ID='" + studentId + "' And AppOn is NOT NULL GROUP BY `Session` ORDER BY `Session` ) A, gla_student_management.semtocourse B where A.Sem=B.Semester And B.Course_Code=(SELECT Course_Code FROM student_semester WHERE MRollNo='" + rollNo + "')", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dt2 = ExecuteMe.Select("select Distinct -(BroughtDown) 'opening',(IF(Paid is NULL,0,Paid)+IF(Rebate is NULL,0,Rebate)+IF(Security is NULL,0,Security)-IF(Excess is NULL,0,Excess)+Alumni+Extra1+Extra2) as 'Bal',(Full+Extra1R+Extra2R+AlumniR) as 'Full',Remarks from fee_management.fee_stored where `Session` ='" + dt.Rows[i]["Session"].ToString() + "'  And FeeOf='Mess' And Student_ID='" + studentId + "'", "Fee");
                DataTable dtH = ExecuteMe.Select("select Distinct Remarks from fee_management.fee_stored where `Session` ='" + dt.Rows[i]["Session"].ToString() + "'  And FeeOf='Hostel' And Student_ID='" + studentId + "';", "Fee");
                DataTable dtM = ExecuteMe.Select("select SUM(AppAmount) 'sum'  from fee_management.bills where Student_ID='" + studentId + "' And `Session`='" + dt.Rows[i]["Session"].ToString() + "' And AppOn is not NULL GROUP BY Student_ID,`Session` ORDER BY AppOn;", "Fee");
                list.Add(new MessAcountBasic
                {
                    Session = dt.Rows[i]["Session"].ToString(),
                    Year = dt.Rows[i]["MyYear"].ToString(),
                    FeeDeposite = dt2.Rows[0]["Bal"].ToString(),
                    OpeningBal = dt2.Rows[0]["opening"].ToString(),
                    TotalBill = dtM.Rows[0]["sum"].ToString(),
                    MessFee = dt2.Rows[0]["Full"].ToString(),
                    Seater = dtH.Rows[0]["Remarks"].ToString(),
                    Remark = dt2.Rows[0]["Remarks"].ToString(),
                    MyBal = ((Convert.ToInt32(dt2.Rows[0]["Bal"].ToString()) + Convert.ToInt32(dt2.Rows[0]["opening"].ToString())) - Convert.ToInt32(dtM.Rows[0]["sum"].ToString())).ToString(),
                });
            }
            return list;
        }
        public static List<MessFeeDetails> GetMessAcountDetails(string rollno, string session)
        {
            List<MessFeeDetails> list = new List<MessFeeDetails>();
            DataTable dt = ExecuteMe.Select("select DISTINCT '' as 'S.No.',`Month`,Col1 'Days',CAST(CONCAT(HostelName,' ( RoomNo : ',RoomNo,' )') as CHAR) 'Hostel',DATE_FORMAT(AppOn,'%b %d, %y') 'App. On',AppAmount 'Amount',ROUND(AppAmount/Col1,2) 'Avg' from fee_management.bills where Student_ID='" + GetStudentIdByRollNo(rollno) + "' And `Session`='" + session + "' And AppOn is not NULL ORDER BY AppOn;", "Fee");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new MessFeeDetails
                {
                    Ammount = Convert.ToInt32(dt.Rows[i]["Amount"].ToString()),
                    Avg = Convert.ToDouble(dt.Rows[i]["Avg"].ToString() == "" ? "0" : dt.Rows[i]["Avg"].ToString()),
                    Days = Convert.ToInt32(dt.Rows[i]["Days"].ToString()),
                    Hostel = dt.Rows[i]["Hostel"].ToString(),
                    Month = dt.Rows[i]["Month"].ToString(),
                });
            }
            return list;
        }

        public static ApiResponse HostelLeave(HostelLeave hl, string rollNo)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                if (string.IsNullOrEmpty(hl.LeaveType) || string.IsNullOrEmpty(hl.Place) || string.IsNullOrEmpty(hl.DateFrom) || string.IsNullOrEmpty(hl.DateTo) || string.IsNullOrEmpty(hl.Purpose) || string.IsNullOrEmpty(hl.LocalGNo) || string.IsNullOrEmpty(hl.LocalGAdd) || string.IsNullOrEmpty(hl.TimeFrom) || string.IsNullOrEmpty(hl.TimeTo))
                {
                    response.Status = "Error";
                    response.Message = "Required Parameter Missing";
                    return response;
                }
                DateTime dtTo = Convert.ToDateTime(hl.DateTo + " " + hl.TimeTo);
                DateTime dtFrom = Convert.ToDateTime(hl.DateFrom + " " + hl.TimeFrom);
                if (dtFrom > dtTo)
                {
                    response.Status = "Error";
                    response.Message = "Leave To Date Should Be Greater Than Leave From Date";
                    return response;
                }
                bool allow = false;
                DataTable dt = ExecuteMe.Select("SELECT leavetype,`status`,hostel_security_status,maingate_security_status,return_maingate_security_status,return_hostelsecurity_status FROM studentleave WHERE univroll='" + rollNo + "' AND status != 'Not-Permitted' ORDER BY id DESC LIMIT 1", "HostelR");//AND (`status`='Request' || hostel_security_status='Request' || maingate_security_status='Request' || return_maingate_security_status='Request' || return_hostelsecurity_status='Request')
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["leavetype"].ToString().ToUpper() == "OUTING" && dt.Rows[0]["status"].ToString() == "Request")
                    {
                        response.Status = "Error";
                        response.Message = "Sorry !! Your Previous " + dt.Rows[0]["leavetype"] + " Is Under Preccesing.Please Wait For Approval.";
                        return response;
                    }
                    else if (dt.Rows[0]["leavetype"].ToString().ToUpper() == "LEAVE" && dt.Rows[0]["status"].ToString() != "Not-Permitted" && (dt.Rows[0]["status"].ToString() == "Request" || dt.Rows[0]["hostel_security_status"].ToString() == "Request" || dt.Rows[0]["maingate_security_status"].ToString() == "Request" || dt.Rows[0]["return_maingate_security_status"].ToString() == "Request" || dt.Rows[0]["return_hostelsecurity_status"].ToString() == "Request"))
                    {
                        response.Status = "Error";
                        response.Message = "Sorry !! Your Previous " + dt.Rows[0]["leavetype"] + " Is Under Preccesing.Please Wait For Approval.";
                        return response;
                    }
                    else
                    {
                        allow = true;
                    }

                }
                else
                {
                    allow = true;
                }
                if (allow)
                {
                    string studentId = GetStudentIdByRollNo(rollNo);
                    DataTable dtA = ExecuteMe.Select("Select A.Subject_Code,ROUND(SUM(IF(A.`Status`!='L',A.`Status`,0))/SUM(IF(A.`Status`!='L',A.`Weight`,0))*100,2) 'LecPer' from (Select A.Batch_ID,A.Subject_Code,A.Subject_Name,A.Type,A.Credit,B.Type 'LecType',Weight,`Status`,DATE_FORMAT(Lecture_Date,'%d.%m.%Y') 'DShow',DATE_FORMAT(Lecture_Date,'%m/%d/%Y') 'DBack',Lecture_No from (Select B.Subject_Code,Student_ID,A.Batch_ID,D.Subject_Name,D.Type,D.Credit from student_batch A, employee_section_subject_mapping B,subject_master D where Student_ID='" + studentId + "' And A.Batch_ID=B.Batch_ID  And B.Subject_Code=D.Subject_Code) A, lecture_master B, lecture_attendance C where A.Batch_ID=B.Batch_ID And B.Lecture_ID=C.Lecture_ID And A.Student_ID=C.Student_ID) A GROUP BY A.Subject_Code ORDER BY A.Type DESC,A.Subject_Code", "Student");
                    string lec = "";
                    for (int i = 0; i < dtA.Rows.Count; i++)
                    {
                        lec += dtA.Rows[i][0].ToString() + " - " + dtA.Rows[i][1].ToString() + " % | ";
                    }
                    if (lec.Length > 0)
                    {
                        lec = lec.Substring(0, lec.Length - 1);
                    }
                    DataTable dts = ExecuteMe.Select("SELECT A.MobS,A.MobF,B.Lib_Code,A.RNo,A.`Name`,A.Main,TRIM(SUBSTRING_INDEX(A.Course,'-',-1)) 'Branch',A.Semester,A.MyCPI,TRIM(SUBSTRING_INDEX(A.PaidAmount,':',1)) 'Hostel',TRIM(SUBSTRING_INDEX(A.PaidAmount,':',-1)) 'RommNo',B.Corr_District,IF(B.Gender='FEMALE','F','M') 'Gender'  FROM registrations A,student_master B WHERE A.ID=B.Student_ID AND A.ID='" + studentId + "'", "Student");
                  
                    DataTable dtHostel = ExecuteMe.Select("SELECT hname,roomno FROM hostel_attendaance.hostelmaster WHERE regno='" + rollNo + "'", "HostelR");
                    
                    string hostel = "";
                    string roomNo = "";
                    if (dtHostel.Rows.Count > 0)
                    {
                        hostel = dtHostel.Rows[0]["hname"].ToString();
                        roomNo = dtHostel.Rows[0]["roomno"].ToString();
                    }

                    string val = "'" + dtFrom.ToString("yyyy-MM-dd HH:mm:ss") + "','" + dtTo.ToString("yyyy-MM-dd HH:mm:ss") + "','" + hl.Place.Replace("\\", "\\\\").Replace("'", "`").Replace("\"", "\\\"").Trim() + "','" + hl.Purpose.Replace("\\", "\\\\").Replace("'", "`").Replace("\"", "\\\"").Trim() + "','" + hl.LeaveType + "','" + rollNo + "','" + dts.Rows[0]["Name"].ToString() + "','" + dts.Rows[0]["Main"].ToString() + "','" + dts.Rows[0]["Branch"].ToString() + "','" + dts.Rows[0]["Semester"].ToString() + "','" + roomNo + "','" + hostel + "','" + dts.Rows[0]["MyCPI"].ToString() + "','" + lec + "','" + dts.Rows[0]["MobS"].ToString() + "','" + dts.Rows[0]["MobF"].ToString() + "','" + dts.Rows[0]["Lib_Code"].ToString() + "','" + dts.Rows[0]["Corr_District"].ToString() + "','" + dts.Rows[0]["Gender"].ToString() + "',now(),'" + hl.Application.Replace("\\", "\\\\").Replace("'", "`").Replace("\"", "\\\"").Trim() + "','" + hl.LocalGAdd.Replace("\\", "\\\\").Replace("'", "`").Replace("\"", "\\\"").Trim() + "','" + hl.LocalGNo + "','Request'";
                    string qu = "INSERT INTO studentleave(datefrom,dateto,place,purpose,leavetype,univroll,`name`,course,branch,`year`,roomno,hostelname,cpi,academic_att,mbno,mbnoh,librarycode,district,gender,launchdate,remark,local_guardian_add,local_mbno,`status`) VALUES(" + val + ")";
                    ExecuteMe.DeleteInsertUpdate(qu, "HostelR");
                    response.Status = "Success";
                    response.Message = "Your Request Successfully Submited.";
                    return response;
                }
                else
                {
                    response.Status = "Error";
                    response.Message = "Sorry !! Your Previous Leave Is Under Preccesing.Please Wait For Approval.";
                    return response;
                }

            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Sorry !! Something Going Wrong Please Try Again#" + ex.ToString();
                return response;
            }
        }

        public static List<HostelLeave> HostelLeaveDetails(string rollNo)
        {
            List<HostelLeave> hlist = new List<HostelLeave>();
            if (true)
            {
                string qu = "SELECT id,DATE_FORMAT(datefrom,'%d.%m.%Y %h:%i %p') 'dateFrom',DATE_FORMAT(dateto,'%d.%m.%Y %h:%i %p') 'dateTo',place,purpose,leavetype,remark 'application',DATE_FORMAT(launchdate,'%d.%m.%Y %h:%i %p') 'submitedOn',DATE_FORMAT(authorized_date, '%d.%m.%Y %h:%i %p') 'wardenOn',authorized_by 'Warden',`status` 'wardenSt',emp_remark 'wardenRemark',DATE_FORMAT(hostel_security_approval_date, '%d.%m.%Y %h:%i %p') 'hostelSOn',hostel_security_name 'hostelS',hostel_security_status 'hostelSSt',DATE_FORMAT(maingate_approval_date, '%d.%m.%Y %h:%i %p') 'mainGateOn',maingate_security_name 'mainGate',maingate_security_status 'mainGateSt',DATE_FORMAT(return_maingate_approval_date, '%d.%m.%Y %h:%i %p') 'returnMainGateOn',return_maingate_security_name 'returnMainGate',return_maingate_security_status 'returnMainGateSt',DATE_FORMAT(return_hostelsecurity_approval_date, '%d.%m.%Y %h:%i %p') 'returnHostelOn',return_hostelsecurity_name 'returnHostel',return_hostelsecurity_status 'returnHostelSt' FROM studentleave WHERE univroll = '" + rollNo + "' ORDER BY launchdate desc ";
                //AND ( `status`='Request' || hostel_security_status='Request' || maingate_security_status='Request' || return_maingate_security_status='Request' || return_hostelsecurity_status='Request')
                DataTable dth = ExecuteMe.Select(qu, "HostelR");
                for (int i = 0; i < dth.Rows.Count; i++)
                {
                    hlist.Add(new HostelLeave
                    {
                        Id = dth.Rows[i]["Id"].ToString(),
                        DateFrom = dth.Rows[i]["dateFrom"].ToString(),
                        DateTo = dth.Rows[i]["dateTo"].ToString(),
                        Place = dth.Rows[i]["place"].ToString(),
                        Purpose = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["purpose"].ToString().ToLower()),
                        LeaveType = dth.Rows[i]["leavetype"].ToString(),
                        Application = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["application"].ToString().ToLower()),
                        ApplyOn = dth.Rows[i]["submitedOn"].ToString(),

                        Warden = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["Warden"].ToString().ToLower()),
                        WardenOn = dth.Rows[i]["wardenOn"].ToString(),
                        WardenRemark = dth.Rows[i]["wardenRemark"].ToString(),
                        WardenSt = dth.Rows[i]["wardenSt"].ToString(),

                        Hostel = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["hostelS"].ToString().ToLower()),
                        HostelOn = dth.Rows[i]["hostelSOn"].ToString(),
                        HostelSt = dth.Rows[i]["hostelSSt"].ToString(),

                        HostelR = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["returnHostel"].ToString().ToLower()),
                        HostelROn = dth.Rows[i]["returnHostelOn"].ToString(),
                        HostelRSt = dth.Rows[i]["returnHostelSt"].ToString(),

                        MainGate = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["mainGate"].ToString().ToLower()),
                        MainGateOn = dth.Rows[i]["mainGateOn"].ToString(),
                        MainGateSt = dth.Rows[i]["mainGateSt"].ToString(),

                        MainGateR = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dth.Rows[i]["returnMainGate"].ToString().ToLower()),
                        MainGateROn = dth.Rows[i]["returnMainGateOn"].ToString(),
                        MainGateRSt = dth.Rows[i]["returnMainGateSt"].ToString(),
                    });
                }
            }
            return hlist;
        }
        public static ApiResponse DeleteHostelLeave(string id, string rollNo)
        {
            ApiResponse response = new ApiResponse();
            DataTable dt = ExecuteMe.Select("SELECT *,DATE_FORMAT(datefrom,'%d. %m .%Y %r') 'df',DATE_FORMAT(dateto,'%d. %m .%Y %r') 'dt' FROM studentleave WHERE id='" + id + "' AND (hostel_security_status='Request' )", "HostelR");
            if (dt.Rows.Count > 0)
            {
                ExecuteMe.DeleteInsertUpdate("update studentleave set status='Not-Permitted',authorized_date=now(),emp_remark='Canceled By Self',maingate_security_status='Not-Permitted',hostel_security_status='Not-Permitted',return_maingate_security_status='Not-Permitted',return_hostelsecurity_status='Not-Permitted'  where id='" + id + "'", "HostelR");
                if (dt.Rows[0]["status"].ToString() == "Permitted")
                {
                    string message = "Dear Sir/Ma'am,<br/><br/>Hostel " + dt.Rows[0]["leavetype"].ToString() + " of Name : " + dt.Rows[0]["name"].ToString() + "<br/>Course : " + dt.Rows[0]["course"].ToString() + "-" + dt.Rows[0]["branch"].ToString() + ",Year-" + dt.Rows[0]["year"].ToString() + "<br/> from " + dt.Rows[0]["df"].ToString() + " to " + dt.Rows[0]["dt"].ToString() + " has canceled by student.<br/><br/>FYI";
                    DataTable dtM = ExecuteMe.Select("SELECT DISTINCT email FROM employee_login_permission WHERE type='Warden' AND emptype='Non-Teaching Warden' AND hostel=(SELECT hname FROM hostelmaster WHERE regno='" + rollNo + "') ", "HostelR");
                    Parallel.ForEach(dtM.AsEnumerable(), row =>
                    {
                        Export.SendEmail(row["email"].ToString(), "glau.hostel@gla.ac.in", "host@4899", "Canceled hostel leave/outing", message);
                    });

                }
                response.Status = "Success";
                response.Message = "Leave/Outing Deleted Successfully.";
                return response;
            }
            else
            {
                response.Status = "Error";
                response.Message = "Sorry !! You Can Not Delete This Request Beacuse Leave/Outing Is Proceed";
                return response;
            }
        }
        #endregion

        public static List<get_Assignment_detail> GetStudentAssignment(string SubjectType, string batch_id, string univRoll)
        {

            var university_roll_no = univRoll;
            DataTable dt = ExecuteMe.Select("SELECT Student_ID FROM gla_student_management.student_semester WHERE MRollNo='" + university_roll_no + "' ", Connection.Attendance.ToString());

            string currentSession = Export.GetCurrentSession(univRoll, Application.AMS);

            List<get_Assignment_detail> list = new List<get_Assignment_detail>();
            if (SubjectType == "Theory")
            {

                DataTable dt1 = ExecuteMe.Select("select * from assignment_library_student WHERE `Session`='" + currentSession + "' and Student_ID='" + dt.Rows[0][0].ToString() + "' and Batch='" + batch_id + "'", Connection.Attendance.ToString());

                if (dt1.Rows.Count > 0)
                {
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        list.Add(new get_Assignment_detail
                        {
                            SubjectType = SubjectType,
                            AssignmentId = dt1.Rows[i]["AssignmentId"].ToString(),
                            batch_id = dt1.Rows[i]["Batch"].ToString(),
                            Status = dt1.Rows[i]["Status"].ToString(),
                            Caption = dt1.Rows[i]["Caption"].ToString(),
                            SubjectName = dt1.Rows[i]["SubjectName"].ToString(),
                            Module = dt1.Rows[i]["Module"].ToString(),
                            obtain_marks = dt1.Rows[i]["ObtMarks"].ToString(),
                            EID = dt1.Rows[i]["EID"].ToString(),
                            ExpireOn = dt1.Rows[i]["ExpireOn"].ToString(),
                            max_marks = dt1.Rows[i]["MaxMarks"].ToString(),

                        });
                    }

                }
                return list;


            }
            else if (SubjectType == "Practical")
            {

                DataTable dt1 = ExecuteMe.Select("select * from experiment_library_student WHERE `Session`='" + currentSession + "' and Student_ID='" + dt.Rows[0][0].ToString() + "' and Batch='" + batch_id + "'", Connection.Attendance.ToString());

                if (dt1.Rows.Count > 0)
                {

                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        list.Add(new get_Assignment_detail
                        {
                            SubjectType = SubjectType,
                            AssignmentId = dt1.Rows[i]["AssignmentId"].ToString(),
                            batch_id = dt1.Rows[i]["Batch"].ToString(),
                            Status = dt1.Rows[i]["Status"].ToString(),
                            Caption = dt1.Rows[i]["Caption"].ToString(),
                            SubjectName = dt1.Rows[i]["SubjectName"].ToString(),
                            Module = dt1.Rows[i]["Module"].ToString(),
                            obtain_marks = dt1.Rows[i]["ObtMarks"].ToString(),
                            EID = dt1.Rows[i]["EID"].ToString(),
                            ExpireOn = dt1.Rows[i]["ExpireOn"].ToString(),
                            max_marks = dt1.Rows[i]["MaxMarks"].ToString(),

                        });
                    }
                }


                return list;
            }
            else
            {
                return list;
            }

        }

        public static object UploadStudentAssignment(HttpPostedFile file, string EID, string sub_type, string university_roll_no)
        {
            var folderPath = "";
            string ParentUrl = Export.GetParentOfRoot();

            if (sub_type.Equals("Practical"))
            {
                folderPath = ParentUrl + ("/Students/LabExperiment/Solution/") + "/";
                if (System.IO.Directory.Exists(ParentUrl + ("/Students/LabExperiment/Solution/")) == false)
                {
                    System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/LabExperiment/Solution/"));
                }
            }
            if (sub_type.Equals("Theory"))
            {
                folderPath = ParentUrl + ("/Students/Assignments/Solution/") + "/";
                if (System.IO.Directory.Exists(ParentUrl + ("/Students/Assignments/Solution/")) == false)
                {
                    System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Assignments/Solution/"));
                }
            }

            byte[] fileBytes;
            byte[] pdfHeaderBytes = { 0x25, 0x50, 0x44, 0x46 };
            const int pdfHeaderLength = 4;
            var ext = Path.GetExtension(file.FileName);
            string mimeType = file.ContentType;

            if (ext.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {

                using (BinaryReader binaryReader = new BinaryReader(file.InputStream))
                {
                    byte[] headerBytes = binaryReader.ReadBytes(pdfHeaderLength);
                    fileBytes = binaryReader.ReadBytes(file.ContentLength);
                    if (!headerBytes.SequenceEqual(pdfHeaderBytes))
                    {
                        return "Invalid File";
                    }
                    else
                    {
                        file.SaveAs(folderPath + EID + ext);
                    }
                }
                if (sub_type == "Practical")
                {
                    ExecuteMe.DeleteInsertUpdate("update experiment_library_student SET `Status`='Submitted',SubmittedOn=NOW(),SubmittedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',SubmitType='" + ext + "' where EID='" + EID + "'", "student_management");
                }
                if (sub_type == "Theory")
                {
                    ExecuteMe.DeleteInsertUpdate("update assignment_library_student SET `Status`='Submitted',SubmittedOn=NOW(),SubmittedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',SubmitType='" + ext + "' where EID='" + EID + "'", "student_management");
                }
                return "Assignment Uploaded successfully";


            }
            else
            {
                return "Invalid File";
            }
        }

        public static object getImpAlert(string univ_rollno)
        {
            List<get_impAlert> alerts = new List<get_impAlert>();
            DataTable dt1 = ExecuteMe.Select("select Student_Id from gla_student_management.student_semester where MRollNo='" + univ_rollno + "'", "student_management");
            DataTable dt = ExecuteMe.Select("select A.CompanyName as name,visitTo,B.mytype as type,A.ReferenceNo from placement_management.recruitment_approval_participants A,placement_management.recruitment_approval_summary B where B.VisitFrom=DATE(NOW()) and B.`Status`='Approved' and A.UnivRNo='" + univ_rollno + "' and A.ReferenceNo=B.ReferenceNo", "Placement");
            string dp = dt1.Rows[0]["Student_Id"].ToString();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    alerts.Add(new get_impAlert
                    {
                        company_name = dt.Rows[i]["name"].ToString(),
                        visitTo = dt.Rows[i]["visitTo"].ToString(),
                        mytype = dt.Rows[i]["type"].ToString(),
                    });
                }
            }
            DataTable d = ExecuteMe.Select("select CONCAT(COUNT(*),'  Assignment Pending, Expired on Today Midnight') as name,SubjectName from gla_student_management.assignment_library_student where  Student_ID='" + dp + "' and `Status`='Pending' and DATE(ExpireOn)=DATE(NOW()) GROUP BY SubjectName ", "student_management");
            for (int i = 0; i < d.Rows.Count; i++)
            {
                alerts.Add(new get_impAlert
                {
                    company_name = d.Rows[i]["name"].ToString(),
                    mytype = d.Rows[i]["SubjectName"].ToString(),
                });
            }
            d = ExecuteMe.Select("select CONCAT(COUNT(*),'  Experiment Pending, Expired on Today Midnight') as name,SubjectName from gla_student_management.experiment_library_student where  Student_ID='" + dp + "'  and `Status`='Pending' and DATE(ExpireOn)=DATE(NOW()) GROUP BY SubjectName", "student_management");
            for (int i = 0; i < d.Rows.Count; i++)
            {
                alerts.Add(new get_impAlert
                {
                    company_name = d.Rows[i]["name"].ToString(),
                    mytype = d.Rows[i]["SubjectName"].ToString(),
                });
            }
            return alerts;
        }

        public static object getClubDetail()
        {

            List<getClubDetail> details = new List<getClubDetail>();
            int k = 0;
            DataTable dt1 = ExecuteMe.Select("select DISTINCT id,Clubname,Authority,AuthorityName,MobileNo,StartTime,ClosedTime from boyshostelattendance.clubdetails", "HostelR");
            if (dt1.Rows.Count > 0)
            {

                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    details.Add(new getClubDetail
                    {
                        id = dt1.Rows[i]["id"].ToString(),
                        Clubname = dt1.Rows[i]["Clubname"].ToString(),
                        Authority = dt1.Rows[i]["Authority"].ToString(),
                        AuthorityName = dt1.Rows[i]["AuthorityName"].ToString(),
                        MobileNo = dt1.Rows[i]["MobileNo"].ToString(),
                        StartTime = dt1.Rows[i]["StartTime"].ToString(),
                        ClosedTime = dt1.Rows[i]["ClosedTime"].ToString()
                    });
                }
            }

            return details;
        }

        public static object GetMyClub(string univRno)
        {
            int k = 0;
            List<myclub> list = new List<myclub>();
            DataTable dt1 = ExecuteMe.Select("select Univroll,Name,ClubName,Status,Wstatus,Authstatus from boyshostelattendance.clubmaster where Univroll='" + univRno + "' and `Status` in ('Request','Active')", "HostelR");
            if (dt1.Rows.Count > 0)
            {

                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    list.Add(new myclub
                    {
                        Univroll = dt1.Rows[i]["Univroll"].ToString(),
                        Name = dt1.Rows[i]["Name"].ToString(),
                        ClubName = dt1.Rows[i]["ClubName"].ToString(),
                        Status = dt1.Rows[i]["Status"].ToString(),
                        Wstatus = dt1.Rows[i]["Wstatus"].ToString(),
                        Authstatus = dt1.Rows[i]["Authstatus"].ToString()
                    });
                }

            }
            return list;
        }

        public static object clubRegistration(string univRno, string clubname)
        {
            DataTable d = ExecuteMe.Select("select count(*) from boyshostelattendance.clubmaster where Univroll='" + univRno + "' and ClubName='" + clubname + "'  and `Status` in ('Request','Active')", "HostelR");
            if (int.Parse(d.Rows[0][0].ToString()) > 0)
            {
                return "Sorry! You Are Already Registered In This CLUB";
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT count(*) from hostel_attendaance.hostelmaster where regno='" + univRno + "'", "HostelR");
                if (Convert.ToInt32(dt.Rows[0][0].ToString()) >= 1)
                {
                    string query = "";
                    DataTable dt2 = ExecuteMe.Select("SELECT ClubName from boyshostelattendance.clubmaster where Univroll='" + univRno + "' and `Status` in ('Request','Active')", "HostelR");
                    if (dt2.Rows.Count > 0)
                    {
                        return ("Sorry, You can not join more than one club which start time is same.");
                    }
                    else
                    {
                        query = "insert into boyshostelattendance.clubmaster(Univroll,Name,Course,Branch,Year,Mbnos,Mbnoh,hname,roomno,emailid,CreatedBy,CreatedOn,Status,ClubName)";
                        query += "SELECT regno,Name,Course,Branch,Year,mbnos,mbnoh,hname,roomno,email,CONCAT(regno,'-',Name),now(),'Request','" + clubname + "' from hostel_attendaance.hostelmaster where regno='" + univRno + "' and status='Reported'";
                        ExecuteMe.DeleteInsertUpdate(query, "HostelR");
                        return ("You have successfully registered in " + clubname);
                    }

                }
                else
                {
                    return ("NotApplicable");
                }
            }
        }

        #region forcashChallan
        public static List<FeeDetailList> GetCashChallanDetail(string UnivRoll)
        {
            List<FeeDetailList> feeDetailLists = new List<FeeDetailList>();
            DataTable dt = ExecuteMe.Select("select Student_ID,CampusCode,AdmissionSubSession from gla_student_management.student_semester where MRollNo='" + UnivRoll + "'", Connection.Attendance.ToString());
            if (dt.Rows.Count > 0)
            {
                string q = "select A.Session,A.ReferenceNo,A.RequestType,PaymentMode,AppStatus,B.ApprovedOn,B.Remark,B.EncFileName,A.ChallanFor,A.BankName,A.Amount,A.ProcessedOn,A.Status,B.Id,A.DoneOn from (select ReferenceNo,RequestType,Student_ID,ChallanFor,PaymentMode,BankName,Amount,ProcessedOn,Status,DoneOn,`Session` from fee_management.payment_transactions where PaymentMode in ('Cash','DD','Cheque','NEFT') AND DATE(DoneOn)>=DATE_SUB(DATE(NOW()),INTERVAL 10 DAY) and Student_ID='" + dt.Rows[0]["Student_ID"].ToString() + "' and `Status`='Pending') A left JOIN (select ReferenceNo, AppStatus, ApprovedOn, Remark,EncFileName,Id from fee_management.payment_challan_approval where Student_ID= '" + dt.Rows[0]["Student_ID"].ToString() + "') B on A.ReferenceNo = B.ReferenceNo ORDER BY A.ReferenceNo desc";//`Session`=(SELECT CurrentSession FROM campus_session_mapping WHERE IsActive=1 AND CampusCode=" + dt.Rows[0]["CampusCode"].ToString() + " AND AdmissionSubSession='" + dt.Rows[0]["AdmissionSubSession"].ToString() + "' AND ApplicationCode=0)
                DataTable d = ExecuteMe.Select(q, Connection.Attendance.ToString());
                for (int i = 0; i < d.Rows.Count; i++)
                {
                    feeDetailLists.Add(new FeeDetailList
                    {
                        RefNo = d.Rows[i]["ReferenceNo"].ToString(),
                        AppStatus = d.Rows[i]["AppStatus"].ToString(),
                        AppOn = d.Rows[i]["ApprovedOn"].ToString(),
                        Remark = d.Rows[i]["Remark"].ToString(),
                        ChallanFor = d.Rows[i]["ChallanFor"].ToString(),
                        BankName = d.Rows[i]["BankName"].ToString(),
                        Amount = d.Rows[i]["Amount"].ToString(),
                        ProcessedOn = d.Rows[i]["DoneOn"].ToString(),
                        Status = d.Rows[i]["Status"].ToString(),
                        EncFileName = d.Rows[i]["EncFileName"].ToString(),
                        Id = d.Rows[i]["Id"].ToString(),
                        PaymentMode = d.Rows[i]["PaymentMode"].ToString(),
                        Session = d.Rows[i]["Session"].ToString(),
                    });
                }
            }


            return feeDetailLists;
        }

        #endregion

        #region for first year

        public static object GetPersonalEducation(string studentrno)
        {
            DataTable dr3 = ExecuteMe.Select("select * from barriers", "Lms");
            if (dr3.Rows.Count <= 0 || dr3.Rows[0][0].ToString() != "Activated") return "Sorry! This Feature Has Been Temporarily Disabled";

            DataTable dt1 = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',B.CampusName,B.CampusCode  from lms.student_master_temp A,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '" + studentrno.ToUpper() + "'", "Lms");

            DataTable getcounssoler = ExecuteMe.Select("SELECT AssignedToName,Assigned_To,contactno FROM `lead_master` A,permission B where A.Assigned_To=B.EmpoyeeCode and GLARegNo='" + studentrno + "';", "Lms");
            List<object> counList = new List<object>();

            if (getcounssoler.Rows.Count > 0)
            {
                counList.Add(new
                {
                    Name = getcounssoler.Rows[0]["AssignedToName"].ToString(),
                    Contact = getcounssoler.Rows[0]["contactno"].ToString()
                });
            }
            var TextSlider = Export.GetPostersForApp("App. Poster - Text Slide", true);
            var ImageSlider = Export.GetPostersForApp("App. Poster - Events", false);
            DataTable generalContact = ExecuteMe.Select("select Value_2 from other_values where mode='App-General-Contact' and Type='Offline'", "Lms");
            string generalInfoContact = string.Empty;
            if (generalContact.Rows.Count > 0)
            {
                if (generalContact.Rows[0]["Value_2"].ToString() != "")
                {
                    generalInfoContact = generalContact.Rows[0]["Value_2"].ToString();
                }
            }
            string encstudentrno = Export.EncryptOrDecrypt(studentrno);

            DataTable ses = ExecuteMe.Select("select Session from signup_student_master_temp where Mode_GLAU_Rgno='" + studentrno + "'", "Lms");
            if (dt1.Rows.Count > 0)
            {
                DataTable validateStudentId = ExecuteMe.Select("select New_Student_ID from signup_student_master_temp where Mode_GLAU_Rgno='" + studentrno + "'", "Lms");
                if (validateStudentId.Rows[0][0].ToString() == "")
                {
                    string msg = "";

                    DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from student_master_temp A,lms.course B where Mode_GLAU_Rgno='" + studentrno + "' and A.Course=B.Course_Name and A.Branch=B.Branch And Session='" + ses.Rows[0][0].ToString() + "'", "Lms");

                    DataTable img = ExecuteMe.Select("SELECT EDoct_ID from gla_student_management.student_semester where Student_ID='" + validateStudentId.Rows[0][0].ToString() + "'", "Lms");
                    string imageid = "";
                    if (img.Rows.Count > 0)
                    {
                        DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' order by Tag", "Student");

                        DataRow[] DRS = dt31.Select("Tag='BaseUrlNewAdmissionPhoto'");

                        if (DRS.Length > 0)
                        {
                            if (dt1.Rows[0]["New_Student_ID"].ToString().Length > 0)
                            {
                                DataTable DocID = ExecuteMe.Select("SELECT EDoct_ID from gla_student_management.student_semester where Student_ID='" + dt1.Rows[0]["New_Student_ID"].ToString() + "'", "Attendance");
                                if (DocID.Rows.Count > 0 && DocID.Rows[0][0].ToString().Length > 0)
                                {
                                    imageid = DRS[0]["Site"] + "/" + img.Rows[0][0].ToString() + ".jpg";
                                }
                            }
                        }
                    }



                    string imageCode = "";
                    if (img.Rows.Count > 0)
                    {
                        imageCode = img.Rows[0][0].ToString();
                    }

                    List<object> list = new List<object>();
                    string course = "", AadharNo = string.Empty;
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
                        DataTable dtTemp = ExecuteMe.Select("SELECT MyUUIDNo FROM signup_student_master_temp WHERE Mode_GLAU_Rgno='" + studentrno + "' And Session='" + ses.Rows[0][0].ToString() + "'", "Lms");
                        if (dtTemp.Rows.Count > 0 && dtTemp.Rows[0]["MyUUIDNo"].ToString().Length > 0)
                        {
                            AadharNo = dtTemp.Rows[0]["MyUUIDNo"].ToString();
                        }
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
                        FirstName = Export.ToTitle(dt.Rows[0]["Student_FName"].ToString()),
                        LastName = Export.ToTitle(dt.Rows[0]["Student_LName"].ToString()),
                        MiddleName = Export.ToTitle(dt.Rows[0]["Student_MName"].ToString()),
                        FName = dt.Rows[0]["Father_Name"].ToString(),
                        DOB = dt.Rows[0]["DOB_Disp"].ToString(),
                        Category = dt.Rows[0]["Category"].ToString(),
                        SMobile = dt.Rows[0]["Corr_Mob_Student"].ToString(),
                        FMobile = dt.Rows[0]["Corr_Mob_Father"].ToString(),
                        Gender = Export.ToTitle(dt.Rows[0]["Gender"].ToString()),
                        SEmail = dt.Rows[0]["Email"].ToString(),
                        SubCategory = dt.Rows[0]["Other_Category"].ToString(),
                        RegNo = studentrno,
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
                        Tag = dt.Rows[0]["Tag"].ToString(),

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

                    return new { list = list, msg = msg, clist = csd, page = dt1.Rows[0]["New_Student_ID"].ToString() == "" ? "SecondStep" : "NoDues", Counssoler = getcounssoler, imgageid = imageid, TextSlider = TextSlider, ImageSlider = ImageSlider, generalInfoContact = generalInfoContact, EncId = encstudentrno };
                }
                else
                {
                    return "Nodues";
                }
            }
            else
            {
                DataTable dtB = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID,DATE_FORMAT(Academic_Last,'%d %b') 'Acad_Last',DATE_FORMAT(Resident_Last,'%d %b') 'Resi_Last',DATE_FORMAT(Educational_Last,'%d %b') 'Edu_Last' from signup_student_master_temp A,course B where A.Col1=B.`Code` AND A.Admission_Type=B.Admission_Type and  Mode_GLAU_Rgno='" + studentrno + "' And Session='" + ses.Rows[0][0].ToString() + "'", "Lms");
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
                        Name = textInfo.ToTitleCase(dtB.Rows[0]["Student_FName"].ToString()) + " " + textInfo.ToTitleCase(dtB.Rows[0]["Student_MName"].ToString()) + " " + textInfo.ToTitleCase(dtB.Rows[0]["Student_LName"].ToString()),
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
                        CourseRegistrationDoneOn = dtB.Rows[0]["CourseRegistrationDoneOn"].ToString(),
                        academicUpdate = dtB.Rows[0]["Acad_Last"].ToString(),
                        Tag = dtB.Rows[0]["Tag"].ToString(),
                        Address = Export.ToTitle(dtB.Rows[0]["Corr_HNO"].ToString().ToUpper()),
                        Aadhar = dtB.Rows[0]["MyUUIDNo"].ToString(),
                        Corr_Area = dtB.Rows[0]["Corr_Area"].ToString(),
                        Corr_District = dtB.Rows[0]["Corr_District"].ToString(),
                        Corr_State = dtB.Rows[0]["Corr_State"].ToString(),
                        Corr_Pin = dtB.Rows[0]["Corr_Pin"].ToString(),


                    });
                }

                List<object> list = new List<object>();
                DataTable dt = ExecuteMe.Select("Select DISTINCT Mode_GLAU_Rgno 'Reg',A.Course,A.Branch 'Branch',A.Semester 'Sem',DATE_FORMAT(CourseRegistrationDoneOn,'%d %b, %Y') 'DOR' from lms.signup_student_master_temp A, lms.course B where A.Course=B.Course_Name And IFNULL(A.Branch,'')=IFNULL(B.Branch,'') And A.Admission_Type=B.Admission_Type And A.Semester=B.Semester And A.Nature_Prog=B.Type And Mode_GLAU_Rgno='" + studentrno + "'  And CourseRegistrationDoneOn is not NULL ORDER BY CourseRegistrationDoneOn", "Lms");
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
                string br = "";
                if (dtB.Rows[0]["Branch"].ToString() != "")
                {
                    br = " And Branch='" + dtB.Rows[0]["Branch"].ToString() + "' ";
                }

                DataTable dt10 = ExecuteMe.Select("Select DISTINCT A.MinQualText 'Text',A.MinQual 'Value' from lms.course_eligibility A, lms.course B where A.`Code`=B.`Code` And A.Semester=B.Semester And IFNULL(Branch,'')!='Not Yet Decided' And CourseStatus='Active' And Type='" + dtB.Rows[0]["Nature_Prog"] + "' And Course_Name='" + dtB.Rows[0]["Course"].ToString() + "' " + br + " And LENGTH(TRIM(IFNULL(A.Semester,'')))>0  And A.Semester='" + dtB.Rows[0]["Semester"].ToString() + "' AND FIND_IN_SET('" + dtB.Rows[0]["CampusCode"].ToString() + "',A.CampusCodes) ORDER BY A.MinQual,A.MinQualText", "Lms");
                List<DropdownTextValue> minQua = new List<DropdownTextValue>();

                for (int i = 0; i < dt10.Rows.Count; i++)
                {
                    minQua.Add(new DropdownTextValue
                    {
                        Text = dt10.Rows[i]["Text"].ToString(),
                        Value = dt10.Rows[i]["Value"].ToString(),
                    });
                }

                DataTable fepayment = ExecuteMe.Select("select  PaymentMode,ReferenceNo,Amount,DoneOn,ExamStatus,BookedOn,ActualExamDate,ActualExamTime,ActualExamDistrict from signup_payment_transactions where student_id='" + studentrno + "' and Status='Success'", "Lms");
                List<object> feelist = new List<object>();
                for (int i = 0; i < fepayment.Rows.Count; i++)
                {
                    feelist.Add(new
                    {
                        PaymentMode = fepayment.Rows[i]["PaymentMode"].ToString(),
                        ReferenceNo = fepayment.Rows[i]["ReferenceNo"].ToString(),
                        Amount = fepayment.Rows[i]["Amount"].ToString(),
                        DoneOn = fepayment.Rows[i]["DoneOn"].ToString(),
                        ExamStatus = fepayment.Rows[i]["ExamStatus"].ToString(),
                        BookedOn = fepayment.Rows[i]["BookedOn"].ToString(),
                        ActualExamDate = fepayment.Rows[i]["ActualExamDate"].ToString(),
                        ActualExamTime = fepayment.Rows[i]["ActualExamTime"].ToString(),
                        ActualExamDistrict = fepayment.Rows[i]["ActualExamDistrict"].ToString(),
                    });
                }
                DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' order by Tag", "Student");

                DataRow[] DRS = dt31.Select("Tag='BaseUrlSignUpPhoto'");
                string imageid = "";
                if (DRS.Length > 0)
                {
                    imageid = DRS[0]["Site"] + "/" + studentrno.Trim().Replace("-", "_") + ".jpg";
                }



                return new { lb = basic, lpre = list, step = "FirstStep", minQua = minQua, feepayment = feelist, Counssoler = getcounssoler, imageid = imageid, TextSlider = TextSlider, ImageSlider = ImageSlider, generalInfoContact = generalInfoContact, EncId = encstudentrno };
            }


        }

        public static string getRendomCode()
        {
            Random res = new Random();
            String str = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            int size = 6;
            String randomstring = "";
            for (int i = 0; i < size; i++)
            {
                int x = res.Next(str.Length);
                randomstring = randomstring + str[x];
            }
            return randomstring;
        }

        public static object WhichStepToGoAtThePageLoad(string StudentRno)
        {
            DataTable dt = ExecuteMe.Select("Select New_Student_ID,Gender from lms.student_master_temp where Mode_GLAU_Rgno='" + StudentRno + "' And New_Student_ID is not null", "Lms");

            string step = "1";
            DataTable dt12 = ExecuteMe.Select("SELECT Academic_Last,Resident_Last,Educational_Last FROM student_master_temp WHERE Mode_GLAU_Rgno='" + StudentRno + "'", "Lms");
            if (dt12.Rows.Count > 0)
            { if (dt12.Rows[0]["Academic_Last"].ToString() != "") step = "2"; }
            if (dt12.Rows[0]["Resident_Last"].ToString() != "") { step = "3"; }
            if (dt12.Rows[0]["Educational_Last"].ToString() != "") { step = "4"; }
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["New_Student_ID"].ToString() != "")
                {
                    return "Complete";
                }

            }

            return step;
        }

        public static object Load_Education_Detail(string univ_Roll)
        {
            DataTable d = ExecuteMe.Select("select DISTINCT New_Student_ID,`Session` FROM lms.student_master_temp where  Mode_GLAU_Rgno='" + univ_Roll + "'", "LMS");

            List<SubmiTEducate> list2 = new List<SubmiTEducate>();
            List<ExamD> list3 = new List<ExamD>();
            if (d.Rows[0]["New_Student_ID"].ToString() != "")
            {
                load_profile_from_fms(list2, univ_Roll, d.Rows[0]["New_Student_ID"].ToString(), d.Rows[0]["Session"].ToString(), "LMS");
            }
            else
            {
                load_profile_from_lms(list2, univ_Roll, d.Rows[0]["Session"].ToString());
            }

            LoadEntranceSubmitted(list3, univ_Roll, d.Rows[0]["New_Student_ID"].ToString());
            List<SemDetails> exList = new List<SemDetails>();
            DataTable dt = ExecuteMe.Select("SELECT ExamType,ExamSem,MaxM,ObtM FROM student_graduationdetails WHERE GLARegistrationID='" + univ_Roll + "' ORDER BY MyOrder", "Lms");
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

            return new { list2, list3, exList, csd };
        }

        public static List<SubmiTEducate> load_profile_from_fms(List<SubmiTEducate> list, string regNo, string studentId, string AddSession, string callFrom)
        {

            string query = "Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID from gla_student_management.student_master_temp where Mode_GLAU_Rgno='" + regNo + "' And Session='" + AddSession + "'";
            DataTable dt = ExecuteMe.Select("Select *,DATE_FORMAT(DOB,'%m/%d/%Y') as 'DOB_Disp',New_Student_ID from gla_student_management.student_master_temp where Mode_GLAU_Rgno='" + regNo + "' And Session='" + AddSession + "'", "Lms");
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
        public static List<SubmiTEducate> load_profile_from_lms(List<SubmiTEducate> list, string regNo, string addsession)
        {

            DataTable dt = ExecuteMe.Select("Select *, DATE_FORMAT(DOB, '%m/%d/%Y') as 'DOB_Disp', New_Student_ID, DATE_FORMAT(Academic_Last, '%d %b') 'Acad_Last', DATE_FORMAT(Resident_Last, '%d %b') 'Resi_Last', DATE_FORMAT(Educational_Last, '%d %b') 'Edu_Last' from lms.student_master_temp where Mode_GLAU_Rgno = '" + regNo + "' And Session = '" + addsession + "'", "Lms");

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

        public static List<ExamD> LoadEntranceSubmitted(List<ExamD> list, string regno, string studentId)
        {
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
                        Url = (dt.Rows[i]["UploadedDocument"].ToString() == "1" ? ("http://glauniversity.in/Students/" + dt.Rows[i]["ExamName"].ToString() + "/" + Export.GenerateEncrypterFileName(studentId) + ".pdf") : "")
                    });
                }
            }
            return list;

        }

        public static object GenerateCoupon(string RollNo)
        {
            DataTable getContact = ExecuteMe.Select("select col1,Corr_Mob_Student from signup_student_master_temp where Mode_GLAU_Rgno='" + RollNo + "';", "Lms");
            if (getContact.Rows.Count > 0)
            {
                DataTable checkcouponCode = ExecuteMe.Select("SELECT DISTINCT couponcode,Userglaregno,UserContactNo,CouponCodeUsedOn,code FROM lms.signup_student_master_temp A,lms.course B,signup_request C where A.Mode_GLAU_Rgno=C.UserGLARegNo and A.Col1=B.`Code` and C.UserContactNo='" + getContact.Rows[0]["Corr_Mob_Student"].ToString() + "'", "Lms");

                var d = checkcouponCode.Select("code='" + getContact.Rows[0]["col1"].ToString() + "' and CouponCodeUsedOn is not null");

                if (d.Length > 0)
                {
                    return "Sorry! You Already Redeem Coupon Code With " + checkcouponCode.Rows[0]["Userglaregno"].ToString() + ". You Redeem Coupon Code Only OneTime. ";
                }
                else
                {

                    checkcouponCode = ExecuteMe.Select("SELECT  CouponCode FROM `signup_request` where  `Session` in (select Session FROM `signup_request` where UserGLARegNo='" + RollNo + "') and UserGLARegNo='" + RollNo + "'   ;", "Lms");

                    if (checkcouponCode.Rows[0][0].ToString() == "")
                    {
                        string code = getRendomCode();
                        ExecuteMe.DeleteInsertUpdate("UPDATE signup_request set CouponCode='" + code + "',CouponCodeGenerateOn=NOW() where UserGLARegNo='" + RollNo + "'", "Lms");
                        return code;
                    }
                    else
                    {
                        return checkcouponCode.Rows[0][0].ToString();
                    }



                }
            }
            else
            {
                return "Contact Number Not Found";
            }



            return "gfh";
        }

        public static List<notificationFirstYear> GetNotificationForFirstYear(string GLARegNo)
        {
            DataTable st = ExecuteMe.Select("select DISTINCT Type,message,DATE_FORMAT(sendON,'%m-%d-%Y') sendON,MessageType from message_send_report where  Type not IN ('On Inquiry day','Registration Number and Password') and GLARegNo='" + GLARegNo + "' and MessageStatus='Success';", "Lms");
            List<notificationFirstYear> lst = new List<notificationFirstYear>();
            for (int i = 0; i < st.Rows.Count; i++)
            {
                lst.Add(new notificationFirstYear
                {
                    Type = st.Rows[i]["Type"].ToString(),
                    message = st.Rows[i]["message"].ToString(),
                    sendOn = st.Rows[i]["sendON"].ToString(),
                    MessageType = st.Rows[i]["MessageType"].ToString()
                });
            }

            return lst;
        }
        public static object GetFeeDetail(string GLARegNo)
        {
            DataTable st = ExecuteMe.Select("select Amount,DATE_FORMAT(DoneOn,'%m-%d-%Y') DoneOn,TransactionID,PaymentMode,ReferenceNo,ChallanFor from fee_management.payment_transactions where requestby='" + GLARegNo + "' and `Status`='Success'", "Lms");
            List<FeeDetails> lst = new List<FeeDetails>();
            for (int i = 0; i < st.Rows.Count; i++)
            {
                lst.Add(new FeeDetails
                {
                    Amount = st.Rows[i]["Amount"].ToString(),
                    DoneOn = st.Rows[i]["DoneOn"].ToString(),
                    TransactionID = st.Rows[i]["TransactionID"].ToString(),
                    PaymentMode = st.Rows[i]["PaymentMode"].ToString(),
                    ReferenceNo = st.Rows[i]["ReferenceNo"].ToString(),
                    ChallanFor = st.Rows[i]["ChallanFor"].ToString(),
                });
            }

            return lst;
        }

        public static object LoadDrawerMenuItem(string val)
        {
            DataTable dt = ExecuteMe.Select("select NodeName,Link,icon,color from drawermenuitem where RootNode LIKE '%" + val + "%'", "LMS");
            List<object> lst = new List<object>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                lst.Add(new
                {
                    NodeName = dt.Rows[i]["NodeName"].ToString(),
                    Link = dt.Rows[i]["Link"].ToString(),
                    icon = dt.Rows[i]["icon"].ToString(),
                    color = dt.Rows[i]["color"].ToString(),
                });
            }
            return lst;
        }

        #endregion

        public static object LectureWiseAttendanceRating(string RollNo, string RatingCount, string lectID, string Comment, string Type)
        {
            string Studentid = "";
            if (RollNo.Contains("GLA"))
            {
                DataTable dt1 = ExecuteMe.Select("SELECT Student_ID FROM `student_master` WHERE Mode_GLAU_Rgno='" + RollNo + "'", Connection.Attendance.ToString());
                Studentid = dt1.Rows[0][0].ToString();
            }
            else
            {
                DataTable dt1 = ExecuteMe.Select("select Student_Id from gla_student_management.student_semester where MRollNo='" + RollNo + "'", Connection.Attendance.ToString());
                Studentid = dt1.Rows[0][0].ToString();
            }


            if (Type == "Rating")
            {
                DataTable dt = MyConnections.Select("select FeedbackRate from lecture_attendance where Lecture_ID='" + lectID + "' and Student_ID='" + Studentid + "'", Connection.Attendance.ToString());
                var IsFeedback = Convert.ToInt32(dt.Rows[0][0].ToString());
                string query = "";
                if (IsFeedback == 0)
                {
                    query = "UPDATE lecture_attendance SET FeedbackRate ='" + RatingCount + "' where Lecture_ID='" + lectID + "' and Student_ID='" + Studentid + "'";
                    MyConnections.DeleteInsertUpdate(query, Connection.Attendance.ToString());
                }


                return new { Status = "Success" };
            }
            else
            {
                string query = "UPDATE lecture_attendance SET FeedbackComment ='" + Comment.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "' where Lecture_ID='" + lectID + "' and Student_ID='" + Studentid + "'";
                MyConnections.DeleteInsertUpdate(query, Connection.Attendance.ToString());

                return new { Status = "Success" };
            }

        }

        public static List<SubjectiveQuiz1> getquizdetails1(string RollNo, string batchid)
        {
            string StudentId = "";
            if (RollNo.Contains("GLA"))
            {
                DataTable d = ExecuteMe.Select("SELECT Student_ID FROM student_master WHERE Mode_GLAU_Rgno='" + RollNo + "'", Connection.Attendance.ToString());
                StudentId = d.Rows[0][0].ToString();
            }
            else
            {
                DataTable d = ExecuteMe.Select("SELECT Student_ID from student_semester  WHERE MRollNo='" + RollNo + "'", Connection.Attendance.ToString());
                StudentId = d.Rows[0][0].ToString();
            }
            List<SubjectiveQuiz1> SubjectiveQuizes = new List<SubjectiveQuiz1>();
            string q = "SELECT A.QuizNo,A.TestName,DATE_FORMAT(A.ExamDateFrom,'%d.%m.%Y') AS 'ExamDateFrom',DATE_FORMAT(A.TimeFrom,'%r') AS 'TimeFrom',DATE_FORMAT(A.ExamDateTo,'%d.%m.%Y') AS 'ExamDateTo',DATE_FORMAT(A.TimeTo,'%r') AS 'TimeTo',IF(A.`Status` ='Finished','Finished',IF(CONCAT(A.ExamDateFrom, ' ',A.TimeFrom)>NOW(),'Upcoming',IF(CONCAT(A.ExamDateTo, ' ',A.TimeTo)< NOW(),'Expired',IF(CONCAT(A.ExamDateFrom, ' ',A.TimeFrom)<=NOW() AND CONCAT(A.ExamDateTo, ' ',A.TimeTo) >=NOW(),'Active',A.`Status`) ))) AS 'Status', COUNT(C.Id) AS 'Topics',A.Total AS 'TotalQuestions',A.LastQuesId,A.`Status` AS 'QuizStatus', A.ExamType,A.DurationType,A.TotalMarks,A.Score,DATE_FORMAT(A.LoginOn,'%d.%m.%Y %r') AS 'LoginOn',A.Student_ID FROM `ai_student_test_master` A,ai_test_master B,ai_questions_topic_summary C  WHERE A.QuizNo=B.QuizNo AND A.BatchId=B.BatchID AND B.PaperSetReferenceNo=C.ReferenceNo  AND A.Student_ID='" + StudentId + "' AND A.BatchId='" + batchid + "'  AND B.`Status`='Approved' GROUP BY A.QuizNo ORDER BY A.ExamDateFrom DESC,A.TimeFrom DESC;";
            DataTable dt = ExecuteMe.Select(q, Connection.Attendance.ToString());
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    SubjectiveQuizes.Add(new SubjectiveQuiz1(dr));
                }
            }
            List<SubjectiveQuiz1> activeQuizes = SubjectiveQuizes.Where(item => item.Status == "Active").ToList();
            List<SubjectiveQuiz1> upcomingQuizes = SubjectiveQuizes.Where(item => item.Status == "Upcoming").ToList();
            List<SubjectiveQuiz1> otherQuizes = SubjectiveQuizes.Where(item => item.Status != "Upcoming" && item.Status != "Active").ToList();
            List<SubjectiveQuiz1> NewQuizList = activeQuizes.Concat(upcomingQuizes).Concat(otherQuizes).ToList();
            return NewQuizList;
        }

        private static List<QuizOptionsList> GetQuizQuestionsAttemptedStatus(string QuizNo, string StudentId)
        {


            string q = "SELECT QuestionNo,IF(Blank=1,0,1) AS 'Answered' from ai_student_test_question  WHERE QuizNo='" + QuizNo + "' AND Student_ID='" + StudentId + "' ;";

            DataTable dt = ExecuteMe.Select(q, "Attendance");

            List<QuizOptionsList> quizAnswerStatus = new List<QuizOptionsList>();
            foreach (DataRow dr in dt.Rows)
            {
                QuizOptionsList quizOptionsList = new QuizOptionsList();
                quizOptionsList.Text = dr["QuestionNo"].ToString();
                quizOptionsList.Value = dr["Answered"].ToString();
                quizAnswerStatus.Add(quizOptionsList);
            }
            return quizAnswerStatus;

        }


        public static object GetQuestion(string RollNo, string QuizNo, string QuestionNo, string IsLoginAttempt)
        {
            string StudentId = "";
            if (RollNo.Contains("GLA"))
            {
                DataTable d = ExecuteMe.Select("SELECT Student_ID FROM student_master WHERE Mode_GLAU_Rgno='" + RollNo + "'", Connection.Attendance.ToString());
                StudentId = d.Rows[0][0].ToString();
            }
            else
            {
                DataTable d = ExecuteMe.Select("SELECT Student_ID from student_semester  WHERE MRollNo='" + RollNo + "'", Connection.Attendance.ToString());
                StudentId = d.Rows[0][0].ToString();
            }
            List<SubjectiveQuiz> SubjectiveQuizes = new List<SubjectiveQuiz>();

            string q = "SELECT A.Total from ai_test_master A,ai_student_test_master B,ai_test_questions C WHERE A.QuizNo=B.QuizNo AND B.QuizNo=C.QuizNo AND A.`Status`='Approved' AND CONCAT(B.ExamDateFrom,' ' , B.TimeFrom)<=NOW() AND CONCAT(B.ExamDateTo, ' ',B.TimeTo)>=NOW() AND A.QuizNo='" + QuizNo + "' AND B.Student_ID='" + StudentId + "' AND C.QuestionNo='" + QuestionNo + "';";
            DataTable dt = ExecuteMe.Select(q, "Attendance");

            if (dt.Rows.Count <= 0 || string.IsNullOrWhiteSpace(dt.Rows[0][0]?.ToString()))
            {
                return new { Message = "Sorry!! Invalid Quiz Details Found Or Try Again......", Status = "Error" };
            }

            string TotalQuestions = dt.Rows[0][0]?.ToString();

            q = "SELECT A.Result_Log_ID,A.QuestionNo,A.SelectedAnswer,B.Question,B.TotalOption FROM ai_student_test_question A,ai_test_questions B WHERE A.QuizNo=B.QuizNo AND A.QuestionNo=B.QuestionNo AND A.QuizNo='" + QuizNo + "' AND A.Student_ID='" + StudentId + "' AND A.QuestionNo='" + QuestionNo + "' ORDER BY A.RandomQuesNo";

            dt.Clear();
            dt = ExecuteMe.Select(q, "Attendance");

            if (dt.Rows.Count <= 0)
            {
                return new { Message = "Sorry!! Invalid Question Details Found ......", Status = "Error" };
            }
            if (IsLoginAttempt == "Y")
            {
                MyConnections.DeleteInsertUpdate("UPDATE `ai_student_test_master` SET LoginOn=IF(LoginOn IS NULL,NOW(),LoginOn),LastPing=NOW(),LoginTimes=IF(LoginTimes IS NULL,NOW(),CONCAT(LoginTimes,'#',NOW())),LoginAttempt=LoginAttempt+1,LastLoginFrom='" + HttpContext.Current.Request.UserHostAddress.ToString() + "',LoginFrom=IF(LoginFrom IS NULL,'" + HttpContext.Current.Request.UserHostAddress.ToString() + "',CONCAT(LoginFrom,'#','" + HttpContext.Current.Request.UserHostAddress.ToString() + "')) where QuizNo='" + QuizNo + "' AND Student_ID='" + StudentId + "';", "Attendance");
            }

            QuizQuestion quizQuestion = new QuizQuestion(dt.Rows[0], QuizNo, TotalQuestions);
            if (quizQuestion.SelectedAnswer == "0")
            {
                quizQuestion.SelectedAnswer = "";
            }

            List<QuizOptionsList> AttemptStatus = GetQuizQuestionsAttemptedStatus(QuizNo, StudentId);


            return new { Message = "Success", Status = "Success", Question = quizQuestion, AttemptStatus = AttemptStatus };
        }


        public static object Savenext(string RollNo, QuizQuestion Ques)
        {
            string StudentId = "";
            if (RollNo.Contains("GLA"))
            {
                DataTable d = ExecuteMe.Select("SELECT Student_ID FROM student_master WHERE Mode_GLAU_Rgno='" + RollNo + "'", Connection.Attendance.ToString());
                StudentId = d.Rows[0][0].ToString();
            }
            else
            {
                DataTable d = ExecuteMe.Select("SELECT Student_ID from student_semester  WHERE MRollNo='" + RollNo + "'", Connection.Attendance.ToString());
                StudentId = d.Rows[0][0].ToString();
            }
            string q = "UPDATE ai_student_test_question SET SelectedAnswer='" + Ques.SelectedAnswer + "',AnsweredOn=NOW(),AnsweredFrom='" + HttpContext.Current.Request.UserHostAddress.ToString() + "',Blank=0,Visited=1 WHERE  QuizNo='" + Ques.QuizNo + "' AND Student_ID='" + StudentId + "' AND QuestionNo='" + Ques.QuestionNo + "' AND Result_Log_ID='" + Ques.Result_Log_ID + "';";
            MyConnections.DeleteInsertUpdate(q, "Attendance");

            q = "UPDATE `ai_student_test_master` SET LastQuesId='" + Ques.QuestionNo + "' WHERE Student_ID='" + StudentId + "' AND QuizNo='" + Ques.QuizNo + "';";

            MyConnections.DeleteInsertUpdate(q, "Attendance");

            if (Ques.QuestionNo == Ques.TotalQuestions)
            {
                q = "UPDATE ai_student_test_question SET Correct=IF(SelectedAnswer=CorrectAnswer,1,0),Incorrect=IF(SelectedAnswer!=CorrectAnswer,1,0), Score=IF(SelectedAnswer=CorrectAnswer,BaseMark,0) WHERE QuizNo='" + Ques.QuizNo + "' AND Student_ID='" + StudentId + "';";

                MyConnections.DeleteInsertUpdate(q, "Attendance");

                q = "UPDATE `ai_student_test_master` A,ai_student_test_question B ,(SELECT A.QuizNo,A.Student_ID, SUM(IF(B.Blank=0 AND B.Correct=1,1,0)) 'Correct',SUM(IF(B.Blank=0 AND B.Incorrect=1,1,0)) 'InCorrect', SUM(IF(B.Blank=1,1,0))'Blank',SUM(B.Score)'Score' FROM `ai_student_test_master` A,ai_student_test_question B WHERE A.QuizNo=B.QuizNo AND A.Student_ID=B.Student_ID AND A.QuizNo='" + Ques.QuizNo + "' AND A.Student_ID='" + StudentId + "' GROUP BY A.QuizNo) C SET A.Correct=C.Correct,A.Incorrect=C.InCorrect,A.Blank=C.Blank,A.Score=C.Score,A.ResultAlloted=1,B.ResultCalculated=1,A.`Status`='Finished',A.LogOut=NOW(),A.LogoutType='Quiz Finished By Student' WHERE A.QuizNo=B.QuizNo AND B.QuizNo=C.QuizNo AND A.Student_ID=B.Student_ID AND B.Student_ID=C.Student_ID AND A.QuizNo='" + Ques.QuizNo + "' AND A.Student_ID='" + StudentId + "'";

                MyConnections.DeleteInsertUpdate(q, "Attendance");

                return new { Message = "Congatulations... Quiz Submitted Successfully...", Status = "Success", Finished = "Yes" };
            }
            return new { Message = "Congatulations... Quiz Submitted Successfully...", Status = "Success", Finished = "No", Question = GetQuestion(RollNo, Ques.QuizNo, Ques.QuestionNo != "" ? (Convert.ToInt32(Ques.QuestionNo) + 1).ToString() : "0", "N") };
        }

        public static string GetAppnotice()
        {
            string s = "SELECT Text from othervalues WHERE Type='NewMessageForAppStudent' and SubText>=CURRENT_DATE;";
            DataTable dt = ExecuteMe.Select(s, Connection.Attendance.ToString());
            string message = "";
            if (dt.Rows.Count > 0)
            {
                message = dt.Rows[0][0].ToString();
            }
            return message;
        }
        public static List<StudentTestMaster> getSubjectQuiz(string RollNo)
        {
            string StudentId = "";
            if (RollNo.Contains("GLA"))
            {
                DataTable d = ExecuteMe.Select("SELECT Student_ID FROM student_master WHERE Mode_GLAU_Rgno='" + RollNo + "'", Connection.Attendance.ToString());
                StudentId = d.Rows[0][0].ToString();
            }
            else
            {
                DataTable d = ExecuteMe.Select("SELECT Student_ID from student_semester  WHERE MRollNo='" + RollNo + "'", Connection.Attendance.ToString());
                StudentId = d.Rows[0][0].ToString();
            }
            string s = "SELECT D.Subject_Name,B.Subject_Code,A.QuizNo,A.BatchId,A.TestName,DATE_FORMAT(A.ExamDateFrom,'%d.%m.%Y') AS 'ExamDateFrom',DATE_FORMAT(A.TimeFrom,'%r') AS 'TimeFrom',DATE_FORMAT(A.ExamDateTo,'%d.%m.%Y') AS 'ExamDateTo',DATE_FORMAT(A.TimeTo,'%r') AS 'TimeTo',IF(A.`Status` ='Finished','Finished',IF(CONCAT(A.ExamDateFrom, ' ',A.TimeFrom)>NOW(),'Upcoming',IF(CONCAT(A.ExamDateTo, ' ',A.TimeTo)< NOW(),'Expired',IF(CONCAT(A.ExamDateFrom, ' ',A.TimeFrom)<=NOW() AND CONCAT(A.ExamDateTo, ' ',A.TimeTo) >=NOW(),'Active',A.`Status`) ))) AS 'Status', COUNT(C.Id) AS 'Topics',A.Total AS 'TotalQuestions',A.LastQuesId,A.`Status` AS 'QuizStatus', A.ExamType,A.DurationType,A.TotalMarks,A.Score,DATE_FORMAT(A.LoginOn,'%d.%m.%Y %r') AS 'LoginOn',A.Student_ID FROM `ai_student_test_master` A,ai_test_master B,ai_questions_topic_summary C,subject_master D  WHERE B.Subject_Code=D.Subject_Code and  A.QuizNo=B.QuizNo AND A.BatchId=B.BatchID AND B.PaperSetReferenceNo=C.ReferenceNo  AND A.University_Roll_No='" + RollNo + "' and A.ExamDateFrom<=DATE(NOW())<=A.ExamDateTo   AND B.`Status`='Approved' AND A.`Session`=(Select CurrentSession from campus_session_mapping E WHERE E.IsActive=1 AND ApplicationCode=0 AND E.CampusCode=A.CampusCode and E.AdmissionSubSession='Summer') GROUP BY A.QuizNo ORDER BY A.ExamDateFrom DESC,A.TimeFrom DESC;";
            DataTable dt = ExecuteMe.Select(s, Connection.Attendance.ToString());
            List<StudentTestMaster> studentTestList = new List<StudentTestMaster>();
            foreach (DataRow row in dt.Rows)
            {
                StudentTestMaster test = new StudentTestMaster
                {
                    SubjectName = row["Subject_Name"].ToString(),
                    SubjectCode = row["Subject_Code"].ToString(),
                    QuizNo = row["QuizNo"].ToString(),
                    BatchId = row["BatchId"].ToString(),
                    TestName = row["TestName"].ToString(),
                    ExamDateFrom = row["ExamDateFrom"].ToString(),
                    TimeFrom = row["TimeFrom"].ToString(),
                    ExamDateTo = row["ExamDateTo"].ToString(),
                    TimeTo = row["TimeTo"].ToString(),
                    Status = row["Status"].ToString(),
                    Topics = row["Topics"].ToString(),
                    TotalQuestions = row["TotalQuestions"].ToString(),
                    LastQuesId = row["LastQuesId"].ToString(),
                    QuizStatus = row["QuizStatus"].ToString(),
                    ExamType = row["ExamType"].ToString(),
                    DurationType = row["DurationType"].ToString(),
                    TotalMarks = row["TotalMarks"].ToString(),
                    Score = row["Score"].ToString(),
                    LoginOn = row["LoginOn"].ToString(),
                    StudentId = row["Student_ID"].ToString(),
                    AttemptStatus = GetQuizQuestionsAttemptedStatus(row["QuizNo"].ToString(), StudentId)
                };

                studentTestList.Add(test);
            }
            return studentTestList;
        }
        public static List<QuizQuestionAttempt> QuizExamResult(string RollNo, string QuizNo)
        {
            string s = "SELECT A.Result_Log_ID,A.QuestionNo,A.SelectedAnswer,B.Question,B.TotalOption,IF(A.Correct=1,'Correct',IF(A.Incorrect=1,'Incorrect','Not Attempt')) 'Status',Score,CorrectAnswer,SelectedAnswer FROM ai_student_test_question A,ai_test_questions B WHERE A.QuizNo=B.QuizNo AND A.QuestionNo=B.QuestionNo AND A.QuizNo='" + QuizNo + "' AND A.University_Roll_No='" + RollNo + "'  ORDER BY A.RandomQuesNo";
            DataTable dt = ExecuteMe.Select(s, "Attendance");
            List<QuizQuestionAttempt> quizAttempts = dt.AsEnumerable().Select(row => new QuizQuestionAttempt
            {
                QuestionNo = row["QuestionNo"].ToString(),
                Question = row["Question"].ToString(),
                TotalOption = row["TotalOption"].ToString(),
                CorrectOption = "",  // This will be empty as per your code.
                SelectedOption = row["SelectedAnswer"].ToString(),
                Score = row["Score"].ToString(),
                Status = row["Status"].ToString()
            }).ToList();
            return quizAttempts;
        }
        public static string CancelClubRegistration(string univRno, string clubname)
        {
            string s = "UPDATE boyshostelattendance.clubmaster SET `Status`='Cancel' WHERE Univroll='" + univRno + "' and ClubName='" + clubname + "'";
            ExecuteMe.DeleteInsertUpdate(s, "HostelR");
            return "You have successfully canceled your registration in " + clubname;
        }
        public class SubjectiveQuiz1
        {
            public string QuizNo { get; set; } = "";
            public string TestName { get; set; } = "";
            public string ExamDateFrom { get; set; } = "";
            public string TimeFrom { get; set; } = "";
            public string ExamDateTo { get; set; } = "";
            public string TimeTo { get; set; } = "";
            public string Status { get; set; } = "";
            public string Topics { get; set; } = "";
            public string TotalQuestions { get; set; } = "";
            public string LastQuesId { get; set; } = "";
            public string QuizStatus { get; set; } = "";
            public string ExamType { get; set; } = "";
            public string DurationType { get; set; } = "";
            public string TotalMarks { get; set; } = "";
            public string Score { get; set; } = "";
            public string LoginOn { get; set; } = "";
            public bool CanAttempt { get; set; } = false;
            public string Student_ID { get; set; } = "";
            public List<QuizOptionsList> AttemptStatus { get; set; } = new List<QuizOptionsList>();

            public SubjectiveQuiz1()
            {

            }

            public SubjectiveQuiz1(DataRow dr)
            {
                this.QuizNo = dr["QuizNo"]?.ToString();
                this.TestName = dr["TestName"]?.ToString();
                this.ExamDateFrom = dr["ExamDateFrom"]?.ToString();
                this.TimeFrom = dr["TimeFrom"]?.ToString();
                this.ExamDateTo = dr["ExamDateTo"]?.ToString();
                this.TimeTo = dr["TimeTo"]?.ToString();
                this.Status = dr["Status"]?.ToString();
                this.Topics = dr["Topics"]?.ToString();
                this.TotalQuestions = dr["TotalQuestions"]?.ToString();
                this.LastQuesId = dr["LastQuesId"]?.ToString();
                this.QuizStatus = dr["QuizStatus"]?.ToString();
                this.ExamType = dr["ExamType"]?.ToString();
                this.DurationType = dr["DurationType"]?.ToString();
                this.TotalMarks = dr["TotalMarks"]?.ToString();
                this.Score = dr["Score"]?.ToString();
                this.LoginOn = dr["LoginOn"]?.ToString();
                this.Student_ID = dr["Student_ID"]?.ToString();
                if (this.Status == "Active")
                {
                    this.CanAttempt = true;
                }
                this.AttemptStatus = GetQuizQuestionsAttemptedStatus(this.QuizNo, this.Student_ID);
            }
        }

        #region Mydocument
        public static object GetAllDocument(string Rollno)
        {
            string stuId = GetStudentIdByRollNo(Rollno);
            DataTable dtMinQqal = ExecuteMe.Select("SELECT MinQualNum,MinQualText FROM signup_student_eligibility WHERE GLARegNo=(SELECT Mode_GLAU_Rgno FROM gla_student_management.student_master WHERE Student_ID=" + stuId + ")", "Lms");
            List<string> highlight = new List<string>();
            string tcMirg = "";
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
            string baseurl = "http://glauniversity.in";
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
            q = "Select  HIGHM,HIGHC,INTERM,INTERC,GRAD,POST_GRAD,TC,CHAR_CERT,AFF_A,AFF_B,UNDERTAKING,MED_CERT,GAP_CERT,CAST_CERT,OTHER,A.PHOTO,FORM,UUID from gla_student_management.student_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And New_Student_ID='" + stuId + "'";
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

                        q = "Select  Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b,%Y'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b,%Y'),'---') 'APP',Col1,LOCATE('#',UploadedFrom) 'Locate' from student_documents where New_Student_ID='" + stuId + "' And DocumentType='" + dt.Columns[k].ColumnName + "' and `Status`!='Rejected'";
                        DataTable dt1 = ExecuteMe.Select(q, "Lms");
                        if (dt1.Rows.Count > 0)
                        {
                            DR[3] = dt1.Rows[0]["UPL"].ToString();
                            DR[4] = dt1.Rows[0]["Status"].ToString();
                            DR[5] = dt1.Rows[0]["Status"].ToString() == "Rejected" ? "-1" : dt1.Rows[0]["Id"].ToString();
                            DR[6] = dt1.Rows[0]["APP"].ToString();
                            DR[7] = "Fresh#" + dt1.Rows[0]["Locate"].ToString(); ;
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
            q = "Select  SEM_I,SEM_II,SEM_III,SEM_IV,SEM_V,SEM_VI,SEM_VII,SEM_VIII from gla_student_management.student_extra_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And New_Student_ID='" + stuId + "'";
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

                        q = "Select  Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b,%Y'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b,%Y'),'---') 'APP',Col1,LOCATE('#',UploadedFrom) 'Locate' from student_documents where New_Student_ID='" + stuId + "' And DocumentType='" + dt.Columns[k].ColumnName + "' and `Status`!='Rejected'";
                        DataTable dt1 = ExecuteMe.Select(q, "Lms");
                        if (dt1.Rows.Count > 0)
                        {
                            DR[3] = dt1.Rows[0]["UPL"].ToString();
                            DR[4] = dt1.Rows[0]["Status"].ToString();
                            DR[5] = dt1.Rows[0]["Status"].ToString() == "Rejected" ? "-1" : dt1.Rows[0]["Id"].ToString();
                            DR[6] = dt1.Rows[0]["APP"].ToString();
                            DR[7] = "Extra#" + dt1.Rows[0]["Locate"].ToString(); ;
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
                        TYPE = item["TYPE"],
                        DOC = item["DOC"],
                        NoOption = (Array.IndexOf(DisableOptions, item["DOCTYPE"].ToString()) >= 0 ? 1 : 0)
                    });
                }
            }
            DataTable d = MyConnections.Select("SELECT EDoct_ID FROM gla_student_management.student_semester WHERE Student_ID='" + stuId + "'");
            string eId = "";
            if (d.Rows.Count > 0)
            {
                eId = d.Rows[0][0].ToString();
            }
            return new { list = list, baseurl = baseurl, highlight = highlight, DocId = eId };
        }

        public static string SaveStudentDoc(string Rollno, HttpPostedFile postedFile, string type)
        {
            string Studentid = GetStudentIdByRollNo(Rollno);
            string folderPath, FName, fileName, Extension;
            string ParentUrl = Export.GetParentOfRoot();
            string[] file = type.Split('$');
            string[] docs_title = { "HIGHM", "HIGHC", "INTERM", "INTERC", "GRAD", "POST_GRAD", "TC", "CHAR_CERT", "AFF_A", "AFF_B", "UNDERTAKING", "MED_CERT", "GAP_CERT", "CAST_CERT", "OTHER", "PHOTO", "FORM", "UUID" };
            string[] docs_inside = { "HIGHSCHOOL/MARKSHEET", "HIGHSCHOOL/CERTIFICATE", "INTERMEDIATE/MARKSHEET", "INTERMEDIATE/CERTIFICATE", "GRADUATION", "POST_GRADUATION", "TC", "CHARACTER_CERTIFICATE", "AFF_A", "AFF_B", "AFF_C", "AFF_D", "AFF_E", "CASTE_CERT", "OTHER", "PHOTOS", "ADD_FORM", "UUID" };
            string Path = file[1];
            if (Array.IndexOf(docs_title, file[1]) >= 0)
            {
                Path = docs_inside[Array.IndexOf(docs_title, file[1])];
            }
            if (Path.Contains("SEM_"))
            {
                Path = "GRADUATION/" + Path;
            }
            DataTable K = ExecuteMe.Select("SELECT EStudent_ID,EDoct_ID,EFile_No,EReg_No,EUniv_Roll_No from student_semester where Student_ID='" + Studentid + "';", "Attendance");
            FName = K.Rows[0]["EDoct_ID"].ToString() + ".pdf";
            folderPath = ParentUrl + ("/Students") + "/office_docs/" + Path + "/";
            if (System.IO.Directory.Exists(ParentUrl + ("/Students/office_docs/" + Path)) == false)
            {
                System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/office_docs/" + Path));
            }

            string sid = "", regno = "";
            if (Rollno.ToLower().Contains("gla"))
            {
                sid = Studentid;
                regno = Rollno;
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT GLARegNo,ID FROM registrations WHERE ID='" + Studentid + "';", "Student");
                sid = Studentid;
                regno = dt.Rows[0][0].ToString();
            }
            if (file[4] == "re-upload")
            {
                DataTable dt = ExecuteMe.Select("Select Id from student_documents WHERE New_Student_ID='" + sid + "' AND DocumentType='" + file[1] + "' AND `Status`='Approved'", "Lms");
                ExecuteMe.DeleteInsertUpdate("UPDATE student_documents SET `Status`='Rejected',ApprovedType='Rejected',UploadedBy='Self',UploadedOn=NOW(),UploadedFrom='" + HttpContext.Current.Request.UserHostAddress.ToString() + "#Self" + "',AComment='Auto (Due To Originanal Uploaded)' WHERE New_Student_ID='" + sid + "' AND DocumentType='" + file[1] + "' AND `Status`='Approved'", "Lms");
                if (System.IO.Directory.Exists(ParentUrl + ("/Students/office_docs/RejectedDocuments")) == false)
                {
                    System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/office_docs/RejectedDocuments"));
                }
                try
                {
                    System.IO.File.Copy((folderPath + FName), (ParentUrl + ("/Students/office_docs/RejectedDocuments/" + Export.GenerateEncrypterFileName(dt.Rows[0][0].ToString()) + ".pdf")));
                }
                catch (Exception ex) { }
            }
            postedFile.SaveAs(folderPath + FName);
            DataTable dtCHeck = ExecuteMe.Select("Select Id from student_documents WHERE New_Student_ID='" + sid + "' AND DocumentType='" + file[1] + "' AND `Status`='Not Approved'", "Lms");
            if (dtCHeck.Rows.Count == 0)
            {
                string insert = "insert into student_documents(New_Student_ID,GLARegistrationID,DocumentType,DocumentName,Status,UploadedBy,UploadedType,UploadedOn,UploadedFrom,Col1) values('" + sid + "','" + regno + "','" + file[1] + "','" + file[2] + "','Not Approved','Self','Student',now(),'" + HttpContext.Current.Request.UserHostAddress.ToString() + (file[4] == "re-upload" ? "#ReUpload" : "") + "','" + file[3] + "') ";
                ExecuteMe.DeleteInsertUpdate(insert, "Lms");
            }
            return "Success";
        }

        public static List<RejectDoc> GetRejectedDocument(string RollNo)
        {
            string StudentId = GetStudentIdByRollNo(RollNo);
            DataTable dt = ExecuteMe.Select("SELECT DocumentName 'DOCNAME',DATE_FORMAT(UploadedOn,'%d.%m.%Y %h:%i %p') 'UPLOADON',DATE_FORMAT(IF(ApprovedType='Rejected',ApprovedOn,LockOn),'%d.%m.%Y %h:%i %p') 'ROn',IF(ApprovedType='Rejected',AComment,LComment) as AComment from lms.student_documents where `Status`='Rejected' And New_Student_ID='" + StudentId + "' ORDER BY IF(ApprovedType='Rejected',ApprovedOn,LockOn) DESC,DocumentName", "Lms");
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
            return list;
        }
        public static object GetReuploadDoc(string RollNo)
        {
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("Select  Id,DocumentType,DocumentName,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b'),'---') 'APP',Col1 from student_documents where `Status`='Approved' AND Col1!='Original' AND GLARegistrationID='" + RollNo + "'", "Lms");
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
            return list;
        }
        public static string deleteDocument(string RollNo, string DocType, string Id)
        {
            //string msg = "";

            //if (p.P1 != "PHOTO")
            //{
            //    if (System.IO.File.Exists(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".pdf")) == true)
            //        System.IO.File.Delete(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".pdf"));
            //}
            //else
            //{
            //    if (System.IO.File.Exists(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".jpg")) == true)
            //        System.IO.File.Delete(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".jpg"));
            //}
            ExecuteMe.DeleteInsertUpdate("Delete from student_documents where Id='" + Id + "'", "Lms");
            return "Success";
        }
        #endregion

        #region
        public static UserMaster ValidateNewStudent(string userid)
        {
            UserMaster master = new UserMaster();
            userid = userid.Trim();

            DataTable dr3 = ExecuteMe.Select("select * from barriers", "Lms");
            if (dr3.Rows.Count <= 0 || dr3.Rows[0][0].ToString() != "Activated")
            {
                master.ErrorMessage = "Sorry! This Feature Has Been Temporarily Disabled";
                return master;
            }

            DataTable dt1 = ExecuteMe.Select($"select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',B.CampusName,B.CampusCode  from lms.student_master_temp A,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '{userid.ToUpper()}'", "Lms");
            if (dt1.Rows.Count > 0)
            {
                if (dt1.Rows[0]["DisableCurrentLogin"].ToString() == "1")
                {
                    master.ErrorMessage = "Sorry! New Admission Student Account Has Been Disabled.";
                    return master;
                }
                if (dt1.Rows[0]["Status"].ToString().Contains("Withdraw"))
                {
                    master.ErrorMessage = "Sorry! This Utility Can Not Be Used By Left Students.";
                }

                DataTable dtRollLogin = ExecuteMe.Select("SELECT Student_ID FROM glauexam.student_semester_exam WHERE Student_ID=(SELECT New_Student_ID FROM lms.student_master_temp WHERE Mode_GLAU_Rgno='" + userid.ToUpper() + "') and MCampusCode!=103;", "Lms");

                if (dtRollLogin.Rows.Count > 0 && dt1.Rows[0]["LastSessionLogin"].ToString() == "0")
                {
                    master.ErrorMessage = "Sorry! Please Use University Roll No. & Password To Login Your Account As New Admission Session Has Been Changed.";
                    return master;
                }
                master.ErrorMessage = "";
                return master;
            }
            else
            {
                dt1 = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',IF(Session=(SELECT CurrentSession FROM gla_student_management.campus_session_mapping C WHERE C.CampusCode=B.CampusCode AND C.AdmissionSubSession=A.Admission_Type AND C.ApplicationCode=" + (int)Application.LMS + " AND IsActive=1),'Y','N') 'Ses',B.CampusName,B.CampusCode  from signup_student_master_temp A ,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
                if (dt1.Rows.Count <= 0)
                {
                    master.ErrorMessage = "Sorry! New Admission Student Login-Id Not Exist..";
                    return master;
                }
                if (dt1.Rows[0]["DisableLogin"].ToString() == "1")
                {
                    master.ErrorMessage = "Sorry! New Admission Student Account Has Been Disabled.";
                    return master;
                }

                string mp = "";
                DataTable maint = ExecuteMe.Select("select * from main_dir", "Lms");
                if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();



                if (dt1.Rows[0]["Status"].ToString() == "Student Withdrawn->LMS")
                {
                    master.ErrorMessage = "Sorry! This Utility Can Not Be Used By Left Students..";
                    return master;
                }
                master.ErrorMessage = "";
                return master;
            }
        }
        public static UserMaster ValidateOldStudent(string userid)
        {
            UserMaster master = new UserMaster();
            userid = userid.Trim();

            DataTable dr3 = ExecuteMe.Select("select studnetcorner from barriers", "Student");
            if (dr3.Rows.Count <= 0 || dr3.Rows[0][0].ToString() != "Activated")
            {
                master.ErrorMessage = "Sorry! This Feature Has Been Temporarily Disabled";
                return master;
            }

            DataTable dt1 = ExecuteMe.Select("select * from student_login where User_ID = '" + userid.ToUpper().Trim() + "'", "Attendance");
            if (dt1.Rows.Count <= 0)
            {
                master.ErrorMessage = "Sorry! Regular Student Login-Id Not Exist..";
                return master;
            }
            if (dt1.Rows[0]["AppActive"].ToString() != "1")
            {
                master.ErrorMessage = "Sorry! Your Student Corner App Login Has Been Disabled.";
                return master;
            }
            DataTable dt2 = ExecuteMe.Select("select Student_ID from student_master_exam where University_Roll_No = '" + userid + "'", "Exam");
            if (dt2.Rows.Count <= 0)
            {
                master.ErrorMessage = "Sorry! Regular Student Login-Id With Roll No Not Exist..";
                return master;
            }
            else
            {
                DataTable dt3 = ExecuteMe.Select("select Student_FName,Tag,B.Semester,B.Status,Session,C.Code,C.MinQual,MinPer,MinPCM,Relaxation,MinAge,C.Branch,A.Gender,Lib_Code,C.Type,B.AdmitSemMode,D.CampusName,D.CampusCode from student_master A,student_semester B,course C,campus_master D where A.Student_ID=B.Student_ID And C.Code=B.Course_Code AND B.CampusCode=D.CampusCode And A.Student_ID = '" + dt2.Rows[0][0].ToString() + "'", "Student");
                if (dt3.Rows[0]["Status"].ToString() == "LT")
                {
                    master.ErrorMessage = "Sorry! This Utility Can Not Be Used By Left Students..";
                    return master;
                }
                if (dt3.Rows[0]["Status"].ToString() == "I")
                {
                    master.ErrorMessage = "Sorry! This Utility Can Not Be Used By In-Active Students..";
                }

            }
            master.ErrorMessage = "";

            return master;
        }
        #endregion
    }
}