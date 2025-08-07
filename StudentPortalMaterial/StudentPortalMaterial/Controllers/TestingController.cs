using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Configuration;
using MySql.Data.MySqlClient;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System.Text;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using iTextSharp.text;

namespace StudentPortalMaterial.Controllers
{
    public class TestingController : Controller
    {
        // GET: Testing
        public ActionResult Index()
        {
            //CallWebAPIAsync();
            ViewBag.Token= getToken("http://172.16.13.25:85/","GLA316110","1");
            return View();
        }
      
        public string PushLead()
        {
            string baseUrl = "http://172.16.13.25:85/";
            string token= getToken(baseUrl, "GLA316110", "1");

            string url = baseUrl + "/api/WebApi/GetProfile"; /*after generating the token the route is called which will perform the function.*/

            string urlParameters = "";  /*empty since nothing is passed to the route["/api/WebApi/GetProfile"] as query string.*/


            HttpClient client = new HttpClient(); /*creating the object of HttpClient so that the request can be sent through the client.*/
                                                  /*HttpClient is intended to be instantiated once and re-used throughout the life of an application.*/

            client.BaseAddress = new Uri(url);  /* string format URL is Converted to URL format. */
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json")); /*headers can be get/set by the developer and accepts only whatever
                                                                                                                       the parameter is passed like ("application/json")*/

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);  /*specific token is passed since the authentication is Bearer than
                                                                                                                   Bearer is passed.
                                                                                                                   */

            /*client hit to server to get response (Particular Route) means particular function. If Method Is [Get] then GetAsync If The Method Is [Post] Then PostAsync */
            HttpResponseMessage response = client.GetAsync(urlParameters).Result;  // Blocking call! Program will wait here until a response is received or a timeout occurs.
            if (response.IsSuccessStatusCode) /*If The Status Is 200(OK) */
            {
                var data = response.Content.ReadAsStringAsync().Result; /*ReadAsStringAsync() Serialize the HTTP content to a string as an asynchronous operation.*/
                List<NewSignUpForm> apiList = new List<NewSignUpForm>();  /*List of Excel Upload*/
                JArray jsonResponse = JArray.Parse(data);
                apiList = jsonResponse.ToObject<List<NewSignUpForm>>();

            }
            else   /*If The Status Is Not 200(OK)*/
            {
                //  Console.WriteLine("{0} ({1})", (int)response.StatusCode, response.ReasonPhrase);
            }
            return "";
        }
        public static string getToken(string baseUrl,string username, string password) /*Called To get the authorized token with two parameters username and password*/
        {
            using (var clienttoken = new HttpClient())
            {
                string tokenLink = baseUrl + "/token";  /*tokenLink is the link where we get the link to get the token*/
                string urlParametersToken = "";         /*no query string is passed in the link that is why here the (urlParametersToken Is = "") */
                clienttoken.BaseAddress = new Uri(tokenLink);  /* It changes the string format of tokenlink to the format of url */
                clienttoken.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json")); /*Accepts only application/json*/

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, clienttoken.BaseAddress);
                request.Content = new StringContent("", Encoding.UTF8, "application/x-www-form-urlencoded");
                List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>>(); /* Dictionary Is created  */

                postData.Add(new KeyValuePair<string, string>("username", username));
                postData.Add(new KeyValuePair<string, string>("password", password));
                postData.Add(new KeyValuePair<string, string>("grant_type", "password"));

                request.Content = new FormUrlEncodedContent(postData);

                /*Main request To genererate token...*/
                HttpResponseMessage responseToken = clienttoken.PostAsync(urlParametersToken, new FormUrlEncodedContent(postData)).Result;  // Blocking call! Program will wait here until a response is received or a timeout occurs.

                if (responseToken.IsSuccessStatusCode)
                {
                    var data = responseToken.Content.ReadAsStringAsync().Result; /*Serialize the HTTP content to a string as an asynchronous operation.*/
                    var s = (JObject)JsonConvert.DeserializeObject(data); /*used when you DO know the structure of the JSON ahead of time and you want to deserialize into strongly typed classes.*/
                    return s["access_token"].ToString(); /*return the access Token*/

                }
                else /*if the token is not generated then the part will execute*/
                {
                    return "Error";
                }
            }
        }
        public void GetTokenAsync()
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://172.16.13.25:85");
            var request = new HttpRequestMessage(HttpMethod.Post, "/token");

            var byteArray = new UTF8Encoding().GetBytes("<clientid>:<clientsecret>");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            var formData = new List<KeyValuePair<string, string>>();
            formData.Add(new KeyValuePair<string, string>("grant_type", "password"));
            formData.Add(new KeyValuePair<string, string>("username", "GLA316110"));
            formData.Add(new KeyValuePair<string, string>("password", "1"));
            formData.Add(new KeyValuePair<string, string>("scope", "all"));

            request.Content = new FormUrlEncodedContent(formData);
            var response = client.SendAsync(request);

            //using (var client = new HttpClient())
            //{
            //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            //    var path = "/api/forms/ExpireSurvey";
            //    var url = Domain + path;
            //    var data = JsonConvert.SerializeObject(id);
            //    HttpContent httpContent = new StringContent(data, Encoding.UTF8, "application/json");
            //    var response = await client.PutAsync(url, httpContent);
            //    return Json(response);
            //}
        }
        public void CallWebAPIAsync()
        {
            IEnumerable<NewSignUpForm> customer = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://172.16.13.25:85/");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //GET Method
                var response = client.GetAsync("api/WebApi/GetProfile");
                response.Wait();
                var result = response.Result;
                if (result.IsSuccessStatusCode)
                {
                    var responseObj = result.Content.ReadAsAsync<IList<NewSignUpForm>>();
                    responseObj.Wait();
                    customer = responseObj.Result;
                    ViewBag.Jdata=responseObj.Result;
                }
                else
                {
                    ViewBag.Jdata ="Internal server Error";
                }
            }

        }
        public ActionResult UserCount()
        {
            return View();
        }

        
        [HttpPost]
        public ActionResult GetCount()
        {
            return Content(HttpContext.Application["NOF_USER"].ToString());
        }
        public ActionResult OnScollDataLoad()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SearchDetails(DropdownTextValue D)
        {
            if (Session["Student_ID"]==null)
            {
                return null;
            }
            int PN = Convert.ToInt32(D.Text)-1; 
            int PS = Convert.ToInt32(D.Value);
            List<Student> alumni = new List<Student>();
            MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            MySqlCommand cmd = new MySqlCommand("OnScrollDataLoad", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PageNumber", PN);
            cmd.Parameters.AddWithValue("@PageSize", PS);

            MySqlDataAdapter adp2 = new MySqlDataAdapter(cmd);
            DataSet dt2 = new DataSet();
            adp2.Fill(dt2);

            int totalRows = 200;
            int startRow = (PN - 1) * PS;
            if (startRow > totalRows)
            {
                startRow = 0;
            }

            for (int i = 0; i < dt2.Tables[0].Rows.Count; i++)
            {
                alumni.Add(new Student
                {
                    Sno = dt2.Tables[0].Rows[i]["Sno"].ToString(),
                    Name = dt2.Tables[0].Rows[i]["Name"].ToString(),
                    Course = dt2.Tables[0].Rows[i]["Course"].ToString(),
                    FName = dt2.Tables[0].Rows[i]["FatherName"].ToString(),
                    RollNo = dt2.Tables[0].Rows[i]["RNo"].ToString(),
                });
            }
            return Json(alumni,JsonRequestBehavior.DenyGet);
        }
        public ActionResult Feedback()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT A.Rating,A.Remark,DATE_FORMAT(A.SubmittedOn,'%d,%b %y %h:%i %p') 'On',B.University_Roll_No,B.Student_Name FROM `new_website_feedback` A,glauexam.student_master_exam B WHERE A.Student_ID=B.Student_ID ORDER BY SubmittedOn DESC", "Student");
                List<StudentBasicDetails> list = new List<StudentBasicDetails>();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new StudentBasicDetails {
                        Name=dt.Rows[i]["Student_Name"].ToString(),
                        RollNo = dt.Rows[i]["University_Roll_No"].ToString(),
                        Adhar = dt.Rows[i]["Rating"].ToString(),
                        Category = dt.Rows[i]["Remark"].ToString(),
                        Other = dt.Rows[i]["On"].ToString(),
                        CPin=(i+1).ToString(),
                    });
                }
                ViewBag.myData = list;
                return View();
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public FileResult Export(string GridHtml)
        {
            //StringReader sr = new StringReader(GridHtml);
            //Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
            //PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
            //pdfDoc.Open();
            //XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
            //pdfDoc.Close();
            //return File(stream.ToArray(), "application/pdf", "Grid.pdf");

            return File(Encoding.ASCII.GetBytes(GridHtml), "application/vnd.ms-excel", "Grid.xls");
        }

        public ActionResult QuestionAnswer()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetQuestion(string name)
        {
            if(Session["Student_ID"]==null)
            {
                return null;
            }
            List<object> list = new List<object>();
            list.Add(new
            {
                name = name,
                title = "Kuiry"
            });

            return Json(list,JsonRequestBehavior.DenyGet);
        }

    }
    public class Student
    {
        public string Sno { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public string RollNo { get; set; }
        public string FName { get; set; }
    }
}