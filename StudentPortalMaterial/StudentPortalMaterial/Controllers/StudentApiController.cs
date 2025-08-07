using GlauLibrary;
using Microsoft.AspNet.Identity;
using MySqlX.XDevAPI.Common;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using StudentPortalMaterial.WebApi;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web;
using System.Web.Http;
using System.Web.UI;

namespace StudentPortalMaterial.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentApiController : ApiController
    {
        //This resource is For all types of role
        //[Authorize(Roles = "SuperAdmin, Admin, User")]

        [HttpGet]
        [Route("api/Student/GetDashBoardNotification")]
        public HttpResponseMessage GetDashBoardNotification()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<Notification> notifications = null;
            if (identity != null)
            {
                try
                {
                    notifications = StudentRepository.GetDashBoardNotification(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, notifications);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetDashBoardNotification", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/GetNotification")]

        public HttpResponseMessage GetNotification()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<Notification> list = null;
            if (identity != null)
            {
                try
                {
                    list = EmployeeRepository.GetNotifications(identity.FindFirst("UserId").Value, identity.FindFirst("UserType").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, list);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetNotification", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Student/GetPushNotification")]

        public HttpResponseMessage GetPushNotification()
        {
            var identity = (ClaimsIdentity)User.Identity;
            string notifications = null;
            if (identity != null)
            {
                try
                {
                    notifications = StudentRepository.GetNotifications(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, notifications);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetPushNotification", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Student/SetupHome")]

        public HttpResponseMessage GetSetupHome()
        {
            var identity = (ClaimsIdentity)User.Identity;
            StudentHomeApp studentHomeApp = null;
            if (identity != null)
            {
                try
                {
                    studentHomeApp = StudentRepository.HomeSetup(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, studentHomeApp);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetSetupHome", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/TimeTable")]
        public HttpResponseMessage GetTimeTable([FromBody] TodayTimeTableParam todayTimeTableParam)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<WebApi.TimeTable> timeTable = null;
                if (identity != null)
                {
                    try
                    {
                        timeTable = StudentRepository.GetTimeTable(identity.FindFirst("UserId").Value, todayTimeTableParam.LecDate);
                        return Request.CreateResponse(HttpStatusCode.OK, timeTable);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("StudentApi", "GetTimeTable", identity.FindFirst("UserId").Value, ex.ToString());
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                    }
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpGet]
        [Route("api/Student/RunnigSubjects")]
        public HttpResponseMessage GetRunnigSubjects()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<StudentCurrentSubject> runningSubjects = null;
            if (identity != null)
            {
                try
                {
                    runningSubjects = StudentRepository.GetStudentCurrentSubject(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, runningSubjects);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetRunnigSubjects", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/AcademicHierarchy")]
        public HttpResponseMessage GetAcademicHierarchy()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<Hierarchy> hierarchy = null;
            if (identity != null)
            {
                try
                {
                    hierarchy = StudentRepository.GetAcademicHierarchy(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, hierarchy);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetAcademicHierarchy", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/HostelHierarchy")]
        public HttpResponseMessage GetHostelHierarchy([FromBody] HierarchyParam param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<Hierarchy> hierarchy = null;
            if (identity != null)
            {
                try
                {
                    hierarchy = EmployeeRepository.GetHostelHierarchy(param.HostelName);
                    return Request.CreateResponse(HttpStatusCode.OK, hierarchy);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetHostelHierarchy", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/ResultHead")]
        public HttpResponseMessage GetResultHead()
        {
            var identity = (ClaimsIdentity)User.Identity;
            ResultHead resultHead = null;
            if (identity != null)
            {
                try
                {
                    resultHead = StudentRepository.GetResultSemester(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, resultHead);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetResultHead", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/ResultSemWise")]
        public HttpResponseMessage GetResultSemWise([FromBody] ResultParam param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            object result = null;
            if (identity != null)
            {
                try
                {
                    result = StudentRepository.GetResultSemWise(param.Value, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetResultSemWise", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/FeeStructure")]
        public HttpResponseMessage GetFeeStructure()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<FeeStructure> feeStructures = null;
            if (identity != null)
            {
                try
                {
                    feeStructures = StudentRepository.GetFeeStructures(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, feeStructures);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetFeeStructure", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/TransactionHistory")]
        public HttpResponseMessage GetTransactionHistory([FromBody] ResultParam param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<PaymentHistory> paymentHistories = null;
            if (identity != null)
            {
                try
                {
                    paymentHistories = StudentRepository.GetPaymentHistory(identity.FindFirst("UserId").Value, param.Value);
                    return Request.CreateResponse(HttpStatusCode.OK, paymentHistories);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetTransactionHistory", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/LibraryTransaction")]
        public HttpResponseMessage GetLibraryTransaction()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<LibraryTransaction> libraryTransactions = null;
            if (identity != null)
            {
                try
                {
                    libraryTransactions = StudentRepository.GetLibraryTransactions(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, libraryTransactions);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetLibraryTransaction", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/SubjectWiseAttendance")]
        public HttpResponseMessage GetSubjectWiseAttendance([FromBody] ResultParam param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<HomeAttendance> attendances = null;
            if (identity != null)
            {
                try
                {
                    attendances = StudentRepository.GetSubjectWiseAttendance(param.Value, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, attendances);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetSubjectWiseAttendance", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/TermMarksSubjectWise")]
        public HttpResponseMessage GetTermMarksSubjectWise([FromBody] ResultParam param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<TermMarks> termMarks = null;
            if (identity != null)
            {
                try
                {
                    termMarks = StudentRepository.GetTermMarks(param.Value, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, termMarks);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetTermMarksSubjectWise", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/PlacementHistory")]
        public HttpResponseMessage GetPlacementHistory()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<PlacementRecord> placementRecords = null;
            if (identity != null)
            {
                try
                {
                    placementRecords = StudentRepository.GetPlacementRecords(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, placementRecords);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetPlacementHistory", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/GetSyllabus")]
        public HttpResponseMessage GetSyllabus()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<SyllabusM> syllabusMs = null;
            if (identity != null)
            {
                try
                {
                    syllabusMs = StudentRepository.GetSyllabus(StudentRepository.GetStudentIdByRollNo(identity.FindFirst("UserId").Value));
                    return Request.CreateResponse(HttpStatusCode.OK, syllabusMs);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetSyllabus", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/CourseContent")]
        public HttpResponseMessage GetCourseContent([FromBody] ResultParam param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<ModuleApi> contentAPIs = null;
            if (identity != null)
            {
                try
                {
                    contentAPIs = StudentRepository.GetCourseContent(param.Value, StudentRepository.GetStudentIdByRollNo(identity.FindFirst("UserId").Value));
                    return Request.CreateResponse(HttpStatusCode.OK, contentAPIs);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetCourseContent", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/HostelAttendance")]
        public HttpResponseMessage GetHostelAttendance()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<HostelAttendance> hostelAttendnace = null;
            if (identity != null)
            {
                try
                {
                    hostelAttendnace = StudentRepository.GetHostelAttendance(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, hostelAttendnace);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetHostelAttendance", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/MessMenu")]
        public HttpResponseMessage GetMessMenu()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<MessMenu> messMenu = null;
            if (identity != null)
            {
                try
                {
                    messMenu = StudentRepository.GetMessMenu(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, messMenu);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetMessMenu", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/MessAccount")]
        public HttpResponseMessage GetMessAccount()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<MessAcountBasic> messAccount = null;
            if (identity != null)
            {
                try
                {
                    messAccount = StudentRepository.GetMessAccount(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, messAccount);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetMessAccount", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/MessAccountDetails")]
        public HttpResponseMessage GetMessAccountDetails([FromBody] ResultParam param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<MessFeeDetails> contentAPIs = null;
            if (identity != null)
            {
                try
                {
                    contentAPIs = StudentRepository.GetMessAcountDetails(identity.FindFirst("UserId").Value, param.Value);
                    return Request.CreateResponse(HttpStatusCode.OK, contentAPIs);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetMessAccountDetails", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/ApplyHostelLeave")]
        public HttpResponseMessage ApplyHostelLeave([FromBody] HostelLeave param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            ApiResponse response = null;
            if (identity != null)
            {
                try
                {
                    response = StudentRepository.HostelLeave(param, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "ApplyHostelLeave", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/HostelLeaveDetails")]
        public HttpResponseMessage HostelLeaveDetails()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<HostelLeave> hostelLeaves = null;
            if (identity != null)
            {
                try
                {
                    hostelLeaves = StudentRepository.HostelLeaveDetails(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, hostelLeaves);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "HostelLeaveDetails", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/DeleteHostelLeave")]
        public HttpResponseMessage DeleteHostelLeave([FromBody] ResultParam param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            ApiResponse response = null;
            if (identity != null)
            {
                try
                {
                    response = StudentRepository.DeleteHostelLeave(param.Value, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "DeleteHostelLeave", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/EventCalendar")]
        public HttpResponseMessage GetEventCalendar([FromBody] EventCalenderParam param)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<WebApi.EventCalender> calenders = null;
                if (identity != null)
                {
                    try
                    {
                        calenders = EmployeeRepository.GetEventCalenders(param.DateTill);
                        return Request.CreateResponse(HttpStatusCode.OK, calenders);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("StudentApi", "GetEventCalendar", identity.FindFirst("UserId").Value, ex.ToString());
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                    }
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpGet]
        [Route("api/Student/HelpAndSupport")]
        public HttpResponseMessage HelpAndSupport()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    List<HelpAndSupportHeading> HelpAndSupportHeading = EmployeeRepository.GetHelpAndSupport();
                    return Request.CreateResponse(HttpStatusCode.OK, HelpAndSupportHeading);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "HelpAndSupport", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Student/SendOtp")]
        public HttpResponseMessage SendLoginOtp()
        {
            var identity = (ClaimsIdentity)User.Identity;
            string altMsg = string.Empty;
            if (identity != null)
            {
                try
                {
                    altMsg = EmployeeRepository.SendLoginOTP("Student", identity.FindFirst("UserId").Value, identity.FindFirst("UserType").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, altMsg);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "SendLoginOtp", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Student/CheckLoginOtp")]
        public HttpResponseMessage CheckLoginOtp([System.Web.Http.FromBody] LoginOtp appro)
        {
            var identity = (ClaimsIdentity)User.Identity;
            string altMsg = string.Empty;
            if (identity != null)
            {
                try
                {
                    string UserType = identity.FindFirst("UserType").Value;
                    altMsg = EmployeeRepository.ValidateLoginOtp(identity.FindFirst("UserId").Value, appro.otp, appro.macId, UserType);
                    return Request.CreateResponse(HttpStatusCode.OK, altMsg);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "CheckLoginOtp", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [System.Web.Http.Route("api/Student/GetStudentAssignment")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage get_Assignment_Detail(get_Assignment_detail A)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<get_Assignment_detail> list = new List<get_Assignment_detail>();
            if (identity != null)
            {
                try
                {
                    list = StudentRepository.GetStudentAssignment(A.SubjectType, A.batch_id, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, list);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "get_Assignment_Detail", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [System.Web.Http.Route("api/Student/UploadStudentAssignment")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage UploadFiles()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.UploadStudentAssignment(System.Web.HttpContext.Current.Request.Files[0], System.Web.HttpContext.Current.Request["EID"], System.Web.HttpContext.Current.Request["subject_Type"], identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetToBeWatchHead", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        [System.Web.Http.Route("api/Student/ImpAlert")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage impAlert()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
            try
            {
                string roll = identity.FindFirst("UserId").Value;
                var result = StudentRepository.getImpAlert(roll);
                 return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                 new ErrorLogApi("StudentApi", "impAlert", identity.FindFirst("UserId").Value, ex.ToString());
                  return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
            }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }

        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Student/clubRegistration")]
        public IHttpActionResult clubRegistration(getClub GC)
        {

            var identity = (ClaimsIdentity)User.Identity;

            if (identity != null)
            {
                try
                {
                    List<getClubDetail> list = new List<getClubDetail>();
                    List<myclub> list1 = new List<myclub>();
                    string rno = identity.FindFirst("UserId").Value;
                    if (GC.type.ToUpper() == "CLUB")
                    {
                        list = (List<getClubDetail>)StudentRepository.getClubDetail();
                        return Ok(list);
                    }
                    if (GC.type.ToUpper() == "ALREADY")
                    {
                        list1 = (List<myclub>)StudentRepository.GetMyClub(rno);
                        return Ok(list1);
                    }
                    if (GC.type.ToUpper() == "REGISTRATION")
                    {
                        var list2 = StudentRepository.clubRegistration(rno, GC.clubname);
                        return Ok(list2);
                    }
                    if (GC.type.ToUpper() == "CANCEL")
                    {
                        var list2 = StudentRepository.CancelClubRegistration(rno, GC.clubname);
                        return Ok(list2);
                    }
                    else
                    {
                        return Ok("Invalid Operation");
                    }

                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "clubRegistration", identity.FindFirst("UserId").Value, ex.ToString());
                    return NotFound();
                }
            }
            else
            {
                return Ok("Invalid Operation");
            }

        }

        #region for firstyear

        [System.Web.Http.Route("api/Student/GetPersonalEducationForFirstYear")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage getpersonalforFirstYear()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.GetPersonalEducation(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetPersonalEducationForFirstYear", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
       
        [Route("api/Student/GetStepForSecondPage")]
        [HttpGet]
        public HttpResponseMessage GetStepForSecondPage()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.WhichStepToGoAtThePageLoad(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetStepForSecondPage", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [Route("api/Student/LoadEducationDetails")]
        [HttpGet]
        public HttpResponseMessage LoadEducationDetails()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.Load_Education_Detail(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "LoadEducationDetails", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
       
        [Route("api/Student/getCouponCode")]
        [HttpGet]
        public HttpResponseMessage getCouponCode()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.GenerateCoupon(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "getCouponCode", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [Route("api/Student/GetNotificationForFirstYear")]
        [HttpGet]
        public HttpResponseMessage GetNotificationForFirstYear1()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.GetNotificationForFirstYear(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetNotificationForFirstYear", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        [Route("api/Student/GetFeeDetailsforfirstyear")]
        [HttpGet]
        public HttpResponseMessage GetFeeDetails()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.GetFeeDetail(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetFeeDetail", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        [Route("api/Student/LoadDrawerMenuItem")]
        [HttpGet]
        public HttpResponseMessage LoadDrawerMenuItem(DrawerMenuParam val)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.LoadDrawerMenuItem(val.Val);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "LoadDrawerMenuItem", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }



        #endregion

        [System.Web.Http.Route("api/Student/SubmitRating")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage SubmitRatingLectureWise(SubmitRatingClass src)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.LectureWiseAttendanceRating(identity.FindFirst("UserId").Value, src.RatingCount, src.lectID, src.Comment, src.Type);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "SubmitRating", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        #region for quiz

        [System.Web.Http.Route("api/Student/GetQuizDetails")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage GetQuizDetails([FromBody] getquizbasic gb)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.getquizdetails1(identity.FindFirst("UserId").Value, gb.batchId);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetQuizDetails", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Student/GetQuizQuestionDetails")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage GetQuiz([FromBody] getquizquestion gb)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.GetQuestion(identity.FindFirst("UserId").Value, gb.QuizNo, gb.QuestionNo, gb.IsLoginAttempt);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetQuizQuestionDetails", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Student/SaveAndNext")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage SaveAndNext([FromBody] SavenNext Ques)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.Savenext(identity.FindFirst("UserId").Value, Ques.question);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "SaveAndNext", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        #endregion

        [System.Web.Http.Route("api/Student/GetAppnotice")]
        [System.Web.Http.HttpGet]

        public HttpResponseMessage GetAppnotice1()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.GetAppnotice();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetAppnotice", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Student/SubjectiveQuiz")]
        [System.Web.Http.HttpGet]

        public HttpResponseMessage SubjectiveQuiz()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.getSubjectQuiz(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "SubjectiveQuiz", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        [System.Web.Http.Route("api/Student/SubjectiveQuizResult")]
        [System.Web.Http.HttpGet]

        public HttpResponseMessage SubjectiveQuizResult([FromBody] QuizIds qd)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.QuizExamResult(identity.FindFirst("UserId").Value, qd.Id);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "SubjectiveQuizResult", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }


        #region Student Document Manager
        [Route("api/Student/GetAllDocument")]
        [HttpGet]
        public HttpResponseMessage GetAllDocument()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.GetAllDocument(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("StudentApi", "GetAllDocument", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Student/UploadStudentDocument")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage UploadStuDocument()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.SaveStudentDoc(identity.FindFirst("UserId").Value, System.Web.HttpContext.Current.Request.Files[0], System.Web.HttpContext.Current.Request["Type"]);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "UploadStudentDocument", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Student/RejectedDocument")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage GetRejectedDocument()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = StudentRepository.GetRejectedDocument(identity.FindFirst("UserId").Value);
                    var reuploaddoc = StudentRepository.GetReuploadDoc(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, new { result, reuploaddoc });
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "UploadStudentDocument", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        [System.Web.Http.Route("api/Student/DeleteDocument")]
        [System.Web.Http.HttpDelete]
        public HttpResponseMessage DeleteDoc([FromUri] string DocType, string Id)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(DocType) || string.IsNullOrWhiteSpace(Id))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "DocType Or Id can not be blank");
                    }
                    var result = StudentRepository.deleteDocument(identity.FindFirst("UserId").Value, DocType, Id);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "UploadStudentDocument", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        #endregion

        [AllowAnonymous]
        [System.Web.Http.Route("api/Student/GetUrl")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage CheckStudent([FromBody] ExterLogin exterLogin)
        {
            string enc = Export.EncryptWithKey("ExternalLogin", "GLASTUDENTLOGIN");
            //Key : CW7delyh8E/SKpL8o9ZaIlv1opl1R4GjQUh1bAZRFyg=
            if (string.IsNullOrEmpty(exterLogin.Key) || string.IsNullOrEmpty(exterLogin.RefStuId) || string.IsNullOrEmpty(exterLogin.RefEmailId))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Key, RefStuId and RefEmailId cannot be null or empty");
            }
            else if( Export.DecryptWithKey(exterLogin.Key, "GLASTUDENTLOGIN") == "ExternalLogin")
            {

                string url= $"https://glauniversity.in:8085/Login/Index?RefStuId={Export.EncryptWithKey(exterLogin.RefStuId, "GLASTUDENTLOGIN")}&RefEmailId={Export.EncryptWithKey(exterLogin.RefEmailId, "GLASTUDENTLOGIN")}";
                return Request.CreateResponse(HttpStatusCode.OK, url);
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Key is invalid,Please pass correct key");
            }

        }
    }
}
