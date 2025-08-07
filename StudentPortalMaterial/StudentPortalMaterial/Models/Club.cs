using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class onlineChatCommunication
    {
        public string Name { get; set; }
        public string Sem { get; set; }
        public string Sec { get; set; }
        public string Message { get; set; }

        public string SendByCode { get; set; }
        public string SendByName { get; set; }
        public string SendByRole { get; set; }
        public string SendOn { get; set; }
        public string MsgFlag { get; set; }
        public string photo { get; set; }

    }
    public class SubTopicCard
    {

        public string SuCode { get; set; }

        public string Module { get; set; }
        public string TopicName { get; set; }
        public string SubTopicName { get; set; }

        public int Rating { get; set; }
        public string LDPId { get; set; }
        public double report { get; set; }


    }
    public class Summary
    {
        public string TotalVideo { get; set; } = "0";
        public string TotalPdf { get; set; } = "0";
        public string TotalPpt { get; set; } = "0";
        public string video { get; set; } = "0";
        public string watchedTime { get; set; } = "0";
        public string pdfAttempted { get; set; } = "0";
        public string pdf { get; set; } = "0";
        public string pptx { get; set; } = "0";
        public double ovpercentage { get; set; } = 0;
    }
    public class msgData
    {
        public string batchCode { get; set; }
        public string message { get; set; }

    }
    public class TeamTree
    {
        public string text { get; set; }
        public string nodeType { get; set; }
        public string typeId { get; set; }
        public List<string> tags { get; set; }
        public List<TeamTree> nodes { get; set; }
        public string employeecode { get; set; }
    }
    public class getVal
    {
        public string valueforTopicSub { get; set; }
        public string textForTopicSub { get; set; }
        public string isContent { get; set; }
        public List<getVal> nodes { get; set; }
    }
    class MyObject
    {
        public string Text { get; set; }
        public List<MyObject> Nodes { get; set; }
    }
    public class ModuleContent
    {
        public string id { get; set; }
        public string ReferenceNo { get; set; }
        public string AttachmentType { get; set; }
        public string FileName { get; set; }
        public string Status { get; set; }
        public string AddedBy { get; set; }
        public string AddedOn { get; set; }
        public string url { get; set; }
        public string ldpid { get; set; }
        public string wikiContent { get; set;}

    }
    public class module
    {
        public string Module { get; set; }
        public string Parent_Id { get; set; }
        public string Child_Id { get; set; }
    }

    public class assignmenDetailsForSubmit
    {
        public string Message { get; set; }
        public string assignmentID { get; set; }
        public string Status { get; set; }
        public string ResponseType { get; set; }
        public string BatchID { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public string UploadedOn { get; set; }
        public string UploadedByID { get; set; }
        public string UploadedByName { get; set; }
        public string StartOn { get; set; }
        public string ExpiredOn { get; set; }
        public string Caption { get; set; }
        public string Module { get; set; }
        public string MaxMarks { get; set; } = "0";
        public string MinMarks { get; set; }
        public string Student_ID { get; set; }
        public string SubmitType { get; set; }
        public string NewStatus { get; set; }
        public string Category { get; set; }
        public string FileType { get; set; }
        public string PlagiarismDetected { get; set; }

    }


    public class reportAssignment
    {

        public string Title { get; set; }
        public string StartDtae { get; set; }
        public string EndDate { get; set; }
        public string MinMarks { get; set; } = "0";
        public string MaxMarks { get; set; } = "0";
        public string EncFileName { get; set; }
        public string Topic { get; set; }
        public string SubmittedOn { get; set; }
        public string PostedOn { get; set; }
        public string PostedBy { get; set; }
        public string Status { get; set; }
        public string Discription { get; set; }
        public string ReferenceNo { get; set; }
        public string ResponseType { get; set; }
        public string isTextRequired { get; set; }
        public string isAttachmentRequired { get; set; }
        public string Module { get; set; }
        public string Category { get; set; }
        public string BatchID { get; set; }
        public string SubjectName { get; set; }
        public string NewStatus { get; set; }
        public string Ass_SubmittedOn { get; set; }
        public string ReplyMessage { get; set; }
        public string isEvaluated { get; set; }
        public string obtMarks { get; set; }
        public string EID { get; set; }
        public string FileType { get; set; }
        public string Feedback { get; set; }
        public string AllowPlagiarism { get; set; }

    }
    public class Club
    {
        public string ClubName { get; set; }
        public string CourseName { get; set; }
        public string Id { get; set; }
        public string ClubCode { get; set; }
        public string Session { get; set; }
        public string Open { get; set; }
        public string Close { get; set; }
        public string Mentor { get; set; }
        public bool Selected { get; set; }
        public string CulbType { get; set; }
        public string ClubCategory { get; set; }
        public string ClubTiming { get; set; }
        public string Register { get; set; }
        public string SubOn { get; set; }
    }
    public class GrievanceS {
        public string from { get; set; }
        public string place { get; set; }
        public string roomno { get; set; }
        public string req { get; set; }
        public string type { get; set; }
        public string remark { get; set; }
        public string ext { get; set; }
        public string locationType { get; set; }
        public string location { get; set; }
        public string hostel { get; set; }
    }
    public class GrievanceDetails
    {
        public string from { get; set; }
        public string place { get; set; }
        public string roomno { get; set; }
        public string req { get; set; }
        public string type { get; set; }
        public string subtype { get; set; }
        public string remark { get; set; }
        public string cmpdate { get; set; }
        public string empremark { get; set; }
        public string empname { get; set; }
        public string status { get; set; }
        public string studentfeedback { get; set; }
        public string completeDt { get; set; }
        public string id { get; set; }
        public string attachment { get; set; }
        public string related { get; set; }
    }

    
    public class BranchDetails
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public bool Selected { get; set; }
        public bool DD { get; set; }
        public List<int> Priority { get; set; }
        public int SetPriority  { get; set; }
    }
    public class HostelItem {
        public string Item { get; set; }
        public bool Sel { get; set; }
    }

    public class SummerTran {
        public string Refernid { get; set; }
        public string P3 { get; set; }
        public string SupervisorArea { get; set; }
        public string PArea { get; set; }
        public string Id { get; set; }
        public string supervisor { get; set; }
        public string arrangedBy { get; set; }
        public string orgName { get; set; }
        public string orgEmail { get; set; }
        public string orgContact { get; set; }
        public string orgState { get; set; }
        public string orgDist { get; set; }
        public string orgAddress { get; set; }
        public string relName { get; set; }
        public string relDesg { get; set; }
        public string relContact { get; set; }
        public string relEmail { get; set; }
        public string dto { get; set; }
        public string dfrom { get; set; }
        public string projectTitle { get; set; }
        public string GroupName { get; set; }
    }

    public class MyCheckBox {
        public string Text { get; set; }
        public bool Value { get; set; } 
    }
}