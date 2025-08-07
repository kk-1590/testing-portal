using DocumentFormat.OpenXml.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto.Macs;
using Rotativa.Options;
using StudentPortal.Models;
using StudentPortalMaterial.ModelParam;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using StudentPortalMaterial.WebApi;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using static StudentPortalMaterial.ImageUpload;



namespace StudentPortalMaterial.Controllers
{
    public class MyAccountController : Controller
    {
        // GET: MyAccount

        public ActionResult FormRequest(string Roll = "")
        {
            if (!string.IsNullOrEmpty(Roll))
            {
                Export.SessionReAssign(Export.Decrypt(Roll));
            }
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }

        public ActionResult ComingSoon()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        public ActionResult Lock()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        public ActionResult StudentCertificateRequest()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string contactNo = "000";
            DataTable dtContact = ExecuteMe.Select("SELECT Corr_Mob_Student FROM student_master WHERE Student_ID='" + Session["Student_ID"] + "'", "Student");
            if (dtContact.Rows.Count > 0)
            {
                contactNo = dtContact.Rows[0][0].ToString();
            }
            string[] str = Session["Details"].ToString().Split('#');
            string cond = "";
            if (str[2] != "PO")
            {
                cond = " And (ExtraColumn3='Not PO' OR ExtraColumn3='All')";
            }
            else
            {
                cond = " And (ExtraColumn3='PO' OR ExtraColumn3='All')";
            }
            DataTable dt = ExecuteMe.Select("select ExtraColumn2,ExtraColumn4,OTPRequired,DocumentRequired,Id,Type,SubType,DATE_FORMAT(DateOfOpening,'%d-%m-%Y')'DateOfOpening',DATE_FORMAT(DateOfclosing, '%d-%m-%Y') 'DateOfclosing',PreparedBy,PaymentRequired,FeeAmount from tbl_studentcertificaterequest WHERE DATE(DateOfOpening)<=DATE(NOW()) AND DATE(DateOfclosing)>=DATE(NOW()) AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCodes) and true " + cond + "", "Student");
            List<FormRequestM> list = new List<FormRequestM>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["Subtype"].ToString() == "PDC(Provisional Degree Certificate)")
                {
                    DataTable dtPdc = ExecuteMe.Select($"SELECT MRollNo FROM gla_student_management.student_semester A, gla_student_management.othervalues B WHERE A.Student_ID='{Session["Student_ID"]}' AND B.Type='PDC(Provisional Degree Certificate) Apply Sessions' AND (B.SubText='All' OR FIND_IN_SET(A.MySes,B.SubText));", "Student");
                    if (dtPdc.Rows.Count == 0)
                    {
                        continue;
                    }

                    DataTable dtPdcAlreadyApplied = ExecuteMe.Select($"SELECT * FROM `tbl_studentrequestemployee` where StudentId='" + Session["Student_ID"] + "' AND Type='Document' AND SubType='PDC(Provisional Degree Certificate)' AND RequestStatus IN ('Pending','Approved') and RecordStatus='Entry' ;", "Student");
                    if (dtPdcAlreadyApplied.Rows.Count > 0)
                    {
                        continue;
                    }
                }

                list.Add(new FormRequestM
                {
                    ID = Convert.ToInt32(dt.Rows[i]["Id"].ToString()),
                    RequestType = dt.Rows[i]["Type"].ToString(),
                    Ins = dt.Rows[i]["ExtraColumn2"].ToString(),
                    SubType = dt.Rows[i]["Subtype"].ToString(),
                    openingdate = dt.Rows[i]["DateOfOpening"].ToString(),
                    Closingdate = dt.Rows[i]["DateOfclosing"].ToString(),
                    PreparedBy = dt.Rows[i]["PreparedBy"].ToString(),
                    Reason = dt.Rows[i]["ExtraColumn4"].ToString(),
                    OTPRequired = dt.Rows[i]["OTPRequired"].ToString(),
                    DocumentRequired = dt.Rows[i]["DocumentRequired"].ToString(),
                    PaymentRequired = dt.Rows[i]["PaymentRequired"].ToString(),
                    PayAmount = dt.Rows[i]["FeeAmount"].ToString()
                });
            }
            return Json(new { list = list, contact = contactNo }, JsonRequestBehavior.AllowGet);
        }
        //changes by Jay
        public ActionResult InsertStudentRequest(string requestype, string subtype, string purpose, string type, string reqId, string doctype, string reason, string updatepersonalnumber, string updatefathernumber, string updatepersonalemail, string updateCAddressL1, string updateCTehsil, string updatecorCountry, string updatecorDistrict, string updateCPin, string updatecorState, string updatePAddressL1, string updatePTehsil, string updateperCountry, string updateperDistrict, string updatePPin, string updateperState, string updateECity, string updateEContact, string updateEName, string updateERelation, string updateFName, string updateofficialemail)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            try
            {
                //DataTable dtCheckPdc = ExecuteMe.Select("SELECT * FROM tbl_studentrequestemployee WHERE SubType='PDC(Provisional Degree Certificate)' AND RequestStatus='Approved' AND RollNo='" + Session["Student_RNO"].ToString() + "'", "Student");
                //if (dtCheckPdc.Rows.Count > 0) // Check PDC Certificate Request Already Applied or Not
                //{
                //    return Content("Sorry!! You Have Already Applied For PDC Certificate");
                //}

                bool docRequired = true;
                DataTable dtCheck = ExecuteMe.Select("SELECT DocumentRequired,PreparedBy,AppBy FROM `tbl_studentcertificaterequest` WHERE Id='" + reqId + "'", "Student");
                if (dtCheck.Rows[0][0].ToString() == "Yes")
                {
                    if (doctype.ToLower() != "pdf")
                    {
                        docRequired = false;
                    }
                }

                string details = Session["Details"].ToString();
                string[] splittedDetails = details.Split('#');
                string semester = splittedDetails[2];
                string courseCode = splittedDetails[3];

                if (dtCheck.Rows[0]["AppBy"].ToString() == "HOD" && Session["Campus"].ToString().Split('#')[1] != "103")
                {
                    DataTable hodExist = ExecuteMe.Select("SELECT * from myhierarchy WHERE Course_Code=" + courseCode + " and Semester ='" + semester + "' and ForPost='HOD' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode)", "Student");
                    if (hodExist.Rows.Count <= 0)
                    {
                        return Content("Sorry!! Authority Not Found! Please Contact to Administratior.");
                    }
                }

                if (dtCheck.Rows[0]["AppBy"].ToString() == "HODPA" && Session["Campus"].ToString().Split('#')[1] != "103")
                {

                    DataTable hodpaExist = ExecuteMe.Select("SELECT * FROM myhierarchy A,salary_management.hod_to_pa B WHERE A.Employee_Code=B.HodCode and A.Course_Code=" + courseCode + " and A.Semester ='" + semester + "' and A.ForPost='HOD' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode)", "Student");
                    if (hodpaExist.Rows.Count <= 0)
                    {
                        return Content("Sorry!! Authority Not Found! Please Contact to Administratior.");
                    }
                }
                //if (dtCheck.Rows[0]["AppBy"].ToString() == "CA" && Session["Campus"].ToString().Split('#')[1] != "103")
                //{
                //    DataTable advisorExist = ExecuteMe.Select("SELECT DISTINCT B.Employee_ID from student_batch A, classadvisor_section B WHERE SUBSTRING_INDEX(A.Batch_ID,'#',3)=B.Section_ID and A.Student_ID=" + Session["Student_ID"].ToString() + "", "Student");
                //    if (advisorExist.Rows.Count <= 0)
                //    {
                //        return Content("Sorry!! Authority Not Found! Please Contact to Administratior.");
                //    }
                //}

                if (docRequired)
                {
                    //Changes by Jay
                    DataTable dt;
                    if (requestype == "Personal Details Update")
                    {
                        dt = ExecuteMe.Select("SELECT * FROM tbl_studentrequestemployee WHERE RollNo='" + Session["Student_RNO"].ToString() + "' and Type='" + requestype + "' and SubType='" + subtype + "' and ExtraColumn2='" + reason.Replace("'", "''") + "'  and RecordStatus='Entry' and RequestStatus='Pending'", "Student");
                    }
                    else
                    {
                        dt = ExecuteMe.Select("SELECT * FROM tbl_studentrequestemployee WHERE RollNo='" + Session["Student_RNO"].ToString() + "' and Type='" + requestype + "' and SubType='" + subtype + "'  and RecordStatus='Entry' and RequestStatus='Pending'", "Student");
                    }
                    if (dt.Rows.Count > 0)
                    {
                        return Content("Sorry!! Your Request Is Already In-Proccess");
                    }
                    else
                    {
                        DataTable dtAmt = ExecuteMe.Select("SELECT FeeAmount,PreparedBy FROM tbl_studentcertificaterequest WHERE SubType='" + subtype + "'", "Student");
                        string[] str = Session["Details"].ToString().Split('#');
                        //Changes by Jay
                        string previewSrcName = "";
                        string receivedAuth = dtAmt.Rows[0]["PreparedBy"].ToString();
                        if (requestype == "Personal Details Update" && Session["Campus"].ToString().Split('#')[1] != "103")
                        {
                            DataTable getClassAdvisor = ExecuteMe.Select("SELECT DISTINCT B.Employee_ID from student_batch A, classadvisor_section B WHERE SUBSTRING_INDEX(A.Batch_ID,'#',3)=B.Section_ID and A.Student_ID='" + Session["Student_ID"].ToString() + "'", "Student");
                            if (getClassAdvisor.Rows.Count > 0)
                            {
                                type = getClassAdvisor.Rows[0][0].ToString();
                                receivedAuth = getClassAdvisor.Rows[0][0].ToString();
                            }
                            else
                            {
                                DataTable hodExist = ExecuteMe.Select("SELECT * from myhierarchy WHERE Course_Code=" + courseCode + " and Semester ='" + semester + "' and ForPost='HOD' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode)", "Student");
                                if (hodExist.Rows.Count > 0)
                                {
                                    type = hodExist.Rows[0][0].ToString();
                                    receivedAuth = hodExist.Rows[0][0].ToString();
                                }
                            }
                        }
                        if (reason == "Change Photograph")
                        {
                            previewSrcName = Session["Student_RNO"].ToString() + ".jpg";
                        }
                        //If Student on Online campus then get the approval authority from othervalues table
                        string[] notCount = { "Provisional Promotion Certificate", "PDC(Provisional Degree Certificate)", "Duplicate Marksheet", "Migration", "Duplicate Migration", "Duplicate Degree", "Transcript" };
                        if (Session["Campus"].ToString().Split('#')[1] == "103" && !Array.Exists(notCount, element => element == subtype))
                        {
                            DataTable dtOnline = ExecuteMe.Select("SELECT Text 'EmpCode',SubText 'EmpName' FROM `othervalues` WHERE Type='Student Personal Details Approval Authority';", "Student");
                            if (dtOnline.Rows.Count > 0)
                            {
                                receivedAuth = dtOnline.Rows[0]["EmpCode"].ToString();
                                type = dtOnline.Rows[0]["EmpCode"].ToString();
                            }
                            else
                            {
                                return Content("Sorry!! Authority Not Found! Please Contact to Administratior.");
                            }
                        }

                        if (subtype == "PDC(Provisional Degree Certificate)")
                        {
                            string qpdcAlreadyApplied = $"SELECT * FROM `tbl_studentrequestemployee` where StudentId='" + Session["Student_ID"] + "' AND Type='Document' AND SubType='PDC(Provisional Degree Certificate)' AND RequestStatus IN ('Pending','Approved') and RecordStatus='Entry' ;";

                            DataTable dtPdcAlreadyApplied = ExecuteMe.Select(qpdcAlreadyApplied, "Student");

                            if (dtPdcAlreadyApplied.Rows.Count > 0)
                            {
                                return Content("Sorry!! You Have Already Applied For PDC(Provisional Degree Certificate) Certificate...");
                            }
                        }

                        ExecuteMe.DeleteInsertUpdate("insert into tbl_studentrequestemployee(ReceivedAuth,AppliedBy,AppliedByName,DoneFrom,AppliedFrom,RequestId,DocType,RollNo,StudentId,Type,SubType,AppliedOn,Purpose,PreparedBy,PreparedByName,ExtraColumn2,ExtraColumn3,ExtraColumn4, Corr_Mob_Student, Corr_Mob_Father, Email, Corr_HNO, Corr_Area, Corr_Country, Corr_District, Corr_Pin, Corr_State, Per_HNO, Per_Area, Per_Country, Per_District, Per_Pin, Per_State, Emergency_Person_City, Emergency_Person_Mbno, Emergency_Person_Name, Emergency_Person_Relationship, Father_Name, Photo, Sub_Category) select '" + receivedAuth + "','" + Session["Student_ID"] + "','" + Session["Student_Name"] + "','" + Request.UserHostAddress + "','" + Request.UserHostAddress + "','" + reqId + "','" + "." + doctype + "','" + Session["Student_RNO"].ToString() + "','" + Session["Student_ID"].ToString() + "','" + requestype + "','" + subtype + "',NOW(),'" + Export.ToTitle(purpose.Replace("'", "")) + "',employee_code,first_name,'" + reason.Replace("'", "''") + "','Pending','" + dtAmt.Rows[0][0] + "','" + updatepersonalnumber + "','" + updatefathernumber + "','" + updatepersonalemail + "','" + updateCAddressL1 + "','" + updateCTehsil + "','" + updatecorCountry + "','" + updatecorDistrict + "','" + updateCPin + "','" + updatecorState + "','" + updatePAddressL1 + "','" + updatePTehsil + "','" + updateperCountry + "','" + updateperDistrict + "','" + updatePPin + "','" + updateperState + "','" + updateECity + "','" + updateEContact + "','" + updateEName + "','" + updateERelation + "','" + updateFName + "','" + previewSrcName + "','" + updateofficialemail + "' FROM salary_management.emp_master where employee_code='" + type + "'", "Student");

                        DataTable dtA = ExecuteMe.Select("SELECT MAX(Id),COUNT(*) 'Apply' FROM tbl_studentrequestemployee WHERE RollNo='" + Session["Student_RNO"].ToString() + "' AND RecordStatus='Entry'", "Student");

                        string encryptFileName = Export.GenerateEncrypterFileName(dtA.Rows[0][0].ToString() + "_" + Session["Student_ID"].ToString());
                        ExecuteMe.DeleteInsertUpdate("update tbl_studentrequestemployee set EID='" + encryptFileName + "' where Id='" + dtA.Rows[0][0].ToString() + "'", "Student");
                        string msg = "Your Request Successfully Submited..Please Wait For Approval ";

                        if (dtCheck.Rows[0]["AppBy"].ToString() == "HOD" && Session["Campus"].ToString().Split('#')[1] != "103")
                        {
                            DataTable dtHOD = ExecuteMe.Select("SELECT DISTINCT Employee_Code,Employee_Name FROM myhierarchy WHERE Course_Code=" + str[3] + " and Semester ='" + semester + "' AND ForPost='HOD' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode)", "Student");
                            ExecuteMe.DeleteInsertUpdate("update tbl_studentrequestemployee set ReceivedAuth='" + dtHOD.Rows[0][0] + "', PreparedBy='" + dtHOD.Rows[0][0] + "',PreparedByName='" + dtHOD.Rows[0][1] + "' where Id='" + dtA.Rows[0][0].ToString() + "'", "Student");
                        }
                        if (dtCheck.Rows[0]["AppBy"].ToString() == "HODPA" && Session["Campus"].ToString().Split('#')[1] != "103")
                        {
                            DataTable dtHOD = ExecuteMe.Select("SELECT DISTINCT Employee_Code,Employee_Name FROM myhierarchy WHERE Course_Code=" + str[3] + " and Semester ='" + semester + "' AND ForPost='HOD' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode)", "Student");
                            DataTable dtHodPa = ExecuteMe.Select("SELECT DISTINCT PaCode,PaName FROM hod_to_pa WHERE HodCode='" + dtHOD.Rows[0][0] + "'", "Salary");
                            ExecuteMe.DeleteInsertUpdate("update tbl_studentrequestemployee set ReceivedAuth='" + dtHodPa.Rows[0][0] + "', PreparedBy='" + dtHodPa.Rows[0][0] + "',PreparedByName='" + dtHodPa.Rows[0][1] + "' where Id='" + dtA.Rows[0][0].ToString() + "'", "Student");
                        }

                        if (subtype == "ID Card" || subtype == "Lanyard")
                        {
                            string idcardCond = string.Empty;

                            DataTable dtApp = ExecuteMe.Select("SELECT MAX(Id),COUNT(*) 'Apply' FROM tbl_studentrequestemployee WHERE RollNo='" + Session["Student_RNO"].ToString() + "' AND RecordStatus='Entry' and SubType='" + subtype + "'", "Student");

                            if (dtApp.Rows.Count > 0 && Convert.ToInt16(dtApp.Rows[0]["Apply"].ToString()) > 1) // If ID Card Request more than One Time then fee 500
                            {
                                idcardCond = " ,ExtraColumn4=" + (subtype == "ID Card" ? "500" : "250") + "";
                            }
                            ExecuteMe.DeleteInsertUpdate("update tbl_studentrequestemployee set ReceivedAuth='GLA116304', PreparedBy='GLA116304',PreparedByName='AJITESH KUMAR' " + idcardCond + " where Id='" + dtA.Rows[0][0].ToString() + "'", "Student");// Default ID Card and Lanyard Approval Authority , Remove this line to get approval from Concerned Authority

                            if (subtype == "ID Card")
                            {
                                var stuID = (Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString());
                                ExecuteMe.DeleteInsertUpdate("INSERT INTO idcard_request(RollNo,Apply,FinalStatus,Type,AddSession,RegNo,`Code`,`Name`,Course,Validity,`DO`,FatherName,DOB,BG,StuContact,FatherContact,Add1,LibraryCode,QR,Add2,Add3,PreparedBy,SubmittedOn,SubmittedBy,SubmittedFrom,RequestId) SELECT '" + Session["Student_RNO"] + "','" + dtApp.Rows[0]["Apply"] + "','Under Approval','Student',sm.`Session`,sm.Mode_GLAU_Rgno,sm.Student_ID,ProperCase(sm.Student_FName),c.Tag,CAST(CONCAT(SUBSTRING_INDEX(sm.`Session`,'-',1),'-',SUBSTRING_INDEX(sm.`Session`,'-',1)+c.Course_Duration) As CHAR) 'Validity',IF(sm.Gender='MALE','S/O ','D/O ') 'DO',ProperCase(Father_Name) 'Father',DATE_FORMAT(sm.DOB,'%d %b,%Y') 'DOB',sm.Blood_Group,CONCAT('+91 ',sm.Corr_Mob_Student) 'SMob',CONCAT('+91 ',Corr_Mob_Father) 'FMob',ProperCase(CAST(CONCAT(sm.Corr_HNO,',') AS CHAR)) 'Address',sm.Lib_Code,CAST(CONCAT('  GLA University, Mathura','     Session : ',sm.`Session`,'     Registration No : ',sm.Mode_GLAU_Rgno,'     Name : ',ProperCase(sm.Student_FName),'     DOB : ',DATE_FORMAT(sm.DOB,'%d %b,%Y')) AS CHAR) 'QR',ProperCase(CONCAT('Dist-',sm.Corr_District,', ',sm.Corr_State)) 'Add2',ProperCase(CONCAT('Pin-',sm.Corr_Pin,', (',sm.Corr_Country,')')) 'Add3','" + dtCheck.Rows[0]["PreparedBy"] + "',now(),'" + Session["Student_RNO"] + "','" + Request.UserHostAddress + "','" + dtApp.Rows[0][0].ToString() + "' FROM student_master sm,student_semester ss,course c WHERE sm.Student_ID=ss.Student_ID AND ss.Course_Code=c.`Code`  AND sm.Student_ID='" + stuID + "'", "Student");
                            }



                            msg = "Step -I : Successfully Submited.Step II : Pay For ID Card.";
                        }
                        return Content(msg);
                    }
                }
                else
                {
                    return Content("Sorry!! Only Allow (.pdf) File");
                }
            }
            catch (Exception ex)
            {
                string str = ex.ToString();
                return Content("Sorry!! Something went wrong.Please try again");
            }
        }

        public ActionResult FormRequestStatusF()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string Baseurl = "", BaseurlEmp = "";
            DataTable dt31 = Session["Base"] as DataTable;
            DataRow[] DRS = dt31.Select("Tag='Student Upload'");
            if (DRS.Length > 0)
            {
                Baseurl = DRS[0]["Site"] + "FormRequest/";
            }
            DataRow[] DRE = dt31.Select("Tag='BaseUrlPayroll'");
            if (DRE.Length > 0)
            {
                BaseurlEmp = DRE[0]["Site"] + "/assets/office_docs/FormRequest/";
            }
            List<FormRequestStatus> list = new List<FormRequestStatus>();
            DataTable dt = ExecuteMe.Select("SELECT EID,A.ExtraColumn2,A.ExtraColumn3,A.ExtraColumn4,A.Type,A.SubType,Purpose,DATE_FORMAT(AppliedOn,'%d.%m.%Y') 'ApplyOn',RequestStatus,IFNULL(Remark,'') 'Remark',A.Id,DocType,IFNULL(DATE_FORMAT(DoneOn,'%d.%m.%Y'),'') 'DoneOn',PreparedByName,ReplyMode,IFNULL(DATE_FORMAT(ReceivedByOn,'%d.%m.%Y'),'') 'ReceivedOn' FROM tbl_studentrequestemployee A,tbl_studentcertificaterequest B WHERE A.SubType=B.Subtype and A.RollNo='" + Session["Student_RNO"].ToString() + "' and A.RecordStatus='Entry' ", "Student");
            //changes by Jay
            List<object> personalDetailsList = new List<object>();
            DataTable dtPersonalDetails = ExecuteMe.Select("SELECT ReceivedAuth, Corr_Mob_Student, Corr_Mob_Father, Email, Corr_HNO, Corr_Area, Corr_Country, Corr_District, Corr_Pin, Corr_State, Per_HNO, Per_Area, Per_Country, Per_District, Per_Pin, Per_State, Emergency_Person_City, Emergency_Person_Mbno, Emergency_Person_Name, Emergency_Person_Relationship, Father_Name, Photo FROM tbl_studentrequestemployee WHERE RollNo=" + Session["Student_RNO"].ToString() + " and RecordStatus='Entry'", "Student");

            var tempFilePath = "https://glauniversity.in" + ("/Students/ImageToBeUpdate/");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                List<object> blist = new List<object>();
                DataTable dtBasic = ExecuteMe.Select("SELECT `Name`,Course,`DO`,FatherName,DOB,BG,StuContact,FatherContact,LibraryCode,Validity,CONCAT(Add1,',',Add2,',',Add3) 'Address',AddSession,IFNULL(DATE_FORMAT(PrintedOn,'%d.%m.%Y'),'') 'PrintedOn',IFNULL(DATE_FORMAT(DeliveredOn,'%d.%m.%Y'),'') 'DeliveredOn' FROM idcard_request WHERE RequestId=" + dt.Rows[i]["Id"] + "", "Student");
                DataTable getClassAdvisor = ExecuteMe.Select("SELECT Employee_Name from employee_master WHERE Employee_ID='" + dtPersonalDetails.Rows[i]["ReceivedAuth"] + "'", "Student");
                string approvedBy = "";
                if (getClassAdvisor.Rows.Count > 0)
                {
                    approvedBy = getClassAdvisor.Rows[0][0].ToString();
                }

                //changes by Jay
                if (dtPersonalDetails.Rows.Count > 0)
                {
                    tempFilePath = tempFilePath + dtPersonalDetails.Rows[i]["Photo"];
                    personalDetailsList.Add(new
                    {
                        studentPersonalNumber = dtPersonalDetails.Rows[i]["Corr_Mob_Student"],
                        studentFathersNumber = dtPersonalDetails.Rows[i]["Corr_Mob_Father"],
                        StudentPersonalEmail = dtPersonalDetails.Rows[i]["Email"],
                        studentCorrespondenseAddress = dtPersonalDetails.Rows[i]["Corr_HNO"],
                        studentCorrespondenseTehsil = dtPersonalDetails.Rows[i]["Corr_Area"],
                        studentCorrespondenseCountry = dtPersonalDetails.Rows[i]["Corr_Country"],
                        studentCorrespondenseDistrict = dtPersonalDetails.Rows[i]["Corr_District"],
                        studentCorrespondensePinCode = dtPersonalDetails.Rows[i]["Corr_Pin"],
                        studentCorrespondenseState = dtPersonalDetails.Rows[i]["Corr_State"],
                        studentPermanentAddress = dtPersonalDetails.Rows[i]["Per_HNO"],
                        studentPermanentTehsil = dtPersonalDetails.Rows[i]["Per_Area"],
                        studentPermanentCountry = dtPersonalDetails.Rows[i]["Per_Country"],
                        studentPermanentDistrict = dtPersonalDetails.Rows[i]["Per_District"],
                        studentPermanentPinCode = dtPersonalDetails.Rows[i]["Per_Pin"],
                        studentPermanentState = dtPersonalDetails.Rows[i]["Per_State"],
                        studentEmergencyPersonCity = dtPersonalDetails.Rows[i]["Emergency_Person_City"],
                        studentEmergencyPersonMobile = dtPersonalDetails.Rows[i]["Emergency_Person_Mbno"],
                        studentEmergencyPersonName = dtPersonalDetails.Rows[i]["Emergency_Person_Name"],
                        studentEmergencyPersonRelation = dtPersonalDetails.Rows[i]["Emergency_Person_Relationship"],
                        studentFatherName = dtPersonalDetails.Rows[i]["Father_Name"],
                        approvedByName = approvedBy == "" ? "NA" : approvedBy,
                        studentPersonalPhoto = tempFilePath,
                    });
                }
                if (dtBasic.Rows.Count > 0)
                {
                    blist.Add(new
                    {
                        Name = dtBasic.Rows[0]["Name"],
                        Course = dtBasic.Rows[0]["Course"],
                        DO = dtBasic.Rows[0]["DO"],
                        FatherName = dtBasic.Rows[0]["FatherName"],
                        DOB = dtBasic.Rows[0]["DOB"],
                        BG = dtBasic.Rows[0]["BG"],
                        StuContact = dtBasic.Rows[0]["StuContact"],
                        FatherContact = dtBasic.Rows[0]["FatherContact"],
                        LibraryCode = dtBasic.Rows[0]["LibraryCode"],
                        Validity = dtBasic.Rows[0]["Validity"],
                        Address = dtBasic.Rows[0]["Address"].ToString().Replace(",,", ","),
                        AddSession = dtBasic.Rows[0]["AddSession"],
                        DeliveredOn = dtBasic.Rows[0]["DeliveredOn"],
                        PrintedOn = dtBasic.Rows[0]["PrintedOn"],
                        ReceivedOn = dt.Rows[i]["ReceivedOn"].ToString(),
                    });
                }
                list.Add(new FormRequestStatus
                {
                    Download = BaseurlEmp + dt.Rows[i]["EID"].ToString() + ".pdf",
                    ApplyOn = dt.Rows[i]["ApplyOn"].ToString(),
                    Purpose = dt.Rows[i]["Purpose"].ToString(),
                    Type = dt.Rows[i]["Type"].ToString(),
                    SubType = dt.Rows[i]["SubType"].ToString(),
                    DocType = dt.Rows[i]["DocType"].ToString() == "." ? "" : Baseurl + dt.Rows[i]["EID"].ToString() + dt.Rows[i]["DocType"].ToString(),
                    DoneOn = dt.Rows[i]["DoneOn"].ToString() == "" ? "NA" : dt.Rows[i]["DoneOn"].ToString(),
                    Id = dt.Rows[i]["Id"].ToString(),
                    Remark = dt.Rows[i]["Remark"].ToString() == "" ? "NA" : dt.Rows[i]["Remark"].ToString(),
                    Status = dt.Rows[i]["RequestStatus"].ToString(),
                    Reason = dt.Rows[i]["ExtraColumn2"].ToString(),
                    PaymentStatus = dt.Rows[i]["ExtraColumn3"].ToString(),
                    Amount = dt.Rows[i]["ExtraColumn4"].ToString(),
                    Mode = dt.Rows[i]["ReplyMode"].ToString(),
                    Details = blist,
                    personalDetailsUpdate = personalDetailsList,
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeleteStudentRequest(string rId)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("select * from tbl_studentrequestemployee where Id='" + rId + "' and RequestStatus='Pending'", "Student");
            if (dt.Rows.Count > 0)
            {
                ExecuteMe.DeleteInsertUpdate("update tbl_studentrequestemployee set RecordStatus='Deleted',DeletedOn=NOW() WHERE Id='" + rId + "'", "Student");
                ExecuteMe.DeleteInsertUpdate("UPDATE idcard_request SET `Status`='Deleted' WHERE RequestId='" + rId + "'", "Student");
            }
            return Content("success");
        }
        public ActionResult PaymentIdCard(string tid, string amt, string type)
        {
            var ctrl = new FeeSubmitController();
            ctrl.ControllerContext = ControllerContext;
            Session["Redirect"] = type + " Processing Request#MyAccount#FormRequest#" + Session["Student_RNO"].ToString();
            return Content(ctrl.HandleOtherPayment(type + " Payment", Session["Student_ID"].ToString(), tid, type, amt, tid, "Academic", "Miss"));
        }
        public ActionResult Counselling()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("Counsel"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        public ActionResult HelpVideo()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                string videourl = Session["Student_RNO"].ToString().ToUpper() + "#" + Session["Student_Name"].ToString().ToUpper() + "#Student#Department#videoframe#StudentPortal";
                string url = "http://hostel.glauniversity.in:83//youtube/TechnicalHelp?RefNo=" + Export.Encrypt(videourl);
                ViewBag.videoUrl = url;
                return View();
            }

        }
        public ActionResult MyTimeTable()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("TimeTable"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult GetTimeTableWeek()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string studentID = "0";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }

            List<Models.TimeTable> list2 = new List<Models.TimeTable>();
            if (Export.BarrierStatus("TimeTable"))
            {
                DayOfWeek day = DateTime.Now.DayOfWeek;
                int days = day - DayOfWeek.Monday;
                DateTime startDate = DateTime.Now.AddDays(-days);
                DateTime endDate = startDate.AddDays(6);
                string myownQuery = "Select * from  (Select DAYNAME(start_date) 'DayName',CAST(CONCAT(extra3,'<br/>',buildingname,'<br/>',roomno) AS CHAR) 'task',employeename,classtype,buildingname,roomno,lecturenooriginal,myday,`status`,extra3 'sucode',extra4 'suname',extra5 'lectype',start_date,extra1 'Time',DATE_FORMAT(end_date,'%d.%m.%Y') 'Date',A.classmode from mytimetable A, student_batch B where IF(A.classtype='Subjects',A.batchid=B.Batch_ID,A.sectionid=SUBSTRING_INDEX(batchid,'#',3)) And  Student_ID='" + studentID + "' AND DATE(start_date)>='" + startDate.ToString("yyyy-MM-dd") + "' AND DATE(start_date)<='" + endDate.ToString("yyyy-MM-dd") + "'   And `session`='" + Session[Application.AMS.ToString()] + "' UNION  Select DAYNAME(start_date) 'DayName',CAST(CONCAT(extra3,'<br/>',buildingname,'<br/>',roomno) AS CHAR) 'task',employeename,classtype,buildingname,roomno,lecturenooriginal,myday,`status`,extra3 'sucode',extra4 'suname',extra5 'lectype',start_date,extra1 'Time',DATE_FORMAT(end_date,'%d.%m.%Y') 'Date',A.classmode from emersion.mytimetable A, emersion.student_batch B where IF(A.classtype='Subjects',A.batchid=B.Batch_ID,A.sectionid=SUBSTRING_INDEX(batchid,'#',3)) And  Student_ID='" + studentID + "' AND DATE(start_date)>='" + startDate.ToString("yyyy-MM-dd") + "' AND DATE(start_date)<='" + endDate.ToString("yyyy-MM-dd") + "'   And A.`session`='" + Session[Application.EMERSION.ToString()] + "') A ORDER BY DAY(start_date),start_date ";

                DataTable dtMe = ExecuteMe.Select(myownQuery, "Student");
                if (dtMe.Rows.Count > 0)
                {
                    for (int i = 0; i < dtMe.Rows.Count; i++)
                    {
                        string inLec = "No";
                        string highlight = "No";
                        string dtmNow = DateTime.Now.ToString("dd.MM.yyyy");
                        string[] str = dtMe.Rows[i]["Time"].ToString().Split('-');
                        DateTime start = Convert.ToDateTime(str[0].Trim());
                        DateTime end = Convert.ToDateTime(str[1].Trim());
                        TimeSpan now = DateTime.Now.TimeOfDay;
                        TimeSpan start1 = TimeSpan.Parse(start.ToString("HH:mm", CultureInfo.CurrentCulture));
                        TimeSpan end1 = TimeSpan.Parse(end.ToString("HH:mm", CultureInfo.CurrentCulture));
                        string sdt = dtMe.Rows[i]["Date"].ToString();
                        if (dtMe.Rows[i]["Date"].ToString().Equals(dtmNow))
                        {
                            if (now >= start1 && (now <= end1))
                            {
                                inLec = "Yes";
                            }
                            highlight = "Yes";
                        }
                        list2.Add(new Models.TimeTable
                        {
                            Combine = dtMe.Rows[i]["task"].ToString(),
                            ClassType = dtMe.Rows[i]["classtype"].ToString(),
                            EmpName = dtMe.Rows[i]["employeename"].ToString(),
                            Building = dtMe.Rows[i]["buildingname"].ToString(),
                            RoomNo = dtMe.Rows[i]["roomno"].ToString(),
                            LecNo = dtMe.Rows[i]["lecturenooriginal"].ToString(),
                            LecDate = dtMe.Rows[i]["Date"].ToString(),
                            LecStatus = dtMe.Rows[i]["status"].ToString(),
                            SuCode = dtMe.Rows[i]["sucode"].ToString(),
                            LecType = dtMe.Rows[i]["lectype"].ToString(),
                            SuName = dtMe.Rows[i]["suname"].ToString(),
                            LecTime = dtMe.Rows[i]["Time"].ToString(),
                            LecDay = dtMe.Rows[i]["DayName"].ToString(),
                            InLec = inLec,
                            HiglightDay = highlight,
                            Mode = dtMe.Rows[i]["classmode"].ToString()
                        });
                    }

                }


            }
            return Json(list2, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetTimeTable(cPurpose tt)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string studentID = "0";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }
            List<Models.TimeTable> list = new List<Models.TimeTable>();
            if (Export.BarrierStatus("TimeTable"))
            {
                string date = "";
                if (tt.text.Equals(""))
                {
                    date = DateTime.Now.ToString("yyyy-MM-dd");
                }
                else
                {
                    string[] dtm = tt.text.Split('/');
                    date = dtm[2] + "-" + dtm[0] + "-" + dtm[1];
                }
               
                string query = "Select * from  (Select task,details,employeename,classtype,buildingname,roomno,lecturenooriginal,myday,`status`,extra3 'sucode',extra4 'suname',extra5 'lectype',start_date,extra1 'Time',DATE_FORMAT(end_date,'%d.%m.%Y') 'Date',classmode from mytimetable A, student_batch B where IF(A.classtype='Subjects',A.batchid=B.Batch_ID,A.sectionid=SUBSTRING_INDEX(batchid,'#',3)) And  Student_ID='" + studentID + "' And end_date='" + date + "' And `session`='" + Session[Application.AMS.ToString()] + "'  UNION Select task,details,employeename,classtype,buildingname,roomno,lecturenooriginal,myday,`status`,extra3 'sucode',extra4 'suname',extra5 'lectype',start_date,extra1 'Time',DATE_FORMAT(end_date,'%d.%m.%Y') 'Date',classmode from emersion.mytimetable A, emersion.student_batch B where IF(A.classtype='Subjects',A.batchid=B.Batch_ID,A.sectionid=SUBSTRING_INDEX(batchid,'#',3)) AND  end_date='" + date + "' AND Student_ID=" + Session["Student_ID"] + " And A.`session`='" + Session[Application.EMERSION.ToString()] + "') A order by lecturenooriginal";
                DataTable dt = ExecuteMe.Select(query, "Student");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string inLec = "No";
                    string[] str = dt.Rows[i]["Time"].ToString().Split('-');
                    DateTime start = Convert.ToDateTime(str[0].Trim());
                    DateTime end = Convert.ToDateTime(str[1].Trim());
                    TimeSpan now = DateTime.Now.TimeOfDay;
                    TimeSpan start1 = TimeSpan.Parse(start.ToString("HH:mm", CultureInfo.CurrentCulture));
                    TimeSpan end1 = TimeSpan.Parse(end.ToString("HH:mm", CultureInfo.CurrentCulture));
                    if (now >= start1 && (now <= end1))
                    {
                        inLec = "Yes";
                    }

                    list.Add(new Models.TimeTable
                    {
                        Combine = dt.Rows[i]["task"].ToString(),
                        ClassType = dt.Rows[i]["classtype"].ToString(),
                        EmpName = dt.Rows[i]["employeename"].ToString(),
                        Building = dt.Rows[i]["buildingname"].ToString(),
                        RoomNo = dt.Rows[i]["roomno"].ToString(),
                        LecNo = dt.Rows[i]["lecturenooriginal"].ToString(),
                        LecDate = dt.Rows[i]["Date"].ToString(),
                        LecStatus = dt.Rows[i]["status"].ToString(),
                        SuCode = dt.Rows[i]["sucode"].ToString(),
                        LecType = dt.Rows[i]["lectype"].ToString(),
                        SuName = dt.Rows[i]["suname"].ToString(),
                        LecTime = dt.Rows[i]["Time"].ToString(),
                        InLec = inLec,
                        Mode = dt.Rows[i]["classmode"].ToString()
                    });
                }
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetPurpose(string str)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT Detail FROM meditationpurpose", "Hostel");
            List<cPurpose> list = new List<cPurpose>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new cPurpose
                {
                    text = dt.Rows[i][0].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SubmitDetails(Counselling coun)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dt = ExecuteMe.Select("select count(*) from meditation where Univroll='" + Session["Student_RNO"].ToString() + "' and status IN ('Request','Scheduled','Rescheduled')", "Hostel");
                if (Convert.ToInt32(dt.Rows[0][0].ToString()) > 0)
                {
                    return Content("Sorry you can't take more than one appointment.");
                }
                else
                {
                    DataTable dtD = ExecuteMe.Select("SELECT RNo,Id,A.Course,Semester,`Name`,FatherName,A.Gender,PaidAmount,MobS,MobF,B.Sub_Category,CAST(CONCAT(B.Per_HNO,',',B.Per_State,'-',B.Per_Pin,',',B.Per_Country) AS CHAR) 'Add' FROM registrations A,student_master B WHERE A.ID=B.Student_ID AND A.RNo='" + Session["Student_RNO"].ToString() + "'", "Student");
                    // string query = "insert into meditation(id,Univroll,Name,Course,Year,Mbnos,Mbnoh,Emailid,RoomNo,studentid,Fname,Foccupation,Fage,Mname,Moccupation,Mage,Siblings,SiblingsDetails,Paddress,Purpose,Description,Createdon,CreatedIp,appointmentid,studentage,hobbies) Values ('0','" + dtD.Rows[0]["RNo"].ToString() + "','" + dtD.Rows[0]["Name"].ToString() + "','" + dtD.Rows[0]["Course"].ToString() + "','" + dtD.Rows[0]["Semester"].ToString() + "','" + dtD.Rows[0]["MobS"].ToString() + "','" + dtD.Rows[0]["MobF"].ToString() + "','" + dtD.Rows[0]["Sub_Category"].ToString() + "','" + dtD.Rows[0]["PaidAmount"].ToString() + "','" + dtD.Rows[0]["Id"].ToString() + "','" + dtD.Rows[0]["FatherName"].ToString() + "','" + coun.Foccupation.Trim() + "','" + coun.Fage.Trim() + "','" + coun.Mname.Trim() + "','" + coun.Moccopation + "','" + coun.Mage + "','" + coun.Sibling + "','" + coun.Sdetails.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + dtD.Rows[0]["Add"].ToString() + "','" + coun.Purpose.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + coun.Description.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "',now(),'" + Request.ServerVariables["REMOTE_ADDR"] + "','" + DateTime.Now.ToString("ddMMyyyyHHmmss") + "','" + coun.Age + "','" + coun.Hobby.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "')";
                    string query = "insert into meditation(id,Univroll,Name,Course,Year,Mbnos,Mbnoh,Emailid,RoomNo,studentid,Siblings,SiblingsDetails,Paddress,Purpose,Description,Createdon,CreatedIp,appointmentid,studentage,hobbies,AppointmentDate) Values ('0','" + dtD.Rows[0]["RNo"].ToString() + "','" + dtD.Rows[0]["Name"].ToString() + "','" + dtD.Rows[0]["Course"].ToString() + "','" + dtD.Rows[0]["Semester"].ToString() + "','" + dtD.Rows[0]["MobS"].ToString() + "','" + dtD.Rows[0]["MobF"].ToString() + "','" + dtD.Rows[0]["Sub_Category"].ToString() + "','" + dtD.Rows[0]["PaidAmount"].ToString() + "','" + dtD.Rows[0]["Id"].ToString() + "','" + coun.Sibling + "','" + coun.Sdetails.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + dtD.Rows[0]["Add"].ToString() + "','" + coun.Purpose.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + coun.Description.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "',now(),'" + Request.ServerVariables["REMOTE_ADDR"] + "','" + DateTime.Now.ToString("ddMMyyyyHHmmss") + "','" + coun.Age + "','" + coun.Hobby.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "','" + coun.appointmentDate + "')";


                    ExecuteMe.DeleteInsertUpdate(query, "Hostel");
                    return Content("Ok:Thank You For Using This Service, You Will Getting Your Response From Counseller Within 24 Hours.");
                }
            }

        }

        [HttpPost]
        public ActionResult GetCounsellingDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                try
                {


                    DataTable dt = ExecuteMe.Select("SELECT Course,`Name`,`Year`,studentage,DATE_FORMAT(AppointmentDate,'%d.%m.%Y %h:%i %p') 'AppointmentDate',Hobbies,id,Fname,Fage,Foccupation,Mname,Mage,Moccupation,Siblings,SiblingsDetails,Paddress,Purpose,Description,`Status`,IF(ConsultationVenue='.','Waiting',ConsultationVenue) 'Venue',IF(AuthorityName='.','Waiting',AuthorityName) 'AuthName',IF(counseltingreview='.','Waiting',counseltingreview) 'Review',IF(ConsultationDate is NOT NULL,DATE_FORMAT(ConsultationDate,'%d.%m.%Y %h:%i %p'),'Waiting') 'ConDate',DATE_FORMAT(Createdon,'%d.%m.%Y %h:%i %p') 'On' FROM meditation WHERE Univroll='" + Session["Student_RNO"].ToString() + "'", "Hostel");
                    List<Counselling> list2 = new List<Counselling>();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list2.Add(new Counselling
                        {
                            Id = dt.Rows[i]["Id"].ToString(),
                            Fname = Export.ToTitle(dt.Rows[i]["Fname"].ToString()),
                            Mname = Export.ToTitle(dt.Rows[i]["Mname"].ToString()),
                            Status = dt.Rows[i]["Status"].ToString(),
                            Purpose = dt.Rows[i]["Purpose"].ToString(),
                            Description = dt.Rows[i]["Description"].ToString(),
                            Adate = dt.Rows[i]["ConDate"].ToString(),
                            Address = Export.ToTitle(dt.Rows[i]["Paddress"].ToString()),
                            On = dt.Rows[i]["On"].ToString(),
                            Review = dt.Rows[i]["Review"].ToString(),
                            Sibling = dt.Rows[i]["Siblings"].ToString(),
                            Venue = dt.Rows[i]["Venue"].ToString(),
                            Aname = dt.Rows[i]["AuthName"].ToString(),
                            Hobby = dt.Rows[i]["Hobbies"].ToString(),
                            Age = dt.Rows[i]["studentage"].ToString(),
                            Mage = dt.Rows[i]["Mage"].ToString(),
                            Fage = dt.Rows[i]["Fage"].ToString(),
                            Foccupation = dt.Rows[i]["Foccupation"].ToString(),
                            Moccopation = dt.Rows[i]["moccupation"].ToString(),
                            Sdetails = dt.Rows[i]["SiblingsDetails"].ToString(),
                            Name = Export.ToTitle(dt.Rows[i]["Name"].ToString()),
                            Year = dt.Rows[i]["Year"].ToString(),
                            Course = dt.Rows[i]["Course"].ToString(),
                            appointmentDate = dt.Rows[i]["AppointmentDate"].ToString()
                        }); ;
                    }

                    return Json(new { list2 }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {

                    var s = ex.Message;
                    return Json(new { s }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpPost]
        public ActionResult DeleteCounselling(Authenticate aa)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT * FROM meditation WHERE id='" + aa.Username + "' AND `Status`='Request'", "Hostel");
                if (dt.Rows.Count > 0)
                {
                    ExecuteMe.DeleteInsertUpdate("DELETE FROM meditation WHERE Id='" + aa.Username + "'", "Hostel");
                }
                return Content("");
            }
        }

        public ActionResult MyProfile()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                string SID = "", DocID = "", File = "", RegNo = "", RollNo = "";
                Export.GetEncryptedDataForStudent(Session["Student_ID"].ToString(), out SID, out DocID, out File, out RegNo, out RollNo);
                Session["Doc_ID"] = DocID;
                return View();
            }
        }
        [HttpPost]
        public ActionResult GetDocuments()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt31 = Session["Base"] as DataTable;
            DataRow[] DRS = dt31.Select("Tag='BaseUrlAttendance'");
            string baseurl = DRS[0]["Site"].ToString();
            DataTable dtF = ExecuteMe.Select("SELECT EDoct_ID FROM `student_semester` WHERE Student_ID=" + Session["Student_ID"].ToString() + "", "Student");
            string[] docs_title = { "HIGHM", "HIGHC", "INTERM", "INTERC", "GRAD", "POST_GRAD", "TC", "CHAR_CERT", "AFF_A", "AFF_B", "UNDERTAKING", "MED_CERT", "GAP_CERT", "CAST_CERT", "OTHER", "PHOTO", "FORM", "UUID" };
            string[] docs_inside = { "HIGHSCHOOL/MARKSHEET", "HIGHSCHOOL/CERTIFICATE", "INTERMEDIATE/MARKSHEET", "INTERMEDIATE/CERTIFICATE", "GRADUATION", "POST_GRADUATION", "TC", "CHARACTER_CERTIFICATE", "AFF_A", "AFF_B", "AFF_C", "AFF_D", "AFF_E", "CASTE_CERT", "OTHER", "PHOTOS", "ADD_FORM", "UUID" };
            string[] docs_text = { "10th Marksheet", "10th Certificate", "12th/Diploma Marksheet", "12th/Diploma Certificate", "Graduation Marksheet (Final)", "Post-Graduation Marksheet (Final)", "Transfer Certificate/Migration", "Character Certificate", "Affidavid-A", "Affidavid-B", "Undertaking", "Medical Certificate", "Gap Certificate", "Cast Certificate", "Any Other (Photostate+Document)", "Photograph", "Form", "Aadhar Card" };
            DataTable dt = ExecuteMe.Select("SELECT * FROM `student_documents` WHERE Student_ID=" + Session["Student_ID"].ToString() + "", "Student");
            List<DropdownTextValue> list = new List<DropdownTextValue>();
            if (dt.Rows.Count > 0)
            {
                foreach (DataColumn column in dt.Columns)
                {
                    DropdownTextValue dd = new DropdownTextValue();

                    if (dt.Rows[0][column.ColumnName].ToString() == "Y" && column.ColumnName != "PHOTO")
                    {
                        int index = Array.IndexOf(docs_title, column.ColumnName);
                        dd.Text = docs_text[index];
                        dd.Value = dtF.Rows[0][0].ToString() != "" ? baseurl + "/Students/office_docs/" + docs_inside[index] + "/" + dtF.Rows[0][0].ToString() + ".pdf" : "";
                        list.Add(dd);
                    }

                }
            }

            string[] grad_title = { "SEM_I", "SEM_II", "SEM_III", "SEM_IV", "SEM_V", "SEM_VI", "SEM_VII", "SEM_VIII" };
            string[] grad_inside = { "GRADUATION/SEM_I", "GRADUATION/SEM_II", "GRADUATION/SEM_III", "GRADUATION/SEM_IV", "GRADUATION/SEM_V", "GRADUATION/SEM_VI", "GRADUATION/SEM_VII", "GRADUATION/SEM_VIII" };
            string[] grad_text = { "Semester/Year - I", "Semester/Year - II", "Semester/Year - III", "Semester/Year - IV", "Semester/Year - V", "Semester/Year - VI", "Semester/Year - VII", "Semester/Year - VIII" };
            DataTable dt2 = ExecuteMe.Select("SELECT * FROM `student_extra_documents` WHERE Student_ID=" + Session["Student_ID"].ToString() + "", "Student");
            if (dt2.Rows.Count > 0)
            {
                foreach (DataColumn column in dt2.Columns)
                {
                    DropdownTextValue dd = new DropdownTextValue();
                    if (dt2.Rows[0][column.ColumnName].ToString() == "Y")
                    {
                        int index = Array.IndexOf(grad_title, column.ColumnName);

                        dd.Text = grad_text[index];
                        dd.Value = baseurl + "/Students/office_docs/" + grad_inside[index] + "/" + Session["Student_ID"].ToString() + "_" + dtF.Rows[0][0].ToString() + ".pdf";
                        list.Add(dd);
                    }

                }
            }

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetAllDocument()
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            DataTable dtMinQqal = ExecuteMe.Select("SELECT MinQualNum,MinQualText FROM signup_student_eligibility WHERE GLARegNo=(SELECT Mode_GLAU_Rgno FROM gla_student_management.student_master WHERE Student_ID=" + Session["Student_ID"] + ")", "Lms");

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

            string[] RequiredAtDetailsFill = { "10th Marksheet", "10th Certificate", "12th/Diploma Marksheet", "12th/Diploma Certificate", "Graduation Marksheet (Final)", "Post-Graduation Marksheet (Final)", "Any Other (Photostate+Document)", "Photograph", "Aadhar Card (Both Sided)" };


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
            q = "Select  HIGHM,HIGHC,INTERM,INTERC,GRAD,POST_GRAD,TC,CHAR_CERT,AFF_A,AFF_B,UNDERTAKING,MED_CERT,GAP_CERT,CAST_CERT,OTHER,A.PHOTO,FORM,UUID from gla_student_management.student_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And New_Student_ID='" + Session["Student_ID"].ToString() + "'";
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

                        q = "Select  Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b,%Y'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b,%Y'),'---') 'APP',Col1,LOCATE('#',UploadedFrom) 'Locate' from student_documents where New_Student_ID='" + Session["Student_ID"].ToString() + "' And DocumentType='" + dt.Columns[k].ColumnName + "' and `Status`!='Rejected'";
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
                        NoOption = (Array.IndexOf(DisableOptions, item["DOCTYPE"].ToString()) >= 0 ? 1 : 0),
                        IsRequiredForDetails = Array.IndexOf(RequiredAtDetailsFill, item["DOCNAME"].ToString()) >= 0
                    });
                }
            }

            //Additional Documents
            dtl.Clear();
            q = "Select  SEM_I,SEM_II,SEM_III,SEM_IV,SEM_V,SEM_VI,SEM_VII,SEM_VIII from gla_student_management.student_extra_documents A, student_master_temp B where A.Student_ID=B.New_Student_ID And New_Student_ID='" + Session["Student_ID"].ToString() + "'";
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

                        q = "Select  Id,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b,%Y'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b,%Y'),'---') 'APP',Col1,LOCATE('#',UploadedFrom) 'Locate' from student_documents where New_Student_ID='" + Session["Student_ID"].ToString() + "' And DocumentType='" + dt.Columns[k].ColumnName + "' and `Status`!='Rejected'";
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
                        NoOption = (Array.IndexOf(DisableOptions, item["DOCTYPE"].ToString()) >= 0 ? 1 : 0),
                        IsRequiredForDetails = Array.IndexOf(RequiredAtDetailsFill, item["DOCNAME"].ToString()) >= 0
                    });
                }
            }

            return Json(new { list = list, baseurl = baseurl, highlight = highlight }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ContentResult DeleteDocument(Param p)
        {
            string msg = "";
            if (Session["Student_RNO"] == null)
            {
                msg = "out";
            }
            if (p.P1 != "PHOTO")
            {
                if (System.IO.File.Exists(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".pdf")) == true)
                    System.IO.File.Delete(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".pdf"));
            }
            else
            {
                if (System.IO.File.Exists(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".jpg")) == true)
                    System.IO.File.Delete(Server.MapPath("Students/office_docs/" + p.P1 + "/" + Session["Student_RNO"].ToString().Replace("-", "_") + ".jpg"));
            }
            ExecuteMe.DeleteInsertUpdate("Delete from student_documents where Id='" + p.P2 + "'", "Lms");
            return Content(p.P3 + " Deleted Successfully");
        }
        [HttpPost]
        public JsonResult GetRejectedDocument()
        {
            DataTable dt = ExecuteMe.Select("SELECT DocumentName 'DOCNAME',DATE_FORMAT(UploadedOn,'%d.%m.%Y %h:%i %p') 'UPLOADON',DATE_FORMAT(IF(ApprovedType='Rejected',ApprovedOn,LockOn),'%d.%m.%Y %h:%i %p') 'ROn',IF(ApprovedType='Rejected',AComment,LComment) as AComment from lms.student_documents where `Status`='Rejected' And New_Student_ID='" + Session["Student_ID"] + "' ORDER BY IF(ApprovedType='Rejected',ApprovedOn,LockOn) DESC,DocumentName", "Lms");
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
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult GetReUploadDocument()
        {
            if (Session["Student_RNO"] == null)
            {
                return null;
            }
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("Select  Id,DocumentType,DocumentName,Status,IFNULL(DATE_FORMAT(UploadedOn,'%d %b'),'---') 'UPL',IFNULL(DATE_FORMAT(IF(`Status`='Passed',ApprovedOn,IF(`Status`='Approved',LockOn,NULL)),'%d %b'),'---') 'APP',Col1 from student_documents where `Status`='Approved' AND Col1!='Original' AND New_Student_ID='" + Session["Student_ID"] + "'", "Lms");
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
            return Json(list, JsonRequestBehavior.DenyGet);
        }


        [HttpPost]
        public ActionResult SubmitSiblingNo()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            ExecuteMe.DeleteInsertUpdate("delete from siblings where Student_ID='" + Session["Student_ID"].ToString() + "' and Sibling='No'", "Student");
            ExecuteMe.DeleteInsertUpdate("INSERT into siblings(Student_ID,Sibling,DoneOn) VALUES('" + Session["Student_ID"].ToString() + "','No',NOW())", "Student");
            return Content("Sibling Details Submited Successfully.");
        }

        [HttpPost]
        public ActionResult AddSibling(Sibling s)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            ExecuteMe.DeleteInsertUpdate("delete from siblings where Student_ID=" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()) + " and Sibling='No'", "Student");
            string dob = Convert.ToDateTime(s.DOB).ToString("yyyy-MM-dd");
            string gen = s.Gender == "MALE" ? "M" : "F";
            ExecuteMe.DeleteInsertUpdate("INSERT into siblings(Student_ID,Sibling,DoneOn,Name,Type,Gender,DOB,Profile,ProfileType,ContactNo,EmailID) VALUES('" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()) + "','Yes',NOW(),'" + s.Name + "','" + s.Type + "','" + gen + "','" + dob + "','" + s.Profile + "','" + s.ProfileType + "','" + s.Phone + "','" + s.Email + "')", "Student");

            return Content("Added Sibling Details Successfully");
        }

        [HttpPost]
        public ActionResult GetSiblingDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT TransID,Type,`Name`,IF(Gender='M','MALE','FEMALE') 'Gender',IF(DOB is NOT NULL,DATE_FORMAT(DOB,'%d.%m.%Y'),'') 'DOB',`Profile`,ProfileType,ContactNo,EmailID  FROM siblings WHERE Student_ID='" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()) + "'", "Student");
            List<Sibling> list = new List<Sibling>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new Sibling
                {
                    Name = dt.Rows[i]["Name"].ToString(),
                    Type = dt.Rows[i]["Type"].ToString(),
                    Gender = dt.Rows[i]["Gender"].ToString(),
                    DOB = dt.Rows[i]["DOB"].ToString(),
                    Profile = dt.Rows[i]["Profile"].ToString(),
                    ProfileType = dt.Rows[i]["ProfileType"].ToString(),
                    Phone = dt.Rows[i]["ContactNo"].ToString(),
                    Email = dt.Rows[i]["EmailID"].ToString(),
                    Id = dt.Rows[i]["TransID"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetSiblingDetailsByRollNo(Param p)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT Student_FName,Email,DATE_FORMAT(DOB,'%m-%d-%Y') 'DOB',Gender,Corr_Mob_Student,IF(CourseLevel='UG','Graduate',IF(CourseLevel='PG' or CourseLevel='PG-Int.','Post Graduate',IF(CourseLevel='Dip.','Diploma',IF(CourseLevel='Doc.','Doctrate','')))) 'StudyLevel' FROM gla_student_management.student_semester A,gla_student_management.student_master B,gla_student_management.course C WHERE A.Student_ID=B.Student_ID AND A.Course_Code=C.`Code` AND A.MRollNo='" + p.P1 + "'", "Student");
            List<Sibling> list = new List<Sibling>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new Sibling
                {
                    Name = dt.Rows[i]["Student_FName"].ToString(),
                    Gender = dt.Rows[i]["Gender"].ToString(),
                    DOB = dt.Rows[i]["DOB"].ToString(),
                    Phone = dt.Rows[i]["Corr_Mob_Student"].ToString(),
                    Email = dt.Rows[i]["Email"].ToString(),
                    ProfileType = dt.Rows[i]["StudyLevel"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult LoadEducation()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string[] splt = Session["Details"].ToString().Split('#');

            EducationDetails edu = new EducationDetails();
            DataTable dt = ExecuteMe.Select("select * from student_master where Student_ID = '" + Session["Student_ID"].ToString() + "'", "Student"); ;

            edu.Rno10 = dt.Rows[0]["High_RNo"].ToString();
            edu.Rno12 = dt.Rows[0]["Inter_RNo"].ToString();
            edu.Rno13 = dt.Rows[0]["Grad_RNo"].ToString();
            edu.Rno14 = dt.Rows[0]["PG_RNo"].ToString();
            edu.CheckUpTo = Convert.ToInt32(splt[4]);
            edu.StreamTen = Export.ToTitle(dt.Rows[0][40].ToString());
            edu.Subject10 = dt.Rows[0][43].ToString();
            edu.MaxMarks10 = dt.Rows[0][44].ToString();
            edu.MarkObtains10 = dt.Rows[0][45].ToString();
            edu.Percentage10 = dt.Rows[0][46].ToString();
            edu.StreamTen = dt.Rows[0]["High_Stream"].ToString();
            edu.Board10 = dt.Rows[0]["High_Board"].ToString();
            edu.PassingYear10 = dt.Rows[0]["High_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["High_Year"].ToString();

            edu.Stream12 = dt.Rows[0][47].ToString();
            edu.Subject12 = dt.Rows[0][50].ToString();
            edu.MaxMarks12 = dt.Rows[0][51].ToString();
            edu.MarkObtains12 = dt.Rows[0][52].ToString();
            edu.Percentage12 = dt.Rows[0][53].ToString();
            edu.Stream12 = Export.ToTitle(dt.Rows[0]["Inter_Stream"].ToString());
            edu.Board12 = dt.Rows[0]["Inter_Board"].ToString();
            edu.PassingYear12 = dt.Rows[0]["Inter_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["Inter_Year"].ToString(); ;

            edu.Subject13 = dt.Rows[0][57].ToString();
            edu.MaxMarks13 = dt.Rows[0][58].ToString();
            edu.MarkObtains13 = dt.Rows[0][59].ToString();
            edu.Percentage13 = dt.Rows[0][60].ToString();
            edu.Stream13 = Export.ToTitle(dt.Rows[0]["Grad_Stream"].ToString());
            edu.Board13 = dt.Rows[0]["Grad_Board"].ToString();
            edu.PassingYear13 = dt.Rows[0]["Grad_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["Grad_Year"].ToString();

            edu.Stream14 = dt.Rows[0][61].ToString();
            edu.Subject14 = dt.Rows[0][64].ToString();
            edu.MaxMarks14 = dt.Rows[0][65].ToString();
            edu.MarkObtains14 = dt.Rows[0][66].ToString();
            edu.Percentage14 = dt.Rows[0][67].ToString();
            edu.Stream14 = Export.ToTitle(dt.Rows[0]["PG_Stream"].ToString());
            edu.Board14 = dt.Rows[0]["PG_Board"].ToString();
            edu.PassingYear14 = dt.Rows[0]["PG_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["PG_Year"].ToString();
            edu.High_School = dt.Rows[0]["High_School"].ToString();
            edu.Inter_School = dt.Rows[0]["Inter_School"].ToString();
            edu.Grad_School = dt.Rows[0]["Grad_School"].ToString();
            List<EducationDetails> list = new List<EducationDetails>();
            list.Add(edu);

            return Json(new { edList = list, }, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //public ActionResult GetStudentBasicDetails()
        //{
        //    if (Session["Student_Name"] == null)
        //    {
        //        return null;
        //    }
        //    List<StudentBasicDetails> list = new List<StudentBasicDetails>();
        //    string myAbcid = "", fortigateId = "", fortigatePass = "", emaiPass = "";
        //    try
        //    {
        //        DataTable dt = ExecuteMe.Select("SELECT A.Student_ID,Per_HNO,Email,Lib_Code,Mother_Name,Mother_Email,Mother_Occupation,Mother_Qualification,CAST(IF(Branch!='',CONCAT(Course,'( ',Branch,' )'),Course) AS CHAR) 'Course',Student_FName,Gender,DATE_FORMAT(DOB,'%d.%m.%Y') 'DOB',Category,Sub_Category 'SOEmail',Father_Name,Father_Email,Father_Qualification,Father_Occupation,Corr_Mob_Father,Corr_Mob_Student,Email 'SPEmail',Corr_HNO,CAST(CONCAT(Corr_Post,' ',Corr_Area) AS CHAR) 'CADDL2',CAST(CONCAT(Per_Post,' ',Per_Area) AS CHAR) 'PADDL2',Corr_District,Corr_State,Corr_Pin,Corr_Country,Corr_Phno,Per_District,Per_State,Per_Pin,Per_Country,Per_Phno,Emergency_Person_City,Emergency_Person_Mbno,Emergency_Person_Name,Emergency_Person_Relationship,UUIDNo,A.File_No FROM student_master A,student_admission_extra_details B WHERE A.Student_ID=B.Student_ID AND A.Student_ID='" + Session["Student_ID"].ToString() + "'", "Student");

        //        DataTable dtch = ExecuteMe.Select("SELECT CAST(IFNULL(ABCId,'') AS CHAR) AS 'ABCId',IFNULL(EmailPass,'Not Found') 'EmailPass',IFNULL(FortigateID,'Not Found') 'FID',IFNULL(FortigatePass,'Not Found') 'FPASS' FROM gla_student_management.`student_semester` where Student_ID = '" + Session["Student_ID"].ToString() + "' ", "Student");
        //        if (dtch.Rows.Count > 0)
        //        {
        //            myAbcid = dtch.Rows[0]["ABCId"].ToString();
        //            fortigateId = dtch.Rows[0]["FID"].ToString();
        //            fortigatePass = dtch.Rows[0]["FPASS"].ToString();
        //            emaiPass = dtch.Rows[0]["EmailPass"].ToString();
        //        }

        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            list.Add(new StudentBasicDetails
        //            {
        //                Course = dt.Rows[0]["Course"].ToString(),
        //                Name = Export.ToTitle(dt.Rows[0]["Student_FName"].ToString()),
        //                Gender = Export.ToTitle(dt.Rows[0]["Gender"].ToString()),
        //                DOB = dt.Rows[0]["DOB"].ToString(),
        //                SMobile = dt.Rows[0]["Corr_Mob_Student"].ToString(),
        //                FName = Export.ToTitle(dt.Rows[0]["Father_Name"].ToString()),
        //                FMobile = dt.Rows[0]["Corr_Mob_Father"].ToString(),
        //                FOccupation = Export.ToTitle(dt.Rows[0]["Father_Occupation"].ToString()),
        //                FQualifation = Export.ToTitle(dt.Rows[0]["Father_Qualification"].ToString()),
        //                MName = Export.ToTitle(dt.Rows[0]["Mother_Name"].ToString()),
        //                MEmail = dt.Rows[0]["Mother_Email"].ToString(),
        //                MQualifation = dt.Rows[0]["Mother_Qualification"].ToString(),
        //                MOccupation = dt.Rows[0]["Mother_Occupation"].ToString(),
        //                SOemail = dt.Rows[i]["SOEmail"].ToString(),
        //                SPemail = dt.Rows[i]["SPEmail"].ToString(),
        //                FEmail = dt.Rows[i]["Father_Email"].ToString(),
        //                Adhar = dt.Rows[i]["UUIDNo"].ToString(),
        //                Category = dt.Rows[i]["Category"].ToString(),
        //                RollNo = Session["Student_RNO"].ToString(),
        //                Other = dt.Rows[i]["Lib_Code"].ToString(),
        //                FileNo = dt.Rows[i]["File_No"].ToString(),

        //                CAddressL1 = Export.ToTitle(dt.Rows[i]["Corr_HNO"].ToString()),
        //                CAddressL2 = Export.ToTitle(dt.Rows[i]["CADDL2"].ToString()),
        //                CCountry = Export.ToTitle(dt.Rows[i]["Corr_Country"].ToString()),
        //                CDistrict = Export.ToTitle(dt.Rows[i]["Corr_District"].ToString()),
        //                CPin = dt.Rows[i]["Corr_Pin"].ToString(),
        //                CState = Export.ToTitle(dt.Rows[i]["Corr_State"].ToString()),
        //                CTehsil = dt.Rows[i]["Lib_Code"].ToString(),
        //                CTelephone = dt.Rows[i]["Corr_Phno"].ToString(),

        //                PAddressL1 = Export.ToTitle(dt.Rows[i]["Per_HNO"].ToString()),
        //                PAddressL2 = Export.ToTitle(dt.Rows[i]["PADDL2"].ToString()),
        //                PCountry = Export.ToTitle(dt.Rows[i]["Per_Country"].ToString()),
        //                PDistrict = Export.ToTitle(dt.Rows[i]["Per_District"].ToString()),
        //                PPin = dt.Rows[i]["Per_Pin"].ToString(),
        //                PState = Export.ToTitle(dt.Rows[i]["Per_State"].ToString()),
        //                PTehsil = dt.Rows[i]["Lib_Code"].ToString(),
        //                PTelephone = dt.Rows[i]["Per_Phno"].ToString(),

        //                ECity = dt.Rows[i]["Emergency_Person_City"].ToString(),
        //                EContact = dt.Rows[i]["Emergency_Person_Mbno"].ToString(),
        //                EName = dt.Rows[i]["Emergency_Person_Name"].ToString(),
        //                ERelation = dt.Rows[i]["Emergency_Person_Relationship"].ToString(),
        //                Email = dt.Rows[i]["SOEmail"].ToString(),
        //                FortigateId = fortigateId,
        //                FortigatePass = fortigatePass,
        //                EmailPass = emaiPass,
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string ss = "<script>console.log('" + ex.ToString() + "');</script>";
        //    }
        //    return Json(new { list = list, AbcidTxt = myAbcid }, JsonRequestBehavior.AllowGet);
        //}

        [WebMethod]
        public ActionResult GetStudentBasicDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<StudentBasicDetails> list = new List<StudentBasicDetails>();
            string myAbcid = "", fortigateId = "", fortigatePass = "", emaiPass = "";
            string studentID = "0";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }
            try
            {
                //changes by Jay for tehsil line 1088 and 1097 as well
                DataTable dt = ExecuteMe.Select("SELECT A.Student_ID,Per_HNO,Email,Lib_Code,Mother_Name,Mother_Email,Mother_Occupation,Mother_Qualification,CAST(IF(Branch!='',CONCAT(Course,'( ',Branch,' )'),Course) AS CHAR) 'Course',Student_FName,Gender,DATE_FORMAT(DOB,'%d.%m.%Y') 'DOB',Category,Sub_Category 'SOEmail',Father_Name,Father_Email,Father_Qualification,Father_Occupation,Corr_Mob_Father,Corr_Mob_Student,Email 'SPEmail',Corr_HNO,CAST(CONCAT(Corr_Post,' ',Corr_Area) AS CHAR) 'CADDL2',CAST(CONCAT(Per_Post,' ',Per_Area) AS CHAR) 'PADDL2',Corr_Area, Corr_District,Corr_State,Corr_Pin,Corr_Country,Corr_Phno,Per_Area, Per_District,Per_State,Per_Pin,Per_Country,Per_Phno,Emergency_Person_City,Emergency_Person_Mbno,Emergency_Person_Name,Emergency_Person_Relationship,UUIDNo,A.File_No,B.Col4 'MContactNo' FROM student_master A,student_admission_extra_details B WHERE A.Student_ID=B.Student_ID AND A.Student_ID='" + studentID + "'", "Student");

                DataTable dtch = ExecuteMe.Select("SELECT CAST(IFNULL(ABCId,'') AS CHAR) AS 'ABCId',IFNULL(EmailPass,'Not Found') 'EmailPass',IFNULL(FortigateID,'Not Found') 'FID',IFNULL(FortigatePass,'Not Found') 'FPASS' FROM gla_student_management.`student_semester` where Student_ID = '" + studentID + "' ", "Student");
                if (dtch.Rows.Count > 0)
                {
                    myAbcid = dtch.Rows[0]["ABCId"].ToString();
                    fortigateId = dtch.Rows[0]["FID"].ToString();
                    fortigatePass = dtch.Rows[0]["FPASS"].ToString();
                    emaiPass = dtch.Rows[0]["EmailPass"].ToString();
                }

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new StudentBasicDetails
                    {
                        Course = dt.Rows[0]["Course"].ToString(),
                        Name = Export.ToTitle(dt.Rows[0]["Student_FName"].ToString()),
                        Gender = Export.ToTitle(dt.Rows[0]["Gender"].ToString()),
                        DOB = dt.Rows[0]["DOB"].ToString(),
                        SMobile = dt.Rows[0]["Corr_Mob_Student"].ToString(),
                        FName = Export.ToTitle(dt.Rows[0]["Father_Name"].ToString()),
                        FMobile = dt.Rows[0]["Corr_Mob_Father"].ToString(),
                        FOccupation = Export.ToTitle(dt.Rows[0]["Father_Occupation"].ToString()),
                        FQualifation = Export.ToTitle(dt.Rows[0]["Father_Qualification"].ToString()),
                        MName = Export.ToTitle(dt.Rows[0]["Mother_Name"].ToString()),
                        MEmail = dt.Rows[0]["Mother_Email"].ToString(),
                        MQualifation = dt.Rows[0]["Mother_Qualification"].ToString(),
                        MOccupation = dt.Rows[0]["Mother_Occupation"].ToString(),
                        SOemail = dt.Rows[i]["SOEmail"].ToString(),
                        SPemail = dt.Rows[i]["SPEmail"].ToString(),
                        FEmail = dt.Rows[i]["Father_Email"].ToString(),
                        Adhar = dt.Rows[i]["UUIDNo"].ToString(),
                        Category = dt.Rows[i]["Category"].ToString(),
                        RollNo = Session["Student_RNO"].ToString(),
                        Other = dt.Rows[i]["Lib_Code"].ToString(),
                        FileNo = dt.Rows[i]["File_No"].ToString(),

                        CAddressL1 = Export.ToTitle(dt.Rows[i]["Corr_HNO"].ToString()),
                        CAddressL2 = Export.ToTitle(dt.Rows[i]["CADDL2"].ToString()),
                        CCountry = Export.ToTitle(dt.Rows[i]["Corr_Country"].ToString()),
                        CDistrict = Export.ToTitle(dt.Rows[i]["Corr_District"].ToString()),
                        CPin = dt.Rows[i]["Corr_Pin"].ToString(),
                        CState = Export.ToTitle(dt.Rows[i]["Corr_State"].ToString()),
                        CTehsil = dt.Rows[i]["Corr_Area"].ToString(),
                        CTelephone = dt.Rows[i]["Corr_Phno"].ToString(),

                        PAddressL1 = Export.ToTitle(dt.Rows[i]["Per_HNO"].ToString()),
                        PAddressL2 = Export.ToTitle(dt.Rows[i]["PADDL2"].ToString()),
                        PCountry = Export.ToTitle(dt.Rows[i]["Per_Country"].ToString()),
                        PDistrict = Export.ToTitle(dt.Rows[i]["Per_District"].ToString()),
                        PPin = dt.Rows[i]["Per_Pin"].ToString(),
                        PState = Export.ToTitle(dt.Rows[i]["Per_State"].ToString()),
                        PTehsil = dt.Rows[i]["Per_Area"].ToString(),
                        PTelephone = dt.Rows[i]["Per_Phno"].ToString(),

                        ECity = dt.Rows[i]["Emergency_Person_City"].ToString(),
                        EContact = dt.Rows[i]["Emergency_Person_Mbno"].ToString(),
                        EName = dt.Rows[i]["Emergency_Person_Name"].ToString(),
                        ERelation = dt.Rows[i]["Emergency_Person_Relationship"].ToString(),
                        Email = dt.Rows[i]["SOEmail"].ToString(),
                        FortigateId = fortigateId,
                        FortigatePass = fortigatePass,
                        EmailPass = emaiPass,
                        MMobile = dt.Rows[i]["MContactNo"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                string ss = "<script>console.log('" + ex.ToString() + "');</script>";
            }
            return Json(new { list = list, AbcidTxt = myAbcid }, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public ActionResult DeleteSibling(cPurpose pp)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            ExecuteMe.DeleteInsertUpdate("delete from siblings where Student_ID='" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()) + "' and TransID='" + pp.text + "'", "Student");
            return Content("");
        }
        public ActionResult MyResult()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("Exam"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult GetResultBasic()
        {

            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string rollno = "";
            ResultBasic res = new ResultBasic();
            List<DropdownTextValue> dd = new List<DropdownTextValue>();
            List<ResultGraphPercentageWise> GraphPercentage = new List<ResultGraphPercentageWise>();
            List<GraphResultSpiCpi> GraphCpi = new List<GraphResultSpiCpi>();
            if (Session["Student_RNO"] == null)
            {
                if (Session["Roll_No"] == null)
                {
                    return Redirect("/Main/Index");
                }
                else
                {
                    TempData["Roll_No"] = Session["Roll_No"].ToString();
                    rollno = Session["Roll_No"].ToString();
                    Session["Roll_No"] = null;
                }
            }
            else
            {
                TempData["Roll_No"] = Session["Student_RNO"].ToString();
                rollno = Session["Student_RNO"].ToString();
            }
            if (rollno != "")
            {
                res = details_bind(rollno);
                if (res.Message == "No")
                {
                    dd = loadSemester(rollno, res.ResultType, res.ResultMode, res.SemesterType);
                    if (res.ResultMode == "Percent")
                    {
                        try
                        {
                            List<string> sem = new List<string>();
                            List<double> per = new List<double>();
                            DataTable dt = ExecuteMe.Select("Select Semester,ROUND(Total*100/MaxMarks,2) 'Per' from percentage_based_result where University_Roll_No=" + rollno + " And Subject_Code='YP' ORDER BY SemNum", "Exam");
                            double op = 0.0;
                            int count = 0;
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                count++;
                                op += Convert.ToDouble(dt.Rows[i]["Per"].ToString());
                                sem.Add(dt.Rows[i]["Semester"].ToString());
                                per.Add(Convert.ToDouble(dt.Rows[i]["Per"].ToString()));
                            }
                            ResultGraphPercentageWise gg = new ResultGraphPercentageWise();
                            gg.semester = sem.ToArray();
                            gg.percentage = per.ToArray();
                            gg.OverAllP = Convert.ToDecimal((op / count).ToString("0.00", CultureInfo.InvariantCulture));
                            GraphPercentage.Add(gg);
                        }
                        catch (Exception cc)
                        {
                            res.Message = "Sorry ! Result Not Found";
                            string ss = cc.ToString();
                        }
                    }
                    if (res.ResultMode == "CPI")
                    {
                        try
                        {
                            List<string> sem2 = new List<string>();
                            List<double> spi2 = new List<double>();
                            List<double> cpi2 = new List<double>();
                            string query2 = "SELECT A.* from (SELECT Grade_Point 'SPI',Semester FROM result_sem_i_copy WHERE Subject_Code='SPI' AND  University_Roll_No=" + rollno + " UNION SELECT Grade_Point 'SPI',Semester FROM result_sem_ii_copy WHERE Subject_Code = 'SPI' AND University_Roll_No = " + rollno + " UNION SELECT Grade_Point 'SPI',Semester FROM result_sem_iii_copy WHERE Subject_Code = 'SPI' AND University_Roll_No = " + rollno + " UNION SELECT Grade_Point 'SPI',Semester FROM result_sem_iv_copy WHERE Subject_Code = 'SPI' AND University_Roll_No = " + rollno + ") A, gla_student_management.semsequence B where A.Semester=B.Sem ORDER BY MyOrder";
                            DataTable dtspi = ExecuteMe.Select(query2, "Exam");
                            DataTable dtcpi = ExecuteMe.Select("SELECT ROUND((CGP/CCredit),2) 'CPI',Semester FROM result_cpi WHERE University_Roll_No=" + rollno + " ORDER BY SemNum", "Exam");
                            for (int i = 0; i < dtcpi.Rows.Count; i++)
                            {
                                sem2.Add(dtcpi.Rows[i]["Semester"].ToString());
                                cpi2.Add(Convert.ToDouble(dtcpi.Rows[i]["CPI"].ToString()));
                                spi2.Add(Convert.ToDouble(dtspi.Rows[i]["SPI"].ToString()));
                            }
                            GraphResultSpiCpi spicpi = new GraphResultSpiCpi();
                            spicpi.Sem = sem2.ToArray();
                            spicpi.CPI = cpi2.ToArray();
                            spicpi.SPI = spi2.ToArray();
                            if (dtcpi.Rows.Count > 0)
                                spicpi.OverAllP = Convert.ToDouble((Convert.ToDouble(dtcpi.Rows[dtcpi.Rows.Count - 1]["CPI"].ToString()) * 10).ToString("0.00", CultureInfo.InvariantCulture));// Math.Round(Convert.ToDouble(dtcpi.Rows[dtcpi.Rows.Count-1]["CPI"].ToString())*10);
                            else
                                spicpi.OverAllP = 0;

                            GraphCpi.Add(spicpi);
                        }

                        catch (Exception cc)
                        {
                            res.Message = "Sorry ! Result Not Found";
                            string ss = cc.ToString();
                        }
                    }
                    if (res.ResultMode == "Agri")
                    {
                        try
                        {

                            List<string> sem2 = new List<string>();
                            List<double> spi2 = new List<double>();
                            List<double> cpi2 = new List<double>();
                            string query2 = "SELECT SupportValue 'SPI' FROM agri_based_result WHERE Subject_Code='SPI' AND  University_Roll_No='" + rollno + "'";
                            DataTable dtspi = ExecuteMe.Select(query2, "Exam");
                            DataTable dtcpi = ExecuteMe.Select("Select SupportValue 'CPI',Semester from agri_based_result where University_Roll_No='" + rollno + "' AND Subject_Code='CPI' ORDER BY Semester ", "Exam");
                            for (int i = 0; i < dtcpi.Rows.Count; i++)
                            {
                                sem2.Add(dtcpi.Rows[i]["Semester"].ToString());
                                cpi2.Add(Convert.ToDouble(dtcpi.Rows[i]["CPI"].ToString()));
                                spi2.Add(Convert.ToDouble(dtspi.Rows[i]["SPI"].ToString()));
                            }
                            GraphResultSpiCpi spicpi = new GraphResultSpiCpi();
                            spicpi.Sem = sem2.ToArray();
                            spicpi.CPI = cpi2.ToArray();
                            spicpi.SPI = spi2.ToArray();
                            if (dtcpi.Rows.Count > 0)
                            {
                                DataTable dtC = ExecuteMe.Select("SELECT ROUND(CGP/CCredit,2)*10 'Per'  FROM result_cpi WHERE University_Roll_No='" + rollno + "' ORDER BY SemNum DESC LIMIT 0,1 ", "Exam");
                                if (dtC.Rows.Count > 0)
                                {
                                    spicpi.OverAllP = Convert.ToDouble(dtC.Rows[0][0].ToString());// Math.Round(Convert.ToDouble
                                }
                                else
                                {
                                    spicpi.OverAllP = 0;
                                }
                            }
                            else
                                spicpi.OverAllP = 0;

                            GraphCpi.Add(spicpi);
                        }

                        catch (Exception cc)
                        {
                            res.Message = "Sorry ! Result Not Found";
                            string ss = cc.ToString();
                        }
                    }
                }
            }
            else
            {
                return Redirect("/Main/Index");
            }

            if (res.ResultType == "Year")
            {
                return Json(new { rB = res, sem = dd, graphPer = GraphPercentage, roll = Export.Encrypt(Session["Student_RNO"].ToString()) }, JsonRequestBehavior.AllowGet);
            }
            //else if (res.ResultType == "Percent")
            //{
            //    return Json(new { rB = res, sem = dd, graphPer = GraphCpi, roll = Export.Encrypt(Session["Student_RNO"].ToString()) }, JsonRequestBehavior.AllowGet);
            //}
            else
            {
                return Json(new { rB = res, sem = dd, graphPer = GraphCpi, roll = Export.Encrypt(Session["Student_RNO"].ToString()) }, JsonRequestBehavior.AllowGet);
            }
        }
        public ResultBasic details_bind(string rollno)
        {
            string IsCBCS = "N", ccd, SemesterTypeShort;
            ResultBasic res = new ResultBasic();
            res.Message = "No";
            res.Desclaimer = "▶ This is internet generated copy of result and can not be treated as original marksheet. <br/>   Original marksheets are issued by University separately.";
            res.RollNo = rollno;
            if (Export.CreditCountOrNotForRollNo(Convert.ToInt64(rollno)) == 0)
            {
                IsCBCS = "Y";
                res.Desclaimer = "▶ This is internet generated copy of result and can not be treated as original marksheet. <br/>   Original marksheets are issued by University separately.<br/>▶ This result is based on CBCS rules i.e. subjects having 'F','U' grade have not been counted in CPI calculation.</br/>▶ The student has to clear the subject(s) having `0` credit with satisfactory grade `S`.";
            }
            //try
            //{
            string query;
            query = "select A.Student_Name, A.Student_Fathers_Name,A.Students_Mothers_Name,B.Course_Name,B.Branch,A.Course_Code,B.ResultMode,B.ResultPart from student_master_exam A, gla_student_management.course B where A.University_Roll_No = '" + rollno + "' And A.Course_Code = B.Code";
            DataTable dt = ExecuteMe.Select(query, "Exam");

            SemesterTypeShort = "S";
            res.SemesterType = "Semester";


            //DataTable SemCNT = ExecuteMe.Select("Select COUNT(*) from gla_student_management.semtocourse where Course_Code=" + ccd + " And MyYearNum=1", "Student");
            //if (SemCNT.Rows.Count > 0)
            //{
            //    if (SemCNT.Rows[0][0].ToString() == "3")
            //    {
            //        SemesterTypeShort = "T";
            //        res.SemesterType = "Trimester";
            //    }
            //}



            if (dt.Rows.Count > 0)
            {
                res.Name = Export.ToTitle(dt.Rows[0][0].ToString());
                res.Fname = Export.ToTitle(dt.Rows[0][1].ToString());
                res.Mname = Export.ToTitle(dt.Rows[0][2].ToString());
                res.Course = dt.Rows[0][3].ToString();
                res.ResultMode = dt.Rows[0]["ResultMode"].ToString();
                ccd = dt.Rows[0][5].ToString();
                if (dt.Rows[0][4].ToString().Trim() == "")
                    res.Branch = "N/A";
                else
                {
                    res.Branch = dt.Rows[0][4].ToString();
                }
                if (dt.Rows[0][4].ToString() != "")
                    res.Course = dt.Rows[0][4].ToString();

                if (dt.Rows[0]["ResultPart"].ToString() == "Trimester")
                {
                    SemesterTypeShort = "T";
                    res.SemesterType = "Trimester";
                }

                res.ResultType = "Semester";
                if (dt.Rows[0]["ResultMode"].ToString().Equals("Percent"))
                {
                    res.ResultType = "Year";
                    res.SemesterType = "Year";
                }

                TempData["SemesterTypeShort"] = SemesterTypeShort;
                DataTable QChk = ExecuteMe.Select("Select * from prepfeedbacktypes where Exam='Yes'", "Student");
                if (QChk.Rows.Count <= 0)
                {
                    res.Message = "GLA University - Mathura, Roll No. : " + rollno + ", Name : " + HttpUtility.HtmlDecode(res.Name) + ", Course : " + res.Course + "" + (res.Course.Trim() != "" ? (", Branch : " + res.Course.Trim() + "") : "") + ", Result Status : Updated Soon";
                }

                {
                    DataTable dtm2 = ExecuteMe.Select("select * from result_barred_list where University_Roll_No = '" + rollno + "'", "Exam");
                    if (dtm2.Rows.Count > 0)
                    {
                        res.Message = "GLA University - Mathura, Roll No. : " + rollno + ", Name : " + HttpUtility.HtmlDecode(res.Name) + ", Course : " + res.Course + "" + (res.Course.Trim() != "" ? (", Branch : " + res.Course.Trim() + "") : "") + ", Result Status : Barred";
                    }

                    if (dt.Rows[0]["ResultMode"].ToString().Equals("Agri"))
                    {
                        res.Desclaimer = "<span style='color:Red;font-weight:bold;line-height:20px'> ▶ This is internet generated copy of result and can not be treated as original marksheet.<br/>    Original marksheets are issued by University separately.<br/>▶ This result is based on Agriculture Grading System rules i.e. subjects name having <br/>    '**' have not been counted in CPI calculation.<br/></span>▶ Subject Name ** with ` <span class='bg-warning text-white'>Yellow</span> ` background color represents `Non-Gradial Courses`.<br/>▶ Note : OGPA is calculated excluding `Grade Point` of `Fail` subjects also.";
                    }
                }
            }
            {
                res.STC = "" + SemesterTypeShort + "TC : " + res.SemesterType + " " + (IsCBCS == "N" ? "Total" : "Earned") + " Credit";
                res.SGP = "" + SemesterTypeShort + "GP : " + res.SemesterType + " Grade Point";
                res.SPI = "" + SemesterTypeShort + "PI : " + res.SemesterType + " Perfomance Index";
                res.CC = "CC : Cumulative " + (IsCBCS == "N" ? "" : "Earned") + " Credit";
                res.CGP = "CGP : Cumulative Grade Point";
                res.CPI = "CPI : Cumulative Grade Point Index ";
            }



            DataTable Comm = ExecuteMe.Select("SELECT DISTINCT ResultComment from glauexam.result_last_update where University_Roll_No=" + rollno + " And IFNULL(ResultComment,'')!=''", "Exam");
            if (Comm.Rows.Count > 0)
            {
                foreach (DataRow DR in Comm.Rows)
                {
                    res.Desclaimer += "<br/>▶ " + DR["ResultComment"].ToString();
                }
            }
            return res;
        }
        public List<DropdownTextValue> loadSemester(string rollno, string resultType, string resultMode, string SemesterType)
        {
            List<DropdownTextValue> dd = new List<DropdownTextValue>();

            DataTable dtSem = ExecuteMe.Select("SELECT DISTINCT Semester FROM student_semester_exam WHERE University_Roll_No='" + rollno + "'", "Exam");
            for (int i = 0; i < dtSem.Rows.Count; i++)
            {
                DropdownTextValue drop = new DropdownTextValue();
                string table = "student_semester_exam";
                //if (resultMode == "Agri")
                //{
                //    table = "agri_based_result";
                //}
                //if (resultMode == "Percent")
                //{
                //    table = "percentage_based_result";
                //}
                //if (resultMode == "CPI")
                //{
                //    table = Export.GetResultTableName(dtSem.Rows[i]["Semester"].ToString());                    
                //}
                DataTable dtD = ExecuteMe.Select("SELECT DISTINCT MAX(`Session`) Session FROM " + table + " WHERE Semester = '" + dtSem.Rows[i]["Semester"].ToString() + "' and University_Roll_No='" + rollno + "'", "Exam");
                if (dtD.Rows.Count > 0)
                {
                    drop.Text = SemesterType + " -" + dtSem.Rows[i]["Semester"].ToString() + " ( " + dtD.Rows[0][0].ToString() + " )";
                    drop.Value = dtSem.Rows[i]["Semester"].ToString() + "#" + dtD.Rows[0][0].ToString() + "#" + resultType + "#" + resultMode + "#" + SemesterType;
                    dd.Add(drop);
                }

            }
            //DataTable dt = ExecuteMe.Select("SELECT CAST(CONCAT('Semester - ',Semester,' ( ',`Session`,' )') AS CHAR) AS Semester,CAST(CONCAT(Semester,'#',`Session`,'#','"+resultType+"') AS CHAR) 'Value' FROM student_semester_exam WHERE University_Roll_No='"+rollno+"'", "Exam");
            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    dd.Add(new DropdownTextValue {
            //        Text=dt.Rows[i]["Semester"].ToString(),
            //        Value= dt.Rows[i]["Value"].ToString(),
            //    });
            //}
            return dd;
        }

        [HttpPost]
        public ActionResult GetResultSemWise(cPurpose pp)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            string[] str = pp.text.Split('#');
            //string stype = TempData.Peek("SemesterTypeShort").ToString();
            //string tbl = Export.GetResultTableName(str[0]);

            //DataTable Detain = ExecuteMe.Select("Select DISTINCT SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',2),'#',-1) 'Semester',SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',3),'#',-1) 'Subject',`Session` from marks_end_term where University_Roll_No='" + Session["Student_RNO"] + "' And Marks='DT'  And SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',2),'#',-1)='" + str[0] + "' UNION Select DISTINCT SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',2),'#',-1) 'Semester',SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',3),'#',-1) 'Subject',`Session` from marks_practical where University_Roll_No='" + Session["Student_RNO"] + "' And Marks='DT'  And SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',2),'#',-1)='" + str[0] + "'", "Exam");
            if (str[3].Equals("CPI"))
            {
                List<GetResultSemWise> list = GetResultSememsterWise(Session["Student_RNO"].ToString(), pp.text) as List<GetResultSemWise>;
                //DataTable dt = ExecuteMe.Select("SELECT A.Subject_Code,A.Grade_Point,A.Grade,B.Credit,B.Subject_Name FROM " + tbl + " A,subject_master_final B WHERE A.Subject_Code=B.Subject_Code AND A.University_Roll_No='" + Session["Student_RNO"].ToString() + "' AND A.Semester='" + str[0] + "'", "Exam");
                //DataTable dt2 = ExecuteMe.Select("SELECT CCredit,CGP,ROUND(CGP/CCredit,2) 'CPI' FROM result_cpi WHERE University_Roll_No='" + TempData.Peek("Roll_No").ToString() + "' AND Semester='" + str[0] + "'", "Exam");
                //DataTable dt3 = ExecuteMe.Select("SELECT * FROM " + tbl + " WHERE University_Roll_No='" + Session["Student_RNO"].ToString() + "'  AND Subject_Code IN ('TGP','SPI')", "Exam");
                //DataRow[] dr = dt3.Select("Subject_Code='TGP' and Semester='" + str[0] + "'");
                //DataRow[] dr2 = dt3.Select("Subject_Code='SPI' and Semester='" + str[0] + "'");
                //for (int i = 0; i < dt.Rows.Count; i++)
                //{

                //    list.Add(new GetResultSemWise {
                //        SuCode = dt.Rows[i]["Subject_Code"].ToString(),
                //        SuName = dt.Rows[i]["Subject_Name"].ToString(),
                //        Grade = dt.Rows[i]["Grade"].ToString(),
                //        GP = Convert.ToInt32(dt.Rows[i]["Grade_Point"].ToString()),
                //        Credit = Convert.ToInt32(dt.Rows[i]["Credit"].ToString()),
                //        CC = dt2.Rows[0]["CCredit"].ToString(),
                //        CGP = dt2.Rows[0]["CGP"].ToString(),
                //        CPI = dt2.Rows[0]["CPI"].ToString(),
                //        STCtxt = stype + "TC",
                //        SGPtxt = stype + "GP",
                //        SPItxt = stype + "PI",
                //        ResultType = "Semester",
                //        STC = dr[0]["Grade"].ToString(),
                //        SGP = dr[0]["Grade_Point"].ToString(),
                //        SPI = dr2[0]["Grade_Point"].ToString(),
                //    });
                //}
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            if (str[3].Equals("Percent"))
            {
                //string sem =(str[0]=="I" || str[0] == "II") ?"I": (str[0] == "III" || str[0] == "IV" )? "I','II": (str[0] == "V" || str[0] == "VI") ?"I','II','III": (str[0] == "VII" || str[0] == "VIII") ?"I','II','III','IV": "";
                //string sem = (str[0] == "I") ? "I" : (str[0] == "II") ? "I','II" : (str[0] == "III") ? "I','II','III" : (str[0] == "IV") ? "I','II','III','IV" : "";
                List<YearWiseResult> list = GetResultSememsterWise(Session["Student_RNO"].ToString(), pp.text) as List<YearWiseResult>;
                //List<int> max = new List<int>();
                //List<int> obt = new List<int>();
                //DataTable dt2 = ExecuteMe.Select("SELECT MaxMarks,Total,Semester FROM percentage_based_result WHERE University_Roll_No=" + TempData.Peek("Roll_No").ToString() + " AND Semester IN('" + sem + "') AND Subject_Code='YP' ORDER BY Semester ", "Exam");
                //for (int i = 0; i < dt2.Rows.Count; i++)
                //{
                //    max.Add(Convert.ToInt32(dt2.Rows[i]["MaxMarks"].ToString()));
                //    obt.Add(Convert.ToInt32(dt2.Rows[i]["Total"].ToString()));
                //}
                //DataTable dt = ExecuteMe.Select("Select DISTINCT A.Subject_Code 'Code',B.Subject_Name 'Name',MaxMarks as 'Max',A.MinMarks as 'Min',Internal as 'Int.',External as 'Ext.',CAST(if(Total>=75,CONCAT(CAST(Total as CHAR),''),Total) as CHAR) as 'Obt.',if(Total>=A.MinMarks,'P','F') as 'Rmk.',A.Session from percentage_based_result A, subject_master_final B where A.Subject_Code=B.Subject_Code And A.University_Roll_No='" + TempData.Peek("Roll_No").ToString() + "' And A.Semester='" + str[0] + "' ORDER BY B.Type desc,A.Subject_Code", "Exam");
                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    list.Add(new YearWiseResult {
                //        SuCode = dt.Rows[i]["Code"].ToString(),
                //        SuName = dt.Rows[i]["Name"].ToString(),
                //        Max = dt.Rows[i]["Max"].ToString(),
                //        Min = dt.Rows[i]["Min"].ToString(),
                //        Int = dt.Rows[i]["Int."].ToString(),
                //        Ext = dt.Rows[i]["Ext."].ToString(),
                //        Obt = dt.Rows[i]["Obt."].ToString(),
                //        Remark = dt.Rows[i]["Rmk."].ToString(),
                //        ResultType = "Year",
                //        MaxA = max.ToArray(),
                //        ObtA = obt.ToArray(),
                //    });
                //}
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            if (str[3].Equals("Agri"))
            {

                List<GetResultSemWise> list = GetResultSememsterWise(Session["Student_RNO"].ToString(), pp.text) as List<GetResultSemWise>;

                //DataTable dt = ExecuteMe.Select("SELECT A.Subject_Code,A.Grade_Point,A.Grade,B.Credit,B.Subject_Name,A.Countable,A.Session,A.GpPrintInResult FROM agri_based_result A,subject_master_final B WHERE A.Subject_Code=B.Subject_Code AND A.University_Roll_No='" + Session["Student_RNO"].ToString() + "' AND A.Semester='" + str[0] + "'", "Exam");
                //DataTable dt2 = ExecuteMe.Select("SELECT Grade 'CCR',Grade_Point 'CGP',SupportValue 'CPI' FROM agri_based_result where University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Subject_Code='CPI' AND Semester='" + str[0] + "'", "Exam");
                //DataTable dt3 = ExecuteMe.Select("SELECT Grade 'SCC',Grade_Point 'SCP',SupportValue 'GPA' FROM agri_based_result where University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Subject_Code='SPI' AND Semester='" + str[0] + "'", "Exam");
                //DataTable dt4 = ExecuteMe.Select("SELECT `Status` 'OGPA' FROM agri_based_result where University_Roll_No='" + Session["Student_RNO"].ToString() + "' And Subject_Code='OCPI' AND Semester='" + str[0] + "'", "Exam");
                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    string grade = dt.Rows[i]["Grade"].ToString() != "F" ? "Pass" : "Fail";

                //    if (grade== "Fail" && Detain.Rows.Count > 0 && Detain.Select("Subject='" + dt.Rows[i]["Subject_Code"].ToString() + "' And `Session`='" + dt.Rows[i]["Session"].ToString() + "'").Length > 0)
                //    {
                //        grade = "Fail*";
                //    }
                //    list.Add(new GetResultSemWise
                //    {
                //        SuCode = dt.Rows[i]["Subject_Code"].ToString(),
                //        SuName = Export.ToTitle(dt.Rows[i]["Subject_Name"].ToString()) + (dt.Rows[i]["Countable"].ToString() != "1" ? " **" : ""),
                //        Grade = grade,
                //        GP = Convert.ToDouble(dt.Rows[i]["Grade_Point"].ToString()),
                //        Credit = Convert.ToInt32(dt.Rows[i]["Credit"].ToString()),
                //        GpPrintInResult = Convert.ToInt32(dt.Rows[i]["GpPrintInResult"].ToString()),
                //        CC = dt2.Rows[0]["CCR"].ToString(),
                //        CGP = dt2.Rows[0]["CGP"].ToString(),
                //        CPI = dt2.Rows[0]["CPI"].ToString(),
                //        STCtxt = dt3.Rows[0]["SCC"].ToString(),
                //        SGPtxt = dt3.Rows[0]["SCP"].ToString(),
                //        SPItxt = dt3.Rows[0]["GPA"].ToString(),
                //        OGPA = dt4.Rows[0]["OGPA"].ToString(),
                //        ResultType = "Semester",
                //    });
                //}

                return Json(list, JsonRequestBehavior.AllowGet);
            }
            return Content("");
        }

        public object GetResultSememsterWise(string rollNumber, string value)
        {
            string[] str = value.Split('#');
            string tbl = Export.GetResultTableName(str[0]);
            string stype = str[4].Substring(0, 1);

            if (str[3].Equals("CPI"))
            {
                List<GetResultSemWise> list = new List<Models.GetResultSemWise>();
                DataTable dt = ExecuteMe.Select("SELECT A.Subject_Code,A.Grade_Point,A.Grade,B.Credit,B.Subject_Name FROM " + tbl + " A,subject_master_final B WHERE A.Subject_Code=B.Subject_Code AND A.University_Roll_No='" + rollNumber + "' AND A.Semester='" + str[0] + "'", "Exam");
                DataTable dt2 = ExecuteMe.Select("SELECT CCredit,CGP,ROUND(CGP/CCredit,2) 'CPI' FROM result_cpi WHERE University_Roll_No='" + rollNumber + "' AND Semester='" + str[0] + "'", "Exam");
                DataTable dt3 = ExecuteMe.Select("SELECT * FROM " + tbl + " WHERE University_Roll_No='" + rollNumber + "'  AND Subject_Code IN ('TGP','SPI')", "Exam");
                DataRow[] dr = dt3.Select("Subject_Code='TGP' and Semester='" + str[0] + "'");
                DataRow[] dr2 = dt3.Select("Subject_Code='SPI' and Semester='" + str[0] + "'");
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    list.Add(new GetResultSemWise
                    {
                        SuCode = dt.Rows[i]["Subject_Code"].ToString(),
                        SuName = dt.Rows[i]["Subject_Name"].ToString(),
                        Grade = dt.Rows[i]["Grade"].ToString(),
                        GP = Convert.ToInt32(dt.Rows[i]["Grade_Point"].ToString()),
                        Credit = Convert.ToInt32(dt.Rows[i]["Credit"].ToString()),
                        CC = dt2.Rows[0]["CCredit"].ToString(),
                        CGP = dt2.Rows[0]["CGP"].ToString(),
                        CPI = dt2.Rows[0]["CPI"].ToString(),
                        STCtxt = stype + "TC",
                        SGPtxt = stype + "GP",
                        SPItxt = stype + "PI",
                        ResultType = "Semester",
                        STC = dr[0]["Grade"].ToString(),
                        SGP = dr[0]["Grade_Point"].ToString(),
                        SPI = dr2[0]["Grade_Point"].ToString(),
                    });
                }

                return list;
            }
            else if (str[3].Equals("Percent"))
            {
                string sem = (str[0] == "I") ? "I" : (str[0] == "II") ? "I','II" : (str[0] == "III") ? "I','II','III" : (str[0] == "IV") ? "I','II','III','IV" : "";
                List<YearWiseResult> list = new List<YearWiseResult>();
                List<int> max = new List<int>();
                List<int> obt = new List<int>();
                DataTable dt2 = ExecuteMe.Select("SELECT MaxMarks,Total,Semester FROM percentage_based_result WHERE University_Roll_No=" + rollNumber + " AND Semester IN('" + sem + "') AND Subject_Code='YP' ORDER BY Semester ", "Exam");
                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    max.Add(Convert.ToInt32(dt2.Rows[i]["MaxMarks"].ToString()));
                    obt.Add(Convert.ToInt32(dt2.Rows[i]["Total"].ToString()));
                }
                DataTable dt = ExecuteMe.Select("Select DISTINCT A.Subject_Code 'Code',B.Subject_Name 'Name',MaxMarks as 'Max',A.MinMarks as 'Min',Internal as 'Int.',External as 'Ext.',CAST(if(Total>=75,CONCAT(CAST(Total as CHAR),''),Total) as CHAR) as 'Obt.',if(Total>=A.MinMarks,'P','F') as 'Rmk.',A.Session from percentage_based_result A, subject_master_final B where A.Subject_Code=B.Subject_Code And A.University_Roll_No='" + rollNumber + "' And A.Semester='" + str[0] + "' ORDER BY B.Type desc,A.Subject_Code", "Exam");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new YearWiseResult
                    {
                        SuCode = dt.Rows[i]["Code"].ToString(),
                        SuName = dt.Rows[i]["Name"].ToString(),
                        Max = dt.Rows[i]["Max"].ToString(),
                        Min = dt.Rows[i]["Min"].ToString(),
                        Int = dt.Rows[i]["Int."].ToString(),
                        Ext = dt.Rows[i]["Ext."].ToString(),
                        Obt = dt.Rows[i]["Obt."].ToString(),
                        Remark = dt.Rows[i]["Rmk."].ToString(),
                        ResultType = "Year",
                        MaxA = max.ToArray(),
                        ObtA = obt.ToArray(),
                    });
                }

                return list;
            }
            else// (resultype.Equals("Agri"))
            {
                DataTable Detain = ExecuteMe.Select("Select DISTINCT SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',2),'#',-1) 'Semester',SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',3),'#',-1) 'Subject',`Session` from marks_end_term where University_Roll_No='" + rollNumber + "' And Marks='DT'  And SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',2),'#',-1)='" + str[0] + "' UNION Select DISTINCT SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',2),'#',-1) 'Semester',SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',3),'#',-1) 'Subject',`Session` from marks_practical where University_Roll_No='" + rollNumber + "' And Marks='DT'  And SUBSTRING_INDEX(SUBSTRING_INDEX(Register_ID,'#',2),'#',-1)='" + str[0] + "'", "Exam");

                List<GetResultSemWise> list = new List<Models.GetResultSemWise>();
                DataTable dt = ExecuteMe.Select("SELECT A.Subject_Code,A.Grade_Point,A.Grade,B.Credit,B.Subject_Name,A.Countable,A.Session,A.GpPrintInResult FROM agri_based_result A,subject_master_final B WHERE A.Subject_Code=B.Subject_Code AND A.University_Roll_No='" + rollNumber + "' AND A.Semester='" + str[0] + "'", "Exam");
                DataTable dt2 = ExecuteMe.Select("SELECT Grade 'CCR',Grade_Point 'CGP',SupportValue 'CPI' FROM agri_based_result where University_Roll_No='" + rollNumber + "' And Subject_Code='CPI' AND Semester='" + str[0] + "'", "Exam");
                DataTable dt3 = ExecuteMe.Select("SELECT Grade 'SCC',Grade_Point 'SCP',SupportValue 'GPA' FROM agri_based_result where University_Roll_No='" + rollNumber + "' And Subject_Code='SPI' AND Semester='" + str[0] + "'", "Exam");
                DataTable dt4 = ExecuteMe.Select("SELECT `Status` 'OGPA' FROM agri_based_result where University_Roll_No='" + rollNumber + "' And Subject_Code='OCPI' AND Semester='" + str[0] + "'", "Exam");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string grade = dt.Rows[i]["Grade"].ToString() != "F" ? "Pass" : "Fail";

                    if (grade == "Fail" && Detain.Rows.Count > 0 && Detain.Select("Subject='" + dt.Rows[i]["Subject_Code"].ToString() + "' And `Session`='" + dt.Rows[i]["Session"].ToString() + "'").Length > 0)
                    {
                        grade = "Fail*";
                    }
                    list.Add(new GetResultSemWise
                    {
                        SuCode = dt.Rows[i]["Subject_Code"].ToString(),
                        SuName = Export.ToTitle(dt.Rows[i]["Subject_Name"].ToString()) + (dt.Rows[i]["Countable"].ToString() != "1" ? " **" : ""),
                        Grade = grade,
                        GP = Convert.ToDouble(dt.Rows[i]["Grade_Point"].ToString()),
                        Credit = Convert.ToInt32(dt.Rows[i]["Credit"].ToString()),
                        GpPrintInResult = Convert.ToInt32(dt.Rows[i]["GpPrintInResult"].ToString()),
                        CC = dt2.Rows[0]["CCR"].ToString(),
                        CGP = dt2.Rows[0]["CGP"].ToString(),
                        CPI = dt2.Rows[0]["CPI"].ToString(),
                        STCtxt = dt3.Rows[0]["SCC"].ToString(),
                        SGPtxt = dt3.Rows[0]["SCP"].ToString(),
                        SPItxt = dt3.Rows[0]["GPA"].ToString(),
                        OGPA = dt4.Rows[0]["OGPA"].ToString(),
                        ResultType = "Semester",
                    });
                }

                return list;
            }
        }

        public ActionResult OddSemResult()
        {
            //return Redirect("/MyAccount/Lock");

            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("Exam"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public JsonResult GetOddSemResult()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("SELECT `Subject`,ObtGrade,B.Subject_Name,Sem FROM `result_projected_grade` A,subject_master_final B WHERE A.`Subject`=B.Subject_Code AND RollNo='" + Session["Student_RNO"] + "' ORDER BY Subject_Name ", "Exam");
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    Code = item["Subject"],
                    Grade = item["ObtGrade"],
                    Name = item["Subject_Name"],
                    Sem = item["Sem"],
                });
            }

            return Json(list, JsonRequestBehavior.DenyGet);
        }
        public ActionResult My_Resume()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("CreateResume"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult LoadResumeDetails(DropdownTextValue dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            ResumeDetails rd = new ResumeDetails();
            string rgno = Session["Student_ID"].ToString();
            {
                string query = "select * from student_resume_details where Student_ID = '" + rgno + "'";
                DataTable dt = ExecuteMe.Select(query, "Student");
                if (dd.Text == "Updated")
                {
                    if (dt.Rows.Count > 0)
                    {
                        rd = load_report_From_Resume_Database();
                    }
                    else
                    {
                        rd = load_report(dd.Text);
                    }
                }
                else
                {
                    rd = load_report(dd.Text);
                }
            }

            List<ResumeDetails> rr = new List<ResumeDetails>();
            rr.Add(rd);
            return Json(rr, JsonRequestBehavior.AllowGet);
        }
        protected ResumeDetails load_report(string type)
        {

            ResumeDetails rd = new ResumeDetails();
            string rgno = Session["Student_ID"].ToString();
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;

            rd.Marital = "Single";
            string query;
            {
                query = "SELECT A.*,B.MyCPI*10 'CPI',B.Course 'crs' FROM student_master A,registrations B WHERE A.Student_ID=B.ID AND A.Student_ID = '" + rgno + "'";
                DataTable dt = ExecuteMe.Select(query, "Student");

                query = "select Tag from course A,student_semester B where B.Student_ID = '" + rgno + "' And A.Code=B.Course_Code";
                //DataTable dtc = ExecuteMe.Select(query,"Student");
                //Label1.Text = dtc.Rows[0][0].ToString();
                string[] str = Session["Details"].ToString().Split('#');
                DataTable dtQ = ExecuteMe.Select("SELECT MinQual FROM course WHERE `Code`='" + str[3] + "'", "Student");
                rd.PursuingQualifation = dtQ.Rows[0][0].ToString();
                int minQ = Convert.ToInt32(dtQ.Rows[0][0].ToString());
                rd.Name = dt.Rows[0][5].ToString();
                if (dt.Rows[0][6].ToString().Trim() != "")
                    rd.Name = rd.Name + " " + dt.Rows[0][6].ToString();

                if (dt.Rows[0][7].ToString().Trim() != "")
                    rd.Name = rd.Name + " " + dt.Rows[0][7].ToString();
                rd.Name = textInfo.ToTitleCase(rd.Name.ToLower());
                rd.Sex = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[0][8].ToString().ToLower());


                if (dt.Rows[0][9].ToString().Trim().Length > 0)
                {
                    DateTime DatePicker1 = Convert.ToDateTime(dt.Rows[0][9].ToString());
                    string y = DatePicker1.Year.ToString(), m = DatePicker1.Month.ToString(), d = DatePicker1.Day.ToString();
                    if (m.Length == 1) m.PadLeft(2, '0');
                    if (d.Length == 1) d.PadLeft(2, '0');
                    rd.DOB = m + "/" + d + "/" + y;
                }
                rd.CPI = 0.00;
                if (dt.Rows[0]["CPI"].ToString() != "")
                {
                    rd.CPI = Convert.ToDouble(dt.Rows[0]["CPI"].ToString());
                }
                rd.ShowResume = "No";
                rd.Course = dt.Rows[0]["crs"].ToString();
                rd.FName = textInfo.ToTitleCase(dt.Rows[0][12].ToString());
                rd.Address = dt.Rows[0][28].ToString();

                rd.ContactNo = dt.Rows[0][26].ToString();
                rd.ResContactNo = dt.Rows[0][27].ToString();
                rd.Email = dt.Rows[0][11].ToString();

                rd.BoardTenth = dt.Rows[0][41].ToString();
                rd.PerTenth = dt.Rows[0][46].ToString();
                rd.SchoolTenth = dt.Rows[0]["High_School"].ToString();

                rd.BoardTwelev = dt.Rows[0][48].ToString();
                rd.PerTwelev = dt.Rows[0][53].ToString();
                rd.SchoolTwelev = dt.Rows[0]["Inter_School"].ToString();

                rd.BoardGra = dt.Rows[0][55].ToString();
                rd.PerGra = dt.Rows[0][60].ToString();
                rd.SchoolGra = dt.Rows[0]["Grad_School"].ToString();

                rd.BoardPGra = dt.Rows[0][62].ToString();
                rd.PerPGra = dt.Rows[0][67].ToString();
                rd.SchoolPGra = dt.Rows[0]["PG_School"].ToString();
                if (minQ == 1)
                {
                    rd.BoardTwelev = "GLA UNIVERSITY";
                    rd.SchoolTwelev = "GLA UNIVERSITY";
                    rd.PerTwelev = dt.Rows[0]["CPI"].ToString();
                }
                if (minQ == 2)
                {
                    rd.BoardGra = "GLA UNIVERSITY";
                    rd.SchoolGra = "GLA UNIVERSITY";
                    rd.PerGra = dt.Rows[0]["CPI"].ToString();
                }
                if (minQ == 3)
                {
                    rd.BoardPGra = "GLA UNIVERSITY";
                    rd.SchoolPGra = "GLA UNIVERSITY";
                    rd.PerPGra = dt.Rows[0]["CPI"].ToString();
                }
                rd.PhotoSt = "No";
                rd.ResumeSt = "No";
                rd.TraningCertoficateSt = "No";
                /*if (dt.Rows[0][79].ToString().Trim() != "")
                {
                    BindImage(dt.Rows[0][79].ToString().Trim());
                }*/

                string qq = "select University_Roll_No from glauexam.student_master_exam where Student_ID = '" + rgno + "'";
                DataTable dtex1 = ExecuteMe.Select(qq, "Student");
                if (dtex1.Rows.Count > 0)
                {
                    string EncryptRollNo = Export.GenerateEncrypterFileName(dtex1.Rows[0][0].ToString());
                    if (type == "Refill")
                    {

                        query = "SELECT * FROM student_resume_details WHERE Student_ID = '" + Session["Student_ID"] + "'";
                        DataTable dtR = ExecuteMe.Select(query, "Student");
                        rd.SubjectInterest = dtR.Rows[0][24].ToString().Replace("<br>", "\n");
                        rd.TechnicalLenguage = dtR.Rows[0][25].ToString().Replace("<br>", "\n");
                        rd.Achivment = dtR.Rows[0][26].ToString().Replace("<br>", "\n");
                        rd.ProjectUnderTaken = dtR.Rows[0][27].ToString().Replace("<br>", "\n");
                        rd.SEminal = dtR.Rows[0][28].ToString().Replace("<br>", "\n");
                        rd.TraningTitle = dtR.Rows[0][30].ToString().Replace("<br>", "\n");

                        if (dtR.Rows[0][31].ToString().Trim() == "No")
                        {
                            rd.TraningCertoficateSt = "No";
                        }
                        else
                        {
                            rd.TraningCertoficateSt = "Yes";
                        }
                    }
                    rd.RollNo = dtex1.Rows[0][0].ToString();
                    TempData["UnivRno"] = dtex1.Rows[0][0].ToString();

                    string baseurl = "glau.com:8080";
                    DataTable baseurltab = Session["Base"] as DataTable;
                    DataRow[] DR = baseurltab.Select("Tag = 'BaseUrlExam'");
                    if (DR.Length > 0)
                    {
                        baseurl = DR[0][1].ToString();
                    }

                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create("" + baseurl + "//Exam_Photos/" + dtex1.Rows[0][0].ToString() + ".jpg");
                    try
                    {
                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        if (response != null)
                        {

                            if (System.IO.Directory.Exists(Export.GetParentOfRoot() + ("//Students//Resumes//Photographs")) == false) System.IO.Directory.CreateDirectory(Export.GetParentOfRoot() + ("//Students//Resumes//Photographs"));
                            WebClient webClient = new WebClient();
                            if (System.IO.File.Exists(Export.GetParentOfRoot() + ("//Students//Resumes//Photographs/") + "/" + EncryptRollNo + ".jpg"))
                            {
                                System.IO.File.Delete(Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + EncryptRollNo + ".jpg");
                            }
                            webClient.DownloadFile("" + baseurl + "//Exam_Photos/" + dtex1.Rows[0][0].ToString() + ".jpg", Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + EncryptRollNo + ".jpg");
                            TempData["Photo"] = "" + baseurl + "//Exam_Photos/" + dtex1.Rows[0][0].ToString() + ".jpg";
                            rd.PhotoSt = "Yes";
                        }
                        else
                        {
                            rd.PhotoSt = "No";
                            if (System.IO.File.Exists(Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + EncryptRollNo + ".jpg") == false)
                            {
                                System.IO.File.Copy(Server.MapPath("/assets/images") + @"/" + "NoPhoto.png", Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + EncryptRollNo + ".jpg");
                            }
                        }
                    }
                    catch
                    {
                        rd.PhotoSt = "No";
                        if (System.IO.File.Exists(Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + EncryptRollNo + ".jpg") == false)
                        {
                            System.IO.File.Copy(Server.MapPath("/assets/images") + @"/" + "NoPhoto.png", Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + EncryptRollNo + ".jpg");
                        }
                    }
                }
            }
            return rd;
        }
        protected ResumeDetails load_report_From_Resume_Database()
        {

            string rgno = Session["Student_ID"].ToString();
            ResumeDetails rd = new ResumeDetails();
            rd.PhotoSt = "No";
            rd.ResumeSt = "No";
            rd.TraningCertoficateSt = "No";
            rd.Marital = "Single";
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            string query;
            {
                query = "SELECT * FROM student_resume_details WHERE Student_ID = '" + rgno + "'";
                DataTable dt = ExecuteMe.Select(query, "Student");

                string[] str = Session["Details"].ToString().Split('#');
                DataTable dtQ = ExecuteMe.Select("SELECT MinQual FROM course WHERE `Code`='" + str[3] + "'", "Student");
                rd.PursuingQualifation = dtQ.Rows[0][0].ToString();
                int minQ = Convert.ToInt32(dtQ.Rows[0][0].ToString());

                TempData["Traning"] = dt.Rows[0]["Certificate_Status"].ToString();
                rd.TraningCertoficatePath = "";
                DataTable dt31 = Session["Base"] as DataTable;
                DataRow[] DRS = dt31.Select("Tag='Student Upload'");
                if (dt.Rows[0]["Certificate_Status"].ToString().Equals("Yes"))
                {
                    rd.TraningCertoficateSt = "Yes";
                    if (DRS.Length > 0)
                    {
                        rd.TraningCertoficatePath = DRS[0]["Site"] + "Certificates/" + Export.GenerateEncrypterFileName(Session["Student_RNO"].ToString()) + ".pdf";
                    }
                }
                rd.ShowResume = "Yes";
                if (DRS.Length > 0)
                {
                    rd.ResumeStSrc = DRS[0]["Site"] + "Resumes/" + Export.GenerateEncrypterFileName(Session["Student_RNO"].ToString()) + ".pdf";
                    rd.PhotoStSrc = Session["Student_Photo"].ToString();
                }
                rd.RollNo = dt.Rows[0][1].ToString();
                rd.Name = dt.Rows[0][3].ToString();
                rd.Name = textInfo.ToTitleCase(rd.Name.ToLower());

                rd.FName = textInfo.ToTitleCase(dt.Rows[0][4].ToString().ToLower());
                if (dt.Rows[0][5].ToString().Trim().Length > 0)
                {
                    DateTime DatePicker1 = Convert.ToDateTime(dt.Rows[0][5].ToString());
                    string y = DatePicker1.Year.ToString(), m = DatePicker1.Month.ToString(), d = DatePicker1.Day.ToString();
                    if (m.Length == 1) m.PadLeft(2, '0');
                    if (d.Length == 1) d.PadLeft(2, '0');
                    rd.DOB = m + "/" + d + "/" + y;
                }
                rd.Sex = textInfo.ToTitleCase(dt.Rows[0][6].ToString().ToLower());
                rd.Marital = textInfo.ToTitleCase(dt.Rows[0][7].ToString().ToLower());
                //rd.PursuingQualifation = dt.Rows[0][29].ToString();

                rd.Course = dt.Rows[0]["Course"].ToString();
                rd.Email = dt.Rows[0][8].ToString();
                rd.ContactNo = dt.Rows[0][9].ToString();
                rd.ResContactNo = dt.Rows[0][10].ToString();
                rd.Address = dt.Rows[0][11].ToString().Replace("<BR>", "\n");

                rd.BoardTenth = dt.Rows[0][12].ToString();
                rd.SchoolTenth = textInfo.ToTitleCase(dt.Rows[0][13].ToString());
                rd.PerTenth = dt.Rows[0][14].ToString();

                rd.BoardTwelev = dt.Rows[0][15].ToString();
                rd.SchoolTwelev = textInfo.ToTitleCase(dt.Rows[0][16].ToString());
                rd.PerTwelev = dt.Rows[0][17].ToString();

                rd.BoardGra = dt.Rows[0][18].ToString();
                rd.SchoolGra = textInfo.ToTitleCase(dt.Rows[0][19].ToString());
                rd.PerGra = dt.Rows[0][20].ToString();

                rd.BoardPGra = dt.Rows[0][21].ToString();
                rd.SchoolGra = textInfo.ToTitleCase(dt.Rows[0][22].ToString());
                rd.PerPGra = dt.Rows[0][23].ToString();


                string CurPer = "0.00";
                DataTable DD = ExecuteMe.Select("Select Cur from gla_student_management.placementtracker where StudentID=" + rgno, "Student");
                if (DD.Rows.Count > 0)
                {
                    CurPer = DD.Rows[0][0].ToString();
                }
                if (minQ == 1)
                {
                    rd.BoardTwelev = "GLA UNIVERSITY";
                    rd.SchoolTwelev = "GLA UNIVERSITY";
                    rd.PerTwelev = CurPer;
                }
                if (minQ == 2)
                {
                    rd.BoardGra = "GLA UNIVERSITY";
                    rd.SchoolGra = "GLA UNIVERSITY";
                    rd.PerGra = CurPer;
                }
                if (minQ == 3)
                {
                    rd.BoardPGra = "GLA UNIVERSITY";
                    rd.SchoolPGra = "GLA UNIVERSITY";
                    rd.PerPGra = CurPer;
                }
                rd.SubjectInterest = dt.Rows[0][24].ToString().Replace("<br>", "\n");
                rd.TechnicalLenguage = dt.Rows[0][25].ToString().Replace("<br>", "\n");
                rd.Achivment = dt.Rows[0][26].ToString().Replace("<br>", "\n");
                rd.ProjectUnderTaken = dt.Rows[0][27].ToString().Replace("<br>", "\n");
                rd.SEminal = dt.Rows[0][28].ToString().Replace("<br>", "\n");
                rd.TraningTitle = dt.Rows[0][30].ToString().Replace("<br>", "\n");

                if (dt.Rows[0][31].ToString().Trim() == "No")
                {
                    rd.TraningCertoficateSt = "No";
                }
                else
                {
                    rd.TraningCertoficateSt = "Yes";
                }
                string baseurl = "glau.com:8080";
                DataTable baseurltab = Session["Base"] as DataTable;
                DataRow[] DR = baseurltab.Select("Tag = 'BaseUrlExam'");
                if (DR.Length > 0)
                {
                    baseurl = DR[0][1].ToString();
                }

                if (dt.Rows[0][1].ToString() != "")
                {
                    TempData["UnivRno"] = dt.Rows[0][1].ToString();
                    string encryptUniversityRoll = Export.GenerateEncrypterFileName(dt.Rows[0][1].ToString());
                    if (System.IO.File.Exists(Export.GetParentOfRoot() + ("\\Students\\Resumes\\Photographs\\" + encryptUniversityRoll + ".jpg")) == true)
                    {
                        {
                            TempData["Photo"] = "" + baseurl + "//Exam_Photos/" + dt.Rows[0][1].ToString() + ".jpg";
                            //rd.PhotoStSrc = "" + baseurl + "//Exam_Photos/" + dt.Rows[0][1].ToString() + ".jpg";
                            rd.PhotoSt = "Yes";
                        }
                    }
                    else
                    {
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create("" + baseurl + "//Exam_Photos/" + dt.Rows[0][1].ToString() + ".jpg");
                        try
                        {
                            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                            if (response != null)
                            {
                                if (System.IO.Directory.Exists(Export.GetParentOfRoot() + ("//Students//Resumes//Photographs")) == false) System.IO.Directory.CreateDirectory(Export.GetParentOfRoot() + ("//Students//Resumes//Photographs"));
                                WebClient webClient = new WebClient();
                                if (System.IO.File.Exists(Export.GetParentOfRoot() + ("//Students//Resumes//Photographs/") + "/" + encryptUniversityRoll + ".jpg"))
                                {
                                    System.IO.File.Delete(Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + encryptUniversityRoll + ".jpg");
                                }
                                webClient.DownloadFile("" + baseurl + "//Exam_Photos/" + dt.Rows[0][1].ToString() + ".jpg", Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + encryptUniversityRoll + ".jpg");
                                TempData["Photo"] = "" + baseurl + "//Exam_Photos/" + dt.Rows[0][1].ToString() + ".jpg";
                                rd.PhotoSt = "Yes";
                            }
                            else
                            {
                                rd.PhotoSt = "No";
                                if (System.IO.File.Exists(Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + encryptUniversityRoll + ".jpg") == false)
                                {
                                    System.IO.File.Copy(Server.MapPath("/assets/images") + @"/" + "NoPhoto.png", Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + encryptUniversityRoll + ".jpg");
                                }
                            }
                        }
                        catch
                        {
                            rd.PhotoSt = "No";
                            if (System.IO.File.Exists(Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + encryptUniversityRoll + ".jpg") == false)
                            {
                                System.IO.File.Copy(Server.MapPath("/assets/images") + @"/" + "NoPhoto.png", Export.GetParentOfRoot() + ("//Students/Resumes/Photographs/") + "/" + encryptUniversityRoll + ".jpg");
                            }
                        }
                    }
                }
                if (System.IO.File.Exists(Export.GetParentOfRoot() + ("\\Students\\Resumes\\" + Export.GenerateEncrypterFileName(dt.Rows[0][1].ToString()) + ".pdf")) == true)
                {
                    rd.ResumeSt = "Yes";
                }
                else
                {
                    rd.ResumeSt = "No";
                }

                /*if (dt.Rows[0][79].ToString().Trim() != "")
                {
                    BindImage(dt.Rows[0][79].ToString().Trim());
                }*/
            }
            return rd;
        }

        protected void CreatePdf()
        {
            string pdfpath = Export.GetParentOfRoot() + ("\\Students\\Resumes\\");
            if (Directory.Exists(pdfpath) == false)
            {
                Directory.CreateDirectory(pdfpath);
            }


            Document doc = new Document();
            PdfWriter.GetInstance(doc, new FileStream(pdfpath + "/" + Export.GenerateEncrypterFileName(TempData.Peek("UnivRno").ToString()) + ".pdf", FileMode.Create));
            doc.Open();
            /*doc.Add(new Paragraph("GIF"));
            iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(Server.MapPath("Images") + "/arrow_right.gif");
            doc.Add(gif);*/

            string query = "select *,DATE_FORMAT(DOB,'%d/%m/%Y') from student_resume_details where Student_ID = '" + Session["Student_ID"].ToString() + "'";
            DataTable dt = ExecuteMe.Select(query, "Student");

            PdfPTable table = new PdfPTable(3);
            table.TotalWidth = 525f;
            table.LockedWidth = true;
            float[] widths = new float[] { 100f, 290f, 135f };
            table.SetWidths(widths);
            table.HorizontalAlignment = 0;
            //leave a gap before and after the table
            PdfPCell cell = new PdfPCell(new Phrase("STUDENT PROFILE"));
            cell.Colspan = 2;
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase("Roll No - " + dt.Rows[0][1].ToString()));
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.Padding = 5;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            PdfPTable nested = new PdfPTable(1);
            cell = new PdfPCell(new Phrase("Name"));
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("Father's Name"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("D.O.B."));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("Sex"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("Marital Status"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            nested.AddCell(cell);
            PdfPCell nesthousing = new PdfPCell(nested);
            table.AddCell(nesthousing);
            nested = new PdfPTable(1);
            cell = new PdfPCell(new Phrase(dt.Rows[0][3].ToString()));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][4].ToString()));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][dt.Columns.Count - 1].ToString()));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][6].ToString()));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][7].ToString()));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            nested.AddCell(cell);
            nesthousing = new PdfPCell(nested);
            table.AddCell(nesthousing);
            iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(Server.MapPath("/assets/images/") + "/NoPhoto.png");
            try
            {
                gif = iTextSharp.text.Image.GetInstance(Export.GetParentOfRoot() + ("/Students/Resumes/Photographs") + "/" + Export.GenerateEncrypterFileName(TempData.Peek("UnivRno").ToString()) + ".jpg");
            }
            catch
            {
            }
            gif.ScaleAbsolute(90f, 100f);
            cell = new PdfPCell(gif);
            cell.Padding = 5;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            table.AddCell(cell);
            doc.Add(table);


            /*
 Educational Qualification
 */


            table = new PdfPTable(2);
            table.TotalWidth = 525f;
            table.LockedWidth = true;
            widths = new float[] { 100f, 425f };
            table.SetWidths(widths);
            table.HorizontalAlignment = 0;
            cell = new PdfPCell(new Phrase("Educational Qualifications"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);

            /*Qualification*/
            nested = new PdfPTable(4);
            widths = new float[] { 80f, 150f, 150f, 45f };
            nested.SetWidths(widths);
            cell = new PdfPCell(new Phrase("Standard"));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("Board"));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("School / University"));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("%Age"));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            nested.AddCell(cell);

            if (dt.Rows[0][29].ToString() == "Post Graduation")
            {
                cell = new PdfPCell(new Phrase("10th"));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][12].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][12].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][13].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][13].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][14].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][14].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                nested.AddCell(cell);


                cell = new PdfPCell(new Phrase("12th / Diploma"));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][15].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][15].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][15].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][16].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][17].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][17].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cell.Padding = 5;
                nested.AddCell(cell);

                cell = new PdfPCell(new Phrase("Graduation"));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][18].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][18].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][19].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][19].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][20].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][20].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                nested.AddCell(cell);

                cell = new PdfPCell(new Phrase(dt.Rows[0][2].ToString().Trim()));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][21].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][21].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][22].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][22].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][23].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][23].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cell.Padding = 5;
                nested.AddCell(cell);
            }

            if (dt.Rows[0][29].ToString() == "Graduation" || dt.Rows[0][29].ToString() == "Diploma")
            {
                cell = new PdfPCell(new Phrase("10th"));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][12].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][12].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][13].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][13].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][14].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][14].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                nested.AddCell(cell);


                cell = new PdfPCell(new Phrase("12th"));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][15].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][15].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][15].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][16].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][17].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][17].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                nested.AddCell(cell);

                cell = new PdfPCell(new Phrase(dt.Rows[0][2].ToString().Trim()));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][18].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][18].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][19].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][19].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][20].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][20].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cell.Padding = 5;
                nested.AddCell(cell);
            }

            if (dt.Rows[0][29].ToString() == "12th")
            {
                cell = new PdfPCell(new Phrase("10th"));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][12].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][12].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][13].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][13].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][14].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][14].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cell.Padding = 5;
                nested.AddCell(cell);


                cell = new PdfPCell(new Phrase("12th"));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][15].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][15].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][15].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][16].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][17].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][17].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cell.Padding = 5;
                nested.AddCell(cell);
            }

            if (dt.Rows[0][29].ToString() == "10th")
            {
                cell = new PdfPCell(new Phrase("10th"));
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][12].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][12].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][13].ToString().Trim() != "")
                {
                    cell = new PdfPCell(new Phrase(dt.Rows[0][13].ToString().Trim()));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                nested.AddCell(cell);
                if (dt.Rows[0][14].ToString().Trim() != "")
                {
                    string s = String.Format("{0:0.00}", Convert.ToDouble(dt.Rows[0][14].ToString().Trim()));
                    cell = new PdfPCell(new Phrase(s));
                }
                else
                {
                    cell = new PdfPCell(new Phrase(""));
                }
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Padding = 5;
                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                nested.AddCell(cell);
            }

            //nested.AddCell("");            
            nesthousing = new PdfPCell(nested);
            table.AddCell(nesthousing);
            doc.Add(table);

            table = new PdfPTable(2);
            table.TotalWidth = 525f;
            table.LockedWidth = true;
            widths = new float[] { 100f, 425f };
            table.SetWidths(widths);
            table.HorizontalAlignment = 0;
            cell = new PdfPCell(new Phrase("Subjects of Interest"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][24].ToString().Replace("<br>", "\n")));
            cell.SetLeading(1.5f, 1.5f);
            cell.Padding = 5;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase("Tech. Languages Proficient & Tools Expertise"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][25].ToString().Replace("<br>", "\n")));
            cell.SetLeading(1.5f, 1.5f);
            cell.Padding = 5;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase("Industrial Training"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][30].ToString().Replace("<br>", "\n")));
            cell.SetLeading(1.5f, 1.5f);
            cell.Padding = 5;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase("Projects Undertaken"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][27].ToString().Replace("<br>", "\n")));
            cell.Padding = 5;
            cell.SetLeading(1.5f, 1.5f);
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase("Seminar & Conferences / Paper Presentations"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][28].ToString().Replace("<br>", "\n")));
            cell.Padding = 5;
            cell.SetLeading(1.5f, 1.5f);
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase("Special Achievements"));
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][26].ToString().Replace("<br>", "\n")));
            cell.Padding = 5;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.SetLeading(1.5f, 1.5f);
            table.AddCell(cell);
            doc.Add(table);


            table = new PdfPTable(3);
            table.TotalWidth = 525f;
            table.LockedWidth = true;
            widths = new float[] { 100f, 140f, 285f };
            table.SetWidths(widths);
            table.HorizontalAlignment = 0;
            cell = new PdfPCell(new Phrase("Permanent Address"));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][11].ToString().Replace("<br>", "\n")));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            table.AddCell(cell);
            nested = new PdfPTable(2);
            widths = new float[] { 80f, 205f };
            nested.SetWidths(widths);
            cell = new PdfPCell(new Phrase("Contact No."));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("+91-" + dt.Rows[0][9].ToString()));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("Residence Contact No."));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("+91-" + dt.Rows[0][10].ToString()));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase("Email-ID"));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            nested.AddCell(cell);
            cell = new PdfPCell(new Phrase(dt.Rows[0][8].ToString()));
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Padding = 5;
            nested.AddCell(cell);
            nesthousing = new PdfPCell(nested);
            table.AddCell(nesthousing);
            doc.Add(table);
            doc.Close();

        }
        [HttpPost]
        public ActionResult SubmiResume(ResumeDetails rd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            if (rd.SubjectInterest == null) rd.SubjectInterest = "";
            if (rd.TechnicalLenguage == null) rd.TechnicalLenguage = "";
            if (rd.Achivment == null) rd.Achivment = "";
            if (rd.TraningTitle == null) rd.TraningTitle = "";
            if (rd.ProjectUnderTaken == null) rd.ProjectUnderTaken = "";
            if (rd.SEminal == null) rd.SEminal = "";
            if (rd.BoardTenth == null) rd.BoardTenth = "";
            if (rd.BoardTwelev == null) rd.BoardTwelev = "";
            if (rd.BoardGra == null) rd.BoardGra = "";
            if (rd.BoardPGra == null) rd.BoardPGra = "";
            if (rd.SchoolTenth == null) rd.SchoolTenth = "";
            if (rd.SchoolTwelev == null) rd.SchoolTwelev = "";
            if (rd.SchoolGra == null) rd.SchoolGra = "";
            if (rd.SchoolPGra == null) rd.SchoolPGra = "";
            //try
            {
                CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
                TextInfo textInfo = cultureInfo.TextInfo;
                DataTable dtC = ExecuteMe.Select("SELECT * FROM student_resume_details WHERE Student_ID='" + Session["Student_ID"].ToString() + "'", "Student");
                string[] str = rd.DOB.Split('/');
                string d = str[1];
                string m = str[0];
                string y = str[2];
                if (m.Length == 1) m = m.PadLeft(2, '0');
                if (d.Length == 1) d = d.PadLeft(2, '0');
                if (dtC.Rows.Count > 0)
                {
                    //update
                    string query = "update student_resume_details set University_Roll_No='" + rd.RollNo + "',Course='" + rd.Course + "',Student_FName='" + textInfo.ToTitleCase(rd.Name.ToLower()) + "',Father_Name='" + textInfo.ToTitleCase(rd.FName.ToLower()) + "',DOB='" + y + "-" + m + "-" + d + "',Gender='" + rd.Sex + "',Marital_Status='" + rd.Marital + "',Email_ID='" + rd.Email + "',Corr_Mob_Student='" + rd.ContactNo + "',Corr_Mob_Father='" + rd.ResContactNo + "',Per_Address='" + textInfo.ToTitleCase(rd.Address.Trim().ToLower()).Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',High_Board='" + rd.BoardTenth.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',High_School='" + rd.SchoolTenth.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',High_Per='" + rd.PerTenth + "',Inter_Board='" + rd.BoardTwelev.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Inter_School='" + rd.SchoolTwelev.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Inter_Per='" + rd.PerTwelev + "',Grad_Board='" + rd.BoardGra.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Grad_School='" + rd.SchoolGra.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Grad_Per='" + rd.PerGra + "',PG_Board='" + rd.BoardPGra.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',PG_School='" + rd.SchoolPGra.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',PG_Per='" + rd.PerPGra + "',Subject_of_Interest='" + rd.SubjectInterest.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Tools_Expertise='" + rd.TechnicalLenguage.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Special_Achievements='" + rd.Achivment.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Projects='" + rd.ProjectUnderTaken.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Seminars='" + rd.SEminal.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Max_Qual='" + rd.PursuingQualifation + "',Training='" + rd.TraningTitle.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',Profile_Updated_On=now() Where Student_ID = '" + Session["Student_ID"].ToString() + "'";
                    ExecuteMe.DeleteInsertUpdate(query, "Student");
                }
                else
                {  //insert
                    string qu = "insert into student_resume_details (Student_ID,University_Roll_No,Course,Student_FName,Father_Name,DOB,Gender,Marital_Status,Email_ID,Corr_Mob_Student,Corr_Mob_Father,Per_Address,High_Board,High_School,High_Per,Inter_Board,Inter_School,Inter_Per,Grad_Board,Grad_School,Grad_Per,PG_Board,PG_School,PG_Per,Subject_of_Interest,Tools_Expertise,Special_Achievements,Projects,Seminars,Max_Qual,Training,Profile_Updated_On) Values ('" + Session["Student_ID"].ToString() + "','" + rd.RollNo + "','" + rd.Course + "','" + textInfo.ToTitleCase(rd.Name.ToLower()) + "','" + textInfo.ToTitleCase(rd.FName.ToLower()) + "','" + y + "-" + m + "-" + d + "','" + rd.Sex + "','" + rd.Marital + "','" + rd.Email + "','" + rd.ContactNo + "','" + rd.ResContactNo + "','" + textInfo.ToTitleCase(rd.Address.Trim().ToLower()).Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.BoardTenth.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.SchoolTenth.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.PerTenth + "','" + rd.BoardTwelev.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.SchoolTwelev.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.PerTwelev + "','" + rd.BoardGra.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.SchoolGra.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.PerGra + "','" + rd.BoardPGra.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.SchoolPGra.Trim().Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.PerPGra + "','" + rd.SubjectInterest.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.TechnicalLenguage.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.Achivment.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.ProjectUnderTaken.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.TraningTitle.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "','" + rd.PursuingQualifation + "','" + rd.TraningTitle.Trim().Replace("\n", "<br>").Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"") + "',now())";
                    DataTable dt = ExecuteMe.Select(qu, "Student");
                }
                CreatePdf();
                return Content("Your Resume Details Saved & Generated Successfully...");
            }
            //catch(Exception ex)
            //{
            //    string s = ex.ToString();
            //    return Content("Error ! During Resume Submission. Please Try Again");
            //}
        }

        public FileResult DownloadResume()
        {
            Guid g = Guid.NewGuid();
            string actualPath = "";
            DataTable dt31 = Session["Base"] as DataTable;
            DataRow[] DRS = dt31.Select("Tag='Student Upload'");
            if (DRS.Length > 0)
            {
                actualPath = DRS[0]["Site"] + "Resumes/" + Export.GenerateEncrypterFileName(Session["Student_RNO"].ToString()) + ".pdf";
            }
            Stream rtn = null;
            HttpWebRequest aRequest = (HttpWebRequest)WebRequest.Create(actualPath);
            HttpWebResponse aResponse = (HttpWebResponse)aRequest.GetResponse();
            rtn = aResponse.GetResponseStream();
            return File(rtn, "application/pdf", g.ToString() + ".pdf");
        }

        public ActionResult DownloadPhotograph()
        {
            Guid g = Guid.NewGuid();
            string actualPath = "";
            DataTable dt31 = Session["Base"] as DataTable;
            DataRow[] DRS = dt31.Select("Tag='Student Upload'");
            if (DRS.Length > 0)
            {
                actualPath = DRS[0]["Site"] + "Resumes/Photographs/" + Export.GenerateEncrypterFileName(Session["Student_RNO"].ToString()) + ".jpg";
            }
            Stream rtn = null;
            HttpWebRequest aRequest = (HttpWebRequest)WebRequest.Create(actualPath);
            HttpWebResponse aResponse = (HttpWebResponse)aRequest.GetResponse();
            rtn = aResponse.GetResponseStream();
            return File(rtn, "application/jpg", g.ToString() + ".jpg");

        }

        public FileStreamResult DownloadCertificate()
        {
            string actualPath = "";
            DataTable dt31 = Session["Base"] as DataTable;
            DataRow[] DRS = dt31.Select("Tag='Student Upload'");
            if (DRS.Length > 0)
            {
                actualPath = DRS[0]["Site"] + "Certificates/" + Export.GenerateEncrypterFileName(Session["Student_RNO"].ToString()) + ".pdf";
            }

            Stream rtn = null;
            HttpWebRequest aRequest = (HttpWebRequest)WebRequest.Create(actualPath);
            HttpWebResponse aResponse = (HttpWebResponse)aRequest.GetResponse();
            rtn = aResponse.GetResponseStream();
            return File(rtn, "application/pdf", Session["Student_RNO"].ToString() + "_TraningCertificate.pdf");
        }

        public ActionResult MessAccount()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("MessAccount"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult LoadMessAccount()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string[] str = Session["Details"].ToString().Split('#');
            List<MessAcountBasic> list = StudentRepository.GetMessAccount(Session["Student_RNO"].ToString());

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult MessFeeDeatilsF(cPurpose pp)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<MessFeeDetails> list = StudentRepository.GetMessAcountDetails(Session["Student_RNO"].ToString(), pp.text);

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Notice()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("Notices"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult LoadNotice()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dtu = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlAttendance'", "Attendance");
            DataTable dt = ExecuteMe.Select("Select DISTINCT A.UploadedByID,A.UploadedByName,A.`Start`,A.Caption,A.Message,CAST(A.Image as CHAR) 'Image' from ((Select DISTINCT UploadedByID,UploadedByName,DATE_FORMAT(StartOn,'%d %b - %Y') 'Start',Caption,Message,IF(IsContainImage='No','',CAST(CONCAT(CAST(C.EID as CHAR) ,IsContainImage) as CHAR)) 'Image',StartOn,UploadedOn from glauexam.student_master_exam A, section_master B , notice C where A.University_Roll_No='" + Session["Student_RNO"].ToString() + "' And A.Student_ID=B.Student_ID And B.Section_ID=C.Section And C.`Status`!='Deleted' And (DATE(now())>=C.StartOn And DATE(now())<=C.ExpireOn) ORDER BY StartOn DESC,UploadedOn Desc) UNION (Select UploadedByID,UploadedByName,DATE_FORMAT(StartOn,'%d %b - %Y') 'Start',Caption,Message,IF(IsContainImage='No','',CONCAT(D.EID,IsContainImage)) 'Image',StartOn,UploadedOn from glauexam.student_master_exam A, student_semester B, course C, notice D where A.University_Roll_No='" + Session["Student_RNO"].ToString() + "' And A.Student_ID=B.Student_ID And B.Course_Code=C.`Code` And C.Main=D.Course And C.Tag=D.Branch And B.Semester=D.Semester And D.Section='All' And D.`Session`='" + Session[Application.AMS.ToString()] + "' And D.`Status`!='Deleted' And (DATE(now())>=D.StartOn And DATE(now())<=D.ExpireOn) ORDER BY D.StartOn DESC,D.UploadedOn Desc)) A ORDER BY A.StartOn DESC,A.UploadedOn Desc", "Student");
            List<NoticeM> list = new List<NoticeM>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new NoticeM
                {
                    By = dt.Rows[i]["UploadedByName"].ToString(),
                    Caption = dt.Rows[i]["Caption"].ToString(),
                    Start = dt.Rows[i]["Start"].ToString(),
                    Message = dt.Rows[i]["Message"].ToString(),
                    Pdf = dtu.Rows[0][0].ToString() + "/Students/Notices/" + dt.Rows[i]["Image"].ToString(),
                });
            }

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Hierarchy()
        {

            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("Hierarchy"))
            {
                DataTable dt = ExecuteMe.Select("select (select COUNT(*) 'Total' from gla_student_management.registrations where PromoteStatus='Y') 'Student',COUNT(DISTINCT employee_code) 'Employee',COUNT(DISTINCT santioneddeptt) 'Depart',COUNT(DISTINCT deisgnation) 'Desg',(select COUNT(*) 'Total' from gla_student_management.registrations A, gla_student_management.student_hostel B where A.ID=B.Student_ID   And PromoteStatus='Y' And B.HostelSession=(Select Mess from fee_management.current_fee_session X WHERE X.CampusCode=A.CampusCode and A.AdmissionSubSession=X.AdmissionSubSession)) 'Hosteler' from salary_management.emp_master where `status`!='INACTIVE'", "Student");
                ViewBag.student = dt.Rows[0][0].ToString();
                ViewBag.employee = dt.Rows[0][1].ToString();
                ViewBag.DayScholers = (Convert.ToInt32(dt.Rows[0][0].ToString()) - Convert.ToInt32(dt.Rows[0][4].ToString())).ToString();
                ViewBag.Hostelers = dt.Rows[0][4].ToString();
                DataTable D = ExecuteMe.Select("SELECT * FROM hostel.hostelmaster WHERE regno='" + Session["Student_RNO"].ToString() + "' AND `session`='" + Session[Application.AMS.ToString()] + "'", "Student");
                if (D.Rows.Count > 0)
                    ViewBag.IsHostelers = "Yes";
                else
                    ViewBag.IsHostelers = "No";

                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult LoadHierarchy(string text)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }

            string sid = Session["AddType"].ToString() == "New" ? Session["New_Student_ID"].ToString() : Session["Student_ID"].ToString();
            return Json(GetHierarchy(text, sid), JsonRequestBehavior.AllowGet);
        }


        public List<HierarchyM> GetHierarchy(string type, string stuiId)
        {
            string baseurl = "glau.com:8088";
            DataTable baseurltab = Session["Base"] as DataTable;
            DataRow[] DR1 = baseurltab.Select("Tag = 'BaseUrlPayroll'");
            if (DR1.Length > 0)
            {
                baseurl = DR1[0][1].ToString();
            }
            string[] str = Session["Details"].ToString().Split('#');
            List<HierarchyM> HM = new List<Models.HierarchyM>();
            int pid = 0;
            if (type == "Hostel")
            {
                DataTable D = ExecuteMe.Select("Select TransactionID,MIN(ForLevel) 'ForLevel',Employee_Name,GROUP_CONCAT(ForPost ORDER BY ForLevel SEPARATOR ', ') 'ForPost' ,Employee_Code from gla_student_management.myhierarchy where HierarchyType='Hostel' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode) And Tag=(SELECT hname FROM hostel.hostelmaster WHERE regno='" + Session["Student_RNO"].ToString() + "' AND `session`='" + Session[Application.AMS.ToString()] + "')  GROUP BY Employee_Code ORDER BY ForLevel", "Attendance");
                for (int i = 0; i < D.Rows.Count; i++)
                {
                    HierarchyM U = new HierarchyM();
                    U.email = "email";
                    U.name = Export.ToTitle(D.Rows[i]["Employee_Name"].ToString());
                    U.img = baseurl + "/assets/profiles/" + D.Rows[i]["Employee_Code"].ToString() + ".jpg";
                    U.title = D.Rows[i]["ForPost"].ToString();
                    U.id = Convert.ToInt32(D.Rows[i]["TransactionID"]);
                    if (i != 0 && (Convert.ToInt32(D.Rows[i]["ForLevel"].ToString())) != (Convert.ToInt32(D.Rows[D.Rows.Count - (D.Rows.Count - i + 1)]["ForLevel"].ToString())))
                    {
                        U.pid = Convert.ToInt32(D.Rows[D.Rows.Count - (D.Rows.Count - i + 1)]["TransactionID"]);
                        pid = U.pid;
                    }
                    else
                    {
                        U.pid = pid;
                    }
                    U.forlevel = Convert.ToInt32(D.Rows[i]["ForLevel"].ToString());
                    HM.Add(U);
                }
            }
            if (type == "Academic")
            {
                DataTable D = ExecuteMe.Select("Select  TransactionID,MIN(ForLevel) 'ForLevel', Employee_Name,GROUP_CONCAT(ForPost ORDER BY ForLevel SEPARATOR ', ') 'ForPost',Employee_Code from gla_student_management.myhierarchy where HierarchyType='Academic' And Semester='" + str[2] + "' AND Course_Code='" + str[3] + "' AND FIND_IN_SET('" + Session["Campus"].ToString().Split('#')[1] + "',CampusCode) GROUP BY Employee_Code  ORDER BY ForLevel;", "Attendance");

                for (int i = 0; i < D.Rows.Count; i++)
                {
                    HierarchyM U = new HierarchyM();
                    U.email = "email";
                    U.name = Export.ToTitle(D.Rows[i]["Employee_Name"].ToString());
                    U.img = baseurl + "/assets/profiles/" + D.Rows[i]["Employee_Code"].ToString() + ".jpg";
                    U.title = D.Rows[i]["ForPost"].ToString();
                    U.id = Convert.ToInt32(D.Rows[i]["TransactionID"]);
                    if (i != 0)
                        U.pid = Convert.ToInt32(D.Rows[D.Rows.Count - (D.Rows.Count - i + 1)]["TransactionID"]);
                    U.forlevel = Convert.ToInt32(D.Rows[i]["ForLevel"].ToString());
                    HM.Add(U);
                }
                DataTable D2 = ExecuteMe.Select("select A.Employee_ID,UPPER(Employee_Name) 'Name',IFNULL(Email_ID,'----') 'Email',IFNULL(Contact_No,'----') 'Contact',C.gender from classadvisor_section A, section_master B,employee_master C where A.Employee_ID=C.Employee_ID AND A.Section_ID=B.Section_ID And B.Student_ID='" + stuiId + "';", "Student");
                for (int i = 0; i < D2.Rows.Count; i++)
                {
                    HM.Add(new HierarchyM
                    {
                        id = Convert.ToInt32(D2.Rows[i]["Employee_ID"].ToString().Replace("GLA", "")),
                        pid = Convert.ToInt32(D.Rows[D.Rows.Count - 1]["TransactionID"].ToString()),
                        name = Export.ToTitle(D2.Rows[i]["Name"].ToString()),
                        img = baseurl + "/assets/profiles/" + D2.Rows[i]["Employee_ID"].ToString() + ".jpg",
                        title = "Class Advisor",
                        email = D2.Rows[i]["Email"].ToString() + " ( Contact No : " + (D2.Rows[i]["gender"].ToString().ToUpper() == "MALE" ? D2.Rows[i]["Contact"].ToString() : "**********") + ")",
                        forlevel = HM.Max(p => p.forlevel) + 1
                    });
                }
                DataTable D3 = ExecuteMe.Select("select A.Employee_ID,UPPER(Employee_Name) 'Name',IFNULL(Email_ID,'----') 'Email',IFNULL(Contact_No,'----') 'Contact',CAST(GROUP_CONCAT(DISTINCT SUBSTRING_INDEX(SUBSTRING_INDEX(A.Batch_ID,'#',4),'#',-1)) as CHAR) 'Subjects',C.gender from employee_section_subject_mapping A,student_batch  B,employee_master C where A.Employee_ID=C.Employee_ID AND A.Batch_ID=B.Batch_ID And B.Student_ID='" + stuiId + "' GROUP BY A.Employee_ID ORDER BY A.Batch_ID", "Student");
                for (int i = 0; i < D3.Rows.Count; i++)
                {
                    HM.Add(new HierarchyM
                    {
                        id = (i + 1) * 889,
                        pid = Convert.ToInt32(D2.Rows[D2.Rows.Count - 1]["Employee_ID"].ToString().Replace("GLA", "")),
                        name = Export.ToTitle(D3.Rows[i]["Name"].ToString()),
                        img = baseurl + "/assets/profiles/" + D3.Rows[i]["Employee_ID"].ToString() + ".jpg",
                        title = "Teacher",
                        email = D3.Rows[i]["Email"].ToString() + " ( Contact No : " + (D3.Rows[i]["gender"].ToString().ToUpper() == "MALE" ? D3.Rows[i]["Contact"].ToString() : "**********") + ")",
                        forlevel = 99
                    });
                }



            }


            for (int i = 0; i < HM.Count; i++)
            {
                HM[i].relationship = new HierarchyRelation();
                if (HM[i].pid == 0)
                {
                    HM[i].relationship.parent_num = 0;
                    HM[i].relationship.sibling_num = 0;
                }
                else
                {
                    HM[i].relationship.parent_num = 1;
                }

                HM[i].relationship.children_num = HM.Where(p => p.pid == HM[i].id).Count();
                HM[i].relationship.sibling_num = HM.Where(p => p.forlevel == HM[i].forlevel).Count();
            }
            return HM;
        }


        public ActionResult MyFeedback()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                if (Request.QueryString["Type"] != null && Request.QueryString["Type"] != "")
                {
                    string Data = Export.Decrypt(Request.QueryString["Type"]);
                    string[] spltextra = Session["Details"].ToString().Split('#');
                    switch (Data)
                    {
                        case "Subjects":
                            if (Export.OpenFeedback(spltextra[3], spltextra[2], Data))
                            {
                            }
                            else
                            {
                                return Redirect("/Main/Index");
                            }
                            break;
                        case "Previous Semester Subjects":
                            if (Export.OpenFeedback(spltextra[3], spltextra[2], Data))
                            {
                            }
                            else
                            {
                                return Redirect("/Main/Index");
                            }
                            break;
                        case "Questionnaire":
                            break;

                        default: return Redirect("/Main/Index");
                    }
                    Session["Feedback"] = Data;
                    ViewBag.feedback = Data;
                }
                else
                {
                    ViewBag.feedback = "Feedback";
                }
                return View();
            }
        }

        [HttpPost]
        public ActionResult GetFeedbackHead()
        {
            if (Session["Temp_User_Name"] == null)
            {
                return null;
            }
            string[] str = Session["Details"].ToString().Split('#');
            string feedBackType = "";
            if (Session["Feedback"] != null)
            {
                feedBackType = Session["Feedback"].ToString();

                if (feedBackType.ToString().Equals("Questionnaire"))
                {

                    List<FeedbackHead> list = new List<FeedbackHead>();
                    DataTable dt = ExecuteMe.Select("SELECT `Session`,FeedbackCode,FeedbackName,DATE_FORMAT(AddedOn,'%d %b,%Y') 'AddOn',UploadStatus,IF(UploadStatus='1',DATE_FORMAT(UploadedOn,'%d %b,%Y'),'') 'DoneOn' FROM extra_feedbackheadmapping WHERE Student_ID='" + Session["Student_ID"].ToString() + "' AND `Status`='Active' And UploadStatus=0 And CloseDate>=DATE(now()) ORDER BY AddedOn", "Student");
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(new FeedbackHead
                        {
                            FeedbackId = dt.Rows[i]["FeedbackCode"].ToString(),
                            FeedbackName = dt.Rows[i]["FeedbackName"].ToString(),
                            Session = dt.Rows[i]["Session"].ToString(),
                            Addon = dt.Rows[i]["AddOn"].ToString(),
                            Done = dt.Rows[i]["UploadStatus"].ToString(),
                            Doneon = dt.Rows[i]["DoneOn"].ToString(),
                        });
                    }
                    return Json(list, JsonRequestBehavior.AllowGet);
                }
                if (feedBackType.ToString().Equals("Subjects"))
                {

                    List<SubjectWiseFeedback> list2 = new List<SubjectWiseFeedback>();
                    DataTable dt2 = ExecuteMe.Select("Select D.`Session`,A.Batch_ID,Subject_Code,Subject_Name,Employee_Name,B.Employee_ID,D.Category from student_batch A, employee_section_subject_mapping B,employee_master C,(Select DISTINCT `Session`,Category from feedbackquestionsnew where `Session`='" + Session[Application.AMS.ToString()] + "' And `Status`='Active' And SemType='" + Session["SemType"].ToString() + "' And Category in ('Lec','Tut','Lab') ) D  where Student_ID='" + Session["Student_ID"].ToString() + "' And A.Batch_ID=B.Batch_ID And B.Employee_ID=C.Employee_ID And D.Category=IF(SUBSTRING_INDEX(A.Batch_ID,'#',-1)='All','Lec',IF(SUBSTRING_INDEX(A.Batch_ID,'#',-1) like 'T%','Tut','Lab'))", "Student");
                    for (int i = 0; i < dt2.Rows.Count; i++)
                    {
                        string Done = "0", Doneon = "";
                        string qu = "SELECT  DATE_FORMAT(A.DoneOn,'%d %b, %Y') FROM feedbackresultsnew A WHERE A.Student_ID='" + Session["Student_ID"].ToString() + "' AND A.Session='" + dt2.Rows[i]["Session"].ToString() + "' AND A.Batch_ID='" + dt2.Rows[i]["Batch_ID"].ToString() + "'";
                        DataTable dt = ExecuteMe.Select(qu, "Student");
                        if (dt.Rows.Count > 0)
                        {
                            Done = "1";
                            Doneon = dt.Rows[0][0].ToString();
                        }
                        list2.Add(new SubjectWiseFeedback
                        {
                            Session1 = dt2.Rows[i]["Session"].ToString(),
                            BatchId = dt2.Rows[i]["Batch_ID"].ToString(),
                            SubCode = dt2.Rows[i]["Subject_Code"].ToString(),
                            SubName = Export.ToTitle(dt2.Rows[i]["Subject_Name"].ToString()),
                            EmpName = Export.ToTitle(dt2.Rows[i]["Employee_Name"].ToString()),
                            EmpId = dt2.Rows[i]["Employee_ID"].ToString(),
                            Category = dt2.Rows[i]["Category"].ToString(),
                            Done = Done,
                            Doneon = Doneon,
                        });
                    }
                    return Json(list2, JsonRequestBehavior.AllowGet);
                }

                if (feedBackType.ToString().Equals("Previous Semester Subjects"))
                {

                    List<SubjectWiseFeedback> list2 = new List<SubjectWiseFeedback>();
                    DataTable dt2 = ExecuteMe.Select("Select D.`Session`,A.BatchId as 'Batch_ID',Subject_Code,Subject_Name,Employee_Name,C.Employee_ID,D.Category,A.SemType from feedbackpendinglast A,subject_master B,employee_master C,(Select DISTINCT `Session`,Category,SemType from feedbackquestionsnew where Category in ('Lec','Tut','Lab') ) D  where StudentID='" + Session["Student_ID"] + "' And A.`Status`='N' And SUBSTRING_INDEX(SUBSTRING_INDEX(BatchId,'#',4),'#',-1)=B.Subject_Code And A.EmpID=C.Employee_ID And D.Category=IF(SUBSTRING_INDEX(A.BatchId,'#',-1)='All','Lec',IF(SUBSTRING_INDEX(A.BatchId,'#',-1) like 'T%','Tut','Lab')) And A.SemType=D.SemType And A.`Session`=D.`Session` And FinalStatus='Active' ORDER BY `Session`,Semester,BatchId", "Student");
                    for (int i = 0; i < dt2.Rows.Count; i++)
                    {
                        string Done = "0", Doneon = "";
                        list2.Add(new SubjectWiseFeedback
                        {
                            Session1 = dt2.Rows[i]["Session"].ToString(),
                            BatchId = dt2.Rows[i]["Batch_ID"].ToString(),
                            SubCode = dt2.Rows[i]["Subject_Code"].ToString(),
                            SubName = Export.ToTitle(dt2.Rows[i]["Subject_Name"].ToString()),
                            EmpName = Export.ToTitle(dt2.Rows[i]["Employee_Name"].ToString()),
                            EmpId = dt2.Rows[i]["Employee_ID"].ToString(),
                            Category = dt2.Rows[i]["Category"].ToString(),
                            Done = Done,
                            Doneon = dt2.Rows[i]["SemType"].ToString(),
                        });
                    }
                    return Json(list2, JsonRequestBehavior.AllowGet);
                }
            }
            return Content("");
        }

        [HttpPost]
        public ActionResult FeedbackStudent(string str)
        {
            if (Session["Temp_User_Name"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT Id,SNo,Question,AnswerType,List,MaxPoint,GroupName FROM extra_feedbackquestionsnew WHERE Status='Active' And FeedbackCode='" + str + "' ORDER BY SNo", "Student");
            List<FeedbackStudentM> list = new List<FeedbackStudentM>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new FeedbackStudentM
                {
                    SNo = Convert.ToInt32(dt.Rows[i]["SNo"].ToString()),
                    MaxPoint = Convert.ToInt32(dt.Rows[i]["MaxPoint"].ToString()),
                    Question = dt.Rows[i]["Question"].ToString(),
                    GroupName = dt.Rows[i]["GroupName"].ToString(),
                    AnswerType = dt.Rows[i]["AnswerType"].ToString(),
                    MyList = dt.Rows[i]["List"].ToString(),
                    id = Convert.ToInt32(dt.Rows[i]["Id"].ToString()),
                    Answer = "",
                    FeedbackName = "",
                    FeedbaclId = "",
                    BatchId = "",
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult FeedbackSubjectQuestion(string str, string bid, string sCode)
        {
            if (Session["Temp_User_Name"] == null)
            {
                return null;
            }
            List<FeedbackStudentM> list = new List<FeedbackStudentM>();
            {
                DataTable dt = ExecuteMe.Select("SELECT Id,SNo,Question,AnswerType,List,MaxPoint,GroupName FROM feedbackquestionsnew WHERE Status='Active' And Category='" + str + "' And SemType='" + Session["SemType"].ToString() + "' AND `Session`='" + Session[Application.AMS.ToString()] + "' ORDER BY SNo", "Student");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new FeedbackStudentM
                    {
                        SNo = Convert.ToInt32(dt.Rows[i]["SNo"].ToString()),
                        MaxPoint = Convert.ToInt32(dt.Rows[i]["MaxPoint"].ToString()),
                        Question = dt.Rows[i]["Question"].ToString(),
                        GroupName = dt.Rows[i]["GroupName"].ToString(),
                        AnswerType = dt.Rows[i]["AnswerType"].ToString(),
                        MyList = dt.Rows[i]["List"].ToString(),
                        id = Convert.ToInt32(dt.Rows[i]["Id"].ToString()),
                        Answer = "",
                        FeedbackName = "",
                        FeedbaclId = "",
                        BatchId = bid,
                        SubCode = sCode,
                    });
                }
            }
            return Json(list, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult FeedbackSubjectQuestionLastSem(string feedbackId, string semtype, string headname, string batchId, string SubCode, string Session, string EmpName, string EmpId)
        {

            List<FeedbackStudentM> list = new List<FeedbackStudentM>();
            DataTable dt = ExecuteMe.Select("SELECT Id,SNo,Question,AnswerType,List,MaxPoint,GroupName FROM feedbackquestionsnew WHERE Category='" + feedbackId + "' AND `Session`='" + Session + "' And SemType='" + semtype + "' ORDER BY SNo", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new FeedbackStudentM
                {
                    SNo = Convert.ToInt32(dt.Rows[i]["SNo"].ToString()),
                    MaxPoint = Convert.ToInt32(dt.Rows[i]["MaxPoint"].ToString()),
                    Question = dt.Rows[i]["Question"].ToString(),
                    GroupName = dt.Rows[i]["GroupName"].ToString(),
                    AnswerType = dt.Rows[i]["AnswerType"].ToString(),
                    MyList = dt.Rows[i]["List"].ToString(),
                    id = Convert.ToInt32(dt.Rows[i]["Id"].ToString()),
                    Answer = "",
                    FeedbackName = "",
                    FeedbaclId = "",
                    BatchId = batchId,
                    SubCode = SubCode,
                    SemType = feedbackId + "#" + semtype + "#" + Session + "#" + EmpId + "#" + EmpName + "#" + headname,
                });
            }

            return Json(list, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult InsertAnswer(List<FeedbackStudentM> str)
        {
            if (Session["Temp_User_Name"] == null)
            {
                return null;
            }
            string feedBackType = Session["Feedback"].ToString();
            try
            {
                if (feedBackType.ToString().Equals("Questionnaire"))
                {
                    string semType = "";
                    string[] s = Session["Details"].ToString().Split('#');
                    DataTable dtS = ExecuteMe.Select("SELECT MySemType FROM semtocourse WHERE Course_Code='" + s[3] + "' AND Semester='" + s[2] + "'", "Student");
                    if (dtS.Rows.Count > 0)
                    {
                        semType = dtS.Rows[0][0].ToString();
                    }

                    string insert = "insert into extra_feedbackresultsnew (Student_ID,Session,FeedbackCode,FeedbackName,Semester,MSemType,QId,Question,Points,Marking,GroupName,MaxPoint,DoneOn,DoneFrom,DoneBy,CourseCode) VALUES ";
                    for (int i = 0; i < str.Count; i++)
                    {
                        insert = insert + "('" + Session["Student_ID"].ToString() + "','" + Session[Application.AMS.ToString()] + "','" + str[i].FeedbaclId + "','" + str[i].FeedbackName + "','" + s[2] + "','" + semType + "','" + str[i].id + "','" + HttpUtility.HtmlDecode(str[i].Question) + "','-1','" + str[i].Answer + "','" + str[i].GroupName + "','" + str[i].MaxPoint + "',now(),'" + Request.UserHostAddress + "','" + Session["Student_RNO"].ToString() + "'," + s[3] + "),";

                    }

                    ExecuteMe.DeleteInsertUpdate((insert.Substring(0, insert.Length - 1)), "Student");
                    ExecuteMe.DeleteInsertUpdate("UPDATE extra_feedbackheadmapping SET UploadStatus='1',UploadedOn=NOW(),UploadedBy='" + Session["Student_ID"].ToString() + "',UploadedFrom='" + Request.UserHostAddress + "' WHERE FeedbackCode='" + str[0].FeedbaclId + "' and Student_ID='" + Session["Student_ID"].ToString() + "' And UploadStatus=0", "Student");
                }
                if (feedBackType.ToString().Equals("Subjects"))
                {
                    string semType = "";
                    string[] s = Session["Details"].ToString().Split('#');
                    DataTable dtS = ExecuteMe.Select("SELECT MySemType FROM semtocourse WHERE Course_Code='" + s[3] + "' AND Semester='" + s[2] + "'", "Student");
                    if (dtS.Rows.Count > 0)
                    {
                        semType = dtS.Rows[0][0].ToString();
                    }


                    DataTable dtE = ExecuteMe.Select("SELECT A.Employee_ID,B.Employee_Name,A.Subject_Name FROM employee_section_subject_mapping A,employee_master B WHERE A.Employee_ID=B.Employee_ID AND A.Batch_ID='" + str[0].BatchId + "'", "Student");
                    string insert = "INSERT into feedbackresultsnew(Student_ID,Session,Batch_ID,Subject_Code,Subject_Name,Type,Faculty_Name,Question,Points,Marking,GroupName,QId,EmployeeCode,MaxPoint,DoneOn,DoneFrom,MSemType) VALUES ";
                    for (int i = 0; i < str.Count; i++)
                    {
                        string points = "-1";
                        int n;
                        bool isNumeric = int.TryParse(str[i].Answer, out n);
                        if (isNumeric)
                        {
                            points = str[i].Answer;
                        }
                        insert = insert + "('" + Session["Student_ID"].ToString() + "','" + Session[Application.AMS.ToString()] + "','" + str[i].BatchId + "','" + str[i].SubCode + "','" + dtE.Rows[0][2].ToString() + "','" + str[i].FeedbaclId + "','" + dtE.Rows[0][1].ToString() + "','" + HttpUtility.HtmlDecode(str[i].Question) + "','" + points + "','" + str[i].Answer + "','" + str[i].GroupName + "','" + str[i].id + "','" + dtE.Rows[0][0].ToString() + "','" + str[i].MaxPoint + "',now(),'" + str[i].Reason + "','" + semType + "'),";
                    }

                    ExecuteMe.DeleteInsertUpdate((insert.Substring(0, insert.Length - 1)), "Student");
                }

                if (feedBackType.ToString().Equals("Previous Semester Subjects"))
                {
                    string[] s = Session["Details"].ToString().Split('#');

                    //feedbackId+"#"+semtype+"#"+Session+"#"+EmpId+"#"+EmpName+"#"+headname,
                    string insert = "INSERT into feedbackresultsnew(Student_ID,Session,Batch_ID,Subject_Code,Subject_Name,Type,Faculty_Name,Question,Points,Marking,GroupName,QId,EmployeeCode,MaxPoint,DoneOn,DoneFrom,MSemType) VALUES ";
                    for (int i = 0; i < str.Count; i++)
                    {
                        string[] sem = str[i].SemType.Split('#');
                        string points = "-1";
                        int n;
                        bool isNumeric = int.TryParse(str[i].Answer, out n);
                        if (isNumeric)
                        {
                            points = str[i].Answer;
                        }
                        insert = insert + "('" + Session["Student_ID"].ToString() + "','" + sem[2] + "','" + str[i].BatchId + "','" + str[i].SubCode + "','" + sem[5] + "','" + str[i].FeedbaclId + "','" + sem[4] + "','" + HttpUtility.HtmlDecode(str[i].Question) + "','" + points + "','" + str[i].Answer + "','" + str[i].GroupName + "','" + str[i].id + "','" + sem[3] + "','" + str[i].MaxPoint + "',now(),'" + Request.UserHostAddress + "','" + sem[1] + "'),";
                    }

                    ExecuteMe.DeleteInsertUpdate((insert.Substring(0, insert.Length - 1)), "Student");
                    string[] sem2 = str[0].SemType.Split('#');
                    ExecuteMe.DeleteInsertUpdate("UPDATE feedbackpendinglast SET `Status`='Y',DoneFrom='" + Request.UserHostAddress + "',DoneOn=NOW() WHERE `Session`='" + sem2[2] + "' AND StudentID='" + Session["Student_ID"] + "' AND BatchId='" + str[0].BatchId + "'", "Student");
                }
                return Content("Thanks! For Submitting Your Valuable Feedback. Have A Great Day!");
            }
            catch (Exception ex)
            {
                string s = ex.ToString();
                return Content("Sorry !! Some Problem Occured.Please Try After Some Time");
            }
        }

        public ActionResult LibraryAccount()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("LibraryAccount"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult GetLibraryDEtails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<LibraryM> list = new List<LibraryM>();
            DataTable dt = ExecuteMe.Select("Select A.userid, D.title as 'Title',author 'Author',copyrightdate 'Pub',DATE_FORMAT(B.issuedate,'%d %b') 'Issued',DATE_FORMAT(B.date_due,'%d %b') 'Due',if(DATE(B.date_due)>=DATE(now()),'Ok','Nok') 'Status' from borrowers A, issues B, items C, biblio D where A.userid='" + Session["Student_RNO"].ToString() + "' And A.borrowernumber=B.borrowernumber And B.itemnumber=C.itemnumber And C.biblionumber=D.biblionumber ORDER BY issuedate,date_due", "Library");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new LibraryM
                {
                    Author = dt.Rows[i]["Author"].ToString(),
                    Due = dt.Rows[i]["Due"].ToString(),
                    Issued = dt.Rows[i]["Issued"].ToString(),
                    Pub = dt.Rows[i]["Pub"].ToString(),
                    Status = dt.Rows[i]["Status"].ToString(),
                    Title = dt.Rows[i]["Title"].ToString(),
                });
            }
            string str = "";
            DataTable dt2 = ExecuteMe.Select("Select B.Amount from borrowers A, (Select borrowernumber,ROUND(SUM(IFNULL(amountoutstanding,0)),0) 'Amount' from accountlines GROUP BY borrowernumber HAVING SUM(IFNULL(amountoutstanding,0))>0) B where A.borrowernumber=B.borrowernumber And A.cardnumber='" + Session["LibCode"].ToString() + "'", "Library");
            if (dt2.Rows.Count > 0 && dt2.Rows[0][0].ToString().Length > 0)
            {
                str = "Your Dues  / Fine Amount Is : " + dt2.Rows[0][0].ToString() + " Rs./- <br/> You Can Clear These Dues (Using Fee Details -> Pay My Fee -> Library Dues) & Then Verify Using Library Department";
            }
            else
            {
                str = "Your Dues  / Fine Amount Is : 0 Rs./-";
            }
            return Json(new { msg = str, libList = list }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult ClubRegistration()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else if (Export.BarrierStatus("ClubRegistration"))
            {
                return View();
            }
            else
            {
                return Redirect("/MyAccount/Lock");
            }
        }

        [HttpPost]
        public ActionResult GetClubDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<Club> list = new List<Club>();
            DataTable dt1 = ExecuteMe.Select("SELECT *,DATE_FORMAT(B.SubmitedOn,'%d.%m.%Y') 'SubOn' FROM club_rule A,club_registration B,salary_management.emp_master C where A.RefId=B.ClubRefId AND A.MentorCode=C.employee_code And B.StudentID='" + Session["Student_ID"].ToString() + "' AND B.Session='" + Session[Application.AMS.ToString()] + "'", "Student");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    list.Add(new Club
                    {
                        ClubName = dt1.Rows[i]["ClubName"].ToString(),
                        ClubCode = dt1.Rows[i]["ClubCode"].ToString(),
                        Close = dt1.Rows[i]["Close"].ToString(),
                        Id = dt1.Rows[i]["RefId"].ToString(),
                        Mentor = dt1.Rows[i]["MentorName"].ToString(),
                        Open = dt1.Rows[i]["santioneddeptt"].ToString(),
                        Session = dt1.Rows[i]["Session"].ToString(),
                        CourseName = dt1.Rows[i]["CourseName"].ToString(),
                        Selected = true,
                        ClubCategory = dt1.Rows[i]["ClubCategory"].ToString(),
                        ClubTiming = dt1.Rows[i]["ClubTime"].ToString(),
                        CulbType = dt1.Rows[i]["ClubType"].ToString(),
                        Register = "Yes",
                        SubOn = dt1.Rows[i]["SubOn"].ToString(),
                    });
                }

                return Json(list, JsonRequestBehavior.DenyGet);
            }
            else
            {
                string[] str = Session["Details"].ToString().Split('#');
                DataTable dt = ExecuteMe.Select("SELECT ClubCategory,ClubType,ClubTime,CourseName,RefId,ClubName,ClubCode,`Session`,MentorName,DATE_FORMAT(`Open`,'%d.%m.%Y %h:%i %p') 'Open',DATE_FORMAT(`Close`,'%d.%m.%Y %h:%i %p') 'Close',C.santioneddeptt FROM club_rule A,salary_management.emp_master C WHERE  A.MentorCode=C.employee_code AND `Open`<=NOW() AND Close>=NOW()  AND CourseCode IN('" + str[3] + "','0') AND `Session`='" + Session[Application.AMS.ToString()] + "'   ORDER BY CourseCode,ClubName  ", "Student");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Club
                    {
                        ClubName = dt.Rows[i]["ClubName"].ToString(),
                        ClubCode = dt.Rows[i]["ClubCode"].ToString(),
                        Close = dt.Rows[i]["Close"].ToString(),
                        Id = dt.Rows[i]["RefId"].ToString(),
                        Mentor = dt.Rows[i]["MentorName"].ToString(),
                        Open = dt.Rows[i]["santioneddeptt"].ToString(),
                        Session = dt.Rows[i]["Session"].ToString(),
                        CourseName = dt.Rows[i]["CourseName"].ToString(),
                        Selected = false,
                        ClubCategory = dt.Rows[i]["ClubCategory"].ToString(),
                        ClubTiming = dt.Rows[i]["ClubTime"].ToString(),
                        CulbType = dt.Rows[i]["ClubType"].ToString(),
                        Register = "No",
                    });
                }

                return Json(list, JsonRequestBehavior.DenyGet);
            }
        }

        [HttpPost]
        public ActionResult RegisterInClub(string[] ss)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            DataTable dt1 = ExecuteMe.Select("SELECT * FROM club_rule A,club_registration B where A.RefId=B.ClubRefId AND B.StudentID='" + Session["Student_ID"].ToString() + "' AND B.Session='" + Session[Application.AMS.ToString()] + "'", "Student");
            if (dt1.Rows.Count > 0)
            {
                return Content("Sorry !! Invalid Access");
            }
            else
            {
                for (int i = 0; i < ss.Length; i++)
                {
                    string[] s = ss[i].Split('#');
                    ExecuteMe.DeleteInsertUpdate("INSERT INTO club_registration(ClubRefId,StudentID,SubmitedOn,SubmitedFrom,Session) VALUES('" + s[0] + "','" + Session["Student_ID"].ToString() + "',now(),'" + Request.UserHostAddress + "','" + s[1] + "')", "Student");
                }

                return Content("You are successfully registered in club");
            }
        }

        public ActionResult MyAdvisor()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                string code = "";
                if (Request.QueryString["MyPass"] != null)
                {
                    DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlPayroll'", "Student");
                    if (Export.Decrypt(Request.QueryString["MyPass"].ToString()).Equals("FacultyAdvisor"))
                    {
                        DataTable d2 = ExecuteMe.Select("SELECT Employee_ID,first_name,emailid,contactno FROM bouquet_student_faculty A,salary_management.emp_master B WHERE A.Employee_ID=B.employee_code AND A.Student_ID='" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()) + "' AND A.Status='Active'", "Student");
                        if (d2.Rows.Count > 0)
                        {
                            ViewBag.Title1 = "My Facult Advisor Details";
                            ViewBag.Code = dtUrl.Rows[0][0].ToString() + "/assets/profiles/" + d2.Rows[0][0].ToString() + ".jpg";
                            ViewBag.advison = Export.ToTitle(d2.Rows[0][1].ToString());
                            ViewBag.email = d2.Rows[0][2].ToString();
                            ViewBag.contact = d2.Rows[0][3].ToString();
                        }
                    }
                    if (Export.Decrypt(Request.QueryString["MyPass"].ToString()).Equals("ClassAdvisor"))
                    {
                        DataTable d2 = ExecuteMe.Select("select A.Employee_ID,UPPER(Employee_Name) 'Name', CAST(IFNULL(Email_ID,'N/A') as CHAR) 'Email',CAST(IFNULL(Contact_No,'N/A') as CHAR) 'Contacts' from classadvisor_section A, section_master B,employee_master C where A.Employee_ID=C.Employee_ID AND A.Section_ID=B.Section_ID And B.Student_ID='" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()) + "';", "Student");
                        if (d2.Rows.Count > 0)
                        {
                            ViewBag.Title1 = "My Class Advisor Details";
                            ViewBag.Code = dtUrl.Rows[0][0].ToString() + "/assets/profiles/" + d2.Rows[0][0].ToString() + ".jpg";
                            ViewBag.advison = Export.ToTitle(d2.Rows[0][1].ToString());
                            ViewBag.email = d2.Rows[0][2].ToString();
                            ViewBag.contact = d2.Rows[0][3].ToString();
                        }
                    }
                    //DataTable d2 = ExecuteMe.Select("select A.Employee_ID,UPPER(Employee_Name) 'Name', CAST(IFNULL(Email_ID,'N/A') as CHAR) 'Email',CAST(IFNULL(Contact_No,'N/A') as CHAR) 'Contacts' from classadvisor_section A, section_master B,employee_master C where A.Employee_ID=C.Employee_ID AND A.Section_ID=B.Section_ID And B.Student_ID='" + Session["Student_ID"].ToString() + "';", "Student");
                }
                else
                {
                    ViewBag.Code = "No";
                }
                return View();
            }
        }

        public ActionResult AdvisorCommunication()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dtUrl = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlPayroll'", "Student");
                DataTable d2 = ExecuteMe.Select("SELECT Employee_ID,first_name FROM bouquet_student_faculty A,salary_management.emp_master B WHERE A.Employee_ID=B.employee_code AND A.Student_ID='" + Session["Student_ID"].ToString() + "' AND A.Status='Active';", "Student");
                if (d2.Rows.Count > 0)
                {
                    ViewBag.Code = dtUrl.Rows[0][0].ToString() + "/assets/profiles/" + d2.Rows[0][0].ToString() + ".jpg";
                    ViewBag.advison = Export.ToTitle(d2.Rows[0][1].ToString());
                    ViewBag.empCode = d2.Rows[0][0].ToString();
                    TempData["Code"] = d2.Rows[0][0].ToString();
                    TempData["Name"] = d2.Rows[0][1].ToString();
                }
                else
                {
                    ViewBag.Code = "";
                    ViewBag.advison = "";
                    ViewBag.empCode = "";
                    TempData["Code"] = null;
                    TempData["Name"] = null;
                }

                return View();
            }
        }
        [HttpPost]
        public ActionResult Communication()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<AdvisorComm> list = new List<AdvisorComm>();
            DataTable dt = ExecuteMe.Select("SELECT `Name`,Semester,Section,Message,CommunicateWith,CommunicationType,DATE_FORMAT(SendOn,'%d %b, %Y %r') 'SendOn',SendBy,SendByName,SendByRole FROM student_communication WHERE (CommunicateWith='Student' Or CommunicateWith='Faculty Advisor') and Student_ID='" + Session["Student_ID"].ToString() + "' AND `Session`='" + Session[Application.AMS.ToString()] + "' ", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string msgF = "left";
                if (dt.Rows[i]["SendByRole"].ToString() == "Student")
                {
                    msgF = "right";
                }
                list.Add(new AdvisorComm
                {
                    Sem = dt.Rows[i]["Semester"].ToString(),
                    Sec = dt.Rows[i]["Section"].ToString(),
                    Message = dt.Rows[i]["Message"].ToString(),
                    CommWith = dt.Rows[i]["CommunicateWith"].ToString(),
                    CommBy = dt.Rows[i]["SendBy"].ToString(),
                    CommType = dt.Rows[i]["CommunicationType"].ToString(),
                    SendByCode = dt.Rows[i]["SendByRole"].ToString(),
                    SendByName = dt.Rows[i]["SendByName"].ToString(),
                    SendByRole = dt.Rows[i]["SendByRole"].ToString(),
                    SendOn = dt.Rows[i]["SendOn"].ToString(),
                    MsgFlag = msgF,
                });
            }

            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult SendMessage(cPurpose comm)
        {
            if (Session["Student_Name"] == null)
            {
                return Content("SessionExpired");
            }
            if (comm.text != "" && comm.text != " ")
            {

                DataTable dt2 = ExecuteMe.Select("SELECT SUBSTRING_INDEX(Section_ID,'#',-1) 'Section',SUBSTRING_INDEX(SUBSTRING_INDEX(Section_ID,'#',2),'#',-1) 'Sem' FROM section_master WHERE Student_ID='" + Session["Student_ID"].ToString() + "'", "Student");
                string qur = "INSERT INTO student_communication(Student_ID,Name,Course,Semester,Section,Message,CommunicateWith,CommunicationType,Attachment,SendOn,SendBy,SendByName,SendByRole,SendFrom,Session,StudentToStaff) VALUES('" + Session["Student_ID"].ToString() + "','" + Export.ToTitle(TempData.Peek("Name").ToString()) + "','Faculty Advisor','" + dt2.Rows[0][1].ToString() + "','" + dt2.Rows[0][0].ToString() + "','" + Export.ToTitle(comm.text.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim()) + "','Faculty Advisor','Mail','',now(),'" + Session["Student_ID"].ToString() + "','" + Session["Student_Name"].ToString() + "','Student','" + Request.UserHostAddress + "','" + Session[Application.AMS.ToString()] + "','" + TempData.Peek("Code").ToString() + "')";
                ExecuteMe.DeleteInsertUpdate(qur, "Student");
            }
            return Content("ok");
        }

        public ActionResult CPICalculator()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                string sem = Session["Details"].ToString().Split('#')[2];
                DataTable dt = ExecuteMe.Select("SELECT distinct ROUND((CGP/CCredit),2) 'CPI',CCredit,CGP,Semester FROM result_cpi WHERE University_Roll_No='" + Session["Student_RNO"].ToString() + "' ORDER BY SemNum DESC", "Exam");
                if (dt.Rows.Count > 0)
                {
                    ViewBag.CPI = dt.Rows[0][0].ToString();
                    ViewBag.Credit = dt.Rows[0][1].ToString();
                    ViewBag.CGP = dt.Rows[0][2].ToString();
                    ViewBag.Sem = dt.Rows[0][3].ToString();
                }
                else
                {
                    ViewBag.CPI = "NA";
                }
                ViewBag.Sem = sem;
                return View();
            }
        }

        [HttpPost]
        public ActionResult GetCpiCalSubject()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<CPICalculatorM> list = new List<CPICalculatorM>();
            DataTable dtCheck = ExecuteMe.Select("SELECT * FROM result_last_update WHERE Semester='" + Session["Details"].ToString().Split('#')[2] + "' AND University_Roll_No='" + Session["Student_RNO"] + "' AND `Session`=(SELECT `Session` FROM gla_student_management.student_semester WHERE Student_ID=" + Session["Student_ID"] + ")", "Exam");
            if (dtCheck.Rows.Count == 0)
            {
                DataTable dt = ExecuteMe.Select("SELECT Subject_Code,Subject_Name,Credit,Type FROM student_register A,subject_master B WHERE SUBSTRING_INDEX(Register_ID,'#',-1)=B.Subject_Code AND Student_ID='" + Session["Student_ID"].ToString() + "' And NoTransferToExam=0 ORDER BY Type DESC,Subject_Code", "Student");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CPICalculatorM cal = new CPICalculatorM();
                    cal.Creadit = Convert.ToInt32(dt.Rows[i]["Credit"].ToString());
                    cal.SubCode = dt.Rows[i]["Subject_Code"].ToString();
                    cal.SubName = dt.Rows[i]["Subject_Name"].ToString();

                    DataTable dtC = ExecuteMe.Select("SELECT * FROM student_semester_exam where `Session`='" + Session[Application.EMS.ToString()] + "' and Semester='" + Session["Details"].ToString().Split('#')[2] + "' and Student_ID='" + Session["Student_ID"].ToString() + "';", "Exam");
                    List<DropdownTextValue> gp = new List<DropdownTextValue>();
                    if (dtC.Rows.Count > 0)
                    {
                        DataTable dt2 = ExecuteMe.Select("SELECT distinct B.grade,B.grade_point FROM marks_grade_relation_rule B WHERE B.RuleRefNo='" + dtC.Rows[0]["RuleRefNo"].ToString() + "' And B.RuleType='Grade' AND RuleForSubject='" + dt.Rows[i]["Type"].ToString() + "' And grade not in (Select 'F' from marks_grade_relation_rule where RuleRefNo='" + dtC.Rows[0]["RuleRefNo"].ToString() + "' And RuleType='DoNotCountFail' And grade_point=1)", "Exam");
                        TempData["RefNO"] = dtC.Rows[0]["RuleRefNo"].ToString();

                        for (int j = 0; j < dt2.Rows.Count; j++)
                        {
                            gp.Add(new DropdownTextValue
                            {
                                Text = dt2.Rows[j]["grade"].ToString(),
                                Value = dt2.Rows[j]["grade_point"].ToString(),
                            });
                        }
                    }
                    cal.DropDown = gp;
                    list.Add(cal);
                }
            }

            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult LoadExamIns()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<CpiCalInstruction> list = new List<CpiCalInstruction>();
            try
            {
                DataTable dt = ExecuteMe.Select("Select RuleName,RuleForSubject,Show_Title,lower_marks,upper_marks,grade,grade_point,grade_description from marks_grade_relation_rule where Student_Show=1 And RuleRefNo='" + TempData.Peek("RefNO").ToString() + "'", "Exam");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new CpiCalInstruction
                    {
                        Grade = dt.Rows[i]["grade"].ToString(),
                        GradePoint = dt.Rows[i]["grade_point"].ToString(),
                        GradeDesc = dt.Rows[i]["grade_description"].ToString(),
                        LMarks = dt.Rows[i]["lower_marks"].ToString(),
                        RuleSubject = dt.Rows[i]["RuleForSubject"].ToString(),
                        Title = dt.Rows[i]["Show_Title"].ToString(),
                        UMarks = dt.Rows[i]["upper_marks"].ToString(),
                    });
                }
            }
            catch (Exception sx) { }
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        public ActionResult BookMeeting()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult GetMeetingDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Sorry !! Something is going to be wrong ");
            }
            DataTable dt = ExecuteMe.Select("Select PAId,MeetingEntryId,ReferenceNo,`Status`,EntryByName,DATE_FORMAT(MeetingDate,'%d %b, %y') 'FromDate',MeetingSlot,MeetingArea,MeetingRemark,DATE_FORMAT(EntryOn,'%d %b, %y %h:%i %p') 'AppDate',RecByCode,RecStatus,RecByName,IFNULL(DATE_FORMAT(RecDoneOn,'%d %b'),'NA') 'RecOn',AppByCode,AppStatus,AppByName,IFNULL(DATE_FORMAT(AppDoneOn,'%d %b'),'NA') 'AppOn',MeetToName,MeetToDesgination,PAName,PAContactNo,if(`Status` in ('Expired','Cancelled','Expired'),CONCAT(`Status`,' By : ',SUBSTRING_INDEX(CancelBy,'#',-1),'<br/>',CancelReason),'') 'CancelReason',CONCAT(UserBranch,' : ',UserSemester) 'Cat',CONCAT('Sec : ',IF(UserSection='','NA',UserSection)) 'Sec',IF(MeetingDate=DATE(now()),1,0) 'Td',IF(DATE(now())<MeetingDate,'Y','N') 'AC' from meeting_approval where `Status`!='Deleted' AND `Session`='" + DateTime.Now.Year + "' AND UserId='" + Session["Student_ID"].ToString() + "' ORDER BY MeetingDate desc,MeetingStartOn DESC", "Diary");
            List<BookMeetingDetails> list = new List<BookMeetingDetails>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new BookMeetingDetails
                {
                    MeetId = dt.Rows[i]["MeetingEntryId"].ToString(),
                    RefId = dt.Rows[i]["ReferenceNo"].ToString(),
                    Status = dt.Rows[i]["Status"].ToString(),
                    InitBy = dt.Rows[i]["EntryByName"].ToString(),
                    InitOn = dt.Rows[i]["AppDate"].ToString(),
                    Purpose = dt.Rows[i]["MeetingRemark"].ToString(),
                    AppBy = dt.Rows[i]["AppByName"].ToString(),
                    AppStatus = dt.Rows[i]["AppStatus"].ToString(),
                    AppOn = dt.Rows[i]["AppOn"].ToString(),
                    RecBy = dt.Rows[i]["RecByName"].ToString(),
                    RecStatus = dt.Rows[i]["RecStatus"].ToString(),
                    RecOn = dt.Rows[i]["RecOn"].ToString(),
                    CntPerId = dt.Rows[i]["PAId"].ToString(),
                    CntPerCnt = dt.Rows[i]["PAContactNo"].ToString(),
                    CntPerName = dt.Rows[i]["PAName"].ToString(),
                    MeetingOn = dt.Rows[i]["FromDate"].ToString(),
                    MeetingTime = dt.Rows[i]["MeetingSlot"].ToString(),
                    MeetWith = dt.Rows[i]["MeetToName"].ToString(),
                    MeetWithDesg = dt.Rows[i]["MeetToDesgination"].ToString(),
                    AC = dt.Rows[i]["AC"].ToString(),
                    Reason = dt.Rows[i]["CancelReason"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult DeleteMeeting(cPurpose cc)
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Sorry !! Something is going to be wrong ");
            }
            string[] ss = cc.text.Split('#');
            DataTable dt = ExecuteMe.Select("SELECT * FROM meeting_approval WHERE  ReferenceNo='" + ss[3] + "' AND (`Status`='Pending' OR (`Status`='Approved' AND DATE(now())<MeetingDate))", "Diary");
            if (dt.Rows.Count > 0)
            {
                if (ss[0].ToString() == "Approved")
                {
                    string sss = "update meeting_approval  set CancelBy='" + Session["Student_ID"].ToString() + "#Self',CancelFrom='" + Request.UserHostAddress + "',CancelOn=now(),CancelReason='" + Export.ToTitle(ss[4].Trim().Replace("\"", "\\\"").Replace("'", "\\'").ToLower()) + "',`Status`='Cancelled'  where ReferenceNo=" + ss[3];
                    ExecuteMe.DeleteInsertUpdate(sss, "Diary");
                }
                else
                {
                    string query = "update meeting_approval set `Status`='Deleted',DeletedOn=now(),DeletedBy='" + Session["Student_ID"].ToString() + "#" + Export.ToTitle(ss[4].ToString().ToLower()) + "',DeletedFrom='" + System.Web.HttpContext.Current.Request.UserHostAddress + "' where  ReferenceNo=" + ss[3];
                    ExecuteMe.DeleteInsertUpdate(query, "Diary");
                }
            }
            else
            {
                return Content("Sorry !! Something is going to be wrong ");
            }
            return Content("Meeting Request is Successfully Deleted.");
        }

        protected static string GenerateHash(string id, string selfPAcode, string type, string SelfOrPA)
        {
            string refpat = "";
            {
                string q = "Select CAST(now() as CHAR)";
                DataTable dtn1 = ExecuteMe.Select(q, "Diary");
                refpat = id + "|" + selfPAcode + "|" + type + "|" + SelfOrPA + "|" + dtn1.Rows[0][0].ToString();
                return Export.Encrypt(refpat);
            }
        }

        [HttpPost]
        public ActionResult BookMeetPopup()
        {
            if (Session["Student_Name"] == null)
            {
                return Content("Sorry! Error During Request Processing...");
            }
            string respo = GenerateHash(Session["Student_ID"].ToString(), "Self", "Student", "No");
            if (respo != "")
            {
                return Content("Ok:/Appointment/appointment.aspx?QRT=" + respo);
            }
            else
            {
                return Content("Sorry! Error During Request Processing...");
            }
        }

        public ActionResult Syllabus()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }

        }

        [HttpPost]
        public ActionResult GetSyllabus()
        {

            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<SyllabusM> list = StudentRepository.GetSyllabus((Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()));
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        public ActionResult CourseSummery()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {

                if (Export.BarrierStatus("Exam") && Export.CheckCbcsStudent())
                {
                    return View();
                }
                else
                {
                    return Redirect("/MyAccount/Lock");
                }
            }
        }

        [HttpPost]
        public ActionResult GetCourseSUmmeryData()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<object> list = new List<object>();
            List<object> list2 = new List<object>();
            List<object> listCrDetails = new List<object>();
            List<int> earn = new List<int>();
            List<int> total = new List<int>();
            List<string> cat = new List<string>();
            DataTable dt = ExecuteMe.Select("SELECT DISTINCT B.Category,B.MinCredit,B.CategoryCode,A.Course_Code,B.TotalCredit,B.MaxCredit,B.MinSubject FROM  glauexam.student_semester_exam A,gla_student_management.bouquet_categories B  WHERE A.CBCSCatRefNo=B.ReferenceNo AND A.University_Roll_No='" + Session["Student_RNO"].ToString() + "' and B.CategoryStatus='Active' ", "Student");
            DataTable dtR = ExecuteMe.Select("SELECT A.Subject_Code,B.Subject_Name,B.Credit,A.Semester,A.Grade_Point,A.Grade,A.Category,LEFT(B.Type,1) 'Type' FROM result_sem_i_copy A,subject_master_final B WHERE A.Subject_Code=B.Subject_Code AND A.University_Roll_No='" + Session["Student_RNO"].ToString() + "' UNION SELECT A.Subject_Code,B.Subject_Name,B.Credit,A.Semester,A.Grade_Point,A.Grade,A.Category,LEFT(B.Type,1) 'Type' FROM result_sem_ii_copy A,subject_master_final B WHERE A.Subject_Code=B.Subject_Code AND A.University_Roll_No='" + Session["Student_RNO"].ToString() + "' UNION SELECT A.Subject_Code,B.Subject_Name,B.Credit,A.Semester,A.Grade_Point,A.Grade,A.Category,LEFT(B.Type,1) 'Type' FROM result_sem_iii_copy A,subject_master_final B WHERE A.Subject_Code=B.Subject_Code AND A.University_Roll_No='" + Session["Student_RNO"].ToString() + "' UNION SELECT A.Subject_Code,B.Subject_Name,B.Credit,A.Semester,A.Grade_Point,A.Grade,A.Category,LEFT(B.Type,1) 'Type' FROM result_sem_iv_copy A,subject_master_final B WHERE A.Subject_Code=B.Subject_Code AND A.University_Roll_No='" + Session["Student_RNO"].ToString() + "'", "Exam");
            DataTable myDt = new DataTable();
            myDt.Clear();
            myDt.Columns.Add("Semester");
            myDt.Columns.Add("SubjectCode");
            myDt.Columns.Add("SubjectName");
            myDt.Columns.Add("Category");
            myDt.Columns.Add("Grade");
            myDt.Columns.Add("GradePoint", typeof(Int32));
            myDt.Columns.Add("Credit", typeof(Int32));

            foreach (DataRow DR in dtR.Rows)
            {
                DataRow dr = myDt.NewRow();
                dr["Semester"] = DR["Semester"];
                dr["SubjectCode"] = DR["Subject_Code"];
                dr["SubjectName"] = DR["Subject_Name"];
                dr["Category"] = DR["Category"];
                dr["Grade"] = DR["Grade"];
                dr["GradePoint"] = DR["Grade_Point"];
                dr["Credit"] = DR["Credit"];
                myDt.Rows.Add(dr);
                listCrDetails.Add(new
                {
                    Semester = DR["Semester"],
                    SubjectCode = DR["Subject_Code"],
                    SubjectName = DR["Subject_Name"],
                    Category = Convert.ToString(DR["Category"]).Replace('@', '#'),
                    Grade = DR["Grade"],
                    GradePoint = DR["Grade_Point"],
                    Type = DR["Type"],
                    Credit = Convert.ToInt32(DR["Credit"]),
                });
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                int ecr = myDt.AsEnumerable().Where(item => item.Field<string>("Category") == (dt.Rows[i]["Category"].ToString() + "@" + dt.Rows[i]["CategoryCode"].ToString()) && item.Field<string>("Grade") != "F").Sum(item => item.Field<int>("Credit"));
                int esub = myDt.AsEnumerable().Where(item => item.Field<string>("Category") == (dt.Rows[i]["Category"].ToString() + "@" + dt.Rows[i]["CategoryCode"].ToString()) && item.Field<string>("Grade") != "F").Count();
                earn.Add(ecr);
                total.Add(Convert.ToInt32(dt.Rows[i]["MinCredit"].ToString()));
                cat.Add(dt.Rows[i]["Category"].ToString());
                list.Add(new
                {
                    Category = dt.Rows[i]["Category"],
                    CategoryCode = dt.Rows[i]["Category"] + "#" + dt.Rows[i]["CategoryCode"],
                    ReqCr = dt.Rows[i]["MinCredit"],
                    ReqSub = dt.Rows[i]["MinSubject"],
                    ErnCr = ecr,
                    ErnSub = esub,
                    StudyCr = 0,
                    StudySub = 0,
                    BalCr = (Convert.ToInt32(dt.Rows[i]["MinCredit"]) - ecr) <= 0 ? 0 : (Convert.ToInt32(dt.Rows[i]["MinCredit"]) - ecr),
                    BalSub = (Convert.ToInt32(dt.Rows[i]["MinSubject"]) - esub) <= 0 ? 0 : (Convert.ToInt32(dt.Rows[i]["MinSubject"]) - esub),
                });
            }

            list2.Add(new
            {
                earnL = earn,
                totalL = total,
                catL = cat,
            });

            DataTable dtC = ExecuteMe.Select("SELECT A.MSubjectCategory,B.Subject_Code,B.Subject_Name,B.Credit,LEFT(B.Type,1) 'Type' FROM student_subject_map A,subject_master_final B WHERE A.MSubject_Code=B.Subject_Code AND A.University_Roll_No='" + Session["Student_RNO"].ToString() + "' AND A.MSemester='" + Session["Details"].ToString().Split('#')[2] + "' AND (A.MSubjectCategory!='')", "Exam");
            List<object> listCS = new List<object>();
            foreach (DataRow dr in dtC.Rows)
            {
                listCS.Add(new
                {
                    Category = dr["MSubjectCategory"],
                    Code = dr["Subject_Code"],
                    Name = dr["Subject_Name"],
                    Type = dr["Type"],
                    Credit = Convert.ToInt32(dr["Credit"]),
                });
            }
            return Json(new { tlist = list, glist = list2, crlist = listCrDetails, cslist = listCS }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult ExternalVisit()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult ExternalVBasic()
        {

            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<string> type = new List<string>();
            DataTable dt = ExecuteMe.Select("SELECT Text FROM othervalues WHERE Type='External Visit' ORDER BY Text", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                type.Add(dt.Rows[i]["Text"].ToString());
            }
            DataTable dt2 = ExecuteMe.Select("SELECT CAST(CONCAT(first_name,' [',deisgnation,'] @',santioneddeptt) AS CHAR) 'Text',employee_code 'Value' FROM salary_management.emp_master WHERE `status`='Active' AND staff_type IN('TEACHING','NON TEACHING');", "Student");
            List<DropdownTextValue> emp = new List<DropdownTextValue>();
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                emp.Add(new DropdownTextValue
                {
                    Text = Export.ToTitle(dt2.Rows[i]["Text"].ToString()),
                    Value = dt2.Rows[i]["Value"].ToString(),
                });
            }
            DataTable dt3 = ExecuteMe.Select("SELECT District City FROM stateanddistrict WHERE Country='INDIA' ORDER BY City", "Student");
            List<string> city = new List<string>();
            for (int i = 0; i < dt3.Rows.Count; i++)
            {
                city.Add(dt3.Rows[i]["City"].ToString());
            }
            return Json(new { typel = type, empl = emp, cityl = city }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult ExternalVisitSubmit(ExternalVisitM e)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string edt = e.EventDate.Split('/')[2] + "-" + e.EventDate.Split('/')[0] + "-" + e.EventDate.Split('/')[1];
            string leave = "";
            if (e.AcademicLeaveReq == "2")
            {
                leave = e.AcademicLeaveReq == "1" ? "'No'" : "'Yes'" + ",'" + e.DateFrom.Split('/')[2] + "-" + e.DateFrom.Split('/')[0] + "-" + e.DateFrom.Split('/')[1] + "','" + e.DateTo.Split('/')[2] + "-" + e.DateTo.Split('/')[0] + "-" + e.DateTo.Split('/')[1] + "'";
            }
            else
            {
                leave = e.AcademicLeaveReq == "1" ? "'No'" : "'Yes'";
                leave += ",NULL,NULL";
            }

            string sub = "'" + Session["Student_ID"].ToString() + "','" + e.Type + "','" + e.City + "','" + edt + "','" + e.ExternalPersonName + "','" + e.ExternalPersonContact + "','" + e.Address.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "'," + leave + ",'" + e.ApprovedBy + "','" + e.RecomendedBy + "',NOW(),'" + Request.UserHostAddress + "','" + Session[Application.AMS.ToString()] + "','" + Session["Details"].ToString().Split('#')[3] + "'";
            string query = "INSERT INTO external_visit(Student_ID,EvenType,EventCity,EventDate,ExternalPersonName,ExternalPersonContact,Address,AcademicLeaveReq,LeaveFrom,LeaveTo,ApprovedBy,RecommendedBy,ApplyOn,ApplyFrom,Session,CourseCode) VALUES(" + sub + ")";
            ExecuteMe.DeleteInsertUpdate(query, "Student");
            DataTable dt = ExecuteMe.Select("SELECT Id FROM external_visit WHERE Student_ID='" + Session["Student_ID"].ToString() + "' ORDER BY Id DESC LIMIT 0,1", "Student");
            Session["VisitId"] = dt.Rows[0][0].ToString();
            return Content("");
        }
        [HttpPost]
        public ActionResult GetExternalVisitDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<ExternalVisitM> list = new List<ExternalVisitM>();
            DataTable dt = ExecuteMe.Select("SELECT Cast(CONCAT(EID,'.pdf') as CHAR) 'Att', EvenType,EventCity,DATE_FORMAT(EventDate,'%d,%b %Y') 'EventDate',ExternalPersonName,ExternalPersonContact,Address,AcademicLeaveReq,DATE_FORMAT(LeaveFrom,'%d,%b %Y') 'LeaveFrom',DATE_FORMAT(LeaveTo,'%d,%b %Y') 'LeaveTo',ApprovedBy,ApprovedStatus,DATE_FORMAT(ApprovedOn,'%d,%b %Y') 'ApprovedOn',RecommendedBy,RecommendedStatus,DATE_FORMAT(RecommendedOn,'%d,%b %Y') 'RecommendedOn',DATE_FORMAT(ApplyOn,'%d,%b %Y') 'ApplyOn' FROM external_visit WHERE Student_ID='" + Session["Student_ID"].ToString() + "' ORDER BY ApplyOn DESC", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new ExternalVisitM
                {
                    Att = dt.Rows[i]["Att"].ToString(),
                    Type = dt.Rows[i]["EvenType"].ToString(),
                    City = dt.Rows[i]["EventCity"].ToString(),
                    EventDate = dt.Rows[i]["EventDate"].ToString(),
                    ExternalPersonName = dt.Rows[i]["ExternalPersonName"].ToString(),
                    ExternalPersonContact = dt.Rows[i]["ExternalPersonContact"].ToString(),
                    AcademicLeaveReq = dt.Rows[i]["AcademicLeaveReq"].ToString(),
                    Address = dt.Rows[i]["Address"].ToString(),
                    ApprovedBy = dt.Rows[i]["ApprovedBy"].ToString(),
                    ApprovedStatus = dt.Rows[i]["ApprovedStatus"].ToString(),
                    ApprovedOn = dt.Rows[i]["ApprovedOn"].ToString(),
                    RecomendedBy = dt.Rows[i]["RecommendedBy"].ToString(),
                    RecomendedStatus = dt.Rows[i]["RecommendedStatus"].ToString(),
                    RecomendedOn = dt.Rows[i]["RecommendedOn"].ToString(),
                    DateFrom = dt.Rows[i]["LeaveFrom"].ToString(),
                    DateTo = dt.Rows[i]["LeaveTo"].ToString(),
                    ApplyOn = dt.Rows[i]["ApplyOn"].ToString(),
                });
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        public ActionResult Grievance()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        [HttpPost]
        public ActionResult GetGrievanceBasic()
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }

            List<TryParam> place = new List<TryParam>();
            string isHosteler = "'HostlerDayScholar'", hostel = "No";

            string hostelDataTransferSession = Export.GetHostelSession(HostelSessionType.DataTransferSession);

            if (Export.CheckHosteler(Session["Student_RNO"].ToString(), hostelDataTransferSession))
            {
                isHosteler = "'HostlerDayScholar','Hostler'";
                DataTable dtHostel = ExecuteMe.Select("SELECT hname,floor,roomno FROM hostel.hostelmaster where regno='" + Session["Student_RNO"].ToString() + "' AND `session`='" + hostelDataTransferSession + "'", "Hostel");
                hostel = dtHostel.Rows[0]["hname"].ToString() + "#" + dtHostel.Rows[0]["roomno"].ToString();
            }

            DataTable dt = ExecuteMe.Select("SELECT c1.department,c1.complaint_type,c1.ComplaintFor,c1.Tagline FROM complaint_type c1,complaint_permission c2 where c1.department=c2.ComplaintType and htype IN (" + isHosteler + ") and c1.complaint_type=c2.ComplaintSubType and c2.`Status`='Active' GROUP BY c1.complaint_type,c1.department  ORDER BY c1.department,c1.complaint_type", "HostelR");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                place.Add(new TryParam
                {
                    Text = dt.Rows[i]["ComplaintFor"].ToString(),
                    SubText = dt.Rows[i]["department"].ToString(),
                    Value = dt.Rows[i]["complaint_type"].ToString(),
                    Tagline = dt.Rows[i]["Tagline"].ToString(),
                });
            }
            List<string> type = new List<string>();
            DataTable dtType = ExecuteMe.Select("SELECT department FROM complaint_department WHERE type='Academic Block'", "HostelR");
            for (int i = 0; i < dtType.Rows.Count; i++)
            {
                type.Add(dtType.Rows[i][0].ToString());
            }
            return Json(new { place = place, type = type, hostel = hostel }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult GrievanceTypeChange(DropdownTextValue dd)
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            List<string> list = new List<string>();
            if (dd.Text != "")
            {
                DataTable dt = ExecuteMe.Select("SELECT DISTINCT department FROM complaint_type WHERE complaint_type='" + dd.Text + "'", "HostelR");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(dt.Rows[i]["department"].ToString());
                }
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult GrievanceSubmit(GrievanceS g)
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            try
            {
                string sid = Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString();

                DataTable dtb = ExecuteMe.Select("SELECT A.Course,B.Lib_Code,A.Semester,A.`Name`,A.FatherName,A.Gender,MobS,MobF,B.Mother_Name,B.Per_District,B.Per_HNO,MySem,MyCourseCode,A.MEmail FROM gla_student_management.registrations A,gla_student_management.student_master B WHERE A.ID=B.Student_ID AND A.ID='" + sid + "'", "Student");
                string course = "", branch = "";
                if (dtb.Rows[0]["Course"].ToString().Contains('-'))
                {
                    if (dtb.Rows[0]["Course"].ToString() == "MBA - FB")
                    {
                        course = dtb.Rows[0]["Course"].ToString();
                        branch = dtb.Rows[0]["Course"].ToString();
                    }
                    else
                    {
                        string[] str2 = dtb.Rows[0]["Course"].ToString().Split('-');
                        course = str2[0].Trim();
                        branch = str2[1].Trim();
                    }
                }
                else
                {
                    course = dtb.Rows[0]["Course"].ToString();
                    branch = dtb.Rows[0]["Course"].ToString();
                }
                DataTable dtP = ExecuteMe.Select("SELECT * FROM complaint WHERE complaint_type='" + g.place + "' AND complaint_subtype='" + g.type + "' and complainttype='" + g.from + "'  AND `status`='Request' AND univroll='" + Session["Student_RNO"] + "'", "HostelR");
                if (dtP.Rows.Count == 0)
                {
                    string head = "", data = "", hostelType = "";
                    hostelType = g.locationType;
                    //if (g.locationType == "Hostel") {
                    //    if (dtb.Rows[0]["Gender"].ToString().ToLower() == "male")
                    //    {
                    //        hostelType = "Boys Hostel";
                    //    }
                    //    else {
                    //        hostelType = "Girls Hostel";
                    //    }
                    //}
                    string checkid = DateTime.Now.ToString("yyyyMMddHHmmss");
                    head += "userip,lastupdatedon,name,course,branch,year,mbno,hname,roomno,loctype,type,complainttype,email";
                    data += "'" + Request.UserHostAddress + "',now(),'" + dtb.Rows[0]["Name"] + "','" + course + "','" + branch + "','" + dtb.Rows[0]["Semester"] + "','" + dtb.Rows[0]["MobS"] + "','" + g.location + "','" + g.roomno + "','" + hostelType + "','Student','" + g.from + "','" + dtb.Rows[0]["MEmail"] + "'";

                    head += ",complaint_type,complaint_subtype,remarks,complaint_date,complaintip";
                    data += ",'" + g.place + "','" + g.type + "','" + g.remark.Replace("'", "`") + "',now(),'" + Request.UserHostAddress + "'";

                    head += ",status,univroll,district,msgstatus,comyear";
                    data += ",'Request','" + Session["Student_RNO"] + "','','0',YEAR(now())";

                    head += ",complainthtml,complaintfile,complaintid,priority";
                    data += ",'" + g.remark.Replace("'", "`") + "','" + g.ext + "','" + checkid + "','" + g.req + "'";


                    ExecuteMe.DeleteInsertUpdate("insert into complaint(" + head + ") VALUES (" + data + ")", "HostelR");
                    Export.ChangeAuthorities(checkid);

                    try
                    {
                        Export.SendMailNewComplaint(checkid);
                    }
                    catch (Exception ex) { }

                    return Content("OK#" + checkid);
                }
                else
                {
                    return Content("Please wait, Your previous grievance still in `Request` stage");
                }
            }
            catch (Exception ex)
            {
                return Content("Sorry !! Some problem occured.Please try after some time.");
            }
        }
        [HttpPost]
        public ActionResult GetGrievanceDetails()
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT student_feedback_status,student_feedback_remark,link,id,`name`,`year`,hname,roomno,complaint_type,complaint_subtype,remarks,DATE_FORMAT(complaint_date,'%d %b, %Y %h:%i %p') 'complaint_date2',student_feedback,emp_remarks,empname,DATE_FORMAT(completiondate,'%d %b, %Y %h:%i %p') 'completiondate',meettime,required,complainttype, `status`,complaintid,officerchat FROM complaint WHERE  univroll='" + Session["Student_RNO"] + "' order by complaint_date desc LIMIT 0,10", "HostelR");
            List<object> list = new List<object>();

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                List<object> listChat = new List<object>();
                DataTable dtComm = ExecuteMe.Select("SELECT Userid,Username,UserType,Message,DATE_FORMAT(OnDate,'%d %b, %Y %h:%i %p') 'On' FROM complaint_chat WHERE Complaintid='" + dt.Rows[i]["complaintid"] + "'", "HostelR");
                for (int j = 0; j < dtComm.Rows.Count; j++)
                {
                    listChat.Add(new
                    {
                        Message = dtComm.Rows[j]["Message"].ToString(),
                        SendOn = dtComm.Rows[j]["On"].ToString(),
                        Code = dtComm.Rows[j]["Userid"].ToString(),
                        Name = dtComm.Rows[j]["Username"].ToString(),
                        MsgFlag = dtComm.Rows[j]["UserType"].ToString() == "User" ? "right" : "Left",
                    });
                }
                list.Add(new
                {
                    Comm = listChat,
                    id = dt.Rows[i]["id"].ToString(),
                    cmpdate = dt.Rows[i]["complaint_date2"].ToString(),
                    empname = Export.ToTitle(dt.Rows[i]["empname"].ToString()),
                    empremark = Export.ToTitle(dt.Rows[i]["emp_remarks"].ToString()),
                    from = dt.Rows[i]["complainttype"].ToString(),
                    place = dt.Rows[i]["hname"].ToString(),
                    remark = Export.ToTitle(dt.Rows[i]["remarks"].ToString()),
                    req = dt.Rows[i]["required"].ToString(),
                    roomno = dt.Rows[i]["roomno"].ToString(),
                    status = dt.Rows[i]["status"].ToString(),
                    studentfeedback = Export.ToTitle(dt.Rows[i]["student_feedback_remark"].ToString()),
                    rating = dt.Rows[i]["student_feedback"].ToString(),
                    subtype = dt.Rows[i]["complaint_subtype"].ToString(),
                    type = dt.Rows[i]["complaint_type"].ToString(),
                    completeDt = dt.Rows[i]["completiondate"].ToString(),
                    //related = dt.Rows[i]["complaint_related"].ToString(),
                    link = dt.Rows[i]["link"].ToString(),
                    comId = dt.Rows[i]["complaintid"],
                    notification = dt.Rows[i]["officerchat"],
                    feedbackStatus = dt.Rows[i]["student_feedback_status"].ToString()
                });
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult GrievanceSubmitFeedback(MyParameter dd)
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            if (dd.P1 == null) dd.P1 = "";
            ExecuteMe.DeleteInsertUpdate("UPDATE complaint SET student_feedback_remark='" + dd.P1.Replace("'", "`") + "',student_feedback_on=now(),student_feedback='" + dd.P3 + "',student_feedback_status='" + dd.P4 + "' WHERE id='" + dd.P2 + "'", "HostelR");
            ExecuteMe.DeleteInsertUpdate("INSERT INTO complaint_chat(Complaintid,ComStatus,Userid,Username,UserType,UserRole,UserDesig,Message,OnDate,OnIpaddress) VALUES('" + dd.P2 + "','Feedback','" + Session["Student_RNO"] + "','" + Session["Student_Name"] + "','User','Student','Student','" + dd.P4 + " : " + dd.P1.Replace("'", "`") + "',now(),'" + Request.UserHostAddress + "')", "HostelR");
            return Content("");
        }

        [HttpPost]
        public ActionResult ChatComment(MyParameter dd)
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            ExecuteMe.DeleteInsertUpdate("INSERT INTO complaint_chat(Complaintid,ComStatus,Userid,Username,UserType,UserRole,UserDesig,Message,OnDate,OnIpaddress) VALUES('" + dd.P2 + "','" + dd.P3 + "','" + Session["Student_RNO"] + "','" + Session["Student_Name"] + "','User','Student','Student','" + dd.P1.Replace("'", "").Replace("#", "") + "',now(),'" + Request.UserHostAddress + "')", "HostelR");
            ExecuteMe.DeleteInsertUpdate("update complaint set userchat=userchat+1,officerchat=0 where complaintid='" + dd.P2 + "'", "HostelR");
            return Content("");
        }
        [HttpPost]
        public ActionResult ResetGrievencaeOfficerChat(MyParameter dd)
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            ExecuteMe.DeleteInsertUpdate("update complaint set officerchat=0 where complaintid='" + dd.P1 + "'", "HostelR");
            return Content("");
        }

        [HttpPost]
        public ActionResult GetStuDetails()
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            DataTable dt = ExecuteMe.Select("SELECT Corr_Mob_Student,Father_Email,Mother_Email,Email,Corr_Mob_Father,B.Col4 FROM student_master A,student_admission_extra_details B WHERE A.Student_ID=B.Student_ID AND A.Student_ID='" + Session["Student_ID"].ToString() + "' ", "Student");
            List<object> list = new List<object>();
            if (dt.Rows.Count > 0)
            {
                list.Add(new
                {
                    Contact = dt.Rows[0]["Corr_Mob_Student"].ToString(),
                    FEmail = dt.Rows[0]["Father_Email"].ToString(),
                    MEmail = dt.Rows[0]["Mother_Email"].ToString(),
                    SEmail = dt.Rows[0]["Email"].ToString(),
                    fContact = dt.Rows[0]["Corr_Mob_Father"].ToString(),
                    mContact = dt.Rows[0]["Col4"].ToString(),
                });
            }
            DataTable dtC = ExecuteMe.Select("SELECT Text FROM othervalues WHERE Type='Category'", "Student");
            List<string> listC = new List<string>();
            for (int i = 0; i < dtC.Rows.Count; i++)
            {
                listC.Add(dtC.Rows[i]["Text"].ToString());
            }
            DataTable dtR = ExecuteMe.Select("SELECT Text FROM othervalues WHERE Type='Religion'", "Student");
            List<string> listR = new List<string>();
            for (int i = 0; i < dtR.Rows.Count; i++)
            {
                listR.Add(dtR.Rows[i]["Text"].ToString());
            }
            return Json(new { list = list, catlist = listC, rlist = listR }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult UpdateStudent(UpdateStudentDetails s)
        {
            try
            {
                DataTable dt = ExecuteMe.Select("select * from student_updated_details where UniversityRoll='" + Session["Student_RNO"].ToString() + "'", "Student");
                if (dt.Rows.Count == 0)
                {
                    string subS = "'" + Session["Student_RNO"].ToString() + "','" + s.sCat + "','" + s.sReg + "','" + s.sContact + "','" + s.sEmail + "','" + s.sPWD + "','" + s.fEmail + "','" + s.fIncome + "','" + s.fPan + "','" + s.mEmail + "','" + s.mIncome + "','" + s.mPan + "',NOW(),'" + Request.UserHostAddress + "','" + Session["Student_ID"].ToString() + "','" + s.fContact + "','" + s.mContact + "'";
                    string query = "INSERT into student_updated_details(UniversityRoll,Category,Religion,StudentContact,StudentPersonalEmail,PWD,FatherEmail,FatherInconTaxPayee,FatherPAN,MotherEmail,MotherIncomeTaxPayee,MotherPAN,SubmitedOn,SubmitedFrom,Student_ID,FatherContact,MotherContact) VALUES(" + subS + ")";
                    ExecuteMe.DeleteInsertUpdate(query, "Student");

                    //ExecuteMe.DeleteInsertUpdate("update student_master set Category='"+s.sCat.ToUpper()+"', Corr_Mob_Student='"+s.sContact+"',Father_Email='"+s.fEmail+"',Mother_Email='"+s.mEmail+"',Email='"+s.sEmail+"' where Student_ID='" + Session["Student_ID"].ToString() + "'", "Student");
                    return Content("Your record successfully updated");
                }
            }
            catch (Exception ex)
            {
                return Content("Some Problem Occured.Please try After Some Time.");
            }
            return Content("Some Problem Occured.Please try After Some Time.");
        }

        [HttpPost]
        public ActionResult SendOtp(cPurpose c)
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            Random generator = new Random();
            String r = generator.Next(100000, 1000000).ToString("D6");
            string fr = Export.messagesenders(c.text.Trim(), "Dear, Your 6-Digit OTP For Verification is " + r + " valid for next 5 Minutes. GLAU");
            if (fr.Contains("Sorry"))
            {
                return Content(fr);
            }
            if (fr.Contains("Success"))
            {
                return Content("myK:" + r);
            }
            return Content("Sorry! Some Problem Occured.Please Try After Some Time.");
        }

        public ActionResult SendOtpWithparam(string no, string type, string subtype, string reason)
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }
            DataTable dt;
            if (type == "Personal Details Update")
            {
                dt = ExecuteMe.Select("SELECT * FROM tbl_studentrequestemployee WHERE RollNo='" + Session["Student_RNO"].ToString() + "' and Type='" + type + "' and SubType='" + subtype + "' and ExtraColumn2='" + reason.Replace("'", "''") + "'  and RecordStatus='Entry' and RequestStatus='Pending'", "Student");
            }
            else
            {
                dt = ExecuteMe.Select("SELECT * FROM tbl_studentrequestemployee WHERE RollNo='" + Session["Student_RNO"].ToString() + "' and Type='" + type + "' and SubType='" + subtype + "'  and RecordStatus='Entry' and RequestStatus='Pending'", "Student");
            }
            if (dt.Rows.Count > 0)
            {
                return Content("Sorry!! Your Request Is Already In-Proccess");
            }

            Random generator = new Random();
            String r = generator.Next(100000, 1000000).ToString("D6");
            string fr = Export.messagesenders(no.Trim(), "Dear, Your OTP is " + r + " for update the information at GLAMS");
            if (fr.Contains("Sorry"))
            {
                return Content(fr);
            }
            if (fr.Contains("Success"))
            {
                TempData["ServiceRequestOTP"] = r;
                return Content("myK:" + no);
            }

            return Content("Sorry! Some Problem Occured.Please Try After Some Time.");
        }


        public ActionResult ValidateOTP(string otp)
        {
            if (Session["Student_ID"] == null)
            {
                return null;
            }

            if (TempData.Peek("ServiceRequestOTP").ToString() == otp)
            {
                return Content("Success");
            }
            else
            {
                TempData.Keep("ServiceRequestOTP");
                return Content("Error");
            }

        }

        [HttpPost]
        public ActionResult UpdateContactNumber(Param P)
        {

            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string str1 = "", str2 = "";
            if (P.P4 == "Contact No")
            {

                str1 = " SET Corr_Mob_Student='" + P.P2 + "'"; str2 = " SET MobS='" + P.P2 + "'";
                ExecuteMe.DeleteInsertUpdate("UPDATE student_master " + str1 + " WHERE Student_ID='" + Session["Student_ID"] + "'", "Student");
                ExecuteMe.DeleteInsertUpdate("UPDATE registrations " + str2 + " WHERE ID='" + Session["Student_ID"] + "'", "Student");

            }
            if (P.P4 == "Personal Email")
            {
                str1 = " SET Email='" + P.P3 + "'"; str2 = " SET MPerEmail='" + P.P3 + "'";
                ExecuteMe.DeleteInsertUpdate("UPDATE student_master " + str1 + " WHERE Student_ID='" + Session["Student_ID"] + "'", "Student");
                ExecuteMe.DeleteInsertUpdate("UPDATE registrations " + str2 + " WHERE ID='" + Session["Student_ID"] + "'", "Student");
            }
            if (P.P4 == "ABC ID")
            {
                ExecuteMe.DeleteInsertUpdate("UPDATE student_payment_details  SET ABCId='" + P.P5 + "' WHERE Student_ID='" + Session["Student_ID"] + "'", "Student");
                ExecuteMe.DeleteInsertUpdate("UPDATE gla_student_management.`student_semester` SET ABCId='" + P.P5 + "' where Student_ID='" + Session["Student_ID"] + "';", "Student");
            }

            if (P.P4 == "Mother Contact No")
            {
                str1 = " SET Col4='" + P.P6 + "'";
                ExecuteMe.DeleteInsertUpdate("UPDATE student_admission_extra_details " + str1 + " WHERE Student_ID='" + Session["Student_ID"] + "'", "Student");
            }

            return Content("");
        }

        public ActionResult BranchChange()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                {
                    ViewBag.Message = "";

                    DataTable dtRE = ExecuteMe.Select("SELECT * FROM branch_change_entry WHERE Student_Id='" + Session["Student_ID"].ToString() + "' And `Session`='" + Session[Application.AMS.ToString()] + "'", "Attendance");
                    if (dtRE.Rows.Count > 0)
                    {
                        DataTable dtSub = ExecuteMe.Select("SELECT Branch_Preference,BApprovedBranch,BStatus FROM branch_change_entry WHERE Student_Id='" + Session["Student_ID"].ToString() + "' ORDER BY Id DESC", "Attendance");
                        if (dtSub.Rows[0]["BStatus"].ToString() == "Approved")
                        {
                            ViewBag.Color = "Green";
                            ViewBag.Message = dtSub.Rows[0]["BApprovedBranch"].ToString() + " Branch Selected For You.";
                        }
                        else
                        {
                            ViewBag.Color = "Green";
                            ViewBag.Message = dtSub.Rows[0][0].ToString() + " Branch Selected. Your Request Is Under Processing....";
                        }
                        if (dtSub.Rows[0]["BStatus"].ToString() == "Rejected")
                        {
                            ViewBag.Message = "Yes";
                        }
                    }
                    else
                    {
                        DataTable dt = ExecuteMe.Select("SELECT *,IF((OpenOn<=NOW() AND ClosedOn>=NOW()),'Open','Closed') 'validity' FROM registrations A,branch_change_rule B,student_master C WHERE A.MyCourseCode=B.CourseCode AND A.ID=C.Student_ID AND A.ID='" + Session["Student_ID"].ToString() + "' AND A.Semester=B.CurrentSemester AND CAST(A.MyCPI as DECIMAL(20,2))>=CAST(B.CPI as DECIMAL(20,2)) AND C.`Session`=B.AdmissionSession AND A.MyTotalBack<=B.BackLock AND B.CurrentSession='" + Session[Application.AMS.ToString()] + "' And B.Status='Active'", "Attendance");
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows[0]["validity"].ToString().Equals("Open"))
                            {
                                Session["BranchCode"] = dt.Rows[0]["BranchToChange"].ToString();
                                DataTable dtS = ExecuteMe.Select("SELECT COUNT(*) FROM glauexam.student_summer_registration WHERE University_Roll_No='" + Session["Student_RNO"].ToString() + "' And MyStatus='Added'", "Attendance");
                                if (dtS.Rows.Count > 0 && dtS.Rows[0][0].ToString() != "" && Convert.ToInt32(dt.Rows[0]["Summer"].ToString()) < Convert.ToInt32(dtS.Rows[0][0].ToString()))
                                {
                                    ViewBag.Color = "Red";
                                    ViewBag.Message = "Sorry !! You Are Not Eligible For Change The Branch Due To University Norms.";
                                }
                                else
                                {
                                    DataTable dtUfm = ExecuteMe.Select("SELECT COUNT(*) FROM glauexam.student_ufm_backup WHERE University_Roll_No='" + Session["Student_RNO"].ToString() + "'", "Attendance");
                                    DataTable dtU = ExecuteMe.Select("Select COUNT(*) from glauexam.student_allotment_exam_absent_backup WHERE University_Roll_No='" + Session["Student_RNO"].ToString() + "' AND Type='UFM'", "Attendance");
                                    int ufm = Convert.ToInt32(dtUfm.Rows[0][0].ToString()) + Convert.ToInt32(dtU.Rows[0][0].ToString());
                                    if (Convert.ToInt32(dt.Rows[0]["UFM"].ToString()) < ufm)
                                    {
                                        ViewBag.Color = "Red";
                                        ViewBag.Message = "Sorry !! You Are Not Eligible For Change The Branch Due To University Norms.";
                                    }
                                    else
                                    {
                                        ViewBag.Message = "Yes";
                                        //Code For Change The Branch

                                    }
                                }
                            }
                            else
                            {
                                ViewBag.Color = "Red";
                                ViewBag.Message = "Branch Change Eligible Cannot Be Proceed Due To Last Date Expired";
                            }
                        }
                        else
                        {
                            ViewBag.Color = "Red";
                            ViewBag.Message = "Sorry !! You Are Not Eligible For Change The Branch Due To University Norms.";
                        }
                    }
                }
                return View();
            }
        }
        [HttpPost]
        public ActionResult GetBranchDetails()
        {
            if (Session["BranchCode"] == null)
            {
                return null;
            }
            DataTable dtG = ExecuteMe.Select("SELECT * FROM course WHERE `Code` IN (" + Session["BranchCode"].ToString() + ")", "Attendance");
            List<BranchDetails> list = new List<BranchDetails>();
            List<int> p = new List<int>();
            for (int i = 0; i < dtG.Rows.Count; i++)
            {
                p.Add(i + 1);
            }
            for (int i = 0; i < dtG.Rows.Count; i++)
            {
                list.Add(new BranchDetails
                {
                    Name = dtG.Rows[i]["Branch"].ToString(),
                    Code = dtG.Rows[i]["Branch"].ToString(),
                    Selected = false,
                    Priority = p,
                    DD = true,
                    SetPriority = 0,
                });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SubmitBranchChange(List<BranchDetails> bd)
        {
            string[] str = new string[4];

            int count = -1;
            for (int i = 0; i < bd.Count; i++)
            {
                if (bd[i].Selected == true)
                {
                    if (bd[i].SetPriority == 1)
                    {
                        str[0] = bd[i].Name;
                        count++;
                    }

                    if (bd[i].SetPriority == 2)
                    {
                        str[1] = bd[i].Name;
                        count++;
                    }

                    if (bd[i].SetPriority == 3)
                    {
                        str[2] = bd[i].Name;
                        count++;
                    }

                    if (bd[i].SetPriority == 4)
                    {
                        str[3] = bd[i].Name;
                        count++;
                    }
                }
            }
            string branch = string.Join(",", str).Replace(",,,", "").Replace(",,", "");
            string[] dd = Session["Details"].ToString().Split('#');
            DataTable dt11 = ExecuteMe.Select("select * from student_master A,student_semester B, course C,registrations D where A.Student_ID = '" + Session["Student_ID"].ToString() + "' And A.Student_ID=B.Student_ID AND B.Student_ID=D.ID And B.Course_Code=C.Code", "Attendance");

            ExecuteMe.DeleteInsertUpdate("INSERT into branch_change_entry(Student_Id,University_RollNo,Name,CPI,Back_Lock,Course,Branch_Preference,Submited_By,Submited_On,Submited_From,`Session`) VALUES('" + Session["Student_ID"] + "','" + Session["Student_RNO"] + "','" + Session["Student_Name"] + "','" + dt11.Rows[0]["MyCPI"].ToString() + "','" + dt11.Rows[0]["MyTotalBack"].ToString() + "','" + dd[1] + "','" + branch + "','" + Session["Student_ID"] + "',now(),'" + Request.UserHostAddress + "','" + Session[Application.AMS.ToString()] + "')", "Attendance");


            return Content(branch + " Branch Selected. Your Request Is Under Processing....");
        }
        public ActionResult OnlineClass()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                string studentID = "0";
                if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }


                ViewBag.Open = "Yes";
                ViewBag.AltMessage = "";
                DataTable Reg = ExecuteMe.Select("SELECT blockzoomnotregistered" + Session["AddType"].ToString().ToLower() + " from barriers", "Student");
                if (Reg.Rows.Count > 0 && Reg.Rows[0][0].ToString().ToUpper() == "YES")
                {
                    DataTable RegStu = ExecuteMe.Select("SELECT ApprovedOn from student_semester A, student_payment_details B where A.Student_ID=" + studentID + " and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + Session[Application.AMS.ToString()] + "'", "Student");
                    DataTable blockStu = ExecuteMe.Select("SELECT Reason FROM block_from_onlineclass WHERE UniversityRollNo='" + Session["Student_RNO"] + "' AND `Status`='Active'", "Student");
                    if (RegStu.Rows.Count <= 0 || (RegStu.Rows.Count > 0 && RegStu.Rows[0][0].ToString().Length <= 0))
                    {
                        ViewBag.Open = "No";
                        ViewBag.AltMessage = "Sorry! You Have To Complete Your Registration Before To Attend Online Classes.";
                    }
                    else if (blockStu.Rows.Count > 0)
                    {
                        ViewBag.Open = "No";
                        ViewBag.AltMessage = blockStu.Rows[0][0].ToString();
                    }

                }
                return View();
            }
        }



        [HttpPost]
        public ActionResult DutyDetails(string text)
        {
            if (Session["Student_ID"] == null || text.Length <= 0)
            {
                return null;
            }
            string email = "";
            string studentID = "0";
            string stype = "old";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); stype = "new"; } else { studentID = Session["Student_ID"].ToString(); stype = "old"; }
            DataTable dtS = ExecuteMe.Select("SELECT Sub_Category FROM student_master WHERE Student_ID=" + studentID + "", "Student");
            if (dtS.Rows.Count > 0)
            {
                email = dtS.Rows[0][0].ToString();
            }
            List<Meetings> student = new List<Meetings>();
            string Error1 = "", Error2 = "", Error3 = "";
            string BlockedReason = "";
            DataTable Reg = ExecuteMe.Select("SELECT blockzoomnotregistered" + Session["AddType"].ToString().ToLower() + " from barriers", "Student");
            if (Reg.Rows.Count > 0 && Reg.Rows[0][0].ToString().ToUpper() == "YES")
            {
                Error1 = "Enter In Reg.Rows.Count > 0 && Reg.Rows[0][0].ToString().ToUpper() == 'YES'";
                DataTable RegStu = ExecuteMe.Select("SELECT ApprovedOn from student_semester A, student_payment_details B where A.Student_ID=" + studentID + " and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + Session[Application.AMS.ToString()] + "'", "Student");
                if (RegStu.Rows.Count <= 0 || (RegStu.Rows.Count > 0 && RegStu.Rows[0][0].ToString().Length <= 0))
                {
                    Error2 = "Enter In RegStu.Rows.Count<=0 || (RegStu.Rows.Count > 0 && RegStu.Rows[0][0].ToString().Length<=0)";
                    BlockedReason = "Sorry! You Have To Complete Your Registration Before To Attend Online Classes.";
                }
            }

            if (BlockedReason == "")
            {
                MySqlCommand mc = new MySqlCommand("Zoom", ExecuteMe.MyConnectionString("Attendance"));
                mc.CommandTimeout = 120000;
                mc.CommandType = CommandType.StoredProcedure;
                mc.Parameters.AddWithValue("MyType", "Student Schedule");
                mc.Parameters.AddWithValue("EmpCode", studentID);
                mc.Parameters.AddWithValue("MyRole", "Student");
                mc.Parameters.AddWithValue("AnyDate", text);
                MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                DataSet dtuu1 = new DataSet();
                dauu1.Fill(dtuu1);


                if (dtuu1.Tables.Count > 0 && dtuu1.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = dtuu1.Tables[0];
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataTable dtBlock = ExecuteMe.Select("SELECT B.Hosteler,B.Registered,B.SubjectCode  FROM zoom_onlineclass_block B, (SELECT IF(HostelReport='Reported','Yes','No') 'Reported',IF(AppOn IS NULL,'No','Yes') 'Registered',MyCourseCode,MySem FROM registrations WHERE RNo='" + Session["Student_RNO"] + "') A WHERE A.MyCourseCode=B.CourseCode AND A.MySem=B.Sem AND A.Registered=B.Registered AND A.Reported=B.Hosteler", "Student");
                        if (dtBlock.Rows.Count == 0 || dtBlock.Rows[0]["Hosteler"].ToString() == "No" || (dtBlock.Rows[0]["Hosteler"].ToString() == "Yes" && Array.IndexOf(dtBlock.Rows[0]["SubjectCode"].ToString().Split(','), dt.Rows[i]["BatchSubCode"].ToString()) < 0))
                        {
                            student.Add(new Meetings
                            {
                                Email = email,
                                Branch = dt.Rows[i]["BatchCourse"].ToString(),
                                Course = dt.Rows[i]["BatchMain"].ToString(),
                                Semester = dt.Rows[i]["BatchSem"].ToString(),
                                Section = dt.Rows[i]["BatchSec"].ToString(),

                                MeetingRoom = dt.Rows[i]["ClassRoomNo"].ToString(),
                                MeetingId = dt.Rows[i]["MeetingId"].ToString(),
                                MeetingTitle = dt.Rows[i]["MeetingTitle"].ToString(),
                                JoinUrl = dt.Rows[i]["MeetingJoinUrl"].ToString(),
                                StartUrl = dt.Rows[i]["MeetingStartUrl"].ToString(),

                                Attendance = dt.Rows[i]["AttendanceUploadedOn"].ToString(),

                                Employee = dt.Rows[i]["EmployeeName"].ToString(),
                                EmployeeId = dt.Rows[i]["EmployeeCode"].ToString(),
                                Recording = dt.Rows[i]["RecordingLink"].ToString(),
                                TimeFrom = dt.Rows[i]["Slot"].ToString(),

                                TotalBatches = dt.Rows[i]["TotalBatch"].ToString(),
                                ScheduleDate = dt.Rows[i]["ScheduleDate"].ToString(),

                                Status = dt.Rows[i]["SlotStatus"].ToString(),

                                SubCode = dt.Rows[i]["BatchSubCode"].ToString(),
                                SubName = dt.Rows[i]["BatchSubName"].ToString(),

                                IsOwner = 0,
                                Error = Error1 + "#" + Error2 + "#" + Error3,
                            });
                        }
                    }
                }
                else
                {
                    student.Add(new Meetings
                    {
                        Email = "Sorry! No Time Table Found To Attend Online Classes.",
                        Branch = "Blocked",
                        Error = Error1 + "#" + Error2 + "#" + Error3,
                    });
                }
            }
            else
            {
                Error3 = "Enter In Else Part";
                student.Add(new Meetings
                {
                    Email = BlockedReason,
                    Branch = "Blocked",
                    Error = Error1 + "#" + Error2 + "#" + Error3,
                });
            }
            return Json(student, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ContentResult ZoomLog(DropdownTextValue dd)
        {

            if (Session["Student_RNO"] == null) { return Content("Timeout"); }
            try
            {
                DataTable dt = ExecuteMe.Select("select * from zoom_attendance_clicked where StudentID='" + Session["Student_ID"] + "' and MeetingID='" + dd.Text + "' and `Type`='Student'", dd.Value);
                if (dt.Rows.Count == 0)
                {
                    ExecuteMe.DeleteInsertUpdate("INSERT INTO zoom_attendance_clicked(StudentID,MeetingID,`Type`,ClickedOn,ClickedFrom) VALUES ('" + Session["Student_ID"] + "','" + dd.Text + "','Student',now(),'" + Request.UserHostAddress + "')", dd.Value);
                }
                return Content("ok");
            }
            catch (Exception ex) { return Content(ex.ToString()); }
        }

        public ActionResult PREPOnlineClass()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                string studentID = "0";
                if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }


                ViewBag.Open = "Yes";
                DataTable Reg = ExecuteMe.Select("SELECT blockzoomnotregisteredold from barriers", "Emersion");
                if (Reg.Rows.Count > 0 && Reg.Rows[0][0].ToString().ToUpper() == "YES")
                {
                    DataTable RegStu = ExecuteMe.Select("SELECT ApprovedOn from student_semester A, student_payment_details B where A.Student_ID=" + studentID + " and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + Session[Application.AMS.ToString()] + "'", "Student");
                    if (RegStu.Rows.Count <= 0 || (RegStu.Rows.Count > 0 && RegStu.Rows[0][0].ToString().Length <= 0))
                    {
                        ViewBag.Open = "No";
                    }
                }
                return View();

            }
        }
        [HttpPost]
        public ActionResult PREPDutyDetails(string text)
        {

            if (Session["Student_ID"] == null || text.Length <= 0)
            {
                return null;
            }
            string email = "";
            string studentID = "0";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }
            DataTable dtS = ExecuteMe.Select("SELECT Sub_Category FROM student_master WHERE Student_ID=" + studentID + "", "Student");
            if (dtS.Rows.Count > 0)
            {
                email = dtS.Rows[0][0].ToString();
            }
            List<Meetings> student = new List<Meetings>();
            string Error1 = "", Error2 = "", Error3 = "";
            string BlockedReason = "";
            DataTable Reg = ExecuteMe.Select("SELECT blockzoomnotregisteredold from barriers", "Emersion");
            if (Reg.Rows.Count > 0 && Reg.Rows[0][0].ToString().ToUpper() == "YES")
            {
                Error1 = "Enter In Reg.Rows.Count > 0 && Reg.Rows[0][0].ToString().ToUpper() == 'YES'";
                DataTable RegStu = ExecuteMe.Select("SELECT ApprovedOn from student_semester A, student_payment_details B where A.Student_ID=" + studentID + " and A.Student_ID=B.Student_ID And A.Semester=B.Semester And B.`Session`=A.MySes And A.MySes>='" + Session[Application.AMS.ToString()] + "'", "Student");
                if (RegStu.Rows.Count <= 0 || (RegStu.Rows.Count > 0 && RegStu.Rows[0][0].ToString().Length <= 0))
                {
                    Error2 = "Enter In RegStu.Rows.Count<=0 || (RegStu.Rows.Count > 0 && RegStu.Rows[0][0].ToString().Length<=0)";
                    BlockedReason = "Sorry! You Have To Complete Your Registration Before To Attend Emersion Online Classes.";
                }
            }

            if (BlockedReason == "")
            {
                MySqlCommand mc = new MySqlCommand("Zoom", ExecuteMe.MyConnectionString("Attendance"));
                mc.CommandTimeout = 120000;
                mc.CommandType = CommandType.StoredProcedure;
                mc.Parameters.AddWithValue("MyType", "Student Schedule Immersion");
                mc.Parameters.AddWithValue("EmpCode", studentID);
                mc.Parameters.AddWithValue("MyRole", "Student");
                mc.Parameters.AddWithValue("AnyDate", text);
                MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                DataSet dtuu1 = new DataSet();
                dauu1.Fill(dtuu1);




                if (dtuu1.Tables.Count > 0 && dtuu1.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = dtuu1.Tables[0];
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        {
                            student.Add(new Meetings
                            {
                                Email = email,
                                Branch = dt.Rows[i]["BatchCourse"].ToString(),
                                Course = dt.Rows[i]["BatchMain"].ToString(),
                                Semester = dt.Rows[i]["BatchSem"].ToString(),
                                Section = dt.Rows[i]["BatchSec"].ToString(),

                                MeetingRoom = dt.Rows[i]["ClassRoomNo"].ToString(),
                                MeetingId = dt.Rows[i]["MeetingId"].ToString(),
                                MeetingTitle = dt.Rows[i]["MeetingTitle"].ToString(),
                                JoinUrl = dt.Rows[i]["MeetingJoinUrl"].ToString(),
                                StartUrl = dt.Rows[i]["MeetingStartUrl"].ToString(),

                                Attendance = dt.Rows[i]["AttendanceUploadedOn"].ToString(),

                                Employee = dt.Rows[i]["EmployeeName"].ToString(),
                                EmployeeId = dt.Rows[i]["EmployeeCode"].ToString(),
                                Recording = dt.Rows[i]["RecordingLink"].ToString(),
                                TimeFrom = dt.Rows[i]["Slot"].ToString(),

                                TotalBatches = dt.Rows[i]["TotalBatch"].ToString(),
                                ScheduleDate = dt.Rows[i]["ScheduleDate"].ToString(),

                                Status = dt.Rows[i]["SlotStatus"].ToString(),

                                SubCode = dt.Rows[i]["BatchSubCode"].ToString(),
                                SubName = dt.Rows[i]["BatchSubName"].ToString(),

                                IsOwner = 0,
                                Error = Error1 + "#" + Error2 + "#" + Error3,
                            });
                        }
                    }
                }
                else
                {
                    student.Add(new Meetings
                    {
                        Email = "Sorry! No Time Table Found To Attend Online Classes.",
                        Branch = "Blocked",
                        Error = Error1 + "#" + Error2 + "#" + Error3,
                    });
                }
            }
            else
            {
                Error3 = "Enter In Else Part";
                student.Add(new Meetings
                {
                    Email = BlockedReason,
                    Branch = "Blocked",
                    Error = Error1 + "#" + Error2 + "#" + Error3,
                });
            }
            return Json(student, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PREPLectureFeedback()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        [HttpPost]
        public JsonResult GetPREPLectureFeedback()
        {
            if (Session["Student_RNO"] == null) return null;
            DataTable dt = ExecuteMe.Select("SELECT B.Lecture_ID,DATE_FORMAT(Lecture_Date,'%d.%m.%Y') 'LecDate',Subject_Name,Subject_Code,C.Subject_Type,A.LectureType,B.`StatusOther`,B.FeedbackRate,B.FeedbackComment,DATE_FORMAT(B.FeedbackOn,'%d.%m.%Y') 'RatOn' FROM lecture_master A,lecture_attendance B,subject_master C WHERE A.Lecture_ID=B.Lecture_ID AND C.Subject_Code= SUBSTRING_INDEX(SUBSTRING_INDEX(A.Batch_ID,'#',-2),'#',1)  and B.Student_ID=" + Session["Student_ID"] + " AND A.`Session`='" + Session[Application.EMERSION.ToString()] + "' and B.StatusOther=1 ORDER BY Lecture_Date DESC", "Emersion");
            List<object> list = new List<object>();
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    Lecture_ID = item["Lecture_ID"],
                    LecDate = item["LecDate"],
                    Subject_Name = Export.ToTitle(item["Subject_Name"].ToString()),
                    Subject_Code = item["Subject_Code"],
                    Subject_Type = item["Subject_Type"],
                    LectureType = item["LectureType"],
                    Status = item["StatusOther"],
                    Rate = item["FeedbackRate"],
                    Comment = item["FeedbackComment"].ToString(),
                    RatOn = item["RatOn"].ToString(),
                    FeedStatus = item["RatOn"].ToString() == "" ? "No" : "Yes",
                });
            }
            return Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult PREPLectureSubmitFeedback(Param P)
        {
            string RStatus = "Error";
            string RMsg = "Sorry !! Session Out.Please Re-Login";
            if (Session["Student_RNO"] == null)
            {
                RStatus = "Error";
                RMsg = "Sorry !! Session Out.Please Re-Login";
            }
            else
            {
                ExecuteMe.DeleteInsertUpdate("update lecture_attendance set FeedbackRate='" + P.P3 + "',FeedbackOn=now(),FeedbackComment='" + P.P1.Replace("'", "`") + "',FeedbackFrom='" + Request.UserHostAddress + "' where Lecture_ID='" + P.P2 + "' and Student_ID=" + Session["Student_ID"] + "", "Emersion");
                RStatus = "Success";
                RMsg = "Your Valuable Lecture Feedback Submitted Successfully";
            }
            return Json(new { RStatus, RMsg }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetHelpVideos(DropdownTextValue dd)
        {
            List<object> listreg = new List<object>();
            DataTable dt = getyoutube(dd.Text, dd.Value, "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listreg.Add(new
                {
                    id = dt.Rows[i]["id"].ToString(),
                    Title = dt.Rows[i]["Heading"].ToString(),
                    caption = dt.Rows[i]["Title"].ToString(),
                    UploadedOn = dt.Rows[i]["UploadedOn"].ToString(),
                    Source = dt.Rows[i]["Source"].ToString(),
                    Description = dt.Rows[i]["Description"].ToString()
                });
            }
            return Json(listreg, JsonRequestBehavior.AllowGet);
        }

        public DataTable getyoutube(string title, string caption, string usertype)
        {
            string query = "", cond = "";

            if (!string.IsNullOrEmpty(title) && title != "" && title != "All")
            {
                cond += " and Heading='" + title + "'";
            }

            if (!string.IsNullOrEmpty(caption) && caption != "" && caption != "All")
            {
                cond += " and Title='" + caption + "'";
            }

            cond += " and (ViewType='" + usertype + "' or ViewType='All') ";

            query = "SELECT id,Title,Heading,Description,ViewType,Source,UserId,UserName,Department,Designation,Mobile,Email,DATE_FORMAT(UploadedOn,'%d.%m.%Y %h:%i %p') as UploadedOn from youtube_video_link Where Status='Active' " + cond + " ORDER BY DATE(UploadedOn) DESC;";
            DataTable dt = ExecuteMe.Select(query, "HostelR");
            return dt;
        }

        [HttpPost]
        public JsonResult GetGlamBlockData(Param dd)
        {
            if (Session["Student_RNO"] == null) { return null; }
            string str = "";
            if (dd.P1 != "" && dd.P1 != null) { str += " and Type='" + dd.P1 + "'"; }
            if (dd.P2 != "" && dd.P2 != null) { str += " and Description like '" + "%" + dd.P2 + "%" + "'"; }
            if (dd.P3 == "No") { str += " and Seen=0"; }
            if (dd.P3 == "Yes") { str += " and Seen=1"; }
            DataTable dt = ExecuteMe.Select("SELECT Id,Type,Description,DATE_FORMAT(LastUpdatedOn,'%d.%m.%Y') 'On',DATE_FORMAT(SeenOn,'%d.%m.%Y %h:%i %p') 'SeenOn' FROM notice_block WHERE `Status`='Active' and SeenID='" + Session["Student_RNO"] + "' " + str + " ORDER BY SubOn DESC", "Salary");
            List<object> list = new List<object>();
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    Id = item["Id"],
                    Type = item["Type"],
                    Desc = item["Description"],
                    On = item["On"].ToString(),
                    SeenOn = item["SeenOn"].ToString(),
                });
            }

            return Json(new { list = list, path = Session["RedrectTo"].ToString() }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public string Seen(DropdownTextValue dd)
        {
            if (Session["Student_RNO"] == null) { return null; }
            string query = "update notice_block set Seen=1,SeenOn=Now(),SeenBy='" + Session["Student_RNO"] + "',SeenFrom='" + Request.UserHostAddress + "' where Id=" + dd.Text + "";
            ExecuteMe.DeleteInsertUpdate(query, "Salary");
            return "ok";
        }

        public ActionResult PHDScholarProgress()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT DISTINCT ForYear FROM phd_scholar_progress WHERE StudentID=" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()) + " ORDER BY ForYear DESC", "Student");
                List<string> sesList = new List<string>();
                foreach (DataRow item in dt.Rows)
                {
                    sesList.Add(item["ForYear"].ToString());
                }
                ViewBag.sesList = sesList;
                return View();
            }
        }

        [HttpPost]
        public JsonResult GetProgressHead(string yr)
        {
            if (Session["Student_RNO"] == null) { return null; }
            string cond = " and ForYear=" + DateTime.Now.Year;
            if (!string.IsNullOrEmpty(yr))
            {
                cond = " and ForYear=" + yr;
            }
            List<object> list = new List<object>();
            DataTable dt = ExecuteMe.Select("SELECT ScholarCode,TotalDays,TotalWorkingDays,TotalSalary,ActualSalary,TotalDeduct,TotalPayable,TotalWorkingDays,TotalSalary,ForMonthNumber,Id,Department,ForMonthName,ForYear,`Status`,DATE_FORMAT(UploadedOn,'%d.%m.%Y') 'Done',`Name`,FinalStatus FROM phd_scholar_progress WHERE StudentID=" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString()) + cond + " ORDER BY ForYear,ForMonthNumber", "Student");
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new
                {
                    Id = item["Id"],
                    Department = item["Department"],
                    ForMonthName = item["ForMonthName"],
                    ForYear = item["ForYear"],
                    Status = item["Status"],
                    Done = item["Done"],
                    Name = item["Name"],
                    Code = item["ScholarCode"],
                    ForMonthNumber = item["ForMonthNumber"],
                    Days = item["TotalWorkingDays"],
                    Salary = item["TotalSalary"],
                    IdEnc = Export.EncryptWithoutHour(item["Id"].ToString()),
                    TotalDays = item["TotalDays"],
                    TotalWorkingDays = item["TotalWorkingDays"],
                    TotalSalary = item["TotalSalary"],
                    ActualSalary = item["ActualSalary"],
                    TotalDeduct = item["TotalDeduct"],
                    TotalPayable = item["TotalPayable"],
                    FinalStatus = item["FinalStatus"].ToString()
                });
            }

            dt = ExecuteMe.Select("SELECT Text,SubText FROM `othervalues` WHERE Type='PHD Scholar Progress'", "Student");
            List<object> listHead = new List<object>();
            foreach (DataRow item in dt.Rows)
            {
                listHead.Add(new
                {
                    Text = item["Text"],
                    SubText = item["SubText"]
                });
            }
            return Json(new { list, listHead }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult GetTakenLecture(DropdownTextValue dd)
        {
            if (Session["Student_RNO"] == null) { return null; }
            List<LecTaken> list = new List<LecTaken>();
            //string empcode = "GLA108235";

            string empcode = "RES" + (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString());
            DataTable dt = ExecuteMe.Select("Select * from (SELECT '" + Session[Application.AMS.ToString()] + "' as 'Session',Tag,SUBSTRING_INDEX(SUBSTRING_INDEX(B.Batch_ID,'#',2),'#',-1) 'Semester',MySemType as 'SemType',SUBSTRING_INDEX(SUBSTRING_INDEX(B.Batch_ID,'#',3),'#',-1) 'Section',SUBSTRING_INDEX(SUBSTRING_INDEX(B.Batch_ID,'#',4),'#',-1) as 'Subject',IF(SUBSTRING_INDEX(B.Batch_ID,'#',-1)='All','Lec.',IF(SUBSTRING_INDEX(B.Batch_ID,'#',-1) like 'L%','Lab.','Tut.')) 'Type',COUNT(DISTINCT Lecture_ID) 'Taken' from lecture_master B,gla_student_management.course C,gla_student_management.semtocourse D  where UploadedBy='" + empcode + "' And YEAR(Lecture_Date)=" + dd.Text + " And MONTH(Lecture_Date)=" + dd.Value + " And SUBSTRING_INDEX(B.Batch_ID,'#',1)=`Code` And `Code`=D.Course_Code And SUBSTRING_INDEX(SUBSTRING_INDEX(B.Batch_ID,'#',2),'#',-1)=D.Semester GROUP BY B.Batch_ID) A ORDER BY  `Session` desc,FIELD(SemType,'Odd','Mid','Even'),Tag,Semester,Section,Subject", "Student");
            foreach (DataRow item in dt.Rows)
            {
                list.Add(new LecTaken
                {
                    Session = item["Session"].ToString(),
                    Tag = item["Tag"].ToString(),
                    Semester = item["Semester"].ToString(),
                    SemType = item["SemType"].ToString(),
                    Section = item["Section"].ToString(),
                    Subject = item["Subject"].ToString(),
                    Type = item["Type"].ToString(),
                    Taken = Convert.ToInt32(item["Taken"].ToString()),
                });
            }

            return Json(list, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ContentResult SubmitProgress(PhdProgress pro)
        {
            if (Session["Student_RNO"] == null) { return null; }
            try
            {
                string query = "";
                for (int i = 0; i < pro.Work.Count; i++)
                {
                    query += "(" + pro.Id + ",'" + pro.Work[i].type + "','" + pro.Work[i].status + "','" + pro.Work[i].desc.Replace("'", "") + "','" + pro.Work[i].title.Replace("'", "") + "'),";
                }
                ExecuteMe.DeleteInsertUpdate("insert into phd_scholar_progress_details(MasterId,Module,ModuleSt,Description,Title) values " + query.Substring(0, query.Length - 1), "Student");
                ExecuteMe.DeleteInsertUpdate("UPDATE phd_scholar_progress SET `Status`='Uploaded',Progress='" + pro.Progress.Replace("'", "") + "',ExperimentPerformed='" + pro.ExpPer.Replace("'", "") + "',UploadedBy='" + Session["Student_RNO"] + "',UploadedFrom='" + Request.UserHostAddress + "',UploadedOn=NOW(),TotalActualDays='" + pro.MonthDays + "',TotalWorkingDays='" + pro.WorkingDays + "',TotalSalary='" + pro.TotalStipend + "',ActualSalary='" + pro.PayableStipend + "',TotalDeduct='" + pro.AnyDeduction + "',TotalPayable='" + pro.NetStipend + "' WHERE Id=" + pro.Id + " ", "Student");

                query = "";
                if (pro.LecTaken != null)
                {
                    for (int i = 0; i < pro.LecTaken.Count; i++)
                    {
                        query += "('Lecture'," + pro.Id + ",'" + pro.LecTaken[i].Tag + "','" + pro.LecTaken[i].Section + "','" + pro.LecTaken[i].Semester + "','" + pro.LecTaken[i].SemType + "','" + pro.LecTaken[i].Session + "','" + pro.LecTaken[i].Taken + "','" + pro.LecTaken[i].Type + "','" + pro.LecTaken[i].Subject + "'),";
                    }
                    if (query.Length > 0)
                    {
                        ExecuteMe.DeleteInsertUpdate("INSERT into phd_scholar_progress_details(EntryType,MasterId,Module,ModuleSt,Description,Title,`Session`,Taken,LecType,Subject) VALUES " + query.Substring(0, query.Length - 1), "Student");
                    }
                }
                {
                    MySqlCommand mc = new MySqlCommand("PhdManager", ExecuteMe.MyConnectionString("Student"));
                    mc.CommandTimeout = 120000;
                    mc.CommandType = CommandType.StoredProcedure;
                    mc.Parameters.AddWithValue("MyType", "New Progress Entry");
                    mc.Parameters.AddWithValue("EmpCode", "");
                    mc.Parameters.AddWithValue("MyRole", "Scholar");
                    mc.Parameters.AddWithValue("AnyDate", pro.Id);
                    MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                    DataSet dtuu1 = new DataSet();
                    dauu1.Fill(dtuu1);
                }
                return Content("ok");
            }
            catch (Exception ex) { return Content("notOk"); }
        }

        public ActionResult PhdProgressPrint()
        {
            return View();
        }
        public ActionResult PHDAttendance()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                DataTable dt = ExecuteMe.Select("SELECT Site FROM `siteurls` WHERE Tag='PHDStudentAttendance';", "Student");
                string sid = (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString());
                string url = dt.Rows[0][0].ToString() + Export.Encrypt("RES" + sid);
                ViewBag.videoUrl = url;
                return View();
            }
        }

        [HttpPost]
        public JsonResult GetPhdPayble(Param dd)
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string ForDate = dd.P2 + "/01/" + dd.P3;
            string pdays = "0", pdays_ = "0", Stipend = "0", _Stipend = "0", _Deduct = "0", _StipendPayable = "0", _error = "";
            DateTime dtm = Convert.ToDateTime(ForDate);
            Export.GetPayableDays(dd.P1, dtm, out pdays, out pdays_, out Stipend, out _Stipend, out _Deduct, out _StipendPayable, out _error);
            PHdPayble pp = new PHdPayble();
            pp.MonthDays = pdays;
            pp.WorkingDays = pdays_;
            pp.TotalStipend = Stipend;
            pp.PayableStipend = _Stipend;
            pp.NetStipend = _StipendPayable;
            pp.AnyError = _error;
            pp.AnyDeduction = _Deduct;


            return Json(pp, JsonRequestBehavior.DenyGet);

        }
        public ActionResult GlamBlock()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
                return View();
        }
        [HttpPost]
        public JsonResult LoadPlacementNotification()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<NoticeM> listM = new List<NoticeM>();
            DataTable dt = ExecuteMe.Select("SELECT Type,Message,DATE_FORMAT(MessageOn,'%h:%i %p | %d.%b.%Y') 'On' FROM gla_student_management.notice_logs_external WHERE UniversityRollNo='" + Session["Student_RNO"] + "' AND ComeFrom='Placement' ORDER BY MessageOn DESC", "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listM.Add(new NoticeM
                {
                    Caption = dt.Rows[i]["Type"].ToString(),
                    Message = dt.Rows[i]["Message"].ToString(),
                    Start = dt.Rows[i]["On"].ToString(),
                });
            }

            return Json(listM, JsonRequestBehavior.DenyGet);

        }

        public ActionResult PlacementNotification()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
                return View();
        }

        #region extra subject
        public ActionResult ExtraSubjectMaterila()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
                return View();
        }
        [HttpPost]
        public ActionResult LoadSubject()
        {
            string status = "Success";
            List<object> list = new List<object>();
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                try
                {
                    DataTable dt = ExecuteMe.Select("select Subject_Name,Subject_Code from subject_master_extra;", "Student");

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(new
                        {
                            subjectCode = dt.Rows[i]["Subject_Code"].ToString(),
                            subjectName = dt.Rows[i]["Subject_Name"].ToString(),
                        });
                    }
                }
                catch (Exception e)
                {
                    status = "Error";
                }
            }
            return Json(new { Status = status, SubjectList = list }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult LoadTags(string SubjectCode)
        {
            string status = "Success";
            List<object> list = new List<object>();
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                try
                {
                    DataTable dt = ExecuteMe.Select("SELECT id,Tag FROM `subject_master_extra_tag` where SubjectCode='" + SubjectCode + "' and Status='Active';", "Student");

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        list.Add(new
                        {
                            id = dt.Rows[i]["id"].ToString(),
                            Tag = dt.Rows[i]["Tag"].ToString(),
                            IsSelected = false,
                        });
                    }
                }
                catch (Exception e)
                {
                    status = "Error";
                }
            }
            return Json(new { Status = status, SubjectList = list }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SaveLink(string info, string link)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            try
            {
                string[] str = info.Split('_');

                var tags = str[2];
                if (tags.Contains(","))
                {
                    tags = tags.Replace(",", "#");
                }
                var ids = str[3];
                if (ids.Contains(","))
                {
                    ids = ids.Replace(",", "#");
                }
                string sid = (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString());
                string q = "INSERT INTO online_contentupload_tbl_extra (SubjectCode,Tag,TagId,AttachmentType,FileName,Added_By,Added_On,Added_from,RelatedPerson) VALUES ('" + str[1] + "','" + tags + "','" + ids + "','Link','" + link + "','" + sid + "',now(),'" + Request.UserHostAddress.ToString() + "','Student');";

                MyConnections.DeleteInsertUpdate(q, "Student");
                return Json(new { Status = "Success", Message = "Conrent Insert Successfully" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = "Error", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }


        }



        public ActionResult GetContentDetails()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            string con = "";
            string sid = (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString());
            DataTable dataTable = MyConnections.Select("select A.id,A.SubjectCode,B.Subject_Name,Tag,TagId,AttachmentType,FileName,Added_By,AppStatus,RejectReason from online_contentupload_tbl_extra A,subject_master_extra B WHERE A.SubjectCode=B.Subject_Code   and A.`Status`='Active' and A.Added_By='" + sid + "' ORDER BY Added_On DESC;", "Attendance");
            List<GetContentList> lst = new List<GetContentList>();
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                lst.Add(new GetContentList
                {
                    id = dataTable.Rows[i]["id"].ToString(),
                    SubjectCode = dataTable.Rows[i]["SubjectCode"].ToString(),
                    SubjectName = dataTable.Rows[i]["Subject_Name"].ToString(),
                    Tag = dataTable.Rows[i]["Tag"].ToString(),
                    TagId = dataTable.Rows[i]["TagId"].ToString(),
                    AttachmentType = dataTable.Rows[i]["AttachmentType"].ToString(),
                    FileName = dataTable.Rows[i]["AttachmentType"].ToString() == "Link" ? dataTable.Rows[i]["FileName"].ToString() : "https://glauniversity.in/Students/ExtraContent/" + dataTable.Rows[i]["FileName"].ToString(),
                    AddedBy = dataTable.Rows[i]["Added_By"].ToString(),
                    AppStatus = dataTable.Rows[i]["AppStatus"].ToString(),
                    Reason = dataTable.Rows[i]["RejectReason"].ToString(),
                });
            }

            return Json(new { list = lst }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult DeleteContent(string id)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }

            try
            {
                string sid = (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString());
                string q = "update online_contentupload_tbl_extra set Status='Deleted',Deleted_By='" + sid + "',Deleted_On=now(),Deleted_from='" + Request.UserHostAddress.ToString() + "' where id='" + id + "'";
                MyConnections.DeleteInsertUpdate(q, "Attendance");

                return Json(new { Status = "Success", Message = "Record Delete Successfully" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { Status = "error", Message = e.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult SearchNotes(string SubName, string TagName)
        {
            try
            {



                //var j = jjAsync();

                if (Session["Student_Name"] == null)
                {
                    return Redirect("/Main/Index");
                }



                string con = "";

                if (SubName != "")
                {
                    con = con + " And B.Subject_Name like '%" + SubName + "%'";
                }
                if (TagName != "")
                {
                    con = con + " and (B.Subject_Name like '" + TagName + "%' or A.Tag like '%" + TagName + "%') ORDER BY  TagCount ";
                }

                if (string.IsNullOrEmpty(SubName) && string.IsNullOrEmpty(TagName))
                {
                    con = con + " Limit 50";
                }
                string sid = (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString());
                List<notes> notes = new List<notes>();
                string q = "select A.*,C.HelpFul,C.NotHelpFul from (select A.id,A.SubjectCode,A.Tag,A.TagId,B.Subject_Name,A.Added_By,DATE_FORMAT(Added_On, '%d %M, %Y') AS 'AddedOn',A.FileName,A.Feedback , LENGTH(A.Tag) - LENGTH(REPLACE(A.Tag, '#', '')) AS TagCount,A.AttachmentType,IF(A.RelatedPerson='Faculty',(select CONCAT(first_name,' (',deisgnation,')')  from salary_management.emp_master where employee_code=A.Added_By),(select CONCAT(Student_FName,' (','Student',')') from student_master where Student_ID=A.Added_By)) as 'Rperson' from online_contentupload_tbl_extra A,subject_master_extra B where  A.`AppStatus`='Published' and A.`Status`='Active' and A.SubjectCode=B.Subject_Code " + con + ") A LEFT JOIN exrtacontentfeedbacktable C ON A.id=C.ContentId and C.UserId='" + sid + "'";
                DataTable dt = ExecuteMe.Select(q, "Student");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string m = "SELECT ContentId,    SUM(CASE WHEN HelpFul = 0 THEN 1 ELSE 0 END) AS NotHelpFul1,    SUM(CASE WHEN HelpFul = 1 THEN 1 ELSE 0 END) AS Helpful1 FROM     exrtacontentfeedbacktable where ContentId='" + dt.Rows[i]["id"].ToString() + "' GROUP BY ContentId";
                    DataTable l = ExecuteMe.Select(m, "Attendance");
                    var k = dt.Rows[i]["Feedback"].ToString();
                    notes.Add(new notes
                    {
                        id = dt.Rows[i]["id"].ToString(),
                        SubjectCode = dt.Rows[i]["SubjectCode"].ToString(),
                        Subject_Name = dt.Rows[i]["Subject_Name"].ToString(),
                        Tag = dt.Rows[i]["Tag"].ToString(),
                        TagId = dt.Rows[i]["TagId"].ToString(),
                        Added_By = dt.Rows[i]["Added_By"].ToString(),
                        AddedOn = dt.Rows[i]["AddedOn"].ToString(),
                        FileName = dt.Rows[i]["AttachmentType"].ToString() == "Link" ? dt.Rows[i]["FileName"].ToString() : "https://glauniversity.in/Students/ExtraContent/" + dt.Rows[i]["FileName"].ToString(),
                        //FileName = dt.Rows[i]["FileName"].ToString(),
                        AttachmentType = dt.Rows[i]["AttachmentType"].ToString(),
                        Rperson = dt.Rows[i]["Rperson"].ToString(),
                        feedback = k,
                        Helpful = dt.Rows[i]["HelpFul"].ToString() == "" ? "0" : dt.Rows[i]["HelpFul"].ToString(),
                        NotHelpful = dt.Rows[i]["NotHelpFul"].ToString() == "" ? "0" : dt.Rows[i]["NotHelpFul"].ToString(),
                        Helpfulfound = l.Rows.Count > 0 ? (l.Rows[0]["Helpful1"].ToString() == "" ? "0" : l.Rows[0]["Helpful1"].ToString()) : ""

                    });
                }
                return Json(new { Status = "Success", lst = notes });
            }
            catch (Exception e)
            {
                return Json(new { Status = "Error" });
            }



        }

        [HttpPost]
        public ActionResult GetSubjectTag()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            List<string> lst = new List<string>();
            string s = "select DISTINCT Tag from subject_master_extra_tag;";
            DataTable dt = MyConnections.Select(s, "Attendance");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                lst.Add(dt.Rows[i]["Tag"].ToString());
            }
            s = "SELECT DISTINCT Subject_Name from subject_master_extra;";
            dt = MyConnections.Select(s, "Attendance");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                lst.Add(dt.Rows[i]["Subject_Name"].ToString());
            }
            return Json(new { Status = "Success", Tags = lst });
        }





        #endregion


        public ActionResult ExtraContentSubjectWise()
        {

            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                if (Request.QueryString["ref"] == null)
                {
                    return Redirect("/Main/Index");
                }
                string s = Request.QueryString["ref"];

                DataTable dt = MyConnections.Select("SELECT DISTINCT Subject_Name,Subject_Code from subject_master_extra WHERE Subject_Code='" + s + "'; ", "Attendance");
                if (dt.Rows.Count > 0)
                {
                    Session["RefSubjectName"] = dt.Rows[0]["Subject_Name"].ToString();
                    Session["RefSubCode"] = s;
                }


                return View();
            }

        }

        [HttpPost]
        public ActionResult GetSubjectAllContent()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            List<notes> notes = new List<notes>();
            string q = "select A.id,A.SubjectCode,A.Tag,A.TagId,B.Subject_Name,A.Added_By,DATE_FORMAT(Added_On, '%d %M, %Y') AS 'AddedOn',A.FileName,A.Feedback , LENGTH(A.Tag) - LENGTH(REPLACE(A.Tag, '#', '')) AS TagCount,A.AttachmentType,IF(A.RelatedPerson='Faculty',(select CONCAT(first_name,' (',deisgnation,')')  from salary_management.emp_master where employee_code=A.Added_By),(select CONCAT(Student_FName,' (','Student',')') from student_master where Student_ID=A.Added_By)) as 'Rperson',Feedback from online_contentupload_tbl_extra A,subject_master_extra B where  A.`AppStatus`='Published' and A.`Status`='Active' and A.SubjectCode=B.Subject_Code And SubjectCode='" + Session["RefSubCode"].ToString() + "'";
            DataTable dt = MyConnections.Select(q, "Student");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var k = dt.Rows[i]["Feedback"].ToString();
                notes.Add(new notes
                {
                    id = dt.Rows[i]["id"].ToString(),
                    SubjectCode = dt.Rows[i]["SubjectCode"].ToString(),
                    Subject_Name = dt.Rows[i]["Subject_Name"].ToString(),
                    Tag = dt.Rows[i]["Tag"].ToString(),
                    TagId = dt.Rows[i]["TagId"].ToString(),
                    Added_By = dt.Rows[i]["Added_By"].ToString(),
                    AddedOn = dt.Rows[i]["AddedOn"].ToString(),
                    FileName = dt.Rows[i]["FileName"].ToString(),
                    AttachmentType = dt.Rows[i]["AttachmentType"].ToString(),
                    Rperson = dt.Rows[i]["Rperson"].ToString(),
                    feedback = k

                });
            }
            return Json(new { Status = "Success", lst = notes });
        }


        [HttpPost]
        public ActionResult SetHelpFul(string ContentId, string HelpFulOrNot)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            string q = string.Empty;
            string sid = (Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString());
            DataTable d = MyConnections.Select("Select * from exrtacontentfeedbacktable where ContentId='" + ContentId + "' and UserId='" + sid + "'", "Attendance");
            if (d.Rows.Count > 0)
            {
                if (HelpFulOrNot == "Yes")
                {
                    q = "update `exrtacontentfeedbacktable` set  HelpFul=1,NotHelpFul=0 where  ContentId='" + ContentId + "' and UserId='" + sid + "';";
                }
                else
                {
                    q = "update `exrtacontentfeedbacktable` set  HelpFul=0,NotHelpFul=1 where  ContentId='" + ContentId + "' and UserId='" + sid + "';";
                }
            }
            else
            {
                if (HelpFulOrNot == "Yes")
                {
                    q = "insert INTO `exrtacontentfeedbacktable` (ContentId,UserId,HelpFul,NotHelpFul) VALUES ('" + ContentId + "','" + sid + "',1,0);";
                }
                else
                {
                    q = "insert INTO `exrtacontentfeedbacktable` (ContentId,UserId,HelpFul,NotHelpFul) VALUES ('" + ContentId + "','" + sid + "',0,1);";
                }
            }



            MyConnections.DeleteInsertUpdate(q, "Attendance");
            return Json(new { Status = "Success" });
        }

        #region service request changes

        //changes by Jay
        [WebMethod]
        public ActionResult GetCountry()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            try
            {
                DataTable dtC = ExecuteMe.Select("SELECT DISTINCT Country FROM signup_admission_office ORDER BY Country", "Lms");
                List<object> csd = new List<object>();
                foreach (DataRow item in dtC.Rows)
                {
                    csd.Add(new
                    {
                        Country = item["Country"],
                    });
                }
                return Json(new { clist = csd }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { clist = "No List" }, JsonRequestBehavior.AllowGet);
            }
        }
        //changes by Jay
        [HttpPost]
        public ActionResult UploadImage(string PreviewSrc)
        {
            if (PreviewSrc != null && PreviewSrc != "")
            {
                byte[] imageBytes = Convert.FromBase64String(PreviewSrc);

                // Convert bytes to image
                System.Drawing.Image image = ConvertBytesToImage(imageBytes);
                string previewSrcName = Session["Student_RNO"].ToString() + ".jpg";

                string ParentUrltemp = Export.GetParentOfRoot();
                var tempFilePath = ParentUrltemp + ("/Students/ImageToBeUpdate/") + "/";
                if (!System.IO.Directory.Exists(tempFilePath))
                {
                    System.IO.Directory.CreateDirectory(tempFilePath);
                }

                // Save the file
                image.Save(tempFilePath + previewSrcName);

                return Json(new { success = true, message = "Image uploaded successfully." });
            }
            return Json(new { success = false, message = "Image upload failed." });
        }
        public static System.Drawing.Image ConvertBytesToImage(byte[] imageBytes)
        {
            using (MemoryStream ms = new MemoryStream(imageBytes))
            {
                System.Drawing.Image image = System.Drawing.Image.FromStream(ms);
                return image;
            }
        }

        //changes by Jay
        #endregion
        
        public ActionResult PHDUploadMarksheet()
        {

            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                return View();
            }
        }
        [HttpPost]
        public ActionResult GetPhdMarksheet()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            string sid = Session["AddType"].ToString() == "Old" ? Session["Student_ID"].ToString() : Session["New_Student_ID"].ToString();
            string[] str = { "I", "II" };
            List<PhdMarksheet> list = new List<PhdMarksheet>();
            for (int i = 0; i < str.Length; i++)
            {
                PhdMarksheet co = new PhdMarksheet();
                DataTable dt = ExecuteMe.Select("SELECT Id,`Year`,`Status`,UploadedBy,DATE_FORMAT(UploadedOn,'%d.%m.%Y') 'UploadedOn',ActionReason,DATE_FORMAT(ActionOn,'%d.%m.%Y') 'ActionOn' FROM phd_marksheet_uploads WHERE Year='" + str[i] +"' and University_Roll_No='"+ Session["Student_RNO"].ToString() + "' AND `Status` IN ('Pending','Approved')", "Student");
                if (dt.Rows.Count > 0 )
                {
                    co.Id =dt.Rows[0]["Id"].ToString(); 
                    co.EncId = Export.GenerateEncrypterFileName(dt.Rows[0]["Id"].ToString()); ;
                    co.Year = str[i];
                    co.UploadedOn = dt.Rows[0]["UploadedOn"].ToString();
                    co.Remark = dt.Rows[0]["ActionReason"].ToString();
                    co.Status = dt.Rows[0]["Status"].ToString();
                    co.ActionOn = dt.Rows[0]["ActionOn"].ToString();
                }
                else
                {
                    co.Id = "";
                    co.Year = str[i];
                    co.UploadedOn = "";
                    co.Remark = "";
                    co.Status = "Not Uploded";
                    co.ActionOn = "";
                }
                list.Add(co);
            }

            List<PhdMarksheet> listRejected = new List<PhdMarksheet>();
            DataTable dtr = ExecuteMe.Select("SELECT Id,`Year`,`Status`,UploadedBy,DATE_FORMAT(UploadedOn,'%d.%m.%Y') 'UploadedOn',ActionReason,DATE_FORMAT(ActionOn,'%d.%m.%Y') 'ActionOn' FROM phd_marksheet_uploads WHERE University_Roll_No='" + Session["Student_RNO"].ToString() + "' AND `Status` IN ('Rejected')", "Student");
            foreach (DataRow item in dtr.Rows)
            {
                PhdMarksheet co = new PhdMarksheet();
                co.Id = item["Id"].ToString();
                co.EncId = Export.GenerateEncrypterFileName(item["Id"].ToString());
                co.Year = item["Year"].ToString();
                co.UploadedOn = item["UploadedOn"].ToString();
                co.Remark = item["ActionReason"].ToString();
                co.Status = item["Status"].ToString();
                co.ActionOn = item["ActionOn"].ToString();
                listRejected.Add(co);
            }
            return Json(new { list, listRejected }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult SubmitPhdMarksheet(string Year)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            ExecuteMe.DeleteInsertUpdate("INSERT INTO phd_marksheet_uploads(University_Roll_No,`Year`,UploadedBy,UploadedOn) VALUES('" + Session["Student_RNO"] + "','" + Year + "','" + Session["Student_RNO"] +"',now())", "Student");

            DataTable dtId=ExecuteMe.Select("SELECT Id FROM phd_marksheet_uploads WHERE University_Roll_No='"+ Session["Student_RNO"] + "' ORDER BY Id DESC LIMIT 1", "Student");

            return Json(new { Status = "Success", Message = "", Id = dtId.Rows[0][0].ToString() });
        }
        [HttpPost]
        public ActionResult DeletePhdMarksheet(string Tid)
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            
            DataTable dtId = ExecuteMe.Select("update phd_marksheet_uploads set `Status`='Delete',DeletedBy='"+ Session["Student_RNO"] + "',DeletedOn=now(),DeletedFrom='"+Request.UserHostAddress+"',DeleteReason='Self' WHERE Id='" + Tid + "'", "Student");

            return Json(new { Status = "Success", Message = "" });
        }
        #region Student Profile
        public ActionResult Temp()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                StudentProfile sp = new StudentProfile();
                sp.ExperienceDetails = GetCandidateExperienceDetails(Session["sid"].ToString());
                sp.LeadershipDetails = GetCandidateLeadershipDetails(Session["sid"].ToString());
                sp.StrengthWeakness = GetCandidateStrengthWeaknessDetails(Session["sid"].ToString());
                sp.AwardsAndRecognition = GetCandidateAwardAndRecognitionDetails(Session["sid"].ToString());
                sp.AchievementDetails = GetCandidateAchievementDetails(Session["sid"].ToString());
                sp.SkillsDetails = GetCandidateSkillsDetails(Session["sid"].ToString());
                sp.Memberships = GetCandidateMembershipDetails(Session["sid"].ToString());
                sp.ResearchDetails = GetCandidateResearchDetails(Session["sid"].ToString());
                sp.Projects = GetCandidateProjectDetails(Session["sid"].ToString());
                sp.ConsultancyDetails = GetCandidateConsultancyDetails(Session["sid"].ToString());
                sp.Patents = GetCandidatePatentDetails(Session["sid"].ToString());
                sp.OnlineProfiles = GetOnlineProfilesDetails(Session["sid"].ToString());
                sp.ExternalCertifications = GetExternalCertificateDetails(Session["sid"].ToString());
                sp.EducationPrint = GetEducationPrint();
                sp.StudentBasicDetails = GetBasicDetailsProfile();
                sp.KeySkills = GetKeySkillsDetails(Session["sid"].ToString());
                return View(sp);
                //return View();
            }
        }

        public ActionResult StudentProfile()
        {
            //string sidenc=Export.EncryptWithKey("1581230058","ExternalLogin");
            //string comfrom=Export.EncryptWithKey("Placement", "ExternalLogin");
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                if (Request.QueryString["sid"]!=null && Request.QueryString["comfrom"] != null)
                {
                    try
                    {
                        Session["sid"] = Export.DecryptWithKey(Request.QueryString["sid"],"ExternalLogin");
                        Session["comfrom"] = Export.DecryptWithKey(Request.QueryString["comfrom"], "ExternalLogin");
                        Session["EnableEdit"] = Session["comfrom"].ToString() == "Student";
                    }
                    catch (Exception ex)
                    {
                        Session["sid"] = string.Empty;
                        Session["comfrom"] = string.Empty;
                    }
                }
                else
                {
                    Session["sid"]= Session["Student_ID"].ToString();
                    Session["comfrom"] = "Student";
                }

                return View();
            }
        }
        public ActionResult StudentProfilePrint()
        {
            if (Session["Student_Name"] == null)
            {
                return Redirect("/Main/Index");
            }
            else
            {
                StudentProfile sp = new StudentProfile();
                sp.ExperienceDetails = GetCandidateExperienceDetails(Session["Student_ID"].ToString());
                sp.LeadershipDetails = GetCandidateLeadershipDetails(Session["Student_ID"].ToString());
                sp.StrengthWeakness = GetCandidateStrengthWeaknessDetails(Session["Student_ID"].ToString());
                sp.AwardsAndRecognition = GetCandidateAwardAndRecognitionDetails(Session["Student_ID"].ToString());
                sp.AchievementDetails = GetCandidateAchievementDetails(Session["Student_ID"].ToString());
                sp.SkillsDetails = GetCandidateSkillsDetails(Session["Student_ID"].ToString());
                sp.Memberships = GetCandidateMembershipDetails(Session["Student_ID"].ToString());
                sp.ResearchDetails = GetCandidateResearchDetails(Session["Student_ID"].ToString());
                sp.Projects = GetCandidateProjectDetails(Session["Student_ID"].ToString());
                sp.ConsultancyDetails = GetCandidateConsultancyDetails(Session["Student_ID"].ToString());
                sp.Patents = GetCandidatePatentDetails(Session["Student_ID"].ToString());
                sp.OnlineProfiles = GetOnlineProfilesDetails(Session["Student_ID"].ToString());
                sp.ExternalCertifications = GetExternalCertificateDetails(Session["Student_ID"].ToString());
                sp.EducationPrint = GetEducationPrint();
                sp.StudentBasicDetails = GetBasicDetailsProfile();
                return View(sp);
            }
        }

        public ActionResult PrintEmployee()
        {
            StudentProfile sp = new StudentProfile();
            sp.ExperienceDetails = GetCandidateExperienceDetails(Session["Student_ID"].ToString());
            sp.LeadershipDetails = GetCandidateLeadershipDetails(Session["Student_ID"].ToString());
            sp.StrengthWeakness = GetCandidateStrengthWeaknessDetails(Session["Student_ID"].ToString());
            sp.AwardsAndRecognition = GetCandidateAwardAndRecognitionDetails(Session["Student_ID"].ToString());
            sp.AchievementDetails = GetCandidateAchievementDetails(Session["Student_ID"].ToString());
            sp.SkillsDetails = GetCandidateSkillsDetails(Session["Student_ID"].ToString());
            sp.Memberships = GetCandidateMembershipDetails(Session["Student_ID"].ToString());
            sp.ResearchDetails = GetCandidateResearchDetails(Session["Student_ID"].ToString());
            sp.Projects = GetCandidateProjectDetails(Session["Student_ID"].ToString());
            sp.ConsultancyDetails = GetCandidateConsultancyDetails(Session["Student_ID"].ToString());
            sp.Patents = GetCandidatePatentDetails(Session["Student_ID"].ToString());
            sp.OnlineProfiles = GetOnlineProfilesDetails(Session["Student_ID"].ToString());
            sp.ExternalCertifications = GetExternalCertificateDetails(Session["Student_ID"].ToString());
            sp.EducationPrint = GetEducationPrint();
            sp.StudentBasicDetails = GetBasicDetailsProfile();

            var report = new Rotativa.ViewAsPdf("StudentProfilePrint", sp)
            {
                PageOrientation = Rotativa.Options.Orientation.Portrait,
                PageSize = Rotativa.Options.Size.A4,
                PageMargins = new Rotativa.Options.Margins(10, 0, 10, 0),
            };
            return report;
        }
        [HttpPost]
        public ActionResult GetStudentDetailsProfile()
        {
            if (Session["Student_Name"] == null)
            {
                return null;
            }
            List<StudentBasicDetailsProfile> list = new List<StudentBasicDetailsProfile>();
            string myAbcid = "", fortigateId = "", fortigatePass = "", emaiPass = "", imgUrl = "";
            string studentID = "0";
            if (Session["AddType"].ToString() == "New") { studentID = Session["New_Student_ID"].ToString(); } else { studentID = Session["Student_ID"].ToString(); }
            try
            {
                //changes by Jay for tehsil line 1088 and 1097 as well
                DataTable dt = ExecuteMe.Select("SELECT A.Student_ID,Per_HNO,Email,Lib_Code,Mother_Name,Mother_Email,Mother_Occupation,Mother_Qualification,CAST(IF(Branch!='',CONCAT(Course,'( ',Branch,' )'),Course) AS CHAR) 'Course',Student_FName,Gender,DATE_FORMAT(DOB,'%d.%m.%Y') 'DOB',Category,Sub_Category 'SOEmail',Father_Name,Father_Email,Father_Qualification,Father_Occupation,Corr_Mob_Father,Corr_Mob_Student,Email 'SPEmail',Corr_HNO,CAST(CONCAT(Corr_Post,' ',Corr_Area) AS CHAR) 'CADDL2',CAST(CONCAT(Per_Post,' ',Per_Area) AS CHAR) 'PADDL2',Corr_Area, Corr_District,Corr_State,Corr_Pin,Corr_Country,Corr_Phno,Per_Area, Per_District,Per_State,Per_Pin,Per_Country,Per_Phno,Emergency_Person_City,Emergency_Person_Mbno,Emergency_Person_Name,Emergency_Person_Relationship,UUIDNo,A.File_No,B.Col4 'MContactNo' FROM student_master A,student_admission_extra_details B WHERE A.Student_ID=B.Student_ID AND A.Student_ID='" + studentID + "'", "Student");

                DataTable dtch = ExecuteMe.Select("SELECT CAST(IFNULL(ABCId,'') AS CHAR) AS 'ABCId',IFNULL(EmailPass,'Not Found') 'EmailPass',IFNULL(FortigateID,'Not Found') 'FID',IFNULL(FortigatePass,'Not Found') 'FPASS', EStudent_ID FROM gla_student_management.`student_semester` where Student_ID = '" + studentID + "' ", "Student");
                if (dtch.Rows.Count > 0)
                {
                    myAbcid = dtch.Rows[0]["ABCId"].ToString();
                    fortigateId = dtch.Rows[0]["FID"].ToString();
                    fortigatePass = dtch.Rows[0]["FPASS"].ToString();
                    emaiPass = dtch.Rows[0]["EmailPass"].ToString();
                    imgUrl = $"https://glauniversity.in:8111/{dtch.Rows[0]["EStudent_ID"].ToString()}.jpg";
                }

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new StudentBasicDetailsProfile
                    {
                        Course = dt.Rows[0]["Course"].ToString(),
                        Name = Export.ToTitle(dt.Rows[0]["Student_FName"].ToString()),
                        Gender = Export.ToTitle(dt.Rows[0]["Gender"].ToString()),
                        DOB = dt.Rows[0]["DOB"].ToString(),
                        SMobile = dt.Rows[0]["Corr_Mob_Student"].ToString(),
                        FName = Export.ToTitle(dt.Rows[0]["Father_Name"].ToString()),
                        FMobile = dt.Rows[0]["Corr_Mob_Father"].ToString(),
                        FOccupation = Export.ToTitle(dt.Rows[0]["Father_Occupation"].ToString()),
                        FQualifation = Export.ToTitle(dt.Rows[0]["Father_Qualification"].ToString()),
                        MName = Export.ToTitle(dt.Rows[0]["Mother_Name"].ToString()),
                        MEmail = dt.Rows[0]["Mother_Email"].ToString(),
                        MQualifation = dt.Rows[0]["Mother_Qualification"].ToString(),
                        MOccupation = dt.Rows[0]["Mother_Occupation"].ToString(),
                        SOemail = dt.Rows[i]["SOEmail"].ToString(),
                        SPemail = dt.Rows[i]["SPEmail"].ToString(),
                        FEmail = dt.Rows[i]["Father_Email"].ToString(),
                        Adhar = dt.Rows[i]["UUIDNo"].ToString(),
                        Category = dt.Rows[i]["Category"].ToString(),
                        RollNo = Session["Student_RNO"].ToString(),
                        Other = dt.Rows[i]["Lib_Code"].ToString(),
                        FileNo = dt.Rows[i]["File_No"].ToString(),

                        CAddressL1 = Export.ToTitle(dt.Rows[i]["Corr_HNO"].ToString()),
                        CAddressL2 = Export.ToTitle(dt.Rows[i]["CADDL2"].ToString()),
                        CCountry = Export.ToTitle(dt.Rows[i]["Corr_Country"].ToString()),
                        CDistrict = Export.ToTitle(dt.Rows[i]["Corr_District"].ToString()),
                        CPin = dt.Rows[i]["Corr_Pin"].ToString(),
                        CState = Export.ToTitle(dt.Rows[i]["Corr_State"].ToString()),
                        CTehsil = dt.Rows[i]["Corr_Area"].ToString(),
                        CTelephone = dt.Rows[i]["Corr_Phno"].ToString(),

                        PAddressL1 = Export.ToTitle(dt.Rows[i]["Per_HNO"].ToString()),
                        PAddressL2 = Export.ToTitle(dt.Rows[i]["PADDL2"].ToString()),
                        PCountry = Export.ToTitle(dt.Rows[i]["Per_Country"].ToString()),
                        PDistrict = Export.ToTitle(dt.Rows[i]["Per_District"].ToString()),
                        PPin = dt.Rows[i]["Per_Pin"].ToString(),
                        PState = Export.ToTitle(dt.Rows[i]["Per_State"].ToString()),
                        PTehsil = dt.Rows[i]["Per_Area"].ToString(),
                        PTelephone = dt.Rows[i]["Per_Phno"].ToString(),

                        ECity = dt.Rows[i]["Emergency_Person_City"].ToString(),
                        EContact = dt.Rows[i]["Emergency_Person_Mbno"].ToString(),
                        EName = dt.Rows[i]["Emergency_Person_Name"].ToString(),
                        ERelation = dt.Rows[i]["Emergency_Person_Relationship"].ToString(),
                        Email = dt.Rows[i]["SOEmail"].ToString(),
                        FortigateId = fortigateId,
                        FortigatePass = fortigatePass,
                        EmailPass = emaiPass,
                        MMobile = dt.Rows[i]["MContactNo"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                string ss = "<script>console.log('" + ex.ToString() + "');</script>";
            }
            return Json(new { list = list, AbcidTxt = myAbcid, imgUrl }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult LoadInitials()
        {
            try
            {
                List<string> EducationFrom = new List<string>();
                List<string> EducationTo = new List<string>();

                for (int i = DateTime.Now.Year; i >= (DateTime.Now.Year - 80); i--)
                {
                    if (i == DateTime.Now.Year)
                    {
                        EducationTo.Add("Pursuing");
                    }
                    EducationFrom.Add(i.ToString());
                    EducationTo.Add(i.ToString());
                }

                bool IsPersonalFilled = false;

                PersonalDetails personalDetails = new PersonalDetails();

                if (!string.IsNullOrWhiteSpace(personalDetails.Id))
                {
                    IsPersonalFilled = true;
                }

                //List<EducationDetailsProfile> EducationDetails = GetCandidateEducationDetails(Session["Student_ID"].ToString());

                List<ExperienceDetails> ExperienceDetails = GetCandidateExperienceDetails(Session["sid"].ToString());

                List<SkillsDetails> ITSkillsDetails = GetCandidateSkillsDetails(Session["sid"].ToString());

                List<LeadershipDetails> LeaderShipDetails = GetCandidateLeadershipDetails(Session["sid"].ToString());

                List<AchievementDetails> AchievementDetails = GetCandidateAchievementDetails(Session["sid"].ToString());

                List<StrengthWeakness> StrengthWeaknessesDetails = GetCandidateStrengthWeaknessDetails(Session["sid"].ToString());

                List<AwardsAndRecognition> AwardsAndRecognitionDetails = GetCandidateAwardAndRecognitionDetails(Session["sid"].ToString());

                List<Membership> MembershipDetails = GetCandidateMembershipDetails(Session["sid"].ToString());

                List<Projects> ProjectDetails = GetCandidateProjectDetails(Session["sid"].ToString());

                List<ConsultancyDetails> ConsultancyDetails = GetCandidateConsultancyDetails(Session["sid"].ToString());

                List<Patents> PatentDetails = GetCandidatePatentDetails(Session["sid"].ToString());

                List<Books> BookDetails = GetCandidateBooksDetails(Session["sid"].ToString());

                //SalaryDetails SalaryDetails = GetCandidateSalaryDetails(Session["Student_ID"].ToString());

                List<ResearchDetails> ResearchDetails = GetCandidateResearchDetails(Session["sid"].ToString());

                List<OnlineProfiles> OnlineProfiles = GetOnlineProfilesDetails(Session["sid"].ToString());

                List<ExternalCertification> ExternalCertifications = GetExternalCertificateDetails(Session["sid"].ToString());

                bool ResumeUploaded = IsUserResumeExists(Session["sid"].ToString());

                //string PhotoPath = "../UserAssests/Profile/" + GetEncryptedFileName(Session["sid"].ToString()) + ".jpg";

                string ResumePath = "../UserAssests/Resume/" + GetEncryptedFileName(Session["sid"].ToString()) + ".pdf";

                List<string> Media = GetMedia();

                List<EmpResearchDetails> EmpResearchDetails = GetEmpResearchDetails(Session["sid"].ToString());

                List<string> KeySkillsDetails = GetKeySkillsDetails(Session["sid"].ToString());                

                JsonResult jsonResult = Json(new { Status = Constants.Success, Message = "Success", GeoLocations = GetAllGeoLocations(), EducationFrom = EducationFrom, EducationTo = EducationTo, IsPersonalFilled = IsPersonalFilled, ExperienceDetails = ExperienceDetails, ITSkillsDetails = ITSkillsDetails, LeaderShipDetails = LeaderShipDetails, AchievementDetails = AchievementDetails, StrengthWeaknessesDetails = StrengthWeaknessesDetails, AwardsAndRecognitionDetails = AwardsAndRecognitionDetails, MembershipDetails = MembershipDetails, ProjectDetails = ProjectDetails, ConsultancyDetails = ConsultancyDetails, PatentDetails = PatentDetails, BookDetails = BookDetails, ResearchDetails = ResearchDetails, ResumeUploaded = ResumeUploaded, ResumePath = ResumePath, Media = Media, EmpResearchDetails = EmpResearchDetails, OnlineProfiles = OnlineProfiles, ExternalCertifications = ExternalCertifications, KeySkillsDetails = KeySkillsDetails }, JsonRequestBehavior.AllowGet);

                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> UploadResumeTest()
        {
            try
            {
                if (Request.Files.Count > 0)
                {
                    try
                    {
                        if (!Directory.Exists(Server.MapPath("~/UserAssests/ScannedResume/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/UserAssests/ScannedResume/"));
                        }
                        var file = Request.Files[0];
                        if (file != null && file.ContentLength > 0)
                        {
                            var extension = System.IO.Path.GetExtension(file.FileName).ToLower();
                            var validExtensions = new[] { ".pdf" };
                            if (!validExtensions.Contains(extension))
                            {
                                return Json(new { Status = Constants.Error, Message = "Sorry!! Only .pdf File Are Allowed....." }, JsonRequestBehavior.AllowGet);
                            }

                            bool isValid = FileHelper.IsValidFile(FileHelper.GetFileBitesNew(file), "pdf");

                            if (!isValid)
                            {
                                return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid/Corrupted File Found..... " }, JsonRequestBehavior.AllowGet);
                            }

                            var path = System.IO.Path.Combine(Server.MapPath("~/UserAssests/ScannedResume/"), file.FileName);

                            file.SaveAs(path);

                            string result = await extractText(path);
                            string res = "";

                            if (result != null)
                            {
                                string prompt = "You are provided with an extracted text of a resume: {{result}}\r\n\r\n                            Task:\r\n                            1. Analyze whether the provided text is a valid resume or not.\r\n                            2. If the resume is valid:\r\n                               - Return an array of improvement suggestions in JSON format.\r\n                               - Each suggestion should be an object with a \"suggestion\" field.\r\n                               - Return an array of online professional profiles which should be only Github,LinkedIn,Leetcode,Hackerrank if found.\r\n                               - Each profile should be an object and should contain the online profile name and online profile url fields and add https in the url if not.\r\n                               - Return an array of Certifications if any.\r\n                               - Each certification should be an object and should contain the certificate name,certificate provider,certificate url and give the value not found if any of the field's value is null or empty.'.\r\n                               - Return an array of Skills if any.\r\n                               - Each skill should be an object and should contain skill name.\r\n                            3. If the resume is invalid:\r\n                               - Return an empty array of suggestions.\r\n                               - Return an empty array of online profiles.\r\n                               - Return an empty array of certifications.\r\n                               - Return an empty array of skills.\r\n                            4. Always return a JSON response in the following structure:\r\n                               {\r\n                                 \"isValid\": true or false,\r\n                                 \"suggestions\": [\r\n                                   { \"suggestion\": \"...\" },\r\n                                   { \"suggestion\": \"...\" }\r\n                                 ],\r\n                                 \"online_profiles\" : [\r\n                                    { \"profileName\" : \"...\", \"profileUrl\" : \"...\"},\r\n                                    { \"profileName\" : \"...\", \"profileUrl\" : \"...\"}\r\n                                 ],\r\n                                 \"certifications\" : [\r\n                                     { \"certificateName\" : \"...\", \"certificateProvider\" : \"...\", \"certificateUrl\" : \"...\"},\r\n                                     { \"certificateName\" : \"...\", \"certificateProvider\" : \"...\", \"certificateUrl\" : \"...\"}\r\n                                 ],\r\n                                 \"skills\" : [\r\n                                     { \"skill\" : \"...\"}\r\n                                 ]\r\n                               }\r\n\r\n                                Important:\r\n                                - The \"isValid\" flag must be 'true' only if the text has clear resume components such as Name, Contact Information, Education, Skills, Experience, or similar relevant sections.\r\n                                - The \"isValid\" flag must be 'false' if the text does not follow the structure or content of a resume.\r\n\r\n                                Return only the JSON object. Do not add any additional explanation.";

                                prompt = prompt.Replace("{{result}}",result);
                                res = GenerateQuestionsAPI(prompt);
                            }

                            return Json(new { Status = Constants.Success, Message = "Resume Uploaded successfully", result ,res});
                        }
                        else
                        {
                            return Json(new { Status = Constants.Error, Message = "Sorry!! Error During File Uploading.. Try Again..." }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    catch (Exception e)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Error During File Uploading.. Try Again...", Exception = e }, JsonRequestBehavior.AllowGet);
                    }
                }

                return Json(new { Status = Constants.Error, Message = "Sorry!! File Not Found To Upload... Try Again..." }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }


        public class Suggestion
        {
            public string suggestion { get; set; }
        }

        public class OnlineProfile
        {
            public string profileName { get; set; }
            public string profileUrl { get; set; }
        }

        public class Skill
        {
            public string skill { get; set; }
        }

        public class ResumeSection
        {
            public bool isValid { get; set; }
            public List<Suggestion> suggestions { get; set; }
            public List<OnlineProfile> online_profiles { get; set; }
            public List<string> certifications { get; set; }
            public List<Skill> skills { get; set; }
        }


        public async Task<string> extractText(string filePath)
        {
            try
            {
                string text = await ExtractTextFromPdf(filePath);
                return text;
            }
            catch (Exception e)
            {
                return "Something went wrong...";
            }
        }

        private async Task<string> ExtractTextFromPdf(string filePath)
        {
            StringBuilder textBuilder = new StringBuilder();

            using (PdfReader reader = new PdfReader(filePath))
            {
                for (int i = 1; i <= reader.NumberOfPages; i++)
                {
                    try
                    {
                        var strategy = new LocationTextExtractionStrategy();
                        string pageText = PdfTextExtractor.GetTextFromPage(reader, i, strategy);
                        textBuilder.AppendLine(pageText);
                    }
                    catch (Exception e)
                    {
                        textBuilder.AppendLine($"[Page {i} could not be read: {e.Message}]");
                    }
                }
            }

            return textBuilder.ToString();
        }

        public static List<StudentBasicDetailsProfile> GetBasicDetailsProfile()
        {
            List<StudentBasicDetailsProfile> list = new List<StudentBasicDetailsProfile>();
            string myAbcid = "", fortigateId = "", fortigatePass = "", emaiPass = "", imgUrl = "";
            string studentID = "0";
            if (System.Web.HttpContext.Current.Session["AddType"].ToString() == "New")
            {
                studentID = System.Web.HttpContext.Current.Session["sid"].ToString();
            }
            else
            {
                studentID = System.Web.HttpContext.Current.Session["sid"].ToString();
            }
            //changes by Jay for tehsil line 1088 and 1097 as well
            DataTable dt = ExecuteMe.Select("SELECT A.Student_ID,Per_HNO,Email,Lib_Code,Mother_Name,Mother_Email,Mother_Occupation,Mother_Qualification,CAST(IF(Branch!='',CONCAT(Course,'( ',Branch,' )'),Course) AS CHAR) 'Course',Student_FName,Gender,DATE_FORMAT(DOB,'%d.%m.%Y') 'DOB',Category,Sub_Category 'SOEmail',Father_Name,Father_Email,Father_Qualification,Father_Occupation,Corr_Mob_Father,Corr_Mob_Student,Email 'SPEmail',Corr_HNO,CAST(CONCAT(Corr_Post,' ',Corr_Area) AS CHAR) 'CADDL2',CAST(CONCAT(Per_Post,' ',Per_Area) AS CHAR) 'PADDL2',Corr_Area, Corr_District,Corr_State,Corr_Pin,Corr_Country,Corr_Phno,Per_Area, Per_District,Per_State,Per_Pin,Per_Country,Per_Phno,Emergency_Person_City,Emergency_Person_Mbno,Emergency_Person_Name,Emergency_Person_Relationship,UUIDNo,A.File_No,B.Col4 'MContactNo' FROM student_master A,student_admission_extra_details B WHERE A.Student_ID=B.Student_ID AND A.Student_ID='" + studentID + "'", "Student");

            DataTable dtch = ExecuteMe.Select("SELECT CAST(IFNULL(ABCId,'') AS CHAR) AS 'ABCId',IFNULL(EmailPass,'Not Found') 'EmailPass',IFNULL(FortigateID,'Not Found') 'FID',IFNULL(FortigatePass,'Not Found') 'FPASS', EStudent_ID FROM gla_student_management.`student_semester` where Student_ID = '" + studentID + "' ", "Student");
            if (dtch.Rows.Count > 0)
            {
                myAbcid = dtch.Rows[0]["ABCId"].ToString();
                fortigateId = dtch.Rows[0]["FID"].ToString();
                fortigatePass = dtch.Rows[0]["FPASS"].ToString();
                emaiPass = dtch.Rows[0]["EmailPass"].ToString();
                imgUrl = $"https://glauniversity.in:8111/{dtch.Rows[0]["EStudent_ID"].ToString()}.jpg";
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new StudentBasicDetailsProfile
                {
                    Course = dt.Rows[0]["Course"].ToString(),
                    Name = Export.ToTitle(dt.Rows[0]["Student_FName"].ToString()),
                    Gender = Export.ToTitle(dt.Rows[0]["Gender"].ToString()),
                    DOB = dt.Rows[0]["DOB"].ToString(),
                    SMobile = dt.Rows[0]["Corr_Mob_Student"].ToString(),
                    FName = Export.ToTitle(dt.Rows[0]["Father_Name"].ToString()),
                    FMobile = dt.Rows[0]["Corr_Mob_Father"].ToString(),
                    FOccupation = Export.ToTitle(dt.Rows[0]["Father_Occupation"].ToString()),
                    FQualifation = Export.ToTitle(dt.Rows[0]["Father_Qualification"].ToString()),
                    MName = Export.ToTitle(dt.Rows[0]["Mother_Name"].ToString()),
                    MEmail = dt.Rows[0]["Mother_Email"].ToString(),
                    MQualifation = dt.Rows[0]["Mother_Qualification"].ToString(),
                    MOccupation = dt.Rows[0]["Mother_Occupation"].ToString(),
                    SOemail = dt.Rows[i]["SOEmail"].ToString(),
                    SPemail = dt.Rows[i]["SPEmail"].ToString(),
                    FEmail = dt.Rows[i]["Father_Email"].ToString(),
                    Adhar = dt.Rows[i]["UUIDNo"].ToString(),
                    Category = dt.Rows[i]["Category"].ToString(),
                    RollNo = System.Web.HttpContext.Current.Session["Student_RNO"].ToString(),
                    Other = dt.Rows[i]["Lib_Code"].ToString(),
                    FileNo = dt.Rows[i]["File_No"].ToString(),

                    CAddressL1 = Export.ToTitle(dt.Rows[i]["Corr_HNO"].ToString()),
                    CAddressL2 = Export.ToTitle(dt.Rows[i]["CADDL2"].ToString()),
                    CCountry = Export.ToTitle(dt.Rows[i]["Corr_Country"].ToString()),
                    CDistrict = Export.ToTitle(dt.Rows[i]["Corr_District"].ToString()),
                    CPin = dt.Rows[i]["Corr_Pin"].ToString(),
                    CState = Export.ToTitle(dt.Rows[i]["Corr_State"].ToString()),
                    CTehsil = dt.Rows[i]["Corr_Area"].ToString(),
                    CTelephone = dt.Rows[i]["Corr_Phno"].ToString(),

                    PAddressL1 = Export.ToTitle(dt.Rows[i]["Per_HNO"].ToString()),
                    PAddressL2 = Export.ToTitle(dt.Rows[i]["PADDL2"].ToString()),
                    PCountry = Export.ToTitle(dt.Rows[i]["Per_Country"].ToString()),
                    PDistrict = Export.ToTitle(dt.Rows[i]["Per_District"].ToString()),
                    PPin = dt.Rows[i]["Per_Pin"].ToString(),
                    PState = Export.ToTitle(dt.Rows[i]["Per_State"].ToString()),
                    PTehsil = dt.Rows[i]["Per_Area"].ToString(),
                    PTelephone = dt.Rows[i]["Per_Phno"].ToString(),

                    ECity = dt.Rows[i]["Emergency_Person_City"].ToString(),
                    EContact = dt.Rows[i]["Emergency_Person_Mbno"].ToString(),
                    EName = dt.Rows[i]["Emergency_Person_Name"].ToString(),
                    ERelation = dt.Rows[i]["Emergency_Person_Relationship"].ToString(),
                    Email = dt.Rows[i]["SOEmail"].ToString(),
                    FortigateId = fortigateId,
                    FortigatePass = fortigatePass,
                    EmailPass = emaiPass,
                    MMobile = dt.Rows[i]["MContactNo"].ToString(),
                    E_Student_Id = imgUrl
                });
            }
            return list;
        }

        public static List<EducationDetails> GetEducationPrint()
        {
            string[] splt = System.Web.HttpContext.Current.Session["Details"].ToString().Split('#');

            EducationDetails edu = new EducationDetails();
            DataTable dt = ExecuteMe.Select("select * from student_master where Student_ID = '" + System.Web.HttpContext.Current.Session["sid"].ToString() + "'", "Student");

            edu.Rno10 = dt.Rows[0]["High_RNo"].ToString();
            edu.Rno12 = dt.Rows[0]["Inter_RNo"].ToString();
            edu.Rno13 = dt.Rows[0]["Grad_RNo"].ToString();
            edu.Rno14 = dt.Rows[0]["PG_RNo"].ToString();
            edu.CheckUpTo = Convert.ToInt32(splt[4]);
            edu.StreamTen = Export.ToTitle(dt.Rows[0][40].ToString());
            edu.Subject10 = dt.Rows[0][43].ToString();
            edu.MaxMarks10 = dt.Rows[0][44].ToString();
            edu.MarkObtains10 = dt.Rows[0][45].ToString();
            edu.Percentage10 = dt.Rows[0][46].ToString();
            edu.StreamTen = dt.Rows[0]["High_Stream"].ToString();
            edu.Board10 = dt.Rows[0]["High_Board"].ToString();
            edu.PassingYear10 = dt.Rows[0]["High_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["High_Year"].ToString();

            edu.Stream12 = dt.Rows[0][47].ToString();
            edu.Subject12 = dt.Rows[0][50].ToString();
            edu.MaxMarks12 = dt.Rows[0][51].ToString();
            edu.MarkObtains12 = dt.Rows[0][52].ToString();
            edu.Percentage12 = dt.Rows[0][53].ToString();
            edu.Stream12 = Export.ToTitle(dt.Rows[0]["Inter_Stream"].ToString());
            edu.Board12 = dt.Rows[0]["Inter_Board"].ToString();
            edu.PassingYear12 = dt.Rows[0]["Inter_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["Inter_Year"].ToString(); ;


            edu.Subject13 = dt.Rows[0][57].ToString();
            edu.MaxMarks13 = dt.Rows[0][58].ToString();
            edu.MarkObtains13 = dt.Rows[0][59].ToString();
            edu.Percentage13 = dt.Rows[0][60].ToString();
            edu.Stream13 = Export.ToTitle(dt.Rows[0]["Grad_Stream"].ToString());
            edu.Board13 = dt.Rows[0]["Grad_Board"].ToString();
            edu.PassingYear13 = dt.Rows[0]["Grad_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["Grad_Year"].ToString();

            edu.Stream14 = dt.Rows[0][61].ToString();
            edu.Subject14 = dt.Rows[0][64].ToString();
            edu.MaxMarks14 = dt.Rows[0][65].ToString();
            edu.MarkObtains14 = dt.Rows[0][66].ToString();
            edu.Percentage14 = dt.Rows[0][67].ToString();
            edu.Stream14 = Export.ToTitle(dt.Rows[0]["PG_Stream"].ToString());
            edu.Board14 = dt.Rows[0]["PG_Board"].ToString();
            edu.PassingYear14 = dt.Rows[0]["PG_Year"].ToString() == "Awaited" ? "" : dt.Rows[0]["PG_Year"].ToString();
            edu.High_School = dt.Rows[0]["High_School"].ToString() == "Awaited" ? "" : dt.Rows[0]["High_School"].ToString();
            edu.Inter_School = dt.Rows[0]["Inter_School"].ToString() == "Awaited" ? "" : dt.Rows[0]["Inter_School"].ToString();
            edu.Grad_School = dt.Rows[0]["Grad_School"].ToString() == "Awaited" ? "" : dt.Rows[0]["Grad_School"].ToString();
            edu.PG_School = dt.Rows[0]["PG_School"].ToString() == "Awaited" ? "" : dt.Rows[0]["PG_School"].ToString();
            List<EducationDetails> list = new List<EducationDetails>();
            list.Add(edu);
            return list;
        }

        public static bool IsUserResumeExists(string UserId)
        {
            string filePath = System.Web.HttpContext.Current.Server.MapPath("../UserAssests/Resume/" + GetEncryptedFileName(UserId) + ".pdf");
            return System.IO.File.Exists(filePath);
        }

        public static List<string> GetMedia()
        {
            using (DataTable dt = DBConnect.Select("SELECT DISTINCT Text from source_media WHERE `Status`='Active' ORDER BY Text;", new List<SQLParameters>(), "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<string> media = new List<string>(dt.Rows.Count);
                    foreach (DataRow dr in dt.Rows)
                    {
                        media.Add(dr["Text"].ToString());
                    }
                    return media;
                }
                return new List<string>();
            }
        }

        public static string GetEncryptedFileName(string FileName)
        {
            return EncryptWithKey(FileName, "HRRESOURCES".ToString()).Replace("|", "").Replace("\\", "").Replace("<", "").Replace(">", "").Replace("/", "").Replace(":", "").Replace("?", "").Replace("*", "").Replace("+", "");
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

        public static List<EmpResearchDetails> GetEmpResearchDetails(string empCode)
        {
            List<EmpResearchDetails> lst = new List<EmpResearchDetails>();

            string query = "SELECT A.Log,DOI,AcceptanceLock,Indexed,IndexedBy,IF(SUBSTRING_INDEX(B.UpdatedBy,'#',1)='GLA110414','Y','N') 'AllowEdit', ActiveGroupNo,PaymentType,BillFeedback,BillVariationRemark,BillAmount,DATE_FORMAT(BillUploadedOn,'%d.%m.%Y %h:%i %p') 'BillUploadedOn',BillStatus,DATE_FORMAT(A.UpdatedOn,'%d.%m.%Y %h:%i %p') 'On',SUBSTRING_INDEX(A.UpdatedBy,'#',-1) 'By',RecordStatus,CreateFrom,ActiveGroupNo,IF(A.ArticleNo='','-',A.ArticleNo) 'ArticleNo',IF(A.Issue='','-',A.Issue) 'Issue',IF(A.Volume='','-',A.Volume) 'Volume',A.AuthorsID,B.ReferenceNo,IF(A.CitedBy!='',A.CitedBy,0) 'CitedBy',A.Source ,A.`Authors`,A.DocumentType,A.`Year`,A.Title,A.SourceTitle,Link,A.Affiliations,A.Publisher,A.PublicationStage,A.ConferenceName,ConferenceDate,ConferenceLocation,PublicationStage,TotalAuthors,GLAAuthors,EmployeeCode,EmployeeName,B.Department,Designation,A.PublicationType,IF(A.PublicationDate IS NOT NULL,DATE_FORMAT(A.PublicationDate,'%d.%m.%Y'),'') 'PublicationDate',AuthorType,AuthorRole,A.JournalCategory,A.IsPhdPaper FROM salary_management.researchbase A,salary_management.researchauthor B WHERE A.ReferenceNo=B.ReferenceNo  AND B.EmployeeCode Is not NULL and B.EmployeeCode ='" + empCode + "' and A.RecordStatus!='Deleted' And A.ResearchType='Research' and true GROUP BY A.ReferenceNo  ORDER BY A.UpdatedOn desc,A.Department,B.EmployeeName;";

            DataTable dt = ExecuteMe.Select(query, "Student");

            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(new EmpResearchDetails(dr));
            }

            return lst;
        }

        public static bool IsLogin()
        {
            return System.Web.HttpContext.Current.Session["sid"] != null;
        }

        public static UserDetails GetUserDetails()
        {
            return IsLogin() ? (UserDetails)System.Web.HttpContext.Current.Session["UserDetails"] : new UserDetails();
        }

        public static string GetCareerObjective(string UserId)
        {
            string careerObjective = "";
            string query = "SELECT CareerObjective FROM resume_skills WHERE UserId = '" + UserId + "' AND Type = 'Career Objective'";
            DataTable dt = MyConnections.Select(query,"Student");

            if(dt.Rows.Count > 0)
            {
                careerObjective = dt.Rows[0]["CareerObjective"].ToString();
                return careerObjective;
            }
            else
            {
                return careerObjective;
            }
        }

        public static PersonalDetails GetCandidatePersonalDetails(string UserId)
        {
            string query = "SELECT Id,UserId,IdentifiactionId,IdentifiactionNo,Gender,DATE_FORMAT(DOB,'%Y-%m-%d')'DOB',FatherName,MotherName,Country,State,District,Religion,MaritalStatus,Category,CorrAddress,PermanentAddress,LastUpdatedBy,DATE_FORMAT(LastUpdatedOn,'%d.%m.%Y %r')'LastUpdatedOn',LastUpdatedFrom FROM `resume_personal_details` WHERE UserId=@UserId;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };

            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    return new PersonalDetails(dt.Rows[0]);
                }
                return new PersonalDetails();
            }
        }

        public static List<EducationDetailsProfile> GetCandidateEducationDetails(string UserId)
        {
            string query = "SELECT Id,UserId,Education,University,Course,Specialization,CourseType,CourseFrom,CourseTo,Percentage,`Status`,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y')'DeleteOn',DeleteFrom FROM `resume_education` WHERE  UserId=@UserId AND `Status`='Active' ORDER BY CourseFrom DESC,CourseTo DESC;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<EducationDetailsProfile> educationDetailsList = new List<EducationDetailsProfile>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        educationDetailsList.Add(new EducationDetailsProfile(row));
                    }
                    return educationDetailsList;
                }
                return new List<EducationDetailsProfile>();
            }
        }

        public static List<ExperienceDetails> GetCandidateExperienceDetails(string UserId)
        {
            string query = "SELECT id,Userid,ExperienceType,Position,GrossSalary,Organization,DATE_FORMAT(ExpFrom,'%d %b %Y')'ExpFrom',IsCurrent,DATE_FORMAT(ExpTo,'%d %b %Y')'ExpTo',`Status`,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y')'DeleteOn',DeleteFrom,WorkedFromMonth,WorkedFromYear,WorkedTillMonth,WorkedTillYear,Location,Responsibilities FROM `resume_experience` WHERE Userid=@UserId AND `Status`='Active' ORDER BY ExpFrom DESC,ExpTo DESC;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<ExperienceDetails> experienceDetailsList = new List<ExperienceDetails>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        experienceDetailsList.Add(new ExperienceDetails(row));
                    }
                    return experienceDetailsList;
                }
                return new List<ExperienceDetails>();
            }
        }

        public static List<string> GetKeySkillsDetails(string UserId)
        {
            string query = "SELECT Id,UserId,SkillName,`Status`,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_skills` WHERE UserId=@UserId AND `Status`='Active' AND Type = 'Key Skills' ORDER BY SkillName;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<string> keySkillsList = new List<string>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        keySkillsList.Add(row["SkillName"].ToString());
                    }
                    return keySkillsList;
                }
                return new List<string>();
            }
        }

        public static List<SkillsDetails> GetCandidateSkillsDetails(string UserId)
        {
            string query = "SELECT Id,UserId,SkillName,Version,LastUsed,ExpYear,ExpMonth,`Status`,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_skills` WHERE UserId=@UserId AND `Status`='Active' AND Type != 'Key Skills' ORDER BY SkillName,Version;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<SkillsDetails> skillsDetailsList = new List<SkillsDetails>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        skillsDetailsList.Add(new SkillsDetails(row));
                    }
                    return skillsDetailsList;
                }
                return new List<SkillsDetails>();
            }
        }

        public static List<OnlineProfiles> GetOnlineProfilesDetails(string UserId)
        {
            string query = "SELECT Id,UserId,ProfileType,ProfileUrl,`Status`,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_online_profiles` WHERE UserId=@UserId AND `Status`='Active';";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<OnlineProfiles> onlineProfilesList = new List<OnlineProfiles>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        onlineProfilesList.Add(new OnlineProfiles(row));
                    }
                    return onlineProfilesList;
                }
                return new List<OnlineProfiles>();
            }
        }
        public static List<ExternalCertification> GetExternalCertificateDetails(string UserId)
        {
            string query = "SELECT Id,UserId,CertificationName,CertificationProvider,CertificationUrl,`Status`,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_external_certifications` WHERE UserId=@UserId AND `Status`='Active';";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<ExternalCertification> externalCertificationList = new List<ExternalCertification>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        externalCertificationList.Add(new ExternalCertification(row));
                    }
                    return externalCertificationList;
                }
                return new List<ExternalCertification>();
            }
        }

        public static List<LeadershipDetails> GetCandidateLeadershipDetails(string UserId)
        {
            string query = "SELECT Id,UserId,LeadershipRole,TeamSize,DurationFrom,DurationTo,Description,LeavingReason,Status,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_leadership` WHERE UserId=@UserId AND `Status`='Active' ORDER BY DurationFrom DESC,DurationTo DESC;";

            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<LeadershipDetails> leadershipDetailsList = new List<LeadershipDetails>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        leadershipDetailsList.Add(new LeadershipDetails(row));
                    }
                    return leadershipDetailsList;
                }
                return new List<LeadershipDetails>();
            }
        }

        public static List<AchievementDetails> GetCandidateAchievementDetails(string UserId)
        {
            string query = "SELECT Id,UserId,Year,Title,Level,OtherDetails,Status,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom,DATE_FORMAT(EventDate,'%d.%m.%Y %r')'EventDate',PositionScored,EventOrganiser,EventAddress,Category from resume_achievement WHERE UserId=@UserId AND Status='Active';";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<AchievementDetails> achievementDetailsList = new List<AchievementDetails>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        achievementDetailsList.Add(new AchievementDetails(row));
                    }
                    return achievementDetailsList;
                }
                return new List<AchievementDetails>();
            }
        }

        public static List<StrengthWeakness> GetCandidateStrengthWeaknessDetails(string UserId)
        {
            string query = "SELECT Id,UserId,Category,Title,Details,Status,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_strength_weakness` WHERE UserId=@UserId AND `Status`='Active';";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<StrengthWeakness> strengthWeaknessList = new List<StrengthWeakness>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        strengthWeaknessList.Add(new StrengthWeakness(row));
                    }
                    return strengthWeaknessList;
                }
                return new List<StrengthWeakness>();
            }
        }

        public static List<AwardsAndRecognition> GetCandidateAwardAndRecognitionDetails(string UserId)
        {
            string query = "SELECT Id,UserId,Category,AwardStatus,Year,OtherDetails,Status,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_awards` WHERE `Status`='Active' AND UserId=@UserId ORDER BY `Year` DESC;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<AwardsAndRecognition> awardsAndRecognitionList = new List<AwardsAndRecognition>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        awardsAndRecognitionList.Add(new AwardsAndRecognition(row));
                    }
                    return awardsAndRecognitionList;
                }
                return new List<AwardsAndRecognition>();
            }
        }

        public static List<Membership> GetCandidateMembershipDetails(string UserId)
        {
            string query = "SELECT Id,UserId,Details,`FromYear`,`ToYear`,`Status`,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_membership` WHERE `Status`='Active' AND UserId=@UserId ORDER BY `FromYear` DESC,ToYear DESC;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<Membership> membershipList = new List<Membership>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        membershipList.Add(new Membership(row));
                    }
                    return membershipList;
                }
                return new List<Membership>();
            }
        }

        public static List<Projects> GetCandidateProjectDetails(string UserId)
        {
            string query = "SELECT Id,UserId,Title,ClientName,ProjectStatus,Duration,Detail,Status,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom," +
                "WorkedFromMonth,WorkedFromYear,WorkedTillMonth,WorkedTillYear,ToolsTech,ProjectLevel,TeamSize,ProjectRole" +
                " FROM `resume_projects` WHERE UserId=@UserId AND `Status`='Active' ORDER BY Title DESC;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<Projects> projectList = new List<Projects>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        projectList.Add(new Projects(row));
                    }
                    return projectList;
                }
                return new List<Projects>();
            }
        }
        public static List<ConsultancyDetails> GetCandidateConsultancyDetails(string UserId)
        {
            string query = "SELECT Id,UserId,Title,Amount,FromYear,ToYear,Status,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_consultancy` WHERE `Status`='Active' AND UserId=@UserId ORDER BY FromYear DESC,ToYear DESC;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<ConsultancyDetails> consultancyList = new List<ConsultancyDetails>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        consultancyList.Add(new ConsultancyDetails(row));
                    }
                    return consultancyList;
                }
                return new List<ConsultancyDetails>();
            }
        }

        public static List<Patents> GetCandidatePatentDetails(string UserId)
        {
            string query = "SELECT Id,UserId,Title,Scope,Agency,Stage,ApplicationNo,Status,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_patents` WHERE UserId=@UserId AND `Status`='Active' ORDER BY Title;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<Patents> patentList = new List<Patents>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        patentList.Add(new Patents(row));
                    }
                    return patentList;
                }
                return new List<Patents>();
            }
        }

        public static List<Books> GetCandidateBooksDetails(string UserId)
        {
            string query = "SELECT Id,UserId,Title,Publisher,BookYear,Status,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom from resume_books WHERE `Status`='Active' AND UserId=@UserId ORDER BY BookYear DESC";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<Books> booksList = new List<Books>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        booksList.Add(new Books(row));
                    }
                    return booksList;
                }
                return new List<Books>();
            }
        }

        public static SalaryDetails GetCandidateSalaryDetails(string UserId)
        {
            string query = "SELECT Id,UserId,CurrentSalary,ExpectedSalary,DATE_FORMAT(DOJ,'%Y-%m-%d')'DOJ',DATE_FORMAT(DOJ,'%d %b %Y')'PrevDOJShow',Status,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom FROM `resume_salary` WHERE UserId=@UserId AND `Status`='Active' LIMIT 1;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    return new SalaryDetails(dt.Rows[0]);
                }
                return new SalaryDetails();
            }
        }

        public static List<ResearchDetails> GetCandidateResearchDetails(string UserId)
        {
            string query = "SELECT id,UserId,Type,DocumentType,Title,AuthorPosition,PublicationLink,`Status`,SubmitBy,DATE_FORMAT(SubmitOn,'%d.%m.%Y %r')'SubmitOn',SubmitFrom,UpdatedBy,DATE_FORMAT(UpdatedOn,'%d.%m.%Y %r')'UpdatedOn',UpdatedFrom,DeleteBy,DATE_FORMAT(DeleteOn,'%d.%m.%Y %r')'DeleteOn',DeleteFrom, ApprovalStatus,ActionBy,DATE_FORMAT(ActionOn,'%d.%m.%Y %r')'ActionOn',ActionRemark,Document FROM `resume_research_author_details` WHERE `Status`!='Deleted' AND UserId=@UserId ORDER By `Status`,ApprovalStatus;";

            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", UserId)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<ResearchDetails> researchDetailsList = new List<ResearchDetails>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        researchDetailsList.Add(new ResearchDetails(row, researchDetailsList.Count == 0));
                    }
                    return researchDetailsList;
                }
                return new List<ResearchDetails>();
            }
        }

        public static List<ResearchSummary> GetResearchSummary(string userId)
        {
            string q = $"SELECT DocumentType,Type,Count(*) AS 'TotalPapers',SUM(IF(AuthorPosition=1,1,0))'FirstAuthor',SUM(IF(AuthorPosition!=1,1,0))'AnotherAuthor' FROM `resume_research_author_details` WHERE UserId=@UserId AND `Status`='Active' GROUP BY DocumentType,Type ORDER BY DocumentType DESC,Type;";

            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@UserId", userId)
            };

            using (DataTable dt = DBConnect.Select(q, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<ResearchSummary> researchSummaryList = new List<ResearchSummary>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        researchSummaryList.Add(new ResearchSummary
                        {
                            DocumentType = row["DocumentType"].ToString(),
                            Type = row["Type"].ToString(),
                            TotalPapers = row["TotalPapers"].ToString(),
                            FirstAuthor = row["FirstAuthor"].ToString(),
                            AnotherAuthor = row["AnotherAuthor"].ToString()
                        });
                    }
                    return researchSummaryList;
                }
                return new List<ResearchSummary>();
            }

        }

        public static List<GeoLocations> GetAllGeoLocations()
        {
            using (DataTable dt = DBConnect.Select("SELECT Country,State,District FROM placement_management.geo_master WHERE Country='India' ORDER BY Country,State,District", new List<SQLParameters>(), "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<GeoLocations> geoLocations = new List<GeoLocations>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        geoLocations.Add(new GeoLocations(row));
                    }
                    return geoLocations;
                }
                return new List<GeoLocations>();
            }
        }

        public static string GetBlankIfNull(object obj)
        {
            return obj?.ToString() ?? "";
        }

        public static List<string> GetAllInstituitions(string ForType)
        {
            string query = "SELECT DISTINCT `Name` FROM recruitment.education_institutes WHERE `Status`='Active' AND FIND_IN_SET(@ForType,ForType) ORDER BY `Name` ;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@ForType", ForType)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<string> institutions = new List<string>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        institutions.Add(row[0].ToString());
                    }
                    return institutions;
                }
                return new List<string>();
            }
        }

        public static List<string> GetAllCourses(string Type)
        {
            string query = "SELECT DISTINCT Course FROM recruitment.education_courses WHERE `Status`='Active' AND EducationLevel=@EducationLevel ORDER BY Course;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@EducationLevel", Type)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<string> courses = new List<string>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        courses.Add(row[0].ToString());
                    }
                    return courses;
                }
                return new List<string>();
            }
        }
        public static List<string> GetAllSpecializations(string Course)
        {
            string query = "SELECT DISTINCT Specialization FROM recruitment.education_courses WHERE `Status`='Active' AND Course=@Course AND Specialization IS NOT NULL ORDER BY Specialization;";
            List<SQLParameters> parameters = new List<SQLParameters>
            {
                new SQLParameters("@Course", Course)
            };
            using (DataTable dt = DBConnect.Select(query, parameters, "Student"))
            {
                if (dt?.Rows.Count > 0)
                {
                    List<string> specializations = new List<string>(dt.Rows.Count);
                    foreach (DataRow row in dt.Rows)
                    {
                        specializations.Add(row[0].ToString());
                    }
                    return specializations;
                }
                return new List<string>();
            }
        }

        [HttpPost]
        public ActionResult LoadInstitutions(string Type)
        {
            try
            {
                //if (!IsLogin())
                //{
                //    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                //}

                List<string> Institutions = GetAllInstituitions(Type);

                List<string> Courses = GetAllCourses(Type);

                return Json(new { Status = Constants.Success, Message = "Success...", Institutions = Institutions, Courses = Courses }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult LoadSpecializatiions(string Course)
        {
            try
            {
                //if (!IsLogin())
                //{
                //    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                //}

                List<string> Specializations = GetAllSpecializations(Course);

                return Json(new { Status = Constants.Success, Message = "Success...", Specializations = Specializations }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        public static string GetDBDate(string Date)
        {
            if (string.IsNullOrWhiteSpace(Date))
            {
                return null;
            }
            return Convert.ToDateTime(Date).ToString("yyyy-MM-dd");
        }

        public static string GetIP()
        {
            return System.Web.HttpContext.Current.Request.UserHostAddress;
        }


        [HttpPost]
        public ActionResult SaveEducationDetails(EducationDetailsProfile education)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                if (education.University == "Other")
                {
                    education.University = education.UniversityOther.ToString();
                }

                string query = "INSERT INTO `resume_education` (UserId,Education,University,Course,Specialization,CourseType,CourseFrom,CourseTo,Percentage,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@Education,@University,@Course,@Specialization,@CourseType,@CourseFrom,@CourseTo,@Percentage,@SubmitBy,NOW(),@IP)";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserID", Session["sid"].ToString()),
                    new SQLParameters("@Education", education.Education),
                    new SQLParameters("@University", education.University),
                    new SQLParameters("@Course", education.Course),
                    new SQLParameters("@Specialization", education.Specialization),
                    new SQLParameters("@CourseType", education.CourseType),
                    new SQLParameters("@CourseFrom", education.CourseFrom),
                    new SQLParameters("@CourseTo", education.CourseTo),
                    new SQLParameters("@Percentage", education.Percentage),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP()),

                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Education Details Added", "Education Details Added Successfully. ( " + education.Education + " / " + education.University + " / " + education.Course + " / " + education.Specialization + " / " + education.CourseType + " / " + education.CourseFrom + " / " + education.CourseTo + " / " + education.Percentage + " )");

                List<EducationDetailsProfile> EducationDetails = GetCandidateEducationDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Education Details Added Successfully...", EducationDetails = EducationDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteEducationDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_education WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Education Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }
                query = "UPDATE `resume_education` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Education Details Deleted", "Education Details Deleted Successfully. ( Education Record Id : " + Id + " )");

                List<EducationDetailsProfile> EducationDetails = GetCandidateEducationDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Education Details Deleted Successfully...", EducationDetails = EducationDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveExperienceDetails(ExperienceDetails experience)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                //experience.ExpFrom = GetDBDate(experience.ExpFrom);
                //if (experience.IsCurrent != "Yes")
                //{
                //    experience.ExpTo = GetDBDate(experience.ExpTo);
                //}
                //else
                //{
                //    experience.ExpTo = null;
                //}

                string query = "INSERT INTO `resume_experience` (Userid,ExperienceType,Position,Organization,SubmitBy,SubmitOn,SubmitFrom,Location,WorkedFromMonth,WorkedFromYear,WorkedTillMonth,WorkedTillYear,Responsibilities) VALUES (@UserId,@ExperienceType,@Position,@Organization,@SubmitBy,NOW(),@IP,@Location,@WorkedFromMonth,@WorkedFromYear,@WorkedTillMonth,@WorkedTillYear,@Responsibilities);";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@ExperienceType", experience.ExperienceType),
                    new SQLParameters("@Position", experience.Position),
                    new SQLParameters("@Organization", experience.Organization),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP()),
                    new SQLParameters("@Location", experience.Location),
                    new SQLParameters("@WorkedFromMonth", experience.WorkedFromMonth),
                    new SQLParameters("@WorkedFromYear", experience.WorkedFromYear),
                    new SQLParameters("@WorkedTillMonth", experience.WorkedTillMonth),
                    new SQLParameters("@WorkedTillYear", experience.WorkedTillYear),
                    new SQLParameters("@Responsibilities", experience.Responsibilities),                    
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Experience Details Added", "Experience Details Added Successfully. ( " + experience.ExperienceType + " / " + experience.Position + " / " + experience.GrossSalary + " / " + experience.Organization + " / " + experience.ExpFrom + " / " + experience.IsCurrent + " / " + (experience.IsCurrent == "Yes" ? "Current" : experience.ExpTo.Replace("'", "")) + " )");

                List<ExperienceDetails> ExperienceDetails = GetCandidateExperienceDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Experience Details Added Successfully...", ExperienceDetails = ExperienceDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteExperienceDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_experience WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Experience Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_experience` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId",Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Experinece Details Deleted", "Experinece Details Deleted Successfully. ( Experinece Record Id : " + Id + " )");

                List<ExperienceDetails> ExperienceDetails = GetCandidateExperienceDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Experinece Details Deleted Successfully...", ExperienceDetails = ExperienceDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveITSkillsDetails(SkillsDetails skill)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO `resume_skills` (UserId,SkillName,Version,LastUsed,ExpYear,ExpMonth,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@SkillName,@Version,@LastUsed,@ExpYear,@ExpMonth,@SubmitBy,NOW(),@IP);";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@SkillName", skill.SkillName),
                    new SQLParameters("@Version", skill.Version),
                    new SQLParameters("@LastUsed", skill.LastUsed),
                    new SQLParameters("@ExpYear", skill.ExpYear),
                    new SQLParameters("@ExpMonth", skill.ExpMonth),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP()),
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Skills Details Added", "Skills Details Added Successfully. ( " + skill.SkillName + " / " + skill.Version + " / " + skill.LastUsed + " / " + skill.ExpYear + " / " + skill.ExpMonth + " )");

                List<SkillsDetails> ITSkillsDetails = GetCandidateSkillsDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Skills Details Added Successfully...", ITSkillsDetails = ITSkillsDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteITSkillsDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_skills WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Skills Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_skills` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";
                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Skills Details Deleted", "Skills Details Deleted Successfully. ( Skills Record Id : " + Id + " )");

                List<SkillsDetails> ITSkillsDetails = GetCandidateSkillsDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Skills Details Deleted Successfully...", ITSkillsDetails = ITSkillsDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveITSkillsDetailsMultiple(List<SkillsDetails> skills)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                foreach(SkillsDetails skill in skills)
                {
                    string q = "SELECT * FROM resume_skills WHERE UserId=@UserId AND SkillName=@SkillName AND `Status`='Active';";
                    List<SQLParameters> checkParameters = new List<SQLParameters>
                    {
                        new SQLParameters("@UserId", Session["sid"].ToString()),
                        new SQLParameters("@SkillName", skill.SkillName.ToLower())
                    };
                    using (DataTable dt = DBConnect.Select(q, checkParameters, "Student"))
                    {
                        if (dt.Rows.Count <= 0)
                        {
                            string query = "INSERT INTO `resume_skills` (UserId,SkillName,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@SkillName,@SubmitBy,NOW(),@IP);";

                            List<SQLParameters> parameters = new List<SQLParameters>
                            {
                                new SQLParameters("@UserId", Session["sid"].ToString()),
                                new SQLParameters("@SkillName", skill.SkillName),
                                new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                                new SQLParameters("@IP", GetIP()),
                            };

                            DBConnect.DeleteInsertUpdate(query, parameters, "Student");
                        }
                    }
                }
                
                List<SkillsDetails> ITSkillsDetails = GetCandidateSkillsDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Skills Details Added Successfully...", ITSkillsDetails = ITSkillsDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveLeadershipDetails(LeadershipDetails leadership)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT into  `resume_leadership` (UserId,LeadershipRole,TeamSize,DurationFrom,DurationTo,Description,LeavingReason,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@LeadershipRole,@TeamSize,@DurationFrom,@DurationTo,@Description,@LeavingReason,@SubmitBy,NOW(),@IP);";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@LeadershipRole", leadership.LeadershipRole),
                    new SQLParameters("@TeamSize", leadership.TeamSize),
                    new SQLParameters("@DurationFrom", leadership.DurationFrom),
                    new SQLParameters("@DurationTo", leadership.DurationTo),
                    new SQLParameters("@Description", leadership.Description),
                    new SQLParameters("@LeavingReason", leadership.LeavingReason),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP()),
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Leadership Details Added", "Leadership Details Added Successfully. ( " + leadership.LeadershipRole + " / " + leadership.TeamSize + " / " + leadership.DurationFrom + " / " + leadership.DurationTo + " )");

                List<LeadershipDetails> LeaderShipDetails = GetCandidateLeadershipDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Leadership Details Added Successfully...", LeaderShipDetails = LeaderShipDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteLeadershipDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_leadership WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Leadership Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_leadership` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";
                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Leadership Details Deleted", "Leadership Details Deleted Successfully. ( Leadership Record Id : " + Id + " )");

                List<LeadershipDetails> LeaderShipDetails = GetCandidateLeadershipDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Leadership Details Deleted Successfully...", LeaderShipDetails = LeaderShipDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveAchievementDetails(AchievementDetails achievement)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO `resume_achievement` (UserId,Year,Title,Level,SubmitBy,SubmitOn,SubmitFrom,PositionScored,EventDate,EventOrganiser,EventAddress,Category) VALUES (@UserId,@Year,@Title,@Level,@SubmitBy,NOW(),@IP,@PositionScored,@EventDate,@EventOrganiser,@EventAddress,@Category);";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@Year", achievement.Year),
                    new SQLParameters("@Title", achievement.Title),
                    new SQLParameters("@Level", achievement.Level),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP()),
                    new SQLParameters("@PositionScored", achievement.PositionScored),
                    new SQLParameters("@EventDate", Convert.ToDateTime(achievement.EventDate).ToString("yyyy-MM-dd")),
                    new SQLParameters("@EventOrganiser", achievement.EventOrganiser),
                    new SQLParameters("@EventAddress", achievement.EventAddress),
                    new SQLParameters("@Category", achievement.Category),

                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                List<AchievementDetails> AchievementDetails = GetCandidateAchievementDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Achievement Details Added Successfully...", AchievementDetails = AchievementDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteAchievementDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_achievement WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Achievement Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_achievement` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Achievement Details Deleted", "Achievement Details Deleted Successfully. ( Achievement Record Id : " + Id + " )");

                List<AchievementDetails> AchievementDetails = GetCandidateAchievementDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Achievement Details Deleted Successfully...", AchievementDetails = AchievementDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveStrengthWeaknessDetails(StrengthWeakness strengthWeakness)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO `resume_strength_weakness` (UserId,Category,Title,Details,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@Category,@Title,@Details,@SubmitBy,NOW(),@IP);";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@Category", strengthWeakness.Category),
                    new SQLParameters("@Title", strengthWeakness.Title),
                    new SQLParameters("@Details", strengthWeakness.Details),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Strength/Weakness Details Added", "Strength/Weakness Details Added Successfully. ( " + strengthWeakness.Category + " / " + strengthWeakness.Title + " / " + strengthWeakness.Details + " )");

                List<StrengthWeakness> StrengthWeaknessesDetails = GetCandidateStrengthWeaknessDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Strength/Weakness Details Added Successfully...", StrengthWeaknessesDetails = StrengthWeaknessesDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteStrengthWeaknessDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_strength_weakness WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Strength/Weakness Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_strength_weakness` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Strength/Weakness Details Deleted", "Strength/Weakness Details Deleted Successfully. ( Strength/Weakness Record Id : " + Id + " )");

                List<StrengthWeakness> StrengthWeaknessesDetails = GetCandidateStrengthWeaknessDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Strength/Weakness Details Deleted Successfully...", StrengthWeaknessesDetails = StrengthWeaknessesDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult SaveAwardAndRecognitionDetails(AwardsAndRecognition award)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO  `resume_awards` (UserId,Category,AwardStatus,Year,OtherDetails,SubmitBy,SubmitOn,SubmitFrom ) VALUES (@UserId,@Category,@AwardStatus,@Year,@OtherDetails,@SubmitBy,NOW(),@IP );";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@Category", award.Category),
                    new SQLParameters("@AwardStatus", award.AwardStatus),
                    new SQLParameters("@Year", award.Year),
                    new SQLParameters("@OtherDetails", award.OtherDetails),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Award And Recognition Details Added", "Award And Recognition Details Added Successfully. ( " + award.Category + " / " + award.AwardStatus + " / " + award.Year + " )");

                List<AwardsAndRecognition> AwardsAndRecognitionDetails = GetCandidateAwardAndRecognitionDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Award And Recognition Details Added Successfully...", AwardsAndRecognitionDetails = AwardsAndRecognitionDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteAwardAndRecognitionDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_awards WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Award And Recognition Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_awards` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Award And Recognition Details Deleted", "Award And Recognition Details Deleted Successfully. ( Award And Recognition Record Id : " + Id + " )");

                List<AwardsAndRecognition> AwardsAndRecognitionDetails = GetCandidateAwardAndRecognitionDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Award And Recognition Details Deleted Successfully...", AwardsAndRecognitionDetails = AwardsAndRecognitionDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveMembershipDetails(Membership membership)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO  `resume_membership` (UserId,Details,`FromYear`,`ToYear`,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@Details,@FromYear,@ToYear,@SubmitBy,NOW(),@IP);";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@Details", membership.Details),
                    new SQLParameters("@FromYear", membership.FromYear),
                    new SQLParameters("@ToYear", membership.ToYear),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP",  GetIP())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Membership Details Added", "Membership Details Added Successfully. ( " + membership.Details + " / " + membership.FromYear + " / " + membership.ToYear + " )");

                List<Membership> MembershipDetails = GetCandidateMembershipDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Membership Details Added Successfully...", MembershipDetails = MembershipDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteMembershipDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_membership WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Membership Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_membership` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom",GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Membership Details Deleted", "Membership Details Deleted Successfully. ( Membership Record Id : " + Id + " )");

                List<Membership> MembershipDetails = GetCandidateMembershipDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Membership Details Deleted Successfully...", MembershipDetails = MembershipDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveProjectDetails(Projects project)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO `resume_projects` (UserId,Title,ClientName,ProjectStatus,Duration,Detail,SubmitBy,SubmitOn,SubmitFrom,WorkedFromMonth,WorkedFromYear," +
                    "WorkedTillMonth,WorkedTillYear,ProjectLevel,TeamSize,ProjectRole,ToolsTech) VALUES (@UserId,@Title,@ClientName,@ProjectStatus,@Duration,@Detail,@SubmitBy,NOW(),@IP,@WorkFromMonth,@WorkFromYear,@WorkTillMonth,@WorkTillYear,@ProjectLevel,@TeamSize,@ProjectRole,@ToolsTech);";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@Title", project.Title),
                    new SQLParameters("@ClientName", project.ClientName),
                    new SQLParameters("@ProjectStatus", project.ProjectStatus),
                    new SQLParameters("@Duration", project.Duration),
                    new SQLParameters("@Detail", project.Detail),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP()),
                    new SQLParameters("@WorkFromMonth",project.WorkedFromMonth),
                    new SQLParameters("@WorkFromYear",project.WorkedFromYear),
                    new SQLParameters("@WorkTillMonth",project.WorkedTillMonth),
                    new SQLParameters("@WorkTillYear",project.WorkedTillYear),
                    new SQLParameters("@ProjectLevel",project.ProjectLevel),
                    new SQLParameters("@TeamSize",project.TeamSize.ToString()),
                    new SQLParameters("@ProjectRole",project.ProjectRole),
                    new SQLParameters("@ToolsTech",project.ToolsTech),
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                List<Projects> ProjectDetails = GetCandidateProjectDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Project Details Added Successfully...", ProjectDetails = ProjectDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteProjectDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_projects WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Project Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_projects` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Project Details Deleted", "Project Details Deleted Successfully. ( Project Record Id : " + Id + " )");

                List<Projects> ProjectDetails = GetCandidateProjectDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Project Details Deleted Successfully...", ProjectDetails = ProjectDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveConsultancyDetails(ConsultancyDetails consultancy)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO `resume_consultancy` (UserId,Title,Amount,FromYear,ToYear,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@Title,@Amount,@FromYear,@ToYear,@SubmitBy,NOW(),@IP);";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@Title", consultancy.Title),
                    new SQLParameters("@Amount", consultancy.Amount),
                    new SQLParameters("@FromYear", consultancy.FromYear),
                    new SQLParameters("@ToYear", consultancy.ToYear),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Consultancy Details Added", "Consultancy Details Added Successfully. ( " + consultancy.Title + " / " + consultancy.Amount + " / " + consultancy.FromYear + " / " + consultancy.ToYear + " )");

                List<ConsultancyDetails> ConsultancyDetails = GetCandidateConsultancyDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Consultancy Details Added Successfully...", ConsultancyDetails = ConsultancyDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteConsultancyDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_consultancy WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Consultancy Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_consultancy` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Consultancy Details Deleted", "Consultancy Details Deleted Successfully. ( Consultancy Record Id : " + Id + " )");

                List<ConsultancyDetails> ConsultancyDetails = GetCandidateConsultancyDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Consultancy Details Deleted Successfully...", ConsultancyDetails = ConsultancyDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SavePatentDetails(Patents patents)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO `resume_patents` (UserId,Title,Scope,Agency,Stage,ApplicationNo,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@Title,@Scope,@Agency,@Stage,@ApplicationNo,@SubmitBy,NOW(),@IP);";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@Title", patents.Title),
                    new SQLParameters("@Scope", patents.Scope),
                    new SQLParameters("@Agency", patents.Agency),
                    new SQLParameters("@Stage", patents.Stage),
                    new SQLParameters("@ApplicationNo", patents.ApplicationNo),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Patent Details Added", "Patent Details Added Successfully. ( " + patents.Title + " / " + patents.Scope + " / " + patents.Agency + " / " + patents.Scope + " / " + patents.ApplicationNo + " )");

                List<Patents> PatentDetails = GetCandidatePatentDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Patent Details Added Successfully...", PatentDetails = PatentDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeletePatentDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_patents WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Patent Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_patents` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Patent Details Deleted", "Patent Details Deleted Successfully. ( Patent Record Id : " + Id + " )");

                List<Patents> PatentDetails = GetCandidatePatentDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Patent Details Deleted Successfully...", PatentDetails = PatentDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveBookDetails(Books book)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO  resume_books (UserId,Title,Publisher,BookYear,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@Title,@Publisher,@BookYear,@SubmitBy,NOW(),@IP);";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@Title", book.Title),
                    new SQLParameters("@Publisher", book.Publisher),
                    new SQLParameters("@BookYear", book.BookYear),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Book Details Added", "Book Details Added Successfully. ( " + book.Title + " / " + book.Publisher + " / " + book.BookYear + " )");

                List<Books> BookDetails = GetCandidateBooksDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Book Details Added Successfully...", BookDetails = BookDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteBookDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM `resume_books` WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Book Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_books` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Book Details Deleted", "Book Details Deleted Successfully. ( Book Record Id : " + Id + " )");

                List<Books> BookDetails = GetCandidateBooksDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Book Details Deleted Successfully...", BookDetails = BookDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }


        public class AddResearchPaperDetails
        {
            public string Type { get; set; }
            public string Title { get; set; }
            public string PublicationLink { get; set; }
            public string AuthorPosition { get; set; }
            public string DocumentType { get; set; }
            public HttpPostedFileBase Document { get; set; }
        }


        [HttpPost]
        public ActionResult SaveResearchDetails(List<AddResearchPaperDetails> researchDetails)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                UserDetails userDetails = GetUserDetails();

                string query = "";
                List<SQLParameters> parameters;

                foreach (AddResearchPaperDetails research in researchDetails)
                {
                    query = "SELECT * FROM  `resume_research_author_details` WHERE UserId=@UserId AND (Title=@Title OR PublicationLink=@PublicationLink) AND Status='Active';";

                    parameters = new List<SQLParameters>
                    {
                        new SQLParameters("@UserId", Session["sid"].ToString()),
                        new SQLParameters("@Title", research.Title),
                        new SQLParameters("@PublicationLink", research.PublicationLink)
                    };

                    DataTable dt = DBConnect.Select(query, parameters, "Student");

                    if (dt.Rows.Count > 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Research Details Already Exists With Title or Publication Link:  ( " + research.Title + " / " + research.PublicationLink + " ) " }, JsonRequestBehavior.AllowGet);
                    }
                    if (research.Document != null && research.Document.ContentLength > 0)
                    {
                        bool isValid = FileHelper.IsValidFile(FileHelper.GetFileBitesNew(research.Document), "pdf");

                        if (!isValid)
                        {
                            return Json(new { Status = Constants.Error, Message = "Sorry!! Only Valid .pdf File Are Allowed. ( Make Sure Files Are Not Corrupted & Virus Infected )...." }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }

                string uploadsDirForDocs = Server.MapPath("~/UserAssests/ResearchDocuments");
                if (!Directory.Exists(uploadsDirForDocs))
                {
                    Directory.CreateDirectory(uploadsDirForDocs);
                }

                foreach (AddResearchPaperDetails research in researchDetails)
                {
                    string documentName = "";
                    if (research.Document != null && research.Document.ContentLength > 0)
                    {
                        documentName = Session["sid"].ToString() + "-" + Guid.NewGuid().ToString() + System.IO.Path.GetExtension(research.Document.FileName);
                        string filePath = System.IO.Path.Combine(uploadsDirForDocs, documentName);
                        research.Document.SaveAs(filePath);
                    }

                    query = "INSERT INTO  `resume_research_author_details` (UserId,Type,DocumentType,Title,AuthorPosition,PublicationLink,SubmitBy,SubmitOn,SubmitFrom,Document) VALUES (@UserId,@Type,@DocumentType,@Title,@AuthorPosition,@PublicationLink,@SubmitBy, NOW(),@IP,@Document);";

                    parameters = new List<SQLParameters>
                    {
                        new SQLParameters("@UserId", Session["sid"].ToString()),
                        new SQLParameters("@Type", research.Type),
                        new SQLParameters("@DocumentType", research.DocumentType),
                        new SQLParameters("@Title", research.Title),
                        new SQLParameters("@AuthorPosition", research.AuthorPosition),
                        new SQLParameters("@PublicationLink", research.PublicationLink),
                        new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                        new SQLParameters("@IP", GetIP()),
                        new SQLParameters("@Document", documentName)
                    };

                    DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                    //Generic.UploadLog(userDetails.UserId, "Research Author Details Added", "Research Author Details Added Successfully. ( " + research.Type + "  / " + research.DocumentType + " / " + research.Title + " / " + research.AuthorPosition + " / " + research.PublicationLink + " )");
                }

                //Generic.SetUserLastUpdate(userDetails.UserId);

                List<ResearchDetails> ResearchDetails = GetCandidateResearchDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Research Details Added Successfully...", ResearchDetails = ResearchDetails }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteResearchDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM `resume_research_author_details` WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";
                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Research Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_research_author_details` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";

                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Research Details Deleted", "Research Details Deleted Successfully. ( Research Record Id : " + Id + " )");

                List<ResearchDetails> ResearchDetails = GetCandidateResearchDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Research Details Deleted Successfully...", ResearchDetails = ResearchDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveOnlineProfileDetails(OnlineProfiles onlineProfileDetails)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO `resume_online_profiles` (UserId,ProfileType,ProfileUrl,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@ProfileType,@ProfileUrl,@SubmitBy,NOW(),@IP);";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@ProfileType", onlineProfileDetails.ProfileType),
                    new SQLParameters("@ProfileUrl", onlineProfileDetails.ProfileUrl),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP()),
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                List<OnlineProfiles> OnlineProfilesDetails = GetOnlineProfilesDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Online Profile Details Added Successfully...", OnlineProfilesDetails = OnlineProfilesDetails }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveOnlineProfileDetailsTemp(List<OnlineProfiles> onlineProfileDetailsMaster)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                foreach(OnlineProfiles onlineProfileDetails in onlineProfileDetailsMaster)
                {
                    string q = "SELECT * FROM resume_online_profiles WHERE UserId=@UserId AND ProfileType=@ProfileType AND Status='Active';";
                    DataTable dtTemp = DBConnect.Select(q, new List<SQLParameters>
                    {
                        new SQLParameters("@UserId", Session["sid"].ToString()),
                        new SQLParameters("@ProfileType", onlineProfileDetails.ProfileType.ToLower()),
                    },"Student");

                    if(dtTemp.Rows.Count <= 0)
                    {                        
                        string query = "INSERT INTO `resume_online_profiles` (UserId,ProfileType,ProfileUrl,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@ProfileType,@ProfileUrl,@SubmitBy,NOW(),@IP);";

                        List<SQLParameters> parameters = new List<SQLParameters>
                        {
                            new SQLParameters("@UserId", Session["sid"].ToString()),
                            new SQLParameters("@ProfileType", onlineProfileDetails.ProfileType),
                            new SQLParameters("@ProfileUrl", onlineProfileDetails.ProfileUrl),
                            new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                            new SQLParameters("@IP", GetIP()),
                        };

                        DBConnect.DeleteInsertUpdate(query, parameters, "Student");
                    }                    
                }

                List<OnlineProfiles> OnlineProfilesDetails = GetOnlineProfilesDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Online Profile Details Added Successfully...", OnlineProfilesDetails = OnlineProfilesDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteOnlineProfileDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_online_profiles WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_online_profiles` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";
                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Skills Details Deleted", "Skills Details Deleted Successfully. ( Skills Record Id : " + Id + " )");

                List<OnlineProfiles> OnlineProfilesDetails = GetOnlineProfilesDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Online Profile Details Deleted Successfully...", OnlineProfilesDetails = OnlineProfilesDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveExternalCertificationDetails(ExternalCertification externalCertification)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "INSERT INTO `resume_external_certifications` (UserId,CertificationName,CertificationProvider,CertificationUrl,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@CertificateName,@CertificateProvider,@CertificateUrl,@SubmitBy,NOW(),@IP);";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString()),
                    new SQLParameters("@CertificateName", externalCertification.CertificationName),
                    new SQLParameters("@CertificateProvider", externalCertification.CertificationProvider),
                    new SQLParameters("@CertificateUrl", externalCertification.CertificationUrl),
                    new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                    new SQLParameters("@IP", GetIP()),
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Skills Details Added", "Skills Details Added Successfully. ( " + skill.SkillName + " / " + skill.Version + " / " + skill.LastUsed + " / " + skill.ExpYear + " / " + skill.ExpMonth + " )");

                List<ExternalCertification> ExternalCertifications = GetExternalCertificateDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "External Certification Details Added Successfully...", ExternalCertifications = ExternalCertifications }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveExternalCertificationDetailsTemp(List<ExternalCertification> externalCertificationMaster)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                foreach(ExternalCertification externalCertification in externalCertificationMaster)
                {
                    string q = "SELECT * FROM resume_external_certifications WHERE UserId=@UserId AND CertificationName=@CertificationName AND CertificationProvider=@CertificationProvider AND Status='Active';";
                    DataTable dtTemp = DBConnect.Select(q, new List<SQLParameters>
                    {
                        new SQLParameters("@UserId", Session["sid"].ToString()),
                        new SQLParameters("@CertificationName", externalCertification.CertificationName),
                        new SQLParameters("@CertificationProvider", externalCertification.CertificationProvider),
                    }, "Student");

                    if (dtTemp.Rows.Count <= 0)
                    {                        
                        if (externalCertification.CertificationName != null && externalCertification.CertificationName.Trim() != "" &&
                        externalCertification.CertificationName.Trim().ToLower() != "not found")
                        {
                            string query = "INSERT INTO `resume_external_certifications` (UserId,CertificationName,CertificationProvider,CertificationUrl,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@CertificateName,@CertificateProvider,@CertificateUrl,@SubmitBy,NOW(),@IP);";

                            List<SQLParameters> parameters = new List<SQLParameters>
                            {
                                new SQLParameters("@UserId", Session["sid"].ToString()),
                                new SQLParameters("@CertificateName", externalCertification.CertificationName),
                                new SQLParameters("@CertificateProvider", externalCertification.CertificationProvider),
                                new SQLParameters("@CertificateUrl", externalCertification.CertificationUrl),
                                new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                                new SQLParameters("@IP", GetIP()),
                            };

                            DBConnect.DeleteInsertUpdate(query, parameters, "Student");
                        }

                    }
                   
                }               

                List<ExternalCertification> ExternalCertifications = GetExternalCertificateDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "External Certification Details Added Successfully...", ExternalCertifications = ExternalCertifications }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteExternalCertificationDetails(string Id)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string query = "SELECT * FROM resume_external_certifications WHERE Id=@Id AND UserId=@UserId AND `Status`='Active';";

                List<SQLParameters> parameters = new List<SQLParameters>
                {
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                using (DataTable isExists = DBConnect.Select(query, parameters, "Student"))
                {
                    if (isExists.Rows.Count <= 0)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid Details Found.." }, JsonRequestBehavior.AllowGet);
                    }
                }

                query = "UPDATE `resume_external_certifications` SET `Status`='Deleted',DeleteBy=@DeleteBy,DeleteOn=NOW(),DeleteFrom=@DeleteFrom WHERE Id=@Id AND UserId=@UserId;";
                parameters = new List<SQLParameters>
                {
                    new SQLParameters("@DeleteBy", Session["sid"].ToString()),
                    new SQLParameters("@DeleteFrom", GetIP()),
                    new SQLParameters("@Id", Id),
                    new SQLParameters("@UserId", Session["sid"].ToString())
                };

                DBConnect.DeleteInsertUpdate(query, parameters, "Student");

                //Generic.SetUserLastUpdate(userDetails.UserId);

                //Generic.UploadLog(userDetails.UserId, "Skills Details Deleted", "Skills Details Deleted Successfully. ( Skills Record Id : " + Id + " )");

                List<ExternalCertification> ExternalCertificationDetails = GetExternalCertificateDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "External Certification Details Deleted Successfully...", ExternalCertificationDetails = ExternalCertificationDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult SaveKeySkillsDetails(List<string> keySkills)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                string q = "DELETE FROM resume_skills WHERE UserId=@UserId AND Status='Active' AND Type = 'Key Skills';";
                DBConnect.DeleteInsertUpdate(q, new List<SQLParameters>
                {
                    new SQLParameters("@UserId", Session["sid"].ToString())
                }, "Student");

                if( keySkills == null || keySkills.Count <= 0)
                {
                    return Json(new { Status = Constants.Error, Message = "Sorry!! No Key Skills Found To Add..." }, JsonRequestBehavior.AllowGet);
                }

                foreach (string skill in keySkills)
                {
                    if (string.IsNullOrWhiteSpace(skill))
                    {
                        continue;
                    }

                    string query = "INSERT INTO `resume_skills` (UserId,SkillName,Type,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@SkillName,'Key Skills',@SubmitBy,NOW(),@IP);";
                    List<SQLParameters> parameters = new List<SQLParameters>
                    {
                        new SQLParameters("@UserId", Session["sid"].ToString()),
                        new SQLParameters("@SkillName", skill.Trim()),
                        new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                        new SQLParameters("@IP", GetIP())
                    };
                    DBConnect.DeleteInsertUpdate(query, parameters, "Student");
                }

                List<string> KeySkillsDetails = GetKeySkillsDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Key Skills Details Added Successfully...", KeySkillsDetails = KeySkillsDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SaveKeySkillsDetailsTemp(List<string> keySkills)
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                //string q = "DELETE FROM resume_skills WHERE UserId=@UserId AND Status='Active' AND Type = 'Key Skills';";
                //DBConnect.DeleteInsertUpdate(q, new List<SQLParameters>
                //{
                //    new SQLParameters("@UserId", Session["sid"].ToString())
                //}, "Student");

                if (keySkills == null || keySkills.Count <= 0)
                {
                    return Json(new { Status = Constants.Error, Message = "Sorry!! No Key Skills Found To Add..." }, JsonRequestBehavior.AllowGet);
                }

                foreach (string skill in keySkills)
                {
                    if (string.IsNullOrWhiteSpace(skill))
                    {
                        continue;
                    }

                    string q = "SELECT * FROM resume_skills WHERE UserId=@UserId AND LOWER(LTRIM(RTRIM(SkillName))) = LOWER(LTRIM(RTRIM(@SkillName))) AND Type='Key Skills' AND Status='Active'";
                    DataTable dtTemp = DBConnect.Select(q, new List<SQLParameters>
                    {
                        new SQLParameters("@UserId", Session["sid"].ToString()),
                        new SQLParameters("@SkillName", skill.Trim())
                    }, "Student");

                    if (dtTemp.Rows.Count > 0)
                    {
                        continue;
                    }

                    string query = "INSERT INTO `resume_skills` (UserId,SkillName,Type,SubmitBy,SubmitOn,SubmitFrom) VALUES (@UserId,@SkillName,'Key Skills',@SubmitBy,NOW(),@IP);";
                    List<SQLParameters> parameters = new List<SQLParameters>
                    {
                        new SQLParameters("@UserId", Session["sid"].ToString()),
                        new SQLParameters("@SkillName", skill.Trim()),
                        new SQLParameters("@SubmitBy", Session["sid"].ToString()),
                        new SQLParameters("@IP", GetIP())
                    };
                    DBConnect.DeleteInsertUpdate(query, parameters, "Student");
                }

                List<string> KeySkillsDetails = GetKeySkillsDetails(Session["sid"].ToString());

                return Json(new { Status = Constants.Success, Message = "Key Skills Details Added Successfully...", KeySkillsDetails = KeySkillsDetails }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> UploadResume()
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                UserDetails userDetails = GetUserDetails();

                if (Request.Files.Count > 0)
                {
                    try
                    {
                        if (!Directory.Exists(Server.MapPath("~/UserAssests/Resume/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/UserAssests/Resume/"));
                        }

                        var file = Request.Files[0];

                        if (file != null && file.ContentLength > 0)
                        {
                            var extension = System.IO.Path.GetExtension(file.FileName).ToLower();
                            var validExtensions = new[] { ".pdf" };
                            if (!validExtensions.Contains(extension))
                            {
                                return Json(new { Status = Constants.Error, Message = "Sorry!! Only .pdf File Are Allowed....." }, JsonRequestBehavior.AllowGet);
                            }

                            bool isValid = FileHelper.IsValidFile(FileHelper.GetFileBitesNew(file), "pdf");

                            if (!isValid)
                            {
                                return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid/Corrupted File Found..... " }, JsonRequestBehavior.AllowGet);
                            }

                            if (IsUserResumeExists(Session["sid"].ToString()))
                            {
                                DeleteUserResume(Session["sid"].ToString());

                                //Generic.UploadLog(userDetails.UserId, "Old Resume Deleted", "Old Resume Deleted Successfully. ( User ID : " + userDetails.UserId + " )");
                            }

                            var actualFileName = GetEncryptedFileName(Session["sid"].ToString()) + ".pdf";

                            var path = System.IO.Path.Combine(Server.MapPath("~/UserAssests/Resume/"), actualFileName);

                            file.SaveAs(path);

                            //UpdateUserDetailSession();
                            //Generic.SetUserLastUpdate(userDetails.UserId);

                            //Generic.UploadLog(userDetails.UserId, "New Resume Uploaded", "New Resume Uploaded Successfully. ( User ID : " + userDetails.UserId + " )");

                            bool ResumeUploaded = IsUserResumeExists(Session["sid"].ToString());

                            //string result = await extractText(path);

                            return Json(new { Status = Constants.Success, Message = "Resume Uploaded successfully", ResumeUploaded = ResumeUploaded });
                        }
                        else
                        {
                            return Json(new { Status = Constants.Error, Message = "Sorry!! Error During File Uploading.. Try Again..." }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    catch (Exception e)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Error During File Uploading.. Try Again...", Exception = e }, JsonRequestBehavior.AllowGet);
                    }
                }

                return Json(new { Status = Constants.Error, Message = "Sorry!! File Not Found To Upload... Try Again..." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeleteResume()
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                UserDetails userDetails = GetUserDetails();

                bool isFileExists = IsUserResumeExists(Session["sid"].ToString());
                if (isFileExists)
                {
                    bool isDeleted = DeleteUserResume(Session["sid"].ToString());

                    if (isDeleted)
                    {
                        //Generic.SetUserLastUpdate(userDetails.UserId);

                        //Generic.UploadLog(userDetails.UserId, "Resume Deleted", "Resume Deleted Successfully. ( User ID : " + userDetails.UserId + " )");

                        return Json(new { Status = Constants.Success, Message = "Resume Deleted Successfully...", ResumeUploaded = false }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Error During Deleting Resume.. Try Again..." }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { Status = Constants.Error, Message = "Sorry!! No File Not Found To Delete... Try Again..." }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        public static bool DeleteUserResume(string UserId)
        {
            string resumePath = System.Web.HttpContext.Current.Server.MapPath("../UserAssests/Resume/" + GetEncryptedFileName(UserId) + ".pdf");
            if (System.IO.File.Exists(resumePath))
            {
                string deletedResumePath = System.Web.HttpContext.Current.Server.MapPath("~/UserAssests/Resume/DeletedResume/");
                if (!Directory.Exists(deletedResumePath))
                {
                    Directory.CreateDirectory(deletedResumePath);
                }

                string deletedFileName = UserId + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";
                string deletedResumeFilePath = System.IO.Path.Combine(deletedResumePath, deletedFileName);

                System.IO.File.Move(resumePath, deletedResumeFilePath);
                return true;
            }
            return false;
        }

        public static string GetAPIKey()
        {
            string Url = "https://api.glauniversity.in/api/compiler/apikey";
            //string Url = "http://172.16.13.244:88/api/compiler/apikey";
            HttpClient client = new HttpClient();
            var body = new { Pkey = "", Status = "" };
            var jsonBody = JsonConvert.SerializeObject(body);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            try
            {
                //add header api key
                client.DefaultRequestHeaders.Add("Api-Key", "$TCDG@KF454122G@kfrFcjni8");
                HttpResponseMessage response = client.PostAsync(Url, content).Result;

                if (response.IsSuccessStatusCode)
                {
                    var responseString = response.Content.ReadAsStringAsync().Result;
                    var responseObject = JsonConvert.DeserializeObject<JObject>(responseString);
                    var Key = responseObject["Key"]?.ToString();

                    return Key;
                }
                return null;
            }
            catch (HttpRequestException e)
            {
                return null;
            }
        }


        public static string GenerateQuestionsAPI(string prompt)
        {
            string apiSecret = "AIzaSyC6QbHy0qF - vkXSMnR - LOg_mLx6 - hkC5vY";

            if (string.IsNullOrWhiteSpace(apiSecret))
            {
                return null;
            }

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={GetAPIKey()}";

            var requestBody = new
            {
                contents = new[]
                {
                     new
                     {
                         parts = new[]
                         {
                             new { text = prompt }
                         }
                     }
                }
            };

            var jsonRequestBody = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(jsonRequestBody, Encoding.UTF8, "application/json");

            try
            {
                HttpClient client = new HttpClient();

                HttpResponseMessage response = client.PostAsync(url, content).Result.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    var responseString = response.Content.ReadAsStringAsync();

                    var responseObject = JsonConvert.DeserializeObject<JObject>(responseString.Result);

                    // Parse the response to extract the relevant information
                    var generatedContent = responseObject.SelectToken("candidates[0].content.parts[0].text")?.ToString();

                    return generatedContent;
                }
                return null;
            }

            catch (HttpRequestException e)
            {
                DataTable d = MyConnections.Select("SELECT * FROM `othervalues` WHERE Type='CBCSChatGptApiKey' AND Text='Yes';", Connection.Attendance.ToString());
                if (d.Rows.Count > 0)
                {
                    string Url = "https://api.glauniversity.in/api/WebTech/GetGeminiApiKey";
                    //string Url = "http://172.16.13.244:88/api/WebTech/GetGeminiApiKey";
                    using (HttpClient client = new HttpClient())
                    {
                        var body = new { ApiKey = "chatgpt", Question = prompt };
                        var jsonBody = JsonConvert.SerializeObject(body);
                        content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        try
                        {
                            client.DefaultRequestHeaders.Add("Api-Key", "$TCDG@KF454122G@kfrFcjni8");
                            HttpResponseMessage response = client.PostAsync(Url, content).Result;
                            if (response.IsSuccessStatusCode)
                            {
                                var responseString = response.Content.ReadAsStringAsync().Result;
                                var responseObject = JsonConvert.DeserializeObject<JObject>(responseString);
                                var generatedContent = responseObject.SelectToken("choices[0].message.content")?.ToString();
                                return generatedContent;
                            }
                            
                            return null;
                        }
                        catch (HttpRequestException ex)
                        {
                            Console.WriteLine($"Request error: {ex.Message}");
                            return null;
                        }
                    }
                }
                return null;
            }
        }

        [WebMethod]
        public static string ExtractSyllabus(string payload)
        {
            try
            {
                // Deserialize payload to get the prompt
                dynamic payloadObj = JsonConvert.DeserializeObject(payload);
                string prompt = payloadObj?.prompt;

                if (string.IsNullOrWhiteSpace(prompt))
                    return "{\"error\": \"Prompt is empty.\"}";

                // Call your method (e.g., OpenAI, Gemini, etc.)
                string result = GenerateQuestionsAPI(prompt);

                // Return stringified JSON result back to client
                return result;
            }
            catch (Exception ex)
            {
                // Log exception as needed
                return "{\"error\": \"An error occurred while processing the request.\"}";
            }
        }



        [HttpPost]
        public JsonResult UploadSupportDoc()
        {
            try
            {
                if (!IsLogin())
                {
                    return Json(new { Status = Constants.Logout, Message = "User Is Logged Out...", }, JsonRequestBehavior.AllowGet);
                }

                UserDetails userDetails = GetUserDetails();
                string Type = Request.Form["type"];

                if (Request.Files.Count > 0)
                {
                    try
                    {
                        if(Type == "Project")
                        {
                            if (!Directory.Exists(Server.MapPath("~/UserAssests/SupportDoc/Project")))
                            {
                                Directory.CreateDirectory(Server.MapPath("~/UserAssests/SupportDoc/Project/"));
                            }

                            var file = Request.Files[0];

                            if (file != null && file.ContentLength > 0)
                            {
                                var extension = System.IO.Path.GetExtension(file.FileName).ToLower();
                                var validExtensions = new[] { ".pdf" };
                                if (!validExtensions.Contains(extension))
                                {
                                    return Json(new { Status = Constants.Error, Message = "Sorry!! Only .pdf File Are Allowed....." }, JsonRequestBehavior.AllowGet);
                                }

                                bool isValid = FileHelper.IsValidFile(FileHelper.GetFileBitesNew(file), "pdf");

                                if (!isValid)
                                {
                                    return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid/Corrupted File Found..... " }, JsonRequestBehavior.AllowGet);
                                }

                                var actualFileName = GetEncryptedFileName(Session["sid"].ToString()) + ".pdf";

                                var path = System.IO.Path.Combine(Server.MapPath("~/UserAssests/SupportDoc/Project/"), actualFileName);

                                file.SaveAs(path);

                                return Json(new { Status = Constants.Success, Message = "Project Support Doc Uploaded successfully"});
                            }
                            else
                            {
                                return Json(new { Status = Constants.Error, Message = "Sorry!! Error During File Uploading.. Try Again..." }, JsonRequestBehavior.AllowGet);
                            }
                        }

                        if (Type == "Achievement")
                        {
                            if (!Directory.Exists(Server.MapPath("~/UserAssests/SupportDoc/Achievement")))
                            {
                                Directory.CreateDirectory(Server.MapPath("~/UserAssests/SupportDoc/Achievement/"));
                            }

                            var file = Request.Files[0];

                            if (file != null && file.ContentLength > 0)
                            {
                                var extension = System.IO.Path.GetExtension(file.FileName).ToLower();
                                var validExtensions = new[] { ".pdf" };
                                if (!validExtensions.Contains(extension))
                                {
                                    return Json(new { Status = Constants.Error, Message = "Sorry!! Only .pdf File Are Allowed....." }, JsonRequestBehavior.AllowGet);
                                }

                                bool isValid = FileHelper.IsValidFile(FileHelper.GetFileBitesNew(file), "pdf");

                                if (!isValid)
                                {
                                    return Json(new { Status = Constants.Error, Message = "Sorry!! Invalid/Corrupted File Found..... " }, JsonRequestBehavior.AllowGet);
                                }

                                var actualFileName = GetEncryptedFileName(Session["sid"].ToString()) + ".pdf";

                                var path = System.IO.Path.Combine(Server.MapPath("~/UserAssests/SupportDoc/Achievement/"), actualFileName);

                                file.SaveAs(path);

                                return Json(new { Status = Constants.Success, Message = "Achievement Support Doc Uploaded successfully" });
                            }
                            else
                            {
                                return Json(new { Status = Constants.Error, Message = "Sorry!! Error During File Uploading.. Try Again..." }, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        return Json(new { Status = Constants.Error, Message = "Sorry!! Error During File Uploading.. Try Again...", Exception = e }, JsonRequestBehavior.AllowGet);
                    }
                }

                return Json(new { Status = Constants.Error, Message = "Sorry!! File Not Found To Upload... Try Again..." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = Constants.Error, Message = "Sorry!! Something Went Wrong.. Please Try After Some Time", Exception = ex }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
    }
    public class cPurpose
    {
        public string text { get; set; }
    }


}