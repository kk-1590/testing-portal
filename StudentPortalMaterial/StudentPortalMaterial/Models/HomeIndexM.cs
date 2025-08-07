using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class HomeIndexM
    {
        public string ImgUrl { get; set; }
        public string SuCode { get; set; }
        public string SuName { get; set; }
        public int Credit { get; set; }
        public string SuType { get; set; }
        public string LecType { get; set; }
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public string Held { get; set; }
        public string Attend{ get; set; }
        public string AttPer{ get; set; }
        public string Total { get; set; }
        public string Leave { get; set; }
        public string BatchId { get; set; }
        public string BatchCode { get; set; }
        public string OverAllP { get; set; }
        public int tabId { get; set; }
        public List<SubjectiveQuiz> SubjectiveQuizes { get; set; } = new List<SubjectiveQuiz>();
        public string encDiscussLink { get; set; }
    }

    public class SubjectiveQuiz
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
        public List<QuizOptionsList> AttemptStatus { get; set; } = new List<QuizOptionsList>();

        public SubjectiveQuiz()
        {
            
        }

        public SubjectiveQuiz(DataRow dr)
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

            if (this.Status == "Active")
            {
                this.CanAttempt = true;
            }
            this.AttemptStatus = Export.GetQuizQuestionsAttemptedStatus(this.QuizNo);
        }
    }

    public class QuizQuestion
    {
        public string Result_Log_ID { get; set; } = "";
        public string QuestionNo { get; set; } = "";
        public string SelectedAnswer { get; set; } = "";
        public string Question { get; set; } = "";
        public string TotalOption { get; set; } = "";
        public string QuizNo { get; set; } = "";
        public string TotalQuestions { get; set; } = "";
        public List<QuizOptionsList> Options { get; set; } = new List<QuizOptionsList>();

        public QuizQuestion()
        {

        }
        public QuizQuestion(DataRow dr,string quizNo, string totalQuestions)
        {
            this.Result_Log_ID = dr["Result_Log_ID"]?.ToString();
            this.QuestionNo = dr["QuestionNo"]?.ToString();
            this.SelectedAnswer = dr["SelectedAnswer"]?.ToString();
            this.Question = dr["Question"]?.ToString();
            this.TotalOption = dr["TotalOption"]?.ToString();
            this.QuizNo = quizNo;
            this.TotalQuestions = totalQuestions;

            if (this.TotalOption != "")
            {
                for (int i = 1; i <= Convert.ToInt32(this.TotalOption); i++)
                {
                    this.Options.Add(new QuizOptionsList()
                    {
                        Text = Convert.ToChar(i + 64).ToString(),
                        Value = i.ToString(),
                    });
                }
            }
        }
    }

    public class QuizOptionsList
    {
        public string Text { get; set; }
        public string Value { get; set; }
    }

    public class QuizQuestionAttempt
    {
        public string QuestionNo { get; set; } = "";
        public string Question { get; set; } = "";
        public string TotalOption { get; set; } = "";
        public string CorrectOption { get; set; } = "";
        public string SelectedOption { get; set; } = "";
        public string Score { get; set; } = "";
        public string Status { get; set; } = "";

        public QuizQuestionAttempt(string questionNo, string question, string totalOption, string correctOption, string selectedOption, string score,string status)
        {
            QuestionNo = questionNo;
            Question = question;
            TotalOption = totalOption;
            CorrectOption = correctOption;
            SelectedOption = selectedOption;
            Score = score;
            Status=status;
        }
        public QuizQuestionAttempt()
        {
            
        }
    }

    public class StudentTestMaster
    {
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }
        public string QuizNo { get; set; }
        public string BatchId { get; set; }
        public string TestName { get; set; }
        public string ExamDateFrom { get; set; }
        public string TimeFrom { get; set; }
        public string ExamDateTo { get; set; }
        public string TimeTo { get; set; }
        public string Status { get; set; }
        public string Topics { get; set; }
        public string TotalQuestions { get; set; }
        public string LastQuesId { get; set; }
        public string QuizStatus { get; set; }
        public string ExamType { get; set; }
        public string DurationType { get; set; }
        public string TotalMarks { get; set; }
        public string Score { get; set; }
        public string LoginOn { get; set; }
        public string StudentId { get; set; }
        public List<QuizOptionsList> AttemptStatus { get; set; }
    }
}