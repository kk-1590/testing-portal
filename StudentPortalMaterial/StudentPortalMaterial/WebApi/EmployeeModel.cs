using AjaxControlToolkit;
using MySql.Data.MySqlClient;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Web;

namespace StudentPortalMaterial.WebApi
{
    public class EmployeeModel
    {
    }

    public class clubStudentApproval
    {
        public string univroll { get; set; }
        public string clubName { get; set; }
        public string Operation { get; set; }
    }
    public class getStudentfAttendance
    {
        public string intime { get; set; }
        public string outtime { get; set; }
        public string Univroll { get; set; }
        public string Name { get; set; }
    }

    public class clubs
    {
        public string club_name { get; set; }
    }
    public class getClubAttendanceStudence
    {
        public string Univroll { get; set; }
        public string ClubName { get; set; }
        public string Name { get; set; }
        public string course { get; set; }
        public string hostel { get; set; }
        public string Mbnos { get; set; }
        public string status { get; set; }
        public string intime { get; set; }
        public string outtime { get; set; }
    }
    public class getStudent
    {
        public string ClubName { get; set; }
        public string Univroll { get; set; }
        public string clubnameandtime { get; set; }
        public string Name { get; set; }
        public string course { get; set; }
        public string hostel { get; set; }
        public string Mbnos { get; set; }
        public string Wstatus { get; set; }
        public string Authstatus { get; set; }
    }
    public class getc
    {
        public string type { get; set; }
        public string roll { get; set; }
        public string status { get; set; }
        public string club_name { get; set; }
        public string date { get; set; }
    }

    public class getClubDetail
    {
        public string Clubname { get; set; }
        public string id { get; set; }
        public string Authority { get; set; }
        public string AuthorityName { get; set; }
        public string MobileNo { get; set; }
        public string StartTime { get; set; }
        public string ClosedTime { get; set; }
    }
    public class myclub
    {
        public string Univroll { get; set; }
        public string Name { get; set; }
        public string ClubName { get; set; }
        public string Status { get; set; }
        public string Wstatus { get; set; }
        public string Authstatus { get; set; }
    }


    public class getClub
    {

        public string univroll { get; set; }
        public string clubname { get; set; }
        public string type { get; set; }

    }
    public class student_record
    {
        public string sr_no { get; set; }
        public string university_roll { get; set; }
        public string name { get; set; }
        public string total_attend { get; set; }
        public string total_absent { get; set; }
        public string total_held { get; set; }
        public string percentage { get; set; }
    }
    public class subject
    {
        public string batch_id { get; set; }
        public string subject_name
        {
            get; set;
        }
    }
    public class get_section
    {
        public string course { get; set; }
        public string section_ { get; set; }
        public string Batch_id { get; set; }
    }
    public class UploadAttendanceParam
    {
        [Required]
        public string LectureId { get; set; }
        [Required]
        public string Module { get; set; }

        [Required]
        public string Topic { get; set; }

        [Required]
        public string SubTopic { get; set; }

        [Required]
        public List<LectureWithStudents> lectureLists { get; set; }
    }
    public class LectureParam
    {
        [Required]
        public string TimeTableId { get; set; }
        [Required]
        public string BatchId { get; set; }
    }
    public class TimeTableParam
    {
        [Required]
        public string DateFrom { get; set; }
        [Required]
        public string DateTo { get; set; }
    }
    public class TopicSubTopic
    {
        public TopicSubTopic(string module, string topic, string subTopic)
        {
            Module = module;
            Topic = topic == "" ? "No Topic" : topic;
            SubTopic = subTopic == "" ? "No SubTopic" : subTopic;
        }

        public string Module { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string SubTopic { get; set; } = string.Empty;
    }
    public class EmployeeTimeTable
    {
        public EmployeeTimeTable(string id, string subjectCode, string type, string batchId, string lectureNo, string lectureDate, string lectureTime, string uploadStatus, string lockStatus, string color, string disp, string engaged, string building, string roommo, string classType, List<TopicSubTopic> topicSubTopics,string course="")
        {
            Id = id;
            SubjectCode = subjectCode;
            Type = type;
            BatchId = batchId;
            LectureNo = lectureNo;
            LectureDate = lectureDate;
            LectureTime = lectureTime;
            UploadStatus = uploadStatus;
            LockStatus = lockStatus;
            Color = color;
            Display = disp;
            Engaged = engaged;
            this.topicSubTopics = topicSubTopics;
            Building = building;
            RoomNo = roommo;
            ClassType = classType;
            Course=course;
        }
        public EmployeeTimeTable()
        {

        }
        public string Id { get; set; }
        public string SubjectCode { get; set; }
        public string Type { get; set; }
        public string BatchId { get; set; }
        public string LectureNo { get; set; }
        public string LectureDate { get; set; }
        public string LectureTime { get; set; }
        public string UploadStatus { get; set; }
        public string LockStatus { get; set; }
        public string Color { get; set; }
        public string Display { get; set; }
        public string Engaged { get; set; }
        public string Building { get; set; }
        public string RoomNo { get; set; }
        public string ClassType { get; set; }
        public string Course { get; set; }
        public List<TopicSubTopic> topicSubTopics { get; set; }
    }

    public class StudentList
    {
        public StudentList(string studentId, string rollNo, string name, double attendance, string regLock, string color, string status, string ejcompany, string classRollNo, string section)
        {
            StudentId = studentId;
            UniRollNo = rollNo;
            Name = name;
            Attendance = attendance;
            RegLock = regLock;
            Color = color;
            Status = status;
            EJCompany = ejcompany;
            ClassRollNo = classRollNo;
            Section = section;
        }
        public StudentList()
        {

        }


        public string StudentId { get; set; }
        public string UniRollNo { get; set; }
        public string ClassRollNo { get; set; }
        public string Section { get; set; }
        public string Name { get; set; }
        public double Attendance { get; set; }
        public string RegLock { get; set; }
        public string Status { get; set; }
        public string EJCompany { get; set; }
        public string Color { get; set; }
        public bool Selected { get; set; } = true;
    }

    public class LectureWithStudents
    {
        public LectureWithStudents(string display, string semester, string course, string lecTime, string section, string lecDate, string lecDateParam, string lecIdParam, string batchIdParam, string lecNoParam, List<StudentList> students)
        {
            Display = display;
            Semester = semester;
            Course = course;
            LecTime = lecTime;
            Section = section;
            LecDate = lecDate;
            this.students = students;
            LecDateParam = lecDateParam;
            LecIdParam = lecIdParam;
            BatchIdParam = batchIdParam;
            LecNoParam = lecNoParam;
        }

        public string Display { get; set; }
        public string Semester { get; set; }
        public string Course { get; set; }
        public string LecTime { get; set; }
        public string Section { get; set; }
        public string LecDate { get; set; }
        public string LecDateParam { get; set; }
        public string LecIdParam { get; set; }
        public string BatchIdParam { get; set; }
        public string LecNoParam { get; set; }

        public List<StudentList> students { get; set; }
    }
    public class UserMaster
    {
        public string ErrorMessage { get; set; }
        public string UserId { get; set; }
        public string Name { get; set; }
        public string EnrollId { get; set; }
        public string Role { get; set; }
        public string CampusCode { get; set; }
        public string LoginType { get; set; } = "S";

        public UserMaster()
        {

        }

    }

    public class ColorNameToHtml
    {
        static Dictionary<string, string> colorDictionary = new Dictionary<string, string>
        {
            {color.blue.ToString(), "#2d58bd"},
            {color.aqua.ToString(), "#00FFFF"},
            {color.black.ToString(), "#162133"},
            {color.green.ToString(), "#90EE90"},
            {color.pink.ToString(), "#ffb6c1"},
            {color.yellow.ToString(), "#ffc966"},
            {color.red.ToString(), "#bf1324"},
        };
        public static string GetColorHtmlCode(string colorName)
        {
            string htmlCode = "#131414";
            colorDictionary.TryGetValue(colorName.ToLower(), out htmlCode);
            return htmlCode;
        }
    }

    public class ErrorLogApi
    {
        public ErrorLogApi(string apiController, string apiName, string empCode, string errorDetails)
        {
            ExecuteMe.DeleteInsertUpdate("INSERT into android_service_call_error(ApiController,ApiName,ErrorDescription,LogOn,EmployeeCode) VALUES ('" + apiController + "','" + apiName + "','" + errorDetails.Replace("\"", "\\\"").Replace("'", "''") + "',now(),'" + empCode + "')", Connection.Attendance.ToString());
        }

        public string ApiController { get; set; }
        public string ApiName { get; set; }
        public string EmpCode { get; set; }
        public string ErrorDetails { get; set; }
    }

    public class ApiResponse
    {
        public ApiResponse(string status, string message, string details)
        {
            Status = status;
            Message = message;
            Details = details;
        }
        public ApiResponse()
        {

        }

        public string Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
    }

    public class EmployeeSearchParam
    {
        public EmployeeSearchParam(string department, string designation)
        {
            Department = department;
            Designation = designation;
        }

        public string Name { get; set; }
        public string ContactNo { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string EmployeeCode { get; set; }
        public EmployeeSearchParam()
        {

        }
    }
    public class EmployeeSearch
    {
        public EmployeeSearch(string name, string contactNo, string department, string designation, string empCode, string email)
        {
            Name = name;
            ContactNo = contactNo;
            Department = department;
            Designation = designation;
            EmpCode = empCode;
            Email = email;
            ImageUrl = "https://glauniversity.in:8088//assets/profiles/" + empCode + ".jpg";
        }

        public string Name { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; }
        public string EmpCode { get; set; }
        public string Email { get; set; }
        public string ImageUrl { get; set; }
    }

    public class SearchStudentParam
    {
        public string Name { get; set; }
        public string RollNumber { get; set; }
        public string Course { get; set; }
        public string Semester { get; set; }
        public string FatherName { get; set; }
        public string ContactNo { get; set; }
        public string Status { get; set; }
        public string RegistrationNumber { get; set; }
        public string LibraryCode { get; set; }
        public string FatherContactNo { get; set; }
        public string FileNo { get; set; }
    }
    public class CourseList
    {
        public CourseList(int code, string name, string semester)
        {
            Code = code;
            Name = name;
            Semester = semester;
        }

        public int Code { get; set; }
        public string Name { get; set; }
        public string Semester { get; set; }
    }

    public class SearchStudent
    {
        public SearchStudent(string studentId, string rollNumber, string name, string course, string contactNo, string section, string semester, string registrationStatus, string cPI, string hostel, string fatherName, string fatherContact, string address, string email, string status)
        {
            StudentId = studentId;
            RollNumber = rollNumber;
            Name = name;
            Course = course;
            ContactNo = contactNo.Length <= 0 ? "Not Found" : contactNo; ;
            Section = section;
            Semester = semester;
            RegistrationStatus = registrationStatus;
            CPI = cPI;
            Hostel = hostel;
            FatherName = fatherName;
            FatherContact = fatherContact.Length <= 0 ? "Not Found" : fatherContact;
            Address = address;
            Status = status;
            Email = email.Length <= 0 ? "Not Found" : email;
            ImageUrl = "https://glauniversity.in:8103/" + rollNumber + ".jpg";


        }
        public SearchStudent()
        {

        }
        public string StudentId { get; set; }
        public string RollNumber { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public string Section { get; set; }
        public string Semester { get; set; }
        public string RegistrationStatus { get; set; }
        public string CPI { get; set; }
        public string Hostel { get; set; }
        public string FatherName { get; set; }
        public string FatherContact { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }
        public string ImageUrl { get; set; }
    }

    public class EmpAttendanceParam
    {
        [Required]
        public int Month { get; set; }
        [Required]
        public int Year { get; set; }
    }
    public class EmpAttendance
    {
        public EmpAttendance()
        {

        }
        public EmpAttendance(string day, string presentStatus, string inTime, string outTime, string duration, string lateIn, string earlyOut, string liEoStatus)
        {
            Day = day;
            PresentStatus = presentStatus;
            InTime = inTime;
            OutTime = outTime;
            Duration = duration;
            LateIn = lateIn;
            EarlyOut = earlyOut;
            LiEoStatus = liEoStatus;
        }

        public string Day { get; set; }
        public string PresentStatus { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }
        public string Duration { get; set; }
        public string LateIn { get; set; }
        public string EarlyOut { get; set; }
        public string LiEoStatus { get; set; }
    }

    public class EmployeeLeave
    {
        public EmployeeLeave(string sno, string name, string allowed, string availed, string balance, string typeId)
        {
            Sno = sno;
            Name = name;
            Allowed = allowed;
            Availed = availed;
            Balance = balance;
            TypeId = typeId;
        }

        public string Sno { get; set; }
        public string Name { get; set; }
        public string Allowed { get; set; }
        public string Availed { get; set; }
        public string Balance { get; set; }
        public string TypeId { get; set; }

    }

    public class LeaveDetailsParam
    {
        [Required]
        public string LeaveTypeId { get; set; }
    }
    public class LeaveDetails
    {
        public LeaveDetails(string sno, string leaveFrom, string leaveTo, string leaveType, string days, int leaveCalendarLimit)
        {
            Sno = sno;
            LeaveFrom = leaveFrom;
            LeaveTo = leaveTo;
            LeaveType = leaveType;
            Days = days;
            LeaveCalendarLimit = leaveCalendarLimit;
        }

        public string Sno { get; set; }
        public string LeaveFrom { get; set; }
        public string LeaveTo { get; set; }
        public string LeaveType { get; set; }
        public string Days { get; set; }
        public int LeaveCalendarLimit { get; set; }
    }

    public class EmployeeProfile
    {
        public EmployeeProfile()
        {

        }
        public EmployeeProfile(string name, string department, string designation, string dOJ, string contactNo, string bG, string empCode, string email, string dOB, string celDOB, string pAN, string maritalStatus, string category, string residanceAddress, string permanentAddress, string aadharNo, string state, string district, string fatherOrHusbandName, string motherName, List<EmpExperience> empExperience, List<EmpEducation> educations)
        {
            Name = Export.ToTitle(name);
            Department = department;
            Designation = Export.ToTitle(designation);
            DOJ = dOJ;
            ContactNo = contactNo;
            BG = bG;
            EmpCode = empCode;
            Email = email;
            DOB = dOB;
            CelDOB = celDOB;
            PAN = pAN;
            MaritalStatus = Export.ToTitle(maritalStatus);
            Category = category;
            ResidanceAddress = Export.ToTitle(residanceAddress);
            PermanentAddress = Export.ToTitle(permanentAddress);
            AadharNo = aadharNo;
            ImageUrl = "https://glauniversity.in:8088//assets/profiles/" + empCode + ".jpg";
            State = state;
            District = district;
            FatherOrHusbandName = Export.ToTitle(fatherOrHusbandName);
            MotherName = motherName;
            EmpExperience = empExperience;
            Educations = educations;
        }

        public string Name { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string DOJ { get; set; }
        public string ContactNo { get; set; }
        public string BG { get; set; }
        public string EmpCode { get; set; }
        public string Email { get; set; }
        public string DOB { get; set; }
        public string CelDOB { get; set; }
        public string PAN { get; set; }
        public string MaritalStatus { get; set; }
        public string Category { get; set; }
        public string ResidanceAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string AadharNo { get; set; }
        public string ImageUrl { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string FatherOrHusbandName { get; set; }
        public string MotherName { get; set; }
        public List<EmpExperience> EmpExperience { get; set; } = new List<EmpExperience>();
        public List<EmpEducation> Educations { get; set; } = new List<EmpEducation>();
    }

    public class EmpExperience
    {
        public EmpExperience() { }

        public EmpExperience(string area, string employer, string designation, string dOJ, string dOR, string salary, string lastUpdatedOn)
        {
            Area = area;
            Employer = employer;
            Designation = designation;
            DOJ = dOJ;
            DOR = dOR;
            Salary = salary;
            LastUpdatedOn = lastUpdatedOn;
        }

        public string Area { get; set; }
        public string Employer { get; set; }
        public string Designation { get; set; }
        public string DOJ { get; set; }
        public string DOR { get; set; }
        public string Salary { get; set; }
        public string LastUpdatedOn { get; set; }
    }
    public class EmpEducation
    {
        public EmpEducation() { }

        public EmpEducation(string qualification, string board, string degree, string specialization, string yOP, string resultType, string percentage, string lastUpdatedOn)
        {
            Qualification = qualification;
            Board = board;
            Degree = degree;
            Specialization = specialization;
            YOP = yOP;
            ResultType = resultType;
            Percentage = percentage;
            LastUpdatedOn = lastUpdatedOn;
        }

        public string Qualification { get; set; }
        public string Board { get; set; }
        public string Degree { get; set; }
        public string Specialization { get; set; }
        public string YOP { get; set; }
        public string ResultType { get; set; }
        public string Percentage { get; set; }
        public string LastUpdatedOn { get; set; }

    }
    public class SetupHome
    {
        public string Name { get; set; }
        public string EmpCode { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Dp { get; set; }
        public string ImageSlider { get; set; }
        public EmpAttendance empAttendance { get; set; } = new EmpAttendance();
        public string TextSlider { get; set; }
        public int IsLogout { get; set; }
        public int IsAppActive { get; set; }
        public int IsStudentSearch { get; set; }
        public int IsStaffSearch { get; set; }
        public int IsShowSalary { get; set; }
        public int IsToBeWatch { get; set; }
        public int IsChangePassword { get; set; }
        public int IsHostel { get; set; } = 0;
        public int IsTNP { get; set; } = 0;
        public int IsToBeWatchDelete { get; set; } = 0;
        public string IsWarden { get; set; } = "No";
    }

    public class Salary
    {
        public Salary(string salaryMonth, string workingDays, string grossSalary, string totalDeduction, string earning, string totalEarning, string empCode)
        {
            SalaryMonth = salaryMonth;
            WorkingDays = workingDays;
            GrossSalary = grossSalary;
            TotalDeduction = totalDeduction;
            Earning = earning;
            TotalEarning = totalEarning;

            DataTable dataTable = ExecuteMe.Select("Select   CONCAT('ACCOMODATION : ', IF(HRA_D_A='YES',if(HRA is not NULL,if(LENGTH(HRA>0),HRA,0),0),0)),CONCAT('ELECTRICITY : ',IF(ELEC_A='YES',if(ELEC is not NULL,if(LENGTH(ELEC>0),ELEC,0),0),0)),CONCAT('MESS : ',IF(MESS_A='YES',if(MESS is not NULL,if(LENGTH(MESS>0),MESS,0),0),0)),CONCAT('INCOME TAX : ',IF(TDS_A='YES',if(TDS is not NULL,if(LENGTH(TDS>0),TDS,0),0),0)),CONCAT('MEDICAL INSURANCE : ',IF(INS_A='YES',if(INS is not NULL,if(LENGTH(INS>0),INS,0),0),0)),CONCAT('UNIVERSITY CLUB : ',IF(CLUB_A='YES',if(CLUB is not NULL,if(LENGTH(CLUB>0),CLUB,0),0),0)),CONCAT('ADVANCE SALARY : ',IF(ADV_SALARY_A='YES',if(ADV_SALARY is not NULL,if(LENGTH(ADV_SALARY>0),ADV_SALARY,0),0),0)),CONCAT('SECURITY : ',IF(SECURITY_A='YES',if(`SECURITY` is not NULL,if(LENGTH(`SECURITY`>0),`SECURITY`,0),0),0)),CONCAT('GAS : ',IF(GAS_A='YES',if(GAS is not NULL,if(LENGTH(GAS>0),GAS,0),0),0)),CONCAT('ACADEMIC FEE : ',IF(ACADEMICFEE_A='YES',if(ACADEMICFEE is not NULL,if(LENGTH(ACADEMICFEE>0),ACADEMICFEE,0),0),0)),CONCAT('OTHER DEDUCTIONS-1 : ',IF(OTHERDED1_A='YES',if(OTHERDED1 is not NULL,if(LENGTH(OTHERDED1>0),OTHERDED1,0),0),0)),CONCAT('OTHER DEDUCTIONS-2 : ',IF(OTHERDED2_A='YES',if(OTHERDED2 is not NULL,if(LENGTH(OTHERDED2>0),OTHERDED2,0),0),0)),CONCAT('OTHER DEDUCTIONS-3 : ',IF(OTHERDED3_A='YES',if(OTHERDED3 is not NULL,if(LENGTH(OTHERDED3>0),OTHERDED3,0),0),0)),CONCAT('EMPLOYEE PROVIDENT FUND : ',IF(EPF_A='YES',if(EPF is not NULL,if(LENGTH(EPF>0),EPF,0),0),0)) from salary_management.monthlysalarydescription where `EMPLOYEE CODE`='" + empCode + "' And SALMONTH='" + salaryMonth + "' ORDER BY FIELD(SUBSTRING_INDEX(SALMONTH,', ',1),'January','February','March','April','May','June','July','August','September','October','November','December')  DESC", Connection.Salary.ToString());
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataColumn column in dataTable.Columns)
                {
                    DeductionDetails.Add(dataTable.Rows[0][column.ColumnName].ToString());
                }
            }
        }

        public string SalaryMonth { get; set; } = string.Empty;
        public string WorkingDays { get; set; } = string.Empty;
        public string GrossSalary { get; set; }
        public string TotalDeduction { get; set; }
        public string Earning { get; set; }
        public string TotalEarning { get; set; }
        public List<string> DeductionDetails { get; set; } = new List<string>();

    }
    public class SalaryParam
    {
        [Required]
        public int SalaryYear { get; set; }
    }

    public class EventCalenderParam
    {
        [Required]
        public string DateTill { get; set; }
    }
    public class EventCalender
    {
        public EventCalender(string caption, string message, string cagtegory, string department, string start, string end, string venue)
        {
            Caption = caption;
            Message = message;
            Cagtegory = cagtegory;
            Department = department;
            Start = start;
            End = end;
            Venue = venue;
        }

        public string Caption { get; set; }
        public string Venue { get; set; }
        public string Message { get; set; }
        public string Cagtegory { get; set; }
        public string Department { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
    }

    public class Hierarchy
    {
        public Hierarchy() { }

        public Hierarchy(string name, string postName, string employeeName, string employeeCode, string email, string contactNo, string subject = null)
        {
            Name = name;
            PostName = postName;
            EmployeeName = employeeName;
            EmployeeCode = employeeCode;
            Email = email;
            ContactNo = contactNo;
            ImageUrl = "https://glauniversity.in:8088//assets/profiles/" + employeeCode + ".jpg";
            Subject = subject;
        }

        public string Name { get; set; }
        public string PostName { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public string ImageUrl { get; set; }
        public string Subject { get; set; } = string.Empty;
    }

    public class HierarchyParam
    {
        [Required]
        public string HostelName { get; set; }
    }

    public class ToBeWatchHead
    {
        public ToBeWatchHead()
        {

        }

        public ToBeWatchHead(string head, string[] text)
        {
            Head = head;
            Text = text;
        }

        public string Head { get; set; }
        public string[] Text { get; set; }
    }

    public class ToBeWatch : SearchStudent
    {
        public ToBeWatch()
        {

        }
        public ToBeWatch(string studentId, string rollNumber, string name, string course, string contactNo, string section, string semester, string registrationStatus, string cPI, string hostel, string fatherName, string fatherContact, string address, string email, string status, string watchCategory, string remark, string submittedBy, string submittedOn, int id = 0) : base(studentId, rollNumber, name, course, contactNo, section, semester, registrationStatus, cPI, hostel, fatherName, fatherContact, address, email, status)
        {
            WatchCategory = watchCategory;
            Remark = remark;
            SubmittedBy = submittedBy;
            SubmittedOn = submittedOn;
            Id = id;
        }
        public int Id { get; set; }
        public string WatchCategory { get; set; }
        public string Remark { get; set; }
        public string SubmittedBy { get; set; }
        public string SubmittedOn { get; set; }
    }

    public class ToBeWatchedParam
    {
        [Required]
        public string Type { get; set; }
        public string SubType { get; set; }
        public string Name { get; set; }
        public string RollNo { get; set; }
        public string Course { get; set; }
        [Required]
        public string Status { get; set; }
    }

    public class StudentTimeTableParam
    {
        [Required]
        public string UniversityRollNo { get; set; }

        [Required]
        public string LectureDate { get; set; }
    }
    public class StudentFeeStuctureParam
    {
        [Required]
        public string UniversityRollNo { get; set; }
    }

    public class ToBeWatchEntryParam
    {
        [Required]
        public string UniversityRollNo { get; set; }

        [Required]
        public string ComeFrom { get; set; }

        [Required]
        public string Type { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public string Remark { get; set; }

        [Required]
        public string Operation { get; set; }
    }

    public class StudentLeaveDetails
    {
        public StudentLeaveDetails(int id, string name, string dateFrom, string dateTo, string status, string empRemark, string purpose, string place, string district, string course, string hostel, string roomNo, string application)
        {
            Id = id;
            Name = name;
            DateFrom = dateFrom;
            DateTo = dateTo;
            Status = status;
            EmpRemark = empRemark;
            Purpose = purpose;
            Place = place;
            Course = course;
            Hostel = hostel;
            Application = application;
            District = district;
            RoomNo = roomNo;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string Status { get; set; }
        public string EmpRemark { get; set; }
        public string Purpose { get; set; }
        public string Place { get; set; }
        public string Course { get; set; }
        public string Hostel { get; set; }
        public string RoomNo { get; set; }
        public string Application { get; set; }
        public string District { get; set; }
    }

    public class StudentLeaveDetailsParam
    {
        [Required]
        public string HostelName { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public string LeaveType { get; set; }
    }
    public class StudentLeaveIdParam
    {
        [Required]
        public string StudentLeaveId { get; set; }

        [Required]
        public string Operation { get; set; }

        [Required]
        [MinLength(10, ErrorMessage = "Minimum 10 Charecters Required")]
        public string Remarks { get; set; }
    }

    public class HostelerSearch
    {
        public string HostelName { get; set; }
        public string UniversityRollNo { get; set; }
        public string StudentName { get; set; }
        public string Course { get; set; }
        public string Year { get; set; }
        public string Floor { get; set; }
        public string RoomNo { get; set; }
        public string ContactNo { get; set; }
        public string FatherName { get; set; }
        public string ImageUrl { get; set; }
        public string FatherContactNo { get; set; }
        public HostelerSearch()
        {

        }

        public HostelerSearch(string hostelName, string universityRollNo, string studentName, string course, string year, string floor, string roomNo, string contactNo, string fatherName, string fatherContactNo)
        {
            HostelName = hostelName;
            UniversityRollNo = universityRollNo;
            StudentName = studentName;
            Course = course;
            Year = year;
            Floor = floor;
            RoomNo = roomNo;
            ContactNo = contactNo;
            ImageUrl = "http://glauniversity.in:8101/" + universityRollNo + ".jpg";
            FatherName = fatherName;
            FatherContactNo = fatherContactNo;
        }
    }

    public class AbsentHosteler
    {
        public AbsentHosteler(string hostelName, string universityRollNo, string studentName, string course, string year, string floor, string roomNo, string contactNo, string fatherName, string fatherContact, string remark, string attendance)
        {
            HostelName = hostelName;
            UniversityRollNo = universityRollNo;
            StudentName = studentName;
            Course = course;
            Year = year;
            Floor = floor;
            RoomNo = roomNo;
            ContactNo = contactNo;
            FatherName = fatherName;
            FatherContact = fatherContact;
            Remark = remark;
            Attendance = attendance;
            ImageUrl = "http://glauniversity.in:8101/" + universityRollNo + ".jpg";
        }

        public string HostelName { get; set; }
        public string UniversityRollNo { get; set; }
        public string StudentName { get; set; }
        public string Course { get; set; }
        public string Year { get; set; }
        public string Floor { get; set; }
        public string RoomNo { get; set; }
        public string ContactNo { get; set; }
        public string FatherName { get; set; }
        public string FatherContact { get; set; }
        public string Remark { get; set; }
        public string Attendance { get; set; }
        public string ImageUrl { get; set; }
    }

    public class AbsentHostelerParam
    {
        [Required]
        public string HostelName { get; set; }

        [Required]
        public string Date { get; set; }
        [Required]
        public string Status { get; set; }
    }

    public class AbsentHostelerApprovalParam
    {
        [Required]
        public string UniversityRollNo { get; set; }

        [Required]
        public string Date { get; set; }
        [Required]
        public string Remarks { get; set; }
    }

    public class ForgotPasswordParam
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        public string OfficialEmail { get; set; }
    }

    public class MyPendency
    {
        public MyPendency()
        {

        }
        public MyPendency(string requestBy, string referenceNo, string session, string type, string subType, string firmName, string relativePerson, string relativePersonDepartment, string amount, string forDate, string remark)
        {
            RequestBy = requestBy;
            ReferenceNo = referenceNo;
            Session = session;
            Type = type;
            SubType = subType;
            FirmName = firmName;
            RelativePerson = relativePerson;
            RelativePersonDepartment = relativePersonDepartment;
            Amount = amount;
            ForDate = forDate;
            Remark = remark;
        }

        public string RequestBy { get; set; }
        public string ReferenceNo { get; set; }
        public string Session { get; set; }
        public string Type { get; set; }
        public string SubType { get; set; }
        public string FirmName { get; set; }
        public string RelativePerson { get; set; }
        public string RelativePersonDepartment { get; set; }
        public string Amount { get; set; }
        public string ForDate { get; set; }
        public string Remark { get; set; }
    }

    public class PendencyHead
    {
        public PendencyHead()
        {

        }
        public PendencyHead(string head, List<MyPendency> pendencies)
        {
            Head = head;
            Pendencies = pendencies;
        }

        public string Head { get; set; }
        public List<MyPendency> Pendencies { get; set; }
    }

    public class HelpAndSupportHeading
    {
        public HelpAndSupportHeading()
        {

        }
        public HelpAndSupportHeading(string category, List<HelpAndSupport> helpAndSupports)
        {
            Category = category;
            HelpAndSupports = helpAndSupports;
        }

        public string Category { get; set; }
        public List<HelpAndSupport> HelpAndSupports { get; set; }
    }
    public class HelpAndSupport
    {
        public HelpAndSupport()
        {

        }
        public HelpAndSupport(string name, string email, string contactNo, string role, string empCode)
        {
            Name = name;
            Email = email;
            ContactNo = contactNo;
            Role = role;
            ImageUrl = "https://glauniversity.in:8088//assets/profiles/" + empCode + ".jpg";
        }

        public string Name { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public string Role { get; set; }
        public string ImageUrl { get; set; }
    }

    public class PurchaseApproval
    {
        public PurchaseApproval()
        {

        }
        public string CampusName { get; set; }
        public string ForDepartment { get; set; }
        public string FirmName { get; set; }
        public string FirmID { get; set; }
        public string RejectedReason { get; set; }
        public string RelativePersonID { get; set; }
        public string RelativePersonName { get; set; }
        public string ReferenceNo { get; set; }
        public string Session { get; set; }
        public string MyType { get; set; }
        public string Purpose { get; set; }
        public string TotalItem { get; set; }
        public string TotalAmount { get; set; }
        public string Status { get; set; }
        public string BillDate { get; set; }
        public string IniName { get; set; }
        public string AppDate { get; set; }
        public string IniOn { get; set; }
        public string App1Name { get; set; }
        public string App2Name { get; set; }
        public string App3Name { get; set; }
        public string App4Name { get; set; }
        public string App1Status { get; set; }
        public string App2Status { get; set; }
        public string App3Status { get; set; }
        public string App4Status { get; set; }
        public string App1On { get; set; }
        public string App2On { get; set; }
        public string App3On { get; set; }
        public string App4On { get; set; }
        public string App1ID { get; set; }
        public string App2ID { get; set; }
        public string App3ID { get; set; }
        public string App4ID { get; set; }
        public string ByPass { get; set; }
        public string BillId { get; set; }
        public string CancelledReason { get; set; }
        public string CancelledOn { get; set; }
        public string CancelledBy { get; set; }
        public string CloseReason { get; set; }
        public string CloseOn { get; set; }
        public string CloseBy { get; set; }

        public string FinalStat { get; set; }
        public string BudgetRequired { get; set; }
        public string BudgetAmount { get; set; }
        public string PreviousTaken { get; set; }
        public string CurStatus { get; set; }
        public string BudgetStatus { get; set; }
        public string PrintUrl { get; set; }
        public string FirmDetailsUrl { get; set; }
        public bool CanApprove { get; set; } = false;
        public bool CanReject { get; set; } = false;
        public string LoginId { get; set; }
        public int LogSquence { get; set; }
        public PurchaseApproval(string campusName, string forDepartment, string firmName, string firmID, string rejectedReason, string relativePersonID, string relativePersonName, string referenceNo, string session, string myType, string purpose, string totalItem, string totalAmount, string status, string billDate, string iniName, string appDate, string iniOn, string app1Name, string app2Name, string app3Name, string app4Name, string app1Status, string app2Status, string app3Status, string app4Status, string app1On, string app2On, string app3On, string app4On, string app1ID, string app2ID, string app3ID, string app4ID, string byPass, string billId, string cancelledReason, string cancelledOn, string cancelledBy, string closeReason, string closeOn, string closeBy, string finalStat, string budgetRequired, string budgetAmount, string previousTaken, string curStatus, string budgetStatus, string loginId, string loginId_Add)
        {
            CampusName = campusName;
            ForDepartment = forDepartment;
            FirmName = firmName;
            FirmID = firmID;
            RejectedReason = rejectedReason;
            RelativePersonID = relativePersonID;
            RelativePersonName = relativePersonName;
            ReferenceNo = referenceNo;
            Session = session;
            MyType = myType;
            Purpose = purpose;
            TotalItem = totalItem;
            TotalAmount = totalAmount;
            Status = status;
            BillDate = billDate;
            IniName = iniName;
            AppDate = appDate;
            IniOn = iniOn;
            App1Name = Export.ToTitle(app1Name);
            App2Name = Export.ToTitle(app2Name);
            App3Name = Export.ToTitle(app3Name);
            App4Name = Export.ToTitle(app4Name);
            App1Status = app1Status;
            App2Status = app2Status;
            App3Status = app3Status;
            App4Status = app4Status;
            App1On = app1On;
            App2On = app2On;
            App3On = app3On;
            App4On = app4On;
            App1ID = app1ID;
            App2ID = app2ID;
            App3ID = app3ID;
            App4ID = app4ID;
            ByPass = byPass;
            BillId = billId;
            CancelledReason = cancelledReason;
            CancelledOn = cancelledOn;
            CancelledBy = cancelledBy;
            CloseReason = closeReason;
            CloseOn = closeOn;
            CloseBy = closeBy;
            FinalStat = finalStat;
            BudgetRequired = budgetRequired;
            BudgetAmount = budgetAmount;
            PreviousTaken = previousTaken;
            CurStatus = curStatus;
            BudgetStatus = budgetStatus;
            LoginId = loginId;
            CanReject = app4ID == "GLAVIVEK" && app4Status == "Approved" ? false : true;

            CanApprove = status == "Pending" && (((app1ID == loginId || app1ID == loginId_Add) && app1Status == "Pending") || ((app2ID == loginId || app2ID == loginId_Add) && app2Status == "Pending") || ((app3ID == loginId || app3ID == loginId_Add) && app3Status == "Pending") || ((app4ID == loginId || app4ID == loginId_Add) && app4Status == "Pending")) ? true : false;

            CanReject = CanReject && CanApprove ? true : false;


            PrintUrl = "http://glauniversity.in:8081/Reports/PO.aspx?Id=" + referenceNo;
            //FirmDetailsUrl = "http://glauniversity.in:8081/Reports/FirmPaidReport.aspx?VId=" + firmID+ "&SubId=";// page contails session thats why not able to used
            LogSquence = FindAppSequence(loginId_Add);
        }
        protected void FindAppStatus()
        {

        }
        protected int FindAppSequence(string LoginId_Add)
        {
            if (App1ID == LoginId || App1ID == LoginId_Add)
            {
                return 1;
            }
            else if (App2ID == LoginId || App2ID == LoginId_Add)
            {
                return 2;
            }
            else if (App3ID == LoginId || App3ID == LoginId_Add)
            {
                return 3;
            }
            else if (App4ID == LoginId || App4ID == LoginId_Add)
            {
                return 4;
            }
            else
            {
                return 0;
            }
        }
    }

    public class Campus
    {
        public Campus(string campus_code, string campus_name)
        {
            this.campus_code = campus_code;
            this.campus_name = campus_name;
        }
        public Campus()
        {

        }
        public string campus_code { get; set; }
        public string campus_name { get; set; }
    }
    public class Depart
    {
        public string department { get; set; }
    }
    public class ApprovalList
    {
        public string seq_no { get; set; }
        public bool show_button { get; set; }
        public string IsRejectable { get; set; }
        public string PreviousCancelRemark { get; set; }
        public string Test { get; set; }
        public string RejectedReason { get; set; }
        public string PreviousReason { get; set; }
        public string RelativePersonID { get; set; }
        public string RelativePersonName { get; set; }
        public string ReferenceNo { get; set; }
        public string Session { get; set; }
        public string MyType { get; set; }
        public string Purpose { get; set; }
        public string TotalItem { get; set; }
        public string TotalAmount { get; set; }
        public string Status { get; set; }
        public string ExeOn { get; set; }
        public string IniName { get; set; }
        public string AppDate { get; set; }
        public string IniOn { get; set; }
        public string CampusName { get; set; }
        public string App1Name { get; set; }
        public string App2Name { get; set; }
        public string App3Name { get; set; }
        public string App4Name { get; set; }
        public string App1Status { get; set; }
        public string App2Status { get; set; }
        public string App3Status { get; set; }
        public string App4Status { get; set; }
        public string App1On { get; set; }
        public string App2On { get; set; }
        public string App3On { get; set; }
        public string App4On { get; set; }
        public string App1ID { get; set; }
        public string App2ID { get; set; }
        public string App3ID { get; set; }
        public string App4ID { get; set; }
        public string ByPass { get; set; }
        public string BillId { get; set; }
        public string CancelledReason { get; set; }
        public string CancelledOn { get; set; }
        public string CancelledBy { get; set; }
        public string CloseReason { get; set; }
        public string CloseOn { get; set; }
        public string CloseBy { get; set; }
        public string FinalStat { get; set; }
        public string BudgetRequired { get; set; }
        public string BudgetAmount { get; set; }
        public string PreviousTaken { get; set; }
        public string CurStatus { get; set; }
        public string BudgetStatus { get; set; }
        public string BudgetReferenceNo { get; set; }
        public string app1deg { get; set; }
        public string app2deg { get; set; }
        public string app3deg { get; set; }
        public string app4deg { get; set; }


    }
    public class Appro
    {
        public string reject_reason { get; set; }
        public string campus { get; set; }
        public string department { get; set; }
        public string status { get; set; }
        public string call_for { get; set; }
        public string member_sequence { get; set; }
        public string refno { get; set; }
        public string by_pass { get; set; }
        public string reason { get; set; }
        public string name { get; set; }
        public string designation { get; set; }
    }

    public class LoginOtp
    {
        public string otp { get; set; }
        public string macId { get; set; }
        public string UserId { get; set; }
        public string UserType { get; set; }
    }

    public class GetLeaveDetailParam
    {
        public string status { get; set; }
        public string call_for { get; set; }
        public string ref_no { get; set; }
    }
    public class emp_detail
    {
        public bool CancelButton { get; set; }
        public string MapId { get; set; }
        public string LoadArrangement { get; set; }
        public string LeaveEntryId { get; set; }
        public string ReferenceNo { get; set; }
        public string LeaveStatus { get; set; }
        public string LeaveType { get; set; }
        public string EntryByName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Days { get; set; }
        public string Remark { get; set; }
        public string AppDate { get; set; }
        public string Status { get; set; }
        public string RejectedReason { get; set; }
        public string RecByCode { get; set; }
        public string RecStatus { get; set; }
        public string RecByName { get; set; }
        public string RecOn { get; set; }
        public string AppByCode { get; set; }
        public string AppStatus { get; set; }
        public string AppByName { get; set; }
        public string AppOn { get; set; }

        public List<load> load_arrange { get; set; }
    }

    public class load
    {
        public bool load_button { get; set; }
        public string LeaveLoadEntryId { get; set; }
        public string Employee_Code { get; set; }
        public string Employee_Name { get; set; }
        public string Load_Date { get; set; }
        public string Load_From { get; set; }
        public string Load_To { get; set; }
        public string Status { get; set; }
        public string MyDate { get; set; }
    }
    public class load_arrangement_employee
    {
        public string first_name { get; set; }
        public string employee_code { get; set; }
        public string santioneddeptt { get; set; }
    }
    public class submit_detail
    {
        public string leavetype_id { get; set; }
        public string half_or_full { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string leave_type { get; set; }// CL,EL
        public string status { get; set; }//full day or half day
        public string outofstation { get; set; }
        public string address { get; set; }
        public string phone_no { get; set; }
        public string remark { get; set; }
        public string session { get; set; }
        public string load_arrangement { get; set; }
        public string half_status { get; set; }
        public string load_employee_list { get; set; }

    }
    public class Leave_type
    {
        public string leave_type { get; set; }
        public string leave_Id { get; set; }
    }
    public class Leavedetail
    {
        public string SequenceID { get; set; }
        public string RejectionReason { get; set; }
        public string loadentry_id { get; set; }
        public string call_for { get; set; }
        public bool button { get; set; }
        public string LoadArrangement { get; set; }
        public string LeaveEntryId { get; set; }
        public string ReferenceNo { get; set; }
        public string LeaveStatus { get; set; }
        public string LeaveType { get; set; }
        public string EntryByName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Days { get; set; }
        public string Employee_Code { get; set; }
        public string AppOn { get; set; }
        public string AppByName { get; set; }
        public string AppStatus { get; set; }
        public string AppByCode { get; set; }
        public string RecOn { get; set; }
        public string RecByName { get; set; }
        public string RecStatus { get; set; }
        public string RecByCode { get; set; }
        public string RejectedReason { get; set; }
        public string Status { get; set; }
        public string AppDate { get; set; }
        public string Remark { get; set; }
        public List<load> load_arrange { get; set; }
    }
    public class coursehead
    {

        public string course { get; set; }

        public string branch { get; set; }
        public string semester { get; set; }
        public string course_code { get; set; }


    }
    public class SubmitAdvertisementDetail
    {
        public string Caption { get; set; }
        public string Message { get; set; }
        public string video_link { get; set; }
        public string Department { get; set; }
        public string Gender { get; set; }
        public List<coursehead1> Courses { get; set; }

    }
    public class coursehead1
    {

        public string course { get; set; }

        public string branch { get; set; }
        public string semester { get; set; }
        public string course_code { get; set; }


    }
    public class GetAddDetail
    {
        public string TransactionID { get; set; }
        public string Caption { get; set; }

    }
    public class NoticeInsertModel
    {
        public string Type { get; set; }
        public string Message { get; set; }
        public string video_link { get; set; }
        public List<course> courses { get; set; }
        public string SendOn { get; set; }
    }
    public class course
    {
        public string CourseName { get; set; }
    }

    public class getFilterDetail
    {
        public List<getValueForAcademic> gvalforacademic { get; set; }
        public List<gender> genders { get; set; }
    }

    public class getValueForAcademic
    {
        public string AdmitType { get; set; }
        public string Year { get; set; }
        public string sem { get; set; }
    }
    public class gender
    {
        public string gen { get; set; }
    }
    public class campusCode
    {
        public string CampusName { get; set; }
        public string AdmitType { get; set; }
        public string Semester { get; set; }
    }
    public class SubmitCarDetailsModel
    {
        public string shairingId { get; set; }
        public string carname { get; set; }
        public string carno { get; set; }
        public string carid { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string fromplace { get; set; }
        public string toplace { get; set; }
        public string purpose { get; set; }
        public string CarId { get; set; }
        public string bookingtype { get; set; }
        public string personname { get; set; }
        public string noofperson { get; set; }
        public string minimumseat { get; set; }
        public string BookForempId { get; set; }
        public string sourcelocation { get; set; }
        public string bookingseat { get; set; }

    }
    public class ForNewModule
    {
        [Required]
        public string SubjectCode { get; set; }

        public string ChildId { get; set; }
    }
    public class Nodes
    {
        public string ParentId { get; set; } = "";
        public string NodeName { get; set; } = "";
        public string ChildId { get; set; } = "";
        public string SubjectCode { get; set; } = "";
        public string NodeType { get; set; } = "";
        public int Minutes { get; set; } = 0;

        public Nodes()
        {

        }
        public Nodes(DataRow dr)
        {
            ParentId = dr["Parent_Id"]?.ToString();
            NodeName = dr["Node_Name"]?.ToString();
            ChildId = dr["Child_Id"]?.ToString();
            SubjectCode = dr["SubjectCode"]?.ToString();
            NodeType = dr["NodeType"]?.ToString();
            Minutes = Convert.ToInt32(dr["ContactMinutes"]);
        }
    }

    public class Topics
    {
        public Nodes Node { get; set; } = new Nodes();

        public List<Topics> InnerNodes { get; set; } = new List<Topics>();
    }
    public class LEmpDate
    {
        public string Date123 { get; set; }
    }
    public class LeaveEmployee
    {

        public string Name { get; set; }
        public string LiEoStatus { get; set; }
        public string Duration { get; set; }
        public string LateIn { get; set; }
        public string EarlyOut { get; set; }
        public string PresentStatus { get; set; }
        public string EmpCode { get; set; }
        public string Status { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }

    }
    public class SubmitRatingClass
    {
        public string RatingCount { get; set; }
        public string lectID { get; set; }
        public string batchID { get; set; }
        public string Comment { get; set; }
        public string Type { get; set; }


    }
    public class QuizIds
    {
        public string Id { get; set; }
    }
    public class QuizQuestionAttempt
    {
        public string QuestionNo { get; set; }
        public string Question { get; set; }
        public string TotalOption { get; set; }
        public string CorrectOption { get; set; }
        public string SelectedOption { get; set; }
        public string Score { get; set; }
        public string Status { get; set; }
    }
    public class searchemployeeV
    {
        public string name { get; set; }
        public string employeeid { get; set; }
        public string referenceperson { get; set; }
        public string purpose { get; set; }
        public string district { get; set; }
        public string meetingwith { get; set; }
        public string result { get; set; }
        public string result1 { get; set; }
        public string mobileno { get; set; }
        public string barcode { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string country { get; set; }


    }
    public class Gates
    {
        public string Text { get; set; }
        public string Value { get; set; }
    }
    public class visitor
    {
        public string id { get; set; }
        public string name { get; set; }
        public string mobileno { get; set; }
        public string vechileno { get; set; }
        public string noofperson { get; set; }
        public string district { get; set; }
        public string lunchfacility { get; set; }
        public string residentialaddress { get; set; }
        public string purpose { get; set; }
        public string meetingwith { get; set; }
        public string referenceperson { get; set; }
        public string result { get; set; }
        public string result1 { get; set; }
        public string result2 { get; set; }
        public string imagedata { get; set; }
        public string userid { get; set; }
        public string username { get; set; }
        public string gate { get; set; }
        public string sunivroll { get; set; }
        public string sname { get; set; }
        public string scourse { get; set; }
        public string smobile { get; set; }
        public string hostel { get; set; }
        public string status { get; set; }
        public string intime { get; set; }
        public string outtime { get; set; }

        public string createdfrom { get; set; }
        public string createdon { get; set; }
        public string companyname { get; set; }
        public string remarks { get; set; }
        public string loginuserid { get; set; }
        public string loginusername { get; set; }
        public string temperature { get; set; }
        public string visitingdate { get; set; }
        public string visittype { get; set; }
        public string country { get; set; }
        public string ReSchedule { get; set; }
        public string OTP { get; set; }
        public string aadharno { get; set; }
    }
    public class forstudent
    {
        public string name { get; set; }
        public string email { get; set; }
        public string roll { get; set; }
        public string course { get; set; }
        public string year { get; set; }
        public string section { get; set; }
        public string phone { get; set; }
        public int feepaid { get; set; }
        public int pendingfee { get; set; }
        public string gender { get; set; }
        public string address { get; set; }
        public string stoppage { get; set; }
        public string father_name { get; set; }
        public string father_phone { get; set; }
        public string reg { get; set; }

    }
    public class OutputRequest
    {
        public string message { get; set; }
    }
    public class MentorStudents
    {
        public string Student_ID { get; set; } = "";
        public string Course_Code { get; set; } = "";
        public string Semester { get; set; } = "";
        public string CampusCode { get; set; } = "";
        public string AdmissionSubSession { get; set; }
        public string MRollNo { get; set; } = "";
        public string Employee_ID { get; set; } = "";
        public string Tag { get; set; } = "";
        public string Student_FName { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Category { get; set; } = "";
        public string Sub_Category { get; set; } = "";
        public string Father_Name { get; set; } = "";
        public string Mother_Name { get; set; } = "";
        public string Corr_Mob_Student { get; set; } = "";
        public string Mode_GLAU_Rgno { get; set; } = "";
        public string Employee_Name { get; set; } = "";
        public string Department { get; set; } = "";
        public string Designation { get; set; } = "";
        public string MyCPI { get; set; } = "";
        public string MyTotalBack { get; set; } = "";
        public string AttPer { get; set; } = "";
        public string Corr_Mob_Father { get; set; } = "";
        public string RegisterStatus { get; set; } = "";
        public string EJ { get; set; } = "";
        public string EJStatus { get; set; } = "";
        public string EncryptedId { get; set; } = "";

        public string CompanyPlaced { get; set; } = "";
        public string InformationLink { get; set; } = "";
        public string CBCSLink { get; set; } = "";
        public string TimeTable { get; set; } = "";
        public string CommunicationLink { get; set; } = "";
        public string PlacementActivitiesLink { get; set; } = "";
        public string FeesLink { get; set; } = "";

        public MentorStudents()
        {

        }
        public MentorStudents(DataRow dr)
        {
            this.Student_ID = dr["Student_ID"].ToString();
            this.Course_Code = dr["Course_Code"].ToString();
            this.Semester = dr["Semester"].ToString();
            this.CampusCode = dr["CampusCode"].ToString();
            this.AdmissionSubSession = dr["AdmissionSubSession"].ToString();
            this.MRollNo = dr["MRollNo"].ToString();
            this.Employee_ID = dr["Employee_ID"].ToString();
            this.Tag = dr["Tag"].ToString();
            this.Student_FName = Export.ToTitle(dr["Student_FName"].ToString());
            this.Gender = dr["Gender"].ToString();
            this.Category = dr["Category"].ToString();
            this.Sub_Category = dr["Sub_Category"].ToString();
            this.Father_Name = Export.ToTitle(dr["Father_Name"].ToString());
            this.Mother_Name = Export.ToTitle(dr["Mother_Name"].ToString());
            this.Corr_Mob_Student = dr["Corr_Mob_Student"].ToString();
            this.Mode_GLAU_Rgno = dr["Mode_GLAU_Rgno"].ToString();
            this.Employee_Name = dr["Employee_Name"].ToString();
            this.Department = dr["Department"].ToString();
            this.Designation = dr["Designation"].ToString();
            this.MyCPI = dr["MyCPI"].ToString();
            this.MyTotalBack = dr["MyTotalBack"].ToString();
            this.AttPer = dr["AttPer"].ToString();
            this.Corr_Mob_Father = dr["Corr_Mob_Father"].ToString();
            this.RegisterStatus = dr["RegisterStatus"].ToString();
            this.EJ = dr["EJ"].ToString();
            this.EJStatus = dr["EJStatus"].ToString();
            this.CompanyPlaced = dr["CompanyPlaced"].ToString();

            this.EncryptedId = Export.Encrypt(dr["Student_ID"].ToString());

            //InformationLink = $"https://glauniversity.in/studentinformation.aspx?RefID={this.EncryptedId}";
            //CBCSLink = $"https://glauniversity.in/studentinformationplc.aspx?RefID={this.EncryptedId}&Mode=CBCS";
            //TimeTable = $"https://glauniversity.in/studentinformationtimetable.aspx?RefID={this.EncryptedId}";
            //CommunicationLink = $"Report/Extra/StudentChatShow.aspx?RefID={this.EncryptedId}";
            //PlacementActivitiesLink = $"https://glauniversity.in/studentinformationplc.aspx?RefID={this.EncryptedId}";
            //FeesLink = $"https://glauniversity.in/studentinformationfee.aspx?RefID={this.EncryptedId}";
        }
    }
}