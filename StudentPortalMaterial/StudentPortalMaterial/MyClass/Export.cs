using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using StudentPortalMaterial.Models;
using System.Net.Mail;
using System.Net;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Net.NetworkInformation;
using System.Data.SqlClient;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Threading;
using StudentPortalMaterial.WebApi;
using DotNetIntegrationKit;
using DocumentFormat.OpenXml.Bibliography;
using Org.BouncyCastle.Asn1.Ocsp;
using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using MySqlX.XDevAPI;

namespace StudentPortalMaterial.MyClass
{
    public class Validator
    {
        public static bool ValidateName(string name)

        {
            Regex nameRegex = new Regex("^[a-zA-Z ]$");
            if (string.IsNullOrEmpty(name))
            {
                return nameRegex.IsMatch(name);
            }
            // Validate Name (only alphabets)

            return nameRegex.IsMatch(name);
        }

        public static bool ValidateContact(string contact)
        {
            Regex contactRegex = new Regex("^[1-9][0-9]{9}$");
            if (string.IsNullOrEmpty(contact))
            {
                return contactRegex.IsMatch(contact);
            }
            // Validate Contact (only digits)
            return contactRegex.IsMatch(contact);
        }

        public static bool ValidatePanNo(string panNo)
        {
            Regex panNoRegex = new Regex("^[A-Z]{5}[0-9]{4}[A-Z]{1}$");
            if (string.IsNullOrEmpty(panNo))
            {
                return panNoRegex.IsMatch(panNo);
            }
            // Validate PanNo (only alphabets and numeric digits, no special characters)
            return panNoRegex.IsMatch(panNo);
        }

        public static bool ValidateRegNo(string regNo)
        {
            Regex regNoRegex = new Regex("^GLA[0-9]{4}-S[0-9]{8}$");
            if (string.IsNullOrEmpty(regNo))
            {
                return regNoRegex.IsMatch(regNo);
            }
            else
            {
                // Validate RegNo (should start with  GLA2024-S30050053)
                return regNoRegex.IsMatch(regNo);
            }
        }

        public static bool ValidateRoll(string roll)
        {
            Regex rollRegex = new Regex("^[1-9][0-9]*$");
            if (string.IsNullOrEmpty(roll))
            {
                return rollRegex.IsMatch(roll);
            }
            else
            {
                if (roll.Length > 10)
                {
                    return false;
                }
                // Validate Roll (should start with '1' and contain only digits)
                return rollRegex.IsMatch(roll);
            }
        }

        public static bool ValidateAadharNo(string aadharNo)
        {
            // Define the Aadhar number regex (exactly 12 digits, should not start with '0' or '1')
            Regex aadharRegex = new Regex("^[2-9][0-9]{11}$");
            // 1. Check if the Aadhar number is null or empty
            if (string.IsNullOrEmpty(aadharNo))
            {
                return aadharRegex.IsMatch(aadharNo); // Invalid if Aadhar number is empty
            }
            // 2. Check if it matches the regex (12 digits and starting with 2-9)
            if (!aadharRegex.IsMatch(aadharNo))
            {
                return aadharRegex.IsMatch(aadharNo); // Invalid if it doesn't match the basic Aadhar number format
            }

            // 4. If all checks pass, return true (Aadhar number is valid)
            return aadharRegex.IsMatch(aadharNo);
        }
        public static bool ValidateDate(string date)
        {
            if (string.IsNullOrEmpty(date))
            {
                return false;
            }
            // Validate Date (dd/MM/yyyy format)
            DateTime parsedDate;
            return DateTime.TryParseExact(date, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out parsedDate);
        }

        public static bool ValidateStuid(string sid)
        {
            Regex rollRegex = new Regex("^[1-9][0-9]*$");
            if (string.IsNullOrEmpty(sid))
            {
                return rollRegex.IsMatch(sid);
            }
            else
            {
                if (sid.Length > 10)
                {
                    return false;
                }
                // Validate Roll (should start with '1' and contain only digits)
                return rollRegex.IsMatch(sid);
            }
        }

    }
    public class Export
    {

        public static string baseWebApiUrl = "https://glauniversity.in:8070";
        public static string Base64Encode(string plainText)
        {
            if (string.IsNullOrWhiteSpace(plainText))
            {
                return "";
            }

            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText))
            {
                return "";
            }

            byte[] base64EncodedBytes = Convert.FromBase64String(encryptedText);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public static TokenRequest getToken(string username, string password)
        {
            baseWebApiUrl = "";
            DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='Lead WebAPI Url'", "Student");
            if (dtUrl.Rows.Count > 0)
            {
                baseWebApiUrl = dtUrl.Rows[0]["Site"].ToString();
            }

            TokenRequest T = new TokenRequest();
            using (var clienttoken = new HttpClient())
            {
                string tokenLink = baseWebApiUrl + "/token";
                string urlParametersToken = "";
                clienttoken.BaseAddress = new Uri(tokenLink);
                clienttoken.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>>();
                postData.Add(new KeyValuePair<string, string>("username", username));
                postData.Add(new KeyValuePair<string, string>("password", password));
                postData.Add(new KeyValuePair<string, string>("grant_type", "password"));

                HttpResponseMessage responseToken = clienttoken.PostAsync(urlParametersToken, new FormUrlEncodedContent(postData)).Result;
                if (responseToken.IsSuccessStatusCode)
                {
                    var data = responseToken.Content.ReadAsStringAsync().Result;
                    Token TokenData = JsonConvert.DeserializeObject<Token>(data);
                    T.StatusCode = responseToken.StatusCode.ToString();
                    T.Message = responseToken.ReasonPhrase;
                    T.Token = TokenData;
                }
                else
                {
                    T.StatusCode = responseToken.StatusCode.ToString();
                    T.Message = responseToken.ReasonPhrase;
                }
            }
            return T;
        }
        public static PushLeadResponse pushLead(PushLead P, string token)
        {
            using (var clienttoken = new HttpClient())
            {
                string tokenLink = baseWebApiUrl + "/api/WebApi/pushLead";
                string urlParametersToken = "";
                clienttoken.BaseAddress = new Uri(tokenLink);
                clienttoken.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                clienttoken.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var content = new StringContent(JsonConvert.SerializeObject(P), Encoding.UTF8, "application/json");

                HttpResponseMessage responseToken = clienttoken.PostAsync(urlParametersToken, content).Result;
                if (responseToken.IsSuccessStatusCode)
                {
                    var data = responseToken.Content.ReadAsStringAsync().Result;
                    PushLeadResponse rt = JsonConvert.DeserializeObject<PushLeadResponse>(data);
                    return rt;
                }
                else
                {
                    PushLeadResponse rt = new PushLeadResponse();
                    rt.Response = responseToken.ReasonPhrase.ToString();
                    return rt;
                }
            }
        }

        public static string GetResultTableName(string Sem)
        {
            string tabname = "result_sem_iv_copy";
            switch (Sem)
            {
                case "I":
                case "II":
                    tabname = "result_sem_i_copy";
                    break;

                case "III":
                case "IV":
                    tabname = "result_sem_ii_copy";
                    break;

                case "V":
                case "VI":
                    tabname = "result_sem_iii_copy";
                    break;
                default: break;
            }
            return tabname;
        }


        public static List<MyMenu> GetMenu(string AdmitType)
        {

            HttpContext.Current.Session["KeepLogin"] = "Login";
            DataTable dt31 = HttpContext.Current.Session["Base"] as DataTable;
            string aturl = "";
            DataRow[] DRS = dt31.Select("Tag='BaseUrlAttendance'");
            if (DRS.Length > 0)
            {
                aturl = DRS[0]["Site"].ToString();
            }


            DataTable dtBarrier = ExecuteMe.Select("SELECT * FROM barriers", "Student");
            List<MyMenu> MM = new List<MyMenu>();
            if (AdmitType == "Old")
            {
                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 0, Icon = "", MenuOrder = 1, MainMenu = "", SubMenu = "", Url = "" });
                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 0, Icon = "", MenuOrder = 2, MainMenu = "", SubMenu = "", Url = "" });
                if (dtBarrier.Rows[0]["HostelBookingAllowCampusWise"].ToString().Length > 0 && dtBarrier.Rows[0]["HostelBookingAllowCampusWise"].ToString().Contains(HttpContext.Current.Session["Campus"].ToString().Split('#')[1]))
                {
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 0, Icon = "", MenuOrder = 3, MainMenu = "", SubMenu = "", Url = "" });

                    if (!IsOnlineCampus())
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Hostel Services", SubMenu = "", Url = "" });
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Mess Services", SubMenu = "", Url = "" });
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "Transport Services", SubMenu = "", Url = "" });
                    }
                }
                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 0, Icon = "", MenuOrder = 5, MainMenu = "", SubMenu = "", Url = "" });
                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Help", MyLevel = 0, Icon = "", MenuOrder = 6, MainMenu = "", SubMenu = "", Url = "" });
                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Placement", MyLevel = 0, Icon = "", MenuOrder = 4, MainMenu = "", SubMenu = "", Url = "" });


                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Help", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Help Desk", SubMenu = "", Url = "/Home/HelpDesk" });
                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Help", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Videos", SubMenu = "", Url = "/MyAccount/HelpVideo" });
                //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Help", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "PREP Paper", SubMenu = "", Url = "/MyAccount/ComingSoon" });
                //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Help", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Competitive Exam Paper", SubMenu = "", Url = "/MyAccount/ComingSoon" });
                string[] spltextra = HttpContext.Current.Session["Details"].ToString().Split('#');
                if (Export.BarrierStatus("StudentHome") == true)
                {
                    if (!IsOnlineCampus())
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Dashboard", SubMenu = "", Url = "/Home/Index" });
                    }
                    else
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Dashboard", SubMenu = "", Url = "/Home/IndexOnline" });
                    }
                }
                else
                {
                    if (!IsOnlineCampus())
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Dashboard", SubMenu = "", Url = "/Home/Index" });
                    }
                    else
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Dashboard", SubMenu = "", Url = "/Home/IndexOnline" });
                    }
                }

                //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Covid-19 Details", SubMenu = "", Url = "/Home/Covid" });
                if (spltextra[2].ToString() != "PO" && !IsOnlineCampus())
                {
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 9, MainMenu = "Main Account", SubMenu = "Grievance", Url = "/MyAccount/Grievance" });
                }

                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Fee Details", SubMenu = "", Url = "" });
                if (!IsOnlineCampus())
                {
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Value Added Course", SubMenu = "", Url = "/Home/ValueAddedCourse" });
                }

                DataTable dt = ExecuteMe.Select("select * from prepfeedbacktypes", "Student");
                {
                    if (dt.Rows.Count > 0)
                    {

                        //if ((dt.Rows[0]["OnlineClass"].ToString() == "Yes" && spltextra[2].ToString() != "PO"))
                        //{
                        //    string vf2 = Export.VerifyOnlineClass(HttpContext.Current.Session["Student_ID"].ToString());
                        //    if (vf2 != "")
                        //    {
                        //        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Online Class", SubMenu = "", Url = "/MyAccount/OnlineClass" });
                        //    }
                        //}

                        if (spltextra[2].ToString() != "PO" && IsInEmmersion() == true)
                        {
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Immersion", SubMenu = "", Url = "" });
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Immersion", SubMenu = "Online Class", Url = "/MyAccount/PREPOnlineClass" });
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Immersion", SubMenu = "Lecture Feedback", Url = "/MyAccount/PREPLectureFeedback" });

                            }
                        }

                        if (!IsOnlineCampus() && dt.Rows[0]["ExtraFeedback"].ToString() == "Yes")
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Feedback Panel", SubMenu = "", Url = "/MyAccount/MyFeedback?Type=" + Export.Encrypt("Questionnaire") });
                        }
                        if (!IsOnlineCampus() && spltextra[2].ToString() != "PO" && dt.Rows[0]["TrainingInternship"].ToString() == "Yes")
                        {
                            if (IsEarlyJoining(HttpContext.Current.Session["Student_RNO"].ToString()) == false)
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 9, MainMenu = "Main Account", SubMenu = "Training/Internship", Url = "/Home/SummerTraning" });
                            }
                        }
                        if (!IsOnlineCampus())
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 10, MainMenu = "GLAMS Notification", SubMenu = "", Url = "/MyAccount/GlamBlock?direct=Yes" });
                        }

                        if (!IsOnlineCampus() && (dt.Rows[0]["OldHostelAllotment"].ToString() == "Yes" && spltextra[2].ToString() != "PO"))
                        {
                            DataTable dtH = ExecuteMe.Select("SELECT * FROM hostel.hostelmaster where regno='" + HttpContext.Current.Session["Student_RNO"].ToString() + "' AND `session`=(SELECT PrevSession FROM hostel.current_session)", "Hostel");
                            if (dtH.Rows.Count > 0 || dt.Rows[0]["DayScholarHostelAllotment"].ToString() == "Yes")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 0, MainMenu = "Book My Hostel", SubMenu = "", Url = "/Hostel/Booking" });
                            }
                        }
                        string hostelDataTransferSession = GetHostelSession(HostelSessionType.DataTransferSession);

                        if (!IsOnlineCampus() && CheckHosteler(HttpContext.Current.Session["Student_RNO"].ToString(), hostelDataTransferSession))
                        {
                            if (dt.Rows[0]["HostelLeave"].ToString() == "Yes" && spltextra[2].ToString() != "PO")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Hostel Services", SubMenu = "Leave/Outing", Url = "/Hostel/LeaveOutingRequest" });
                            }
                            //if (dt.Rows[0]["HostelRegister"].ToString() == "Yes" && spltextra[2].ToString() != "PO" && Export.HostelRegistrationStatus(HttpContext.Current.Session["Student_RNO"].ToString()))
                            //{
                            //    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Hostel Services", SubMenu = "Hostel Registration", Url = "/Home/HostelRegistration" });
                            //}

                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Hostel Services", SubMenu = "Hostel Attendance", Url = "/Hostel/HostelAttendance" });

                            if (dt.Rows[0]["MessAccount"].ToString() == "Yes" && spltextra[2].ToString() != "PO")
                            {
                                DataTable dt11 = ExecuteMe.Select("Select * from fee_management.bills where Student_ID='" + HttpContext.Current.Session["Student_ID"].ToString() + "' And AppOn is NOT NULL ", "Attendance");
                                if (dt11.Rows.Count > 0)
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Mess Services", SubMenu = "Mess Account", Url = "/MyAccount/MessAccount" });
                                }
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Mess Services", SubMenu = "Mess Menu", Url = "/Hostel/MessMenu" });
                            }

                            if (!IsOnlineCampus())
                            {
                                DataTable dtCheck = ExecuteMe.Select("SELECT `Status` FROM hostelmaster WHERE regno='" + HttpContext.Current.Session["Student_RNO"] + "' AND `Status` IN('Booked','Reported') AND `session`='" + hostelDataTransferSession + "' ", "HostelR");
                                if (dtCheck.Rows.Count > 0)
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 0, MainMenu = "Hostel Registration", SubMenu = "", Url = "/Hostel/HostelRegistration" });
                                }
                            }
                            if (!IsOnlineCampus())
                            {
                                DataTable dtCheck = ExecuteMe.Select("SELECT `Status` FROM hostelmaster WHERE regno='" + HttpContext.Current.Session["Student_RNO"] + "' AND `Status` IN('Booked','Reported') AND `session`=(SELECT CurSession FROM hostel.current_session) ", "Hostel");
                                if (dtCheck.Rows.Count > 0)
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 0, MainMenu = "Hostel Exchange", SubMenu = "", Url = "/Hostel/HostelExchange" });
                                }
                            }
                        }
                        else
                        {
                            //if (dt.Rows[0]["BusAllotment"].ToString() == "Yes" && spltextra[2].ToString() != "PO")
                            //{
                            //    if (EnableBusService() == true)
                            //    {
                            //        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel/Mess/Transport", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Transport Services", SubMenu = "Transport Booking", Url = "/Transport/Booking" });
                            //    }
                            //}
                        }



                        if (dt.Rows[0]["AllowStudentChallan"].ToString() == "Yes")
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Fee Details", SubMenu = "Pay My Fee", Url = "/FeeSubmit/FeeSubmit" });
                        }
                        if (!IsOnlineCampus() && spltextra[2].ToString() != "PO")
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Fee Details", SubMenu = "Fee Source", Url = "/Home/FeeSource" });
                        }
                        if (IsOnlineCampus() && spltextra[2].ToString() != "PO")
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Fee Details", SubMenu = "Fee Receipts", Url = "/Home/FeeReciepts" });
                        }


                        if (!IsOnlineCampus())
                        {
                            DataTable dtPhd = ExecuteMe.Select("SELECT Nature_Prog FROM student_master WHERE Student_ID='" + HttpContext.Current.Session["Student_ID"].ToString() + "' AND Course='Ph.D.'", "Student");
                            if (dtPhd.Rows.Count > 0)
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Research Scholar", SubMenu = "", Url = "" });
                                DataTable dtIsResearc = ExecuteMe.Select($"SELECT * FROM research_scholar.user_login WHERE Employee_Code='RES{HttpContext.Current.Session["Student_ID"].ToString()}'  AND `Status`='Activated'", "Student");
                                if (dtPhd.Rows[0][0].ToString() == "Full Time" || dtIsResearc.Rows.Count > 0)
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Research Scholar", SubMenu = "Stipend Request", Url = "/MyAccount/PHDScholarProgress" });
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Research Scholar", SubMenu = "Attendance", Url = "/MyAccount/PHDAttendance" });
                                }
                                //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Research Scholar", SubMenu = "Course Work Marksheet", Url = "/MyAccount/PHDUploadMarksheet" });
                            }
                        }

                        if ((dt.Rows[0]["Registration"].ToString() == "Yes" || dt.Rows[0]["OtherRegister"].ToString() == "Yes") && spltextra[2].ToString() != "PO" && !IsOnlineCampus())
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Registration", SubMenu = "", Url = "" });
                            //if (dt.Rows[0]["OtherRegister"].ToString() == "Yes")
                            //{
                            //    if (Export.BarrierStatus("OtherRegister"))
                            //    {
                            //        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Registration", SubMenu = "Certificate Registration", Url = "/Home/ValidedStudentPage?Type=" + EncryptOrDecrypt("ServiceOtherRegistrationService") });
                            //    }
                            //}
                            if (dt.Rows[0]["Registration"].ToString() == "Yes")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Registration", SubMenu = "Academic Registration", Url = "/Home/ValidedStudentPage?Type=" + Export.EncryptWithoutHour("ServiceMyRegistrationService") });

                                MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "Registration", SubMenu = "Registration Receipt", Url = "/ASP/RegistrationReceipt.aspx?MyKey=" + Export.Encrypt(HttpContext.Current.Session["Student_ID"].ToString() + "#" + HttpContext.Current.Session["Student_RNO"].ToString()) });
                            }
                        }

                        if (true || dt.Rows[0]["StudentQuizLogin"].ToString() == "Yes" || dt.Rows[0]["CreateResume"].ToString() == "Yes" || dt.Rows[0]["Hierarchy"].ToString() == "Yes" || dt.Rows[0]["LeaveApply"].ToString() == "Yes" || dt.Rows[0]["BranchChange"].ToString() == "Yes" || dt.Rows[0]["Attendance"].ToString() == "Yes" || dt.Rows[0]["TimeTable"].ToString() == "Yes")
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "", Url = "" });
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "My Profile", Url = "/MyAccount/MyProfile" });
                            }
                            if (dt.Rows[0]["StudentQuizLogin"].ToString() == "Yes" && spltextra[2].ToString() != "PO")
                            {
                                string respo = "Neg";
                                string resultUrl = CheckExamAndReturn(out respo);
                                if (respo == "Ok")
                                {
                                    MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Academic Online Quiz", Url = resultUrl });
                                }
                            }
                            if (dt.Rows[0]["CreateResume"].ToString() == "Yes" && !IsOnlineCampus())
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Update Resume", Url = "/MyAccount/My_Resume" });
                            }
                            if (!IsOnlineCampus() && dt.Rows[0]["Hierarchy"].ToString() == "Yes" && spltextra[2].ToString() != "PO")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "My Hierarchy", Url = "/MyAccount/Hierarchy" });
                            }
                            if (dt.Rows[0]["TimeTable"].ToString() == "Yes" && spltextra[2].ToString() != "PO" && !IsOnlineCampus())
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Time Table", Url = "/MyAccount/MyTimeTable" });
                            }
                            if (!IsOnlineCampus() && dt.Rows[0]["LeaveApply"].ToString() == "Yes" && spltextra[2].ToString() != "PO")
                            {
                                if (Export.EnableLeaveService(HttpContext.Current.Session["Student_RNO"].ToString()))
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Leave Request", Url = "/LeaveRequest/Index" });
                                }
                            }
                            if (dt.Rows[0]["Attendance"].ToString() == "Yes")
                            {
                                MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Profile Print", Url = aturl + "/studentinformation.aspx?RefID=" + Export.Encrypt(HttpContext.Current.Session["Student_ID"].ToString()) });
                            }
                            if (!IsOnlineCampus() && dt.Rows[0]["BranchChange"].ToString() == "Yes" && spltextra[2].ToString() != "PO")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Branch Change", Url = "/MyAccount/BranchChange" });
                            }
                        }

                        string vf = Export.VerifyCBCSStatus(HttpContext.Current.Session["Student_ID"].ToString());
                        if (!IsOnlineCampus() && vf != "")
                        {
                            MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "CBCS Choice", Url = vf });
                        }

                        if (!IsOnlineCampus() && dt.Rows[0]["Exam"].ToString() == "Yes" && dt.Rows[0]["ShowCBCSStatus"].ToString() == "Yes")
                        {
                            vf = Export.IsCBCSStudent(HttpContext.Current.Session["Student_ID"].ToString());
                            if (vf != "")
                            {
                                MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "CBCS Status", Url = vf });
                            }
                        }
                        if (!IsOnlineCampus() && dt.Rows[0]["Exam"].ToString() == "Yes" && CheckCbcsStudent() == true)
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Course Summary", Url = "/MyAccount/CourseSummery" });
                        }
                        if (spltextra[2].ToString() != "PO")
                        {
                            if (!IsOnlineCampus())
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Industrial Training", Url = "/Home/IndustrialTraining" });
                            }
                            //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Syllabus", Url = "/MyAccount/Syllabus" });
                            if (!IsOnlineCampus())
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "External Visit", Url = "/MyAccount/ExternalVisit" });
                            }
                        }

                        //string videourl = HttpContext.Current.Session["Student_RNO"].ToString().ToUpper() + "#" + HttpContext.Current.Session["Student_Name"].ToString().ToUpper() + "#Student#Department#videoframe#StudentPortal";
                        //MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Help Video", Url = "http://hostel.glauniversity.in:83//youtube/TechnicalHelp?RefNo=" + Export.Encrypt(videourl) });

                        if (!IsOnlineCampus())
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Add Other State Address", Url = "/Home/GetOtherStateAddress" });
                        }

                        if (spltextra[2].ToString() != "PO")
                        {
                            if (!IsOnlineCampus())
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Policies", SubMenu = "", Url = "/Home/Policy" });
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "My Advisor", SubMenu = "", Url = "" });
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "My Advisor", SubMenu = "My Class Advisor", Url = "/MyAccount/MyAdvisor?MyPass=" + Export.Encrypt("ClassAdvisor") });
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "My Advisor", SubMenu = "My Faculty Advisor", Url = "/MyAccount/MyAdvisor?MyPass=" + Export.Encrypt("FacultyAdvisor") });
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "My Advisor", SubMenu = "Communication", Url = "/MyAccount/AdvisorCommunication" });
                            }
                        }


                        if ((dt.Rows[0]["LectureFeedback"].ToString() == "Yes" || dt.Rows[0]["UniversityFeedBack"].ToString() == "Yes" || dt.Rows[0]["SubjectFeedback"].ToString() == "Yes" || dt.Rows[0]["SubjectFeedbackLastSem"].ToString() == "Yes" || dt.Rows[0]["ExtraFeedback"].ToString() == "Yes") && spltextra[2].ToString() != "PO")
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Academic Feedbacks", SubMenu = "", Url = "" });
                            //if (dt.Rows[0]["LectureFeedback"].ToString() == "Yes")
                            //{
                            //    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Academic Feedbacks", SubMenu = "Lecture Feedback", Url = "/MyAccount/LectureFeedback" });
                            //}
                            if (dt.Rows[0]["SubjectFeedback"].ToString() == "Yes" && OpenFeedback(spltextra[3], spltextra[2], "Subjects"))
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Academic Feedbacks", SubMenu = "Subject Feedback", Url = "/MyAccount/MyFeedback?Type=" + Export.Encrypt("Subjects") });
                            }
                            if (dt.Rows[0]["SubjectFeedbackLastSem"].ToString() == "Yes" && OpenFeedback(spltextra[3], spltextra[2], "Previous Semester Subjects"))
                            {
                                string q = "SELECT * from feedbackpendinglast where FinalStatus='Active' And StudentID=" + HttpContext.Current.Session["Student_ID"] + " And `Status`='N'";
                                DataTable dt2 = ExecuteMe.Select(q, "Attendance");
                                if (dt2.Rows.Count > 0)
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Academic Feedbacks", SubMenu = "Subject Feedback (Prev. Sem)", Url = "/MyAccount/MyFeedback?Type=" + Export.Encrypt("Previous Semester Subjects") });
                                    HttpContext.Current.Session["Feedback"] = "LastSem";
                                }
                            }

                            //if (dt.Rows[0]["UniversityFeedBack"].ToString() == "Yes")
                            //{
                            //    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Academic Feedbacks", SubMenu = "University Feedback", Url = "/MyAccount/UniversityFeedBack" });
                            //}
                        }

                        if (!IsOnlineCampus() && (dt.Rows[0]["PrepQuiz"].ToString() == "Yes" || dt.Rows[0]["EmersionFeedBack"].ToString() == "Yes") && spltextra[2].ToString() != "PO")
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Prep/Immersion Account", SubMenu = "", Url = "" });
                            if (dt.Rows[0]["PrepQuiz"].ToString() == "Yes")
                            {
                                MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Prep/Immersion Account", SubMenu = "Prep Online Quiz", Url = "/Home/PrepQuiz" });
                            }
                            if ((dt.Rows[0]["EmersionFeedBack"].ToString() == "Yes") && spltextra[2].ToString() != "PO")
                            {
                                if (getemersionstatus())
                                {
                                    MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Prep/Immersion Account", SubMenu = "Immersion Class Feedback", Url = "/Home/EmerFeedback" });
                                }
                            }
                        }

                        //if (!IsOnlineCampus() &&  CheckFinalYear())
                        //{
                        //    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Project", SubMenu = "", Url = "" });
                        //    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Academic", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Project", SubMenu = "Major Project", Url = "/Home/MajorProject" });
                        //}


                        if (dt.Rows[0]["Exam"].ToString() == "Yes")
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "View Result", SubMenu = "", Url = "/MyAccount/MyResult" });

                            //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Odd Sem Grade", SubMenu = "", Url = "/MyAccount/OddSemResult" });


                            //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Summer Registration", SubMenu = "", Url = "/MyAccount/ComingSoon" });
                            if (CheckResultType(HttpContext.Current.Session["Details"].ToString().Split('#')[3]) == "CPI" && spltextra[2].ToString() != "PO" && !IsOnlineCampus())
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "CPI Calculator", SubMenu = "", Url = "/MyAccount/CPICalculator" });
                            }
                            MM.Add(new MyMenu { PopUpType = "Blank", IsPopUp = true, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Online Exam", SubMenu = "", Url = "https://exam.glauniversity.in/home?RollNo=" + EncryptWithKey(HttpContext.Current.Session["Student_RNO"].ToString(), "OnlineExam103") + "&RFrom=" + EncryptWithKey("From:8085", "OnlineExam103") });
                        }

                        if ((dt.Rows[0]["SummerTheoryRegistration"].ToString() == "Yes" || dt.Rows[0]["SummerPracticalRegistration"].ToString() == "Yes" || dt.Rows[0]["SpecialSemTheory"].ToString() == "Yes" || dt.Rows[0]["SpecialSemPractical"].ToString() == "Yes"))//&& spltextra[2].ToString() != "PO"
                        {
                            bool intheory = false;
                            if (dt.Rows[0]["SummerTheoryRegistration"].ToString() == "Yes")
                            {
                                string title = "";
                                string url = "";
                                bool ret = SummerEnable("Summer", "Theory", out url, out title);

                                if (ret)
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = title != "" ? title : "Summer Registration", SubMenu = "", Url = "" });
                                    intheory = true;
                                    MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Exam", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = title != "" ? title : "Summer Registration", SubMenu = "Theory", Url = url });
                                }
                            }
                            if (dt.Rows[0]["SummerPracticalRegistration"].ToString() == "Yes")
                            {
                                string title = "";
                                string url = "";
                                bool ret = SummerEnable("Summer", "Practical", out url, out title);

                                if (ret)
                                {
                                    if (intheory == false) MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = title != "" ? title : "Summer Registration", SubMenu = "", Url = "" });
                                    MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Exam", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = title != "" ? title : "Summer Registration", SubMenu = "Practical", Url = url });
                                }
                            }


                            if (dt.Rows[0]["SpecialSemTheory"].ToString() == "Yes")
                            {
                                string title = "";
                                string url = "";
                                bool ret = SummerEnable("Special Semester", "Theory", out url, out title);

                                if (ret)
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = title != "" ? title : "Summer Registration", SubMenu = "", Url = "" });
                                    intheory = true;
                                    MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Exam", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = title != "" ? title : "Summer Registration", SubMenu = "Theory", Url = url });
                                }
                            }
                            if (dt.Rows[0]["SpecialSemPractical"].ToString() == "Yes")
                            {
                                string title = "";
                                string url = "";
                                bool ret = SummerEnable("Special Semester", "Practical", out url, out title);

                                if (ret)
                                {
                                    if (intheory == false) MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = title != "" ? title : "Summer Registration", SubMenu = "", Url = "" });
                                    MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Exam", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = title != "" ? title : "Summer Registration", SubMenu = "Practical", Url = url });
                                }
                            }
                        }
                        if (!IsOnlineCampus())
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Exam", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "Achievements", SubMenu = "", Url = "/Home/OtherExam" });
                        }


                        if (dt.Rows[0]["FaceRegister"].ToString() == "Yes" || dt.Rows[0]["SearchEmployee"].ToString() == "Yes" || dt.Rows[0]["LibraryAccount"].ToString() == "Yes" || dt.Rows[0]["Notices"].ToString() == "Yes" || dt.Rows[0]["Counsel"].ToString() == "Yes" || dt.Rows[0]["EventCalendar"].ToString() == "Yes" || dt.Rows[0]["BookMeeting"].ToString() == "Yes" || dt.Rows[0]["ClubRegistration"].ToString() == "Yes")
                        {
                            if (dt.Rows[0]["FaceRegister"].ToString() == "Yes" && spltextra[2].ToString() != "PO")
                            {
                                string baseurl = AllowForFaceRegister(HttpContext.Current.Session["Student_ID"].ToString(), HttpContext.Current.Session["Details"].ToString().Split('#')[2]);
                                if (baseurl != "")
                                {
                                    MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 6, MainMenu = "Face Registration", SubMenu = "", Url = baseurl });
                                }
                            }


                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Service Request", SubMenu = "", Url = "/MyAccount/FormRequest" });
                            if (!IsOnlineCampus() && spltextra[2].ToString() != "PO")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Club Registration", SubMenu = "", Url = "/Home/ClubRegDescriptionPage" });
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Sports Facilities", SubMenu = "", Url = "/Hostel/SportIssueIndent" });
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Subject Material", SubMenu = "", Url = "/MyAccount/ExtraSubjectMaterila" });
                            }

                            if (!IsOnlineCampus() && dt.Rows[0]["SearchEmployee"].ToString() == "Yes")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Search Faculty", SubMenu = "", Url = "/Home/SerachEmployee" });
                            }
                            if (dt.Rows[0]["Notices"].ToString() == "Yes" && !IsOnlineCampus())
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Notice Corner", SubMenu = "", Url = "/MyAccount/Notice" });
                            }
                            if (!IsOnlineCampus())
                            {
                                //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Placement", SubMenu = "", Url = "" });

                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Placement", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "My Drive", SubMenu = "", Url = "/Home/Placement" });
                                MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Placement", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Drive Questions", SubMenu = "", Url = "https://glauniversity.in:8105/Questions_Explorer.aspx?RefID=" + Export.Encrypt(HttpContext.Current.Session["Student_ID"].ToString()) });
                                if (EarlyJoining())
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Placement", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Early Joining", SubMenu = "", Url = "/Home/EarlyJoining" });
                                }
                                if (OfferLetter())
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Placement", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Upload Offer Letter", SubMenu = "", Url = "/Home/OfferLetter" });
                                }
                                if (GetSelectedCompany().Rows.Count > 1)
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Placement", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Joining Preference", SubMenu = "", Url = "/Home/JoiningPreference" });
                                }
                                if (spltextra[2].ToString() != "PO")
                                {
                                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Placement", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Placement Notification", SubMenu = "", Url = "/MyAccount/PlacementNotification" });
                                }
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Placement", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "PREP Report", SubMenu = "", Url = "/Home/Prep" });
                            }



                            bool meet = Export.BookingAllowedorNot("Student");

                            if (!IsOnlineCampus() && dt.Rows[0]["ClubRegistration"].ToString() == "Yes" && spltextra[2].ToString() != "PO")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "Club Registration", SubMenu = "", Url = "/MyAccount/ClubRegistration?direct=Yes" });
                            }

                            if (!IsOnlineCampus() && meet == true && spltextra[2].ToString() != "PO")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Book Meeting", SubMenu = "", Url = "/MyAccount/BookMeeting" });
                            }
                            meet = Export.BarrierStatus("Counsel");

                            if (!IsOnlineCampus() && meet == true && spltextra[2].ToString() != "PO")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 5, MainMenu = "Counselling", SubMenu = "", Url = "/MyAccount/Counselling" });
                            }

                            meet = Export.BarrierStatus("EventCalendar");

                            if (meet == true && !IsOnlineCampus())
                            {
                                string baseurl = "";
                                DataRow[] DR = dt31.Select("Tag = 'Event Calendar'");
                                if (DR.Length > 0)
                                {
                                    baseurl = DR[0][1].ToString();
                                    baseurl = baseurl + Export.Encrypt(HttpContext.Current.Session["Student_ID"].ToString() + "@StuCalendar");
                                    MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 6, MainMenu = "Event Calendar", SubMenu = "", Url = baseurl });
                                }
                            }

                            if (!IsOnlineCampus() && CheckScholarship(spltextra[2].ToString()) == true && spltextra[2].ToString() != "PO")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 5, MainMenu = "Scholarship", SubMenu = "", Url = "/Home/Scholarship" });
                            }

                            if (!IsOnlineCampus() && dt.Rows[0]["LibraryAccount"].ToString() == "Yes")
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Library Account", SubMenu = "", Url = "" });
                                DataRow[] DR = dt31.Select("Tag = 'BaseUrlLibrary'");
                                if (DR.Length > 0)
                                {
                                    MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Other", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Library Account", SubMenu = "Search In Library", Url = DR[0][1].ToString() });
                                }
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Library Account", SubMenu = "My Transaction", Url = "/MyAccount/LibraryAccount" });

                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Other", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "Library Account", SubMenu = "Book Recommendation", Url = "/MyAccount/ComingSoon" });
                            }
                        }
                    }
                }
            }
            else
            {
                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 0, Icon = "", MenuOrder = 0, MainMenu = "", SubMenu = "", Url = "" });
                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "Admission Activity", SubMenu = "", Url = "" });
                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Admission Activity", SubMenu = "Update Details/Payment", Url = "/NewAdmission/SinglePageStep2" });

                if (HttpContext.Current.Session["New_Student_ID"].ToString() != "")
                {
                    DataTable dt = ExecuteMe.Select("select * from prepfeedbacktypes", "Student");

                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Dashboard", SubMenu = "", Url = "" });
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Dashboard", SubMenu = "My Dashboard", Url = "/NewAdmission/Dashboard" });
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Dashboard", SubMenu = "No Dues Panel", Url = "/NewAdmission/NoDues" });
                    //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Covid-19 Details", SubMenu = "", Url = "/Home/Covid" });

                    if (!IsOnlineCampus())
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Registration", SubMenu = "", Url = "" });
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Registration", SubMenu = "Academic Registration", Url = "/NewAdmission/RegisterMe" });
                        MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Registration", SubMenu = "Registration Receipt", Url = "/ASP/RegistrationReceipt.aspx?MyKey=" + Export.Encrypt(HttpContext.Current.Session["New_Student_ID"].ToString() + "#" + HttpContext.Current.Session["Student_RNO"].ToString()) });
                    }
                    if (dtBarrier.Rows[0]["EnableAdmissionWithdwan"].ToString().ToUpper() == "YES")
                    {
                        MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Admission Activity", SubMenu = "Admission Withdraw", Url = "/ASP/AdmissionWithdraw.aspx?RefNo=" + Export.EncryptWithoutHour(HttpContext.Current.Session["New_Student_ID"].ToString()) + "&RequestBy=Self" });
                    }

                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "Admission Activity", SubMenu = "Upload Documents", Url = "/NewAdmission/UploadDocument" });
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Admission Activity", SubMenu = "How You Know Us ?", Url = "/NewAdmission/KnowUs" });

                    if (!IsOnlineCampus())
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Admission Activity", SubMenu = "Fee Source", Url = "/Home/FeeSource" });
                    }

                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 5, MainMenu = "My Account", SubMenu = "", Url = "" });

                    if (!IsOnlineCampus())
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "My Account", SubMenu = "My Hierarchy", Url = "/MyAccount/Hierarchy" });
                    }

                    //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "My Account", SubMenu = "Syllabus", Url = "/MyAccount/Syllabus" });
                    //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "My Account", SubMenu = "Online Classes", Url = "/MyAccount/OnlineClass" });

                    if (!IsOnlineCampus())
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "My Account", SubMenu = "Scholarship", Url = "/Home/Scholarship" });
                    }
                    //MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "My Account", SubMenu = "My Attendance", Url = "/NewAdmission/SinglePageStep2" });
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "My Account", SubMenu = "My Time Table", Url = "/MyAccount/MyTimeTable" });

                    if (!IsOnlineCampus())
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 3, MainMenu = "My Account", SubMenu = "My Library Account", Url = "/MyAccount/LibraryAccount" });
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 9, MainMenu = "My Account", SubMenu = "Grievance", Url = "/MyAccount/Grievance" });
                    }

                    if (dt.Rows[0]["Attendance"].ToString() == "Yes")
                    {
                        MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Main Account", SubMenu = "Profile Print", Url = aturl + "/studentinformation.aspx?RefID=" + Export.Encrypt(HttpContext.Current.Session["New_Student_ID"].ToString()) });
                    }
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 5, MainMenu = "My Advisor", SubMenu = "", Url = "" });
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "My Advisor", SubMenu = "My Class Advisor", Url = "/MyAccount/MyAdvisor?MyPass=" + Export.Encrypt("ClassAdvisor") });
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "My Advisor", SubMenu = "My Faculty Advisor", Url = "/MyAccount/MyAdvisor?MyPass=" + Export.Encrypt("FacultyAdvisor") });
                    if (!IsOnlineCampus())
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 10, MainMenu = "GLAMS Notification", SubMenu = "", Url = "/MyAccount/GlamBlock?direct=Yes" });
                    }

                    if (!IsOnlineCampus() && dt.Rows[0]["SearchEmployee"].ToString() == "Yes")
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 6, MainMenu = "Search Faculty", SubMenu = "", Url = "/Home/SerachEmployee" });
                    }
                    if (!IsOnlineCampus())
                    {
                        DataTable dtPhd = ExecuteMe.Select("SELECT * FROM research_scholar.emp_master WHERE employee_code='" + "RES" + HttpContext.Current.Session["New_Student_ID"] + "'", "Student");
                        if (dtPhd.Rows.Count > 0)
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Research Scholar", SubMenu = "", Url = "" });
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Research Scholar", SubMenu = "Stipend Request", Url = "/MyAccount/PHDScholarProgress" });
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Research Scholar", SubMenu = "Attendance", Url = "/MyAccount/PHDAttendance" });
                        }
                    }

                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Help", MyLevel = 0, Icon = "", MenuOrder = 6, MainMenu = "", SubMenu = "", Url = "" });
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Help", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Help Desk", SubMenu = "", Url = "/Home/HelpDesk" });
                    MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Help", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Videos", SubMenu = "", Url = "/MyAccount/HelpVideo" });

                    string baseurl = "";
                    DataRow[] DR = dt31.Select("Tag = 'Event Calendar'");
                    if (!IsOnlineCampus() && DR.Length > 0)
                    {
                        baseurl = DR[0][1].ToString();
                        baseurl = baseurl + Export.Encrypt(HttpContext.Current.Session["Student_ID"].ToString() + "@StuCalendar");
                        MM.Add(new MyMenu { PopUpType = "Same", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "My Account", SubMenu = "Event Calendar", Url = baseurl });
                    }
                    //MM.Add(new MyMenu { PopUpType = "", IsPopUp = true, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Fun Quize", SubMenu = "", Url = "/NewAdmission/EducationalSignUp" }); 
                    if (!IsOnlineCampus() && dtBarrier.Rows[0]["HostelBookingAllowCampusWise"].ToString().Length > 0 && dtBarrier.Rows[0]["HostelBookingAllowCampusWise"].ToString().Contains(HttpContext.Current.Session["Campus"].ToString().Split('#')[1]))
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel", MyLevel = 0, Icon = "", MenuOrder = 0, MainMenu = "", SubMenu = "", Url = "" });
                        if (Export.NewAdmissionStopOtherIfAcadNotPaid(HttpContext.Current.Session["New_Student_ID"].ToString()) == true)
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Book My Hostel", SubMenu = "", Url = "/Hostel/Booking" });
                        }
                    }
                    string hostelCurrentSession = GetHostelSession(HostelSessionType.CurSession);
                    if (!IsOnlineCampus() && CheckHosteler(HttpContext.Current.Session["Student_RNO"].ToString(), hostelCurrentSession))
                    {
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Hostel Services", SubMenu = "", Url = "" });
                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Mess Services", SubMenu = "", Url = "" });
                        if (dt.Rows[0]["HostelLeave"].ToString() == "Yes")
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Hostel Services", SubMenu = "Leave/Outing", Url = "/Hostel/LeaveOutingRequest" });
                        }


                        MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Hostel Services", SubMenu = "Hostel Attendance", Url = "/Hostel/HostelAttendance" });

                        if (dt.Rows[0]["MessAccount"].ToString() == "Yes")
                        {
                            DataTable dt11 = ExecuteMe.Select("Select * from fee_management.bills where Student_ID='" + HttpContext.Current.Session["New_Student_ID"].ToString() + "' And AppOn is NOT NULL ", "Attendance");
                            if (dt11.Rows.Count > 0)
                            {
                                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 1, MainMenu = "Mess Services", SubMenu = "Mess Account", Url = "/MyAccount/MessAccount" });
                            }
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Mess Services", SubMenu = "Mess Menu", Url = "/Hostel/MessMenu" });
                        }

                        string hostelDataTransferSession = Export.GetHostelSession(HostelSessionType.DataTransferSession);

                        DataTable dtCheck = ExecuteMe.Select("SELECT `Status` FROM hostelmaster WHERE regno='" + HttpContext.Current.Session["Student_RNO"] + "' AND `Status` IN('Booked','Reported') AND `session`='" + hostelDataTransferSession + "'", "HostelR");
                        if (dtCheck.Rows.Count > 0)
                        {
                            MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Hostel", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 0, MainMenu = "Hostel Registration", SubMenu = "", Url = "/Hostel/HostelRegistration" });
                        }
                    }
                }

                MM.Add(new MyMenu { PopUpType = "", IsPopUp = false, Heading = "Personal", MyLevel = 1, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Downloads", SubMenu = "", Url = "" });
                if (!IsOnlineCampus())
                {
                    MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Downloads", SubMenu = "Samaj Kalyan Scholarship", Url = "/Content/Download/SKC.pdf" });
                }

                MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Downloads", SubMenu = "Medical Certificate", Url = "/Content/Download/MC.pdf" });
                MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Downloads", SubMenu = "Undertaking", Url = "/Content/Download/Undetaking.pdf" });
                //MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Downloads", SubMenu = "Eligibility Undertaking", Url = "/Content/Download/Eligibility.pdf" });
                MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 4, MainMenu = "Downloads", SubMenu = "GAP Certificate", Url = "/Content/Download/GAP.pdf" });

                if (!IsOnlineCampus())
                {
                    MM.Add(new MyMenu { PopUpType = "New", IsPopUp = true, Heading = "Personal", MyLevel = 2, Icon = "pe-7s-rocket", MenuOrder = 2, MainMenu = "Downloads", SubMenu = "Transport Rules", Url = "/Content/Download/TRS.pdf" });
                }
            }
            return MM;
        }



        public static bool IsOnlineCampus()
        {
            return (HttpContext.Current.Session["Campus"] != null && string.Equals(HttpContext.Current.Session["Campus"].ToString(), "ONLINE CAMPUS#103", StringComparison.OrdinalIgnoreCase));
        }


        public static bool IsInEmmersion()
        {
            DataTable dt = ExecuteMe.Select("SELECT Section_ID FROM `section_master` WHERE `Session`='" + HttpContext.Current.Session[Application.EMERSION.ToString()] + "' AND Student_ID=" + HttpContext.Current.Session["Student_ID"] + ";", "Emersion");
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }
        public static bool NewAdmissionStopOtherIfAcadNotPaid(string StudentId)
        {
            bool Paid = true;
            DataTable D = ExecuteMe.Select("Select * from lms.barriers where stopothernoacad=1", "Attendance");
            if (D.Rows.Count > 0)
            {
                //Check Any Payment Success/In-Process
                D = ExecuteMe.Select("Select * from fee_management.payment_transactions where ConvertedId=" + StudentId + " And ChallanFor='Academic' And `Status` in ('In-Process','Success')", "Attendance");
                if (D.Rows.Count <= 0)
                {
                    //Check Any Payment In Final Table Or Rebate Found
                    D = ExecuteMe.Select("Select * from fee_management.fee_stored where Student_ID='" + StudentId + "' And FeeOf='Academic' And (Paid>0 OR `Security`>0 Or IFNULL(Rebate,0)>0)", "Attendance");
                    if (D.Rows.Count <= 0)
                    {
                        Paid = false;
                    }
                }
            }
            return Paid;
        }

        public static void SendSMS(string message, string cno, out string status, out string validornot)
        {
            message = message.Replace("''", "'");
            MySqlConnection conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["ExamServer"].ConnectionString);
            string query = "";

            query = "select smsgateway from smsgateway";
            MySqlDataAdapter dangate = new MySqlDataAdapter(query, conLinq);
            DataTable dtngate = new DataTable();
            dangate.Fill(dtngate);

            //Regex rgx = new Regex(@"^(((\+?\(91\))|0|((00|\+)?91))-?)?[7-9]\d{9}$", RegexOptions.IgnoreCase);
            Regex rgx = new Regex(@"^\(?(\d{3})\)?[- ]?(\d{3})[- ]?(\d{4})$", RegexOptions.IgnoreCase);
            MatchCollection matches = rgx.Matches(cno);
            if (matches.Count > 0)
            {
                validornot = "Valid";

                Uri uri = null;

                {
                    message = AddVRIN(message);
                    uri = new Uri(dtngate.Rows[0][0].ToString() + "&ph=" + cno + "&text=" + message);
                }
                string tmp = "";
                try
                {
                    if (uri.Scheme == Uri.UriSchemeHttp)
                    {
                        HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(uri);
                        request.Method = WebRequestMethods.Http.Get;
                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        StreamReader reader = new StreamReader(response.GetResponseStream());
                        tmp = reader.ReadToEnd();
                    }
                }
                catch
                {
                    tmp = "Network Failure";
                }
                status = tmp;
            }
            else
            {
                status = "Invalid Mobile No.";
                validornot = "Invalid Mobile No.";
            }
        }

        public static string AddVRIN(string str)
        {
            if (!str.Contains("- VRIN"))
            {
                str += " - VRIN";
            }
            return str;
        }

        public static bool IsAlphaNumeric(String strToCheck)
        {
            Regex objAlphaNumericPattern = new Regex("^[a-zA-Z0-9-]*$");
            return objAlphaNumericPattern.IsMatch(strToCheck);
        }
        public static string GenerateEncrypterFileName(string FileName)
        {
            DataTable K = ExecuteMe.Select("SELECT edkey from gla_student_management.barriers", "Attendance");
            return EncryptWithKey(FileName, K.Rows[0][0].ToString()).Replace("|", "").Replace("\\", "").Replace("<", "").Replace(">", "").Replace("/", "").Replace(":", "").Replace("?", "").Replace("*", "").Replace("+", "");
        }
        public static string DecryptFileName(string FileName)
        {
            DataTable K = ExecuteMe.Select("SELECT edkey from gla_student_management.barriers", "Attendance");
            return DecryptWithKey(FileName, K.Rows[0][0].ToString()).Replace("|", "").Replace("\\", "").Replace("<", "").Replace(">", "").Replace("/", "").Replace(":", "").Replace("?", "").Replace("*", "").Replace("+", "");
        }
        public static string EncryptWithKey(string clearText, string key)
        {
            string EncryptionKey = key;
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string DecryptWithKey(string cipherText, string Key)
        {
            try
            {
                string EncryptionKey = Key;
                cipherText = cipherText.Replace(" ", "+");
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
                return cipherText;
            }
            catch
            {
                return "";
            }
        }

        public static string RegistrationFine(string ID, string CCode = "", string Sem = "")
        {
            int myfine = 0, extraFine = 0;
            CourseBasicCondition CBC = GetStudentOrCourseBasicConditions("Student", ID);
            if (CBC.Found && CBC.StudentSession != "NA" && CBC.CourseSession == CBC.StudentSession && CBC.Fine.ToString() != "" && CBC.Fine.ToString() != "0" && (CBC.RegStatus == "Open" || (CBC.RegStatus == "Closed" && CBC.RegFineAfterClose == "1")))
            {

                string q = "Select * from student_payment_details where Student_ID='" + ID + "' and `Session`='" + CBC.StudentSession + "' and Semester='" + CBC.Semester + "' and ApprovedOn is not NULL;";
                DataTable dtempsub = ExecuteMe.Select(q, "Attendance");
                if (dtempsub.Rows.Count <= 0)
                {
                    DataTable dataTable = ExecuteMe.Select("SELECT RebateFine FROM fee_management.rebate_registration_fine A,gla_student_management.student_semester B WHERE A.UniversityRollNo=B.MRollNo AND A.Semester=B.Semester AND Student_ID=" + ID, "Attendance");
                    if (dataTable.Rows.Count > 0)
                    {
                        extraFine = (Convert.ToInt32(CBC.Fine) - Convert.ToInt32(dataTable.Rows[0][0].ToString())) < 0 ? 0 : (Convert.ToInt32(CBC.Fine) - Convert.ToInt32(dataTable.Rows[0][0].ToString()));
                    }
                    else
                    {
                        extraFine = Convert.ToInt32(CBC.Fine);
                    }
                    //myfine = Convert.ToInt32(CBC.Fine)+extraFine;//Original Code
                    myfine = extraFine;

                    //IF student EarlyJoining then fine will be 0
                    DataTable DtEJ = ExecuteMe.Select("SELECT RNo FROM gla_student_management.registrations WHERE EJ='Y' AND ID='" + ID + "'", "Attendance");
                    if (DtEJ.Rows.Count > 0)
                    {
                        myfine = 0;
                    }

                    DataTable D = ExecuteMe.Select("Select SUM(Misc) 'Amount' from fee_management.payment_transactions where Misc>0 And `Status` in ('Success','In-Process') And Remark='Late Reg Fine' And Student_ID=" + ID + " And `Session`='" + CBC.StudentSession + "' And SUBSTRING_INDEX(Course,' : ',-1)='" + CBC.Semester + "' GROUP BY ConvertedId", "Attendance");
                    if (D.Rows.Count > 0 && D.Rows[0][0].ToString().Length > 0)
                    {
                        myfine = myfine - Convert.ToInt32(D.Rows[0][0].ToString());
                        if (myfine < 0) myfine = 0;
                    }
                }
            }
            return myfine.ToString();
        }
        public static string GetParentOfRoot()
        {
            string s1 = HttpContext.Current.Server.MapPath("~");
            string father = new DirectoryInfo(s1).Parent.FullName;
            return father;
        }

        public static bool GetEMailDetails(string ForType, out string Email, out string Pass)
        {
            Email = "";
            Pass = "";
            DataTable D = ExecuteMe.Select("Select Email,`Key`,AppPassword from mastersetting  where Type='" + ForType + "'", "Attendance");
            if (D.Rows.Count > 0 && D.Rows[0][0].ToString().Length > 0 && D.Rows[0][1].ToString().Length > 0)
            {
                Email = EncryptOrDecrypt(D.Rows[0][0].ToString());
                Pass = D.Rows[0]["AppPassword"].ToString();
                return true;
            }
            return false;
        }

        public static string SendEmailWithLogo(string email, string from, string password, string subject2, string body, bool linkresource = false)
        {

            {
                Regex rgx = new Regex(@"^[a-z0-9,!#\$%&'\*\+/=\?\^_`\{\|}~-]+(\.[a-z0-9,!#\$%&'\*\+/=\?\^_`\{\|}~-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*\.([a-z]{2,})$", RegexOptions.IgnoreCase);
                MatchCollection matches = rgx.Matches(email);
                if (matches.Count <= 0)
                {
                    return "Sorry! Email Account Looks Invalid. Please Provide Valid Email Account";
                }

                string Logo = HttpContext.Current.Server.MapPath(@"/Static/gla.jpg");
                LinkedResource Img = new LinkedResource(Logo);
                Img.ContentId = "Logo";

                var fromAddress = from;
                string fromPassword = password;
                CultureInfo cultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture;
                TextInfo textInfo = cultureInfo.TextInfo;
                string subject = subject2;

                var smtp = new System.Net.Mail.SmtpClient();
                {
                    smtp.Host = "smtp.gmail.com";
                    smtp.Port = 25;
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                }
                MailMessage mailmsg = new MailMessage();
                mailmsg.From = new MailAddress(fromAddress, "GLA University, Mathura");
                mailmsg.Subject = subject;

                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(string.Concat(body), null, "text/html");
                if (linkresource == true)
                    htmlView.LinkedResources.Add(Img);


                mailmsg.AlternateViews.Add(htmlView);

                try
                {
                    mailmsg.To.Add(email);
                    mailmsg.IsBodyHtml = true;
                    smtp.Send(mailmsg);
                    mailmsg.To.Clear();
                    return "Success";
                }
                catch (Exception E)
                {
                    return "Sorry! Error Occued To Email Send";
                }

            }
        }

        public static DataTable StudentFeeAccount(string ID, string RNo, string Ses, string Type)
        {

            DataTable FeeAccount = new DataTable();

            FeeAccount.Columns.Add("SNo");
            FeeAccount.Columns.Add("Session");
            FeeAccount.Columns.Add("Head");
            FeeAccount.Columns.Add("Fees");
            FeeAccount.Columns.Add("Deposit");
            FeeAccount.Columns.Add("Rebate");
            FeeAccount.Columns.Add("Balance");
            FeeAccount.Columns.Add("Excess");

            FeeAccount.Columns.Add("Opening");
            FeeAccount.Columns.Add("Closing");

            FeeAccount.Columns.Add("Used");
            FeeAccount.Columns.Add("NotUsed");

            string cond = "";
            if (ID == "")
            {
                if (RNo != "")
                {
                    Int64 NewRNo = 0;
                    if (Int64.TryParse(RNo.Trim(), out NewRNo))
                    {
                        DataTable E = ExecuteMe.Select("Select Student_ID from glauexam.student_master_exam where University_Roll_No='" + RNo.Trim() + "'", "Exam");
                        if (E.Rows.Count > 0)
                        {
                            ID = E.Rows[0][0].ToString();
                        }
                    }
                    else
                    {
                        DataTable E = ExecuteMe.Select("Select Student_ID from gla_student_management.student_master where Mode_GLAU_Rgno='" + RNo.Trim() + "'", "Exam");
                        if (E.Rows.Count > 0)
                        {
                            ID = E.Rows[0][0].ToString();
                        }
                    }
                }
            }
            if (ID != "")
            {
                cond = cond + " And A.Student_ID='" + ID + "' ";
                if (Ses.Length > 0)
                {
                    cond = cond + " And A.`Session`='" + Ses + "' ";
                }

                if (Type != "Extra")
                {

                    DataTable Mess = ExecuteMe.Select("Select `Session`,SUM(AppAmount) 'Amount'   from fee_management.bills A where AppAmount is not null " + cond + " GROUP BY Student_ID,`Session`;", "Attendance");

                    if (Type.Length > 0)
                    {
                        cond = cond + " And A.`FeeOf`='" + Type + "' ";
                    }

                    DataTable D = ExecuteMe.Select("Select '-' as 'SN',`Session`,FeeOf,CAST(IF(Type like '%Half%',(Half*2+ExtraRequired),`Full`)+if(BroughtDown>0,BroughtDown,0)+IF(SecurityAmount is NULL,0,SecurityAmount)+IF(AlumniR is NULL,0,AlumniR)+IF(Extra1R is NULL,0,Extra1R)+IF(Extra2R is NULL,0,Extra2R) as CHAR) 'Fees',CAST(if((-BroughtDown)<0,0,(-BroughtDown))+IF(Paid is NULL,0,Paid)+IF(Security is NULL,0,Security)+IF(Alumni is NULL,0,Alumni)  - IFNULL(Excess,0)+IF(Extra1 is NULL,0,Extra1)+IF(Extra2 is NULL,0,Extra2) as CHAR) 'Dep',IFNULL(Rebate,0) 'Rebate',CAST(IF((IF(Type like '%Half%',(Half*2+ExtraRequired),`Full`)+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount)+IF(AlumniR is NULL,0,AlumniR)-IF(Paid is NULL,0,Paid)-IF(Rebate is NULL,0,Rebate)-IF(Security is NULL,0,Security)+IF(Excess is NULL,0,Excess)-IF(Alumni is NULL,0,Alumni)+IF(Extra1R is NULL,0,Extra1R)+IF(Extra2R is NULL,0,Extra2R)-IF(Extra1 is NULL,0,Extra1)-IF(Extra2 is NULL,0,Extra2))<0,0,(IF(Type like '%Half%',(Half*2+ExtraRequired),`Full`)+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount)+IF(AlumniR is NULL,0,AlumniR)-IF(Paid is NULL,0,Paid)-IF(Rebate is NULL,0,Rebate)-IF(Security is NULL,0,Security)+IF(Excess is NULL,0,Excess)-IF(Alumni is NULL,0,Alumni)+IF(Extra1R is NULL,0,Extra1R)+IF(Extra2R is NULL,0,Extra2R)-IF(Extra1 is NULL,0,Extra1)-IF(Extra2 is NULL,0,Extra2))) as CHAR) 'Balance',CAST(IF((IF(Type like '%Half%',(Half*2+ExtraRequired),`Full`)+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount)+IF(AlumniR is NULL,0,AlumniR)-IF(Paid is NULL,0,Paid)-IF(Rebate is NULL,0,Rebate)-IF(Security is NULL,0,Security)-IF(Alumni is NULL,0,Alumni)+IF(Excess is NULL,0,Excess)+IF(Extra1R is NULL,0,Extra1R)+IF(Extra2R is NULL,0,Extra2R)-IF(Extra1 is NULL,0,Extra1)-IF(Extra2 is NULL,0,Extra2))<0,-(IF(Type like '%Half%',(Half*2+ExtraRequired),`Full`)+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount)+IF(AlumniR is NULL,0,AlumniR)-IF(Paid is NULL,0,Paid)-IF(Rebate is NULL,0,Rebate)-IF(Security is NULL,0,Security)-IF(Alumni is NULL,0,Alumni)+IF(Excess is NULL,0,Excess)+IF(Extra1R is NULL,0,Extra1R)+IF(Extra2R is NULL,0,Extra2R)-IF(Extra1 is NULL,0,Extra1)-IF(Extra2 is NULL,0,Extra2)),0) as CHAR) 'Excess',-BroughtDown as 'BD',-CarryForward as 'CF' from fee_management.fee_stored A, student_semester B where A.Student_ID=B.Student_ID " + cond + " ORDER BY `Session` DESC,FIELD(FeeOf,'Academic','Hostel','Mess','Bus','Exam');", "Attendance");
                    if (D.Rows.Count > 0)
                    {
                        foreach (DataRow DR in D.Rows)
                        {
                            DataRow R = FeeAccount.NewRow();
                            for (int i = 0; i < D.Columns.Count; i++)
                            {
                                R[i] = DR[i].ToString();
                            }

                            if (R["Head"].ToString() == "Mess")
                            {
                                int use = 0;
                                int bal = (Convert.ToInt32(R["Deposit"].ToString()) + Convert.ToInt32(R["Rebate"].ToString()));
                                if (Mess.Rows.Count > 0)
                                {
                                    DataRow[] DD = Mess.Select("Session='" + R["Session"] + "'");
                                    if (DD.Length > 0)
                                    {
                                        use = Convert.ToInt32(DD[0]["Amount"].ToString());
                                    }
                                }

                                bal = bal - use;

                                R["Used"] = use.ToString();
                                R["NotUsed"] = bal.ToString();
                            }
                            else
                            {
                                R["Used"] = "0";
                                R["NotUsed"] = "0";
                            }
                            FeeAccount.Rows.Add(R);
                        }
                    }
                }
                if (Type == "Extra" || Type == "")
                {
                    DataTable D = ExecuteMe.Select("Select '-' as 'SN',`Session`,CONCAT(ActivityFrom,' @ Extra') as 'FeeOf',SUM(Amount) 'Fee',SUM(Paid) 'Dep',SUM(Rebate) 'Rebate',IF((SUM(Amount)-SUM(Paid)-SUM(Rebate))>0,(SUM(Amount)-SUM(Paid)-SUM(Rebate)),0) 'Balance',IF((SUM(Amount)-SUM(Paid)-SUM(Rebate))<0,-(SUM(Amount)-SUM(Paid)-SUM(Rebate)),0) 'Excess',0 as 'BD',0 as 'CF' from fee_management.fee_stored_other A where `Status`!='Delete' " + cond + "  GROUP BY `Session`,ActivityFrom,Student_ID;", "Attendance");
                    if (D.Rows.Count > 0)
                    {
                        foreach (DataRow DR in D.Rows)
                        {
                            DataRow R = FeeAccount.NewRow();
                            for (int i = 0; i < D.Columns.Count; i++)
                            {
                                R[i] = DR[i].ToString();
                            }

                            R["Used"] = "0";
                            R["NotUsed"] = "0";

                            FeeAccount.Rows.Add(R);
                        }
                    }
                }
            }


            if (FeeAccount.Rows.Count > 0)
            {
                FeeAccount.AsEnumerable().OrderByDescending(p => p.Field<string>("Session")).ThenBy(p => p.Field<string>("Head"));
            }

            return FeeAccount;
        }
        public static bool OpenFeedback(string Code, string Sem, string Type)
        {
            if (Type == "Subjects")
            {
                DataTable D = ExecuteMe.Select("SELECT * from course_reg where Course_Code=" + Code + " And Semester='" + Sem + "' And OpenSubjectFeedback=1" + EmbedCampusCodeAndSubSession(), "Student");
                if (D.Rows.Count > 0)
                    return true;
            }
            if (Type == "Previous Semester Subjects")
            {
                DataTable D = ExecuteMe.Select("SELECT * from course_reg where Course_Code=" + Code + " And Semester='" + Sem + "' And OpenPreviousFeedback=1" + EmbedCampusCodeAndSubSession(), "Student");
                if (D.Rows.Count > 0)
                    return true;
            }
            return false;
        }


        public static string GetSemToCourseValue(string Code, string Sem, string ColName)
        {
            DataTable D = ExecuteMe.Select("SELECT " + ColName + " from course_reg where Course_Code=" + Code + " And Semester='" + Sem + "' " + EmbedCampusCodeAndSubSession(), "Student");

            if (D.Rows.Count > 0)
                return D.Rows[0][0].ToString();

            return string.Empty;
        }


        public static bool LockIfRegistered(string id, string sem)
        {
            DataTable dtempsub = ExecuteMe.Select("SELECT B.* from student_semester A, student_payment_details B where A.Student_ID='" + id + "' and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + HttpContext.Current.Session[Application.AMS.ToString()] + "';", "Student");
            if (dtempsub.Rows.Count > 0)
            {
                return true;
            }
            return false;
        }
        public static void GetEncryptedDataForStudent(string StudentID, out string SID, out string DocID, out string File, out string RegNo, out string RollNo)
        {
            SID = "";
            DocID = "";
            File = "";
            RegNo = "";
            RollNo = "";
            DataTable K = ExecuteMe.Select("SELECT EStudent_ID,EDoct_ID,EFile_No,EReg_No,EUniv_Roll_No from student_semester where Student_ID='" + StudentID + "';", "Attendance");
            if (K.Rows.Count > 0)
            {
                SID = K.Rows[0]["EStudent_ID"].ToString();
                DocID = K.Rows[0]["EDoct_ID"].ToString();
                File = K.Rows[0]["EFile_No"].ToString();
                RegNo = K.Rows[0]["EReg_No"].ToString();
                RollNo = K.Rows[0]["EUniv_Roll_No"].ToString();
            }
        }
        public static bool CheckScholarship(string Sem)
        {
            DataTable dt = ExecuteMe.Select("SELECT * FROM othervalues WHERE Type='Scholership Open' AND Text='Yes' AND FIND_IN_SET('" + Sem + "',SubText)", "Student");
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static string AllowForFaceRegister(string ID, string Sem)
        {
            string baseurl = "";
            DataTable dt31 = HttpContext.Current.Session["Base"] as DataTable;
            if (dt31.Rows.Count > 0)
            {
                DataRow[] DR = dt31.Select("Tag = 'Face Register'");
                if (DR.Length > 0)
                {

                    if (HttpContext.Current.Session[Application.AMS.ToString()] != null)
                    {
                        baseurl = DR[0]["Site"].ToString() + Export.Encrypt(HttpContext.Current.Session["Student_ID"].ToString() + "#" + Sem + "#" + HttpContext.Current.Session[Application.AMS.ToString()].ToString() + "#Student#" + HttpContext.Current.Session["Student_ID"].ToString());
                    }
                }
            }
            return baseurl;
        }


        public static string GetAvailableSeater(string myccode, string mynextsem, string myses, string mygen)
        {
            string LastHosteller = "0";


            DataTable LastHostel = ExecuteMe.Select("SELECT * from student_hostel where Student_ID=" + HttpContext.Current.Session["Student_ID"].ToString() + " And HostelSession='" + (((Convert.ToInt32(myses.Split('-')[0])) - 1) + "-" + ((Convert.ToInt32(myses.Split('-')[1])) - 1)) + "'", "Attendance");
            if (LastHostel.Rows.Count > 0)
            {
                LastHosteller = "1";
            }

            string seat = "";
            string query = "Select TRIM(SUBSTRING_INDEX(Tag,'-',1)) 'Course',TRIM(SUBSTRING_INDEX(Tag,'-',-1)) 'Branch',MyYear from gla_student_management.course A, gla_student_management.semtocourse B where A.`Code`=B.Course_Code And B.Semester='" + mynextsem + "' And A.`Code`=" + myccode;
            DataTable dt31 = ExecuteMe.Select(query, "Attendance");
            if (dt31.Rows.Count > 0)
            {
                string cond = " course='" + dt31.Rows[0][0].ToString() + "' and branch='" + dt31.Rows[0][1].ToString() + "' and year='" + dt31.Rows[0][2].ToString() + "' and htype='" + (mygen.Trim().ToUpper() == "FEMALE" ? "Girls" : "Boys") + "'";
                DataTable CourseSetting = ExecuteMe.Select("select CONCAT(CHAR(39),ctype1,CHAR(39),',',CHAR(39),ctype2,CHAR(39),',',CHAR(39),ctype3,CHAR(39),',',CHAR(39),ctype4,CHAR(39),',',CHAR(39),ctype5,CHAR(39)) as normal from course_master  where " + cond + ";", "Hostel");
                if (CourseSetting.Rows.Count > 0 && CourseSetting.Rows[0][0].ToString().Length > 0)
                {
                    DataTable HostelSetting = ExecuteMe.Select("Select GROUP_CONCAT(DISTINCT CHAR(39),hname,CHAR(39)) 'Hostel' from (Select A.hname,A.GroupNo,MAX(Seat) 'Seat',SUM(occupied) 'Occupied' from hostel.hostelmaster_setting A,(Select DISTINCT hname,GroupNo from hostel.hostelmaster_setting where ((course='" + dt31.Rows[0][0].ToString() + "' or course='All') And (branch='" + dt31.Rows[0][1].ToString() + "' or branch='All') And (`year`='" + dt31.Rows[0][2].ToString() + "' or `year`='All')) And htype='" + (mygen.Trim().ToUpper() == "FEMALE" ? "Girls" : "Boys") + "'   And BookingAllowed=1 And (OnlyForHosteller=0 or OnlyForHosteller=" + LastHosteller + ")   GROUP BY hname,GroupNo ) B where A.hname=B.hname And A.GroupNo=B.GroupNo GROUP BY A.hname,A.GroupNo HAVING  MAX(Seat)>SUM(occupied)) A;", "Attendance");
                    if (HostelSetting.Rows.Count > 0 && HostelSetting.Rows[0][0].ToString().Length > 0)
                    {
                        DataTable Final = ExecuteMe.Select("Select  CAST(GROUP_CONCAT(DISTINCT B.Type  ORDER BY FIELD(B.Type ,'Triple','Double','Premium(Double)','PremiumF(Double)','Single','NAC(Single)','AC(Single)')) as CHAR)  from (select DISTINCT IF(ctype='NAC' or ctype='AC' or ctype='PRM' or ctype='PRMF',CONCAT(ctype,',',roomtype),roomtype) 'Details' from hostel.hostelmaster where ctype in (" + CourseSetting.Rows[0][0].ToString() + ") And hname in (" + HostelSetting.Rows[0][0].ToString() + ") And `Status`='Vacant' And `session`='" + myses + "') A, fee_management.seatermapping B where A.Details=B.SybType ORDER BY FIELD(B.Type ,'Triple','Double','Premium(Double)','Single','NAC(Single)','AC(Single)');", "Attendance");
                        if (Final.Rows.Count > 0 && Final.Rows[0][0].ToString().Length > 0)
                        {
                            seat = Final.Rows[0][0].ToString();
                        }
                    }
                }
            }
            return seat;
        }
        public static string CheckResultType(string courseCode)
        {
            DataTable dt = ExecuteMe.Select("SELECT ResultMode FROM course WHERE `Code`='" + courseCode + "'", "Student");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else
            {
                return "No";
            }
        }
        public static string CheckExamAndReturn(out string respo)
        {
            respo = "Neg";
            DataTable dt2 = ExecuteMe.Select("Select User_ID,`Password`,CAST(DATE_FORMAT(now(),'%d%m%Y%h') as CHAR) 'Add' from gla_student_management.student_login where User_ID=" + HttpContext.Current.Session["Student_RNO"], "Student");
            if (dt2.Rows.Count > 0)
            {
                respo = "Ok";
                string baseurl = "glauniversity.in";
                DataTable baseurltab = HttpContext.Current.Session["Base"] as DataTable;
                DataRow[] DR = baseurltab.Select("Tag = 'OnlineExamStudentCall'");
                if (DR.Length > 0)
                {
                    baseurl = DR[0][1].ToString();
                }
                return baseurl + "?MyExam=" + Export.EncryptWithoutHour(dt2.Rows[0][0].ToString() + '#' + Export.EncryptOrDecrypt(dt2.Rows[0][1].ToString()) + '#' + dt2.Rows[0][2].ToString());
            }
            else
            {
                return "Neg";
            }
        }
        public static string VerifyCBCSStatus(string id)
        {
            string baseurl = "http://glauniversity.in";

            DataTable dt31 = ExecuteMe.Select("SELECT Site from siteurls where Type='Tags' And Tag='Choice Fill'", "Attendance");
            if (dt31.Rows.Count > 0)
            {
                baseurl = dt31.Rows[0][0].ToString();
                {
                    DataTable dt = ExecuteMe.Select("Select Course_Code,Semester,Student_ID,`Session` from bouquet_student_choice_open where Student_ID='" + id + "' And `Status`='Active' And IsActive=1 ", "Attendance");
                    if (dt.Rows.Count > 0)
                    {
                        return baseurl + "?RefNo=" + Export.Encrypt(dt.Rows[0]["Course_Code"].ToString() + "#" + dt.Rows[0]["Semester"].ToString() + "#" + dt.Rows[0]["Student_ID"].ToString() + "#" + dt.Rows[0]["Session"].ToString() + "#" + dt.Rows[0]["Student_ID"].ToString() + "#" + HttpContext.Current.Session["Student_Name"].ToString() + "#Student");
                    }
                }
            }

            return "";
        }


        public static string VerifyOnlineClass(string id)
        {
            string baseurl = "http://glauniversity.in";

            DataTable dt31 = ExecuteMe.Select("SELECT Site from siteurls where Type='Tags' And Tag='Student Online Class'", "Attendance");
            if (dt31.Rows.Count > 0)
            {
                baseurl = dt31.Rows[0][0].ToString();
                return baseurl + "?RefNo=" + Export.EncryptWithoutHour(id + "#Student");
            }

            return "";
        }

        public static string IsCBCSStudent(string id)
        {
            string baseurl = "http://glauniversity.in";

            DataTable dt31 = ExecuteMe.Select("SELECT Site from siteurls where Type='Tags' And Tag='CBCS Status'", "Attendance");
            if (dt31.Rows.Count > 0)
            {
                baseurl = dt31.Rows[0][0].ToString();
                {
                    DataTable dt = ExecuteMe.Select("SELECT * from glauexam.student_master_exam where  Student_ID='" + id + "' And MCBCSCatRefNo!=0", "Attendance");
                    if (dt.Rows.Count > 0)
                    {
                        return baseurl + "?RefID=" + Export.Encrypt(id) + "&Mode=CBCS";
                    }
                }
            }

            return "";
        }
        protected static bool getemersionstatus()
        {
            string q = "select Tag,SUBSTRING_INDEX(SUBSTRING_INDEX(E.Section_ID,'#',2),'#',-1) as 'Semester',Student_FName,Father_Name from student_master A,student_semester B, course C,emersion.classadvisor_section D, emersion.section_master E where A.Student_ID=E.Student_ID And A.Student_ID = '" + HttpContext.Current.Session["Student_ID"].ToString() + "' And D.`Status`='Active' And D.Section_ID=E.Section_ID  And A.Student_ID=B.Student_ID And B.Course_Code=C.Code";
            DataTable dt11 = ExecuteMe.Select(q, "Attendance");
            if (dt11.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static string CallWebService(string url, string strPost)
        {

            string result = "";
            StreamWriter myWriter = null;
            HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(url + "?" + strPost);
            //BTN_SAVE.Text = url + "?" + strPost;

            objRequest.Method = "POST";
            objRequest.Timeout = 200000; // this should be greater than IIS / web server's timeout
            objRequest.ContentLength = strPost.Length;
            objRequest.ContentType = "application/x-www-form-urlencoded";
            objRequest.KeepAlive = false;
            try
            {
                myWriter = new StreamWriter(objRequest.GetRequestStream());
                myWriter.Write(strPost);

            }
            catch (Exception e)
            {
                return "";
            }
            finally
            {
                myWriter.Close();
            }
            myWriter.Close();

            try
            {
                HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();
                StreamReader sr = new StreamReader(objResponse.GetResponseStream());
                {
                    result = sr.ReadToEnd();
                    sr.Close();
                }
            }
            catch (Exception e)
            {
                return "Error";
            }
            return result;
            //return "0";
        }

        protected static bool SummerEnable(string maintype, string type, out string url, out string title)
        {
            url = "";
            title = "";
            {
                DataTable D = ExecuteMe.Select("select CAST(if(regdatefrom is not NULL,if(regdatefrom<=DATE(now()),if(lastdate is NULL,'Open',if(lastdate>=DATE(now()),'Open','Sorry! Your Registration Has Been Closed.')),CONCAT('Dear Student! Your Registration Process Would be Starting On ',CAST((DATE_FORMAT(regdatefrom,'%d %b, %Y')) as CHAR),'.')),'NF') as CHAR) as 'Status',MaxCredit,MaxGP,`session` as 'Summer_Session',Title,MainType,MainTypeCode,AllowStudent from summer_registration_dates where `session`='" + HttpContext.Current.Session[Application.EMS.ToString()] + "' And type='" + type + "' And `status`='Active' And Role='Student' And MainType='" + maintype + "';", "Exam");
                if (D.Rows.Count > 0)
                {
                    bool goin = true;
                    if (D.Rows[0]["AllowStudent"].ToString() != "All")
                    {
                        DataTable Allow = ExecuteMe.Select("Select * from summer_registration_eligible_student where `Status`='Active' And MainTypeCode=" + D.Rows[0]["MainTypeCode"].ToString() + " And University_Roll_No='" + HttpContext.Current.Session["Student_RNO"].ToString() + "'", "Exam");
                        if (Allow.Rows.Count <= 0)
                        {
                            goin = false;
                        }
                    }
                    if (goin)
                    {
                        DataTable DReg = ExecuteMe.Select("Select * from student_summer_registration where Summer_Session='" + HttpContext.Current.Session[Application.EMS.ToString()] + "' And Type='" + type + "' And Student_ID='" + HttpContext.Current.Session["Student_ID"].ToString() + "' And MainType='" + D.Rows[0]["MainType"].ToString() + "' And MyStatus!='Deleted' And MainTypeCode='" + D.Rows[0]["MainTypeCode"].ToString() + "'", "Exam");
                        if (DReg.Rows.Count > 0)
                        {
                            title = DReg.Rows[0]["Title"].ToString();
                            string baseurl = "";
                            DataTable baseurltab = HttpContext.Current.Session["Base"] as DataTable;
                            DataRow[] DR = baseurltab.Select("Tag = 'Summer Print'");
                            if (DR.Length > 0)
                            {
                                baseurl = DR[0][1].ToString();
                            }

                            string Club = "Student|" + HttpContext.Current.Session["Student_RNO"].ToString() + "|" + HttpContext.Current.Session["Student_ID"].ToString() + "|" + DReg.Rows[0]["Summer_Session"].ToString() + "|" + type + "|" + HttpContext.Current.Session["Student_ID"].ToString() + "|Print|" + DReg.Rows[0]["MainType"].ToString() + "|" + DReg.Rows[0]["MainTypeCode"].ToString();
                            url = baseurl + "?Req=" + Export.Encrypt(Club) + "";
                            return true;
                        }
                        else
                        {
                            if (D.Rows[0][0].ToString() == "Open")
                            {
                                title = D.Rows[0]["Title"].ToString();
                                string Club = "Student|" + HttpContext.Current.Session["Student_RNO"].ToString() + "|" + HttpContext.Current.Session["Student_ID"].ToString() + "|" + D.Rows[0]["Summer_Session"].ToString() + "|" + type + "|" + HttpContext.Current.Session["Student_ID"].ToString() + "|Edit|" + D.Rows[0]["MainType"].ToString() + "|" + D.Rows[0]["MainTypeCode"].ToString();

                                string baseurl = "";
                                DataTable baseurltab = HttpContext.Current.Session["Base"] as DataTable;
                                DataRow[] DR = baseurltab.Select("Tag = 'Summer Edit'");
                                if (DR.Length > 0)
                                {
                                    baseurl = DR[0][1].ToString();
                                }

                                url = baseurl + "?Req=" + Export.Encrypt(Club) + "";
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        protected static bool EnableBusService()
        {
            DataTable D = ExecuteMe.Select("Select CurSessionBus from hostel.current_session", "Attendance");

            if (Export.BusServiceStatus(HttpContext.Current.Session["Student_RNO"].ToString(), HttpContext.Current.Session["AddType"].ToString(), D.Rows[0][0].ToString()))
            {
                return true;
            }
            return false;
        }

        public static bool BusServiceStatus(string rno, string type, string ses)
        {
            if (type == "Old")
            {
                DataTable D = ExecuteMe.Select("Select * from placementtracker where PlacementSession>='" + ses + "' And UniversiyRollNo='" + rno + "';", "Attendance");
                DataTable H = ExecuteMe.Select("Select * from hostel.hostelmaster where regno='" + rno + "' And `session`='" + ses + "';", "Attendance");
                if (D.Rows.Count > 0 && H.Rows.Count <= 0)
                {
                    return true;
                }
            }
            else
            {
                DataTable D = ExecuteMe.Select("Select * from hostel.hostelmaster where regno='" + rno + "' And `session`='" + ses + "';", "Attendance");
                if (D.Rows.Count > 0)
                    return true;
            }
            return false;
        }


        public static bool HostelRegistrationStatus(string rno)
        {
            if (BarrierStatus("HostelRegister"))
            {
                DataTable D = ExecuteMe.Select("Select hname,roomno,DATE_FORMAT(b_date,'%d.%m.%Y %h:%i %p') from hostel.hostelmaster where regno='" + rno + "' And `session`='" + HttpContext.Current.Session[Application.AMS.ToString()] + "' And `Status` in ('Booked','Reported');", "Attendance");
                if (D.Rows.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public static bool CheckClubAdmin(string rno)
        {
            DataTable D = ExecuteMe.Select("SELECT * FROM club_master WHERE AdminCode='" + rno + "'", "Attendance");
            if (D.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public static void SendEmail(string email, string from, string password, string subject2, string body)
        {
            using (MailMessage mm = new MailMessage(from, email))
            {
                try
                {
                    mm.Subject = subject2;
                    mm.Body = body;
                    mm.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "smtp.gmail.com";
                    smtp.EnableSsl = true;
                    NetworkCredential NetworkCred = new NetworkCredential();
                    NetworkCred.UserName = from;
                    NetworkCred.Password = password;
                    smtp.UseDefaultCredentials = true;
                    smtp.EnableSsl = true;
                    mm.IsBodyHtml = true;
                    smtp.Credentials = NetworkCred;
                    smtp.Port = 25;
                    smtp.Send(mm);
                }
                catch (InvalidOperationException ie)

                { }
            }
        }

        public static bool LockPage(string type)
        {
            string[] str = HttpContext.Current.Session["Details"].ToString().Split('#');
            if (str[2] == "PO") return false;

            DataTable dt1 = new DataTable();
            DataTable dt = ExecuteMe.Select("SELECT Text FROM `othervalues` WHERE Type='Student Block' AND Text='" + type + "' ORDER BY SubText;", "Student");
            if (dt.Rows.Count > 0)
            {

                if (dt.Rows[0][0].ToString() == "Subjects" || dt.Rows[0][0].ToString() == "Previous Semester Subjects" || dt.Rows[0][0].ToString() == "Questionnaire")
                {
                    DataTable dt11_1 = ExecuteMe.Select("select CAST(if(StartOn is not NULL,if(StartOn<=DATE(now()),if(EndOn is NULL,'Open',if(EndOn>=DATE(now()),'Open','Sorry! Your Registration Has Been Closed.')),CONCAT('Dear Student! Your Registration Process Would be Starting On ',CAST((DATE_FORMAT(StartOn,'%d %b, %Y')) as CHAR),'.')),'NF') as CHAR) as 'Status',LockHostel,LockWeb,LockBookBal,LockLibFine,FillFeedback from course_reg where Semester = '" + str[2] + "' And Course_Code='" + str[3] + "' " + EmbedCampusCodeAndSubSession(), "Student");
                    if (dt11_1.Rows.Count > 0 && dt11_1.Rows[0]["FillFeedback"]?.ToString() == "1")
                    {
                        if (dt.Rows[0][0].ToString() == "Previous Semester Subjects")
                        {
                            if (OpenFeedback(str[3], str[2], "Previous Semester Subjects"))
                            {
                                dt1 = ExecuteMe.Select("SELECT * from feedbackpendinglast where FinalStatus='Active' And StudentID='" + HttpContext.Current.Session["Student_ID"].ToString() + "' And `Status`='N';", "Student");
                                if (dt1.Rows.Count > 0)
                                {
                                    return true;
                                    //Msg = Msg + "* Sorry! You Have `" + dt.Rows.Count + "` Previous Semester Subject Feedback Pending (<a href='/MyAccount/MyFeedback?Type=" + Export.Encrypt("Previous Semester Subjects") + "\'>Click To Fill</a>) In Your Account. ";
                                }
                            }
                        }
                        if (dt.Rows[0][0].ToString() == "Subjects")
                        {
                            if (OpenFeedback(str[3], str[2], "Subjects"))
                            {
                                DataTable DSBatch = ExecuteMe.Select("SELECT Batch_ID FROM student_batch  WHERE Student_ID='" + HttpContext.Current.Session["Student_ID"].ToString() + "'", "Student");
                                DataTable DSFeed = ExecuteMe.Select("SELECT DISTINCT Batch_ID FROM feedbackresultsnew A WHERE A.Student_ID='" + HttpContext.Current.Session["Student_ID"].ToString() + "' AND SUBSTRING_INDEX(SUBSTRING_INDEX(Batch_ID,'#',2),'#',-1)='" + str[2] + "' AND A.Session='" + HttpContext.Current.Session[Application.AMS.ToString()] + "'", "Student");
                                if (DSBatch.Rows.Count == 0)
                                {
                                    return false;
                                }
                                else
                                {
                                    DataTable dtCheckSemType = ExecuteMe.Select("SELECT * FROM feedbackquestionsnew WHERE `Status`='Active' AND Session='" + HttpContext.Current.Session[Application.AMS.ToString()] + "'  AND SemType='" + HttpContext.Current.Session["SemType"] + "'", Connection.Attendance.ToString());
                                    if (dtCheckSemType.Rows.Count == 0)
                                    {
                                        return false;
                                    }
                                    else
                                    {
                                        DataTable dtPhd = ExecuteMe.Select("SELECT Main FROM registrations WHERE ID='" + HttpContext.Current.Session["Student_ID"].ToString() + "'", "Student");
                                        if (DSBatch.Rows.Count == DSFeed.Rows.Count || dtPhd.Rows[0][0].ToString() == "Ph.D.")
                                            return false;
                                        else
                                            return true;
                                    }
                                }
                            }
                        }
                        if (dt.Rows[0][0].ToString() == "Questionnaire")
                        {
                            dt1 = ExecuteMe.Select("SELECT `Session`,FeedbackCode,FeedbackName,DATE_FORMAT(AddedOn,'%d %b,%Y') 'AddOn',UploadStatus,IF(UploadStatus='1',DATE_FORMAT(UploadedOn,'%d %b,%Y'),'') 'DoneOn' FROM extra_feedbackheadmapping WHERE Student_ID='" + HttpContext.Current.Session["Student_ID"].ToString() + "' AND `Status`='Active' And UploadStatus=0 And CloseDate>=DATE(now()) ORDER BY AddedOn", "Student");

                            if (dt1.Rows.Count > 0)
                            {
                                return true;
                                //Msg = "* Sorry! You Have `" + dt.Rows.Count + "` Basic Feedback Pending (<a href='/MyAccount/MyFeedback?Type=" + Export.Encrypt("Questionnaire") + "\'>Click To Fill</a>) In Your Account. ";
                            }
                        }
                    }

                }


                if (dt.Rows[0][0].ToString() == "Club Registration")
                {
                    dt1 = ExecuteMe.Select("SELECT *,DATE_FORMAT(B.SubmitedOn,'%d.%m.%Y') 'SubOn' FROM club_rule A,club_registration B where A.RefId=B.ClubRefId AND B.StudentID='" + HttpContext.Current.Session["Student_ID"].ToString() + "' AND B.Session='" + HttpContext.Current.Session[Application.AMS.ToString()] + "'", "Student");
                    if (dt1.Rows.Count > 0) return false;
                    else
                    {
                        return true;
                    }

                }
                if (dt.Rows[0][0].ToString() == "Personal Details")
                {

                    if (HttpContext.Current.Session["Tag"].ToString().Contains("Ph.D."))
                    {
                        return false;
                    }
                    else
                    {
                        dt1 = ExecuteMe.Select("SELECT * FROM student_updated_details WHERE UniversityRoll='" + HttpContext.Current.Session["Student_RNO"].ToString() + "'", "Student");
                        if (dt1.Rows.Count > 0) return false;
                        else
                        {
                            return true;
                        }
                    }
                }
                if (dt.Rows[0][0].ToString() == "GLAMS Notification")
                {
                    dt1 = ExecuteMe.Select("SELECT * FROM notice_block WHERE SeenID='" + HttpContext.Current.Session["Student_RNO"] + "' AND Seen=0", "Salary");
                    if (dt1.Rows.Count > 0)
                    {
                        return true;
                    }
                    else return false;

                }

                if (dt.Rows[0][0].ToString() == "Offer Letter")
                {
                    if (HttpContext.Current.Session["Details"].ToString().Split('#')[2] == "PO")
                    {
                        return false;
                    }
                    else if (OfferLetter())
                    {
                        dt1 = ExecuteMe.Select("SELECT Student_ID FROM student_offer_letter WHERE Student_ID=" + HttpContext.Current.Session["Student_ID"] + "", "Placement");
                        if (dt1.Rows.Count > 0)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    else
                        return false;
                }

                if (dt.Rows[0][0].ToString() == "Aadhar Validate")
                {
                    if (HttpContext.Current.Session["Details"].ToString().Split('#')[2] == "PO")
                    {
                        return false;
                    }

                    DataTable dtAA = ExecuteMe.Select("SELECT * FROM gla_student_management.aadhar_authentication WHERE StudentID='" + HttpContext.Current.Session["Student_ID"] + "' AND IsValidate='Y'", "Placement");
                    if (dtAA.Rows.Count > 0)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }

                //if (dt.Rows[0]["ClubRegistration"].ToString().Equals("Yes"))
                //{
                //    //Club Registration
                //    //DataTable dt1 = ExecuteMe.Select("SELECT *,DATE_FORMAT(B.SubmitedOn,'%d.%m.%Y') 'SubOn' FROM club_rule A,club_registration B where A.RefId=B.ClubRefId AND B.StudentID='" +HttpContext.Current.Session["Student_ID"].ToString() + "' AND B.Session=(SELECT * FROM current_session)", "Student");
                //    //Student AccountBlock
                //    if (type == "Personal Details")
                //    {
                //        if (HttpContext.Current.Session["Tag"].ToString().Contains("Ph.D."))
                //        {
                //            return false;
                //        }
                //        else
                //        {
                //            dt1 = ExecuteMe.Select("SELECT * FROM student_updated_details WHERE UniversityRoll='" + HttpContext.Current.Session["Student_RNO"].ToString() + "'", "Student");
                //        }
                //    }
                //    if (type == "GLAMS")
                //    {
                //        DataTable dtGet = ExecuteMe.Select("SELECT Main,Course,Semester FROM gla_student_management.registrations WHERE RNo='" + HttpContext.Current.Session["Student_RNO"] + "'", "Student");
                //        dt1 = ExecuteMe.Select("SELECT A.*,B.GlamDetailsId FROM (SELECT Id,Caption,Description,File_Name FROM glam_details where (ForMain ='All' or ForMain like '%#" + dtGet.Rows[0]["Main"] + "#%') And (ForCourse ='All' or ForCourse like '%#" + dtGet.Rows[0]["Course"] + "#%') And (ForYear ='All' or ForYear like '%#" + dtGet.Rows[0]["Semester"] + "#%') And `Status`!='Deleted' order by OrderIndex) A LEFT JOIN glam_block_response B ON A.Id=B.GlamDetailsId WHERE GlamDetailsId is NULL", "Salary");
                //        if (dt1.Rows.Count > 0) return true;
                //        else return false;
                //    }

                //    if (dt1.Rows.Count > 0)
                //    {
                //        return false;
                //    }
                //    else
                //    {
                //        return true;
                //    }
                //}
                //else
                //{
                //    return false;
                //}
            }
            else
            {
                return false;
            }
            return false;
        }

        public static string PolicyCond(string SId)
        {
            string cond = "";
            {
                DataTable C = ExecuteMe.Select("Select Main from student_semester A, course B where A.Course_Code=B.`Code` And Student_ID='" + SId + "';", "Attendance");
                if (C.Rows.Count > 0)
                {
                    cond = cond + "(ForDepartment ='All' or ForDepartment like '%#" + C.Rows[0][0].ToString() + "#%') And";
                }
            }
            {
                DataTable H = ExecuteMe.Select("Select Type from student_hostel where Student_ID='" + SId + "' And HostelSession='" + HttpContext.Current.Session[Application.AMS.ToString()] + "'", "Attendance");
                if (H.Rows.Count > 0)
                {
                    cond = cond + "(ForDesg ='All' or ForDesg like '%#" + H.Rows[0][0].ToString() + "#%') And";
                }
                else
                {
                    DataTable B = ExecuteMe.Select("Select 'Bus Service Holder' as 'Type' from fee_management.fee_stored where Student_ID='" + SId + "' And `Session`='" + HttpContext.Current.Session[Application.AMS.ToString()] + "' And FeeOf='Bus' And LENGTH(TRIM(IFNULL(Remarks,'')))>=3", "Attendance");
                    if (B.Rows.Count > 0)
                    {
                        cond = cond + "(ForDesg ='All' or ForDesg like '%#" + B.Rows[0][0].ToString() + "#%') And";
                    }
                    else
                    {
                        cond = cond + "(ForDesg ='All' or ForDesg like '%#Day Scholar#%') And";
                    }
                }
            }

            if (cond.Length > 0)
            {
                cond = cond.Substring(0, cond.Length - 3);
                cond = " And (" + cond + ")";
            }

            return cond;
        }

        public static List<WallScroll> GetPosters()
        {

            List<WallScroll> htm = new List<WallScroll>();
            if (BarrierStatus("WallSummary"))
            {
                DataTable BaseUrl = ExecuteMe.Select("Select Site from siteurls where Tag='BaseUrlAttendance'", "Student");

                DataTable dtn_ = ExecuteMe.Select("Select * from wall_summary where `Status`='Active' And Type='Poster' ORDER BY Rand()", "Student");
                for (int i = 0; i < dtn_.Rows.Count; i++)
                {
                    htm.Add(
                           new WallScroll
                           {
                               Title = dtn_.Rows[i]["Title"].ToString(),
                               Url = BaseUrl.Rows[0][0].ToString() + "/res/" + dtn_.Rows[i]["ReferenceNo"].ToString() + ".jpg"
                           }
                        );
                }
            }
            return htm;
        }
        public static int CountPrevOTPs(string reqby)
        {
            string q = "";
            {
                q = "Select count(*) as  'Cnt' from meeting_request where UserId='" + reqby + "' And DATE(EntryOn)=DATE(now())";
                DataTable dt = ExecuteMe.Select(q, "Diary");

                if (dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0][0].ToString());
                }
                else
                {
                    return 0;
                }
            }
        }

        public static bool BookingAllowedorNot(string type)
        {
            string q = "";
            {
                q = "Select * from meeting_open where `Status`='Active' And OpenFor='" + type + "'";
                DataTable dt = ExecuteMe.Select(q, "Diary");

                if (dt.Rows.Count > 0)
                {
                    q = "Select * from meeting_slots where UserType in ('All','" + type + "') And DATE(now())<=ToDate And `Status`='Active'";
                    DataTable dt1 = ExecuteMe.Select(q, "Diary");
                    if (dt1.Rows.Count > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
        }


        public static int CountAttemptOTPs(string refno)
        {
            string q = "";
            {
                q = "Select OTPAttempt from meeting_request where OTPReferenceNo='" + refno + "'";
                DataTable dt = ExecuteMe.Select(q, "Diary");

                if (dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0][0].ToString());
                }
                else
                {
                    return 0;
                }
            }
        }

        public static bool ValidateOTP(string refno, string otp, out int cnt, out int isexpire, out int ltot)
        {
            string q = "";
            string orgotp = "";
            isexpire = 0;
            ltot = 3;
            {
                q = "Select OTPCode,OTPAttempt,IF(now()>OTPValidTill,'1','0') 'Exp' from meeting_request where OTPReferenceNo='" + refno + "'";
                DataTable dt = ExecuteMe.Select(q, "Diary");

                cnt = Convert.ToInt32(dt.Rows[0][1].ToString());
                orgotp = dt.Rows[0][0].ToString();
                //isexpire = Convert.ToInt32(dt.Rows[0][2].ToString());
            }
            cnt++;

            if (orgotp == otp)
            {
                q = "update meeting_request set OTPAttempt=" + cnt + ",OTPReplyStatus='Yes',OTPReplyOn=now(),OTPStatus='Matched' where OTPReferenceNo='" + refno + "'";
                ExecuteMe.DeleteInsertUpdate(q, "Diary");
                return true;
            }
            else
            {
                q = "update meeting_request set OTPAttempt=" + cnt + ",OTPReplyStatus='Yes',OTPReplyOn=now() where OTPReferenceNo='" + refno + "'";
                ExecuteMe.DeleteInsertUpdate(q, "Diary");
                if (cnt <= 3)
                {
                    ltot = 3 - cnt;
                }

                return false;
            }
        }

        public static bool MeetingWithRequest(string refno, string empcode)
        {
            string q = "";
            try
            {
                q = "update meeting_request A, (Select OwnerCode,MAX(OwnerName) 'Name',MAX(OwnerCno) 'CNO' from meeting_slots where OwnerCode='" + empcode + "' And `Status`='Active'  GROUP BY OwnerCode) B set A.MeetToId=B.OwnerCode, A.MeetToName=B.`Name`,A.MeetToCno=B.CNO where A.OTPReferenceNo=" + refno;
                DataTable dt = ExecuteMe.Select(q, "Diary");
                return true;
            }
            catch (Exception E)
            {
                return false;
            }
        }


        public static string messagesenders(string mobno, string message, string senderGateway = "GLAUNV")
        {
            string tmp = "Sorry! Network Failure During OTP Send... Please Login Firewall";
            //string query = "select smsgateway from advances.smsgateway";
            string query = "SELECT Url FROM lms.lead_smsgatetway WHERE Type='" + senderGateway + "'";
            DataTable dtngate = ExecuteMe.Select(query, "Lms");
            if (dtngate.Rows.Count > 0)
            {
                string gateway = dtngate.Rows[0][0].ToString();

                Regex rgx = new Regex(@"^\(?(\d{3})\)?[- ]?(\d{3})[- ]?(\d{4})$", RegexOptions.IgnoreCase);
                MatchCollection matches = rgx.Matches(mobno);
                if (matches.Count <= 0)
                {
                    return "Sorry! Invalid Mobile Number Found... Can Not Process Request";
                }

                Uri uri = null;

                {
                    if (senderGateway == "GLAUNV")
                    {
                        message = AddVRIN(message);
                    }
                    else
                    {
                        gateway = gateway.Substring(0, gateway.Length - 1);
                    }
                    uri = new Uri(gateway + "&ph=" + mobno + "&text=" + message);
                }

                try
                {
                    if (uri.Scheme == Uri.UriSchemeHttp)
                    {
                        HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(uri);
                        request.Method = WebRequestMethods.Http.Get;
                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        StreamReader reader = new StreamReader(response.GetResponseStream());

                        tmp = reader.ReadToEnd();
                        return tmp;
                    }
                }
                catch (Exception ex)
                {
                    return "Sorry! Network Failure During OTP Send... Please Login Firewall";
                }
            }
            return tmp;
            //return "Success";
        }
        public static string messagesendersApp(string mobno, string message)
        {
            string tmp = "Sorry! Network Failure During OTP Send... Please Login Firewall";
            string query = "SELECT Url FROM lms.lead_smsgatetway WHERE Type='APPLOGIN'";
            DataTable dtngate = ExecuteMe.Select(query, "Lms");
            if (dtngate.Rows.Count > 0)
            {
                string gateway = dtngate.Rows[0][0].ToString();

                Regex rgx = new Regex(@"^\(?(\d{3})\)?[- ]?(\d{3})[- ]?(\d{4})$", RegexOptions.IgnoreCase);
                MatchCollection matches = rgx.Matches(mobno);
                if (matches.Count <= 0)
                {
                    return "Sorry! Invalid Mobile Number Found... Can Not Process Request";
                }

                Uri uri = null;

                {
                    uri = new Uri(gateway + "ph=" + mobno + "&text=" + message);
                }


                try
                {
                    if (uri.Scheme == Uri.UriSchemeHttp)
                    {
                        HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(uri);
                        request.Method = WebRequestMethods.Http.Get;
                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        StreamReader reader = new StreamReader(response.GetResponseStream());

                        tmp = reader.ReadToEnd();
                        return tmp;
                    }
                }
                catch (Exception ex)
                {
                    return "Sorry! Network Failure During OTP Send... Please Login Firewall";
                }
            }
            return tmp;
        }
        public static string CheckBookedOrOpen(string ss, string ddmy)
        {
            string q = "";
            try
            {
                q = "Select * from meeting_approval where `Status` not in ('Deleted','Cancelled') And MeetingDate='" + ddmy + "' And MeetingId=" + ss + "";
                DataTable dt = ExecuteMe.Select(q, "Diary");
                if (dt.Rows.Count > 0)
                {
                    return "Already Booked";
                }
                else
                {
                    return "";
                }
            }
            catch (Exception E)
            {
                return "Error";
            }
        }
        public static bool FoundHash(string p1, string p2)
        {
            if (p1.Trim().Contains("'") || p1.Trim().Contains("\"") || p1.Trim().Contains("#"))
            {

                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            if (p2.Trim().Contains("'") || p2.Trim().Contains("\"") || p2.Trim().Contains("#"))
            {
                HttpContext.Current.Response.Redirect("InvalidAccess.aspx");
            }
            return false;
        }
        public static string EncryptOrDecrypt(string text)
        {
            string newText = "";
            int key = 7;
            for (int i = 0; i < text.Length; i++)
            {
                int charValue = Convert.ToInt32(text[i]); //get the ASCII value of the character
                charValue ^= key; //xor the value

                newText += char.ConvertFromUtf32(charValue); //convert back to string
            }

            return newText;
        }

        public static bool CheckDataVerifyStatus(string id)
        {
            DataTable dt = ExecuteMe.Select("Select Student_ID,A.Semester from student_semester A, course_reg B where A.Course_Code=B.Course_Code And A.Semester=B.Semester and A.CampusCode=B.CampusCode AND A.AdmissionSubSession=B.AdmissionSubSession And Student_ID=" + id + " And DataVerify=1 and B.CampusCode=" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + " AND B.AdmissionSubSession='" + HttpContext.Current.Session["AdmissionSubSession"].ToString() + "'", "Student");
            if (dt.Rows.Count > 0)
            {
                DataTable dt1 = ExecuteMe.Select("Select * from polling where `Session`='" + HttpContext.Current.Session[Application.AMS.ToString()] + "' And Student_ID='" + id + "' And Question='Data Verify' And Semester='" + dt.Rows[0]["Semester"].ToString() + "'", "Student");
                if (dt1.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }
        public static string ToTitle(string Text)
        {
            return System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Text.ToLower());
        }

        public static string Encrypt(string clearText)
        {
            string EncryptionKey = "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY" + DateTime.Now.Hour.ToString().PadLeft(2, '0');
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string Decrypt(string cipherText)
        {
            string EncryptionKey = "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY" + DateTime.Now.Hour.ToString().PadLeft(2, '0');
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }

        public static string EncryptDiscussForum(string clearText)
        {
            string EncryptionKey = "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY" + DateTime.Now.Hour.ToString().PadLeft(2, '0');
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string DecryptDiscussForum(string cipherText)
        {
            try
            {
                string EncryptionKey = "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY" + DateTime.Now.Hour.ToString().PadLeft(2, '0');
                cipherText = cipherText.Replace(" ", "+");
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
                return cipherText;
            }
            catch
            {
                return "";
            }
        }


        public static string DecryptTest(string cipherText)
        {
            try
            {
                string EncryptionKey = "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY" + DateTime.Now.Hour.ToString().PadLeft(2, '0');
                cipherText = cipherText.Replace(" ", "+");
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
                return cipherText;
            }
            catch
            {
                return "";
            }
        }

        public static string GetLibFineAmount(string Id)
        {
            DataTable SIds = ExecuteMe.Select("Select Lib_Code from student_master where Student_ID='" + Id + "';", "Student");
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
        public static bool GetLibFineAmountWithBooks(string Id, out string books, out string amount)
        {
            amount = "0";
            books = "0";
            DataTable SIds = ExecuteMe.Select("Select Lib_Code from student_master where Student_ID='" + Id + "';", "Attendance");
            if (SIds.Rows.Count > 0)
            {
                try
                {
                    // Library Koha database not found in the server

                    DataTable Bro = ExecuteMe.Select("Select borrowernumber from borrowers where cardnumber='" + SIds.Rows[0][0].ToString() + "'", "Library");
                    if (Bro.Rows.Count > 0)
                    {
                        DataTable Fines = ExecuteMe.Select("Select borrowernumber,ROUND(SUM(IFNULL(amountoutstanding,0)),0) 'Amount' from accountlines where borrowernumber=" + Bro.Rows[0][0].ToString() + " GROUP BY borrowernumber HAVING SUM(IFNULL(amountoutstanding,0))>0", "Library");
                        if (Fines.Rows.Count > 0 && Fines.Rows[0][1].ToString().Length > 0)
                        {
                            amount = Fines.Rows[0][1].ToString();
                        }

                        string q = "Select D.title as 'Title',author 'Author',copyrightdate 'Pub',DATE_FORMAT(B.issuedate,'%d %b') 'Issued',DATE_FORMAT(B.date_due,'%d %b') 'Due',if(DATE(B.date_due)>=DATE(now()),'Ok','Nok') 'Status' from borrowers A, issues B, items C, biblio D where A.cardnumber='" + SIds.Rows[0][0].ToString() + "' And A.borrowernumber=B.borrowernumber And B.itemnumber=C.itemnumber And C.biblionumber=D.biblionumber ORDER BY issuedate,date_due";
                        DataTable D = ExecuteMe.Select(q, "Library");
                        if (D.Rows.Count > 0)
                        {
                            books = D.Rows.Count.ToString();
                        }
                    }
                    if (amount != "0" || books != "0")
                    {
                        return true;
                    }
                }
                catch (Exception E)
                {
                    return false;
                }
            }
            return false;
        }
        public static int CreditCountOrNot(string RuleNo)
        {
            string query = "Select * from marks_grade_relation_rule where RuleRefNo='" + RuleNo + "' And RuleForSubject='CPI' And RuleType='DoNotCountFail' And grade_point=1 And grade_description='Required'";
            DataTable dtg = ExecuteMe.Select(query, "Exam");

            if (dtg.Rows.Count > 0)
            {
                return 0;
            }
            return 1;
        }
        public static bool BarrierStatus(string type)
        {

            string q = "Select * from prepfeedbacktypes where " + type + "='Yes'";
            DataTable dtempsub = ExecuteMe.Select(q, "Student");
            if (dtempsub.Rows.Count > 0)
            {
                return true;
            }
            return false;
        }
        public static bool CheckPrepTableStatus(string type)
        {
            DataTable dt = MyConnections.Select("Select `" + type + "` from prepfeedbacktypes where `" + type + "`='Yes'", "Attendance");
            if (dt.Rows.Count > 0)
                return true;
            else
            {
                return false;
            }
        }
        public static bool EnableLeaveService(string RNo)
        {
            //string q = "Select * from gla_student_management.prepfeedbacktypes where LeaveApply='Yes'";
            //DataTable dt11 = ExecuteMe.Select(q, "Student");
            //if (dt11.Rows.Count > 0)
            //{
            DataTable D = ExecuteMe.Select("Select grade,grade_point,grade_description from (Select RuleRefNo from student_semester_exam where University_Roll_No='" + HttpContext.Current.Session["Student_RNO"].ToString() + "' ORDER BY MyPromotionOn DESC LIMIT 1) A , marks_grade_relation_rule B where A.RuleRefNo=B.RuleRefNo And B.RuleType='Leave'", "Exam");
            if (D.Rows.Count > 0)
            {
                if (D.Rows[0][0].ToString() != "Y" || D.Rows[0][1].ToString() != "1")
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
            //}
            //else
            //{
            //    return false;6
            //}
        }
        public static string MyRuleNo(string SId)
        {
            string query = "Select RuleRefNo from student_semester_exam where Student_ID='" + SId + "' ORDER BY `Session`,Semester LIMIT 1";
            DataTable dtg = ExecuteMe.Select(query, "Exam");

            if (dtg.Rows.Count > 0)
            {
                return (dtg.Rows[0][0].ToString());
            }
            return "";
        }
        public static long CreditCountOrNotForRollNo(long UnivRollNo)
        {
            string query = "Select RuleRefNo from student_semester_exam where University_Roll_No='" + UnivRollNo + "' ORDER BY MyPromotionOn DESC LIMIT 1";
            DataTable dtg = ExecuteMe.Select(query, "Exam");

            if (dtg.Rows.Count > 0)
            {
                return CreditCountOrNot(dtg.Rows[0][0].ToString());
            }
            return 1;
        }

        public static bool CheckCbcsStudent()
        {
            DataTable dt = ExecuteMe.Select("SELECT * FROM glauexam.student_semester_exam WHERE CBCSCatRefNo!=0 AND University_Roll_No='" + HttpContext.Current.Session["Student_RNO"].ToString() + "'", "Exam");
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool CheckHosteler(string rollNo, string session)
        {
            DataTable dt = ExecuteMe.Select("SELECT * FROM hostel.hostelmaster where regno='" + rollNo + "' AND `session`='" + session + "' ", "Hostel");
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool EarlyJoining()
        {

            string curAmsSession = HttpContext.Current.Session[Application.AMS.ToString()].ToString();
            string nextSes = ((Convert.ToInt32(curAmsSession.Split('-')[0]) + 1) + "-" + (Convert.ToInt32(curAmsSession.Split('-')[1]) + 1)).ToString();
            DataTable dt = ExecuteMe.Select("SELECT * FROM placementtracker WHERE StudentID='" + HttpContext.Current.Session["Student_ID"].ToString() + "' AND (PlacementSession='" + HttpContext.Current.Session[Application.AMS.ToString()] + "' OR PlacementSession='" + nextSes + "') And Semester!='PO' And PlacedOn is Not NUll", "Student");
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool OfferLetter()
        {
            DataTable dt = ExecuteMe.Select("SELECT Student_ID FROM gla_student_management.student_placed WHERE Student_ID=" + HttpContext.Current.Session["Student_ID"] + ";", "Student");
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }
        public static bool CheckFinalYear()
        {
            DataTable dt = ExecuteMe.Select("SELECT * FROM placementtracker WHERE StudentID='" + HttpContext.Current.Session["Student_ID"].ToString() + "' AND PlacementSession='" + HttpContext.Current.Session[Application.AMS.ToString()] + "'", "Student");
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static string EncryptWithoutHour(string clearText)
        {
            string EncryptionKey = "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string DecryptWithoutHour(string cipherText)
        {
            string EncryptionKey = "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }


        public static void GetChallanPaymentHostel(string stuId, out string hostel, out string seater)
        {
            hostel = "";
            seater = "";
            string q = $"SELECT OtherUniqueNoText,FeeCategory,B.SybType FROM payment_transactions  A, fee_management.seatermapping B where A.FeeCategory=B.Type AND ChallanFor='Hostel' AND `Status` IN ('In-Process','Success') AND `Session`=(SELECT CurSession from hostel.current_session) AND  PaymentMode IN ('Cash','DD','Cheque','NEFT') AND ConvertedId='{stuId}' ORDER BY ReferenceNo DESC LIMIT 1";

            DataTable dataTable = ExecuteMe.Select(q, "Fee");

            if (dataTable.Rows.Count > 0)
            {
                hostel = dataTable.Rows[0]["OtherUniqueNoText"].ToString();
                seater = dataTable.Rows[0]["SybType"].ToString();
            }

        }

        public static void IsAllSeatsFilled(string hname, string roomtype, out string roomTy, out string ctype)
        {

            roomTy = "";
            ctype = "";
            string[] roomtypeSplit = roomtype.Split(',');

            string roomTyTemp = roomtypeSplit.Length == 1 ? roomtypeSplit[0] : roomtypeSplit[1];
            string ctypeTemp = roomtypeSplit.Length == 1 ? "UG" : roomtypeSplit[0];

            string q = $"SELECT 1 from hostel.hostelmaster where `session`=(SELECT CurSession from hostel.current_session) AND `Status`='Vacant' AND hname='{hname}' AND roomtype='{roomTyTemp}' AND ctype='{ctypeTemp}'";

            DataTable dt = ExecuteMe.Select(q, "Hostel");
            if (dt.Rows.Count > 0)
            {
                roomTy = roomTyTemp;
                ctype = ctypeTemp;
            }
        }


        #region old fee related functions
        //public static void GetHostelBasicInfo(string StudentId, string MyHostSession, out string ForSem, out string MyAdmitMode, out string CourseCode, out string Gender)
        //{
        //    //DataTable IsDifferentSes = ExecuteMe.Select("select * from fee_management.current_fee_session where Academic!='" + MyHostSession + "'", "Fee");
        //    DataTable IsDifferentSes = ExecuteMe.Select("select CAST(SUBSTRING_INDEX('" + MyHostSession + "','-',1) as UNSIGNED)-CAST(SUBSTRING_INDEX(MySes,'-',1) as UNSIGNED) 'IncrementInYear' from gla_student_management.student_semester where Student_ID=" + StudentId, "Fee");

        //    DataTable CurSem = ExecuteMe.Select("Select Course_Code,Semester,C.Col1 as 'AdmitMode',Gender from student_master A, student_semester B , student_admission_extra_details C where A.Student_ID=B.Student_ID And B.Student_ID=C.Student_ID And A.Student_ID=" + StudentId, "Attendance");
        //    ForSem = "";
        //    CourseCode = "0";
        //    MyAdmitMode = "";
        //    Gender = "";
        //    if (CurSem.Rows.Count > 0)
        //    {
        //        ForSem = CurSem.Rows[0]["Semester"].ToString();
        //        CourseCode = CurSem.Rows[0]["Course_Code"].ToString();
        //        MyAdmitMode = CurSem.Rows[0]["AdmitMode"].ToString();
        //        Gender = CurSem.Rows[0]["Gender"].ToString().ToUpper();
        //    }

        //    if (IsDifferentSes.Rows.Count > 0 && IsDifferentSes.Rows[0][0].ToString()!="" && Convert.ToInt32(IsDifferentSes.Rows[0][0].ToString())>0)
        //    {
        //        DataTable IsNewAdmission = ExecuteMe.Select("Select * from gla_student_management.student_master where `Session`='" + MyHostSession + "' And Student_ID=" + StudentId, "Attendance");
        //        if (IsNewAdmission.Rows.Count <= 0)
        //        {
        //            DataTable dt21111 = ExecuteMe.Select("Select B.Course_Code,B.Semester from (Select DISTINCT B.Course_Code,MyYearNum from student_semester A, semtocourse B where A.Course_Code=B.Course_Code And A.Semester=B.Semester And A.Student_ID=" + StudentId + ") A , semtocourse B where A.Course_Code=B.Course_Code And B.MyYearNum=A.MyYearNum+"+ IsDifferentSes.Rows[0][0].ToString() + " ORDER BY B.MyYearNum,B.MySemNum LIMIT 1", "Attendance");
        //            if (dt21111.Rows.Count > 0)
        //            {
        //                ForSem = dt21111.Rows[0]["Semester"].ToString();
        //            }
        //            else
        //            {
        //                ForSem = "PO";
        //            }
        //        }
        //    }
        //}

        //public static List<string> GetHostelSeater(string StudentId, string HostSes, out string ForSem)
        //{
        //    List<string> L = new List<string>();
        //    ForSem = "";
        //    string MyAdmitMode = "";
        //    string CourseCode = "";
        //    string Gender = "";
        //    int CampusCode =0;
        //    GetHostelBasicInfo(StudentId, HostSes, out ForSem, out MyAdmitMode, out CourseCode, out Gender,out CampusCode);

        //    DataTable Seaters = ExecuteMe.Select("Select DISTINCT Col2 from fee_management.hostelfeestructures where `Session`='" + HostSes + "' And Course_Code='" + CourseCode + "' And UPPER(Col1)=UPPER('" + Gender + "') And Semester='" + ForSem + "' And AdmMode='" + MyAdmitMode + "' AND FIND_IN_SET('" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ORDER BY Col2;", "Fee");
        //    L.Add("No");
        //    foreach (DataRow DR in Seaters.Rows)
        //    {
        //        L.Add(DR["Col2"].ToString());
        //    }
        //    return L;
        //}

        //public static FeeStructure GetHostelSeaterBasedFee(string StudentId, string HostSes, string Seater, out string ForSem)
        //{
        //    List<string> L = new List<string>();
        //    ForSem = "";
        //    string MyAdmitMode = "";
        //    string CourseCode = "";
        //    string Gender = "";

        //    GetHostelBasicInfo(StudentId, HostSes, out ForSem, out MyAdmitMode, out CourseCode, out Gender);

        //    DataTable Fees = ExecuteMe.Select("Select DISTINCT `Full`,Half,`Security`,Extra,Extra1,'0' as 'Extra2','0' as 'Rebate','0' as 'AlumniR' from fee_management.hostelfeestructures where `Session`='" + HostSes + "' And Course_Code='" + CourseCode + "' And UPPER(Col1)=UPPER('" + Gender + "') And Semester='" + ForSem + "' And AdmMode='" + MyAdmitMode + "' And Col2='" + Seater + "' AND FIND_IN_SET('" +HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ;", "Fee");
        //    FeeStructure F = new FeeStructure();
        //    if (Fees.Rows.Count > 0)
        //    {
        //        F.Found = true;
        //        F.StudentID = StudentId;
        //        F.FeeSes = HostSes;
        //        F.FeeSem = ForSem;
        //        F.FeeType = "Hostel";
        //        F.PaymentMode = "Gen - Full - Reg";
        //        F.Full = Fees.Rows[0]["Full"].ToString();
        //        F.Half = Fees.Rows[0]["Half"].ToString();

        //        F.SecurityAmount = Fees.Rows[0]["Security"].ToString();
        //        F.PartPayment = Fees.Rows[0]["Extra"].ToString();
        //        F.Rebate = Fees.Rows[0]["Rebate"].ToString();

        //        F.Extra1R = Fees.Rows[0]["Extra1"].ToString();
        //        F.Extra2R = Fees.Rows[0]["Extra2"].ToString();
        //        F.AlumniR = Fees.Rows[0]["AlumniR"].ToString();
        //        F.RemarkSeaterStopage = Seater;

        //    }
        //    else
        //    {
        //        F.StudentID = StudentId;
        //        F.FeeSes = HostSes;
        //        F.FeeSem = ForSem;
        //        F.FeeType = "Hostel";
        //        F.PaymentMode = "Gen - Full - Reg";
        //        F.Full = "0";
        //        F.Half = "0";

        //        F.SecurityAmount = "0";
        //        F.PartPayment = "0";
        //        F.Rebate = "0";

        //        F.Extra1R = "0";
        //        F.Extra2R = "0";
        //        F.AlumniR = "0";
        //        F.RemarkSeaterStopage = Seater;
        //        F.Found = false;
        //    }

        //    return F;
        //}

        //public static FeeStructure GetHostelSeaterBasedFeeForGivenSem(string StudentId, string HostSes, string Seater, string GivenSem)
        //{
        //    string ForSem = "";
        //    string MyAdmitMode = "";
        //    string CourseCode = "";
        //    string Gender = "";

        //    GetHostelBasicInfo(StudentId, HostSes, out ForSem, out MyAdmitMode, out CourseCode, out Gender);


        //    if (GivenSem == "")
        //    {
        //        DataTable D = ExecuteMe.Select("SELECT Semester from student_semester where Student_ID=" + StudentId, "Attendance");
        //        if (D.Rows.Count > 0)
        //            GivenSem = D.Rows[0]["Semester"].ToString();
        //    }

        //    DataTable Fees = ExecuteMe.Select("Select DISTINCT `Full`,Half,`Security`,Extra,Extra1,'0' as 'Extra2','0' as 'Rebate','0' as 'AlumniR',Col3,MinEmp from fee_management.hostelfeestructures where `Session`='" + HostSes + "' And Course_Code='" + CourseCode + "' And UPPER(Col1)=UPPER('" + Gender + "') And Semester='" + GivenSem + "' And AdmMode='" + MyAdmitMode + "' And Col2='" + (Seater=="No Hostel"? Seater : Seater.Split('#')[1]) + "' AND FIND_IN_SET('" +HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ;", "Fee");
        //    FeeStructure F = new FeeStructure();
        //    if (Fees.Rows.Count > 0)
        //    {
        //        F.Found = true;
        //        F.StudentID = StudentId;
        //        F.FeeSes = HostSes;
        //        F.FeeSem = GivenSem;
        //        F.FeeType = "Hostel";
        //        F.PaymentMode = "Gen - Full - Reg";
        //        F.Full = Fees.Rows[0]["Full"].ToString();
        //        F.Half = Fees.Rows[0]["Half"].ToString();

        //        F.SecurityAmount = Fees.Rows[0]["Security"].ToString();
        //        F.PartPayment = Fees.Rows[0]["Extra"].ToString();
        //        F.Rebate = Fees.Rows[0]["Rebate"].ToString();

        //        F.Extra1R = Fees.Rows[0]["Extra1"].ToString();
        //        F.Extra2R = Fees.Rows[0]["Extra2"].ToString();
        //        F.AlumniR = Fees.Rows[0]["AlumniR"].ToString();
        //        F.RemarkSeaterStopage = Seater;
        //        F.MinAmount = Fees.Rows[0]["Col3"].ToString();
        //        F.MinEmpAmount = Fees.Rows[0]["MinEmp"].ToString();
        //    }
        //    else
        //    {
        //        F.StudentID = StudentId;
        //        F.FeeSes = HostSes;
        //        F.FeeSem = GivenSem;
        //        F.FeeType = "Hostel";
        //        F.PaymentMode = "Gen - Full - Reg";
        //        F.Full = "0";
        //        F.Half = "0";

        //        F.SecurityAmount = "0";
        //        F.PartPayment = "0";
        //        F.Rebate = "0";

        //        F.Extra1R = "0";
        //        F.Extra2R = "0";
        //        F.AlumniR = "0";
        //        F.RemarkSeaterStopage = Seater;
        //        F.Found = false;
        //        F.MinAmount = "0";
        //        F.MinEmpAmount = "0";
        //    }

        //    return F;
        //}

        //public static FeeStructure GetAcademicFeeStructureForGivenSem(string StudentId, string AcadSes, string GivenSem)
        //{

        //    if (GivenSem == "")
        //    {
        //        DataTable D = ExecuteMe.Select("SELECT Semester from student_semester where Student_ID=" + StudentId, "Attendance");
        //        if (D.Rows.Count > 0)
        //            GivenSem = D.Rows[0]["Semester"].ToString();
        //    }

        //    DataTable Fees = ExecuteMe.Select("Select `Full`,Half,`Security`,Extra,Alumni,Extra1,Extra2,C.Col3,MinEmp from gla_student_management.student_master A,gla_student_management.student_semester B, fee_management.feestructures C,gla_student_management.student_admission_extra_details D where  A.Student_ID=D.Student_ID And A.Student_ID=B.Student_ID And B.Course_Code=C.Course_Code And A.Student_ID=" + StudentId + " And C.Semester='" + GivenSem + "'  And C.`Session`='" + AcadSes + "'  And if(D.Admission_type='Regular',D.Col1,D.Admission_type)=C.Col1 AND FIND_IN_SET('" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "',C.CampusCodes)", "Fee");
        //    FeeStructure F = new FeeStructure();
        //    if (Fees.Rows.Count > 0)
        //    {
        //        F.Found = true;
        //        F.StudentID = StudentId;
        //        F.FeeSes = AcadSes;
        //        F.FeeSem = GivenSem;
        //        F.FeeType = "Academic";
        //        F.PaymentMode = "Gen - Full - Reg";
        //        F.Full = Fees.Rows[0]["Full"].ToString();
        //        F.Half = Fees.Rows[0]["Half"].ToString();

        //        F.SecurityAmount = Fees.Rows[0]["Security"].ToString();
        //        F.PartPayment = Fees.Rows[0]["Extra"].ToString();
        //        F.Rebate = "0";

        //        F.Extra1R = Fees.Rows[0]["Extra1"].ToString();
        //        F.Extra2R = Fees.Rows[0]["Extra2"].ToString();
        //        F.AlumniR = Fees.Rows[0]["Alumni"].ToString();
        //        F.RemarkSeaterStopage = "";

        //        F.MinAmount = Fees.Rows[0]["Col3"].ToString();
        //        F.MinEmpAmount = Fees.Rows[0]["MinEmp"].ToString();
        //    }
        //    else
        //    {
        //        F.StudentID = StudentId;
        //        F.FeeSes = AcadSes;
        //        F.FeeSem = GivenSem;
        //        F.FeeType = "Academic";
        //        F.PaymentMode = "Gen - Full - Reg";
        //        F.Full = "0";
        //        F.Half = "0";

        //        F.SecurityAmount = "0";
        //        F.PartPayment = "0";
        //        F.Rebate = "0";

        //        F.Extra1R = "0";
        //        F.Extra2R = "0";
        //        F.AlumniR = "0";
        //        F.RemarkSeaterStopage = "";
        //        F.Found = false;

        //        F.MinAmount = "0";
        //        F.MinEmpAmount = "0";
        //    }

        //    return F;
        //}

        public static FeeStructure GetAcademicFeeStructureForGivenSemNewAdmission(string CCode, string AcadSes, string GivenSem, string AdmMode)
        {
            DataTable Fees = ExecuteMe.Select("SELECT `Full`,Half,`Security`,Extra,Alumni,Extra1,Extra2,Col3,MinEmp from fee_management.feestructures where `Session`='" + AcadSes + "' And Semester='" + GivenSem + "' And Col1='" + AdmMode + "' AND FIND_IN_SET('" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) and AdmissionSubSession='" + HttpContext.Current.Session["AdmissionSubSession"].ToString() + "' And Course_Code=" + CCode, "Fee");
            FeeStructure F = new FeeStructure();
            if (Fees.Rows.Count > 0)
            {
                F.Found = true;
                F.FeeSes = AcadSes;
                F.FeeSem = GivenSem;
                F.FeeType = "Academic";
                F.PaymentMode = "Gen - Full - Reg";
                F.Full = Fees.Rows[0]["Full"].ToString();
                F.Half = Fees.Rows[0]["Half"].ToString();

                F.SecurityAmount = Fees.Rows[0]["Security"].ToString();
                F.PartPayment = Fees.Rows[0]["Extra"].ToString();
                F.Rebate = "0";

                F.Extra1R = Fees.Rows[0]["Extra1"].ToString();
                F.Extra2R = Fees.Rows[0]["Extra2"].ToString();
                F.AlumniR = Fees.Rows[0]["Alumni"].ToString();
                F.RemarkSeaterStopage = "";
                F.MinAmount = Fees.Rows[0]["Col3"].ToString();
                F.MinEmpAmount = Fees.Rows[0]["MinEmp"].ToString();

            }
            else
            {
                F.FeeSes = AcadSes;
                F.FeeSem = GivenSem;
                F.FeeType = "Academic";
                F.PaymentMode = "Gen - Full - Reg";
                F.Full = "0";
                F.Half = "0";

                F.SecurityAmount = "0";
                F.PartPayment = "0";
                F.Rebate = "0";

                F.Extra1R = "0";
                F.Extra2R = "0";
                F.AlumniR = "0";
                F.RemarkSeaterStopage = "";
                F.Found = false;
                F.MinAmount = "0";
                F.MinEmpAmount = "0";
            }

            return F;
        }

        //public static FeeStructure GetAcademicFeeStructureForGivenSemWiseRequired(string StudentId, string AcadSes, string GivenSem, out string MinBalance)
        //{
        //    MinBalance = "0";
        //    int CanDues = 0;
        //    int Dues = 0;

        //    FeeStructure F = GetAcademicFeeStructureForGivenSem(StudentId, AcadSes, "");

        //    Dues = Convert.ToInt32(F.Full) + Convert.ToInt32(F.PartPayment) + Convert.ToInt32(F.AlumniR) + Convert.ToInt32(F.Extra1R) + Convert.ToInt32(F.Extra2R) + Convert.ToInt32(F.SecurityAmount);

        //    if (Dues > 0)
        //    {
        //        CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", StudentId);
        //        if (CBC.Found && CBC.AllowAcadSem == "1") CanDues = Convert.ToInt32(F.Half) + Convert.ToInt32(Convert.ToInt32(F.PartPayment) / 2);
        //    }

        //    if (CanDues >= Dues)
        //    {
        //        MinBalance = "0";
        //    }
        //    else
        //    {
        //        MinBalance = (Dues - CanDues).ToString();
        //    }

        //    return F;
        //}

        public class CourseBasicCondition
        {
            public bool IsPO { get; set; }
            public bool Found { get; set; }
            public string CourseCode { get; set; }
            public string Semester { get; set; }
            public string StudentSession { get; set; }
            public string CourseSession { get; set; }
            public string CurSession { get; set; }
            public string RegStatus { get; set; }
            public string RegStart { get; set; }
            public string RegClose { get; set; }
            public string FineStatus { get; set; }
            public string FineStart { get; set; }
            public string HowMuch { get; set; }
            public string MaxFine { get; set; }
            public string Fine { get; set; }
            public string ClassStatus { get; set; }
            public string ClassStart { get; set; }
            public string ClassEnd { get; set; }
            public string FeeStatus { get; set; }
            public string FeeStart { get; set; }
            public string FeeEnd { get; set; }

            public string LockHostel { get; set; }
            public string LockWeb { get; set; }
            public string LockBookBal { get; set; }
            public string LockLibFine { get; set; }
            public string FillFeedback { get; set; }
            public string HostDue { get; set; }

            public string MessDue { get; set; }

            public string BusDue { get; set; }
            public string AllowAcadSem { get; set; }

            public string HostelStatus { get; set; }
            public string RegFineAfterClose { get; set; }

            public string AllowHostelSem { get; set; }
            public string AllowMessSem { get; set; }
            public string AllowBusSem { get; set; }
            public string OtherFeeCheck { get; set; }

        }
        //public static CourseBasicCondition GetStudentOrCourseBasicConditions(string UsedFor, string StudentID="", string CCode="", string Sem="")
        //{
        //    CourseBasicCondition CBC = new MyClass.Export.CourseBasicCondition();
        //    CBC.Found = false;
        //    CBC.IsPO = false;
        //    if (UsedFor == "Student" && StudentID.Length <= 0) return CBC;
        //    if (UsedFor == "Course" && (CCode.Length <= 0 || Sem.Length <= 0)) return CBC;
        //    if (UsedFor != "Student" && UsedFor != "Course") return CBC;


        //    string Q = "";
        //    if (UsedFor == "Student") Q = "SELECT B.Course_Code,RegFineAfterClose,A.Semester,IF(MySes>=(SELECT * from current_session),MySes,'NA') as 'StudentSession',CourseSession,(SELECT * from current_session) as 'CurSession',CAST(if(StartOn is not NULL,if(StartOn<=DATE(now()),if(EndOn is NULL,'Open',if(EndOn>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'RegStatus',DATE_FORMAT(StartOn,'%d.%m.%Y') 'RegStart',DATE_FORMAT(EndOn,'%d.%m.%Y') 'RegClose',CAST(if(FineAfter is not NULL,if(DATE_ADD(FineAfter,INTERVAL 1 DAY)<=DATE(now()),'Open','Soon'),'NF') as CHAR) as 'FineStatus',DATE_FORMAT(DATE_ADD(FineAfter,INTERVAL 1 DAY),'%d.%m.%Y') 'FineStart',CAST(IF((IFNULL(DATEDIFF(now(),FineAfter),0)*IF(HowMuch is NULL,0,HowMuch))>MaxFine,MaxFine,(IFNULL(DATEDIFF(now(),FineAfter),0)*IF(HowMuch is NULL,0,HowMuch))) as CHAR) 'Fine',CAST(if(ClassStart is not NULL,if(ClassStart<=DATE(now()),if(ClassClosed is NULL,'Open',if(ClassClosed>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'ClassStatus',DATE_FORMAT(ClassStart,'%d.%m.%Y') 'ClassStart',DATE_FORMAT(ClassClosed,'%d.%m.%Y') 'ClassEnd',CAST(if(FeeStart is not NULL,if(FeeStart<=DATE(now()),if(FeeClosed is NULL,'Open',if(FeeClosed>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'FeeStatus',DATE_FORMAT(FeeStart,'%d.%m.%Y') 'FeeStart',DATE_FORMAT(FeeClosed,'%d.%m.%Y') 'FeeEnd',LockHostel,LockWeb,LockBookBal,LockLibFine,FillFeedback,HowMuch,MaxFine,HostDue,MessDue,BusDue,AllowAcadSem,HostelStatus,AllowHostelSem,AllowMessSem,AllowBusSem,OtherFeeCheck from student_semester A, course_reg B where A.Student_ID=" + StudentID + " And A.Course_Code=B.Course_Code " + (HttpContext.Current.Session["AddType"].ToString() == "Old" ? " And A.Semester=B.Semester" : " And B.Semester=IF(A.Semester='I',A.Semester,CONCAT(A.Semester,'-Lateral'))");
        //    if (UsedFor == "Course") Q = "SELECT B.Course_Code,RegFineAfterClose,'' as 'Semester','NA' as 'StudentSession',CourseSession,(SELECT * from current_session) as 'CurSession',CAST(if(StartOn is not NULL,if(StartOn<=DATE(now()),if(EndOn is NULL,'Open',if(EndOn>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'RegStatus',DATE_FORMAT(StartOn,'%d.%m.%Y') 'RegStart',DATE_FORMAT(EndOn,'%d.%m.%Y') 'RegClose',CAST(if(FineAfter is not NULL,if(DATE_ADD(FineAfter,INTERVAL 1 DAY)<=DATE(now()),'Open','Soon'),'NF') as CHAR) as 'FineStatus',DATE_FORMAT(DATE_ADD(FineAfter,INTERVAL 1 DAY),'%d.%m.%Y') 'FineStart',CAST(IF((IFNULL(DATEDIFF(now(),FineAfter),0)*IF(HowMuch is NULL,0,HowMuch))>MaxFine,MaxFine,(IFNULL(DATEDIFF(now(),FineAfter),0)*IF(HowMuch is NULL,0,HowMuch))) as CHAR) 'Fine',CAST(if(ClassStart is not NULL,if(ClassStart<=DATE(now()),if(ClassClosed is NULL,'Open',if(ClassClosed>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'ClassStatus',DATE_FORMAT(ClassStart,'%d.%m.%Y') 'ClassStart',DATE_FORMAT(ClassClosed,'%d.%m.%Y') 'ClassEnd',CAST(if(FeeStart is not NULL,if(FeeStart<=DATE(now()),if(FeeClosed is NULL,'Open',if(FeeClosed>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'FeeStatus',DATE_FORMAT(FeeStart,'%d.%m.%Y') 'FeeStart',DATE_FORMAT(FeeClosed,'%d.%m.%Y') 'FeeEnd',LockHostel,LockWeb,LockBookBal,LockLibFine,FillFeedback,HowMuch,MaxFine,HostDue,MessDue,BusDue,AllowAcadSem,HostelStatus,AllowHostelSem,AllowMessSem,AllowBusSem,OtherFeeCheck from course_reg B where B.Course_Code=" + CCode + " And B.Semester='" + Sem + "'";

        //    DataTable D = ExecuteMe.Select(Q, "Attendance");
        //    if (D.Rows.Count > 0)
        //    {
        //        CBC.Found = true;                
        //        CBC.CourseCode = D.Rows[0]["Course_Code"].ToString();
        //        CBC.RegFineAfterClose = D.Rows[0]["RegFineAfterClose"].ToString();
        //        CBC.Semester = D.Rows[0]["Semester"].ToString();
        //        CBC.StudentSession = D.Rows[0]["StudentSession"].ToString();
        //        CBC.CourseSession = (HttpContext.Current.Session["AddType"].ToString() == "New" ? D.Rows[0]["StudentSession"].ToString() : D.Rows[0]["CourseSession"].ToString());
        //        CBC.CurSession = D.Rows[0]["CurSession"].ToString();
        //        CBC.RegStatus = D.Rows[0]["RegStatus"].ToString();
        //        CBC.RegStart = D.Rows[0]["RegStart"].ToString();
        //        CBC.RegClose = D.Rows[0]["RegClose"].ToString();
        //        CBC.FineStatus = D.Rows[0]["FineStatus"].ToString();
        //        CBC.FineStart = D.Rows[0]["FineStart"].ToString();
        //        CBC.HowMuch = D.Rows[0]["HowMuch"].ToString();
        //        CBC.MaxFine = D.Rows[0]["MaxFine"].ToString();
        //        CBC.Fine = D.Rows[0]["Fine"].ToString();
        //        CBC.ClassStatus = D.Rows[0]["ClassStatus"].ToString();
        //        CBC.ClassStart = D.Rows[0]["ClassStart"].ToString();
        //        CBC.ClassEnd = D.Rows[0]["ClassEnd"].ToString();
        //        CBC.FeeStatus = D.Rows[0]["FeeStatus"].ToString();
        //        CBC.FeeStart = D.Rows[0]["FeeStart"].ToString();
        //        CBC.FeeEnd = D.Rows[0]["FeeEnd"].ToString();

        //        CBC.LockHostel = D.Rows[0]["LockHostel"].ToString();
        //        CBC.LockWeb = D.Rows[0]["LockWeb"].ToString();
        //        CBC.LockBookBal = D.Rows[0]["LockBookBal"].ToString();
        //        CBC.LockLibFine = D.Rows[0]["LockLibFine"].ToString();
        //        CBC.FillFeedback = D.Rows[0]["FillFeedback"].ToString();
        //        CBC.HostDue = D.Rows[0]["HostDue"].ToString();
        //        CBC.MessDue = D.Rows[0]["MessDue"].ToString();
        //        CBC.BusDue = D.Rows[0]["BusDue"].ToString();
        //        CBC.AllowAcadSem = D.Rows[0]["AllowAcadSem"].ToString();
        //        CBC.HostelStatus = D.Rows[0]["HostelStatus"].ToString();

        //        CBC.AllowHostelSem = D.Rows[0]["AllowHostelSem"].ToString();
        //        CBC.AllowMessSem = D.Rows[0]["AllowMessSem"].ToString();
        //        CBC.AllowBusSem = D.Rows[0]["AllowBusSem"].ToString();
        //        CBC.OtherFeeCheck = D.Rows[0]["OtherFeeCheck"].ToString();
        //    }
        //    return CBC;
        //}

        //public static List<FeeStructureAndStatus> StudentCurrentFeeStructureWithStatus(string StudentID,string WhichAccount="")
        //{
        //    List<FeeStructureAndStatus> sList = new List<Models.FeeStructureAndStatus>();
        //    CourseBasicCondition CBC = new MyClass.Export.CourseBasicCondition();
        //    if (HttpContext.Current.Session["Details"].ToString().Split('#')[2] == "PO")
        //    {
        //        DataTable S = ExecuteMe.Select("SELECT MySes,CurSession from student_semester A, current_session B where A.Student_ID=" + StudentID, "Attendance");
        //        if (S.Rows.Count > 0)
        //        {
        //            CBC.Found = true;
        //            CBC.IsPO = true;
        //            CBC.CourseSession = S.Rows[0]["CurSession"].ToString();
        //            CBC.StudentSession = S.Rows[0]["MySes"].ToString();
        //            CBC.CurSession = S.Rows[0]["CurSession"].ToString();
        //            CBC.AllowHostelSem = "0";
        //            CBC.AllowMessSem = "0";
        //            CBC.AllowBusSem = "0";
        //        }
        //    }
        //    else
        //    {
        //        CBC = Export.GetStudentOrCourseBasicConditions("Student", StudentID);
        //    }
        //    if (CBC.Found && CBC.StudentSession != "NA")
        //    {
        //        DataTable dt = ExecuteMe.Select("select Half,ExtraRequired,FeeOf as 'Type',IF(Type like '%Half%','Half','Full') as 'Mode',CAST(IF(Type like '%Half%',(Half*2+ExtraRequired),`Full`)+AlumniR+Extra1R+Extra2R+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount) as CHAR) 'Required',CAST((IF(Paid is NULL,0,Paid)+IF(Security is NULL,0,Security)+IF(Alumni is NULL,0,Alumni)+IF(Extra1 is NULL,0,Extra1)+IF(Extra2 is NULL,0,Extra2)-IF(Excess is NULL,0,Excess)) as CHAR) 'Deposit',IFNULL(Rebate,0) 'Scholarship',CAST(IF(Type like '%Half%',(Half*2+ExtraRequired),`Full`)+AlumniR+Extra1R+Extra2R+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount)-IF(Paid is NULL,0,Paid)-IF(Rebate is NULL,0,Rebate)-Alumni-Extra1-Extra2-IF(Security is NULL,0,Security)+IF(Excess is NULL,0,Excess) as CHAR) 'Dues',CAST(ROUND(Half+ExtraRequired/2,0) as CHAR)  'CanDues',IF(BroughtDown>0,BroughtDown,0) 'OpenDue',IF(BroughtDown<0,ABS(BroughtDown),0) 'OpenBal',CAST(ROUND(Full/2,0) as CHAR)  'CanDuesFromFull' from fee_management.fee_stored where Student_ID='" + StudentID + "' And `Session`='" + CBC.StudentSession + "' " + (WhichAccount == "" ? "" : "FeeOf='" + WhichAccount + "'") + " ORDER BY FeeOf", "Student");
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            int annualbal = Convert.ToInt32(dt.Rows[i]["Required"].ToString()) - (Convert.ToInt32(dt.Rows[i]["Deposit"].ToString()) + Convert.ToInt32(dt.Rows[i]["Scholarship"].ToString()));
        //            if (annualbal <= 0) annualbal = 0;
        //            int sembal = annualbal;

        //            string allowcanbal = "0";
        //            switch (dt.Rows[i]["Type"].ToString())
        //            {
        //                case "Academic":
        //                    if (CBC.AllowAcadSem == "1" && dt.Rows[i]["Mode"].ToString() != "Full")
        //                    {
        //                        sembal = sembal - Convert.ToInt32(dt.Rows[i]["CanDues"].ToString());
        //                        if (sembal <= 0) sembal = 0;
        //                        allowcanbal = "1";
        //                    }
        //                    break;

        //                case "Hostel":
        //                    if (CBC.AllowHostelSem == "1")
        //                    {
        //                        sembal = sembal - Convert.ToInt32(dt.Rows[i]["CanDuesFromFull"].ToString());
        //                        if (sembal <= 0) sembal = 0;
        //                        allowcanbal = "1";
        //                    }
        //                    break;

        //                case "Mess":
        //                    if (CBC.AllowMessSem == "1")
        //                    {
        //                        sembal = sembal - Convert.ToInt32(dt.Rows[i]["CanDuesFromFull"].ToString());
        //                        if (sembal <= 0) sembal = 0;
        //                        allowcanbal = "1";
        //                    }
        //                    break;

        //                case "Bus":
        //                    if (CBC.AllowBusSem == "1")
        //                    {
        //                        sembal = sembal - Convert.ToInt32(dt.Rows[i]["CanDuesFromFull"].ToString());
        //                        if (sembal <= 0) sembal = 0;
        //                        allowcanbal = "1";
        //                    }
        //                    break;

        //            }
        //            sList.Add(new FeeStructureAndStatus
        //            {
        //                CanBalanceAllowed = allowcanbal,
        //                FeeType = dt.Rows[i]["Type"].ToString(),
        //                FeeMode = dt.Rows[i]["Mode"].ToString() == "Full" ? "Full Payment" : "Two Installment",
        //                Required = dt.Rows[i]["Required"].ToString(),
        //                Deposite = dt.Rows[i]["Deposit"].ToString(),
        //                Scholership = dt.Rows[i]["Scholarship"].ToString(),
        //                CanDues = dt.Rows[i]["CanDues"].ToString(),
        //                Dues = dt.Rows[i]["Dues"].ToString(),
        //                Balance = annualbal.ToString(),
        //                SemBalance = sembal.ToString(),
        //                Status = annualbal > 0 ? "Dues" : "No Dues",
        //                SemStatus = sembal > 0 ? "Dues" : "No Dues",

        //                OpenBal = dt.Rows[i]["OpenBal"].ToString(),
        //                OpenDue = dt.Rows[i]["OpenDue"].ToString(),
        //            });
        //        }

        //        //If Academic Fee Structure Not Created Yet
        //        //if (CBC.IsPO == false && sList.Where(S => (S.FeeType == "Academic" || (S.FeeType=="Exam" && S.Required!="0"))).Count() <= 0){
        //        if (CBC.IsPO == false && sList.Where(S => (S.FeeType == "Academic")).Count() <= 0)
        //        {
        //            FeeStructure F = GetAcademicFeeStructureForGivenSem(StudentID, CBC.StudentSession, CBC.Semester);
        //            if (F.Found)
        //            {
        //                int annualbal = Convert.ToInt32(F.Full) + Convert.ToInt32(F.PartPayment) + Convert.ToInt32(F.AlumniR) + Convert.ToInt32(F.Extra1R) + Convert.ToInt32(F.Extra2R) + Convert.ToInt32(F.SecurityAmount);
        //                if (annualbal <= 0) annualbal = 0;
        //                int sembal = annualbal;
        //                if (CBC.AllowAcadSem == "1")
        //                {
        //                    sembal = sembal - (Convert.ToInt32(F.Half) + (Convert.ToInt32(F.PartPayment) / 2));
        //                    if (sembal <= 0) sembal = 0;
        //                }
        //                sList.Add(new Models.FeeStructureAndStatus
        //                {
        //                    FeeType = "Academic",
        //                    FeeMode = "Two Installment",
        //                    Required = annualbal.ToString(),
        //                    Deposite = "0",
        //                    Scholership = "0",
        //                    CanDues = "0",
        //                    Dues = annualbal.ToString(),
        //                    Balance = annualbal.ToString(),
        //                    SemBalance = sembal.ToString(),
        //                    Status = annualbal > 0 ? "Dues" : "No Dues",
        //                    SemStatus = sembal > 0 ? "Dues" : "No Dues",

        //                    OpenBal = "0",
        //                    OpenDue = "0",
        //                });
        //            }
        //        }
        //    }
        //    return sList;
        //}

        //public static FeeStructure GetMessFeeStructureForGivenSem(string StudentId, string MessSes, string GivenSem)
        //{
        //    if (GivenSem == "")
        //    {
        //        DataTable D = ExecuteMe.Select("SELECT Semester from student_semester where Student_ID=" + StudentId, "Attendance");
        //        if (D.Rows.Count > 0)
        //            GivenSem = D.Rows[0]["Semester"].ToString();
        //    }

        //    DataTable Fees = ExecuteMe.Select("Select Amount,Col3,MinEmp from fee_management.messstructure where Session=(Select `Session` from gla_student_management.student_master where Student_ID='" + StudentId + "') AND FIND_IN_SET('" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "',CampusCodes)", "Fee");
        //    FeeStructure F = new FeeStructure();
        //    if (Fees.Rows.Count > 0)
        //    {
        //        F.Found = true;
        //        F.StudentID = StudentId;
        //        F.FeeSes = MessSes;
        //        F.FeeSem = GivenSem;
        //        F.FeeType = "Mess";
        //        F.PaymentMode = "Gen - Full - Reg";
        //        F.Full = Fees.Rows[0]["Amount"].ToString();

        //        F.Half = "0";

        //        F.SecurityAmount = "0";
        //        F.PartPayment = "0";
        //        F.Rebate = "0";

        //        F.Extra1R = "0";
        //        F.Extra2R = "0";
        //        F.AlumniR = "0";
        //        F.RemarkSeaterStopage = "";
        //        F.MinAmount = Fees.Rows[0]["Col3"].ToString();
        //        F.MinEmpAmount = Fees.Rows[0]["MinEmp"].ToString();
        //    }
        //    else
        //    {
        //        F.StudentID = StudentId;
        //        F.FeeSes = MessSes;
        //        F.FeeSem = GivenSem;
        //        F.FeeType = "Mess";
        //        F.PaymentMode = "Gen - Full - Reg";

        //        F.Full = "0";
        //        F.Half = "0";

        //        F.SecurityAmount = "0";
        //        F.PartPayment = "0";
        //        F.Rebate = "0";

        //        F.Extra1R = "0";
        //        F.Extra2R = "0";
        //        F.AlumniR = "0";
        //        F.RemarkSeaterStopage = "";
        //        F.Found = false;
        //        F.MinAmount = "0";
        //        F.MinEmpAmount = "0";
        //    }

        //    return F;
        //}

        //public static FeeStructure GetBusFeeStructureForGivenSem(string StudentId, string BusSes, string Stopage, string GivenSem)
        //{
        //    if (GivenSem == "")
        //    {
        //        DataTable D = ExecuteMe.Select("SELECT Semester from student_semester where Student_ID=" + StudentId, "Attendance");
        //        if (D.Rows.Count > 0)
        //            GivenSem = D.Rows[0]["Semester"].ToString();
        //    }
        //    DataTable Fees = ExecuteMe.Select("Select Col1,Col3,MinEmp from stopages where Stopages='" + Stopage + "' And Col2='" + BusSes + "'  AND FIND_IN_SET('" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "',CampusCodes)", "Fee");
        //    FeeStructure F = new FeeStructure();
        //    if (Fees.Rows.Count > 0)
        //    {
        //        F.Found = true;
        //        F.StudentID = StudentId;
        //        F.FeeSes = BusSes;
        //        F.FeeSem = GivenSem;
        //        F.FeeType = "Bus";
        //        F.PaymentMode = "Gen - Full - Reg";
        //        F.Full = Fees.Rows[0]["Col1"].ToString();

        //        F.Half = "0";

        //        F.SecurityAmount = "0";
        //        F.PartPayment = "0";
        //        F.Rebate = "0";

        //        F.Extra1R = "0";
        //        F.Extra2R = "0";
        //        F.AlumniR = "0";
        //        F.RemarkSeaterStopage = "";

        //        F.MinAmount = Fees.Rows[0]["Col3"].ToString();
        //        F.MinEmpAmount = Fees.Rows[0]["MinEmp"].ToString();

        //    }
        //    else
        //    {
        //        F.StudentID = StudentId;
        //        F.FeeSes = BusSes;
        //        F.FeeSem = GivenSem;
        //        F.FeeType = "Bus";
        //        F.PaymentMode = "Gen - Full - Reg";

        //        F.Full = "0";
        //        F.Half = "0";

        //        F.SecurityAmount = "0";
        //        F.PartPayment = "0";
        //        F.Rebate = "0";

        //        F.Extra1R = "0";
        //        F.Extra2R = "0";
        //        F.AlumniR = "0";
        //        F.RemarkSeaterStopage = "";
        //        F.Found = false;

        //        F.MinAmount = "0";
        //        F.MinEmpAmount = "0";
        //    }

        //    return F;
        //}

        #endregion

        #region updated fee related code, past on 15-07-2022

        public static CourseBasicCondition GetStudentOrCourseBasicConditions(string UsedFor, string StudentID = "", string CCode = "", string Sem = "", string AdmitType = "Old")
        {
            CourseBasicCondition CBC = new CourseBasicCondition();
            CBC.Found = false;
            CBC.IsPO = false;
            CBC.StudentSession = "";
            CBC.Semester = "";
            if (UsedFor == "Student" && StudentID.Length <= 0) return CBC;
            if (UsedFor == "Course" && (CCode.Length <= 0 || Sem.Length <= 0)) return CBC;
            if (UsedFor != "Student" && UsedFor != "Course") return CBC;

            string curAMSSession = string.Empty;

            //When API Use this method then Session is null
            if (HttpContext.Current.Session == null)
            {
                DataTable dtSes = ExecuteMe.Select("SELECT CurrentSession FROM student_semester A,campus_session_mapping B WHERE A.CampusCode=B.CampusCode and A.AdmissionSubSession=B.AdmissionSubSession AND B.IsActive=1 AND ApplicationCode=0 AND Student_ID=" + StudentID + "", Connection.Attendance.ToString());
                curAMSSession = dtSes.Rows[0][0].ToString();
            }
            else
            {
                curAMSSession = HttpContext.Current.Session[Application.AMS.ToString()].ToString();
            }

            string Q = "";
            if (UsedFor == "Student") Q = "SELECT B.Course_Code,RegFineAfterClose,A.Semester,IF(MySes>='" + curAMSSession + "',MySes,'NA') as 'StudentSession',CourseSession,'" + curAMSSession + "' as 'CurSession',CAST(if(StartOn is not NULL,if(StartOn<=DATE(now()),if(EndOn is NULL,'Open',if(EndOn>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'RegStatus',DATE_FORMAT(StartOn,'%d.%m.%Y') 'RegStart',DATE_FORMAT(EndOn,'%d.%m.%Y') 'RegClose',CAST(if(FineAfter is not NULL,if(DATE_ADD(FineAfter,INTERVAL 1 DAY)<=DATE(now()),'Open','Soon'),'NF') as CHAR) as 'FineStatus',DATE_FORMAT(DATE_ADD(FineAfter,INTERVAL 1 DAY),'%d.%m.%Y') 'FineStart',CAST( IF((IFNULL( IF( DATEDIFF(now(),FineAfter)>0,DATEDIFF(now(),FineAfter),0) ,0)*IF(HowMuch is NULL,0,HowMuch)+PrevTotalFine)>MaxFine,MaxFine,(IFNULL(IF( DATEDIFF(now(),FineAfter)>0,DATEDIFF(now(),FineAfter),0),0) *IF(HowMuch is NULL,0,HowMuch)+PrevTotalFine)) as CHAR) 'Fine',CAST(if(ClassStart is not NULL,if(ClassStart<=DATE(now()),if(ClassClosed is NULL,'Open',if(ClassClosed>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'ClassStatus',DATE_FORMAT(ClassStart,'%d.%m.%Y') 'ClassStart',DATE_FORMAT(ClassClosed,'%d.%m.%Y') 'ClassEnd',CAST(if(FeeStart is not NULL,if(FeeStart<=DATE(now()),if(FeeClosed is NULL,'Open',if(FeeClosed>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'FeeStatus',DATE_FORMAT(FeeStart,'%d.%m.%Y') 'FeeStart',DATE_FORMAT(FeeClosed,'%d.%m.%Y') 'FeeEnd',LockHostel,LockWeb,LockBookBal,LockLibFine,FillFeedback,HowMuch,MaxFine,HostDue,MessDue,BusDue,AllowAcadSem,HostelStatus,AllowHostelSem,AllowMessSem,AllowBusSem from student_semester A, course_reg B where A.CampusCode=B.CampusCode and A.AdmissionSubSession=B.AdmissionSubSession and A.Student_ID=" + StudentID + " And A.Course_Code=B.Course_Code " + (AdmitType == "Old" ? " And A.Semester=B.Semester" : " And B.Semester=IF(A.Semester='I',A.Semester,CONCAT(A.Semester,'-Lateral'))");

            if (UsedFor == "Course") Q = "SELECT B.Course_Code,RegFineAfterClose,'' as 'Semester','NA' as 'StudentSession',CourseSession,'" + curAMSSession + "' as 'CurSession',CAST(if(StartOn is not NULL,if(StartOn<=DATE(now()),if(EndOn is NULL,'Open',if(EndOn>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'RegStatus',DATE_FORMAT(StartOn,'%d.%m.%Y') 'RegStart',DATE_FORMAT(EndOn,'%d.%m.%Y') 'RegClose',CAST(if(FineAfter is not NULL,if(DATE_ADD(FineAfter,INTERVAL 1 DAY)<=DATE(now()),'Open','Soon'),'NF') as CHAR) as 'FineStatus',DATE_FORMAT(DATE_ADD(FineAfter,INTERVAL 1 DAY),'%d.%m.%Y') 'FineStart',CAST( IF((IFNULL( IF( DATEDIFF(now(),FineAfter)>0,DATEDIFF(now(),FineAfter),0) ,0)*IF(HowMuch is NULL,0,HowMuch)+PrevTotalFine)>MaxFine,MaxFine,(IFNULL(IF( DATEDIFF(now(),FineAfter)>0,DATEDIFF(now(),FineAfter),0),0) *IF(HowMuch is NULL,0,HowMuch)+PrevTotalFine)) as CHAR) 'Fine',CAST(if(ClassStart is not NULL,if(ClassStart<=DATE(now()),if(ClassClosed is NULL,'Open',if(ClassClosed>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'ClassStatus',DATE_FORMAT(ClassStart,'%d.%m.%Y') 'ClassStart',DATE_FORMAT(ClassClosed,'%d.%m.%Y') 'ClassEnd',CAST(if(FeeStart is not NULL,if(FeeStart<=DATE(now()),if(FeeClosed is NULL,'Open',if(FeeClosed>=DATE(now()),'Open','Closed')),'Soon'),'NF') as CHAR) as 'FeeStatus',DATE_FORMAT(FeeStart,'%d.%m.%Y') 'FeeStart',DATE_FORMAT(FeeClosed,'%d.%m.%Y') 'FeeEnd',LockHostel,LockWeb,LockBookBal,LockLibFine,FillFeedback,HowMuch,MaxFine,HostDue,MessDue,BusDue,AllowAcadSem,HostelStatus,AllowHostelSem,AllowMessSem,AllowBusSem from course_reg B where B.Course_Code=" + CCode + " And B.Semester='" + Sem + "' and B.CampusCode=" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + " AND B.AdmissionSubSession='" + HttpContext.Current.Session["AdmissionSubSession"].ToString() + "'";

            DataTable D = ExecuteMe.Select(Q, "Attendance");
            if (D.Rows.Count > 0)
            {
                CBC.Found = true;
                CBC.CourseCode = D.Rows[0]["Course_Code"].ToString();
                CBC.RegFineAfterClose = D.Rows[0]["RegFineAfterClose"].ToString();
                CBC.Semester = D.Rows[0]["Semester"].ToString();
                CBC.StudentSession = D.Rows[0]["StudentSession"].ToString();
                CBC.CourseSession = D.Rows[0]["CourseSession"].ToString();
                CBC.CurSession = D.Rows[0]["CurSession"].ToString();
                CBC.RegStatus = D.Rows[0]["RegStatus"].ToString();
                CBC.RegStart = D.Rows[0]["RegStart"].ToString();
                CBC.RegClose = D.Rows[0]["RegClose"].ToString();
                CBC.FineStatus = D.Rows[0]["FineStatus"].ToString();
                CBC.FineStart = D.Rows[0]["FineStart"].ToString();
                CBC.HowMuch = D.Rows[0]["HowMuch"].ToString();
                CBC.MaxFine = D.Rows[0]["MaxFine"].ToString();
                CBC.Fine = D.Rows[0]["Fine"].ToString();
                CBC.ClassStatus = D.Rows[0]["ClassStatus"].ToString();
                CBC.ClassStart = D.Rows[0]["ClassStart"].ToString();
                CBC.ClassEnd = D.Rows[0]["ClassEnd"].ToString();
                CBC.FeeStatus = D.Rows[0]["FeeStatus"].ToString();
                CBC.FeeStart = D.Rows[0]["FeeStart"].ToString();
                CBC.FeeEnd = D.Rows[0]["FeeEnd"].ToString();

                CBC.LockHostel = D.Rows[0]["LockHostel"].ToString();
                CBC.LockWeb = D.Rows[0]["LockWeb"].ToString();
                CBC.LockBookBal = D.Rows[0]["LockBookBal"].ToString();
                CBC.LockLibFine = D.Rows[0]["LockLibFine"].ToString();
                CBC.FillFeedback = D.Rows[0]["FillFeedback"].ToString();
                CBC.HostDue = D.Rows[0]["HostDue"].ToString();
                CBC.MessDue = D.Rows[0]["MessDue"].ToString();
                CBC.BusDue = D.Rows[0]["BusDue"].ToString();
                CBC.AllowAcadSem = D.Rows[0]["AllowAcadSem"].ToString();
                CBC.HostelStatus = D.Rows[0]["HostelStatus"].ToString();


                CBC.AllowHostelSem = D.Rows[0]["AllowHostelSem"].ToString();
                CBC.AllowMessSem = D.Rows[0]["AllowMessSem"].ToString();
                CBC.AllowBusSem = D.Rows[0]["AllowBusSem"].ToString();
            }
            return CBC;
        }
        public static void GetHostelBasicInfo(string StudentId, string MyHostSession, out string ForSem, out string MyAdmitMode, out string CourseCode, out string Gender, out int CampusCode)
        {
            DataTable IsDifferentSes = ExecuteMe.Select("select CAST(SUBSTRING_INDEX('" + MyHostSession + "','-',1) as UNSIGNED)-CAST(SUBSTRING_INDEX(MySes,'-',1) as UNSIGNED) 'IncrementInYear' from gla_student_management.student_semester where Student_ID=" + StudentId, "Fee");

            DataTable CurSem = ExecuteMe.Select("Select Course_Code,Semester,C.Col1 as 'AdmitMode',Gender,B.CampusCode from student_master A, student_semester B , student_admission_extra_details C where A.Student_ID=B.Student_ID And B.Student_ID=C.Student_ID And A.Student_ID=" + StudentId, "Attendance");
            ForSem = CurSem.Rows[0]["Semester"].ToString();
            CourseCode = CurSem.Rows[0]["Course_Code"].ToString();
            MyAdmitMode = CurSem.Rows[0]["AdmitMode"].ToString();
            Gender = CurSem.Rows[0]["Gender"].ToString().ToUpper();
            CampusCode = string.IsNullOrWhiteSpace(CurSem.Rows[0]["CampusCode"].ToString()) ? 0 : Convert.ToInt32(CurSem.Rows[0]["CampusCode"].ToString());

            if (IsDifferentSes.Rows.Count > 0 && IsDifferentSes.Rows[0][0].ToString() != "" && Convert.ToInt32(IsDifferentSes.Rows[0][0].ToString()) > 0)
            {
                DataTable IsNewAdmission = ExecuteMe.Select("Select * from gla_student_management.student_master where `Session`='" + MyHostSession + "' And Student_ID=" + StudentId, "Attendance");
                if (IsNewAdmission.Rows.Count <= 0)
                {
                    DataTable dt21111 = ExecuteMe.Select("Select B.Course_Code,B.Semester from (Select DISTINCT B.Course_Code,MyYearNum from student_semester A, semtocourse B where A.Course_Code=B.Course_Code And A.Semester=B.Semester And A.Student_ID=" + StudentId + ") A , semtocourse B where A.Course_Code=B.Course_Code And B.MyYearNum=A.MyYearNum+" + IsDifferentSes.Rows[0][0].ToString() + " ORDER BY B.MyYearNum,B.MySemNum LIMIT 1", "Attendance");
                    if (dt21111.Rows.Count > 0)
                    {
                        ForSem = dt21111.Rows[0]["Semester"].ToString();
                    }
                    else
                    {
                        ForSem = "PO";
                    }
                }
            }
        }
        public static List<string> GetHostelSeater(string StudentId, string HostSes, bool IsLastSes, out string ForSem, out List<object> HostelList, out int CampusCode)
        {
            List<string> L = new List<string>();
            ForSem = "";
            string MyAdmitMode = "";
            string CourseCode = "";
            string Gender = "";
            CampusCode = 0;
            GetHostelBasicInfo(StudentId, HostSes, out ForSem, out MyAdmitMode, out CourseCode, out Gender, out CampusCode);


            var param = GetStudentFeeStructureParam(FeeStructureMode.New, FeeHead.Hostel, "All", StudentId, HostSes, ForSem);

            var dataSet = ExecuteMe.Select(SQL.SQL_PROCEDURE_GetStudentFeeStructure, Connection.Attendance.ToString(), param);

            L.Add("No");

            if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)

                foreach (DataRow DR in dataSet.Tables[0].Rows)
                {
                    L.Add(DR["Category"].ToString());
                }


            DataTable CourseBranch = ExecuteMe.Select("SELECT DISTINCT TRIM(SUBSTRING_INDEX(Tag,'-',1)) 'Course',IF(Tag not like '%-%',Tag,TRIM(REPLACE(REPLACE(Tag,SUBSTRING_INDEX(Tag,'-',1),''),'-',''))) 'Branch',B.MyYear from gla_student_management.course A, gla_student_management.semtocourse B where A.`Code`=B.Course_Code And Semester='" + ForSem + "' And A.`Code`=" + CourseCode, "Attendance");
            string HostName = "";


            if (CourseBranch.Rows.Count > 0) HostName = GetHostelName(HostSes, CourseBranch.Rows[0]["Course"].ToString(), CourseBranch.Rows[0]["Branch"].ToString(), CourseBranch.Rows[0]["MyYear"].ToString(), Gender.ToString().ToUpper() == "MALE" ? "Boys" : "Girls", CampusCode);
            HostelList = new List<object>();


            if (HostName.Length > 0)
                HostName = "'No Hostel'," + HostName;
            else
            {
                HostName = "'No Hostel'";
            }

            if (HostName.Length > 0)
            {
                DataTable Hostels = ExecuteMe.Select("SELECT `Name`," + (IsLastSes == false ? "HostelGroupNo" : "HostelGroupNoLast") + " as 'HostelGroupNo'," + (IsLastSes == false ? "A.PaymentGroupNo" : "A.PaymentGroupNoLast") + " as 'PaymentGroupNo',A.HostelSeater from gla_student_management.hostel_name A, fee_management.client_codes B where HostelStatus='Active' And FIND_IN_SET(" + CampusCode + ",A.CampusCodes) And FIND_IN_SET(" + CampusCode + ",B.CampusCodes) And UPPER(`For`)='" + Gender.ToUpper() + "' And B.`Status`='Active' And  FIND_IN_SET(B.PaymentGroupNo," + (IsLastSes == false ? "A.PaymentGroupNo" : "A.PaymentGroupNoLast") + ") " + (IsLastSes == false ? " And `Name` in (" + HostName + ")" : "") + " GROUP BY A.`Name` Order By " + (IsLastSes == false ? "FIELD(A.Name," + HostName + ")" : "A.Name"), "Fee");
                foreach (DataRow DR in Hostels.Rows)
                {
                    HostelList.Add(new
                    {
                        Text = DR["Name"],
                        Value = DR["Name"] + "#" + DR["HostelGroupNo"] + "#" + DR["PaymentGroupNo"] + "#" + DR["HostelSeater"].ToString()
                    });
                }
            }

            return L;
        }
        public static FeeStructure GetHostelSeaterBasedFee(string StudentId, string HostSes, string Seater, out string ForSem)
        {
            List<string> L = new List<string>();
            ForSem = "";
            string MyAdmitMode = "";
            string CourseCode = "";
            string Gender = "";
            int CampusCode = 0;
            GetHostelBasicInfo(StudentId, HostSes, out ForSem, out MyAdmitMode, out CourseCode, out Gender, out CampusCode);

            return GetNewFeeStructure(FeeStructureMode.New, FeeHead.Hostel, Seater, StudentId, HostSes, ForSem);
        }
        public static FeeStructure GetHostelSeaterBasedFeeForGivenSem(string StudentId, string HostSes, string Seater, string GivenSem)
        {
            string ForSem = "";
            string MyAdmitMode = "";
            string CourseCode = "";
            string Gender = "";
            int CampusCode = 0;

            GetHostelBasicInfo(StudentId, HostSes, out ForSem, out MyAdmitMode, out CourseCode, out Gender, out CampusCode);

            GivenSem = string.IsNullOrWhiteSpace(GivenSem) ? ForSem : GivenSem;

            if (Seater.Contains("#"))
            {
                Seater = Seater.Split('#')[1];
            }
            return GetNewFeeStructure(FeeStructureMode.New, FeeHead.Hostel, Seater, StudentId, HostSes, GivenSem);
        }
        public static FeeStructure GetAcademicFeeStructureForGivenSem(string StudentId, string Ses, string GivenSem)
        {
            return GetNewFeeStructure(FeeStructureMode.New, FeeHead.Academic, string.Empty, StudentId, Ses, GivenSem);
        }
        public static FeeStructure GetAcademicFeeStructureForGivenSemWiseRequired(string StudentId, string AcadSes, string GivenSem, out string MinBalance)
        {
            MinBalance = "0";
            int CanDues = 0;
            int Dues = 0;

            FeeStructure F = GetAcademicFeeStructureForGivenSem(StudentId, AcadSes, "");

            Dues = Convert.ToInt32(F.Full) + Convert.ToInt32(F.PartPayment) + Convert.ToInt32(F.AlumniR) + Convert.ToInt32(F.Extra1R) + Convert.ToInt32(F.Extra2R);
            if (Dues > 0)
            {
                CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", StudentId);
                if (CBC.Found && CBC.AllowAcadSem == "1") CanDues = Convert.ToInt32(F.Half) + Convert.ToInt32(Convert.ToInt32(F.PartPayment) / 2);
            }

            if (CanDues >= Dues)
            {
                MinBalance = "0";
            }
            else
            {
                MinBalance = (Dues - CanDues).ToString();
            }

            return F;
        }


        public static int GetInProcessAmount(string studentId, string feeType, string session)
        {
            DataTable dt = MyConnections.Select($"SELECT IFNULL(SUM(Amount),0)  from fee_management.payment_transactions where `Status`='In-Process' AND `Session`='{session}' AND ChallanFor='{feeType}' AND Student_ID='{studentId}' AND Remark=''", "Fee");
            if (dt.Rows.Count > 0 && dt.Rows[0][0] != null && dt.Rows[0][0].ToString() != "")
            {
                return Convert.ToInt32(dt.Rows[0][0]);
            }
            return 0;

        }

        public static List<FeeStructureAndStatus> StudentCurrentFeeStructureWithStatus(string StudentID, string WhichAccount = "")
        {
            List<FeeStructureAndStatus> sList = new List<FeeStructureAndStatus>();
            CourseBasicCondition CBC = Export.GetStudentOrCourseBasicConditions("Student", StudentID);
            if (CBC.Found == false)
            {
                DataTable S = ExecuteMe.Select("SELECT MySes,'" + GetCurrentSession(StudentID, Application.AMS) + "' as CurSession,Semester from student_semester where Student_ID=" + StudentID, "Attendance");
                if (S.Rows.Count > 0)
                {
                    CBC.Found = true;
                    if (S.Rows[0]["Semester"].ToString() == "PO") CBC.IsPO = true;
                    else
                    {
                        CBC.IsPO = false;
                    }
                    CBC.CourseSession = S.Rows[0]["CurSession"].ToString();
                    CBC.StudentSession = S.Rows[0]["MySes"].ToString();
                    CBC.CurSession = S.Rows[0]["CurSession"].ToString();
                    CBC.AllowAcadSem = "0";
                    CBC.AllowHostelSem = "0";
                    CBC.AllowMessSem = "0";
                    CBC.AllowBusSem = "0";
                }
            }
            if (CBC.Found && CBC.StudentSession != "NA")
            {
                string fullHalfScholarship = "Half";
                DataTable dtFullHalf = ExecuteMe.Select("SELECT IF(A.MySemNum is null or A.MySemNum=MAX(B.MySemNum),'Full','Half') FROM (SELECT A.Course_Code,A.Semester,MySes,B.MyYear,MySemNum,MyYearNum FROM student_semester A,semtocourse B WHERE A.Course_Code=B.Course_Code AND A.Semester=B.Semester AND Student_ID=" + StudentID + ") A,semtocourse B WHERE A.Course_Code=B.Course_Code AND A.MyYearNum=B.MyYearNum ", "Attendance");
                if (dtFullHalf.Rows.Count > 0)
                {
                    DataTable dtFullHalfCheck = ExecuteMe.Select("SELECT * FROM fee_management.fee_stored WHERE `Session`='" + CBC.StudentSession + "' AND Student_ID=" + StudentID + " AND Type='Gen - Full - Reg' AND FeeOf='Academic';", "Attendance");
                    if (dtFullHalfCheck.Rows.Count > 0)
                    {
                        fullHalfScholarship = "Full";
                    }
                    else
                    {
                        fullHalfScholarship = dtFullHalf.Rows[0][0].ToString();
                    }
                }


                DataTable dt = ExecuteMe.Select("select Half,ExtraRequired,FeeOf as 'Type',IF(Type like '%Half%','Half','Full') as 'Mode',CAST(IF(Type like '%Half%',(Half*2+ExtraRequired),`Full`)+AlumniR+Extra1R+Extra2R+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount) as CHAR) 'Required',CAST((IF(Paid is NULL,0,Paid)+IF(Security is NULL,0,Security)+IF(Alumni is NULL,0,Alumni)+IF(Extra1 is NULL,0,Extra1)+IF(Extra2 is NULL,0,Extra2)-IF(Excess is NULL,0,Excess)) as CHAR) 'Deposit',IF(Rebate is NULL,0,IF(FeeOf='Academic' AND 'Half'='" + fullHalfScholarship + "',Rebate/2,Rebate)) 'Scholarship',CAST(IF(Type like '%Half%',(Half*2+ExtraRequired),`Full`)+AlumniR+Extra1R+Extra2R+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount)-IF(Paid is NULL,0,Paid)-IF(Rebate is NULL,0,IF(FeeOf='Academic' AND 'Half'='" + fullHalfScholarship + "',Rebate/2,Rebate))-Alumni-Extra1-Extra2-IF(Security is NULL,0,Security)+IF(Excess is NULL,0,Excess) as CHAR) 'Dues',CAST(ROUND(Half+ExtraRequired/2,0) as CHAR)  'CanDues',IF(BroughtDown>0,BroughtDown,0) 'OpenDue',IF(BroughtDown<0,ABS(BroughtDown),0) 'OpenBal',CAST(ROUND(Full/2,0) as CHAR)  'CanDuesFromFull' from fee_management.fee_stored where Student_ID='" + StudentID + "' And `Session`='" + CBC.StudentSession + "' " + (WhichAccount == "" ? "" : "FeeOf='" + WhichAccount + "'") + " ORDER BY FeeOf", "Attendance");
                for (int i = 0; i < dt.Rows.Count; i++)
                {



                    int annualbal = Convert.ToInt32(dt.Rows[i]["Required"].ToString()) - (Convert.ToInt32(dt.Rows[i]["Deposit"].ToString()) + Convert.ToInt32(dt.Rows[i]["Scholarship"].ToString()));

                    if (annualbal <= 0) annualbal = 0;

                    int sembal = annualbal;
                    string allowcanbal = "0";
                    switch (dt.Rows[i]["Type"].ToString())
                    {
                        case "Academic":
                            if (CBC.AllowAcadSem == "1" && dt.Rows[i]["Mode"].ToString() != "Full")
                            {
                                sembal = sembal - Convert.ToInt32(dt.Rows[i]["CanDues"].ToString());
                                if (sembal <= 0) sembal = 0;
                                allowcanbal = "1";
                            }
                            break;

                        case "Hostel":
                            if (CBC.AllowHostelSem == "1")
                            {
                                sembal = sembal - Convert.ToInt32(dt.Rows[i]["CanDuesFromFull"].ToString());
                                if (sembal <= 0) sembal = 0;
                                allowcanbal = "1";
                            }
                            break;

                        case "Mess":
                            if (CBC.AllowMessSem == "1")
                            {
                                sembal = sembal - Convert.ToInt32(dt.Rows[i]["CanDuesFromFull"].ToString());
                                if (sembal <= 0) sembal = 0;
                                allowcanbal = "1";
                            }
                            break;

                        case "Bus":
                            if (CBC.AllowBusSem == "1")
                            {
                                sembal = sembal - Convert.ToInt32(dt.Rows[i]["CanDuesFromFull"].ToString());
                                if (sembal <= 0) sembal = 0;
                                allowcanbal = "1";
                            }
                            break;

                    }
                    sList.Add(new FeeStructureAndStatus
                    {
                        CanBalanceAllowed = allowcanbal,
                        FeeType = dt.Rows[i]["Type"].ToString(),
                        FeeMode = dt.Rows[i]["Mode"].ToString() == "Full" ? "Full Payment" : "Two Installment",
                        Required = dt.Rows[i]["Required"].ToString(),
                        Deposite = dt.Rows[i]["Deposit"]?.ToString() ?? "0",
                        Scholership = dt.Rows[i]["Scholarship"].ToString(),
                        CanDues = dt.Rows[i]["CanDues"].ToString(),
                        Dues = dt.Rows[i]["Dues"].ToString(),
                        Balance = annualbal.ToString(),
                        SemBalance = sembal.ToString(),
                        Status = annualbal > 0 ? "Dues" : "No Dues",
                        SemStatus = sembal > 0 ? "Dues" : "No Dues",

                        OpenBal = dt.Rows[i]["OpenBal"].ToString(),
                        OpenDue = dt.Rows[i]["OpenDue"].ToString(),

                        CanDuesFromFull = dt.Rows[i]["CanDuesFromFull"].ToString(),
                    });
                }

                //If Academic Fee Structure Not Created Yet
                //if (CBC.IsPO == false && sList.Where(S => (S.FeeType == "Academic" || (S.FeeType=="Exam" && S.Required!="0"))).Count() <= 0){
                if (CBC.IsPO == false && sList.Where(S => (S.FeeType == "Academic")).Count() <= 0)
                {
                    FeeStructure F = GetAcademicFeeStructureForGivenSem(StudentID, CBC.StudentSession, CBC.Semester);
                    if (F.Found)
                    {
                        int annualbal = Convert.ToInt32(F.Full) + Convert.ToInt32(F.PartPayment) + Convert.ToInt32(F.AlumniR) + Convert.ToInt32(F.Extra1R) + Convert.ToInt32(F.Extra2R) + Convert.ToInt32(F.SecurityAmount);
                        if (annualbal <= 0) annualbal = 0;
                        int sembal = annualbal;
                        if (CBC.AllowAcadSem == "1")
                        {
                            sembal = sembal - (Convert.ToInt32(F.Half) + (Convert.ToInt32(F.PartPayment) / 2));
                            if (sembal <= 0) sembal = 0;
                        }
                        sList.Add(new FeeStructureAndStatus
                        {
                            FeeType = "Academic",
                            FeeMode = "Two Installment",
                            Required = annualbal.ToString(),
                            Deposite = "0",
                            Scholership = "0",
                            CanDues = "0",
                            Dues = annualbal.ToString(),
                            Balance = annualbal.ToString(),
                            SemBalance = sembal.ToString(),
                            Status = annualbal > 0 ? "Dues" : "No Dues",
                            SemStatus = sembal > 0 ? "Dues" : "No Dues",


                            OpenBal = "0",
                            OpenDue = "0",
                        });
                    }
                }
            }
            return sList;
        }
        public static FeeStructure GetMessFeeStructureForGivenSem(string StudentId, string Ses, string GivenSem)
        {
            return GetNewFeeStructure(FeeStructureMode.New, FeeHead.Mess, string.Empty, StudentId, Ses, GivenSem);
        }
        public static FeeStructure GetBusFeeStructureForGivenSem(string StudentId, string Ses, string Stopage, string GivenSem)
        {
            return GetNewFeeStructure(FeeStructureMode.New, FeeHead.Bus, Stopage, StudentId, Ses, GivenSem);
        }

        public static FeeStructure GetNewFeeStructure(FeeStructureMode feeStructureMode, FeeHead feeHead, string Seater, string StudentId, string Ses, string Sem)
        {
            Sem = !string.IsNullOrWhiteSpace(Sem) ? Sem : GetStudentCurrentSem(StudentId);

            var param = GetStudentFeeStructureParam(feeStructureMode, feeHead, Seater, StudentId, Ses, Sem);

            var dataSet = ExecuteMe.Select(SQL.SQL_PROCEDURE_GetStudentFeeStructure, Connection.Attendance.ToString(), param);
            FeeStructure F = new FeeStructure();


            if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
            {
                DataTable Fees = dataSet.Tables[0];
                F.FeeHead = feeHead.ToString();
                F.Found = true;
                F.StudentID = feeStructureMode == FeeStructureMode.CourseBased ? "No" : StudentId;
                F.FeeSes = Ses;
                F.FeeSem = Sem;
                F.FeeType = feeStructureMode.ToString();
                F.PaymentMode = "Gen - Full - Reg";
                F.Full = Fees.Rows[0]["Full"].ToString();
                F.Half = Fees.Rows[0]["Half"].ToString();

                F.SecurityAmount = Fees.Rows[0]["Security"].ToString();
                F.PartPayment = Fees.Rows[0]["ExtraRequired"].ToString();
                F.Rebate = Fees.Rows[0]["Rebate"].ToString();

                F.Extra1R = Fees.Rows[0]["Extra1"].ToString();
                F.Extra2R = Fees.Rows[0]["Extra2"].ToString();
                F.AlumniR = Fees.Rows[0]["Alumni"].ToString();
                F.RemarkSeaterStopage = Seater;

                F.MinAmount = Fees.Rows[0]["MinStu"].ToString();
                F.MinEmpAmount = Fees.Rows[0]["MinEmp"].ToString();
            }
            else
            {
                F.Found = false;
                F.FeeHead = feeHead.ToString();
                F.FeeType = feeStructureMode == FeeStructureMode.CourseBased ? "No" : StudentId;
                F.StudentID = StudentId;
                F.FeeSes = Ses;
                F.FeeSem = Sem;
                F.FeeType = "Hostel";
                F.PaymentMode = "Gen - Full - Reg";
                F.Full = "0";
                F.Half = "0";

                F.SecurityAmount = "0";
                F.PartPayment = "0";
                F.Rebate = "0";

                F.Extra1R = "0";
                F.Extra2R = "0";
                F.AlumniR = "0";
                F.RemarkSeaterStopage = Seater;

                F.MinAmount = "0";
                F.MinEmpAmount = "0";
            }

            return F;
        }
        private static List<string> GetStudentFeeStructureParam(FeeStructureMode feeStructureMode, FeeHead feeHead, string Category, string studentId, string session, string sem)
        {
            var param = new List<string>();
            param.Add($"PMode#{feeStructureMode.ToString()}");
            param.Add($"PAccount#{feeHead.ToString()}");
            param.Add($"PCategory#{Category}");
            param.Add($"PStudentID#{studentId}");
            param.Add($"PSession#{session}");
            param.Add($"PSemester#{sem}");
            return param;
        }
        private static string GetStudentCurrentSem(string StudentId)
        {
            DataTable D = ExecuteMe.Select("SELECT Semester from student_semester where Student_ID=" + StudentId, "Attendance");
            if (D.Rows.Count > 0)
                return D.Rows[0]["Semester"].ToString();

            return string.Empty;
        }
        public static string GetHostelName(string HostSes, string Course, string Branch, string MyYear, string GenderType, int CampusCode)
        {
            string hostels = "";

            DataTable HostelSetting = ExecuteMe.Select("Select GROUP_CONCAT(DISTINCT CHAR(39),hname,CHAR(39)) 'Hostel' from (Select A.hname,A.GroupNo,MAX(Seat) 'Seat',SUM(occupied) 'Occupied' from hostel.hostelmaster_setting_sessionwise A,(Select DISTINCT hname,GroupNo,`session` from hostel.hostelmaster_setting_sessionwise where FIND_IN_SET(" + CampusCode + ",CampusCodes) And ((course='" + Course + "' or course='All') And (branch='" + Branch + "' or branch='All') And (`year`='" + MyYear + "' or `year`='All')) And htype='" + GenderType + "'  AND `session`='" + HostSes + "' GROUP BY hname,GroupNo ) B where A.hname=B.hname And A.GroupNo=B.GroupNo  AND A.`session`=B.`session` GROUP BY A.hname,A.GroupNo) A ", "Attendance");
            if (HostelSetting.Rows.Count > 0 && HostelSetting.Rows[0][0].ToString().Length > 0)
            {
                hostels = HostelSetting.Rows[0][0].ToString();
            }
            else
            {
                HostelSetting = ExecuteMe.Select("Select GROUP_CONCAT(DISTINCT CHAR(39),hname,CHAR(39)) 'Hostel' from (Select A.hname,A.GroupNo,MAX(Seat) 'Seat',SUM(occupied) 'Occupied' from hostel.hostelmaster_setting A,(Select DISTINCT hname,GroupNo from hostel.hostelmaster_setting where FIND_IN_SET(" + CampusCode + ",CampusCodes) And  ((course='" + Course + "' or course='All') And (branch='" + Branch + "' or branch='All') And (`year`='" + MyYear + "' or `year`='All')) And htype='" + GenderType + "' GROUP BY hname,GroupNo ) B where A.hname=B.hname And A.GroupNo=B.GroupNo GROUP BY A.hname,A.GroupNo) A ", "Attendance");
                if (HostelSetting.Rows.Count > 0 && HostelSetting.Rows[0][0].ToString().Length > 0)
                {
                    hostels = HostelSetting.Rows[0][0].ToString();
                }
            }
            return hostels;
        }
        #endregion



        public static bool HostelMessCheckNow(string DueType, string Ses, string StuId)
        {
            bool HostelMessCheck = true;
            DataTable HostelTaken = ExecuteMe.Select("SELECT `Status` from hostel.hostelmaster where `session`='" + Ses + "' And StuId='" + StuId + "' and Status in ('Booked','Reported')", "Attendance");
            if (HostelTaken.Rows.Count <= 0)
            {
                HostelMessCheck = false;
            }
            //if (HostelTaken.Rows.Count > 0)
            //{
            //    if (DueType == "Reported")
            //    {
            //        if (HostelTaken.Rows[0]["Status"].ToString() != "Reported")
            //        {
            //            HostelMessCheck = false;
            //        }
            //    }
            //    else
            //    {
            //        if (DueType == "Booked")
            //        {
            //            if (HostelTaken.Rows[0]["Status"].ToString() != "Reported" && HostelTaken.Rows[0]["Status"].ToString() != "Booked")
            //            {
            //                HostelMessCheck = false;
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    HostelMessCheck = false;
            //}
            return HostelMessCheck;
        }
        public static void Graducation_Marksheet(string id, string ccode, string ses, string atechid)
        {
            MySqlConnection conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            {
                MySqlDataAdapter da2file31 = new MySqlDataAdapter("Select * from gla_student_management.student_extra_documents where Student_ID='" + id + "'", conLinq);
                DataTable dt2file311 = new DataTable();
                da2file31.Fill(dt2file311);

                if (dt2file311.Rows.Count <= 0)
                {
                    MySqlDataAdapter da2file31_1 = new MySqlDataAdapter("insert into gla_student_management.student_extra_documents (Student_ID,`Session`) VALUES ('" + id + "','" + ses + "')", conLinq);
                    DataTable dt2file311_1 = new DataTable();
                    da2file31_1.Fill(dt2file311_1);
                }

                //if (dt2file311.Rows.Count > 0)
                {

                    string[] sems = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII" };

                    MySqlDataAdapter da2file31_2 = new MySqlDataAdapter("Select ExamSem from lms.student_graduationdetails where GLARegistrationID='" + atechid + "' ORDER BY ExamSem", conLinq);
                    DataTable dt2file311_2 = new DataTable();
                    da2file31_2.Fill(dt2file311_2);

                    string ss = "";

                    if (dt2file311_2.Rows.Count > 0 && dt2file311_2.Rows.Count < 8)
                    {
                        for (int s = dt2file311_2.Rows.Count; s < 8; s++)
                        {
                            ss = ss + "SEM_" + sems[s] + "='NA',";
                        }
                        {
                            MySqlDataAdapter da2file31_3 = new MySqlDataAdapter("update gla_student_management.student_extra_documents set " + ss.Substring(0, ss.Length - 1) + "  where Student_ID='" + id + "'", conLinq);
                            DataTable dt2file311_3 = new DataTable();
                            da2file31_3.Fill(dt2file311_3);
                        }
                        {
                            MySqlDataAdapter da2file31_3 = new MySqlDataAdapter("UPDATE gla_student_management.student_extra_documents SET AVAIL=(IF(SEM_I!='N',1,0)+IF(SEM_II!='N',1,0)+IF(SEM_III!='N',1,0)+IF(SEM_IV!='N',1,0)+IF(SEM_V!='N',1,0)+IF(SEM_VI!='N',1,0)+IF(SEM_VII!='N',1,0)+IF(SEM_VIII!='N',1,0)),NOTAVAIL=TOT-(IF(SEM_I!='N',1,0)+IF(SEM_II!='N',1,0)+IF(SEM_III!='N',1,0)+IF(SEM_IV!='N',1,0)+IF(SEM_V!='N',1,0)+IF(SEM_VI!='N',1,0)+IF(SEM_VII!='N',1,0)+IF(SEM_VIII!='N',1,0)) where Student_ID='" + id + "'", conLinq);
                            DataTable dt2file311_3 = new DataTable();
                            da2file31_3.Fill(dt2file311_3);
                        }
                    }
                }
            }
        }
        public static string ToUpper(string Text)
        {
            return Text.ToUpper();
        }

        public static string ToLower(string Text)
        {
            return Text.ToLower();
        }

        public static string SentenceCase(string Text)
        {
            if (Text.Length < 1)
                return Text;

            string sentence = Text.ToLower();
            return sentence[0].ToString().ToUpper() +
               sentence.Substring(1);
        }

        public static List<string> GetBusStopages(string BusSes)
        {
            List<string> L = new List<string>();
            DataTable Seaters = ExecuteMe.Select("Select Stopages 'Text',CONCAT(Stopages,'#',CAST(Col1 as CHAR),'#',CAST(Extra1 as CHAR)) 'Value' from stopages  where Col2='" + BusSes + "'  AND FIND_IN_SET('" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) ORDER BY Stopages", "Fee");

            L.Add("No$No#0#0");

            foreach (DataRow DR in Seaters.Rows)
            {
                L.Add(DR["Text"].ToString() + "$" + DR["Value"].ToString());
            }
            return L;
        }
        public static void InsertMe(string id, string name, string role, string logtype, string stuid, bool NotInRole, bool IsLocked, bool IsTimeOut, bool IsInvalidTime, string result)
        {
            string q = "insert into logs_access (Employee_ID,`Name`,Role,Module,IP,MAC,`On`,AttemptFor,NotInRole,IsLocked,IsTimeOut,IsInvalidTime,Result) values ('" + id + "','" + name + "','" + role + "','" + logtype + "','" + HttpContext.Current.Request.UserHostAddress + "','" + GetMACAddress() + "',now(),'" + stuid + "','" + NotInRole.ToString() + "','" + IsLocked.ToString() + "','" + IsTimeOut.ToString() + "','" + IsInvalidTime.ToString() + "','" + result + "')";
            MySqlDataAdapter daempsub = new MySqlDataAdapter(q, ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
            DataTable dtempsub = new DataTable();
            daempsub.Fill(dtempsub);
        }
        public static string GetMACAddress()
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            String sMacAddress = string.Empty;
            foreach (NetworkInterface adapter in nics)
            {
                if (sMacAddress == String.Empty)// only return MAC Address from first card  
                {
                    IPInterfaceProperties properties = adapter.GetIPProperties();
                    sMacAddress = adapter.GetPhysicalAddress().ToString();
                }
            }
            //string[] computer_name = System.Net.Dns.GetHostEntry(System.Web.HttpContext.Current.Request.ServerVariables["remote_addr"]).HostName.Split(new Char[] { '.' });
            //return computer_name[0].ToString().ToUpper() + "-" + sMacAddress;
            return System.Environment.MachineName + "-" + sMacAddress;
        }

        public static void GetPayableDays(string EmpCode, DateTime ForDate, out string pdays, out string pdays_, out string Stipend, out string _Stipend, out string _Deduct, out string _StipendPayable, out string _error)
        {
            pdays = "0"; pdays_ = "0"; _error = ""; Stipend = "0"; _Stipend = "0"; _Deduct = "0"; _StipendPayable = "0";
            string doj = ForDate.ToString("yyyy-MM") + "-" + DateTime.DaysInMonth(ForDate.Year, ForDate.Month);
            string monName = ForDate.ToString("MMMM, yyyy");

            DataTable dt = ExecuteMe.Select("Select 'SNO',A.employee_code As 'CODE',UPPER(A.first_name) \"NAME\",A.santioneddeptt As 'DEPT',A.deisgnation \"DESIGNATION\",'' as 'WDAY','' as 'WDAY_' from emp_master A,emp_salary_mapping B where A.employee_code=B.employee_code And A.employee_code='" + EmpCode + "' And A.currentstatus!='INACTIVE' And B.salary_structure_id not in (Select DISTINCT salary_structure_id from emp_working_days where month = '" + monName + "') And A.doj<='" + doj + "'order by A.santioneddeptt,A.employee_code", "Research");
            if (dt.Rows.Count > 0)
            {

                DataTable S = ExecuteMe.Select("SELECT C.salary_structure_id,joiningsalaryapproved,CEILING(B.grade_code+B.basic+IFNULL((B.grade_code+B.basic)*B.da/100,0)+IFNULL(B.hra,0)+IFNULL(B.loyality_increments,0)+IFNULL(B.special_duty,0)) 'TotSal' from emp_salary_mapping A, salary_master B, salary_approved_checks C where A.employee_code='" + EmpCode + "' And A.salary_structure_id=B.salary_structure_id And B.salary_structure_id=C.salary_structure_id;", "Research");
                if (S.Rows.Count <= 0)
                {
                    _error = "Stipend Not Found";
                }
                else
                {
                    DataTable DED = ExecuteMe.Select("SELECT SUM(amount) from salary_deductions where salary_structure_id='" + S.Rows[0]["salary_structure_id"].ToString() + "' And `month`='" + monName + "'", "Research");
                    Stipend = S.Rows[0]["TotSal"].ToString();
                    if (DED.Rows.Count > 0 && DED.Rows[0][0].ToString() != "") _Deduct = DED.Rows[0][0].ToString();
                    if (S.Rows[0]["joiningsalaryapproved"].ToString().Length <= 0)
                    {
                        _error = "Stipend Not Approved";
                    }
                    else
                    {
                        DataTable S2 = ExecuteMe.Select("SELECT * from salary_master_ticket where `status`='Pending' And salary_structure_id='" + S.Rows[0]["salary_structure_id"].ToString() + "'", "Research");
                        if (S2.Rows.Count > 0)
                        {
                            _error = "Stipend Approval On Hold";
                        }
                    }
                }

                if (_error != "") return;

                DataTable dt111 = ExecuteMe.Select("Select Time_Allowed,Allowed,Missed,MissPunchLWP from attendance_conditions where Allowed_Month='" + monName + "';", "Research");
                int allowedmin = 10, allowed = 3;
                int Missedallowed = 1;//New
                int MissPunchLWP = 1;

                if (dt111.Rows.Count > 0)
                {
                    allowedmin = Convert.ToInt32(dt111.Rows[0][0].ToString());
                    allowed = Convert.ToInt32(dt111.Rows[0][1].ToString());
                    Missedallowed = Convert.ToInt32(dt111.Rows[0][2].ToString());
                    MissPunchLWP = Convert.ToInt32(dt111.Rows[0]["MissPunchLWP"].ToString());

                }
                else
                {
                    ExecuteMe.DeleteInsertUpdate("insert into attendance_conditions (Allowed_Month,Allowed,Time_Allowed,Missed) values ('" + monName + "',3,10,1);", "Research");
                }
                ;
                {
                    pdays = set_work_days(ForDate, EmpCode, doj);
                    pdays_ = pdays;
                    if (MissPunchLWP > 0)
                    {
                        int lwps = LWP_(monName, allowedmin, allowed, Missedallowed, EmpCode);
                        if (lwps > 0)
                        {
                            int wdy = 0;
                            bool chkk = int.TryParse(pdays, out wdy);
                            if (chkk == true)
                            {
                                if ((wdy - lwps) > 0)
                                {
                                    pdays_ = (wdy - lwps).ToString();
                                }
                            }
                        }
                    }

                    if (Convert.ToDouble(pdays_) > 0 && Convert.ToDouble(Stipend) > 0)
                    {
                        _Stipend = Math.Ceiling(Convert.ToDouble(Stipend) / DateTime.DaysInMonth(ForDate.Year, ForDate.Month) * Convert.ToDouble(pdays_)).ToString();
                    }
                    _StipendPayable = (Convert.ToDouble(_Stipend) - Convert.ToDouble(_Deduct)).ToString();
                }
            }
            else
            {
                _error = "Record Not Found";
            }
        }


        public static int LWP_(string splt_Head, int allowedmin, int allowed, int Missedallowed, string empcode)
        {
            int lwps = 0;
            DataTable dt_dep = ExecuteMe.Select("select attendance_employee_code from salary_attendance_mapping where employee_code='" + empcode + "'", "Research");
            if (dt_dep.Rows.Count > 0)
            {
                string attcode = dt_dep.Rows[0][0].ToString();

                string[] mnth = splt_Head.Split(',');
                string frdt = mnth[1] + "-" + month_number(mnth[0].Trim()).ToString().PadLeft(2, '0') + "-01";
                string todt = mnth[1] + "-" + month_number(mnth[0].Trim()).ToString().PadLeft(2, '0') + "-" + DateTime.DaysInMonth(Convert.ToInt32(mnth[1].Trim()), month_number(mnth[0].Trim())).ToString().PadLeft(2, '0');


                if (Convert.ToInt32(mnth[1].Trim()) > 2014 || (Convert.ToInt32(mnth[1].Trim()) == 2014 && month_number(mnth[0].Trim()) >= 11))
                {
                    string holidays = "";
                    {
                        using (SqlConnection sc1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLServer"].ConnectionString))
                        using (SqlCommand cmd1 = new SqlCommand("Select REPLACE(CONVERT(VARCHAR(25), HolidayDate, 111),'/','-') as 'FromDate' from Holidays where HolidayDate>='" + frdt + "' and HolidayDate<='" + todt + "';", sc1))
                        {
                            SqlDataAdapter sdatt1 = new SqlDataAdapter(cmd1);
                            DataTable dt11 = new DataTable();
                            sdatt1.Fill(dt11);

                            if (dt11.Rows.Count > 0)
                            {
                                for (int kk = 0; kk < dt11.Rows.Count; kk++)
                                {
                                    holidays = holidays + "'" + dt11.Rows[kk][0].ToString() + "',";
                                }
                                if (holidays.Trim().Length > 0)
                                {
                                    holidays = " And ForDate not in (" + holidays.Substring(0, holidays.Length - 1) + ") ";
                                }
                            }
                        }
                    }

                    string ear_ps = "";
                    {
                        DataTable dtchkfirst = ExecuteMe.Select("select CAST(GROUP_CONCAT(CONCAT('\\'',ForDate,'\\'')) as CHAR) from employeepunchrelaxation where Employee_Code='" + empcode + "' And (ForDate>='" + frdt + "' and ForDate<='" + todt + "');", "Research");
                        if (dtchkfirst.Rows.Count > 0)
                        {
                            if (dtchkfirst.Rows[0][0].ToString().Trim().Length > 0)
                            {
                                ear_ps = " and AttendanceDate not in (" + dtchkfirst.Rows[0][0].ToString().Trim() + ")";
                            }
                        }
                    }

                    int lt_in = 0, ear_out = 0, mis = 0;

                    string ltt = "Select count(LateBy) from AttendanceLogs where EmployeeId='" + attcode + "' And (AttendanceDate>='" + frdt + "' and AttendanceDate<='" + todt + "')  " + ear_ps + "  and MissedOutPunch!=-1   and LateBy>" + allowedmin + ";";

                    using (SqlConnection sc1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLServer"].ConnectionString))
                    using (SqlCommand cmd1 = new SqlCommand(ltt, sc1))
                    {
                        SqlDataAdapter sdatt1 = new SqlDataAdapter(cmd1);
                        DataTable dt11 = new DataTable();
                        sdatt1.Fill(dt11);

                        if (dt11.Rows.Count > 0)
                        {
                            lt_in = Convert.ToInt32(dt11.Rows[0][0].ToString());
                        }
                    }

                    string earrr = "Select count(EarlyBy) from AttendanceLogs where EmployeeId='" + attcode + "' And (AttendanceDate>='" + frdt + "' and AttendanceDate<='" + todt + "')  " + ear_ps + "  and MissedOutPunch!=-1   and EarlyBy>" + allowedmin + ";";

                    using (SqlConnection sc1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLServer"].ConnectionString))
                    using (SqlCommand cmd1 = new SqlCommand(earrr, sc1))
                    {
                        SqlDataAdapter sdatt1 = new SqlDataAdapter(cmd1);
                        DataTable dt11 = new DataTable();
                        sdatt1.Fill(dt11);
                        if (dt11.Rows.Count > 0)
                        {
                            ear_out = Convert.ToInt32(dt11.Rows[0][0].ToString());
                        }
                    }

                    using (SqlConnection sc1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLServer"].ConnectionString))
                    using (SqlCommand cmd1 = new SqlCommand("Select COUNT(*) from AttendanceLogs where EmployeeId='" + attcode + "' and StatusCode='P' and MissedOutPunch=-1 and (AttendanceDate>='" + frdt + "' and AttendanceDate<='" + todt + "')  and AttendanceDate<'" + DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day + "'", sc1))
                    {
                        SqlDataAdapter sdatt1 = new SqlDataAdapter(cmd1);
                        DataTable dt11 = new DataTable();
                        sdatt1.Fill(dt11);
                        if (dt11.Rows.Count > 0)
                        {
                            mis = Convert.ToInt32(dt11.Rows[0][0].ToString());
                        }
                    }

                    int lwp_ear = 0, lwp_late_in = 0, lwp_miss = 0;
                    if (lt_in > allowed)
                    {
                        DataTable dtchkfirst = ExecuteMe.Select("Select count(*) from employeeattendancerelaxation where Employee_Code='" + empcode + "' " + holidays + " And (ForDate>='" + frdt + "' and ForDate<='" + todt + "') And Type='Late-In'", "Research");
                        if ((lt_in - Convert.ToInt32(dtchkfirst.Rows[0][0].ToString())) > allowed)
                        {
                            lwp_late_in = (lt_in - Convert.ToInt32(dtchkfirst.Rows[0][0].ToString())) / allowed;
                        }

                    }
                    if (ear_out > allowed)
                    {
                        DataTable dtchkfirst = ExecuteMe.Select("Select count(*) from employeeattendancerelaxation where Employee_Code='" + empcode + "' " + holidays + " And (ForDate>='" + frdt + "' and ForDate<='" + todt + "') And Type='Early-Out'", "Research");
                        if ((ear_out - Convert.ToInt32(dtchkfirst.Rows[0][0].ToString())) > allowed)
                        {
                            lwp_ear = (ear_out - Convert.ToInt32(dtchkfirst.Rows[0][0].ToString())) / allowed;
                        }
                    }
                    if (mis >= Missedallowed)
                    {
                        DataTable dtchkfirst = ExecuteMe.Select("Select count(*) from employeepunchrelaxation where Employee_Code='" + empcode + "' And (ForDate>='" + frdt + "' and ForDate<='" + todt + "')", "Research");
                        if ((mis - Convert.ToInt32(dtchkfirst.Rows[0][0].ToString())) >= Missedallowed)
                        {
                            lwp_miss = (mis - Convert.ToInt32(dtchkfirst.Rows[0][0].ToString())) / Missedallowed;
                        }
                    }
                    lwps = (lwp_ear + lwp_late_in + lwp_miss);
                }
            }
            return lwps;
        }


        public static string set_work_days(DateTime ForDate, string emp_code, string doj)
        {
            string wrkdys = "";
            string fulldays = "";
            int[] mnth = new Int32[2];
            mnth[0] = ForDate.Month;
            mnth[1] = ForDate.Year;


            string org_frdt = ForDate.Month.ToString().PadLeft(2, '0') + "/01/" + ForDate.Year;
            string[] ddj = doj.Split('-');
            string org_todt = ddj[1].ToString().PadLeft(2, '0') + "/" + ddj[2].ToString().PadLeft(2, '0') + "/" + ddj[0].ToString();

            string frdt = ForDate.Year + "-" + ForDate.Month.ToString().PadLeft(2, '0') + "-01";
            string todt = doj;


            DataTable dt_dep = ExecuteMe.Select("select attendance_employee_code from salary_attendance_mapping where employee_code='" + emp_code + "'", "Research");

            using (SqlConnection sc = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLServer"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.getMonthlyStatus", sc))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeCode", dt_dep.Rows[0]["attendance_employee_code"].ToString());
                cmd.Parameters.AddWithValue("@FromDate", frdt);
                cmd.Parameters.AddWithValue("@ToDate", todt);

                DataSet dtatt = new DataSet();
                SqlDataAdapter sdatt = new SqlDataAdapter(cmd);
                sdatt.Fill(dtatt);

                Label Label10 = new Label();
                Label LWPS = new Label();
                Label MLS = new Label();

                if (dtatt.Tables[0].Rows.Count > 0)
                {
                    wrkdys = dtatt.Tables[0].Rows[0][dtatt.Tables[0].Columns.Count - 1].ToString();
                    fulldays = dtatt.Tables[0].Rows[0][dtatt.Tables[0].Columns.Count - 2].ToString();
                    LWPS.Text = dtatt.Tables[0].Rows[0]["LWP"].ToString();
                    MLS.Text = dtatt.Tables[0].Rows[0]["Med"].ToString();
                    Label10.Text = dtatt.Tables[0].Rows[0][dtatt.Tables[0].Columns.Count - 3].ToString();
                }
                {

                    DataTable dtinside = ExecuteMe.Select("Select AttendanceType,CONCAT('#',CAST(if(if(`Status` is NULL,if(StartFrom<='" + todt + "',IF(StartFrom<='" + frdt + "','FullDay',DATEDIFF('" + todt + "',StartFrom)),NULL),NULL) is not NULL,if(`Status` is NULL,if(StartFrom<='" + todt + "',IF(StartFrom<='" + frdt + "','FullDay',DATEDIFF('" + todt + "',StartFrom)+1),NULL),NULL),NULL) as CHAR),'#'),DATE_FORMAT(StartFrom,'%m/%d/%Y') as 'Starts' from attendancedefaultpresent where Employee_Code='" + emp_code + "' And if(`Status` is NULL,if(StartFrom<='" + todt + "',IF(StartFrom<='" + frdt + "','FullDay',DATEDIFF('" + todt + "',StartFrom)),NULL),NULL) is not NULL", "Research");
                    if (dtinside.Rows.Count > 0)
                    {
                        if (dtinside.Rows[0]["AttendanceType"].ToString() == "Present")
                        {
                            if (dtinside.Rows[0][1].ToString().Replace("#", "") != "FullDay")
                            {
                                double paydys = 0;
                                double lwp = 0;
                                double ml = 0;
                                string use_start = Convert.ToDateTime(dtinside.Rows[0]["Starts"].ToString()).Date.AddDays(-1).Year + "-" + Convert.ToDateTime(dtinside.Rows[0]["Starts"].ToString()).Date.AddDays(-1).Month.ToString().PadLeft(2, '0') + "-" + Convert.ToDateTime(dtinside.Rows[0]["Starts"].ToString()).Date.AddDays(-1).Day.ToString().PadLeft(2, '0');

                                if (Convert.ToDateTime(dtinside.Rows[0]["Starts"].ToString()).Date > Convert.ToDateTime(org_frdt).Date)
                                {
                                    extraAttendance(emp_code, frdt, use_start, out paydys, out lwp, out ml);
                                }
                                double curpay = Convert.ToDouble(dtinside.Rows[0][1].ToString().Replace("#", ""));
                                if (paydys > 0)
                                {
                                    curpay += paydys;
                                }
                                paydys = 0;
                                lwp = 0;
                                ml = 0;
                                extraAttendance(emp_code, use_start, todt, out paydys, out lwp, out ml);
                                if (paydys > 0)
                                {
                                    if (lwp > 0)
                                    {
                                        curpay -= lwp;
                                    }
                                    if (ml > 0)
                                    {
                                        curpay -= (ml * .5);
                                    }
                                }


                                wrkdys = curpay.ToString();
                            }
                            else
                            {
                                Label LL = Label10;
                                Label ML = MLS;
                                Label LWP = LWPS;
                                double paydys = Convert.ToDouble(LL.Text);

                                if (LWP.Text != "0")
                                {
                                    paydys = paydys - Convert.ToDouble(LWP.Text);
                                }
                                if (ML.Text != "0")
                                {
                                    paydys = paydys - (Convert.ToDouble(ML.Text) * .5);
                                }
                                wrkdys = paydys.ToString();
                            }
                        }
                        else
                        {
                            wrkdys = "0";
                        }
                    }
                    else
                    {

                        DataTable dtinside1 = ExecuteMe.Select("Select AttendanceType,CONCAT(CAST(if(`Status` is not NULL, if(YEAR(StartFrom)<=" + mnth[1] + " And " + mnth[1] + "<=YEAR(`Status`),IF(" + mnth[1] + "<YEAR(`Status`),'FullDay',IF(" + mnth[0] + "<MONTH(`Status`),'FullDay',IF(" + mnth[0] + "=MONTH(`Status`),DATEDIFF(`Status`,IF(StartFrom>'" + frdt + "',StartFrom,'" + frdt + "'))+1,NULL))),NULL),NULL) as CHAR),''),DATE_FORMAT(StartFrom,'%m/%d/%Y') as 'Starts',DATE_FORMAT(`Status`,'%m/%d/%Y') as 'Ends' from attendancedefaultpresent where Employee_Code='" + emp_code + "' And if(`Status` is not NULL, if(YEAR(StartFrom)<=" + mnth[1] + " And " + mnth[1] + "<=YEAR(`Status`),IF(" + mnth[1] + "<YEAR(`Status`),'FullDay',IF(" + mnth[0] + "<MONTH(`Status`),'FullDay',IF(" + mnth[0] + "=MONTH(`Status`),DATEDIFF(IF(StartFrom>'" + frdt + "',StartFrom,'" + frdt + "'),`Status`),NULL))),NULL),NULL) is not NULL ;", "Research");
                        if (dtinside1.Rows.Count > 0)
                        {
                            if (dtinside1.Rows[0]["AttendanceType"].ToString() == "Present")
                            {
                                if (dtinside1.Rows[0][1].ToString() != "FullDay")
                                {
                                    double paydys = 0;
                                    double lwp = 0;
                                    double ml = 0;
                                    double curpay = Convert.ToDouble(dtinside1.Rows[0][1].ToString());

                                    string use_start = Convert.ToDateTime(dtinside1.Rows[0]["Starts"].ToString()).Date.AddDays(-1).Year + "-" + Convert.ToDateTime(dtinside1.Rows[0]["Starts"].ToString()).Date.AddDays(-1).Month.ToString().PadLeft(2, '0') + "-" + Convert.ToDateTime(dtinside1.Rows[0]["Starts"].ToString()).Date.AddDays(-1).Day.ToString().PadLeft(2, '0');
                                    string use_end = Convert.ToDateTime(dtinside1.Rows[0]["Ends"].ToString()).Date.AddDays(1).Year.ToString().PadLeft(2, '0') + "-" + Convert.ToDateTime(dtinside1.Rows[0]["Ends"].ToString()).Date.AddDays(1).Month.ToString().PadLeft(2, '0') + "-" + Convert.ToDateTime(dtinside1.Rows[0]["Ends"].ToString()).Date.AddDays(1).Day.ToString().PadLeft(2, '0');

                                    string use_start_same = Convert.ToDateTime(dtinside1.Rows[0]["Starts"].ToString()).Date.Year + "-" + Convert.ToDateTime(dtinside1.Rows[0]["Starts"].ToString()).Date.Month.ToString().PadLeft(2, '0') + "-" + Convert.ToDateTime(dtinside1.Rows[0]["Starts"].ToString()).Date.Day.ToString().PadLeft(2, '0');
                                    string use_end_same = Convert.ToDateTime(dtinside1.Rows[0]["Ends"].ToString()).Date.Year.ToString().PadLeft(2, '0') + "-" + Convert.ToDateTime(dtinside1.Rows[0]["Ends"].ToString()).Date.Month.ToString().PadLeft(2, '0') + "-" + Convert.ToDateTime(dtinside1.Rows[0]["Ends"].ToString()).Date.Day.ToString().PadLeft(2, '0');

                                    /*Case 1 : When Start Date is Greater Than First And End Date is less Than Last Day*/
                                    if ((Convert.ToDateTime(dtinside1.Rows[0]["Starts"].ToString()).Date >= Convert.ToDateTime(org_frdt).Date) && (Convert.ToDateTime(dtinside1.Rows[0]["Ends"].ToString()).Date <= Convert.ToDateTime(org_todt).Date))
                                    {
                                        extraAttendance(emp_code, frdt, use_start, out paydys, out lwp, out ml);
                                        if (paydys > 0)
                                        {
                                            curpay += paydys;
                                        }
                                        paydys = 0;
                                        lwp = 0;
                                        ml = 0;
                                        extraAttendance(emp_code, use_end, todt, out paydys, out lwp, out ml);
                                        if (paydys > 0)
                                        {
                                            curpay += paydys;
                                        }
                                        paydys = 0;
                                        lwp = 0;
                                        ml = 0;
                                        extraAttendance(emp_code, use_start_same, use_end_same, out paydys, out lwp, out ml);
                                        if (paydys > 0)
                                        {
                                            if (lwp > 0)
                                            {
                                                curpay -= lwp;
                                            }
                                            if (ml > 0)
                                            {
                                                curpay -= (ml * .5);
                                            }
                                        }
                                        else
                                        {
                                            if (curpay > 0)
                                            {
                                                if (lwp > 0)
                                                {
                                                    curpay -= lwp;
                                                }
                                                if (ml > 0)
                                                {
                                                    curpay -= (ml * .5);
                                                }
                                                if (curpay < 0)
                                                {
                                                    curpay = 0;
                                                }
                                            }
                                        }
                                    }

                                    /*Case 2 : When Start Date is Greater Than First And End Date Greater Than Last*/
                                    if ((Convert.ToDateTime(dtinside1.Rows[0]["Starts"].ToString()).Date >= Convert.ToDateTime(org_frdt).Date) && (Convert.ToDateTime(dtinside1.Rows[0]["Ends"].ToString()).Date > Convert.ToDateTime(org_todt).Date))
                                    {
                                        extraAttendance(emp_code, frdt, use_start, out paydys, out lwp, out ml);
                                        if (paydys > 0)
                                        {
                                            curpay += paydys;
                                        }
                                        paydys = 0;
                                        lwp = 0;
                                        ml = 0;
                                        extraAttendance(emp_code, use_start_same, todt, out paydys, out lwp, out ml);
                                        if (paydys > 0)
                                        {
                                            if (lwp > 0)
                                            {
                                                curpay -= lwp;
                                            }
                                            if (ml > 0)
                                            {
                                                curpay -= (ml * .5);
                                            }
                                        }
                                        else
                                        {
                                            if (curpay > 0)
                                            {
                                                if (lwp > 0)
                                                {
                                                    curpay -= lwp;
                                                }
                                                if (ml > 0)
                                                {
                                                    curpay -= (ml * .5);
                                                }
                                                if (curpay < 0)
                                                {
                                                    curpay = 0;
                                                }
                                            }
                                        }
                                    }

                                    /*Case 3 : When Start Date is Less Than First And End Date Less Than Last Day*/
                                    if ((Convert.ToDateTime(dtinside1.Rows[0]["Starts"].ToString()).Date < Convert.ToDateTime(org_frdt).Date) && (Convert.ToDateTime(dtinside1.Rows[0]["Ends"].ToString()).Date <= Convert.ToDateTime(org_todt).Date))
                                    {
                                        extraAttendance(emp_code, use_end, todt, out paydys, out lwp, out ml);
                                        if (paydys > 0)
                                        {
                                            curpay += paydys;
                                        }
                                        paydys = 0;
                                        lwp = 0;
                                        ml = 0;
                                        extraAttendance(emp_code, frdt, use_end_same, out paydys, out lwp, out ml);
                                        if (paydys > 0)
                                        {
                                            if (lwp > 0)
                                            {
                                                curpay -= lwp;
                                            }
                                            if (ml > 0)
                                            {
                                                curpay -= (ml * .5);
                                            }
                                        }
                                        else
                                        {
                                            if (curpay > 0)
                                            {
                                                if (lwp > 0)
                                                {
                                                    curpay -= lwp;
                                                }
                                                if (ml > 0)
                                                {
                                                    curpay -= (ml * .5);
                                                }
                                                if (curpay < 0)
                                                {
                                                    curpay = 0;
                                                }
                                            }
                                        }
                                    }
                                    wrkdys = curpay.ToString();
                                }
                                else
                                {
                                    Label LL = Label10;
                                    Label ML = MLS;
                                    Label LWP = LWPS;
                                    double paydys = Convert.ToDouble(LL.Text);

                                    if (LWP.Text != "0")
                                    {
                                        paydys = paydys - Convert.ToDouble(LWP.Text);
                                    }
                                    if (ML.Text != "0")
                                    {
                                        paydys = paydys - (Convert.ToDouble(ML.Text) * .5);
                                    }
                                    wrkdys = paydys.ToString();
                                }
                            }
                            else
                            {
                                wrkdys = "0";
                            }
                        }
                    }
                }
            }

            return wrkdys;
        }

        public static void extraAttendance(string emp_id, string fromdt, string todt, out double paydays, out double lwp, out double ml)
        {
            paydays = 0;
            lwp = 0;
            ml = 0;

            DataTable dt_dep = ExecuteMe.Select("select * from salary_attendance_mapping where employee_code='" + emp_id + "'", "Research");

            using (SqlConnection sc = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLServer"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.getMonthlyStatus", sc))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeCode", dt_dep.Rows[0][1].ToString());
                cmd.Parameters.AddWithValue("@FromDate", fromdt);
                cmd.Parameters.AddWithValue("@ToDate", todt);

                DataSet dtatt = new DataSet();
                SqlDataAdapter sdatt = new SqlDataAdapter(cmd);
                sdatt.Fill(dtatt);
                if (dtatt.Tables[0].Rows.Count > 0)
                {
                    paydays = Convert.ToDouble(dtatt.Tables[0].Rows[0][dtatt.Tables[0].Columns.Count - 1].ToString());
                    lwp = Convert.ToDouble(dtatt.Tables[0].Rows[0]["LWP"].ToString());
                    ml = Convert.ToDouble(dtatt.Tables[0].Rows[0]["Med"].ToString());
                }
            }
        }
        protected static int month_number(string month)
        {

            return Array.IndexOf(CultureInfo.CurrentCulture.DateTimeFormat.MonthNames, month) + 1;
        }

        public static bool GetPreviousDues(string StudentID, string AdmitType, out string Ses, out int Balance)
        {
            Ses = string.Empty;
            Balance = 0;

            if (AdmitType != "Old") return false;

            string[] str = HttpContext.Current.Session["Details"].ToString().Split('#');
            var check = Export.GetSemToCourseValue(str[3], str[2], "ClearPreviousHostelDue");

            if (check != "1") return false;

            DataTable HostSes = ExecuteMe.Select("Select Hostel from fee_management.current_fee_session where AdmissionSubSession='" + HttpContext.Current.Session["AdmissionSubSession"].ToString() + "' and CampusCode='" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'", "Fee");

            DataTable FeeStatus = Export.StudentFeeAccount(StudentID, "", "", "Hostel");

            if (FeeStatus.Rows.Count > 0)
            {
                foreach (DataRow DR in FeeStatus.Rows)
                {
                    if (DR["Session"].ToString() != HostSes.Rows[0][0].ToString())
                    {
                        var balance = 0;
                        int.TryParse(DR["Balance"].ToString(), out balance);

                        if (balance > 0)
                        {
                            Ses = DR["Session"].ToString();
                            Balance = balance;

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static void UpdateLeadMasterAccordingExamBooked(string GLARegNo)
        {
            DataTable dt = ExecuteMe.Select("SELECT GLARegNo,CId,Application_No FROM lms.lead_master_child WHERE Contact_1=(SELECT UserContactNo FROM lms.signup_request WHERE UserGLARegNo='" + GLARegNo + "') AND GLARegNo!=''", "LMS");
            if (dt.Rows.Count > 1)// check more then one time registration attempt from 8085
            {
                ExecuteMe.DeleteInsertUpdate("UPDATE lms.lead_master A,lms.lead_master_child B SET A.Admision_Type=B.Admision_Type,A.Sourse_Course_Code=B.Sourse_Course_Code,A.Tag=B.Tag,A.Course=B.Course,A.Lead_Status='Intrested',A.FinalStatus='Active',A.GLARegNo=B.GLARegNo,A.MyPassword=B.MyPassword,A.Student_ID=B.Student_ID,A.ExamFeePaid=B.ExamFeePaid,A.ExamFeePaidOn=B.ExamFeePaidOn,A.ExamFeePayMode=B.ExamFeePayMode,A.ExamFeeStatus=B.ExamFeeStatus,A.ExamStatus=B.ExamStatus,A.ExamClearedOn=B.ExamClearedOn,A.ExamCenter=B.ExamCenter,A.ExamDate=B.ExamDate,A.ExamAttempt=B.ExamAttempt,A.ExamDetails=B.ExamDetails,A.ExamBooked=B.ExamBooked,A.ExamBookedOn=B.ExamBookedOn,A.SignupOn=B.SignupOn,A.CourseRegistrationDoneOn=B.CourseRegistrationDoneOn,B.Lead_PrimSec='Primary',A.LastUpdatedOn=now() WHERE A.Application_No=B.Application_No AND B.GLARegNo='" + GLARegNo + "'", "LMS");

                ExecuteMe.DeleteInsertUpdate("update lms.lead_master_child set Lead_PrimSec='Secondary' where Application_No=" + dt.Rows[0]["Application_No"] + " and GLARegNo!='" + GLARegNo + "'", "LMS");
            }
        }

        #region Grienvance
        public static void SendMailNewComplaint(string id)
        {

            DataTable dtsend = ExecuteMe.Select("SELECT `name`,complainttype,complaint_type,complaint_subtype,loctype,hname,roomno,email,SupervisorId,HodId,univroll FROM `complaint` WHERE complaintid='" + id + "';", "HostelR");
            if (dtsend.Rows.Count > 0)
            {
                string AuthName = "", AuthMobile = "", AuthEmail = "";

                DataTable Auth = ExecuteMe.Select("SELECT Name,MobS,Email from ActiveStaff WHERE `Code`='" + dtsend.Rows[0]["SupervisorId"] + "'", "Student");
                if (Auth.Rows.Count > 0)
                {
                    AuthName = Auth.Rows[0][0].ToString();
                    AuthMobile = Auth.Rows[0][1].ToString();
                    AuthEmail = Auth.Rows[0][2].ToString();
                }
                string tablesHtml = "<table style='border:1px solid black; border-collapse: collapse;width:100%;padding:5px'><tr style='border:1px solid black;padding:5px'><th style='border:1px solid black;padding:5px'>Reference No</th><th style='border:1px solid black;padding:5px'>Complaint For</th><th style='border:1px solid black;padding:5px'>Department</th><th style='border:1px solid black;padding:5px'>Location</th><th style='border:1px solid black;padding:5px'>Room No</th><th style='border:1px solid black;padding:5px'>Contact Person</th><th style='border:1px solid black;padding:5px'>Contact No.</th><th style='border:1px solid black;padding:5px'>Status</th></tr><tr style='border:1px solid black;padding:5px'><td style='border:1px solid black;text-align:center;padding:5px'>" + id + "</td><td style='border:1px solid black;padding:5px'>" + dtsend.Rows[0]["complaint_type"].ToString() + "</td><td style='border:1px solid black;padding:5px;'>" + dtsend.Rows[0]["complaint_subtype"].ToString() + "</td> <td style='border:1px solid black;padding:5px;'>" + dtsend.Rows[0]["hname"].ToString() + "</td><td style='border:1px solid black;text-align:center;padding:5px;'>" + dtsend.Rows[0]["roomno"].ToString() + "</td><td style='border:1px solid black;padding:5px;'>" + AuthName + "</td><td style='border:1px solid black;text-align:center;padding:5px;'>" + AuthMobile + "</td> <td style='border:1px solid black;'>Pending</td></tr></table>";

                string Mess = "<br /><br>Thanks For writing us.<br><br>Yours complaint has been successfully registered with the following details : <br><br> " + tablesHtml + "<br> We Will Contact You Soon.<br>Regards,<br /><br /> GLA University ";
                Mess = Mess.Replace("'", "\"");
                List<string> list = new List<string>();

                if (!string.IsNullOrWhiteSpace(dtsend.Rows[0]["email"].ToString()))
                {
                    list.Add(dtsend.Rows[0]["email"].ToString());
                }

                {
                    DataTable mAILSup = ExecuteMe.Select("SELECT Userid,`Name`,email,Mobile,HodId,AoId FROM `complaint_permission` WHERE ComplaintFrom='" + dtsend.Rows[0]["complainttype"].ToString() + "' AND ComplaintType='" + dtsend.Rows[0]["complaint_type"].ToString() + "' AND ComplaintSubType='" + dtsend.Rows[0]["complaint_subtype"].ToString() + "' AND LocationType='" + dtsend.Rows[0]["loctype"].ToString() + "' AND Location='" + dtsend.Rows[0]["hname"].ToString() + "' AND `Status`='Active' AND Userid!=HodId AND Userid!='" + dtsend.Rows[0]["univroll"].ToString() + "' AND Role='Officer';", "HostelR");
                    for (int i = 0; i < mAILSup.Rows.Count; i++)
                    {
                        list.Add(mAILSup.Rows[i][2].ToString());
                    }
                }
                {
                    DataTable mAILHod = ExecuteMe.Select("SELECT Userid,`Name`,email,Mobile,HodId,AoId FROM `complaint_permission` WHERE ComplaintFrom='" + dtsend.Rows[0]["complainttype"].ToString() + "' AND ComplaintType='" + dtsend.Rows[0]["complaint_type"].ToString() + "'  AND ComplaintSubType='All' AND LocationType='All' AND Location='All' AND `Status`='Active' AND Userid=HodId AND Userid!='" + dtsend.Rows[0]["univroll"].ToString() + "' AND Role='Head';", "HostelR");
                    for (int i = 0; i < mAILHod.Rows.Count; i++)
                    {
                        list.Add(mAILHod.Rows[i][2].ToString());
                    }
                }

                emailmultiplerecepents(list, "Grievance New Complaint : " + id, Mess);

                if (dtsend.Rows[0]["loctype"].ToString() == "Hostel")
                {
                    DataTable dts = ExecuteMe.Select("SELECT DISTINCT email FROM hostel_attendaance.`employee_login_permission`  Where `status`='Approved' AND email IS NOT NULL and email !='' AND type IN ('Incharge','Warden')  AND hostel='" + dtsend.Rows[0]["hname"].ToString() + "' AND userid NOT IN (SELECT DISTINCT EmpId FROM `stop_mail`)", "HostelR");
                    List<string> listHos = new List<string>();
                    foreach (DataRow drt in dts.Rows)
                    {
                        listHos.Add(drt[0].ToString());
                    }
                    string MeessHostel = "<br /><br>A new complaint has been registered in your Hostel with the following details : <br><br><b>Name</b> : " + dtsend.Rows[0]["Name"].ToString() + " ( " + dtsend.Rows[0]["univroll"].ToString().ToUpper() + " )<br><br> " + tablesHtml + "<br><br>";

                    emailmultiplerecepents(listHos, "Grievance New Complaint : " + id + " For Your's Hostel", MeessHostel);
                }
            }
        }

        public static string email(string sendto, string title, string mymessage, bool linkresource = false, List<LinkedResource> lnk = null)
        {
            string from = "grievance@gla.ac.in";
            string frompass = "Grave@1234";
            string body = "<div style=\"width: 720px; font-family:Trebuchet MS; font-size:11px;\"><table width=\"100%\"><tr><td><table width=\"100%\" ><tr><td style=\"text-align: left; width:150px\"><div style=\"background-image:url('/image/gla.jpg'); height:60px; width:141px \" />  </td><td align='Right' class=\"style2\"><span class=\"style5\">17km Stone, NH-2, Mathura-Delhi Road<br />P.O. Chaumuhan, Mathura-281 406 (U.P.) INDIA</span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Tel.: </span></strong><span class=\"style4\">+91-5662-250900, 250909</span></span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Fax: </span></strong><span class=\"style4\">+91-5662-241687</span></span></td></tr></table></td></tr></table><hr size=\"1\" /><table width=\"100%\"><tr><td class=\"style16\"><br/><p style='font-size:12px' align=\"center\" class=\"MsoNormal\"><strong>" + title + " </strong></p><br/></td></tr><tr><td class=\"style14\"><p class=\"MsoNormal\"><br/><strong style='line-height:1.6;'>Dear Sir/Ma`am</strong> <strong>,</strong></p></td></tr><tr><td class=\"style6\"><p class=\"MsoNormal\" style=\"text-align: justify;line-height: 50%; \"><br/><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; font-size:12px; \"></p>" + mymessage + "<br /><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; \">      <br/><br/>Expecting a positive response, with best wishes.<br/><br/><b> Administration<br/>GLA University, Mathura</b></p></td></tr><tr><td align=\"center\" class=\"style6\"><table cellspacing=\"0\" cellpadding=\"0\" class=\"style1\" width=\"100%\"><tr><td style=\"padding: 10px; text-align: center; background-color: #1a5448; color: #FFFFFF;\">*** This is an automatically generated email, please do not reply ***<br/>Website : <a href=\"http://http://glauniversity.in\"><span style=\"color:white\" >http://glauniversity.in</span></a></td></tr></table></td></tr></table></div>";

            List<string> rcp = new List<string>();

            Regex rgx = new Regex(@"^[a-z0-9,!#\$%&'\*\+/=\?\^_`\{\|}~-]+(\.[a-z0-9,!#\$%&'\*\+/=\?\^_`\{\|}~-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*\.([a-z]{2,})$", RegexOptions.IgnoreCase);
            MatchCollection matches = rgx.Matches(sendto);
            if (matches.Count <= 0)
            {
                return "Invalid EMail";
            }
            else
            {
                rcp.Add(sendto);
            }

            if (rcp.Count <= 0)
            {
                return "All Invalid EMail";
            }

            var fromAddress = from;
            string fromPassword = frompass;
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            string subject = textInfo.ToTitleCase(title);

            var smtp = new System.Net.Mail.SmtpClient();
            {
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            }
            MailMessage mailmsg = new MailMessage();
            mailmsg.From = new MailAddress(fromAddress, "GLA University, Mathura");
            mailmsg.Subject = subject;
            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(string.Concat(body), null, "text/html");

            if (linkresource == true)
                for (int i = 0; i < lnk.Count; i++)
                {
                    htmlView.LinkedResources.Add(lnk[i]);
                }

            mailmsg.AlternateViews.Add(htmlView);

            try
            {
                foreach (string s in rcp)
                {
                    mailmsg.To.Add(s);
                }
                mailmsg.IsBodyHtml = true;
                smtp.Send(mailmsg);
                mailmsg.To.Clear();
                return "Success";
            }
            catch (Exception E)
            {
                return "Error During Send";
            }
        }
        public static string emailmultiplerecepents(List<string> sendto, string title, string mymessage, bool linkresource = false, List<LinkedResource> lnk = null)
        {

            string from = "grievance@gla.ac.in";
            string frompass = "Grave@1234";
            string body = "<div style=\"width: 720px; font-family:Trebuchet MS; font-size:11px;\"><table width=\"100%\"><tr><td><table width=\"100%\" ><tr><td style=\"text-align: left; width:150px\"><div style=\"background-image:url('/image/gla.jpg'); height:60px; width:141px \" />  </td><td align='Right' class=\"style2\"><span class=\"style5\">17km Stone, NH-2, Mathura-Delhi Road<br />P.O. Chaumuhan, Mathura-281 406 (U.P.) INDIA</span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Tel.: </span></strong><span class=\"style4\">+91-5662-250900, 250909</span></span><br class=\"style5\" /><span class=\"style3\"><strong><span class=\"style4\">Fax: </span></strong><span class=\"style4\">+91-5662-241687</span></span></td></tr></table></td></tr></table><hr size=\"1\" /><table width=\"100%\"><tr><td class=\"style16\"><br/><p style='font-size:12px' align=\"center\" class=\"MsoNormal\"><strong>" + title + " </strong></p><br/></td></tr><tr><td class=\"style14\"><p class=\"MsoNormal\"><br/><strong style='line-height:1.6;'>Dear Sir/Ma`am</strong> <strong>,</strong></p></td></tr><tr><td class=\"style6\"><p class=\"MsoNormal\" style=\"text-align: justify;line-height: 50%; \"><br/><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; font-size:12px; \"></p>" + mymessage + "<br /><p class=\"MsoNormal\" style=\"text-align: justify; line-height: 150%; \">      <br/><br/>Expecting a positive response, with best wishes.<br/><br/><b> Administration<br/>GLA University, Mathura</b></p></td></tr><tr><td align=\"center\" class=\"style6\"><table cellspacing=\"0\" cellpadding=\"0\" class=\"style1\" width=\"100%\"><tr><td style=\"padding: 10px; text-align: center; background-color: #1a5448; color: #FFFFFF;\">*** This is an automatically generated email, please do not reply ***<br/>Website : <a href=\"http://http://glauniversity.in\"><span style=\"color:white\" >http://glauniversity.in</span></a></td></tr></table></td></tr></table></div>";

            List<string> rcp = new List<string>();

            foreach (string snd in sendto)
            {
                Regex rgx = new Regex(@"^[a-z0-9,!#\$%&'\*\+/=\?\^_`\{\|}~-]+(\.[a-z0-9,!#\$%&'\*\+/=\?\^_`\{\|}~-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*\.([a-z]{2,})$", RegexOptions.IgnoreCase);
                MatchCollection matches = rgx.Matches(snd);
                if (matches.Count <= 0)
                {
                    return "Invalid EMail";
                }
                else
                {
                    rcp.Add(snd);
                }
            }

            if (rcp.Count <= 0)
            {
                return "All Invalid EMail";
            }

            var fromAddress = from;
            string fromPassword = frompass;
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            string subject = textInfo.ToTitleCase(title);

            var smtp = new System.Net.Mail.SmtpClient();
            {
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            }
            MailMessage mailmsg = new MailMessage();
            mailmsg.From = new MailAddress(fromAddress, "GLA University, Mathura");
            mailmsg.Subject = subject;
            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(string.Concat(body), null, "text/html");

            if (linkresource == true)
                for (int i = 0; i < lnk.Count; i++)
                {
                    htmlView.LinkedResources.Add(lnk[i]);
                }

            mailmsg.AlternateViews.Add(htmlView);

            try
            {
                foreach (string s in rcp)
                {
                    mailmsg.To.Add(s);
                }
                mailmsg.IsBodyHtml = true;
                smtp.Send(mailmsg);
                mailmsg.To.Clear();
                return "Success";
            }
            catch (Exception E)
            {
                return "Error During Send";
            }
        }
        public static void ChangeAuthorities(string id)
        {
            string q1 = "SELECT complainttype,complaint_type,complaint_subtype,loctype,hname from complaint WHERE complaintid='" + id + "'; ";
            DataTable dt1 = ExecuteMe.Select(q1, "HostelR");
            if (dt1.Rows.Count > 0)
            {
                string getOfQ = "SELECT Userid,HodId,AoId from complaint_permission WHERE ComplaintFrom='" + dt1.Rows[0][0].ToString() + "' AND ComplaintType='" + dt1.Rows[0][1].ToString() + "' AND ComplaintSubType='" + dt1.Rows[0][2].ToString() + "' AND LocationType='" + dt1.Rows[0][3].ToString() + "' AND Location='" + dt1.Rows[0][4].ToString() + "' AND Role='Officer' AND `Status`='Active'  LIMIT 1;";
                DataTable dt2 = ExecuteMe.Select(getOfQ, "HostelR");
                if (dt2.Rows.Count > 0)
                {
                    string qupdt = "update complaint set SupervisorId='" + dt2.Rows[0][0].ToString() + "',HodId='" + dt2.Rows[0][1].ToString() + "',AoId='" + dt2.Rows[0][2].ToString() + "',CurrentAuthority='Supervisor',CurrentId='" + dt2.Rows[0][0].ToString() + "',LastTransferOn=NOW(),UnderProcessTill=NULL where complaintid='" + id + "';";
                    ExecuteMe.DeleteInsertUpdate(qupdt, "HostelR");
                }
                else
                {
                    DataTable dt5 = ExecuteMe.Select("SELECT Userid,HodId,AoId FROM `complaint_permission` WHERE ComplaintFrom='" + dt1.Rows[0][0].ToString() + "' AND ComplaintType='" + dt1.Rows[0][1].ToString() + "' AND ComplaintSubType='All' AND LocationType='All' AND Location='All' AND Role='Head' AND `Status`='Active' ;", "HostelR");
                    if (dt5.Rows.Count > 0)
                    {
                        string qupdt = "update complaint set SupervisorId='" + dt5.Rows[0][0].ToString() + "',HodId='" + dt5.Rows[0][1].ToString() + "',AoId='" + dt5.Rows[0][2].ToString() + "',CurrentAuthority='HOD',CurrentId='" + dt5.Rows[0][0].ToString() + "',LastTransferOn=NOW(),UnderProcessTill=NULL where complaintid='" + id + "';";
                        ExecuteMe.DeleteInsertUpdate(qupdt, "HostelR");
                    }
                }
            }
        }
        #endregion


        public static Dictionary<string, string> ParseQueryString(string queryString)
        {
            var nvc = HttpUtility.ParseQueryString(queryString);
            return nvc.AllKeys.ToDictionary(k => k, k => nvc[k]);
        }
        public static string CreateQueryString(Dictionary<string, string> parameters)
        {
            return string.Join("&", parameters.Select(kvp =>
               string.Format("{0}={1}", kvp.Key, HttpUtility.UrlEncode(kvp.Value))));
        }
        public static string DecryptWithGLA(string cipherText)
        {
            string EncryptionKey = "GLAUNIVERSITY";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }


        #region masterInfo Related Works
        public static string GetHomePage()
        {
            if (ConfigurationManager.AppSettings["HomePage"] != null)
                return ConfigurationManager.AppSettings["HomePage"];

            return HttpContext.Current.Session["Home"].ToString();
        }

        public static void RedirectToHome()
        {
            var homePage = GetHomePage();

            ClearSessions();

            HttpContext.Current.Response.Redirect(homePage);
        }

        public static void UserIsActive()
        {
            if (HttpContext.Current.Session["User_Info"] == null)
            {
                RedirectToHome();
            }
        }

        public static void ClearSessions()
        {
            HttpContext.Current.Session["StudentSessionMapping"] = null;
            HttpContext.Current.Session["User_ID"] = null;
            HttpContext.Current.Session["User_Info"] = null;
            HttpContext.Current.Session["External_User_Info"] = null;
            HttpContext.Current.Session.Abandon();
            HttpContext.Current.Session.RemoveAll();
        }
        public static UserInfo GetUserDetails(string studentId)
        {
            return new UserInfo();
        }


        #endregion

        public static void SetAllCurrentSession1(List<ApplicationSession> applicationSessions)
        {
            // Set LMS Current Session
            var currentSession = applicationSessions.FirstOrDefault(r => r.ApplicationCode == Application.LMS && r.IsActive);
            if (currentSession != null)
            {
                HttpContext.Current.Session[Application.LMS.ToString()] = currentSession.CurrentSession.ToString();
            }

            // Set AMS Current Session
            currentSession = applicationSessions.FirstOrDefault(r => r.ApplicationCode == Application.AMS && r.IsActive);
            if (currentSession != null)
            {
                HttpContext.Current.Session[Application.AMS.ToString()] = currentSession.CurrentSession.ToString();
            }

            // Set EMS Current Session
            currentSession = applicationSessions.FirstOrDefault(r => r.ApplicationCode == Application.EMS && r.IsActive);
            if (currentSession != null)
            {
                HttpContext.Current.Session[Application.EMS.ToString()] = currentSession.CurrentSession.ToString();
            }

            // Set Placement Current Session
            currentSession = applicationSessions.FirstOrDefault(r => r.ApplicationCode == Application.PLACEMENT && r.IsActive);
            if (currentSession != null)
            {
                HttpContext.Current.Session[Application.PLACEMENT.ToString()] = currentSession.CurrentSession.ToString();
            }

            // Set Summer Current Session
            currentSession = applicationSessions.FirstOrDefault(r => r.ApplicationCode == Application.SUMMER && r.IsActive);
            if (currentSession != null)
            {
                HttpContext.Current.Session[Application.SUMMER.ToString()] = currentSession.CurrentSession.ToString();
            }

            // Set Emersion Current Session
            currentSession = applicationSessions.FirstOrDefault(r => r.ApplicationCode == Application.EMERSION && r.IsActive);
            if (currentSession != null)
            {
                HttpContext.Current.Session[Application.EMERSION.ToString()] = currentSession.CurrentSession.ToString();
            }
        }

        public static string ShrinkURL(string strURL)
        {
            string strHTML = "";
            try
            {
                string URL;
                URL = "http://tinyurl.com/api-create.php?url=" +
                   strURL;

                System.Net.HttpWebRequest objWebRequest;
                System.Net.HttpWebResponse objWebResponse;

                System.IO.StreamReader srReader;

                objWebRequest = (System.Net.HttpWebRequest)System.Net
                   .WebRequest.Create(URL);
                objWebRequest.Method = "GET";

                objWebResponse = (System.Net.HttpWebResponse)objWebRequest
                   .GetResponse();
                srReader = new System.IO.StreamReader(objWebResponse
                   .GetResponseStream());

                strHTML = srReader.ReadToEnd();

                srReader.Close();
                objWebResponse.Close();
                objWebRequest.Abort();
                return strHTML;
            }
            catch (Exception E)
            {
                //   strHTML = "Tiny Url Not Working";
                return strURL;
            }
        }

        public static string GetMaxPaymentLinkId()
        {
            DataTable dt = MyConnections.Select("SELECT CAST(IFNULL((MAX(id)+1),1) AS CHAR) FROM `payment_link_master`;", "Student");
            return dt.Rows[0][0].ToString();
        }
        public static string GetPaymentLoginPage()
        {
            string url = "https://glauniversity.in:8085/Login/Index";
            DataTable dt = MyConnections.Select("SELECT Site FROM `siteurls` WHERE Tag ='Payment Login Page';", "Student");
            if (dt.Rows.Count > 0)
                return dt.Rows[0][0].ToString();
            else
                return url;
        }
        public static int GetPaymentLinkDays()
        {
            int ret = 1;
            DataTable dt = MyConnections.Select("SELECT Text FROM `othervalues` WHERE Type='Payment Link Days';;", "Student");
            if (dt.Rows.Count > 0)
            {
                int yrt;
                int.TryParse(dt.Rows[0][0].ToString(), out yrt);
                ret = yrt;
            }
            return ret;
        }
        public static bool isValidPaymentLink(string id)
        {
            DataTable dt = MyConnections.Select("SELECT * FROM `payment_link_master` WHERE id='" + id + "' AND `Status`='Pending' AND `FROM`<=NOW() AND Till>=NOW();", "Student");
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            return false;
        }
        public static string GetStudentIdOfPaymentLink(string id)
        {
            DataTable dt = MyConnections.Select("SELECT Student_ID FROM `payment_link_master` WHERE id='" + id + "' AND `Status`='Pending' AND `FROM`<=NOW() AND Till>=NOW();", "Student");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            return string.Empty;
        }
        public static string getPaymentLink(string id)
        {
            DataTable dt = MyConnections.Select("SELECT `Host`,`Data`,OtherData FROM `payment_link_master` WHERE id='" + id + "' AND `Status`='Pending' AND `FROM`<=NOW() AND Till>=NOW();", "Student");
            if (dt.Rows.Count <= 0)
            {
                return string.Empty;
            }
            MyConnections.DeleteInsertUpdate("UPDATE `payment_link_master` SET Visit=Visit+1, VisitOn=NOW(),VisitFrom='" + HttpContext.Current.Request.UserHostAddress + "' WHERE id='" + id + "';", "Student");
            MyConnections.DeleteInsertUpdate("INSERT INTO payment_link_visited (PaymentId,`On`,`From`)  VALUES ('" + id + "',NOW(),'" + HttpContext.Current.Request.UserHostAddress + "');", "Student");
            string Url = dt.Rows[0]["Host"].ToString() + "?MyRequest=" + HttpUtility.HtmlEncode(Export.Encrypt(dt.Rows[0]["Data"].ToString()) + "&OtherData=" + HttpUtility.HtmlEncode(Export.Encrypt(dt.Rows[0]["OtherData"].ToString())));
            return Url;
        }

        public static bool IsAllowedForPaymentLink(string empid)
        {
            bool allow = false;
            if (!string.IsNullOrEmpty(empid) && System.Web.HttpContext.Current.Session["Campus"] != null && System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#').Length == 2 && System.Web.HttpContext.Current.Session["AddSession"] != null)
            {
                DataTable dt = MyConnections.Select("SELECT * FROM salary_management.`mission_admission_mapping_permission` WHERE Employee_Code='" + empid + "' AND FIND_IN_SET('" + System.Web.HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) AND `Session`='" + System.Web.HttpContext.Current.Session["AddSession"].ToString() + "' AND AllowPaymentLink='Yes';", "Salary");
                if (dt.Rows.Count > 0)
                {
                    allow = true;
                }
            }
            return allow;
        }

        public static string CheckPreLogin(string userid, string password)
        {
            if (string.IsNullOrEmpty(userid) && string.IsNullOrEmpty(password))
            {
                return "Sorry! Provide UserId And Password";
            }
            else if (string.IsNullOrEmpty(userid))
            {
                return "Sorry! Provide UserId ";
            }
            else if (string.IsNullOrEmpty(password))
            {
                return "Sorry! Provide Password ";
            }
            else if (userid.Contains("'") || userid.Contains("&") || userid.Contains("|") || userid.Contains("#") || userid.Contains("@") || userid.Contains("%"))
            {
                return "Sorry! You Provide Invalid UserId ";
            }
            else
            {
                return "Success";
            }
        }
        public static UserMaster RegularStudentLogin(string userid, string password)
        {
            UserMaster master = new UserMaster();
            string errorMsg = CheckPreLogin(userid, password);
            if (errorMsg != "Success")
            {
                master.ErrorMessage = errorMsg;
                return master;
            }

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

            string mp = "";
            DataTable maint = ExecuteMe.Select("select * from main_dir", "Student");
            if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();
            if (!(Export.EncryptOrDecrypt(dt1.Rows[0]["ParentPassword"].ToString()) == password || Export.EncryptOrDecrypt(dt1.Rows[0][1].ToString()) == password || mp == Export.EncryptOrDecrypt(password)))
            {
                master.ErrorMessage = "Sorry! Regular Student Login-Id And Password Mismatched..";
                return master;
            }
            else
            {
                string logtype = "Student";
                if (Export.EncryptOrDecrypt(dt1.Rows[0]["ParentPassword"].ToString()) == password) logtype = "Student - Parent";
                if (mp == Export.EncryptOrDecrypt(password)) logtype = "Student - Master Key";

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
                    ExecuteMe.DeleteInsertUpdate("UPDATE student_login SET AppLogout=0 WHERE User_ID='" + userid + "'", Connection.Attendance.ToString());

                    ExecuteMe.DeleteInsertUpdate("insert into login_logs values ('" + userid + "','" + logtype + "',now(),'" + HttpContext.Current.Request.UserHostAddress + " - App" + "')", "Student");

                    master.UserId = userid.Trim().ToUpper();
                    master.Name = Export.ToTitle(dt3.Rows[0][0].ToString());
                    master.Role = AppRole.Student.ToString();
                    master.ErrorMessage = Status.Success.ToString();
                    master.EnrollId = dt2.Rows[0][0].ToString();
                    master.CampusCode = dt3.Rows[0]["CampusCode"].ToString();
                    master.LoginType = logtype == "Student - Parent" ? "Parent" : "Student";
                    return master;
                }
            }

        }

        public static UserMaster NewAdmissionStudentLogin(string userid, string password,string loginType)
        {
            UserMaster master = new UserMaster();
            string errorMsg = CheckPreLogin(userid, password);
            if (errorMsg != "Success")
            {
                master.ErrorMessage = errorMsg;
                return master;
            }

            userid = userid.Trim();

            DataTable dr3 = ExecuteMe.Select("select * from barriers", "Lms");
            if (dr3.Rows.Count <= 0 || dr3.Rows[0][0].ToString() != "Activated")
            {
                master.ErrorMessage = "Sorry! This Feature Has Been Temporarily Disabled";
                return master;
            }

            DataTable dt1 = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',B.CampusName,B.CampusCode  from lms.student_master_temp A,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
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

                string mp = "";
                DataTable maint = ExecuteMe.Select("select * from main_dir", "Lms");
                if (maint.Rows.Count > 0) mp = maint.Rows[0][0].ToString();
                if (!(dt1.Rows[0]["MyPassword"].ToString() == password || mp == Export.EncryptOrDecrypt(password)))
                {
                    master.ErrorMessage = "Sorry! New Admission Student Login-Id And Password Mismatched.";
                    return master;
                }
                else
                {
                    master.UserId = userid.Trim().ToUpper();
                    master.Name = Export.ToTitle(dt1.Rows[0]["MyName"].ToString());
                    master.Role = AppRole.Student.ToString();
                    master.ErrorMessage = Status.Success.ToString();
                    master.EnrollId = dt1.Rows[0]["Student_ID"].ToString();
                    master.CampusCode = dt1.Rows[0]["CampusCode"].ToString();
                    master.LoginType = loginType?.Trim();
                    return master;
                }
            }
            else
            {
                dt1 = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',IF(Session=(SELECT CurrentSession FROM gla_student_management.campus_session_mapping C WHERE C.CampusCode=B.CampusCode and C.AdmissionSubSession=A.AdmitSemMode AND C.ApplicationCode=" + (int)Application.LMS + " AND IsActive=1),'Y','N') 'Ses',B.CampusName,B.CampusCode  from signup_student_master_temp A ,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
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

                if (dt1.Rows[0]["Ses"].ToString() == "N" && mp != Export.EncryptOrDecrypt(password))
                {
                    master.ErrorMessage = "Sorry! New Admission Student Account Not Valid For Current Session.";
                    return master;
                }
                if (!(dt1.Rows[0]["MyPassword"].ToString() == password || mp == Export.EncryptOrDecrypt(password)))
                {
                    master.ErrorMessage = "Sorry! New Admission Student Login-Id And Password Mismatched..";
                    return master;
                }
                if (dt1.Rows[0]["Status"].ToString() == "Student Withdrawn->LMS")
                {
                    master.ErrorMessage = "Sorry! This Utility Can Not Be Used By Left Students..";
                    return master;
                }
                else
                {
                    master.UserId = userid.Trim().ToUpper();
                    master.Name = Export.ToTitle(dt1.Rows[0]["MyName"].ToString());
                    master.Role = AppRole.Student.ToString();
                    master.ErrorMessage = Status.Success.ToString();
                    master.EnrollId = string.Empty;
                    master.CampusCode = dt1.Rows[0]["CampusCode"].ToString();
                    master.LoginType = loginType?.Trim();
                    return master;
                }
            }
        }

        public static UserMaster EmployeeLogin(string userid, string password)
        {
            UserMaster master = new UserMaster();
            string errorMsg = CheckPreLogin(userid, password);
            if (errorMsg != "Success")
            {
                master.ErrorMessage = errorMsg;
                return master;
            }
            string query = string.Empty;
            string queryMainPass = string.Empty;

            //First Code find user in salary database if not found then find in student database whose userid starts with GLA,GAL and RES
            query = "select first_name,`Password`,staff_type,deisgnation,B.Type,AppActive,WebActive,AppLogout,AppStudentSearch,AppFacultySearch,AppToBeWatch,AppSalary,ForceChangePassword,AppIp,A.CampusCode from emp_master A, user_login B where A.employee_code=B.Employee_Code And A.employee_code='" + userid + "' And A.`Status`!='INACTIVE'";
            DataTable dt1 = ExecuteMe.Select(query, Connection.Salary.ToString());
            queryMainPass = "select * from salary_management.main";

            if (dt1.Rows.Count == 0)
            {
                query = "select Employee_Name 'first_name',`Password`, 'Admin' as staff_type,'Admin' AS deisgnation,'Admin' AS Type, '1' AS AppActive,'1' AS WebActive,0 AS AppLogout,1 AS AppStudentSearch,1 AS AppFacultySearch,1 AppToBeWatch,1 AS AppSalary,0 as ForceChangePassword,'Admin::1' AS AppIp,A.EmployeeCampusCode 'CampusCode' from gla_student_management.employee_master A, gla_student_management.user_login B where A.Employee_ID=B.User_Id And A.Employee_ID='" + userid + "'";
                dt1 = ExecuteMe.Select(query, Connection.Salary.ToString());
                queryMainPass = "SELECT Field FROM gla_student_management.`main`";
            }


            //if (userid.Trim().ToUpper() == "GLAUADMIN")
            //{
            //    query = "select Employee_Name 'first_name',`Password`, 'Admin' as staff_type,'Admin' AS deisgnation,'Admin' AS Type, '1' AS AppActive,'1' AS WebActive,0 AS AppLogout,1 AS AppStudentSearch,1 AS AppFacultySearch,1 AppToBeWatch,1 AS AppSalary,0 as ForceChangePassword,'Admin::1' AS AppIp,A.EmployeeCampusCode 'CampusCode' from gla_student_management.employee_master A, gla_student_management.user_login B where A.Employee_ID=B.User_Id And A.Employee_ID='GLAUADMIN'";
            //}
            //else
            //{
            //    query = "select first_name,`Password`,staff_type,deisgnation,B.Type,AppActive,WebActive,AppLogout,AppStudentSearch,AppFacultySearch,AppToBeWatch,AppSalary,ForceChangePassword,AppIp,A.CampusCode from emp_master A, user_login B where A.employee_code=B.Employee_Code And A.employee_code='" + userid + "' And A.`Status`!='INACTIVE'";
            //}
            //DataTable dt1 = ExecuteMe.Select(query, Connection.Salary.ToString());

            //query = "select * from main";
            DataTable maint = ExecuteMe.Select(queryMainPass, Connection.Salary.ToString());

            if (dt1.Rows.Count > 0)
            {
                if (dt1.Rows[0]["AppActive"].ToString() != "1" || dt1.Rows[0]["WebActive"].ToString() != "1")
                {
                    master.ErrorMessage = "Sorry! Your Login Has Been Disabled";
                    return master;
                }

                if (dt1.Rows[0][1].ToString() == EncryptOrDecrypt(password) || maint.Rows[0][0].ToString() == EncryptOrDecrypt(password))
                {
                    ExecuteMe.DeleteInsertUpdate("insert into login_logs values ('" + userid.ToUpper() + "','" + dt1.Rows[0]["Type"].ToString() + "',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "-App')", Connection.Salary.ToString());
                    ExecuteMe.DeleteInsertUpdate("update user_login set AppLogout=0 where Employee_Code='" + userid + "'", Connection.Salary.ToString());
                    master.UserId = userid.Trim().ToUpper();
                    master.Name = Export.ToTitle(dt1.Rows[0]["first_name"].ToString());
                    master.Role = AppRole.Employee.ToString();
                    master.ErrorMessage = Status.Success.ToString();
                    master.EnrollId = userid.Trim().ToUpper();
                    master.CampusCode = dt1.Rows[0]["CampusCode"].ToString();
                    master.LoginType = "Employee";
                    return master;
                }
                else
                {
                    master.ErrorMessage = "Sorry! Your User ID & Password Credentials Mismatched!";
                    return master;
                }
            }
            else
            {
                master.ErrorMessage = "Sorry! Account Not Activated Yet!";
                return master;
            }
        }

        public static string GetCouStateDistrict(string counStateDistrict, string target)
        {
            if (!string.IsNullOrEmpty(counStateDistrict))
            {
                string[] splt = counStateDistrict.Split('/');
                if (splt.Count() == 3)
                {
                    if (target == "Country")
                        return splt[2];
                    else if (target == "State")
                        return splt[1];
                    else
                        return splt[0];
                }
                else
                {
                    return string.Empty;
                }
            }
            else
            {
                return string.Empty;
            }
        }
        public class FeeStructure
        {
            public string FeeHead { get; set; }
            public string StudentID { get; set; }
            public string FeeSes { get; set; }
            public string FeeSem { get; set; }
            public string FeeType { get; set; }
            //Gen-Reg-Full
            public string PaymentMode { get; set; }
            public string Full { get; set; }
            public string Half { get; set; }
            public string PartPayment { get; set; }
            public string Rebate { get; set; }

            public string SecurityAmount { get; set; }

            public string AlumniR { get; set; }
            public string Extra1R { get; set; }
            public string Extra2R { get; set; }

            public string RemarkSeaterStopage { get; set; }

            public bool Found { get; set; }


            public string MinAmount { get; set; }
            public string MinEmpAmount { get; set; }
        }

        public static string GetPostersForApp(string Type, bool IsTextOnly)
        {
            string htm = "Select GROUP_CONCAT(CONCAT('http://glauniversity.in/res/',CAST(ReferenceNo as CHAR(30)),'.jpg'),'^About Event : ',Title,'^Event Last Date :',CAST(DATE_FORMAT(EventDate,'%d.%m.%Y') as CHAR) ORDER BY RAND() SEPARATOR '#') 'Details' from wall_summary where `Status`='Active' And Type='" + Type + "' HAVING COUNT(*)>0;";
            if (IsTextOnly)
            {
                htm = "Select GROUP_CONCAT(CONCAT('   • ',Title) ORDER BY RAND() SEPARATOR ' ') 'Details' from (Select Title from wall_summary where `Status`='Active' And Type='" + Type + "' ORDER BY RAND() LIMIT 10)  A;";
            }
            DataTable D = ExecuteMe.Select(htm, Connection.Attendance.ToString());
            if (D.Rows.Count > 0 && D.Rows[0][0].ToString().Trim().Length > 0)
            {
                return D.Rows[0][0].ToString();
            }
            return "";
        }

        public static bool CheckAccess(string empCode, string ColumnName)
        {
            DataTable dtCheck = ExecuteMe.Select("SELECT " + ColumnName + " FROM user_login WHERE Employee_Code='" + empCode + "'", Connection.Salary.ToString());
            if (dtCheck.Rows.Count > 0)
            {
                if (dtCheck.Rows[0][0].ToString() == "1")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public static bool IsHalfRequiredFeeSubmitted(string studentId, string session, string semester)
        {
            DataTable dtFeeCheck = ExecuteMe.Select("SELECT CAST(FLOOR((Half+ExtraRequired/2))+AlumniR+Extra1R+Extra2R+BroughtDown-CarryForward+IF(SecurityAmount is NULL,0,SecurityAmount) as CHAR) 'HalfRequired',(Paid+`Security`+Alumni+Extra1+Extra2+Miss+IF(BroughtDown<0,ABS(BroughtDown),0)+IF(Rebate>Half,Rebate,Rebate/2)) 'Paid' FROM fee_management.fee_stored WHERE `Session`='" + session + "' AND FeeOf='Academic' AND FeeSemester='" + semester + "' AND Student_ID=" + studentId + " AND Rebate>0", "Fee");
            if (dtFeeCheck.Rows.Count > 0)
            {
                int perAcadAmount = 0;
                DataTable dtPermission = ExecuteMe.Select("SELECT AcadBal from student_semester A, student_payment_details B where A.Student_ID=" + studentId + " and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + session + "'", "Student");
                if (dtPermission.Rows.Count > 0)
                    perAcadAmount = Convert.ToInt32(dtPermission.Rows[0][0].ToString());

                int inProcessAmount = Export.GetInProcessAmount(studentId, "Academic", session);

                if ((Convert.ToInt32(dtFeeCheck.Rows[0]["Paid"].ToString()) + perAcadAmount + inProcessAmount) >= Convert.ToInt32(dtFeeCheck.Rows[0]["HalfRequired"].ToString()))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }

        public static string GetStudentOverAllPercentage(string universityRollNo)
        {
            DataTable dtBarrier = ExecuteMe.Select("Select * from prepfeedbacktypes", "Student");
            if (dtBarrier.Rows[0]["Exam"].ToString().Equals("Yes"))
            {
                DataTable dtP = ExecuteMe.Select("SELECT ROUND((Total/MaxMarks)*100,2) 'Per' FROM percentage_based_result WHERE University_Roll_No='" + universityRollNo + "' AND Subject_Code='OP' ORDER BY SemNum DESC LIMIT 0,1", "Exam");
                if (dtP.Rows.Count > 0)
                {
                    return dtP.Rows[0][0].ToString();
                }
                else
                {
                    DataTable dtC = ExecuteMe.Select("SELECT ROUND(CGP/CCredit,2)*10 'Per'  FROM result_cpi WHERE University_Roll_No='" + universityRollNo + "' ORDER BY SemNum DESC LIMIT 0,1 ", "Exam");
                    if (dtC.Rows.Count > 0)
                    {
                        return dtC.Rows[0][0].ToString();
                    }
                    else
                    {
                        return "NA";
                    }
                }
            }
            else
            {
                return "NA";
            }
        }

        public static bool CheckLogout(string universityRollNumber)
        {
            DataTable dataTable = ExecuteMe.Select("SELECT IF(AppActive=0,'Yes',IF(AppLogout=1,'Yes','No')) FROM gla_student_management.student_login WHERE User_ID='" + universityRollNumber + "'", Connection.Attendance.ToString());
            return dataTable.Rows.Count <= 0 ? true : dataTable.Rows[0][0].ToString().Equals("Yes");
        }
        public static byte[] GetPostedFileBites(HttpPostedFile postedFile)
        {
            Stream fs = postedFile.InputStream;
            BinaryReader br = new BinaryReader(fs);
            byte[] bytes = br.ReadBytes((Int32)fs.Length);
            return bytes;
        }

        public static string GetContentPath()
        {
            DataTable dt = MyConnections.Select("SELECT Text FROM `othervalues` WHERE Type='LDPContentPath';", "Student");
            if (dt.Rows.Count > 0 && dt.Rows[0][0] != null && !string.IsNullOrWhiteSpace(dt.Rows[0][0].ToString()))
            {
                return dt.Rows[0][0].ToString();
            }
            return "https://glauniversity.in:8107";
        }
        public static DateTime stringtodatetime(string value)
        {
            string dateString = value;
            string format = "yyyy-MM-dd";
            // Using DateTime.ParseExact
            DateTime parsedDateTime = DateTime.ParseExact(dateString, format, System.Globalization.CultureInfo.InvariantCulture);
            Console.WriteLine("Parsed DateTime: " + parsedDateTime);

            // Using DateTime.TryParseExact (with error handling)
            DateTime resultDateTime;
            if (DateTime.TryParseExact(dateString, format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out resultDateTime))
            {
                Console.WriteLine("Parsed DateTime (TryParseExact): " + resultDateTime);
            }
            else
            {
                Console.WriteLine("Failed to parse the string as DateTime.");
            }
            return resultDateTime;
        }

        public static long GetNoOfMonthsExperience(string empCode, string leavedate)
        {
            DataTable dt = ExecuteMe.Select("SELECT TIMESTAMPDIFF(MONTH, doj, '" + leavedate + "')  FROM `emp_master` WHERE employee_code='" + empCode + "';", Connection.Salary.ToString());
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0] == null || string.IsNullOrWhiteSpace(dt.Rows[0][0].ToString()) ? 0 : long.Parse(dt.Rows[0][0].ToString());
            }
            return 0;
        }
        public static bool IsWorkFromHomeWithPending(string EmpCode, string OnDate)
        {
            DataTable WFH = ExecuteMe.Select("SELECT * from lwpentries_approval where LeaveType='WFH' And Extension='Y' And LeaveMonth='" + OnDate + "' And `Status`!='Rejected' And Employee_Code='" + EmpCode + "'", Connection.Salary.ToString());
            if (WFH.Rows.Count > 0) return true;
            return false;
        }

        public static bool IsEarlyJoining(string rollNo)
        {
            DataTable dataTable = ExecuteMe.Select("SELECT Student_ID,IF(SUM(IF(ReturnedStatus='Pending',1,0))>0,'Y','N') 'EJ' from placement_management.student_earlyjoining where FinalStatus='Approved' AND University_RollNo='" + rollNo + "'  GROUP BY Student_ID", Connection.Placement.ToString());
            if (dataTable.Rows.Count > 0 && dataTable.Rows[0]["EJ"].ToString() == "Y")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region payment related code
        public static string Encrypt(string clearText, string key)
        {
            if (string.IsNullOrWhiteSpace(clearText) || string.IsNullOrWhiteSpace(key))
                return clearText;

            var clearBytes = Encoding.Unicode.GetBytes(clearText);

            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string Decrypt(string cipherText, string key)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cipherText) || string.IsNullOrWhiteSpace(key))
                    return cipherText;

                cipherText = cipherText.Replace(" ", "+");

                var cipherBytes = Convert.FromBase64String(cipherText);

                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
                return cipherText;
            }
            catch (Exception E)
            {
                return "";
            }
        }

        public static void GetRollAndRegNo(string ID, bool WantRNo, bool WantRegNo, bool WantFileNo, out string RNo, out string RegNo, out string FileNo)
        {
            RNo = "";
            RegNo = "";
            FileNo = "";

            if (ID != "" && WantRNo)
            {
                DataTable E = ExecuteMe.Select("Select University_Roll_No from student_master_exam where Student_ID='" + ID.Trim() + "'", "Exam");
                if (E.Rows.Count > 0)
                {
                    RNo = E.Rows[0][0].ToString();
                }
            }

            if (ID != "" && (WantRNo || WantFileNo))
            {
                DataTable E = ExecuteMe.Select("Select Mode_GLAU_Rgno,File_No from student_master where Student_ID=" + ID.Trim() + "", "Attendance");
                if (E.Rows.Count > 0)
                {
                    RegNo = E.Rows[0][0].ToString();
                    FileNo = E.Rows[0][1].ToString();
                }
            }
        }
        public static DataTable GetEligibleBanks(int campusCode, FeeHead feeHead = FeeHead.All, List<PaymentMode> allowPaymentModes = null, List<PaymentBank> allowPaymentBanks = null, List<PaymentBank> blockPaymentBanks = null, string additionalCondition = "", string orderBy = "", bool onlyActive = true, DropDownList fillDropDown = null)

        {
            var Condition = " `Status`='Active' ";

            if (!onlyActive)
                Condition = " true ";

            if (campusCode > 0)
                Condition = $"{Condition} And FIND_IN_SET({campusCode},CampusCodes)";

            if (feeHead != FeeHead.All)
                Condition = $"{Condition} And AccountType='{feeHead.ToString()}'";

            if (feeHead != FeeHead.All)
                Condition = $"{Condition} And AccountType='{feeHead.ToString()}'";

            if (allowPaymentModes != null && allowPaymentModes.Count > 0)
            {
                Condition = $"{Condition} And {GetPaymentMode(allowPaymentModes)}";
            }

            if (allowPaymentBanks != null && allowPaymentBanks.Count > 0)
            {
                var bank = allowPaymentBanks.Select(p => string.Concat("'", p.ToString(), "'")).ToList();
                Condition = $"{Condition} And BankName in ({string.Join(",", bank)}";
            }

            if (blockPaymentBanks != null && blockPaymentBanks.Count > 0)
            {
                var bank = blockPaymentBanks.Select(p => string.Concat("'", p.ToString(), "'")).ToList();
                Condition = $"{Condition} And BankName not in ({string.Join(",", bank)}";
            }

            if (!string.IsNullOrWhiteSpace(additionalCondition))
            {
                if (additionalCondition.ToLower().Trim().StartsWith("and "))
                {
                    Condition = $"{Condition} {additionalCondition}";
                }
                else
                {
                    Condition = $"{Condition} and {additionalCondition}";
                }
            }

            if (string.IsNullOrWhiteSpace(orderBy)) orderBy = "FIELD(BankName,'IOB','HDFC','SBI','ICICI','EPAY','HDFCO','HDFCOO'),BankName";

            var dataTable = ExecuteMe.Select(SQL.SQL_GET_BANK_LIST, Condition, orderBy, connectionName: Connection.Attendance);

            if (fillDropDown != null)
            {
                fillDropDown.Items.Clear();

                {
                    foreach (DataRow R in dataTable.Rows)
                    {
                        fillDropDown.Items.Add(new ListItem(R["BankName"].ToString(), R["PaymentGroupNo"].ToString()));
                    }
                }
            }

            return dataTable;
        }
        private static string GetPaymentMode(List<PaymentMode> paymentModes)
        {
            var result = string.Empty;

            foreach (var keyValuePair in paymentModes)
            {
                result = $"{result} {keyValuePair.ToString()} = 1 or";
            }

            if (!string.IsNullOrWhiteSpace(result))
                result = $" ({result.Substring(0, result.Length - 2)})";

            return result;
        }
        internal static void CallHDFC(string TXT_requesttype, string TXT_merchantcode, string TXT_MerchantTxnRefNo, string TXT_ITC, string TXT_Amount, string TXT_Currencycode, string TXT_uniqueCustomerID, string TXT_returnURL, string TXT_StoSreturnURL, string TXT_TPSLTXNID, string TXT_Shoppingcartdetails, string TXT_TxnDate, string TXT_Email, string TXT_mobileNo, string TXT_Bankcode, string TXT_customerName, string TXT_CardID, string TXT_IsKey, string TXT_IsIv, string TXT_propertyPath, out string lblResponse, out string lblError)
        {
            lblResponse = "";
            lblError = "";
            try
            {
                lblResponse = "";
                lblError = "";
                RequestURL objRequestURL = new RequestURL();
                if (String.IsNullOrEmpty(TXT_propertyPath) && String.IsNullOrEmpty(TXT_IsIv) && String.IsNullOrEmpty(TXT_IsKey))
                {
                    lblResponse = "Please Enter Property file path or Key and Iv.";
                    return;
                }


                String response = "";


                {
                    lblError = "";
                    {
                        {
                            lblError = "";
                            objRequestURL.strProxyAuthReq = "N";
                            objRequestURL.strProxyAddress = "http://10.10.100.8:8000/";
                            objRequestURL.strUserName = "74390";
                            objRequestURL.strPassword = "jul@2015";
                            objRequestURL.strIgnoreSSL = "Y";
                            //objRequestURL.web

                            response = objRequestURL.SendRequest
                                (
                                      TXT_requesttype
                                    , TXT_merchantcode
                                    , TXT_MerchantTxnRefNo
                                    , TXT_ITC, TXT_Amount
                                    , TXT_Currencycode
                                    , TXT_uniqueCustomerID
                                    , TXT_returnURL
                                    , TXT_StoSreturnURL
                                    , TXT_TPSLTXNID
                                    , TXT_Shoppingcartdetails
                                    , TXT_TxnDate
                                    , TXT_Email
                                    , TXT_mobileNo
                                    , TXT_Bankcode
                                    , TXT_customerName
                                    , TXT_CardID
                                    //, "NA"
                                    , TXT_IsKey
                                    , TXT_IsIv
                                );
                        }
                    }

                    String strResponse = response.ToUpper();

                    bool IsValid = false;
                    int Count = 3;
                    for (int i = 0; i < Count; i++)
                    {
                        if (strResponse.StartsWith("ERROR"))
                        {
                            if (strResponse == "ERROR073")
                            {
                                {
                                    lblError = null;
                                    response = objRequestURL.SendRequest
                                      (
                                      TXT_requesttype
                                      , TXT_merchantcode
                                      , TXT_MerchantTxnRefNo
                                      , TXT_ITC, TXT_Amount
                                      , TXT_Currencycode
                                      , TXT_uniqueCustomerID
                                      , TXT_returnURL
                                      , TXT_StoSreturnURL
                                      , TXT_TPSLTXNID
                                      , TXT_Shoppingcartdetails
                                      , TXT_TxnDate
                                      , TXT_Email
                                      , TXT_mobileNo
                                      , TXT_Bankcode
                                      , TXT_customerName
                                      , TXT_CardID
                                      //, "NA"
                                      , TXT_IsKey
                                      , TXT_IsIv
                                      );
                                }
                                strResponse = response.ToUpper();
                                // }
                            }
                            else
                            {
                                lblResponse = response;
                                break;
                            }
                        }
                        else
                        {
                            IsValid = true;
                            break;
                        }
                    }

                    {
                        if (IsValid)
                        {
                            HttpContext.Current.Session["Merchant_Code"] = TXT_merchantcode;
                            {
                                HttpContext.Current.Session["IsKey"] = TXT_IsKey;
                                HttpContext.Current.Session["IsIv"] = TXT_IsIv;
                            }
                            AutoSubmitFormHDFC(response);
                        }

                    }
                }
            }
            catch (System.Threading.ThreadAbortException err)
            {
                //System.Threading.Thread.ResetAbort();
            }
            catch (Exception E)
            {
                {
                    string filePath = HttpContext.Current.Server.MapPath("~/HDFC.txt");
                    using (StreamWriter writer = new StreamWriter(filePath, true))
                    {
                        writer.WriteLine("HDFC CallChalllan : " + DateTime.Now.ToLongDateString() + Environment.NewLine + " Message " + E.Message + " Exception " + E.InnerException + " Trace " + E.StackTrace + Environment.NewLine);
                    }
                }
                string ss = E.Message;
            }
        }


        public static void AutoSubmitFormHDFC(string url)
        {
            HttpContext.Current.Response.Clear();
            var sb = new System.Text.StringBuilder();
            sb.Append("<html>");
            sb.AppendFormat("<body onload='document.forms[0].submit()'>");
            sb.AppendFormat("<form name='s1_2' id='s1_2' action='" + url + "' method='post'>", url);
            sb.Append("</form>");
            sb.Append("</body>");
            sb.Append("</html>");
            HttpContext.Current.Response.Write(sb.ToString());
            HttpContext.Current.Response.End();
        }

        internal static bool CallHDFCBool(string TXT_requesttype, string TXT_merchantcode, string TXT_MerchantTxnRefNo, string TXT_ITC, string TXT_Amount, string TXT_Currencycode, string TXT_uniqueCustomerID, string TXT_returnURL, string TXT_StoSreturnURL, string TXT_TPSLTXNID, string TXT_Shoppingcartdetails, string TXT_TxnDate, string TXT_Email, string TXT_mobileNo, string TXT_Bankcode, string TXT_customerName, string TXT_CardID, string TXT_IsKey, string TXT_IsIv, string TXT_propertyPath, out string lblResponse, out string lblError, out String response)
        {
            response = "";
            lblResponse = "";
            lblError = "";
            try
            {
                lblResponse = "";
                lblError = "";
                RequestURL objRequestURL = new RequestURL();
                if (String.IsNullOrEmpty(TXT_propertyPath) && String.IsNullOrEmpty(TXT_IsIv) && String.IsNullOrEmpty(TXT_IsKey))
                {
                    lblResponse = "Please Enter Property file path or Key and Iv.";
                    return false;
                }


                {
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                           | SecurityProtocolType.Tls11
                           | SecurityProtocolType.Tls12
                           | SecurityProtocolType.Ssl3;

                    lblError = "";
                    {
                        {
                            lblError = "";
                            objRequestURL.strProxyAuthReq = "N";
                            objRequestURL.strProxyAddress = "http://10.10.100.8:8000/";
                            objRequestURL.strUserName = "74390";
                            objRequestURL.strPassword = "jul@2015";
                            objRequestURL.strIgnoreSSL = "Y";
                            //objRequestURL.web

                            response = objRequestURL.SendRequest
                                (
                                      TXT_requesttype
                                    , TXT_merchantcode
                                    , TXT_MerchantTxnRefNo
                                    , TXT_ITC, TXT_Amount
                                    , TXT_Currencycode
                                    , TXT_uniqueCustomerID
                                    , TXT_returnURL
                                    , TXT_StoSreturnURL
                                    , TXT_TPSLTXNID
                                    , TXT_Shoppingcartdetails
                                    , TXT_TxnDate
                                    , TXT_Email
                                    , TXT_mobileNo
                                    , TXT_Bankcode
                                    , TXT_customerName
                                    , TXT_CardID
                                    //, "NA"
                                    , TXT_IsKey
                                    , TXT_IsIv
                                );
                        }
                    }

                    String strResponse = response.ToUpper();

                    bool IsValid = false;
                    int Count = 3;
                    for (int i = 0; i < Count; i++)
                    {
                        if (strResponse.StartsWith("ERROR"))
                        {
                            if (strResponse == "ERROR073")
                            {
                                {
                                    lblError = null;
                                    response = objRequestURL.SendRequest
                                      (
                                      TXT_requesttype
                                      , TXT_merchantcode
                                      , TXT_MerchantTxnRefNo
                                      , TXT_ITC, TXT_Amount
                                      , TXT_Currencycode
                                      , TXT_uniqueCustomerID
                                      , TXT_returnURL
                                      , TXT_StoSreturnURL
                                      , TXT_TPSLTXNID
                                      , TXT_Shoppingcartdetails
                                      , TXT_TxnDate
                                      , TXT_Email
                                      , TXT_mobileNo
                                      , TXT_Bankcode
                                      , TXT_customerName
                                      , TXT_CardID
                                      //, "NA"
                                      , TXT_IsKey
                                      , TXT_IsIv
                                      );
                                }
                                strResponse = response.ToUpper();
                                // }
                            }
                            else
                            {
                                lblResponse = response;
                                break;
                            }
                        }
                        else
                        {
                            IsValid = true;
                            break;
                        }
                    }

                    {
                        if (IsValid)
                        {
                            return true;
                        }

                    }
                }
            }
            catch (Exception E)
            {
                string ss = E.Message;
            }
            return false;
        }
        public static Dictionary<string, string> ConvertPaymentOtherDataToDictionary(string RequestData)
        {
            Dictionary<string, string> OtherData = new Dictionary<string, string>();
            string[] SpiltedData = RequestData.Split('|');
            foreach (string K in SpiltedData)
            {
                string[] KeyAndData = K.Split('@');
                if (KeyAndData.Length == 2)
                {
                    if (OtherData.ContainsKey(KeyAndData[0]) == false)
                    {
                        OtherData.Add(KeyAndData[0], KeyAndData[1]);
                    }
                }
            }
            return OtherData;
        }
        public static string GetCampusName(string campusCode)
        {
            if (string.IsNullOrWhiteSpace(campusCode)) return string.Empty;

            var result = ExecuteMe.Select($"{SQL.SQL_GET_CAMPUS_MASTER} where CampusCode='{campusCode}'", "Attendance");

            if (result.Rows.Count > 0) return result.Rows[0]["CampusName"].ToString();

            return string.Empty;
        }
        public static bool SetStudentFeeStructure(FeeStructureOperation feeStructureOperation, FeeHead feeHead, string Category, string StudentId, string Ses, string Sem)
        {
            Sem = !string.IsNullOrWhiteSpace(Sem) ? Sem : GetStudentCurrentSem(StudentId);

            var param = SetStudentFeeStructureParam(feeStructureOperation, feeHead, Category, StudentId, Ses, Sem);

            var dataSet = ExecuteMe.Select(SQL.SQL_PROCEDURE_SetStudentFeeStructure, Connection.Attendance.ToString(), param);

            if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
            {
                int result = 0;

                int.TryParse(dataSet.Tables[0].Rows[0][0].ToString(), out result);

                return result == 1;
            }

            return false;
        }
        private static List<string> SetStudentFeeStructureParam(FeeStructureOperation feeStructureOperation, FeeHead feeHead, string Category, string studentId, string session, string sem)
        {
            if (feeHead == FeeHead.Academic)
            {
                Category = ToTitle(string.IsNullOrWhiteSpace(Category) ? string.Empty : Category);

                if (Category != "Full" && Category != "Half")
                    Category = "Half";
            }

            var param = new List<string>();
            param.Add($"PMode#{feeStructureOperation.ToString()}");
            param.Add($"PAccount#{feeHead.ToString()}");
            param.Add($"PCategory#{Category}");
            param.Add($"PStudentID#{studentId}");
            param.Add($"PSession#{session}");
            param.Add($"PSemester#{sem}");
            return param;
        }
        #endregion

        //Get Hostels Condition if was in Outside Campus Hostels In Previos Session

        public static bool WasOutSideHostellerPreviosYear()
        {
            DataTable dt = ExecuteMe.Select("SELECT PrevSession FROM hostel.`current_session`;", "Hostel");

            string gender = HttpContext.Current.Session["Details"].ToString().Split('#')[11];

            DataTable outSide = ExecuteMe.Select("SELECT OutsideBookingOnlyOutSide FROM hostel.`hostel_location_booking_conditions` WHERE OutsideBookingOnlyOutSide='Yes' AND Gender='" + gender + "';", "Hostel");

            if (dt.Rows.Count > 0 && outSide.Rows.Count > 0)
            {
                DataTable dtStf = ExecuteMe.Select("SELECT * FROM hostel.`hostelmaster` WHERE regno='" + HttpContext.Current.Session["Student_RNO"].ToString() + "' AND `session`='" + dt.Rows[0][0].ToString() + "' AND `Status` IN ('Booked','Reported') AND hname IN (SELECT DISTINCT hname FROM hostels_location);", "Hostel");
                if (dtStf.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public static bool WasInSideHostellerPreviosYear()
        {
            DataTable dt = ExecuteMe.Select("SELECT PrevSession FROM hostel.`current_session`;", "Hostel");

            string gender = HttpContext.Current.Session["Details"].ToString().Split('#')[11];

            DataTable outSide = ExecuteMe.Select("SELECT InsideBookingOnlyInSide FROM hostel.`hostel_location_booking_conditions` WHERE InsideBookingOnlyInSide='Yes'  AND Gender='" + gender + "';", "Hostel");

            if (dt.Rows.Count > 0 && outSide.Rows.Count > 0)
            {
                DataTable dtStf = ExecuteMe.Select("SELECT * FROM hostel.`hostelmaster` WHERE regno='" + HttpContext.Current.Session["Student_RNO"].ToString() + "' AND `session`='" + dt.Rows[0][0].ToString() + "' AND `Status` IN ('Booked','Reported') AND hname NOT IN (SELECT DISTINCT hname FROM hostels_location);", "Hostel");
                if (dtStf.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public static bool ChallanHostelOnly()
        {
            string gender = HttpContext.Current.Session["Details"].ToString().Split('#')[11];
            DataTable challanHostelOnly = ExecuteMe.Select("SELECT ChallanHostelOnly FROM hostel.`hostel_location_booking_conditions` WHERE ChallanHostelOnly='Yes'  AND Gender='" + gender + "';", "Hostel");
            if (challanHostelOnly.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static List<QuizOptionsList> GetQuizQuestionsAttemptedStatus(string QuizNo)
        {
            string StudentId = HttpContext.Current.Session["Student_ID"]?.ToString();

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
        public static string GetSubSession(string courseCode)
        {
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT AdmissionSubSession FROM lms.course_campus_mapping WHERE CourseCode=" + courseCode, Connection.LMS.ToString());
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else
            {
                return "";
            }
        }

        public static bool IsSessionMappedInDb(string campusCode, Application application, string admissionSubSession)
        {
            DataTable dataTable = ExecuteMe.Select("SELECT CurrentSession FROM campus_session_mapping  WHERE IsActive=1 AND CampusCode=" + campusCode + " AND ApplicationCode=" + (int)application + " AND AdmissionSubSession='" + admissionSubSession.ToString() + "'", "Student");
            if (dataTable.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static string GetCurrentSession(string univRollOrStudentId, Application application)
        {
            if (string.IsNullOrEmpty(univRollOrStudentId))
            {
                return string.Empty;
            }
            string query = "SELECT IFNULL(CurrentSession,'') FROM (SELECT AdmissionSubSession,CampusCode FROM gla_student_management.student_semester WHERE (MRollNo='" + univRollOrStudentId + "' OR Student_ID='" + univRollOrStudentId + "')) A,gla_student_management.campus_session_mapping B WHERE B.IsActive=1 AND B.ApplicationCode='" + (int)application + "' AND B.CampusCode=A.CampusCode AND B.AdmissionSubSession=A.AdmissionSubSession;";
            DataTable dataTable = ExecuteMe.Select(query, "Student");
            if (dataTable.Rows.Count > 0)
            {
                return dataTable.Rows[0][0].ToString();
            }
            else
            {
                return string.Empty;
            }

        }

        public static string GetCurrentSessionByStidOrRollNo(string univRollOrStudentId, Application application)
        {
            if (string.IsNullOrEmpty(univRollOrStudentId))
            {
                return string.Empty;
            }
            string query = "SELECT IFNULL(CurrentSession,'') FROM (SELECT AdmissionSubSession,CampusCode FROM gla_student_management.student_semester WHERE (MRollNo='" + univRollOrStudentId + "' OR Student_ID='" + univRollOrStudentId + "')) A,gla_student_management.campus_session_mapping B WHERE B.IsActive=1 AND B.ApplicationCode='" + (int)application + "' AND B.CampusCode=A.CampusCode AND B.AdmissionSubSession=A.AdmissionSubSession;";
            DataTable dataTable = MyConnections.Select(query, "Attendance");
            if (dataTable.Rows.Count > 0)
            {
                return dataTable.Rows[0][0].ToString();
            }
            else
            {
                return string.Empty;
            }
        }
        public static string GetDefaultCurrentSession()
        {
            DataTable dt = MyConnections.Select("SELECT CurrentSession FROM campus_session_mapping X WHERE X.IsActive=1 AND X.CampusCode=101 AND X.ApplicationCode=0 AND X.AdmissionSubSession='Summer'", connectionName: Connection.Attendance);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0]?.ToString();
            }
            return "";
        }
        public static string EncryptByExternal(string clearText, string key)
        {
            string EncryptionKey = key + "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string DecryptByExternal(string cipherText, string key)
        {
            string EncryptionKey = key + "GLA" + DateTime.Now.Year + "UNI" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "VER" + DateTime.Now.Day.ToString().PadLeft(2, '0') + "SITY";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }

        public static string GetFeeSession(string CampusCode, string SubSession, FeeType feeType)
        {
            if (string.IsNullOrWhiteSpace(CampusCode) || string.IsNullOrWhiteSpace(SubSession) || string.IsNullOrWhiteSpace(feeType.ToString()))
            {
                return "";
            }
            string q = $"SELECT {feeType.ToString()} from fee_management.current_fee_session WHERE CampusCode={CampusCode} AND AdmissionSubSession='{SubSession}'";
            DataTable dt = ExecuteMe.Select(q, connectionName: Connection.Fee);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0]?.ToString() ?? "";
            }
            return "";
        }
        public static string GetStudentFeeSession(StudentInputType studentInputType, string studentIdentifier, FeeType feeType)
        {
            if (string.IsNullOrWhiteSpace(studentInputType.ToString()) || string.IsNullOrWhiteSpace(studentIdentifier) || string.IsNullOrWhiteSpace(feeType.ToString()))
            {
                return "";
            }

            string q = "";
            switch (studentInputType)
            {
                case StudentInputType.RegistrationNo:
                    q = $"SELECT CampusCode,AdmitSemMode from lms.student_master_temp where Mode_GLAU_Rgno='{studentIdentifier}'";
                    break;
                case StudentInputType.RollNo:
                    q = $"SELECT CampusCode,AdmissionSubSession from gla_student_management.student_semester where MRollNo='{studentIdentifier}'";
                    break;
                case StudentInputType.StudentID:
                    q = $"SELECT CampusCode,AdmissionSubSession from gla_student_management.student_semester where Student_ID='{studentIdentifier}'";
                    break;
            }

            if (q == "")
            {
                return "";
            }

            DataTable dt = ExecuteMe.Select(q, connectionName: Connection.Attendance);
            if (dt.Rows.Count <= 0)
            {
                return "";
            }

            string CampusCode = dt.Rows[0][0]?.ToString() ?? "";
            string SubSession = dt.Rows[0][1]?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(CampusCode) || string.IsNullOrWhiteSpace(SubSession))
            {
                return "";
            }

            return GetFeeSession(CampusCode, SubSession, feeType);
        }

        public static string EmbedCampusCodeAndSubSession()
        {
            return " and CampusCode=" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + " and AdmissionSubSession='" + HttpContext.Current.Session["AdmissionSubSession"].ToString() + "'";
        }

        public static int GetSportFine(string studentId)
        {
            DataTable dataTable = ExecuteMe.Select("SELECT IFNULL(SUM(Amount),0) FROM `fee_stored_other` WHERE Student_ID='" + studentId + "' AND  TRIM(Remark)='Sports Fine' AND `Status`='Pending' ", connectionName: Connection.Fee);
            if (dataTable.Rows.Count > 0)
            {
                return Convert.ToInt32(dataTable.Rows[0][0].ToString());
            }
            return 0;
        }

        public static string CheckOfficialEmail(string studentId)
        {
            DataTable dataTable = ExecuteMe.Select("SELECT Sub_Category 'OfficialEmail',Email 'PersonalEmail' FROM gla_student_management.student_master WHERE Student_ID='" + studentId + "';", connectionName: Connection.Attendance);
            if (dataTable.Rows.Count > 0)
            {
                return dataTable.Rows[0]["OfficialEmail"].ToString();
            }
            else
            {
                return (string.Empty);
            }
        }
        public static string CheckPersonalEmail(string studentId)
        {
            DataTable dataTable = ExecuteMe.Select("SELECT Sub_Category 'OfficialEmail',Email 'PersonalEmail' FROM gla_student_management.student_master WHERE Student_ID='" + studentId + "';", connectionName: Connection.Attendance);
            if (dataTable.Rows.Count > 0)
            {
                return dataTable.Rows[0]["PersonalEmail"].ToString();
            }
            else
            {
                return (string.Empty);
            }
        }
        public static string CheckOneAnotherContactNo(string studentId)
        {
            DataTable dtByPass = ExecuteMe.Select($"SELECT * FROM `bypass_master` WHERE  ByPassType IN ('Father Contact No Match With Other Student Father Contact No','Father Name Match With Other Student Father Name') AND (StudentId='{studentId}' or StudentId2='{studentId}' or StudentId3='{studentId}' or StudentId4='{studentId}');",connectionName:Connection.Attendance);
            if (dtByPass.Rows.Count > 0)
            {
                return string.Empty;
            }

            DataTable dtAll = ExecuteMe.Select("SELECT A.Student_ID,Corr_Mob_Father as 'FatherContact',Corr_Mob_Student as 'StudentContact',Emergency_Person_Mbno as 'EmgContact', Col4 as 'MotherContact' FROM gla_student_management.student_master A,gla_student_management.student_semester B,gla_student_management.student_admission_extra_details C WHERE A.Student_ID=B.Student_ID AND B.Student_ID=C.Student_ID AND C.Col4!='' AND B.Semester!='PO' AND B.`Status` IN ('Y','N') and A.Student_ID!=" + studentId + " and B.CampusCode!=103", connectionName: Connection.Attendance);

            DataTable dtStu = ExecuteMe.Select("SELECT Corr_Mob_Student as 'StudentContact',Corr_Mob_Father as 'FatherContact',C.Col4 as 'MotherContact',Emergency_Person_Mbno as 'EmgContact' FROM gla_student_management.student_master A,gla_student_management.student_semester B,gla_student_management.student_admission_extra_details C WHERE A.Student_ID=B.Student_ID AND B.Student_ID=C.Student_ID AND A.Student_ID=" + studentId + "", connectionName: Connection.Attendance);

            string contactNo = string.Empty;
            int count = 0; bool found = false;
            //student contact no matched with any other contact no
            count = dtAll.AsEnumerable().Where(p => p.Field<string>("FatherContact") == dtStu.Rows[0]["StudentContact"].ToString() || p.Field<string>("StudentContact") == dtStu.Rows[0]["StudentContact"].ToString() || p.Field<string>("MotherContact") == dtStu.Rows[0]["StudentContact"].ToString()).Count(); //|| p.Field<string>("EmgContact") == dtStu.Rows[0]["StudentContact"].ToString()
            if (count > 0)
            {
                found = true;
                contactNo = "Your contact no,";
            }

            //father contact no matched with any other contact no
            count = dtAll.AsEnumerable().Where(p => p.Field<string>("FatherContact") == dtStu.Rows[0]["FatherContact"].ToString() || p.Field<string>("StudentContact") == dtStu.Rows[0]["FatherContact"].ToString() || p.Field<string>("MotherContact") == dtStu.Rows[0]["FatherContact"].ToString()).Count();
            if (count > 0)
            {
                found = true;
                contactNo += "father's contact no,";
            }

            //mother contact no matched with any other contact no
            //Mother Contact No Check Stopped By Anshy Sir On 2025-06-12
            //count = dtAll.AsEnumerable().Where(p => p.Field<string>("FatherContact") == dtStu.Rows[0]["MotherContact"].ToString() || p.Field<string>("StudentContact") == dtStu.Rows[0]["MotherContact"].ToString() || p.Field<string>("MotherContact") == dtStu.Rows[0]["MotherContact"].ToString()).Count();
            //if (count > 0)
            //{
            //    found = true;
            //    contactNo += "mother's contact no,";
            //}


            //emergency contact no matched with any other contact no
            //count = dtAll.AsEnumerable().Where(p => p.Field<string>("StudentContact") == dtStu.Rows[0]["EmgContact"].ToString() || p.Field<string>("EmgContact") == dtStu.Rows[0]["EmgContact"].ToString() ).Count();

            //if (count > 0)
            //{
            //    found = true;
            //    contactNo += "emergency contact person's contact no";
            //}
            if (found)
            {
                contactNo = contactNo.Substring(0, contactNo.Length - 1) + " is already used by another student.";
            }
            return contactNo;
        }

        public static bool SessionReAssign(string univRoll)
        {
            DataTable dtCheck = ExecuteMe.Select("SELECT * FROM session_manager WHERE UniversityRollNo='" + univRoll + "' AND DATE(PaymentOn)=DATE(NOW()) ORDER BY PaymentOn DESC LIMIT 1", "Student");
            if (dtCheck.Rows.Count > 0)
            {
                string mytype = univRoll.Contains("GLA") ? "New Admission" : "Regular Student";
                string userid = univRoll.Trim();

                userid = univRoll.ToUpper().Trim();

                MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);

                if (mytype == "Regular Student")
                {
                    DataTable dt2 = ExecuteMe.Select("select Student_ID from student_master_exam where University_Roll_No = '" + userid + "'", "Exam");
                    DataTable dt3 = ExecuteMe.Select("select Student_FName,Tag,B.Semester,B.Status,Session,C.Code,C.MinQual,MinPer,MinPCM,Relaxation,MinAge,C.Branch,A.Gender,Lib_Code,C.Type,B.AdmitSemMode,D.CampusName,D.CampusCode,A.Mode_GLAU_Rgno,B.AdmissionSubSession,B.EStudent_ID from student_master A,student_semester B,course C,campus_master D where A.Student_ID=B.Student_ID And C.Code=B.Course_Code AND B.CampusCode=D.CampusCode And A.Student_ID = '" + dt2.Rows[0][0].ToString() + "'", "Student");


                    HttpContext.Current.Session["Campus"] = dt3.Rows[0]["CampusName"].ToString() + "#" + dt3.Rows[0]["CampusCode"].ToString();
                    HttpContext.Current.Session["AdmissionSubSession"] = dt3.Rows[0]["AdmissionSubSession"].ToString();

                    MetaDataExtensions metaDataExtensions = new MetaDataExtensions();
                    metaDataExtensions.InitStudentSessions();

                    HttpContext.Current.Session["SemType"] = dt3.Rows[0]["AdmitSemMode"].ToString();
                    HttpContext.Current.Session["AdmitMode"] = dt3.Rows[0]["Type"].ToString();
                    DataTable dtSemType = ExecuteMe.Select("SELECT MySemType from student_semester A, semtocourse B where Student_ID='" + dt2.Rows[0][0].ToString() + "'  And A.Course_Code=B.Course_Code And A.Semester=B.Semester;", "Student");
                    if (dtSemType.Rows.Count > 0) HttpContext.Current.Session["SemType"] = dtSemType.Rows[0][0].ToString();

                    HttpContext.Current.Session["Student_Name"] = Export.ToTitle(dt3.Rows[0][0].ToString());
                    HttpContext.Current.Session["Temp_User_Name"] = Export.ToTitle(dt3.Rows[0][0].ToString());
                    HttpContext.Current.Session["LibCode"] = dt3.Rows[0]["Lib_Code"].ToString();
                    HttpContext.Current.Session["Student_ID"] = dt2.Rows[0][0].ToString();
                    HttpContext.Current.Session["Student_ID_PER"] = dt2.Rows[0][0].ToString();
                    HttpContext.Current.Session["Student_RNO"] = userid.Trim();
                    HttpContext.Current.Session["Type"] = "Student";
                    HttpContext.Current.Session["AddType"] = "Old";
                    HttpContext.Current.Session["Tag"] = dt3.Rows[0]["Tag"].ToString() + " : " + dt3.Rows[0]["Semester"].ToString() + (dt3.Rows[0]["Semester"].ToString() != "PO" ? " Sem." : "");
                    HttpContext.Current.Session["AddSession"] = dt3.Rows[0][4].ToString();
                    HttpContext.Current.Session["Details"] = Export.ToTitle(dt3.Rows[0]["Student_FName"].ToString()) + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt3.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt3.Rows[0]["Branch"].ToString() + "#" + dt2.Rows[0][0].ToString() + "#" + dt3.Rows[0]["Gender"].ToString();
                    HttpContext.Current.Session["KeepLogin"] = "Alive";
                    HttpContext.Current.Session["Student_RegNo"] = dt3.Rows[0]["Mode_GLAU_Rgno"].ToString();


                    DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' order by Tag", "Student");
                    HttpContext.Current.Session["Base"] = dt31;
                    HttpContext.Current.Session["Student_Photo"] = "";
                    DataRow[] DRS = dt31.Select("Tag='BaseUrlExamPhotoEncrypted'");
                    if (DRS.Length > 0)
                    {
                        HttpContext.Current.Session["Student_Photo"] = DRS[0]["Site"] + "/" + dt3.Rows[0]["EStudent_ID"].ToString() + ".jpg";
                    }
                    DataTable dtPrep = ExecuteMe.Select("SELECT * FROM `prepfeedbacktypes`", "Student");

                    HttpContext.Current.Application.Lock();
                    HttpContext.Current.Application["NOF_USER"] = (int)HttpContext.Current.Application["NOF_USER"] + 1;
                    HttpContext.Current.Application.UnLock();


                    HttpContext.Current.Session["RedrectTo"] = "";
                    HttpContext.Current.Session["HideMenu"] = "No";
                    HttpContext.Current.Session["RegularDetailsUpdate"] = "No";
                    HttpContext.Current.Session["Menu"] = Export.GetMenu("Old").ToList();

                    //Restrict Multiple login
                    ExecuteMe.DeleteInsertUpdate("INSERT INTO usersessions (UserId, SessionId) VALUES ('" + HttpContext.Current.Session["Student_RNO"] + "', '" + HttpContext.Current.Session.SessionID + "') ON DUPLICATE KEY UPDATE SessionId = '" + HttpContext.Current.Session.SessionID + "'", Connection.Attendance.ToString());
                    return true;
                }


                if (mytype == "New Admission")
                {

                    DataTable dt1 = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',B.CampusName,B.CampusCode,A.AdmitSemMode  from lms.student_master_temp A,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
                    if (dt1.Rows.Count > 0)
                    {
                        HttpContext.Current.Session["Campus"] = dt1.Rows[0]["CampusName"].ToString() + "#" + dt1.Rows[0]["CampusCode"].ToString();
                        HttpContext.Current.Session["AdmissionSubSession"] = dt1.Rows[0]["AdmitSemMode"].ToString();

                        MetaDataExtensions metaDataExtensions = new MetaDataExtensions();
                        metaDataExtensions.InitStudentSessions();

                        HttpContext.Current.Session["SemType"] = dt1.Rows[0]["AdmitSemMode"].ToString();
                        HttpContext.Current.Session["AdmitMode"] = dt1.Rows[0]["Nature_Prog"].ToString();
                        HttpContext.Current.Session["Student_Name"] = Export.ToTitle(dt1.Rows[0]["MyName"].ToString());
                        HttpContext.Current.Session["Student_ID"] = dt1.Rows[0]["Student_ID"].ToString();
                        HttpContext.Current.Session["Student_ID_PER"] = dt1.Rows[0]["Student_ID"].ToString();
                        HttpContext.Current.Session["Student_RNO"] = userid.Trim().ToUpper();
                        HttpContext.Current.Session["Type"] = "Student";
                        HttpContext.Current.Session["AddType"] = "New";
                        HttpContext.Current.Session["MyType"] = "LMS";
                        HttpContext.Current.Session["LibCode"] = dt1.Rows[0]["Lib_Code"].ToString();
                        HttpContext.Current.Session["New_Student_ID"] = "";
                        HttpContext.Current.Session["Student_RegNo"] = dt1.Rows[0]["Mode_GLAU_Rgno"].ToString();
                        if (dt1.Rows[0]["LockMe"].ToString() == "Yes")
                            HttpContext.Current.Session["LockMe"] = "Yes";
                        else
                        {
                            HttpContext.Current.Session["LockMe"] = "No";
                        }
                        HttpContext.Current.Session["AddSession"] = dt1.Rows[0]["Session"].ToString();
                        HttpContext.Current.Session["AddOffice"] = dt1.Rows[0]["Admission_Office"].ToString();
                        HttpContext.Current.Session["RegularDetailsUpdate"] = "No";

                        DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' order by Tag", "Student");
                        HttpContext.Current.Session["Base"] = dt31;
                        DataRow[] DRS = dt31.Select("Tag='BaseUrlNewAdmissionPhoto'");
                        HttpContext.Current.Session["Student_Photo"] = "";
                        if (DRS.Length > 0)
                        {
                            if (dt1.Rows[0]["New_Student_ID"].ToString().Length > 0)
                            {
                                DataTable DocID = ExecuteMe.Select("SELECT EDoct_ID from gla_student_management.student_semester where Student_ID='" + dt1.Rows[0]["New_Student_ID"].ToString() + "'", "Attendance");
                                if (DocID.Rows.Count > 0 && DocID.Rows[0][0].ToString().Length > 0)
                                {
                                    HttpContext.Current.Session["Student_Photo"] = DRS[0]["Site"] + "/" + DocID.Rows[0][0].ToString() + ".jpg";
                                }
                            }
                        }

                        DataTable dt3 = ExecuteMe.Select("select Distinct Tag,Code,MinQual,MinPer,MinPCM,Relaxation,MinAge from course where Type='" + dt1.Rows[0]["Nature_Prog"].ToString() + "' And Course_Name='" + dt1.Rows[0]["Course"].ToString() + "' And Branch='" + dt1.Rows[0]["Branch"].ToString() + "'  And Semester='" + dt1.Rows[0]["Semester"].ToString() + "' And Admission_Type='" + dt1.Rows[0]["Admission_Type"].ToString() + "'", "Lms");
                        DataTable dt3_ = ExecuteMe.Select("Select  AllowRelax,ValidationPattern from lms.signup_student_eligibility where GLARegNo='" + HttpContext.Current.Session["Student_RNO"].ToString() + "'", "Lms");
                        if (dt3_.Rows.Count > 0)
                        {
                            string rlx = dt3_.Rows[0][0].ToString();
                            string[] ss1 = dt3_.Rows[0][1].ToString().Split('#');
                            string pd = "";
                            if (rlx == "0")
                            {
                                pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#0#" + ss1[5];
                            }
                            else
                            {
                                pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#" + ss1[4] + "#" + ss1[5];
                            }
                            string details = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + pd + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString() + "#" + dt1.Rows[0]["Gender"].ToString();

                            string[] d = details.Split('#');
                            HttpContext.Current.Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + pd + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString() + "#" + dt1.Rows[0]["Gender"].ToString();
                            HttpContext.Current.Session["New_Student_ID"] = dt1.Rows[0]["New_Student_ID"].ToString();
                        }
                        else
                        {
                            HttpContext.Current.Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString() + "#" + dt1.Rows[0]["Gender"].ToString();
                            HttpContext.Current.Session["New_Student_ID"] = dt1.Rows[0]["New_Student_ID"].ToString();
                        }

                        HttpContext.Current.Session["Tag"] = "Course : " + dt3.Rows[0]["Tag"].ToString() + ", [Sem: " + dt1.Rows[0]["Semester"].ToString() + "] Session : " + HttpContext.Current.Session["AddSession"].ToString() + " | " + HttpContext.Current.Session["AdmissionSubSession"].ToString();
                        ExecuteMe.Select("insert into login_logs values ('" + HttpContext.Current.Session["Student_RNO"].ToString() + "','New Student',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')", "Lms");

                        DataTable dtBlock = ExecuteMe.Select("SELECT * FROM notice_block WHERE SeenID='" + HttpContext.Current.Session["Student_RNO"] + "' AND Seen=0", "Salary");

                        HttpContext.Current.Session["RedrectTo"] = "";
                        HttpContext.Current.Session["HideMenu"] = "No";
                        HttpContext.Current.Session["Menu"] = Export.GetMenu("New").ToList();

                        //Restrict Multiple login
                        ExecuteMe.DeleteInsertUpdate("INSERT INTO usersessions (UserId, SessionId) VALUES ('" + HttpContext.Current.Session["Student_RNO"] + "', '" + HttpContext.Current.Session.SessionID + "') ON DUPLICATE KEY UPDATE SessionId = '" + HttpContext.Current.Session.SessionID + "'", Connection.Attendance.ToString());

                        return true;
                    }
                    else
                    {
                        dt1 = ExecuteMe.Select("select *,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)) 'MyName',IF(Session=(SELECT CurrentSession FROM gla_student_management.campus_session_mapping C WHERE C.CampusCode=B.CampusCode AND C.ApplicationCode=" + (int)Application.LMS + " AND IsActive=1 and AdmissionSubSession=A.AdmitSemMode),'Y','N') 'Ses',B.CampusName,B.CampusCode  from signup_student_master_temp A ,gla_student_management.campus_master B where A.CampusCode=B.CampusCode AND Mode_GLAU_Rgno = '" + userid.ToUpper() + "'", "Lms");
                        if (dt1.Rows.Count > 0)
                        {
                            HttpContext.Current.Session["Campus"] = dt1.Rows[0]["CampusName"].ToString() + "#" + dt1.Rows[0]["CampusCode"].ToString();
                            HttpContext.Current.Session["AdmissionSubSession"] = dt1.Rows[0]["AdmitSemMode"].ToString();

                            MetaDataExtensions metaDataExtensions = new MetaDataExtensions();
                            metaDataExtensions.InitStudentSessions();

                            HttpContext.Current.Session["SemType"] = dt1.Rows[0]["AdmitSemMode"].ToString();
                            HttpContext.Current.Session["AdmitMode"] = dt1.Rows[0]["Nature_Prog"].ToString();
                            HttpContext.Current.Session["Student_Name"] = Export.ToTitle(dt1.Rows[0]["MyName"].ToString());
                            HttpContext.Current.Session["Student_ID"] = dt1.Rows[0]["ReferenceNo"].ToString();
                            HttpContext.Current.Session["Student_ID_PER"] = dt1.Rows[0]["ReferenceNo"].ToString();
                            HttpContext.Current.Session["Student_RNO"] = userid.Trim().ToUpper();
                            HttpContext.Current.Session["Type"] = "Student";
                            HttpContext.Current.Session["AddType"] = "Test";
                            HttpContext.Current.Session["Tag"] = "Course : NA,[Sem: NA]";
                            HttpContext.Current.Session["MyType"] = "LMS";
                            HttpContext.Current.Session["LockMe"] = (dt1.Rows[0]["LockMe"].ToString() == "Yes" ? "Yes" : "No");
                            HttpContext.Current.Session["AddSession"] = dt1.Rows[0]["Session"].ToString();
                            HttpContext.Current.Session["AddOffice"] = "";
                            HttpContext.Current.Session["RegularDetailsUpdate"] = "No";
                            HttpContext.Current.Session["Student_RegNo"] = dt1.Rows[0]["Mode_GLAU_Rgno"].ToString();

                            DataTable dt31 = ExecuteMe.Select("SELECT Tag,Site from siteurls where Type='Tags' order by Tag", "Student");
                            HttpContext.Current.Session["Base"] = dt31;
                            DataRow[] DRS = dt31.Select("Tag='BaseUrlSignUpPhoto'");
                            HttpContext.Current.Session["Student_Photo"] = "";
                            if (DRS.Length > 0)
                            {
                                HttpContext.Current.Session["Student_Photo"] = DRS[0]["Site"] + "/" + userid.Trim().Replace("-", "_") + ".jpg";
                            }

                            if (dt1.Rows[0]["Course"].ToString() == "") HttpContext.Current.Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#Course N/A#NA#NOT YET DECIDED#0#0#0#0#15#NOT YET DECIDED#" + dt1.Rows[0]["New_Student_ID"].ToString();
                            else
                            {

                                DataTable dt3 = ExecuteMe.Select("select Distinct Tag,Code,MinQual,MinPer,MinPCM,Relaxation,MinAge from course where Type='" + dt1.Rows[0]["Nature_Prog"].ToString() + "' And Course_Name='" + dt1.Rows[0]["Course"].ToString() + "' And Branch='" + dt1.Rows[0]["Branch"].ToString() + "'  And Semester='" + dt1.Rows[0]["Semester"].ToString() + "' And Admission_Type='" + dt1.Rows[0]["Admission_Type"].ToString() + "'", "Lms");
                                DataTable dt3_ = ExecuteMe.Select("Select  AllowRelax,ValidationPattern from lms.signup_student_eligibility where GLARegNo='" + HttpContext.Current.Session["Student_RNO"].ToString() + "'", "Lms");
                                if (dt3_.Rows.Count > 0)
                                {
                                    string rlx = dt3_.Rows[0][0].ToString();
                                    string[] ss1 = dt3_.Rows[0][1].ToString().Split('#');
                                    string pd = "";
                                    if (rlx == "0")
                                    {
                                        pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#0#" + ss1[5];
                                    }
                                    else
                                    {
                                        pd = ss1[1] + "#" + ss1[2] + "#" + ss1[3] + "#" + ss1[4] + "#" + ss1[5];
                                    }
                                    HttpContext.Current.Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + pd + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                }
                                else
                                {
                                    HttpContext.Current.Session["Details"] = dt1.Rows[0]["MyName"].ToString() + "#" + dt3.Rows[0]["Tag"].ToString() + "#" + dt1.Rows[0]["Semester"].ToString() + "#" + dt3.Rows[0]["Code"].ToString() + "#" + dt3.Rows[0]["MinQual"].ToString() + "#" + dt3.Rows[0]["MinPer"].ToString() + "#" + dt3.Rows[0]["MinPCM"].ToString() + "#" + dt3.Rows[0]["Relaxation"].ToString() + "#" + dt3.Rows[0]["MinAge"].ToString() + "#" + dt1.Rows[0]["Branch"].ToString() + "#" + dt1.Rows[0]["New_Student_ID"].ToString();
                                }

                                HttpContext.Current.Session["Tag"] = "Course : " + dt3.Rows[0]["Tag"].ToString() + ", [Sem: " + dt1.Rows[0]["Semester"].ToString() + "] Session : " + HttpContext.Current.Session["AddSession"].ToString() + " | " + HttpContext.Current.Session["AdmissionSubSession"].ToString();
                            }

                            int step = 1;
                            if (dt1.Rows[0]["Resident_Last"].ToString() != "") step = 3;
                            else
                            {
                                if (dt1.Rows[0]["CourseRegistrationDoneOn"].ToString() != "") step = 2;
                            }

                            DataTable dt12 = ExecuteMe.Select("SELECT `Status`,ExamStatus FROM signup_payment_transactions WHERE Student_ID='" + HttpContext.Current.Session["Student_RNO"] + "' and `Status`='Success' order by  BookedOn DESC,Col3 Desc", "Lms");
                            if (dt12.Rows.Count > 0 && dt1.Rows[0]["Resident_Last"].ToString() != "") step = 4;


                            ExecuteMe.Select("insert into login_logs values ('" + HttpContext.Current.Session["Student_RNO"].ToString() + "','New Student - Test',now(),'" + System.Web.HttpContext.Current.Request.UserHostAddress + "')", "Lms");

                            DataTable dtBlock = ExecuteMe.Select("SELECT * FROM notice_block WHERE SeenID='" + HttpContext.Current.Session["Student_RNO"] + "' AND Seen=0", "Salary");

                            HttpContext.Current.Session["HideMenu"] = "No";
                            HttpContext.Current.Session["RedrectTo"] = "";
                            HttpContext.Current.Session["Menu"] = Export.GetMenu("New").ToList();
                            //Restrict Multiple login
                            ExecuteMe.DeleteInsertUpdate("INSERT INTO usersessions (UserId, SessionId) VALUES ('" + HttpContext.Current.Session["Student_RNO"] + "', '" + HttpContext.Current.Session.SessionID + "') ON DUPLICATE KEY UPDATE SessionId = '" + HttpContext.Current.Session.SessionID + "'", Connection.Attendance.ToString());
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static string GetHostelSession(HostelSessionType hostelSessionType)
        {

            if (string.IsNullOrWhiteSpace(hostelSessionType.ToString()))
            {
                return "";
            }

            string q = $"SELECT {hostelSessionType.ToString()} FROM hostel.current_session";
            DataTable dt = ExecuteMe.Select(q, connectionName: Connection.Hostel);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0]?.ToString() ?? "";
            }
            return "";
        }

        public static string nextsemBus(string CourseCode, string mySem, string Id)
        {
            string q = "select * from fee_management.current_fee_session where Extra!=Hostel and AdmissionSubSession='" + HttpContext.Current.Session["AdmissionSubSession"].ToString() + "' and CampusCode='" + HttpContext.Current.Session["Campus"].ToString().Split('#')[1] + "'";
            DataTable dt211 = ExecuteMe.Select(q, "Student");
            if (dt211.Rows.Count > 0)
            {
                string ForSem = "", CCourseCode = "", Gender = "", MyAdmitMode = "";
                int CampusCode = 0;
                GetHostelBasicInfo(Id, dt211.Rows[0]["Bus"].ToString(), out ForSem, out MyAdmitMode, out CCourseCode, out Gender, out CampusCode);
                return ForSem;
            }
            return "";
        }

        public static List<Courses> GetAllCourses()
        {
            List<Courses> courses = new List<Courses>();
            DataTable dataTable = ExecuteMe.Select("SELECT DISTINCT `Code`,Tag FROM gla_student_management.course ORDER BY CampusCodes,`Code`", "Student");
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    Courses course = new Courses
                    {
                        CourseCode = row["Code"].ToString(),
                        Tag = row["Tag"].ToString()
                    };
                    courses.Add(course);
                }
            }
            return courses;
        }

        public static List<RelativeStudyDetails> GetRelativeStudentsDetails()
        {
            List<RelativeStudyDetails> relativeDetails = new List<RelativeStudyDetails>();
            DataTable dataTable = ExecuteMe.Select("select Id,Category,RelativeName,RelativeFatherName,RelativeContactNo,RelativeCourseCode,RelativeCourseName,DisabilityType,DisabilityPercentage,AlumniName,AlumniUniversityRollNo,AlumniCourse from student_other_details_categorywise where Student_ID='" + HttpContext.Current.Session["Student_ID"] + "'", "Attendance");
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    RelativeStudyDetails details = new RelativeStudyDetails
                    {
                        Id = row["Id"].ToString(),
                        Category = row["Category"].ToString(),
                        Name = row["RelativeName"].ToString(),
                        FatherName = row["RelativeFatherName"].ToString(),
                        ContactNo = row["RelativeContactNo"].ToString(),
                        CourseCode = row["RelativeCourseCode"].ToString(),
                        Tag = row["RelativeCourseName"].ToString(),
                        DisabilityType = row["DisabilityType"].ToString(),
                        DisabilityPercentage = row["DisabilityPercentage"].ToString(),
                        AlumniName = row["AlumniName"].ToString(),
                        AlumniUniversityRollNo = row["AlumniUniversityRollNo"].ToString(),
                        AlumniCourse = row["AlumniCourse"].ToString()
                    };
                    relativeDetails.Add(details);
                }
            }
            return relativeDetails;
        }

        public static DataTable GetSelectedCompany()
        {
            DataTable dt = ExecuteMe.Select("SELECT  A.RefNo,B.`Session`,B.CompanyId,B.CompanyName,IF(VisitFrom=VisitTo,DATE_FORMAT(VisitFrom,'%d %b, %Y'),CONCAT(DATE_FORMAT(VisitFrom,'%d %b, %Y'),' - ',DATE_FORMAT(VisitTo,'%d %b, %Y')))  'Date',A.TakeHome,MyType,RelativePersonID,RelativePersonName FROM gla_student_management.student_placed A,placement_management.recruitment_approval_summary B WHERE A.RefNo=B.ReferenceNo  and A.Student_ID=" + HttpContext.Current.Session["Student_ID"] + " ", "Student");
            return dt;
        }

        public static bool IsByPass(string studentId,string byPassType)
        {
            if(byPassType== "Academic Registration Parent OTP")
            {
                DataTable dtPhd= ExecuteMe.Select($"SELECT Course FROM gla_student_management.student_master WHERE Student_ID='{studentId}'","Attendance");
                if( dtPhd.Rows.Count > 0 && dtPhd.Rows[0]["Course"].ToString() == "Ph.D.")
                {
                    return false;
                }
            }
            DataTable dt = ExecuteMe.Select($"SELECT * FROM `bypass_master` WHERE StudentId='{studentId}' AND ByPassType='{byPassType}'","Attendance");
            if (dt.Rows.Count > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }

}