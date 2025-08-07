using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using static StudentPortalMaterial.Controllers.HomeController;

namespace StudentPortalMaterial.WebApi
{
    public class get_impAlert
    {
        internal string app_alert;

        public string mytype { get; set; }

        public string company_name { get; set; }

        public string visitTo { get; set; }
    }
    public class StudentModel
    {
    }
    public class StudentHomeApp
    {
        public string CurrentAttendance { get; set; }
        public string CurrentPercentage { get; set; }
        public string CurrentSection { get; set; }
        public string IsLogout { get; set; } = "No";
        public string StudentID { get; set; }
        public string UniversityRoll { get; set; }
        public string Name { get; set; }
        public string ContactNo { get; set; }
        public string OfficialEmail { get; set; }
        public string PersonalEmail { get; set; }
        public string Course { get; set; }
        public string Branch { get; set; }
        public string Tag { get; set; }
        public string Semester { get; set; }
        public string Campus { get; set; }
        public string BG { get; set; }
        public string Category { get; set; }
        public string Religion { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string LibCode { get; set; }
        public string ImageUrl { get; set; }
        public string RegistrationStatus { get; set; }
        public Address PerpanentAddress { get; set; }
        public Address CorrAddress { get; set; }
        public List<Education> Educations { get; set; }
        public EmergencyConact EmergencyConact { get; set; }
        public ParentsDetails FatherDetails { get; set; }
        public ParentsDetails MotherDetails { get; set; }
        public string IsHosteler { get; set; } = "No";
        public string TextSlider { get; set; }
        public string ImageSlider { get; set; }
    }

    public class Address
    {
        public Address(string per_Area, string per_Country, string per_District, string per_HNO, string per_Phno, string per_Pin, string per_Post, string per_State)
        {
            Area = per_Area;
            Country = per_Country;
            District = per_District;
            HourseNo = per_HNO;
            Phno = per_Phno;
            Pin = per_Pin;
            Post = per_Post;
            State = per_State;
        }

        public string Area { get; set; }
        public string Country { get; set; }
        public string District { get; set; }
        public string HourseNo { get; set; }
        public string Phno { get; set; }
        public string Pin { get; set; }
        public string Post { get; set; }
        public string State { get; set; }
    }

    public class Education
    {
        public Education(string qualification, string rollNumber, string stream, string boardOrUniversity, string schoolOrCollegeName, string passingYear, string subjects, string maxMarks, string obtainedMarks, string percentage, string country, string state, string district)
        {
            Qualification = qualification;
            RollNumber = rollNumber;
            Stream = stream;
            BoardOrUniversity = boardOrUniversity;
            SchoolOrCollegeName = schoolOrCollegeName;
            PassingYear = passingYear;
            Subjects = subjects;
            MaxMarks = maxMarks;
            ObtainedMarks = obtainedMarks;
            Percentage = percentage;
            Country = country;
            State = state;
            District = district;
        }

        public string Qualification { get; set; } = string.Empty;

        public string RollNumber { get; set; } = string.Empty;

        public string Stream { get; set; } = string.Empty;

        public string BoardOrUniversity { get; set; } = string.Empty;

        public string SchoolOrCollegeName { get; set; } = string.Empty;

        public string PassingYear { get; set; } = string.Empty;

        public string Subjects { get; set; } = string.Empty;

        public string MaxMarks { get; set; } = string.Empty;

        public string ObtainedMarks { get; set; } = string.Empty;

        public string Percentage { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;
    }

    public class EmergencyConact
    {
        public EmergencyConact(string name, string city, string relationship, string mobileNumber)
        {
            Name = name;
            City = city;
            Relationship = relationship;
            MobileNumber = mobileNumber;
        }

        public string Name { get; set; }
        public string City { get; set; }
        public string Relationship { get; set; }
        public string MobileNumber { get; set; }
    }

    public class ParentsDetails
    {
        public ParentsDetails(string name, string email, string contactNo, string occupasion, string qualification)
        {
            Name = name;
            Email = email;
            ContactNo = contactNo;
            Occupasion = occupasion;
            Qualification = qualification;
        }

        public string Name { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public string Occupasion { get; set; }
        public string Qualification { get; set; }
    }

    public class TimeTable
    {
        public TimeTable(string lecTime, string building, string subject, string employee, string isFuture, string batchId, string studentId, string status, string lecNo, string lecDate)
        {
            LecTime = lecTime;
            Building = building;
            Subject = subject;
            Employee = Export.ToTitle(employee);
            IsFuture = isFuture;
            BatchId = batchId;
            StudentId = studentId;
            Status = status;
            LecNo = lecNo;
            LecDate = lecDate;
            if (isFuture == "Y")
            {
                Status = "Upcoming Lecture";
            }
            else
            {
                DataTable DD = ExecuteMe.Select("Select `Status` from lecture_master A, lecture_attendance B where A.Lecture_ID=B.Lecture_ID And Student_ID='" + studentId + "'  And LectureTime='" + lecTime + "' And Lecture_Date='" + lecDate + "' And Lecture_No='" + lecNo + "' And Batch_ID='" + batchId + "'", Connection.Attendance.ToString());
                if (DD.Rows.Count <= 0)
                {
                    Status = "N/A";
                }
                else
                {
                    Status = (DD.Rows[0][0].ToString() == "1" ? "Present" : DD.Rows[0][0].ToString() == "0" ? "Absent" : DD.Rows[0][0].ToString() == "L" ? "Leave" : "????");
                }
            }
            
        }

        public string LecNo { get; set; }
        public string LecTime { get; set; }
        public string LecDate { get; set; }
        public string Building { get; set; }
        public string Subject { get; set; }
        public string Employee { get; set; }
        public string IsFuture { get; set; }
        public string BatchId { get; set; }
        public string StudentId { get; set; }
        public string Status { get; set; }

    }
    public class TodayTimeTableParam
    {
        [Required]
        public string LecDate { get; set; }=string.Empty;
    }

    public class FeeStructure
    {
        public FeeStructure()
        {
            
        }

        public FeeStructure(string feeOf, string feeMode, string required, string deposite, string scholarship, string balance, string status)
        {
            FeeOf = feeOf;
            FeeMode = feeMode;
            Required = required;
            Deposite = deposite;
            Scholarship = scholarship;
            Balance = balance;
            Status = status;
        }

        public string FeeOf { get; set; }
        public string FeeMode { get; set; }
        public string Required { get; set; }
        public string Deposite { get; set; }
        public string Scholarship { get; set; }
        public string Balance { get; set; }
        public string Status { get; set; }
    }
    public class PaymentHistory
    {
        public PaymentHistory(string feeType, string paymentMode, string paymentAmount, string paymentOn, string status)
        {
            FeeType = feeType;
            PaymentMode = paymentMode;
            PaymentAmount = paymentAmount;
            PaymentOn = paymentOn;
            Status = status;
        }

        public string FeeType { get; set; }
        public string PaymentMode { get; set; }
        public string PaymentAmount { get; set; }
        public string PaymentOn { get; set; }
        public string Status { get; set; }
    }
    public class StudentCurrentSubject {
        public StudentCurrentSubject()
        {
            
        }

        public StudentCurrentSubject(string studentId, string batchId, string subjectCode, string subjectName, string employeeCode, string employeeName, string subjectType, string lectureType, string credit, int attended, int held, int leave, int total, double lecturePercentage)
        {
            BatchId = batchId;
            SubjectCode = subjectCode;
            SubjectName = subjectName;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            SubjectType = subjectType;
            LectureType = lectureType;
            Credit = credit;
            Attended = attended;
            Held = held;
            Leave = leave;
            Total = total;
            LecturePercentage = lecturePercentage;
            EmpImageUrl = "https://glauniversity.in:8088//assets/profiles/" + employeeCode + ".jpg"; ;
            StudentId = studentId;
        }

        public string StudentId { get; set; }
        public string BatchId { get; set; }
        public string SubjectCode { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string EmpImageUrl { get; set; }
        public string SubjectType { get; set; } = string.Empty;
        public string LectureType { get; set; } = string.Empty;
        public string Credit { get; set; } = string.Empty;
        public int Attended { get; set; } = 0;
        public int Held { get; set; } = 0;
        public int Leave { get; set; } = 0;
        public int Total { get; set; } = 0;
        public double LecturePercentage { get; set; } = 0.00;
    }

    public class Notification
    {
        public Notification(int id, string category, int seenStaus, string startDate, string endDate, string caption, string message, string imagePath, string pdfPath, string videoPath, string eventStart, string uploadedOn, string attachmentType)
        {
            Id = id;
            Category = category;
            SeenStaus = seenStaus;
            StartDate = startDate;
            EndDate = endDate;
            Caption = caption;
            Message = message;
            ImagePath = imagePath;
            PdfPath = pdfPath;
            VideoPath = videoPath;
            EventStart = eventStart;
            UploadedOn = uploadedOn;
            AttachmentType = attachmentType;
        }

        public int Id { get; set; } 
        public string Category { get; set; }
        public int SeenStaus { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Caption { get; set; }
        public string Message { get; set; }
        public string ImagePath { get; set; }
        public string PdfPath { get; set; }
        public string VideoPath { get; set; }
        public string EventStart { get; set; }
        public string UploadedOn { get; set; }
        public string AttachmentType { get; set; }
    }
    public class LibraryTransaction
    {
        public LibraryTransaction(string title, string author, string publication, string returnedOn, string status, string issuedOn)
        {
            Title = title;
            Author = author;
            Publication = publication;
            ReturnedOn = returnedOn;
            Status = status;
            IssuedOn = issuedOn;
        }

        public string Title { get; set; }
        public string Author { get; set; }
        public string Publication { get; set; }
        public string IssuedOn { get; set; }
        public string ReturnedOn { get; set; }
        public string Status { get; set; }
    }
    public class ResultHead
    {
        public List<DropdownTextValue> Semester { get; set; }
        public string Message { get; set; }
    }
    public class ResultParam
    {
        [Required]
        public string Value { get; set; } = string.Empty;
    }

    public class ModuleApi
    {
        public ModuleApi(string currentSession,string batchId, string module, List<TopicAPI> Topics)
        {
            Module = module;
            this.topicAPIs = Topics;
            
            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM gla_student_management.siteurls WHERE Tag='BaseUrlAttendance'", "Student");
        
            DataTable dt2 = ExecuteMe.Select("Select AssignmentID,CAST(IF(MyLink IS NULL,CONCAT('" + dtUrl.Rows[0][0].ToString() + "','/Students/Notes/Given/',EID,Type),MyLink) as CHAR) 'MyLink',Type,Module,Caption,CAST(DATE_FORMAT(UploadedOn,'%d %b') as CHAR) 'On',IF(DATEDIFF(now(),UploadedOn)<=3,'Y','N') 'IsNew' from notes_library_master where Main='Notes' And Batch='" + batchId + "' And Module='" + module + "' And `Session`='"+currentSession+"' ORDER BY UploadedOn DESC", "Student");

            List<CourseContentLink> linkList = dt2.AsEnumerable().Select(x=> new CourseContentLink(x["AssignmentID"].ToString(), x["MyLink"].ToString(), (x["Caption"].ToString() + "[ On " + x["On"].ToString() + " ]"), x["IsNew"].ToString(), x["Type"].ToString())).ToList(); 
            
            courseContentLinks = linkList;
        }
        public ModuleApi()
        {
            
        }
        public string Module { get; set; }
        public string BatchId { get; set; }
        public List<TopicAPI> topicAPIs { get; set; }
        public List<CourseContentLink> courseContentLinks { get; set; }
        
    }
    public class TopicAPI
    {
        public TopicAPI(string topic, string[] subTopic)
        {
            Topic = topic;
            SubTopic = subTopic;
        }
        public TopicAPI()
        {
            
        }
        public string Topic { get; set; }
        public string[] SubTopic { get; set; }
    }
    public class get_Assignment_detail
    {
        public string student_id { get; set; }
        public string AssignmentId { get; set; }
        public string ExpireOn { get; set; }
        public string batch_id { get; set; }
        public string SubjectType { get; set; }
        public string SubjectName { get; set; }
        public string Status { get; set; }
        public string Caption { get; set; }
        public string Module { get; set; }
        public string IsEvaluted { get; set; }
        public string obtain_marks { get; set; }
        public string EID { get; set; }
        public string max_marks { get; set; }
    }
    public class FeeDetailList
    {
        public string PaymentMode { get; set; }
        public string Id { get; set; }
        public string Status { get; set; }
        public string RefNo { get; set; }
        public string AppStatus { get; set; }
        public string AppOn { get; set; }
        public string Remark { get; set; }
        public string ChallanFor { get; set; }
        public string BankName { get; set; }
        public string Amount { get; set; }
        public string ProcessedOn { get; set; }
        public string EncFileName { get; set; }
        public string Session { get; set; }
    }

    public class FeeDetails
    {
        public string Amount { get; set; }
        public string DoneOn { get; set; }
        public string TransactionID { get; set; }
        public string PaymentMode { get; set; }
        public string ReferenceNo { get; set; }
        public string ChallanFor { get; set; }
    }

    public class notificationFirstYear
    {
        public string Type { get; set; }
        public string message { get; set; }
        public string sendOn { get; set; }
        public string MessageType { get; set; }
    }
    public class CounsList
    {
        public string Name { get; set; }
        public string CourseType { get; set; }
        public string Tag { get; set; }
        public string CityOffice { get; set; }
        public string contactno { get; set; }
    }
    public class DrawerMenuParam
    {
        public string Val { get; set; }
    }
    public class getquizbasic
    {
        [Required]
        public string batchId { get; set; }

    }
    public class getquizquestion
    {
        [Required]
        public string QuizNo { get; set; }
        [Required]
        public string QuestionNo { get; set; }
        [Required]
        public string IsLoginAttempt { get; set; }


    }

    public class SavenNext
    {
        public QuizQuestion question { get; set; }
    }
}