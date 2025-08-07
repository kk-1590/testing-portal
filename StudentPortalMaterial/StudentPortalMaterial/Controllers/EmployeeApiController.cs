using StudentPortalMaterial.Models;
using StudentPortalMaterial.WebApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using StudentPortalMaterial.MyClass;
using static System.Net.WebRequestMethods;
using System.Security.Principal;
using static Antlr.Runtime.Tree.TreeWizard;


namespace StudentPortalMaterial.Controllers
{
    [Authorize(Roles = "Employee")]

    public class EmployeeApiController : ApiController
    {

        [HttpPost]
        [Route("api/Employee/GetTimeTable")]
        public HttpResponseMessage GetTimeTable([FromBody] TimeTableParam LectureDate)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<EmployeeTimeTable> employeeTimeTable = null;
                if (identity != null)
                {
                    try
                    {
                        employeeTimeTable = EmployeeRepository.FacultyTimeTable(identity.FindFirst("UserId").Value, LectureDate.DateFrom, LectureDate.DateTo);
                        return Request.CreateResponse(HttpStatusCode.OK, employeeTimeTable);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "GetTimeTable", identity.FindFirst("UserId").Value, ex.ToString());
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured",ex.StackTrace));
                    }
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired",""));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpPost]
        [Route("api/Employee/GetTimeTableStudents")]
        public HttpResponseMessage GetStudentsByTimeTableId([FromBody] LectureParam lectureId)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<LectureWithStudents> Students = null;
                if (identity != null)
                {
                    try
                    {
                        string MasterLecTime = "";
                        string MasterValidLimit = "";
                        string[] MasArr = lectureId.TimeTableId.Split('$');
                        if (MasArr.Length == 3)
                        {
                            MasterLecTime = MasArr[1];
                            MasterValidLimit = MasArr[2];

                            if (MasterLecTime != "" && MasterLecTime != "-1" && MasterValidLimit != "" && MasterValidLimit != "-1")
                            {
                                DataTable D = ExecuteMe.Select("Select now()>ADDTIME('" + MasterLecTime + "','" + MasterValidLimit + "') 'Status',DATE_FORMAT(ADDTIME('" + MasterLecTime + "','" + MasterValidLimit + "'),'%h:%i:%s %p') 'Upload Till'", "Attendance");
                                if (D.Rows.Count > 0 && D.Rows[0][0].ToString() == "1")
                                {
                                    return Request.CreateResponse(HttpStatusCode.OK, new ApiResponse("Error", "Sorry! Your Attendance Upload Time Was Valid Till " + D.Rows[0][1].ToString() + ". Now You Can Not Upload This Attendance.", ""));
                                }
                            }
                        }

                        Students = EmployeeRepository.GetStudentsByTimeTableId(identity.FindFirst("UserId").Value, lectureId.TimeTableId, lectureId.BatchId);
                        return Request.CreateResponse(HttpStatusCode.OK, Students);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "GetStudentsByTimeTableId", identity.FindFirst("UserId").Value, ex.ToString());
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured",ex.StackTrace));
                    }
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired",""));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpPost]
        [Route("api/Employee/UploadAttendance")]
        public HttpResponseMessage UploadAttendance([FromBody] UploadAttendanceParam uploadAttendance)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                ApiResponse response = null;
                if (identity != null)
                {
                    try
                    {
                        response = EmployeeRepository.UploadAttendance(identity.FindFirst("UserId").Value, uploadAttendance);
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "UploadAttendance", identity.FindFirst("UserId").Value, ex.ToString());
                        return Request.CreateResponse(HttpStatusCode.InternalServerError,new ApiResponse("Error","Internal Server Error Occured", ex.StackTrace));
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
        [Route("api/Employee/GetDepartment")]
        public HttpResponseMessage GetDepartment()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<EmployeeSearchParam> department = null;
            if (identity != null)
            {
                try
                {
                    department = EmployeeRepository.GetDepartment(identity.FindFirst("CampusCode").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, department);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetDepartment", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/GetDesignation")]
        public HttpResponseMessage GetDesignation()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<EmployeeSearchParam> designation = null;
            if (identity != null)
            {
                try
                {
                    designation = EmployeeRepository.GetDesignation();
                    return Request.CreateResponse(HttpStatusCode.OK, designation);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetDesignation", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpPost]
        [Route("api/Employee/SearchEmployee")]
        public HttpResponseMessage SearchEmployee([FromBody] EmployeeSearchParam employee)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<EmployeeSearch> employees = null;
            if (identity != null)
            {
                try
                {
                    employees = EmployeeRepository.SearchEmployee(employee, identity.FindFirst("CampusCode").Value, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, employees);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "SearchEmployee", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/GetCourse")]
        public HttpResponseMessage GetAllCourse()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<CourseList> courseLists = null;
            if (identity != null)
            {
                try
                {
                    courseLists= EmployeeRepository.GetCourses(identity.FindFirst("CampusCode").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, courseLists);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetAllCourse", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpPost]
        [Route("api/Employee/SearchStudent")]
        public HttpResponseMessage SearchStudent([FromBody] SearchStudentParam param)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<SearchStudent> students = null;
            if (identity != null)
            {
                try
                {
                    students = EmployeeRepository.SearchStudents(param,identity.FindFirst("CampusCode").Value, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, students);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "SearchStudent", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpPost]
        [Route("api/Employee/GetAttendance")]
        public HttpResponseMessage GetAttendance([FromBody] EmpAttendanceParam empAttendanceParam)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<EmpAttendance> empAttendances = null;
                if (identity != null)
                {
                    try
                    {
                        empAttendances = EmployeeRepository.GetAttendance(identity.FindFirst("UserId").Value, empAttendanceParam);
                        return Request.CreateResponse(HttpStatusCode.OK, empAttendances);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "GetAttendance", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/GetLeave")]
        public HttpResponseMessage GetLeave()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<EmployeeLeave> employeeLeaves = null;
            if (identity != null)
            {
                try
                {
                    employeeLeaves = EmployeeRepository.GetLeave(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, employeeLeaves);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetLeave", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpPost]
        [Route("api/Employee/GetLeaveDetails")]
        public HttpResponseMessage GetLeaveDetails([FromBody] LeaveDetailsParam param)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<WebApi.LeaveDetails> LeaveDetails = null;
                if (identity != null)
                {
                    try
                    {
                        LeaveDetails = EmployeeRepository.GetLeaveDetailed(identity.FindFirst("UserId").Value, param.LeaveTypeId);
                        return Request.CreateResponse(HttpStatusCode.OK, LeaveDetails);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "GetLeaveDetails", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/GetProfile")]
        public HttpResponseMessage GetProfile()
        {
            var identity = (ClaimsIdentity)User.Identity;
            EmployeeProfile profile = null;
            if (identity != null)
            {
                try
                {
                    profile = EmployeeRepository.GetProfile(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, profile);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetProfile", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/SetupHome")]
        
        public HttpResponseMessage SetupHome()
        {
            var identity = (ClaimsIdentity)User.Identity;
            SetupHome home = null;
            if (identity != null)
            {
                try
                {
                    home = EmployeeRepository.GetSetupHome(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, home);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "SetupHome", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpPost]
        [Route("api/Employee/GetSalary")]
        public HttpResponseMessage GetSalary([FromBody] SalaryParam param)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<Salary> salaries = null;
                if (identity != null)
                {
                    try
                    {
                        salaries = EmployeeRepository.GetSalary(identity.FindFirst("UserId").Value, param.SalaryYear);
                        return Request.CreateResponse(HttpStatusCode.OK, salaries);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "SetupHome", identity.FindFirst("UserId").Value, ex.ToString());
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

        [HttpPost]
        [Route("api/Employee/GetEventCalendar")]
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
                        new ErrorLogApi("EmployeeApi", "GetEventCalendar", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/GetNotification")]
       
        public HttpResponseMessage GetNotification()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<Notification> list = null;
            if (identity != null)
            {
                try
                {
                    list = EmployeeRepository.GetNotifications(identity.FindFirst("UserId").Value,"Employee");
                    return Request.CreateResponse(HttpStatusCode.OK, list);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetNotification", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/GetAllHostels")]
        public HttpResponseMessage GetAllHostels()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<string> list = null;
            if (identity != null)
            {
                try
                {
                    list = EmployeeRepository.GetAllHostels();
                    return Request.CreateResponse(HttpStatusCode.OK, list);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetAllHostels", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpPost]
        [Route("api/Employee/GetHostelHierarchy")]
        public HttpResponseMessage GetHostelHierarchy([FromBody] HierarchyParam param)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<Hierarchy> hierarchies = null;
                if (identity != null)
                {
                    try
                    {
                        hierarchies = EmployeeRepository.GetHostelHierarchy(param.HostelName);
                        return Request.CreateResponse(HttpStatusCode.OK, hierarchies);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "GetHostelHierarchy", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/GetToBeWatchHead")]
        public HttpResponseMessage GetToBeWatchHead()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<ToBeWatchHead> list = null;
            if (identity != null)
            {
                try
                {
                    list = EmployeeRepository.GetToBeWatchHeads();
                    return Request.CreateResponse(HttpStatusCode.OK, list);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetToBeWatchHead", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpPost]
        [Route("api/Employee/GetToBeWatched")]
        public HttpResponseMessage GetToBeWatched([FromBody] ToBeWatchedParam param)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<ToBeWatch> toBeWatchs = null;
                if (identity != null)
                {
                    try
                    {
                        toBeWatchs = EmployeeRepository.GetToBeWatches(param,identity.FindFirst("UserId").Value);
                        return Request.CreateResponse(HttpStatusCode.OK, toBeWatchs);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "GetToBeWatched", identity.FindFirst("UserId").Value, ex.ToString());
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

        [HttpPost]
        [Route("api/Employee/SubmitToBeWatched")]
        public HttpResponseMessage SubmitToBeWatched([FromBody] ToBeWatchEntryParam param)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                ApiResponse response = null;
                if (identity != null)
                {
                    try
                    {
                        response = EmployeeRepository.SubmitToBeWatch(param, identity.FindFirst("UserId").Value);
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "SubmitToBeWatched", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/StudentTimeTable")]
        public HttpResponseMessage StudentTimeTable([FromBody] StudentTimeTableParam param)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<WebApi.TimeTable> timeTable = null;
                if (identity != null)
                {
                    try
                    {
                        timeTable = StudentRepository.GetTimeTable(param.UniversityRollNo, param.LectureDate);
                        return Request.CreateResponse(HttpStatusCode.OK, timeTable);
                    }
                    catch(Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "StudentTimeTable", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/StudentFeeStructure")]
        public HttpResponseMessage StudentFeeStructure([FromBody] StudentFeeStuctureParam stuctureParam)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<FeeStructure> feeStructures = null;
                if (identity != null)
                {
                    try
                    {
                        feeStructures = StudentRepository.GetFeeStructures(stuctureParam.UniversityRollNo);
                        return Request.CreateResponse(HttpStatusCode.OK, feeStructures);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "StudentFeeStructure", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/StudentRunningSubjects")]
        public HttpResponseMessage StudentSubjects([FromBody] StudentFeeStuctureParam stuctureParam)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<StudentCurrentSubject> currentSubjects = null;
                if (identity != null)
                {
                    try
                    {
                        currentSubjects = StudentRepository.GetStudentCurrentSubject(stuctureParam.UniversityRollNo);
                        return Request.CreateResponse(HttpStatusCode.OK, currentSubjects);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "StudentSubjects", identity.FindFirst("UserId").Value+"#"+ stuctureParam.UniversityRollNo, ex.ToString());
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
        [Route("api/Employee/StudentAcademicHierarchy")]
        public HttpResponseMessage AcademicHierarchy([FromBody] StudentFeeStuctureParam stuctureParam)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<Hierarchy> hierarchies= null;
                if (identity != null)
                {
                    try
                    {
                        hierarchies = StudentRepository.GetAcademicHierarchy(stuctureParam.UniversityRollNo);
                        return Request.CreateResponse(HttpStatusCode.OK, hierarchies);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "AcademicHierarchy", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/GetDashBoardNotification")]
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
                    new ErrorLogApi("EmployeeApi", "GetDashBoardNotification", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/GetPushNotification")]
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
                    new ErrorLogApi("EmployeeApi", "GetPushNotification", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }


        [HttpGet]
        [Route("api/Employee/GetHostelEmployeeWise")]
        public HttpResponseMessage HostelEmployeeWise()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    List<string> hostels = EmployeeRepository.GetEligibleHostels(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, hostels);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "HostelEmployeeWise", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/GetStudentsLeave")]
        public HttpResponseMessage GetStudentsLeave([FromBody] StudentLeaveDetailsParam leave)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                List<StudentLeaveDetails> leaveDetails = null;
                if (identity != null)
                {
                    try
                    {
                        leaveDetails = EmployeeRepository.StudentLeaveDetails(leave.HostelName,leave.Status,leave.LeaveType);
                        return Request.CreateResponse(HttpStatusCode.OK, leaveDetails);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "GetStudentsLeave", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/StudentsLeaveApproval")]
        public HttpResponseMessage StudentsLeaveApproval([FromBody] StudentLeaveIdParam leave)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                ApiResponse apiResponse = null;
                if (identity != null)
                {
                    try
                    {
                        apiResponse = EmployeeRepository.ApprovedHostelLeave(leave.StudentLeaveId, identity.FindFirst("UserId").Value,leave.Remarks,leave.Operation);
                        return Request.CreateResponse(HttpStatusCode.OK, apiResponse);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "StudentsLeaveApproval", identity.FindFirst("UserId").Value, ex.ToString());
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
        [Route("api/Employee/GetHosteler")]
        public HttpResponseMessage GetHosteler([FromBody] HostelerSearch hosteler)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    List<HostelerSearch> hostels = EmployeeRepository.HostelSearch(hosteler);
                    return Request.CreateResponse(HttpStatusCode.OK, hostels);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetHosteler", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/GetAbsentHosteler")]
        public HttpResponseMessage GetAbsentHosteler([FromBody] AbsentHostelerParam hosteler)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    List<AbsentHosteler> hostels = EmployeeRepository.AbsentHostelers(hosteler);
                    return Request.CreateResponse(HttpStatusCode.OK, hostels);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetAbsentHosteler", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpPost]
        [Route("api/Employee/AbsentHostelerApproval")]
        public HttpResponseMessage AbsentHostelerApproval([FromBody] AbsentHostelerApprovalParam leave)
        {
            if (ModelState.IsValid)
            {
                var identity = (ClaimsIdentity)User.Identity;
                ApiResponse apiResponse = null;
                if (identity != null)
                {
                    try
                    {
                        apiResponse = EmployeeRepository.AbsentHostelersApproval(leave, identity.FindFirst("UserId").Value);
                        return Request.CreateResponse(HttpStatusCode.OK, apiResponse);
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "AbsentHostelerApproval", identity.FindFirst("UserId").Value, ex.ToString());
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

        [AllowAnonymous]
        [Route("api/Employee/ForgotPassword")]
        public HttpResponseMessage ForgotPassword([FromBody] ForgotPasswordParam forgotPassword)
        {
            if (ModelState.IsValid)
            {
                ApiResponse response = null;
                try
                {
                    response = EmployeeRepository.ForgotPassword(forgotPassword);
                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "ForgotPassword", "", ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpGet]
        [Route("api/Employee/GetPendency")]
        public HttpResponseMessage GetMyPendency()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    List<PendencyHead> hostels = EmployeeRepository.GetMyPendancy(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, hostels);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetMyPendency", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/HelpAndSupport")]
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
                    new ErrorLogApi("EmployeeApi", "HelpAndSupport", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Employee/PurchaseApproval")]
        public HttpResponseMessage PurchaseApproval(string status)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    List<PurchaseApproval> PurchaseApproval = EmployeeRepository.purchaseApprovals(status,identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, PurchaseApproval);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "HelpAndSupport", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token Expired");
            }
        }

        [HttpGet]
        [Route("api/Employee/GetCampus")]
        public HttpResponseMessage GetCampus()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<Campus> list = null;
            if (identity != null)
            {
                try
                {
                    list = EmployeeRepository.get_campus_byemployee(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, list);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetCampus", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/GetAdvanceDepartment")]
        public HttpResponseMessage GetAdvanceDepartment()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<Depart> list = null;
            if (identity != null)
            {
                try
                {
                    list = EmployeeRepository.get_advance_department();
                    return Request.CreateResponse(HttpStatusCode.OK, list);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetAdvanceDepartment", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/GetPurchaseApproval")]
        public HttpResponseMessage GetPurchaseApproval([System.Web.Http.FromBody] Appro appro)
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<ApprovalList> list = null;
            if (identity != null)
            {
                try
                {
                    list = EmployeeRepository.getapurchaseppr(appro, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, list);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetPurchaseApproval", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/SendOtp")]
        public HttpResponseMessage SendLoginOtp()
        {
            var identity = (ClaimsIdentity)User.Identity;
           string altMsg = string.Empty;
            if (identity != null)
            {
                try
                {
                    altMsg = EmployeeRepository.SendLoginOTP("Employee",identity.FindFirst("UserId").Value, identity.FindFirst("LogType").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, altMsg);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "SendLoginOtp", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [HttpGet]
        [Route("api/Employee/CheckLoginOtp")]
        public HttpResponseMessage CheckLoginOtp([System.Web.Http.FromBody] LoginOtp appro)
        {
            var identity = (ClaimsIdentity)User.Identity;
            string altMsg = string.Empty;
            if (identity != null)
            {
                try
                {
                    altMsg = EmployeeRepository.ValidateLoginOtp(identity.FindFirst("UserId").Value, appro.otp, appro.macId, "Employee");
                    return Request.CreateResponse(HttpStatusCode.OK, altMsg);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "CheckLoginOtp", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/get_record")]
        public IHttpActionResult GetEmployeeLeaveRecord([System.Web.Http.FromBody] GetLeaveDetailParam g)
        {
            try
            {   
                DataTable dtSes=ExecuteMe.Select("Select MAX(ForSession) from leaveentries_approval", Connection.Salary.ToString());
               
                var identity = (ClaimsIdentity)User.Identity;
                var empid = identity.FindFirst("UserId").Value;

                if (g.call_for == "get_status_record")
                {
                    DataTable dt = ExecuteMe.Select("Select MapId,LoadArrangement,LeaveEntryId,ReferenceNo,LeaveStatus,LeaveType,EntryByName,DATE_FORMAT(LeaveFrom,'%d %b, %y') 'FromDate',DATE_FORMAT(LeaveTo,'%d %b, %y') 'ToDate',IF(LeaveTypeId=10,1,IF(LeaveStatus='HalfDay',.5,DATEDIFF(LeaveTo,LeaveFrom)+1)) 'Days',Remark,EntryByName,DATE_FORMAT(EntryOn,'%d %b, %y %h:%i %p') 'AppDate',`Status`,IF(`Status`='Rejected' OR `Status`='Expired',CONCAT('Rejected By : ',IF(RecStatus='Rejected',RecByName,IF(AppStatus='Rejected',AppByName,IF(Status='Expired','Automatic System','Load Engaged By'))),'<br/>Reason : ',IFNULL(RejectionReason,'N/A')),'') 'RejectedReason',RecByCode,RecStatus,RecByName,IFNULL(DATE_FORMAT(RecDoneOn,'%d %b'),'NA') 'RecOn',AppByCode,AppStatus,AppByName,IFNULL(DATE_FORMAT(AppDoneOn,'%d %b'),'NA') 'AppOn',LoadArrangement from leaveentries_approval where true And `ForSession`='" + dtSes.Rows[0][0].ToString() + "' And EntryBy='" + empid + "' And `Status`='" + g.status + "' ORDER BY EntryOn DESC", Connection.Salary.ToString());
                    List<emp_detail> list = new List<emp_detail>();
                    if (dt.Rows.Count > 0)
                    {

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            bool button = true;
                            if (dt.Rows[i]["AppStatus"].ToString() != "Pending" || dt.Rows[i]["RecStatus"].ToString() != "Pending" || dt.Rows[i]["Status"].ToString() != "Pending")
                            {
                                button = false;
                            }
                            if (dt.Rows[i]["MapId"].ToString() != "0")
                            {
                                button = false;
                            }
                            List<load> lst = new List<load>();
                            if (dt.Rows[i]["LoadArrangement"].ToString() == "Yes")
                            {
                                DataTable dt2 = ExecuteMe.Select("Select LeaveLoadEntryId,Employee_Code,Employee_Name,DATE_FORMAT(Load_Date,'%d %b') 'Load_Date',Load_From,Load_To,Employee_Status 'Status',Employee_DoneOn,IFNULL(DATE_FORMAT(Employee_DoneOn,'%d %b'),'Pen.') 'MyDate' from leaveloadarrangement_approval where ReferenceNo='" + dt.Rows[i]["ReferenceNo"].ToString() + "' ORDER BY Employee_Name,Load_Date;", Connection.Salary.ToString());
                                if (dt2.Rows.Count > 0)
                                {
                                    for (int j = 0; j < dt2.Rows.Count; j++)
                                    {
                                        lst.Add(new load
                                        {

                                            LeaveLoadEntryId = dt2.Rows[j]["LeaveLoadEntryId"].ToString(),
                                            Employee_Code = dt2.Rows[j]["Employee_Code"].ToString(),
                                            Employee_Name =Export.ToTitle(dt2.Rows[j]["Employee_Name"].ToString()),
                                            Load_Date = dt2.Rows[j]["Load_Date"].ToString(),
                                            Load_From = dt2.Rows[j]["Load_From"].ToString(),
                                            Load_To = dt2.Rows[j]["Load_To"].ToString(),
                                            Status = dt2.Rows[j]["Status"].ToString()
                                        });
                                    }
                                }
                            }
                            list.Add(new emp_detail
                            {
                                CancelButton = button,
                                MapId = dt.Rows[i]["MapId"].ToString(),
                                LoadArrangement = dt.Rows[i]["LoadArrangement"].ToString(),
                                LeaveEntryId = dt.Rows[i]["LeaveEntryId"].ToString(),
                                ReferenceNo = dt.Rows[i]["ReferenceNo"].ToString(),
                                LeaveStatus = dt.Rows[i]["LeaveStatus"].ToString(),
                                LeaveType = dt.Rows[i]["LeaveType"].ToString(),
                                EntryByName = Export.ToTitle(dt.Rows[i]["EntryByName"].ToString()),
                                FromDate = dt.Rows[i]["FromDate"].ToString(),
                                ToDate = dt.Rows[i]["ToDate"].ToString(),
                                Days = dt.Rows[i]["Days"].ToString(),
                                Remark = Export.ToTitle(dt.Rows[i]["Remark"].ToString()),
                                AppDate = dt.Rows[i]["AppDate"].ToString(),
                                Status = Export.ToTitle(dt.Rows[i]["Status"].ToString()),
                                RejectedReason = Export.ToTitle(dt.Rows[i]["RejectedReason"].ToString()),
                                RecByCode = dt.Rows[i]["RecByCode"].ToString(),
                                RecByName = Export.ToTitle(dt.Rows[i]["RecByName"].ToString()),
                                RecStatus = dt.Rows[i]["RecStatus"].ToString(),
                                RecOn = dt.Rows[i]["RecOn"].ToString(),
                                AppByCode = dt.Rows[i]["AppByCode"].ToString(),
                                AppByName = Export.ToTitle(dt.Rows[i]["AppByName"].ToString()),
                                AppStatus = Export.ToTitle(dt.Rows[i]["AppStatus"].ToString()),
                                AppOn = dt.Rows[i]["AppOn"].ToString(),
                                load_arrange = lst
                            });
                        }
                        return Ok(list);

                    }


                    return Ok(list);
                }

                if (g.call_for == "Delete_Request")
                {
                    try
                    {
                        ExecuteMe.DeleteInsertUpdate("update leaveentries_approval set `Status`='Deleted',DeletedOn=now(),DeletedBy='" + empid + "',DeletedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "' where  ReferenceNo='" + g.ref_no + "'", Connection.Salary.ToString());
                        Ok("Success");
                    }
                    catch (Exception ex)
                    {
                        new ErrorLogApi("EmployeeApi", "GetEmployeeLeaveRecord", identity.FindFirst("UserId").Value, ex.ToString());
                        return InternalServerError();
                    }

                }
                return Ok();
            }
            catch (Exception ex)
            {
                new ErrorLogApi("EmployeeApi", "GetEmployeeLeaveRecord", string.Empty, ex.ToString());
                return InternalServerError();
            }
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/load_arrangement_employee")]
        public IHttpActionResult load_arrangement_employee()
        {

            try {
                var identity = (ClaimsIdentity)User.Identity;
                var empcode = identity.FindFirst("UserId").Value;

                DataTable employee_attendance_id = ExecuteMe.Select("Select attendance_employee_code from salary_attendance_mapping where employee_code='" + empcode + "';", Connection.Salary.ToString());
                if (employee_attendance_id.Rows.Count > 0)
                {
                    DataTable dt = ExecuteMe.Select("SELECT *,Date_Format(dob,'%M %d,%Y') as 'mydob',Date_Format(doj,'%M %d,%Y') as 'mydoj',B.attendance_employee_code as 'ids' FROM emp_master A, salary_attendance_mapping B where A.employee_code=B.employee_code And B.attendance_employee_code='" + employee_attendance_id.Rows[0]["attendance_employee_code"].ToString() + "';", Connection.Salary.ToString());
                    DataTable dt1 = ExecuteMe.Select("Select DISTINCT CONCAT(first_name,' [ ',santioneddeptt,' ]') as 'first_name',CONCAT(first_name,'#',employee_code) as  'employee_code',santioneddeptt from emp_master where status='ACTIVE' And staff_type='" + dt.Rows[0]["staff_type"] + "' And employee_code!='" + empcode + "' order by first_name;", Connection.Salary.ToString());
                    if (dt1.Rows.Count > 0)
                    {
                        List<load_arrangement_employee> list = new List<load_arrangement_employee>();
                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            list.Add(new load_arrangement_employee
                            {
                                employee_code = dt1.Rows[i]["employee_code"].ToString(),
                                first_name = dt1.Rows[i]["first_name"].ToString(),
                                santioneddeptt = dt1.Rows[i]["santioneddeptt"].ToString()
                            });
                        }
                        return Ok(list);
                    }
                    else
                    {
                        return Ok("No Employee Found For Load Arrangement");
                    }

                }
                else
                {
                    return Ok("No Employee Map In Your Id");
                }
            }
            catch (Exception ex)
            {
                new ErrorLogApi("EmployeeApi", "load_arrangement_employee", string.Empty, ex.ToString());
                return InternalServerError();
            }
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/submit_leave")]
        public IHttpActionResult submit_leave([System.Web.Http.FromBody] submit_detail s)
        {
            try
            {
                var fromdate = Export.stringtodatetime(s.fromdate);
                var todate = Export.stringtodatetime(s.todate);

                var identity = (ClaimsIdentity)User.Identity;
                var empcode = identity.FindFirst("UserId").Value;

                DataTable dataTable = ExecuteMe.Select("Select * from salary_management.leave_authority where EmployeeCode='" + empcode + "' and LeaveTypeId='" + s.leavetype_id + "'", Connection.Salary.ToString());
                if (dataTable.Rows.Count == 0)
                {
                    return Ok("Approval Authority Not Map \nPlease Contact To HR Administrator");
                }

                long MonExp =Export.GetNoOfMonthsExperience(empcode, fromdate.ToString("yyyy-MM-dd"));
                string d_date = fromdate.Year.ToString();
                string t_date = todate.Month.ToString();

                if (s.leavetype_id == "1" && MonExp < 12 && (EmployeeRepository.GetNoOfLeavesUsed(empcode, fromdate.Year.ToString(), fromdate.Month.ToString()) + (todate - fromdate).TotalDays + (s.half_or_full == "FullDay" ? 1 : 0.5)) > MonExp)
                {
                    return Ok("Dear, You can take the leave only as per university norms");
                }
                if (s.leavetype_id != "10" && s.leavetype_id != "18" && s.half_or_full == "FullDay")
                {

                    string s1 = fromdate.Date.Year + "-" + fromdate.Date.Month.ToString().PadLeft(2, '0') + "-" + fromdate.Date.Day.ToString().PadLeft(2, '0');
                    string s2 = fromdate.Date.Year + "-" + fromdate.Date.Month.ToString().PadLeft(2, '0') + "-" + fromdate.Date.Day.ToString().PadLeft(2, '0');
                    DataTable dt = ExecuteMe.Select("Select attendance_employee_code from salary_attendance_mapping where employee_code='" + empcode + "';", Connection.Salary.ToString());
                    string attendance_employee_id;
                    if (dt.Rows.Count > 0)
                    {
                        attendance_employee_id = dt.Rows[0]["attendance_employee_code"].ToString();
                    }
                    else
                    {
                        return Ok("Attendance Employee Code Not Found");
                    }
                }
                if (s.leavetype_id != "10")
                {
                    DataTable dt = ExecuteMe.Select("Select attendance_employee_code from salary_attendance_mapping where employee_code='" + empcode + "';", Connection.Salary.ToString());
                    string attendance_employee_id;
                    if (dt.Rows.Count > 0)
                    {
                        attendance_employee_id = dt.Rows[0]["attendance_employee_code"].ToString();
                    }
                    else
                    {
                        return Ok("Attendance Employee Code Not Found");
                    }
                    
                    for (DateTime dts = fromdate.Date; dts <= todate.Date; dts = dts.AddDays(1))
                    {
                        string qr = "select CONCAT(LeaveType,'(',LeaveStatus,') : ',CAST(DATE_FORMAT(LeaveFrom,'%M %d,%Y') as char),'-->',CAST(DATE_FORMAT(LeaveTo,'%M %d,%Y') as char)) from leaveentries where ('" + dts.Date.Year + "-" + dts.Date.Month + "-" + dts.Date.Day + "' >=LeaveFrom And '" + dts.Date.Year + "-" + dts.Date.Month + "-" + dts.Date.Day + "' <= LeaveTo  ) And Employee_Code = '" + empcode + "'";
                        DataTable dt_check = ExecuteMe.Select(qr, Connection.Salary.ToString());

                        if (dt_check.Rows.Count > 0)
                        {
                            return Ok("Sorry Given Submitted Leave Conflicting With Previous Leave Specified As " + dt_check.Rows[0][0].ToString() + "'");

                        }
                        if (Export.IsWorkFromHomeWithPending(empcode, dts.Date.ToString("yyyy-MM-dd")))
                        {

                            return Ok("Sorry Given Submitted Leave Conflicting With Work From Home Entry");
                        }
                    }



                    /*Temporary Conflict Check*/
                    for (DateTime dts = fromdate.Date; dts <= todate.Date; dts = dts.AddDays(1))
                    {
                        string q = "select CONCAT(LeaveType,'(',LeaveStatus,') : ',CAST(DATE_FORMAT(LeaveFrom,'%M %d,%Y') as char),'-->',CAST(DATE_FORMAT(LeaveTo,'%M %d,%Y') as char)) from leaveentries_approval where ('" + dts.Date.Year + "-" + dts.Date.Month + "-" + dts.Date.Day + "' >=LeaveFrom And '" + dts.Date.Year + "-" + dts.Date.Month + "-" + dts.Date.Day + "' <= LeaveTo  ) And  Employee_Code = '" + empcode + "' And `Status`='Pending'";
                        DataTable dt_check = ExecuteMe.Select(q, Connection.Salary.ToString());

                        if (dt_check.Rows.Count > 0)
                        {
                            return Ok("Sorry Your Previous Leave(s) Specified As " + dt_check.Rows[0][0].ToString() + " Still Pending For Approval ... Please Complete It First");
                        }
                    }

                    string refpat = DateTime.Now.Year.ToString().Substring(2, 2) + "" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "" + DateTime.Now.Day.ToString().PadLeft(2, '0');
                    Int64 myref;
                    {
                        string q = "SELECT IFNULL(max(ReferenceNo)+1," + refpat + "0001) 'Ref' from leaveentries_approval WHERE ReferenceNo like '" + refpat + "%'";
                        DataTable dtn1 = ExecuteMe.Select(q, Connection.Salary.ToString());
                        myref = Convert.ToInt64(dtn1.Rows[0][0].ToString());
                    }
                    {
                        string str = "Select * from leave_authority where EmployeeCode='" + empcode + "' and LeaveTypeId='1';";
                        DataTable auth_detail = ExecuteMe.Select(str, Connection.Salary.ToString());

                        DataTable RecBy = ExecuteMe.Select("Select CONCAT(first_name,' [ ',deisgnation,' ]'),CONCAT(employee_code,'#',first_name,'#',deisgnation,'#',santioneddeptt) as rec_by from salary_management.emp_master where employee_code='" + auth_detail.Rows[0]["RecBy"] + "';", Connection.Salary.ToString());
                        DataTable AppBy = ExecuteMe.Select("Select CONCAT(first_name,' [ ',deisgnation,' ]'),CONCAT(employee_code,'#',first_name,'#',deisgnation,'#',santioneddeptt) as app_by from salary_management.emp_master where employee_code='" + auth_detail.Rows[0]["AppBy"] + "';", Connection.Salary.ToString());

                        string recby = RecBy.Rows[0]["rec_by"].ToString();
                        string appby = AppBy.Rows[0]["app_by"].ToString();

                        string[] recbyapp = recby.Split('#');
                        string[] appbyapp = appby.Split('#');

                        DataTable empdetail = ExecuteMe.Select("SELECT *,Date_Format(dob,'%M %d,%Y') as 'mydob',Date_Format(doj,'%M %d,%Y') as 'mydoj',B.attendance_employee_code as 'ids' FROM emp_master A, salary_attendance_mapping B where A.employee_code=B.employee_code And B.attendance_employee_code='" + attendance_employee_id + "';", Connection.Salary.ToString());
                        int session = get_financial_year(Convert.ToInt32(s.leavetype_id));
                        string qry = "insert into leaveentries_approval (ReferenceNo,LeaveType,LeaveStatus,Employee_Code,LeaveFrom,LeaveTo,IsOutOfStation,Address,PhoneNo,IsApproved,RecByCode,RecByName,RecByDesg,RecByDepart,AppByCode,AppByName,AppByDesg,AppByDepart,Remark,EntryUpdateOn,ForSession,LoadArrangement,HalfStatus,EntryBy,EntryOn,EntryFrom,EntryByName,LeaveTypeId,AttId,EntryByDesg,EntryByDepart,EntryStaffType,MapPlace) Values" +
                             " (" + myref + ",'" + s.leave_type + "','" + s.half_or_full + "','" + empcode + "','" + fromdate.Year + "-" + fromdate.Month.ToString().PadLeft(2, '0') + "-" + fromdate.Day.ToString().PadLeft(2, '0') + "','" + todate.Year + "-" + todate.Month.ToString().PadLeft(2, '0') + "-" + todate.Day.ToString().PadLeft(2, '0') + "','" + s.outofstation + "','" + s.address.Trim().ToUpper().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + s.phone_no.ToUpper().Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','0','" + recbyapp[0] + "','" + recbyapp[1] + "','" + recbyapp[2] + "','" + recbyapp[3] + "','" + appbyapp[0] + "','" + appbyapp[1] + "','" + appbyapp[2] + "','" + appbyapp[3] + "','" + s.remark.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',now(),'" + session + "','" + s.load_arrangement + "','" + s.half_status + "','" + empcode + "',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "','" + empdetail.Rows[0]["first_name"].ToString() + "','" + s.leavetype_id + "','" + attendance_employee_id + "','" + empdetail.Rows[0]["deisgnation"].ToString() + "','" + empdetail.Rows[0]["santioneddeptt"].ToString() + "','" + empdetail.Rows[0]["staff_type"].ToString() + "','')  ";

                        ExecuteMe.DeleteInsertUpdate(qry, Connection.Salary.ToString());

                        var k = 0;

                        var lst = s.load_employee_list.Split(',');
                        for (int i = 0; i < lst.Length - 1; i++)
                        {
                            var l = lst[i].Split('#');
                            var chk = l[2].Split(':');
                            var chk1 = l[3].Split(':');
                            if (int.Parse(chk[0]) < 10)
                            {
                                l[2] = "0" + l[2];
                            }
                            if (int.Parse(chk1[0]) < 10)
                            {
                                l[3] = "0" + l[3];
                            }
                            qry = "insert into leaveloadarrangement_approval(ReferenceNo,Load_Date,Load_From,Load_To,Employee_Code,EntrrUpdateOn,Employee_Name) Values ('" + myref + "','" + l[4] + "','" + l[2] + "','" + l[3] + "','" + l[1].Trim() + "',now(),'" + l[0].Trim() + "')";
                            ExecuteMe.DeleteInsertUpdate(qry, Connection.Salary.ToString());
                        }
                        k = 0;

                        return Ok("Leave Detail Submitted Successfully");
                    }
                }
                return Ok("Sorry! Can't Apply Leave This Type Of Leave. Please Apply from Web Portal");
            }
            catch (Exception ex)
            {
                new ErrorLogApi("EmployeeApi", "submit_leave", string.Empty, ex.ToString());
                return InternalServerError(ex);
            }
        }
        protected int get_financial_year(int leaveid)
        {
            if (leaveid != 12 && leaveid != 13)
                return (DateTime.Now.Month >= 7 ? (DateTime.Now.Year) : DateTime.Now.Year - 1);
            else
            {
                //Original code 9 replace to 8
                return (DateTime.Now.Month >= 8 ? (DateTime.Now.Year) : DateTime.Now.Year - 1); 
            }
        }
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/get_leave_type")]
        public IHttpActionResult get_leave_type()
        {
            var identity = (ClaimsIdentity)User.Identity;
            List<Leave_type> list = new List<Leave_type>();
            if (identity != null)
            {
                DataTable dt = ExecuteMe.Select("select DISTINCT LeaveType,LeaveTypeId from leaveentries_approval", Connection.Salary.ToString());
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(new Leave_type
                        {
                            leave_Id = dt.Rows[i]["LeaveTypeId"].ToString(),
                            leave_type = dt.Rows[i]["LeaveType"].ToString()
                        });
                    }
                    return Ok(list);
                }
                return Ok();
            }
            else
            {
                return InternalServerError();
            }
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/getleavedetail")]
        public IHttpActionResult getleavedetail([System.Web.Http.FromBody] Leavedetail l)
        {
            SqlConnection conn = ExecuteMe.SQLConnectionString("EmployeeAttendance");
            if (l.call_for == "get_detail")
            {
                var identity = (ClaimsIdentity)User.Identity;
                var empcode = identity.FindFirst("UserId").Value;

                string leave_id = "";
                string query = "Select LoadArrangement,LeaveEntryId,ReferenceNo,LeaveStatus,LeaveType,EntryByName,DATE_FORMAT(LeaveFrom,'%d %b, %y') 'FromDate',DATE_FORMAT(LeaveTo,'%d %b, %y') 'ToDate',IF(LeaveTypeId=10,1,IF(LeaveStatus='HalfDay',.5,DATEDIFF(LeaveTo,LeaveFrom)+1)) 'Days',Remark,DATE_FORMAT(EntryOn,'%d %b, %y %h:%i %p') 'AppDate',`Status`,IF(`Status`='Rejected' OR `Status`='Expired',CONCAT('Rejected By : ',IF(RecStatus='Rejected',RecByName,IF(AppStatus='Rejected',AppByName,IF(Status='Expired','Automatic System','Load Engaged By'))),'<br/>Reason : ',IFNULL(RejectionReason,'N/A')),'') 'RejectedReason',RecByCode,RecStatus,RecByName,IFNULL(DATE_FORMAT(RecDoneOn,'%d %b'),'NA') 'RecOn',AppByCode,AppStatus,AppByName,IFNULL(DATE_FORMAT(AppDoneOn,'%d %b'),'NA') 'AppOn',Employee_Code from leaveentries_approval where true And  `ForSession`=(Select MAX(ForSession) from leaveentries_approval)  and `Status`='" + l.Status + "' And ((ReferenceNo in (Select ReferenceNo from leaveloadarrangement_approval where Employee_Code='" + empcode + "')) OR (AppByCode='" + empcode + "' or RecByCode='" + empcode + "'))";
                if (l.LeaveType != null && l.LeaveType != "")
                {
                    query = query + "And LeaveTypeId='" + l.LeaveType + "'";
                }

                DataTable dt = ExecuteMe.Select(query + " ORDER BY EntryOn DESC", Connection.Salary.ToString());
                List<Leavedetail> leavedetail = new List<Leavedetail>();
                if (dt.Rows.Count > 0)
                {

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        List<load> list = new List<load>();
                        bool button = true;
                        if (Export.ToTitle(dt.Rows[i]["LoadArrangement"].ToString()) == "Yes")
                        {

                            DataTable dt1 = ExecuteMe.Select("Select LeaveLoadEntryId,Employee_Code,Employee_Name,DATE_FORMAT(Load_Date,'%d %b') 'Load_Date',Load_From,Load_To,(Employee_Status) 'Status',IFNULL(DATE_FORMAT(Employee_DoneOn,'%d %b'),'Pen.') 'MyDate' from leaveloadarrangement_approval where ReferenceNo='" + dt.Rows[i]["ReferenceNo"].ToString() + "' ORDER BY Employee_Name,Load_Date;", Connection.Salary.ToString());

                            if (dt1.Rows.Count > 0)
                            {
                                for (int j = 0; j < dt1.Rows.Count; j++)
                                {
                                    bool load_button = false;
                                    if (dt1.Rows[j]["Employee_Code"].ToString() == empcode && Export.ToTitle(dt1.Rows[j]["Status"].ToString()) == "Pending")
                                    {
                                        load_button = true;
                                        button = false;

                                    }
                                    if ((empcode != dt.Rows[i]["RecByCode"].ToString() || dt.Rows[i]["AppByCode"].ToString() != empcode) && (Export.ToTitle(dt1.Rows[j]["Status"].ToString()) == "Pending"))
                                    {
                                        button = false;
                                    }
                                    if ((empcode != dt.Rows[i]["RecByCode"].ToString() && dt.Rows[i]["AppByCode"].ToString() != empcode) || Export.ToTitle(dt1.Rows[j]["Status"].ToString()) == "Pending")
                                    {
                                        button = false;
                                    }
                                    list.Add(new load
                                    {
                                        load_button = load_button,
                                        LeaveLoadEntryId = dt1.Rows[j]["LeaveLoadEntryId"].ToString(),
                                        Employee_Code = dt1.Rows[j]["Employee_Code"].ToString(),
                                        Employee_Name = Export.ToTitle(dt1.Rows[j]["Employee_Name"].ToString()),
                                        Load_Date = dt1.Rows[j]["Load_Date"].ToString(),
                                        Load_From = dt1.Rows[j]["Load_From"].ToString(),
                                        Load_To = dt1.Rows[j]["Load_To"].ToString(),
                                        Status = dt1.Rows[j]["Status"].ToString()
                                    });

                                }

                            }

                        }
                        var seq_no = "";
                        if (button == true && (dt.Rows[i]["RecByCode"].ToString() == empcode) && (Export.ToTitle(dt.Rows[i]["RecStatus"].ToString()) != "Pending"))
                        {
                            button = false;

                        }

                        if (button == true && (dt.Rows[i]["AppByCode"].ToString() == empcode) && (Export.ToTitle(dt.Rows[i]["AppStatus"].ToString()) != "Pending"))
                        {
                            button = false;

                        }

                        if ((dt.Rows[i]["AppByCode"].ToString() == empcode) && (dt.Rows[i]["RecByCode"].ToString() == empcode) && (dt.Rows[i]["Status"].ToString() != "Pending"))
                        {
                            button = false;

                        }
                        if (button == true && (dt.Rows[i]["RecByCode"].ToString() == empcode) && (Export.ToTitle(dt.Rows[i]["RecStatus"].ToString()) == "Pending"))
                        {

                            seq_no = "1";
                        }
                        if (button == true && (dt.Rows[i]["AppByCode"].ToString() == empcode) && (Export.ToTitle(dt.Rows[i]["AppStatus"].ToString()) == "Pending"))
                        {

                            seq_no = "2";
                        }
                        if ((dt.Rows[i]["AppByCode"].ToString() == empcode) && (dt.Rows[i]["RecByCode"].ToString() == empcode) && (dt.Rows[i]["Status"].ToString() == "Pending"))
                        {

                            seq_no = "3";
                        }


                        leavedetail.Add(new Leavedetail
                        {
                            SequenceID = seq_no,
                            button = button,
                            LoadArrangement = Export.ToTitle(dt.Rows[i]["LoadArrangement"].ToString()),
                            LeaveEntryId = dt.Rows[i]["LeaveEntryId"].ToString(),
                            ReferenceNo = dt.Rows[i]["ReferenceNo"].ToString(),
                            LeaveStatus = dt.Rows[i]["LeaveStatus"].ToString(),
                            LeaveType = dt.Rows[i]["LeaveType"].ToString(),
                            EntryByName = Export.ToTitle(dt.Rows[i]["EntryByName"].ToString()),
                            FromDate = dt.Rows[i]["FromDate"].ToString(),
                            ToDate = dt.Rows[i]["ToDate"].ToString(),
                            Days = dt.Rows[i]["Days"].ToString(),
                            Remark = Export.ToTitle(dt.Rows[i]["Remark"].ToString()),
                            AppDate = dt.Rows[i]["AppDate"].ToString(),
                            Status = Export.ToTitle(dt.Rows[i]["Status"].ToString()),
                            RejectedReason = dt.Rows[i]["RejectedReason"].ToString(),
                            RecByCode = dt.Rows[i]["RecByCode"].ToString(),
                            RecStatus = dt.Rows[i]["RecStatus"].ToString(),
                            RecByName = Export.ToTitle(dt.Rows[i]["RecByName"].ToString()),
                            RecOn = dt.Rows[i]["RecOn"].ToString(),
                            AppByCode = dt.Rows[i]["AppByCode"].ToString(),
                            AppStatus = dt.Rows[i]["AppStatus"].ToString(),
                            AppByName = Export.ToTitle(dt.Rows[i]["AppByName"].ToString()),
                            AppOn = dt.Rows[i]["AppOn"].ToString(),
                            Employee_Code = dt.Rows[i]["Employee_Code"].ToString(),


                            load_arrange = list,

                        });

                    }

                    return Ok(leavedetail);
                }
                return Ok(leavedetail);
            }


            if (l.call_for == "accept_load")
            {
                ExecuteMe.DeleteInsertUpdate("update (Select ReferenceNo,Employee_Code from leaveloadarrangement_approval where LeaveLoadEntryId=" + l.loadentry_id + ") A, leaveloadarrangement_approval B set B.Employee_DoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',B.Employee_DoneOn=now(),B.Employee_Status='Approved' where A.ReferenceNo=B.ReferenceNo And A.Employee_Code=B.Employee_Code;", Connection.Salary.ToString());
                return Ok("Load Added Successfully");
            }
            if (l.call_for == "Reject_load")
            {
                ExecuteMe.DeleteInsertUpdate("update (Select ReferenceNo,Employee_Code from leaveloadarrangement_approval where LeaveLoadEntryId=" + l.loadentry_id + ") A, leaveloadarrangement_approval B set B.Employee_DoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',B.Employee_DoneOn=now(),B.Employee_Status='Rejected',RejectionReason='" + l.RejectionReason.Trim().ToUpper() + "' where A.ReferenceNo=B.ReferenceNo And A.Employee_Code=B.Employee_Code", Connection.Salary.ToString());
                /*Ref No Need To Send In Place Of Seq ID*/
                ExecuteMe.DeleteInsertUpdate("update leaveentries_approval set `Status`='Rejected',RejectionReason='" + l.RejectionReason.Trim().ToUpper() + "' where  ReferenceNo=" + l.ReferenceNo + "", Connection.Salary.ToString());
                return Ok("Load Reject Successfully");
            }


            if (l.call_for == "Accept_record")
            {
                string uptype = "Status";

                DataTable Cur = ExecuteMe.Select("Select `Status` from leaveentries_approval where  ReferenceNo = " + l.ReferenceNo, Connection.Salary.ToString());
                if (Cur.Rows[0]["Status"].ToString() == "Pending")
                {
                    if (l.SequenceID == "1")
                    {
                        uptype = "RecStatus='Approved',RecDoneOn=now(),RecDoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',`Status`=IF(AppStatus='Approved','Approved',`Status`)";
                    }
                    if (l.SequenceID == "2")
                    {
                        uptype = "AppStatus='Approved',AppDoneOn=now(),AppDoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',`Status`=IF(RecStatus='Approved','Approved',`Status`)";
                    }
                    if (l.SequenceID == "3")
                    {
                        uptype = "RecStatus='Approved',RecDoneOn=now(),RecDoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',AppStatus='Approved',AppDoneOn=now(),AppDoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',`Status`='Approved'";
                    }
                    {
                        string query = "update leaveentries_approval set " + uptype + " where  ReferenceNo=" + l.ReferenceNo;
                        ExecuteMe.DeleteInsertUpdate(query, Connection.Salary.ToString());
                    }
                    Cur = ExecuteMe.Select("Select `Status` from leaveentries_approval where  ReferenceNo = " + l.ReferenceNo, Connection.Salary.ToString());
                    if (Cur.Rows[0]["Status"].ToString() == "Approved")
                    {
                        DataTable d_t = ExecuteMe.Select("Select LeaveType,LeaveStatus,Employee_Code,DATE_FORMAT(LeaveFrom,'%Y-%m-%d') 'LeaveFrom',DATE_FORMAT(LeaveTo,'%Y-%m-%d') 'LeaveTo',IsOutOfStation,Address,PhoneNo,IsApproved,RecByName 'ApprovedBy1',AppByName 'ApprovedBy2',AppByName 'ApprovedBy3',Remark,EntryUpdateOn,ForSession,LoadArrangement,HalfStatus,WorkDay,ReferenceNo 'EntryBy',LeaveTypeId,AttId from leaveentries_approval WHERE ReferenceNo=" + l.ReferenceNo + " and `Status`='Approved'", Connection.Salary.ToString());
                        if (d_t.Rows.Count > 0)
                        {
                            string q1 = "insert into LeaveEntries (LeaveTypeId,LeaveStatus,EmployeeId,FromDate,ToDate,IsApproved,ApprovedBy,Remarks,LastModifiedBy) Values (" + d_t.Rows[0]["LeaveTypeId"].ToString() + ",'" + d_t.Rows[0]["LeaveStatus"].ToString() + "'," + d_t.Rows[0]["AttId"].ToString() + ",'" + d_t.Rows[0]["LeaveFrom"].ToString() + "','" + d_t.Rows[0]["LeaveTo"].ToString() + "',-1,'" + d_t.Rows[0]["ApprovedBy3"].ToString() + "','" + d_t.Rows[0]["Remark"].ToString().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','essl')";
                            SqlDataAdapter adpt = new SqlDataAdapter(q1, conn);
                            DataTable insertleaveentre = new DataTable();
                            adpt.Fill(insertleaveentre);
                            //  ExecuteMe.DeleteInsertUpdate(q1, "Demo");
                            q1 = "select max(LeaveEntryId) from LeaveEntries where EmployeeId=" + d_t.Rows[0]["AttId"].ToString() + " And FromDate='" + d_t.Rows[0]["LeaveFrom"].ToString() + "' And ToDate='" + d_t.Rows[0]["LeaveTo"].ToString() + "' And LeaveTypeId='" + d_t.Rows[0]["LeaveTypeId"].ToString() + "'";
                            adpt = new SqlDataAdapter(q1, conn);
                            DataTable max_entery_id = new DataTable();
                            adpt.Fill(max_entery_id);

                            {
                                q1 = "update leaveentries_approval set LeaveServerId='" + max_entery_id.Rows[0][0].ToString() + "' WHERE ReferenceNo=" + l.ReferenceNo + " and `Status`='Approved'";
                                ExecuteMe.DeleteInsertUpdate(q1, Connection.Salary.ToString());
                            }
                            {
                                q1 = "insert into leaveentries (LeaveEntryId,LeaveType,LeaveStatus,Employee_Code,LeaveFrom,LeaveTo,IsOutOfStation,Address,PhoneNo,IsApproved,ApprovedBy1,ApprovedBy2,ApprovedBy3,Remark,EntryUpdateOn,ForSession,LoadArrangement,HalfStatus,WorkDay,EntryBy) Select '" + max_entery_id.Rows[0][0].ToString() + "',LeaveType,LeaveStatus,Employee_Code,DATE_FORMAT(LeaveFrom,'%Y-%m-%d') 'LeaveFrom',DATE_FORMAT(LeaveTo,'%Y-%m-%d') 'LeaveTo',IsOutOfStation,Address,PhoneNo,IsApproved,RecByName 'ApprovedBy1',AppByName 'ApprovedBy2',AppByName 'ApprovedBy3',Remark,now(),ForSession,LoadArrangement,HalfStatus,WorkDay,ReferenceNo 'EntryBy' from leaveentries_approval WHERE ReferenceNo=" + l.ReferenceNo + " and `Status`='Approved'";
                                ExecuteMe.DeleteInsertUpdate(q1, Connection.Salary.ToString());
                            }
                            {
                                q1 = "insert into leaveloadarrangement Select '" + max_entery_id.Rows[0][0].ToString() + "',Load_Date,Load_From,Load_To,Employee_Code,EntrrUpdateOn,Col_1,Col_2,Col_3 from leaveloadarrangement_approval where ReferenceNo= '" + l.ReferenceNo + "'";
                                ExecuteMe.DeleteInsertUpdate(q1, Connection.Salary.ToString());
                            }
                        }
                    }
                    //  PublicFunctions.SendLeaveActionMail(l.ReferenceNo);
                    return Ok("Leave Approved Successfully");

                }
                else
                {
                    return Ok("This Request Already Approved");
                }

            }

            if (l.call_for == "Reject_record")
            {
                string uptype = "";

                DataTable Cur = ExecuteMe.Select("Select `Status` from leaveentries_approval where Status='Pending' and ReferenceNo = " + l.ReferenceNo, Connection.Salary.ToString());
                if (Cur.Rows[0]["Status"].ToString() == "Pending")
                {
                    if (l.SequenceID == "1")
                    {
                        uptype = "RecStatus='Rejected',`Status`='Rejected',RecDoneOn=now(),RecDoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "'";
                    }

                    if (l.SequenceID == "2")
                    {
                        uptype = "AppStatus='Rejected',`Status`='Rejected',AppDoneOn=now(),AppDoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "'";
                    }

                    if (l.SequenceID == "3")
                    {
                        uptype = "RecStatus='Rejected',RecDoneOn=now(),RecDoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',AppStatus='Rejected',AppDoneOn=now(),AppDoneFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "',`Status`='Rejected'";
                    }

                    {
                        string query = "update leaveentries_approval set " + uptype + ",RejectionReason='" + l.RejectionReason.Trim().ToUpper() + "' where  ReferenceNo=" + l.ReferenceNo;
                        ExecuteMe.DeleteInsertUpdate(query, Connection.Salary.ToString());

                    }

                    //PublicFunctions.SendLeaveActionMail(TransactionID);
                    return Ok("Request Rejected Successfully");
                }
                else
                {
                    return Ok("Request Already Rejected");
                }
            }
            return Ok();
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/setupDropdown")]
        public HttpResponseMessage dropdown()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.getSectionAndSubject(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "setupDropdown", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/get_subject")]
        public HttpResponseMessage get_subject(get_section batch)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
            try
            {
                var result = EmployeeRepository.get_subject(identity.FindFirst("UserId").Value, batch.Batch_id);
                
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                    new ErrorLogApi("EmployeeApi", "get_subject", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/get_student")]

        public HttpResponseMessage get_student(get_section batch)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.get_student(batch.Batch_id);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "get_student", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        #region Club Registration
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/getClubRequestedStudent")]
        public HttpResponseMessage getClubRequestedStudent(getc g)
        {
            var identity = (ClaimsIdentity)User.Identity;

            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.getClubStudent(identity.FindFirst("UserId").Value, g.status);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "getClubRequestedStudent", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }
        

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/clubStudentApproval")]
        public HttpResponseMessage clubStudentApproval(clubStudentApproval cl)
        {
            var identity = (ClaimsIdentity)User.Identity;

            if (identity != null)
            {
                try
                {
                    string empid = identity.FindFirst("UserId").Value;
                    string emp_name = "";
                    DataTable dtSal = ExecuteMe.Select("SELECT first_name FROM salary_management.emp_master WHERE employee_code='"+empid+"'", "Salary");
                    if (dtSal.Rows.Count > 0)
                    {
                        emp_name = dtSal.Rows[0][0].ToString();
                    }
                    string empdetail = empid + "-" + emp_name + "-" + System.Web.HttpContext.Current.Request.UserHostAddress;
                    var result = EmployeeRepository.clubStudentApproveorReject(cl.univroll, empid, cl.clubName, empdetail,cl.Operation);
                    
                     return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "clubStudentApproval", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/getClubDetail")]
        public HttpResponseMessage getClubDetail()
        {
            var identity = (ClaimsIdentity)User.Identity;

            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.clubdetails(identity.FindFirst("UserId").Value);

                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "getClubDetail", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }
        
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/getClubStudentAttendanceDetails")]
        public HttpResponseMessage getClubStudentAttendanceDetails(getc g)
        {
            var identity = (ClaimsIdentity)User.Identity;

            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.ClubAttendance(g.club_name, g.status, g.date);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "getClubStudentAttendanceDetails", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }



        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/getStudentForAttendance")]
        public HttpResponseMessage getStudentForAttendance(getc g)
        {
            var identity = (ClaimsIdentity)User.Identity;

            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.getStudentForAttendance(identity.FindFirst("UserId").Value, g.club_name, g.date);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "getStudentForAttendance", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/Employee/updateClubAttendance")]
        public HttpResponseMessage updateClubAttendance(getc g)
        {
            var identity = (ClaimsIdentity)User.Identity;

            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.ClubAttendanceUpdate(g.club_name, g.type, g.roll, identity.FindFirst("UserId").Value, g.date);
                     return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "updateClubAttendance", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }
        #endregion

        [System.Web.Http.Route("api/Employee/UploadAdvertisementFile")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage UploadFiles()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.uploadFileForadvertisement(System.Web.HttpContext.Current.Request.Files[0], identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "UploadAdvertisementFile", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetAddvertisementEmployee")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage GetAddvertisementEmployee()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.GetEmpadcertismentDetail(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetAddvertisementEmployee", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/DeleteAdvertisement")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage DeleteAdvertisement(GetAddDetail gt)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.deleteAdvertisement(identity.FindFirst("UserId").Value, gt.TransactionID);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "DeleteAdvertisement", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [HttpGet]
        [Route("api/Employee/GetCourseHeadForAdvertisement")]
        public HttpResponseMessage getCourseHead(campusCode cc)
        {
            var identity = (ClaimsIdentity)User.Identity;
            // string altMsg = string.Empty;
            if (identity != null)
            {
                try
                {
                    var altMsg = EmployeeRepository.GetCourseHeadForAdvertisement(cc.CampusName, cc.AdmitType, cc.Semester);
                    return Request.CreateResponse(HttpStatusCode.OK, altMsg);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetCourseHeadForAdvertisement", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }
        [System.Web.Http.Route("api/Employee/UploadAdvertisement")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage UploadFilesdetail(SubmitAdvertisementDetail ed)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.adupload(ed, identity.FindFirst("UserId").Value, identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "UploadAdvertisement", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }



        #region for noticeYear
        [System.Web.Http.Route("api/Employee/GetStepForFirstyear")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage GetStepForFirstyear()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.Getstep();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetStepForFirstyear", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/insertNoticeForFirstYear")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage insertNoticeForFirstYear(NoticeInsertModel NIM)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var k = identity.Name;

                    var result = EmployeeRepository.insertNoticeForFirstYear(identity.FindFirst("UserId").Value, identity.Name, NIM.Type, NIM.courses, NIM.Message, NIM.video_link);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "insertNoticeForFirstYear", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetNoticeForFirstYear")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage GetNoticeForFirstYear()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var k = identity.Name;

                    var result = EmployeeRepository.GetNoticeForFirstYear(identity.FindFirst("UserId").Value, identity.Name);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "insertNoticeForFirstYear", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/DeleteFirstYearNotice")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage DeleteFirstYearNotice(NoticeInsertModel nm)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var k = identity.Name;

                    var result = EmployeeRepository.DeleteFirstYearNotice(identity.FindFirst("UserId").Value, identity.Name, nm.SendOn);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "insertNoticeForFirstYear", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        [System.Web.Http.Route("api/Employee/GetAddFilterDetail")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage GetAddFilterDetails(campusCode cc)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.addFilterDetail(cc.CampusName);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetAddFilterDetail", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        #endregion

        #region for car booking
        [System.Web.Http.Route("api/Employee/GetCarPageLoad")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage GetCarPageLoad()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var k = Request.RequestUri.ParseQueryString()["status"];
                    //var k = identity.Name;

                    var result = EmployeeRepository.GetCarPageLoad(identity.FindFirst("UserId").Value, k);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetCarPageLoad", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/SearchCar")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage SearchCar()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var DateFrom = Request.RequestUri.ParseQueryString()["From"];
                    var DateTo = Request.RequestUri.ParseQueryString()["To"];

                    //var k = identity.Name;

                    var result = EmployeeRepository.SearchCar(identity.FindFirst("UserId").Value, DateFrom, DateTo);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "SearchCar", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetCarDetailAndSharedetail")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage GetCarDetailAndSharedetail()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var DateFrom = Request.RequestUri.ParseQueryString()["From"];
                    var DateTo = Request.RequestUri.ParseQueryString()["To"];
                    var CarNo = Request.RequestUri.ParseQueryString()["CarNo"];

                    var result = EmployeeRepository.GetSharingOrOther(CarNo, DateFrom, DateTo);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetCarDetailAndSharedetail", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/SaveBooking")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage SaveCarBooking(SubmitCarDetailsModel Sm)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var DateFrom = Request.RequestUri.ParseQueryString()["From"];
                    var DateTo = Request.RequestUri.ParseQueryString()["To"];
                    var CarNo = Request.RequestUri.ParseQueryString()["CarNo"];
                    var result = EmployeeRepository.SaveBooking(identity.FindFirst("UserId").Value, Sm);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "SaveBooking", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        [System.Web.Http.Route("api/Employee/CancelBooking")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage CancelBooking()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var Cancellation = Request.RequestUri.ParseQueryString()["BookingId"];
                    var bookingid = Request.RequestUri.ParseQueryString()["Id"];
                    var result = EmployeeRepository.CancelBooking(identity.FindFirst("UserId").Value, bookingid, Cancellation);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "CancelBooking", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        #endregion

        [System.Web.Http.Route("api/Employee/GetAllModule")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage AttendanceApi(ForNewModule SubCode)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.GetAllModules(SubCode.SubjectCode);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetModuleAttendance", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetAllTopics")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage GetAllTopics(ForNewModule SubCode)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.GetAllTopics(SubCode.SubjectCode, SubCode.ChildId);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetAllTopics", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        [System.Web.Http.Route("api/Employee/GetLeaveAuth")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage GetLeaveAuth(LEmpDate lm)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.GetLeaveAuth(identity.FindFirst("UserId").Value, lm.Date123);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetLeaveAuth", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }

        #region visit
        [System.Web.Http.Route("api/Employee/GetVisiterDetails")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage getvisitDetails([FromBody] searchemployeeV get)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.GetVisitDetails(identity.FindFirst("UserId").Value, get);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetVisiterDetails", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetOtherDetails")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage OtherDetails()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.GetOther();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "Employee/GetOtherDetails", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetRelatedPersonValue")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage RelatedPerson([FromUri] string Name, string Type)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.DropDownService(Name, Type);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "Employee/GetRelatedPersonValue", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetDistrict")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage GetDist([FromUri] string Name)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.getDistrict(Name);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "Employee/GetDistrict", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetCountry")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage Getcountry([FromUri] string Name)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.getCountry(Name);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "Employee/GetCountry", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/SaveGateEntry")]
        [System.Web.Http.HttpPost]
        public async Task<HttpResponseMessage> SaveGateEntry([FromBody] visitor Name1)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = await EmployeeRepository.SaveVisitoeDetails(Name1);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "SaveGateEntry", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/CloseGateEntry")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage CloseEntry([FromBody] visitor Name1)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.CloseGatePassEntry(Name1.userid, Name1.username, Name1.gate, Name1.id);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "CloseGateEntry", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetNameNumber")]
        [System.Web.Http.HttpPost]
        public HttpResponseMessage NameNumber([FromUri] string nam)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.GetDropNumber(nam);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "Employee/GetNameNumber", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
        [System.Web.Http.Route("api/Employee/GetAllGets")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage GetNo()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {
                    var result = EmployeeRepository.GetGateDetails();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "Employee/GetAllGets", identity.FindFirst("UserId").Value, ex.ToString());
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
        [System.Web.Http.Route("api/Employee/UpdateTransport")]
        [System.Web.Http.HttpGet]
        public async Task<HttpResponseMessage> UpdateTransport(string accessKey)
        {
            //Key : CW7delyh8ESKpL8o9ZaIlv1opl1R4GjQUh1bAZRFyg=
            if (string.IsNullOrEmpty(accessKey))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Access Key cannot be null or empty");
            }
            else if (accessKey== "CW7delyh8ESKpL8o9ZaIlv1opl1R4GjQUh1bAZRFyg=")
            {
                var status=  await EmployeeRepository.PushTransportData();
                
                return Request.CreateResponse(HttpStatusCode.OK, status);
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Key is invalid,Please pass correct key");
            }

        }

        #region Get Otp
        [HttpPost]
        [Route("SendOtp")]
        [AllowAnonymous]
        public HttpResponseMessage SendOtp(ValidateData validateData)
        {
            var identity = (ClaimsIdentity)User.Identity;
            string altMsg = string.Empty;
            if (identity != null)
            {
                try
                {
                    string ValidUser = "";
                    if (validateData.UserType == "Student" || validateData.UserType == "Parent")
                    {
                        if (validateData.UserId.ToLower().Contains("gla") && validateData.UserId.Contains("-"))
                        {
                            ValidUser = StudentRepository.ValidateNewStudent(validateData.UserId).ErrorMessage;
                        }
                        else
                        {
                            ValidUser = StudentRepository.ValidateOldStudent(validateData.UserId).ErrorMessage;
                        }
                    }
                    else if (validateData.UserType == "Employee")
                    {
                        ValidUser = EmployeeRepository.ValidateEmp(validateData.UserId).ErrorMessage;
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Invalid User Type", ""));
                    }
                    if (ValidUser == "")
                    {
                        string msg = EmployeeRepository.SendLoginOTP(validateData.UserType == "Employee" ? "Employee" : "Student", validateData.UserId, validateData.UserType == "Parent" ? "P" : "S");
                        return Request.CreateResponse(HttpStatusCode.OK, new ApiResponse("Success", msg.Split('#')[0], Export.ToTitle(msg.Split('#')[1])));
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, new ApiResponse("Error", ValidUser, ""));
                    }

                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "SendLoginOtp", "", ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new ApiResponse("Error", "Token Expired", ""));
            }
        }
        public class ValidateData
        {
            public string UserId
            {
                get; set;
            }
            public string UserType
            {
                get; set;
            }
        }

        [HttpPost]
        [Route("CheckLoginOtp")]
        [AllowAnonymous]
        public HttpResponseMessage CheckOtpGenerateToken([System.Web.Http.FromBody] LoginOtp appro)
        {
            //   var identity = (ClaimsIdentity)User.Identity;
            string altMsg = string.Empty;
            // if (identity != null)
            {
                try
                {
                    altMsg = EmployeeRepository.ValidateLoginOtp(appro.UserId, appro.otp, appro.macId, appro.UserType);

                    if (altMsg == "Verified")
                    {
                        string Password = "";
                        if (appro.UserType == "Employee")
                        {
                            DataTable d = MyConnections.Select($"SELECT `Password` FROM salary_management.user_login WHERE Employee_Code='{appro.UserId}'");
                            if (d.Rows.Count > 0)
                            {
                                Password = Export.EncryptOrDecrypt(d.Rows[0][0].ToString());
                            }
                        }
                        else
                        {
                            if (appro.UserId.ToLower().Contains("gla") && appro.UserId.Contains("-"))
                            {
                                DataTable d = MyConnections.Select($"SELECT MyPassword FROM lms.student_master_temp WHERE Mode_GLAU_Rgno='{appro.UserId}'");
                                if (d.Rows.Count > 0)
                                {
                                    Password = d.Rows[0][0].ToString();
                                }
                                else
                                {
                                    d = MyConnections.Select($"SELECT MyPassword FROM lms.signup_student_master_temp WHERE Mode_GLAU_Rgno='{appro.UserId}'");
                                    if (d.Rows.Count > 0)
                                    {
                                        Password = d.Rows[0][0].ToString();
                                    }
                                }
                            }
                            else
                            {
                                DataTable d = MyConnections.Select($"SELECT `Password`,ParentPassword FROM gla_student_management.student_login WHERE User_ID='{appro.UserId}'");
                                if (d.Rows.Count > 0)
                                {
                                    if (appro.UserType == "Student")
                                    {
                                        Password = Export.EncryptOrDecrypt(d.Rows[0][0].ToString());
                                    }
                                    else
                                    {
                                        Password = Export.EncryptOrDecrypt(d.Rows[0][1].ToString());
                                    }
                                }
                            }
                        }

                        return Request.CreateResponse(HttpStatusCode.OK, new { altMsg, Password });
                    }

                    return Request.CreateResponse(HttpStatusCode.OK, altMsg);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "CheckLoginOtp", appro.UserId, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, new ApiResponse("Error", "Internal Server Error Occured", ex.StackTrace));
                }
            }

        }

        #endregion

        [System.Web.Http.Route("api/Employee/GetMentor")]
        [System.Web.Http.HttpGet]
        public HttpResponseMessage GetMentor()
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity != null)
            {
                try
                {

                    var result = EmployeeRepository.MentorMentor(identity.FindFirst("UserId").Value);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                catch (Exception ex)
                {
                    new ErrorLogApi("EmployeeApi", "GetMentor", identity.FindFirst("UserId").Value, ex.ToString());
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex);
                }
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, "Token Expired");
            }
        }
    }
}
