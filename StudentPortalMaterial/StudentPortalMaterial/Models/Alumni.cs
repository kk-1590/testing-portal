using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class Courses
    {
        public string CourseCode { get; set; }
        public string Tag { get; set; }
    }
    public class RelativeStudyDetails
    {
        public string Id { get; set; }
        public string CourseCode { get; set; }
        public string Tag { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string ContactNo { get; set; }
        public string Category { get; set; }
        public string DisabilityType { get; set; }
        public string DisabilityPercentage { get; set; }
        public string AlumniName { get; set; }
        public string AlumniUniversityRollNo { get; set; }
        public string AlumniCourse { get; set; }
    }
    public class SubjectMapped
    {
        public string SuCode { get; set; }
        public string SuName { get; set; }
        public string SuType { get; set; }
        public string Session { get; set; }
        public string Grade { get; set; }
        public string Semester { get; set; }
        public string encDiscussLink { get; set; }
    }
    public class BusPreBooked
    {
        public int Fee { get; set; } = 100000;
        public int Paid { get; set; } = 0;
        public int Due { get; set; } = 0;
    }
    public class GetContentList
    {
        public string id { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public string Tag { get; set; }
        public string TagId { get; set; }
        public string AttachmentType { get; set; }
        public string FileName { get; set; }
        public string AddedBy { get; set; }
        public string AppStatus { get; set; }
        public string Reason { get; set; }
    }
    public class notes
    {
        public string id { get; set; }
        public string SubjectCode { get; set; }
        public string Tag { get; set; }
        public string TagId { get; set; }
        public string Subject_Name { get; set; }
        public string Added_By { get; set; }
        public string AddedOn { get; set; }
        public string FileName { get; set; }
        public string AttachmentType { get; set; }
        public string Rperson { get; set; }
        public int feebackCount { get; set; }
        public string feedback { get; set; }
        public string NotHelpful { get; set; }
        public string Helpfulfound { get; set; }
        public string Helpful { get; set; }
    }
    public class PrathamDetailedMaster
    {
        public string ReferenceNo { get; set; }
        public string Head { get; set; }
        public string Text { get; set; }

        public PrathamDetailedMaster()
        {

        }

        public PrathamDetailedMaster(string ReferenceNo, string Head, string Text)
        {
            this.ReferenceNo = ReferenceNo;
            this.Head = Head;
            this.Text = Text;
        }
    }

    public class PrathamSummaryMaster
    {
        public string ReferenceNo { get; set; }
        public string UniversityName { get; set; }

        public PrathamSummaryMaster()
        {

        }

        public PrathamSummaryMaster(string ReferenceNo, string universityName)
        {
            this.ReferenceNo = ReferenceNo;
            UniversityName = universityName;
        }
    }
    public class SourceD
    {
        public string sess { get; set; }
        public string Source { get; set; }
        public string SubSource { get; set; }
        public string Amount { get; set; }
        public string Filename { get; set; }

    }
    public class LecTaken
    {
        public string Session { get; set; }
        public string Tag { get; set; }
        public string Semester { get; set; }
        public string SemType { get; set; }
        public string Section { get; set; }
        public string Subject { get; set; }
        public string Type { get; set; }
        public int Taken { get; set; }
    }
    public class PhdProgress
    {
        public string Id { get; set; }
        public string Progress { get; set; }
        public string ExpPer { get; set; }
        public string MonthDays { get; set; }
        public string WorkingDays { get; set; }
        public string TotalStipend { get; set; }
        public string PayableStipend { get; set; }
        public string AnyDeduction { get; set; }
        public string NetStipend { get; set; }
        public string AnyError { get; set; }
        public List<Work> Work { get; set; }
        public List<LecTaken> LecTaken { get; set; }
    }
    public class Work
    {
        public string type { get; set; }
        public string status { get; set; }
        public string desc { get; set; }
        public string title { get; set; }
    }
    public class StudentData
    {

        public long PaymentId { get; set; }


        public string FileNo { get; set; }
        public string RegNo { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string MyFatherName { get; set; }
        public string MobS { get; set; }

        public string Course { get; set; }
        public string Sem { get; set; }
        public string CourseCode { get; set; }

        public string Status { get; set; }
        public string BookMessage { get; set; }
        public string BookedOn { get; set; }
        public string ExamDate { get; set; }
        public string ExamTime { get; set; }
        public string FeedbackTill { get; set; }


        public string CenterId { get; set; }
        public string Category { get; set; }
        public string Location { get; set; }
        public string Center { get; set; }
        public string Address { get; set; }
        public string Timings { get; set; }
        public string Contact { get; set; }


        public string Question { get; set; }
        public string Duration { get; set; }
        public string Negative { get; set; }

        public string Ses { get; set; }


        public string ExamDetails { get; set; }
        public string ExamDistrict { get; set; }
        public string ExamDistrictDetails { get; set; }

        public string StartDate { get; set; }
        public string EndDate { get; set; }


        public string RStatus { get; set; }
        public string RMsg { get; set; }


        public int StartYear { get; set; }
        public int StartMonth { get; set; }

        public int PrvMonths { get; set; }
        public int NextMonths { get; set; }


        public string MaxMarks { get; set; }

        public List<SlotSummary> Slots { get; set; }
    }
   
    public class SlotSummary
    {
        public string date { get; set; }
        public bool badge { get; set; }
        public string title { get; set; }
        public string footer { get; set; }
        public string body { get; set; }
        public string classname { get; set; }
        public string RStatus { get; set; }
    }

    public class SlotRecord
    {
        public string date { get; set; }
        public string slot { get; set; }
        public bool booked { get; set; }
        public string TId { get; set; }
        public string StatusRemark { get; set; }
    }
    public class BlockCode
    {
        public string Heading { get; set; }
        public string Desc { get; set; }
        public string Id { get; set; }
        public string FileName { get; set; }
        public bool Sel { get; set; }
    }
    public class SubmiTEducate
    {
        public string tenthStream { get; set; }
        public string tenthBoard { get; set; }
        public string tenthSchool { get; set; }
        public string tenthSchName { get; set; }
        public string tenthRno { get; set; }
        public string tenthYear { get; set; }
        public string tenthSubjects { get; set; }
        public string tenthMax { get; set; }
        public string tenthObt { get; set; }
        public string tenthAgre { get; set; }
        public string tenthSchoolCountry { get; set; }
        public string tenthSchoolState { get; set; }
        public string twelveStream { get; set; }
        public string twelveBoard { get; set; }
        public string twelveSchool { get; set; }
        public string twelveSchName { get; set; }
        public string twelveRno { get; set; }
        public string twelveYear { get; set; }
        public string twelveSubjects { get; set; }
        public string twelveMax { get; set; }
        public string twelveObt { get; set; }
        public string twelveAgre { get; set; }
        public string twelveCountry { get; set; }
        public string twelveState { get; set; }
        public string UGStream { get; set; }
        public string UGBoard { get; set; }
        public string UGSchool { get; set; }
        public string UGSchName { get; set; }

        public string UGRno { get; set; }
        public string UGYear { get; set; }
        public string UGSubjects { get; set; }
        public string UGMax { get; set; }
        public string UGObt { get; set; }
        public string UGAgre { get; set; }
        public string UGCountry { get; set; }
        public string UGState { get; set; }

        public string PGStream { get; set; }
        public string PGBoard { get; set; }
        public string PGSchool { get; set; }
        public string PGSchName { get; set; }
        public string PGRno { get; set; }
        public string PGYear { get; set; }
        public string PGSubjects { get; set; }
        public string PGMax { get; set; }
        public string PGObt { get; set; }
        public string PGAgre { get; set; }
        public string PGCountry { get; set; }
        public string PGState { get; set; }
        public string Physics { get; set; }
        public string Chemistry { get; set; }
        public string Math { get; set; }
        public string English { get; set; }
        public string Other { get; set; }
        public string PCM { get; set; }
        public string OverAll { get; set; }
        public List<ExamD> Examdetails { get; set; }
        public List<SemDetails> SemD { get; set; }
        public string Category { get; set; }
    }
    public class ExamD
    {
        public string ExamType { get; set; }
        public string ExamName { get; set; }
        public string MyOrder { get; set; }
        public string ExamYear { get; set; }
        public string ExamRank { get; set; }
        public string ExamDetail { get; set; }
        public string UpDoc { get; set; }
        public string Url { get; set; }
    }
    public class SemDetails {
        public string Category { get; set; }
        public string Sem { get; set; }
        public string Max { get; set; }
        public string Obt { get; set; }
    }
    public class RejectDoc {
        public string Name { get; set; }
        public string Uon { get; set; }
        public string Ron { get; set; }
        public string Comment { get; set; }
    }
    public class Alumni
    {
        public string YOP { get; set; }
        public string Course { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
    public class Param
    {
        public string RAreaOP { get; set; }
        public string P1 { get; set; }
        public string P2 { get; set; }
        public string P3 { get; set; }
        public string P4 { get; set; }
        public string P5 { get; set; }
        public string P6 { get; set; }
        public string P7 { get; set; }
        public string P8 { get; set; }
    }
    public class EventDetails
    {
        public string MasterId { get; set; }
        public string club { get; set; }
        public string eventName { get; set; }
        public string feeReq { get; set; }
        public string rstart { get; set; }
        public string rend { get; set; }
        public string estart { get; set; }
        public string eend { get; set; }
        public string entryFee { get; set; }
        public string desc { get; set; }
        public string pCat { get; set; }
        public string tMember { get; set; }
        public string pType { get; set; }
        public string eventType { get; set; }
        public string Venue { get; set; }
        public string rules { get; set; }
        public List<EventMember> Member { get; set; }
        public List<EventCourse> Course { get; set; }

    }

    public class EventMember
    {
        public string Code { get; set; }
        public string RNo { get; set; }
        public string Name { get; set; }
        public string Sem { get; set; }
        public string Course { get; set; }
        public string Role { get; set; }
        public string RoleDesc { get; set; }
        public string MyProperty { get; set; }
    }
    public class EventCourse {
        public string Code { get; set; }
        public string Course { get; set; }
        public string Sem { get; set; }
        public string Main { get; set; }
        public bool Sel { get; set; }
    }
}
