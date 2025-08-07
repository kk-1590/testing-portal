using DocumentFormat.OpenXml.Presentation;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Asn1.Ocsp;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;


namespace StudentPortalMaterial
{
    /// <summary>
    /// Summary description for ImageUpload
    /// </summary>
    public class ImageUpload : IHttpHandler, System.Web.SessionState.IRequiresSessionState
    {
        string folderPath, FName, fileName, Extension;
        public void ProcessRequest(HttpContext context)
        {
            string type = context.Request.QueryString["type"];

            if (type.Contains("OnlineStudentPhoto") && context.Request.Files.Count > 0)
            {
                string ParentUrl = Export.GetParentOfRoot();
                HttpPostedFile postedFile = context.Request.Files[0];
                fileName = Path.GetFileName(postedFile.FileName);
                Extension = System.IO.Path.GetExtension(postedFile.FileName);
                if (FileHelper.IsValidFile(postedFile))
                {
                    string[] str = type.Split('_');
                    FName = str[1] + Extension;

                    //Set the Folder Path.
                    folderPath = ParentUrl + ("/Students/OnlineStudentTempPhoto") + "/";
                    if (!System.IO.Directory.Exists(ParentUrl + ("/Students/OnlineStudentTempPhoto")))
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/OnlineStudentTempPhoto"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                    ExecuteMe.DeleteInsertUpdate("update updatestudentinfo set IsImageUpdated=1 where RollNo='" + str[1] +"'",Connection.Attendance.ToString());
                }
                else
                {
                    context.Response.StatusCode = (int)HttpStatusCode.OK;
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Sorry!! Invalid / Corrupted Or Virus Infected File Found....");
                    return;
                }

            }

            if (context.Request.Files.Count > 0 && context.Session["Student_ID"] != null)
            {
                //Fetch the Uploaded File.
                HttpPostedFile postedFile = context.Request.Files[0];
                fileName = Path.GetFileName(postedFile.FileName);
                Extension = System.IO.Path.GetExtension(postedFile.FileName);
                string[] ff = fileName.Split('.');
                
                string ParentUrl = Export.GetParentOfRoot();
                if (type.Contains("_CompanyCertificate_FinalReport"))
                {
                    string[] FileData = context.Request.QueryString["type"].ToString().Split('_');
                    HttpFileCollection files = context.Request.Files;
                    for (int i = 2; i < FileData.Length; i++)
                    {
                        if (System.IO.Directory.Exists((ParentUrl + "/Students/SummerTraning/" + FileData[i])) == false)
                        {
                            System.IO.Directory.CreateDirectory((ParentUrl + "/Students/SummerTraning/" + FileData[i]));
                        }

                        HttpPostedFile file = files[i - 2];
                        string ext = System.IO.Path.GetExtension(file.FileName);
                        string[] splt = file.FileName.Split('.');

                        //string fname = context.Server.MapPath(ParentUrl + "/Students/" + FileData[i] + "/" + Export.GenerateEncrypterFileName(FileData[0]) + "." + splt[1]);
                        //file.SaveAs(fname);
                        file.SaveAs(ParentUrl + "/Students/SummerTraning/" + FileData[i] + "/" + Export.GenerateEncrypterFileName(FileData[0]) + "." + splt[1]);
                    }
                }
                 if (type.Contains("Registration"))
                {
                    string checkvar = "";
                    string checkVar1 = "";
                    string checkVar2 = "";
                    string[] str;
                    if (type.Contains("Registration$UpdatedDoc$"))
                    {
                        str = type.Split('$');
                        checkvar = str[0];
                        checkVar1 = str[1];
                        checkVar2 = str[2];
                    }
                    //Set the Folder Path.
                    folderPath = ParentUrl + ("/Students/Certificates") + "/";
                    if (System.IO.Directory.Exists(folderPath) == false)
                    {
                        System.IO.Directory.CreateDirectory(folderPath);
                    }
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/TrainingCertificate/")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/TrainingCertificate"));
                    }

                    DataTable DD = ExecuteMe.Select("Select Id from registrationaddonsdetails where Student_ID='" + context.Session["Student_ID"].ToString() + "' And Type='Training Certificate' And DATE(UpdatedOn)=DATE(now())", "Student");
                    var myfileName = "";
                    //Save the File in Folder.
                    string fileNameTemp = "";
                    if (checkVar1 == "UpdatedDoc")
                    {
                        DataTable DD1 = ExecuteMe.Select("Select Id from registrationaddonsdetails where Student_ID='" + context.Session["Student_ID"].ToString() + "' And Type='Training Certificate'", "Student");

                        string[] DDRecords = DD1.AsEnumerable().Select(x=>x["Id"].ToString()).ToArray();
                        
                        //-1 if not found

                        int index = Array.IndexOf(DDRecords, checkVar2);
                        if(index >= 0)
                        {
                            index++;
                        }

                        if (DD1.Rows.Count > 1)
                        {
                            fileNameTemp = checkVar2 + "_" + index;
                        }
                        else
                        {
                            fileNameTemp = checkVar2;
                        }
                        myfileName = Export.GenerateEncrypterFileName(fileNameTemp) + ".pdf";
                        string UpQuery = "update registrationaddonsdetails set FileAttachement_Value='" + myfileName + "' where  Student_ID='" + context.Session["Student_ID"].ToString() + "' And Type='Training Certificate' and Id='" + checkVar2 + "'";
                        ExecuteMe.DeleteInsertUpdate(UpQuery, "Student");
                        postedFile.SaveAs(ParentUrl + ("/Students/TrainingCertificate/" + myfileName));
                        postedFile.SaveAs(ParentUrl + ("/Students/Certificates/" + myfileName));
                    }
                    else
                    {
                        if (DD.Rows.Count > 1)
                        {
                            fileNameTemp = DD.Rows[0][0].ToString() + "_" + DD.Rows.Count.ToString();
                        }
                        else
                        {
                            fileNameTemp = DD.Rows[0][0].ToString();
                        }
                        myfileName = Export.GenerateEncrypterFileName(fileNameTemp) + ".pdf";
                        string queMaxid = "SELECT MAX(Id) as sid From registrationaddonsdetails WHERE Student_ID='" + context.Session["Student_ID"].ToString() + "'";
                        DataTable dtSid = MyConnections.Select(queMaxid, "Student");
                        string UpQuery = "update registrationaddonsdetails set FileAttachement_Value='" + myfileName + "' where  Student_ID='" + context.Session["Student_ID"].ToString() + "' And Type='Training Certificate' And DATE(UpdatedOn)=DATE(now()) and Id='" + dtSid.Rows[0]["sid"].ToString() + "'";
                        ExecuteMe.DeleteInsertUpdate(UpQuery, "Student");
                        postedFile.SaveAs(ParentUrl + ("/Students/TrainingCertificate/" + myfileName));
                        postedFile.SaveAs(ParentUrl + ("/Students/Certificates/" + myfileName));
                    }
                   
                    

                    //else
                    //{
                    //    DD = ExecuteMe.Select("Select Id from registrationaddonsdetails where Student_ID='" + context.Session["Student_ID"].ToString() + "' And Type='Training Certificate'", "Student");
                    //    FName = Export.GenerateEncrypterFileName(DD.Rows[0][0].ToString()) + Extension; FName = Export.GenerateEncrypterFileName(DD.Rows[0][0].ToString()) + Extension;
                    //}
                    //postedFile.SaveAs(ParentUrl + ("/Students/TrainingCertificate/" + Export.GenerateEncrypterFileName(DD.Rows[0][0].ToString()) + ".pdf"));

                    //if (System.IO.File.Exists(ParentUrl + ("/Students/TrainingCertificate/" + Export.GenerateEncrypterFileName(DD.Rows[0][0].ToString()) + ".pdf")) == true)
                    //{
                    //    var fileName = context.Session["Student_RNO"].ToString() + "_1";
                    //    postedFile.SaveAs(ParentUrl + ("/Students/TrainingCertificate/" + Export.GenerateEncrypterFileName(DD.Rows[0][0].ToString()) + ".pdf"));


                    //    //if (System.IO.File.Exists(ParentUrl + ("/Students/Certificates/" + Export.GenerateEncrypterFileName(context.Session["Student_RNO"].ToString()) + ".pdf")) == true)
                    //    //{
                    //    //    System.IO.File.Delete(ParentUrl + ("/Students/Certificates/" + Export.GenerateEncrypterFileName(context.Session["Student_RNO"].ToString()) + ".pdf"));
                    //    //}
                    //    System.IO.File.Copy(ParentUrl + ("/Students/TrainingCertificate/" + Export.GenerateEncrypterFileName(DD.Rows[0][0].ToString()) + ".pdf"), ParentUrl + ("/Students/Certificates/" + Export.GenerateEncrypterFileName(context.Session["Student_RNO"].ToString()) + ".pdf"));
                    //}
                }
                if (type.Contains("PhdMarksheet"))
                {
                    try
                    {
                        string[] str = type.Split('_');
                        FName = Export.GenerateEncrypterFileName(str[1]) + Extension;

                        folderPath = ParentUrl + ("/Students/PhdStudents/YearMarksheets") + "/";
                        if (System.IO.Directory.Exists(ParentUrl + ("/Students/PhdStudents/YearMarksheets")) == false)
                        {
                            System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/PhdStudents/YearMarksheets"));
                        }
                        postedFile.SaveAs(folderPath + FName);
                    }
                    catch
                    {
                        ExecuteMe.DeleteInsertUpdate("delete from phd_marksheet_uploads where Id="+ type.Split('_')[1], "Student");
                    }
                }
                if (type.Equals("LeaveRequest"))
                {

                    if (FileHelper.IsValidFile(postedFile))
                    {
                        DataTable DD = ExecuteMe.Select("Select ReferenceNo,`Session` from leaveentries_approval  where Student_ID='" + context.Session["Student_ID"].ToString() + "' And DATE(EntryOn)=DATE(now()) ORDER BY EntryOn DESC LIMIT 1", "Student");
                        FName = Export.GenerateEncrypterFileName(DD.Rows[0][0].ToString()) + Extension;

                        //Set the Folder Path.
                        folderPath = ParentUrl + ("/Students/Leaves/" + DD.Rows[0][1].ToString().Replace("-", "")) + "/";
                        if (System.IO.Directory.Exists(ParentUrl + ("/Students/Leaves/" + DD.Rows[0][1].ToString().Replace("-", ""))) == false)
                        {
                            System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Leaves/" + DD.Rows[0][1].ToString().Replace("-", "")));
                        }
                        postedFile.SaveAs(folderPath + FName);
                    }
                    else
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.OK;
                        context.Response.ContentType = "text/plain";
                        context.Response.Write("Sorry!! Invalid / Corrupted Or Virus Infected File Found....");
                        return;
                    }

                }
                if (type.Contains("Covid19"))
                {
                    string[] str = type.Split('_');
                    FName = Export.GenerateEncrypterFileName(str[1]) + Extension;
                    //File Name `Session_CourseCode_Group.pdf`
                    folderPath = ParentUrl + ("/Students/Covid19") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/Covid19")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Covid19"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                }
                if (type.Contains("Disability$"))
                {
                    string[] str = type.Split('$');
                    FName = str[1] + Extension;
                    
                    folderPath = ParentUrl + ("/Students/Disability") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/Disability")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Disability"));
                    }
                   
                    postedFile.SaveAs(folderPath + FName);
                    var stuID = (context.Session["AddType"].ToString() == "New" ? context.Session["New_Student_ID"].ToString() : context.Session["Student_ID"].ToString());

                    ExecuteMe.DeleteInsertUpdate("INSERT INTO student_other_details_categorywise(Student_ID,Category,SubmittedOn,SubmittedBy,SubmittedFrom,DisabilityType,DisabilityPercentage) VALUES('" + stuID + "','Personal Disability',NOW(),'"+ context.Session["Student_RNO"] + "','" + context.Request.UserHostAddress + "','" + str[2] + "','" + str[3] +"')", "Student");
                    ExecuteMe.DeleteInsertUpdate("UPDATE student_semester SET IsDisability='Yes' WHERE Student_ID=" + stuID, "Student");
                }
                if (type.Contains("OfferLetter$"))
                {
                    if (FileHelper.IsValidFile(postedFile))
                    {
                        string[] str = type.Split('$');
                        FName = Export.GenerateEncrypterFileName(context.Session["Student_RNO"] + "_" + str[1]) + Extension;
                        //File Name `Session_CourseCode_Group.pdf`
                        folderPath = ParentUrl + ("/Students/OfferLetter") + "/";
                        if (System.IO.Directory.Exists(ParentUrl + ("/Students/OfferLetter")) == false)
                        {
                            System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/OfferLetter"));
                        }
                        postedFile.SaveAs(folderPath + FName);
                        //ExecuteMe.DeleteInsertUpdate("INSERT INTO student_offer_letter(Student_ID,UniversityRollNo,CompanyName,CompanyId,UploadedOn,UploadedFrom,UploadedBy) VALUES(" + context.Session["Student_ID"] + ",'" + context.Session["Student_RNO"] + "','" + str[2] + "','" + str[1] + "',NOW(),'" + context.Request.UserHostAddress + "','" + context.Session["Student_RNO"] + "')", "Placement");
                       
                        if (System.IO.File.Exists(folderPath + FName) == true)
                        {
                            ExecuteMe.DeleteInsertUpdate("INSERT INTO student_offer_letter(Student_ID,UniversityRollNo,CompanyName,CompanyId,UploadedOn,UploadedFrom,UploadedBy,VerifiedBy,ReferenceNo,Session) VALUES(" + context.Session["Student_ID"] + ",'" + context.Session["Student_RNO"] + "','" + str[2] + "','" + str[1] + "',NOW(),'" + context.Request.UserHostAddress + "','" + context.Session["Student_RNO"] + "','" + str[4] + "','" + str[5] + "','" + str[3] + "')", "Placement");

                            fileName = "Success";
                        }
                    }
                    else
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.OK;
                        context.Response.ContentType = "text/plain";
                        context.Response.Write("Sorry!! Invalid / Corrupted Or Virus Infected File Found....");
                        return;
                    }
                }
                if (type.Contains("CompetiveExam"))
                {
                    string[] str = type.Split('_');
                    string sid = "";
                    if (context.Session["AddType"].ToString() == "New") { sid = context.Session["New_Student_ID"].ToString(); }
                    else
                    {
                        sid = context.Session["Student_ID"].ToString();
                    }
                    FName = Export.GenerateEncrypterFileName(sid) + Extension;
                    
                    folderPath = ParentUrl + ("/Students/CompetiveExam") + "/"+str[1]+"/";
                    if (System.IO.Directory.Exists(folderPath) == false)
                    {
                        System.IO.Directory.CreateDirectory(folderPath);
                    }
                    
                    postedFile.SaveAs(folderPath + FName);
                }
                if (type.Equals("MajorProject"))
                {

                    FName = Export.GenerateEncrypterFileName(HttpContext.Current.Session["MajorProject"].ToString()) + Extension;
                    //File Name `Session_CourseCode_Group.pdf`
                    folderPath = ParentUrl + ("/Students/MajorProject") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/MajorProject")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/MajorProject"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                }
                if (type.Contains("SummerTraning"))
                {
                    FName = Export.GenerateEncrypterFileName(type.Split('_')[2]) + Extension;
                    string Mainid = type.Split('_')[2].Split('G')[0];
                    string FolderName = type.Split('_')[1].Replace(" ", "");
                    folderPath = ParentUrl + ("/Students/SummerTraning/") + FolderName + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/SummerTraning/"+ FolderName)) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/SummerTraning/"+ FolderName));
                    }
                    if (type.Split('_')[1] != "ApprovalForm")
                    {
                        string myqur = "SELECT Id,A.ReferenceNo,A.GroupName FROM summer_traning_student B, (SELECT ReferenceNo,GroupName FROM `summer_traning_student` WHERE Id='" + type.Split('_')[2] + "' ) A WHERE A.ReferenceNo=B.ReferenceNo and A.GroupName=B.GroupName;";
                        DataTable dt = ExecuteMe.Select(myqur, "Student");
                        foreach (DataRow item in dt.Rows)
                        {
                            if(FolderName=="Synopsys")
                            {
                                string UpQuery = "update summer_traning_student set SynopsysDocumentStatus='Pending', " + FolderName + "Uploaded=1," + FolderName + "UploadedOn=now() where ReferenceNo='" + dt.Rows[0]["ReferenceNo"].ToString() + "' and GroupName='" + dt.Rows[0]["GroupName"].ToString() + "'";
                                ExecuteMe.DeleteInsertUpdate(UpQuery, "Student");

                            }
                            else
                            {
                                string UpQuery = "update summer_traning_student set " + FolderName + "Uploaded=1," + FolderName + "UploadedOn=now()  where ReferenceNo='" + dt.Rows[0][0].ToString() + "' and GroupName='" + dt.Rows[0][1].ToString() + "'";
                                ExecuteMe.DeleteInsertUpdate(UpQuery, "Student");
                            }
                          
                        }
                    }
                    if (type.Split('_')[1] == "ApprovalForm")
                    {
                        DataTable dtRefNo = ExecuteMe.Select("SELECT ReferenceNo,GroupName FROM summer_traning_student  WHERE Id=" + Mainid, "Student");
                        FName = Export.GenerateEncrypterFileName(dtRefNo.Rows[0][0].ToString() + dtRefNo.Rows[0][1].ToString()) + Extension;
                        string MyQuer = "update summer_traning_student set ApprovalDocumentStatus='Pending', StuUploaded=1, SubOn=now(),SubFrom='" + context.Request.UserHostAddress + "'  where ReferenceNo='"+ dtRefNo.Rows[0][0].ToString() + "' AND GroupName='"+ dtRefNo.Rows[0][1].ToString() + "'";
                        ExecuteMe.DeleteInsertUpdate(MyQuer, "Student");
                    }

                    postedFile.SaveAs(folderPath + FName);
                }
                if (type.Contains("Grievance"))
                {

                    FName = Export.GenerateEncrypterFileName(type.Split('_')[1]) + Extension;
                    //Set the Folder Path.
                    folderPath = ParentUrl + ("/Students/Grievance") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/Grievance")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Grievance"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                    DataTable dt = ExecuteMe.Select("SELECT Site FROM siteurls WHERE Tag='BaseUrlAttendance'", "Student");
                    ExecuteMe.DeleteInsertUpdate("update complaint set link='" + dt.Rows[0][0].ToString() + "/Students/Grievance/" + FName + "' where complaintid='" + type.Split('_')[1] + "'", "HostelR");
                }
                if (type.Contains("Certificate"))
                {
                    string encryptFileName = "";
                    string[] str = type.Split('-');
                    folderPath = context.Server.MapPath("~/Students/FormRequest/");
                    DataTable dtA = ExecuteMe.Select("SELECT MAX(Id) FROM tbl_studentrequestemployee WHERE RollNo='" + context.Session["Student_RNO"].ToString() + "'", "Student");
                    encryptFileName = Export.GenerateEncrypterFileName(dtA.Rows[0][0].ToString() + "_" + context.Session["Student_ID"].ToString());
                    FName = encryptFileName + Extension;
                    ExecuteMe.DeleteInsertUpdate("update tbl_studentrequestemployee set EID='" + encryptFileName + "' where Id='" + dtA.Rows[0][0].ToString() + "'", "Student");

                    folderPath = ParentUrl + ("/Students/FormRequest") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/FormRequest")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/FormRequest"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                }
                if (type.Contains("EarlyJoining"))
                {
                    folderPath = context.Server.MapPath("~/Students/JoiningLetter/");
                    DataTable dtA = ExecuteMe.Select("SELECT MAX(Id) FROM student_earlyjoining WHERE University_RollNo='" + context.Session["Student_RNO"].ToString() + "'", "Placement");
                    string encryptFileName = Export.GenerateEncrypterFileName(context.Session["Student_ID"].ToString() + "_" + dtA.Rows[0][0].ToString());
                    FName = encryptFileName + Extension;
                    ExecuteMe.DeleteInsertUpdate("update student_earlyjoining set EID='" + encryptFileName + "' where Id='" + dtA.Rows[0][0].ToString() + "'", "Placement");

                    folderPath = ParentUrl + ("/Students/JoiningLetter") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/JoiningLetter")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/JoiningLetter"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                }
                if (type.Contains("Achievements"))
                {
                    folderPath = context.Server.MapPath("~/Students/Achievements/");

                    FName = Export.GenerateEncrypterFileName(context.Session["Student_ID"].ToString() + "_" + type.Split('-')[1]) + Extension;
                    ExecuteMe.DeleteInsertUpdate("update tbl_otherexamination set EID='" + Export.GenerateEncrypterFileName(context.Session["Student_ID"].ToString() + "_" + type.Split('-')[1]) + "' where Id='" + type.Split('-')[1] + "'", "Student");
                    folderPath = ParentUrl + ("/Students/Achievements") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/Achievements")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Achievements"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                }
                if (type.Contains("Scholarship"))
                {
                    folderPath = context.Server.MapPath("~/Students/Scholarship/");

                    FName = Export.GenerateEncrypterFileName(type.Split('_')[1]) + Extension;
                    folderPath = ParentUrl + ("/Students/Scholarship") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/Scholarship")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Scholarship"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                    ExecuteMe.DeleteInsertUpdate("update scholarship_document set EID='" + Export.GenerateEncrypterFileName(type.Split('_')[1]) + "',Uploaded='Yes',Rejected='No',DocumentLock='Open' where Id='" + type.Split('_')[1] + "'", "Student");
                }
                if (type.Contains("ExternalVisit"))
                {
                    folderPath = context.Server.MapPath("~/Students/ExternalVisit/");
                    string encryptFileName = Export.GenerateEncrypterFileName(context.Session["Student_ID"].ToString() + "_" + context.Session["VisitId"].ToString());
                    FName = encryptFileName + Extension;
                    ExecuteMe.Select("update external_visit set EID='" + encryptFileName + "' where Id='" + context.Session["VisitId"].ToString() + "' ", "Student");
                    folderPath = ParentUrl + ("/Students/ExternalVisit") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/ExternalVisit")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/ExternalVisit"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                    context.Session["VisitId"] = null;
                }
                if (type.Contains("EventPoster"))
                {
                    string[] file = type.Split('_');
                    FName = Export.GenerateEncrypterFileName(file[1]) + Extension;
                    folderPath = ParentUrl + ("/Students") + "/EventPoster";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/EventPoster")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/EventPoster"));
                    }

                    postedFile.SaveAs(folderPath + FName);
                    ExecuteMe.DeleteInsertUpdate("update event_calendar set Poster='" + FName + "' where TransactionID='" + file[1] + "'", "Student");
                }
                if (type.Contains("NewAdmission"))
                {
                    string[] file = type.Split('_');
                    if (file[1] == "Photograph")
                    {
                        FName = context.Session["Student_RNO"].ToString().Replace("-", "_") + Extension;
                        folderPath = ParentUrl + ("/Students") + "/Admission/PHOTOS/";
                        if (System.IO.Directory.Exists(ParentUrl + ("/Students/Admission/PHOTOS")) == false)
                        {
                            System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Admission/PHOTOS"));
                        }
                        postedFile.SaveAs(folderPath + FName);
                        ExecuteMe.DeleteInsertUpdate("Delete from signup_student_documents where GLARegistrationID='" + context.Session["Student_RNO"] + "' And DocumentType='PHOTO'", "Lms");
                        ExecuteMe.DeleteInsertUpdate("insert into signup_student_documents(New_Student_ID,GLARegistrationID,DocumentType,DocumentName,Status,UploadedBy,UploadedType,UploadedOn,UploadedFrom) values('" + context.Session["Student_ID"] + "','" + context.Session["Student_RNO"] + "','PHOTO','Photograph','Not Approved','Self','Student',now(),'" + context.Request.UserHostAddress + "')", "Lms");
                    }
                    else if(file[1] == "AdharCard")
                    {
                        FName = context.Session["Student_RNO"].ToString().Replace("-", "_") + Extension;
                        folderPath = ParentUrl + ("/Students") + "/Admission/UUID/";
                        if (System.IO.Directory.Exists(ParentUrl + ("/Students/Admission/UUID")) == false)
                        {
                            System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Admission/UUID"));
                        }

                        postedFile.SaveAs(folderPath + FName);
                        ExecuteMe.DeleteInsertUpdate("Delete from signup_student_documents where GLARegistrationID='" + context.Session["Student_RNO"] + "' And DocumentType='UUID'", "Lms");
                        ExecuteMe.DeleteInsertUpdate("insert into signup_student_documents(New_Student_ID,GLARegistrationID,DocumentType,DocumentName,Status,UploadedBy,UploadedType,UploadedOn,UploadedFrom) values('" + context.Session["Student_ID"] + "','" + context.Session["Student_RNO"] + "','UUID','Aadhar Card','Not Approved','Self','Student',now(),'" + context.Request.UserHostAddress + "')", "Lms");
                    }
                    else
                    {
                        FName = context.Session["Student_RNO"].ToString().Replace("-", "_") + Extension;
                        folderPath = ParentUrl + ("/Students") + "/Admission/SIGN/";
                        if (System.IO.Directory.Exists(ParentUrl + ("/Students/Admission/SIGN")) == false)
                        {
                            System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Admission/SIGN"));
                        }

                        postedFile.SaveAs(folderPath + FName);
                        ExecuteMe.DeleteInsertUpdate("Delete from signup_student_documents where GLARegistrationID='" + context.Session["Student_RNO"] + "' And DocumentType='SIGN'", "Lms");
                        ExecuteMe.DeleteInsertUpdate("insert into signup_student_documents(New_Student_ID,GLARegistrationID,DocumentType,DocumentName,Status,UploadedBy,UploadedType,UploadedOn,UploadedFrom) values('" + context.Session["Student_ID"] + "','" + context.Session["Student_RNO"] + "','SIGN','Signature','Not Approved','Self','Student',now(),'" + context.Request.UserHostAddress + "')", "Lms");
                    }
                }
                if (type.Contains("NewAdDoc"))
                {

                    string[] file = type.Split('$');
                    string[] docs_title = { "HIGHM", "HIGHC", "INTERM", "INTERC", "GRAD", "POST_GRAD", "TC", "CHAR_CERT", "AFF_A", "AFF_B", "UNDERTAKING", "MED_CERT", "GAP_CERT", "CAST_CERT", "OTHER", "PHOTO", "FORM", "UUID" };
                    string[] docs_inside = { "HIGHSCHOOL/MARKSHEET", "HIGHSCHOOL/CERTIFICATE", "INTERMEDIATE/MARKSHEET", "INTERMEDIATE/CERTIFICATE", "GRADUATION", "POST_GRADUATION", "TC", "CHARACTER_CERTIFICATE", "AFF_A", "AFF_B", "AFF_C", "AFF_D", "AFF_E", "CASTE_CERT", "OTHER", "PHOTOS", "ADD_FORM", "UUID" };
                    string Path = file[1];
                    if (Array.IndexOf(docs_title, file[1]) >= 0)
                    {
                        Path = docs_inside[Array.IndexOf(docs_title, file[1])];
                    }
                    if (Path.Contains("SEM_"))
                    {
                        Path = "GRADUATION/" + Path;
                    }
                    FName = context.Session["Doc_ID"].ToString() + Extension;
                    folderPath = ParentUrl + ("/Students") + "/office_docs/" + Path + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/office_docs/" + Path)) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/office_docs/" + Path));
                    }                    
                   
                    string sid = "",regno="";
                    if (context.Session["AddType"].ToString() == "New") { sid = context.Session["New_Student_ID"].ToString();regno = context.Session["Student_RNO"].ToString(); }
                    else
                    {
                        DataTable dt = ExecuteMe.Select("SELECT Mode_GLAU_Rgno,Student_ID FROM student_master WHERE Student_ID='" + context.Session["Student_ID"]+"';", "Student");
                        sid = context.Session["Student_ID"].ToString();
                        regno = dt.Rows[0][0].ToString();
                    }
                    if(file[4]== "re-upload")
                    {
                        DataTable dt = ExecuteMe.Select("Select Id from student_documents WHERE New_Student_ID='" + sid + "' AND DocumentType='" + file[1] + "' AND `Status`='Approved'", "Lms");
                        ExecuteMe.DeleteInsertUpdate("UPDATE student_documents SET `Status`='Rejected',ApprovedType='Rejected',UploadedBy='Self',UploadedOn=NOW(),UploadedFrom='"+ context.Request.UserHostAddress+"#Self" + "',AComment='Auto (Due To Originanal Uploaded)' WHERE New_Student_ID='" + sid + "' AND DocumentType='"+ file[1] + "' AND `Status`='Approved'", "Lms");
                        if (System.IO.Directory.Exists(ParentUrl + ("/Students/office_docs/RejectedDocuments")) == false)
                        {
                            System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/office_docs/RejectedDocuments"));
                        }
                        try
                        {
                            System.IO.File.Copy((folderPath + FName), (ParentUrl + ("/Students/office_docs/RejectedDocuments/" + Export.GenerateEncrypterFileName(dt.Rows[0][0].ToString()) + Extension)));
                        }
                        catch(Exception ex) { }
                    }
                    postedFile.SaveAs(folderPath + FName);
                    DataTable dtCHeck = ExecuteMe.Select("Select Id from student_documents WHERE New_Student_ID='" + sid + "' AND DocumentType='" + file[1] + "' AND `Status`='Not Approved'", "Lms");
                    if (dtCHeck.Rows.Count == 0)
                    {
                        string insert = "insert into student_documents(New_Student_ID,GLARegistrationID,DocumentType,DocumentName,Status,UploadedBy,UploadedType,UploadedOn,UploadedFrom,Col1) values('" + sid + "','" + regno + "','" + file[1] + "','" + file[2] + "','Not Approved','Self','Student',now(),'" + context.Request.UserHostAddress + (file[4] == "re-upload" ? "#ReUpload" : "") + "','" + file[3] + "') ";
                        ExecuteMe.DeleteInsertUpdate(insert, "Lms");
                    }

                   
                }
                if (type.Contains("Assignment"))
                {
                    if (FileHelper.IsValidFile(postedFile))
                    {
                        string[] str = type.Split('-');
                        if (str[2].Equals("Practical"))
                        {
                            folderPath = ParentUrl + ("/Students/LabExperiment/Solution/") + "/";
                            if (System.IO.Directory.Exists(ParentUrl + ("/Students/LabExperiment/Solution/")) == false)
                            {
                                System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/LabExperiment/Solution/"));
                            }
                        }
                        if (str[2].Equals("Theory"))
                        {
                            folderPath = ParentUrl + ("/Students/Assignments/Solution/") + "/";
                            if (System.IO.Directory.Exists(ParentUrl + ("/Students/Assignments/Solution/")) == false)
                            {
                                System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Assignments/Solution/"));
                            }
                        }

                        FName = str[1] + Extension; //No Need Encrypt
                        postedFile.SaveAs(folderPath + FName);
                        if (System.IO.File.Exists(folderPath + FName) == true)
                        {
                            fileName = "Success";
                        }
                    }
                    else
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.OK;
                        context.Response.ContentType = "text/plain";
                        context.Response.Write("Sorry!! Invalid / Corrupted Or Virus Infected File Found....");
                        return;
                    }
                }
                if (type.Contains("FeeSourse"))
                {
                    string[] str = type.Split('_');
                    FName = Export.GenerateEncrypterFileName(str[1]) + Extension;
                    folderPath = ParentUrl + ("/Students/FeeSource") + "/";
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/FeeSource")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/FeeSource"));
                    }
                    postedFile.SaveAs(folderPath + FName);
                    string query = "update paymentsource_details set Attachment='" + FName + "' where id='" + str[1] + "'";
                    ExecuteMe.DeleteInsertUpdate(query, "Student");
                }
                if (type.Contains("FeeReciepts"))
                {
                    string[] str = type.Split('_');

                    if (FileHelper.IsValidFile(postedFile))
                    {

                        FName = Export.GenerateEncrypterFileName(str[1]) + Extension;


                        folderPath = ParentUrl + ("/Students/FeeReciepts") + "/";
                        if (!System.IO.Directory.Exists(ParentUrl + ("/Students/FeeReciepts")))
                        {
                            System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/FeeReciepts"));
                        }
                        postedFile.SaveAs(folderPath + FName);

                        fileName = "Success";
                    }
                    else
                    {
                        ExecuteMe.DeleteInsertUpdate("DELETE from fee_management.fee_reciepts where Id='" + str[1] + "'", "Fee");
                        fileName = "Sorry!! Invalid / Corrupted Or Virus Infected File Found....";
                    }
                    
                }

                if (type.Contains("CashChallanFile"))
                {
                    var m = context.Request["refNo"];
                    string PUrl = Export.GetParentOfRoot();
                    if (System.IO.Directory.Exists(PUrl + ("/Students/Challan")) == false)
                    {
                        System.IO.Directory.CreateDirectory(PUrl + ("/Students/Challan"));
                    }

                    string path = PUrl + "/Students/Challan/";
                    DataTable d = ExecuteMe.Select("select max(Id) 'id' from  fee_management.payment_challan_approval", Connection.Attendance.ToString());
                    string maxid = "";
                    if (d.Rows.Count > 0)
                    {
                        maxid = "1";
                    }
                    else
                    {
                        maxid = d.Rows[0]["id"].ToString();
                    }

                    string encFileName = Export.GenerateEncrypterFileName(maxid + m);
                    postedFile.SaveAs(path + encFileName + Extension);
                    string fileNAME = encFileName + Extension;
                    
                    DataTable dt = ExecuteMe.Select("select AppStatus from fee_management.payment_challan_approval where ReferenceNo='" + context.Request["refNo"].ToString() + "' ", Connection.Attendance.ToString());

                    if (dt.Rows.Count > 0)
                    {
                        ExecuteMe.Select("update fee_management.payment_challan_approval set ApprovedOn=null,AppStatus='Pending',EncFileName='" + fileNAME + "',SubmittedOn=now(),SubmittedBy='" + context.Session["Student_ID"].ToString() + "',SubmittedFrom='" + HttpContext.Current.Request.UserHostAddress + "',Remark='' where ReferenceNo='" + context.Request["refNo"].ToString() + "'", Connection.Attendance.ToString());
                    }
                    else
                    {
                        ExecuteMe.DeleteInsertUpdate("insert into fee_management.payment_challan_approval (ReferenceNo,Student_ID,SubmittedFrom,SubmittedOn,SubmittedBy,EncFileName,Session) VALUES('" + context.Request["refNo"].ToString() + "','" + context.Session["Student_ID"].ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "',NOW(),'" + context.Session["Student_ID"].ToString() + "','" + fileNAME + "','"+Export.GetCurrentSession(context.Session["Student_ID"].ToString(),Application.AMS)+"')", Connection.Attendance.ToString());
                    }

                }


                if (type.Contains("AdmissionWithdrawn"))
                {
                    if (FileHelper.IsValidFile(postedFile))
                    {
                        string[] str = type.Split('_');
                        folderPath = ParentUrl + ("/Students/AdmissionWithdrawn/") + "/";
                        if (System.IO.Directory.Exists(ParentUrl + ("/Students/AdmissionWithdrawn/")) == false)
                        {
                            System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/AdmissionWithdrawn/"));
                        }

                        FName = Export.GenerateEncrypterFileName(str[1]) + Extension;
                        postedFile.SaveAs(folderPath + FName);
                        MyConnections.DeleteInsertUpdate("UPDATE lms.admission_withdraw_request SET FileName='"+ Export.GenerateEncrypterFileName(str[1]) + "' WHERE ReferenceNo="+ str[1], "LMS");
                        if (System.IO.File.Exists(folderPath + FName) == true)
                        {
                            fileName = "Success";
                        }
                    }
                    else
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.OK;
                        context.Response.ContentType = "text/plain";
                        context.Response.Write("Sorry!! Invalid / Corrupted Or Virus Infected File Found....");
                        return;
                    }
                }
                if (type.Contains("UploadExtraContent"))
                {
                    folderPath = ParentUrl + ("/Students/ExtraContent/");
                    if (System.IO.Directory.Exists(ParentUrl + ("/Students/ExtraContent/")) == false)
                    {
                        System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/ExtraContent/"));
                    }

                    DataTable dt = MyConnections.Select("SELECT IFNULL(MAX(id), 0) AS id FROM online_contentupload_tbl_extra;", Connection.Attendance.ToString());
                    if (FileHelper.IsValidFile(postedFile))
                    {
                        FName = Export.GenerateEncrypterFileName(dt.Rows[0][0].ToString()) + Extension;
                        var Tagname = context.Request.Form["TagName"].ToString();
                        var tagid = context.Request.Form["ids"].ToString();
                        var Remark = context.Request.Form["Remarks"].ToString();

                        if (tagid.Contains(","))
                        {
                            tagid = tagid.Replace(",", "#");
                        }
                        if (Tagname.Contains(","))
                        {
                            Tagname = Tagname.Replace(",", "#");
                        }
                        var subcode = context.Request.Form["Code"].ToString();
                        postedFile.SaveAs(folderPath + FName);
                        string sid = (HttpContext.Current.Session["AddType"].ToString() == "Old" ? HttpContext.Current.Session["Student_ID"].ToString() : HttpContext.Current.Session["New_Student_ID"].ToString());
                        string q = "INSERT INTO online_contentupload_tbl_extra (SubjectCode,Tag,TagId,AttachmentType,FileName,Added_By,Added_On,Added_from,RelatedPerson,Feedback) VALUES ('" + subcode + "','" + Tagname + "','" + tagid + "','" + Extension + "','" + FName + "','" + sid + "',now(),'" + HttpContext.Current.Request.UserHostAddress + "','Student','"+ Remark.Replace("\\", "\\\\").Replace("'", "\\\'").Replace("\"", "\\\"").Trim() + "');";
                        MyConnections.DeleteInsertUpdate(q, "Student");
                    }
                    else
                    {

                        context.Response.StatusCode = (int)HttpStatusCode.OK;
                        context.Response.ContentType = "text/plain";
                        context.Response.Write("Sorry!! Invalid / Corrupted Or Virus Infected File Found....");
                        return;
                    }



                }
                if (type.Contains("NewADL"))
                {
                    if (FileHelper.IsValidFile(postedFile))
                    {
                        string[] str = type.Split('-');
                        bool isVideo = Extension.Equals(".mp4", StringComparison.OrdinalIgnoreCase);

                        if (str[2].Equals("Practical"))
                        {
                            folderPath = ParentUrl + ("/Students/LabExperiment/Solution/") + "/";
                            if (Extension == ".mp4")
                            {
                                folderPath = ParentUrl + ("/Students/LabExperiment/Solution/Video") + "/";
                                if (System.IO.Directory.Exists(ParentUrl + ("/Students/LabExperiment/Solution/Video")) == false)
                                {
                                    System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/LabExperiment/Solution/Video"));
                                }
                            }
                            else
                            {
                                if (System.IO.Directory.Exists(ParentUrl + ("/Students/LabExperiment/Solution/")) == false)
                                {
                                    System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/LabExperiment/Solution/"));
                                }
                            }
                        }
                        if (str[2].Equals("Theory"))
                        {
                            folderPath = ParentUrl + ("/Students/Assignments/Solution/") + "/";
                            if(Extension == ".mp4")
                            {
                                folderPath = ParentUrl + ("/Students/Assignments/Solution/Video") + "/";                                
                                if (System.IO.Directory.Exists(ParentUrl + ("/Students/Assignments/Solution/Video")) == false)
                                {
                                    System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Assignments/Solution/Video"));
                                }                                
                            }
                            else
                            {
                                if (System.IO.Directory.Exists(ParentUrl + ("/Students/Assignments/Solution/")) == false)
                                {
                                    System.IO.Directory.CreateDirectory(ParentUrl + ("/Students/Assignments/Solution/"));
                                }
                            }                            
                        }
                        //string tempFName = str[1] + context.Session["Student_ID"].ToString();                            
                        FName = Export.GenerateEncrypterFileName(str[1] + '_' + context.Session["Student_ID"]) + Extension; //No Need Encrypt
                        postedFile.SaveAs(folderPath + FName);
                       
                        if (System.IO.File.Exists(folderPath + FName) == true)
                        {
                            fileName = "Success";

                        }
                    }
                    else
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                        context.Response.ContentType = "text/plain";
                        context.Response.Write("Sorry!! Invalid / Corrupted Or Virus Infected File Found....");
                        return;
                    }
                }

           
                

                string json = new JavaScriptSerializer().Serialize(
                    new
                    {
                        name = fileName
                    });
                context.Response.StatusCode = (int)HttpStatusCode.OK;
                context.Response.ContentType = "text/json";
                context.Response.Write(json);
                context.Response.End();
            }
            if (context.Request.Files.Count > 0 && context.Session["QSvalue"] != null)
            {
                //Fetch the Uploaded File.
                string ctype = context.Request.QueryString["ctype"] ?? string.Empty;
                string cname = context.Request.QueryString["cname"] ?? string.Empty;
               

                HttpPostedFile postedFile = context.Request.Files[0];
                fileName = Path.GetFileName(postedFile.FileName);
                Extension = System.IO.Path.GetExtension(postedFile.FileName);
                string[] ff = fileName.Split('.');

                string ParentUrl = Export.GetParentOfRoot();

                if (type.Contains("ClubLogo"))
                {
                    if (string.IsNullOrWhiteSpace(ctype) || string.IsNullOrWhiteSpace(cname))
                    {
                        string json1 = new JavaScriptSerializer().Serialize(
                        new
                        {
                            name = fileName
                        });
                        context.Response.StatusCode = (int)HttpStatusCode.OK;
                        context.Response.ContentType = "text/json";
                        context.Response.Write(json1);
                        context.Response.End();
                    }
                    ParentUrl = "/Static/images/clubImages/";
                    if (System.IO.Directory.Exists(context.Server.MapPath(ParentUrl)) == false)
                    {
                        System.IO.Directory.CreateDirectory(context.Server.MapPath(ParentUrl));
                    }
                    string[] file = type.Split('_');
                    //FName = Export.GenerateEncrypterFileName(file[1]) + Extension;
                    FName = cname + Extension;
                    if(ctype == "Sports")
                    {
                        folderPath = ParentUrl + (ctype.ToLower()) + "/";
                    }
                    if (ctype == "Departmental")
                    {
                        folderPath = ParentUrl;
                    }
                    if (ctype == "Cultural")
                    {
                        folderPath = ParentUrl + (ctype.ToLower()) + "/";
                    }
                    if (ctype == "Other")
                    {
                        folderPath = ParentUrl;
                    }
                    if (System.IO.Directory.Exists(context.Server.MapPath(ParentUrl + (ctype.ToLower()))) == false)
                    {
                        System.IO.Directory.CreateDirectory(context.Server.MapPath(ParentUrl + ("ClubLogo")));
                    }
                    string f = context.Server.MapPath(folderPath + FName);
                    postedFile.SaveAs(f);
                    ExecuteMe.DeleteInsertUpdate("update club_master set Logo='" + FName + "' where Id='" + file[1] + "'", "Student");
                }
                if (type.Contains("ClubSlider"))
                {
                    ParentUrl = "/Content/assets/club_doc/";
                    if (System.IO.Directory.Exists(context.Server.MapPath(ParentUrl)) == false)
                    {
                        System.IO.Directory.CreateDirectory(context.Server.MapPath(ParentUrl));
                    }
                    string[] file = type.Split('_');
                    FName = Export.GenerateEncrypterFileName(file[1]) + Extension;
                    folderPath = ParentUrl + ("ClubSlider") + "/";
                    if (System.IO.Directory.Exists(context.Server.MapPath(ParentUrl + ("ClubSlider"))) == false)
                    {
                        System.IO.Directory.CreateDirectory(context.Server.MapPath(ParentUrl + ("ClubSlider")));
                    }
                    string f = context.Server.MapPath(folderPath + FName);
                    postedFile.SaveAs(f);
                    ExecuteMe.DeleteInsertUpdate("update club_member set Name='" + FName + "' where Id='" + file[1] + "'", "Student");
                }
                string json = new JavaScriptSerializer().Serialize(
                    new
                    {
                        name = fileName
                    });
                context.Response.StatusCode = (int)HttpStatusCode.OK;
                context.Response.ContentType = "text/json";
                context.Response.Write(json);
                context.Response.End();
            }


        }
        public static bool IsPasswordProtected(string pdfFullname)
        {
            try
            {
                PdfReader pdfReader = new PdfReader(pdfFullname);
                return false;
            }
            catch (Exception ex)
            {
                return true;
            }
        }
        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
        public static class FileHelper
        {
            private static readonly byte[] JPGORJPEG = { 255, 216, 255 };
            private static readonly byte[] BMP = { 66, 77 };
            private static readonly byte[] PDF = { 37, 80, 68, 70, 45, 49, 46 };
            private static readonly byte[] DOC = { 208, 207, 17, 224, 161, 177, 26, 225 };
            private static readonly byte[] DOCXORXLSXORPPTX = { 80, 75, 3, 4, 20 };
            private static readonly byte[] PNG = { 137, 80, 78, 71, 13, 10, 26, 10, 0, 0, 0, 13, 73, 72, 68, 82 };
            private static readonly byte[] XLS = { 208, 207, 17, 224, 161, 177, 26, 225, 0 };
            private static readonly byte[] MP3 = { 255, 251, 48 };
            private static readonly byte[] MP4 = { 0, 0, 0, 32 };

            private static readonly Dictionary<string, byte[]> AllowedExtensions = new Dictionary<string, byte[]>();

            static FileHelper()
            {
                SetupExtension();
            }

            private static void SetupExtension()
            {
                AllowedExtensions.Add("JPG", JPGORJPEG);
                AllowedExtensions.Add("JPEG", JPGORJPEG);
                AllowedExtensions.Add("BMP", BMP);
                AllowedExtensions.Add("PNG", PNG);
                AllowedExtensions.Add("PDF", PDF);
                AllowedExtensions.Add("DOC", DOC);
                AllowedExtensions.Add("XLS", XLS);
                AllowedExtensions.Add("DOCX", DOCXORXLSXORPPTX);
                AllowedExtensions.Add("XLSX", DOCXORXLSXORPPTX);
                AllowedExtensions.Add("PPTX", DOCXORXLSXORPPTX);
                AllowedExtensions.Add("MP4", MP4);
                AllowedExtensions.Add("MP3", MP3);
            }

            public static string PrepareExtensions(string extensions)
            {
                if (string.IsNullOrEmpty(extensions))
                    return extensions;

                return extensions.Trim().Replace('*', ',').Replace(';', ',').Replace(' ', ',').Replace('.', ',');
            }

            public static bool IsValidFileStreamwithExt(string fileName, byte[] content, bool validateContent = true)
            {
                bool isvalid = false;

                if (string.IsNullOrWhiteSpace(fileName))
                    return isvalid;

                var ext = Path.GetExtension(fileName).Replace(".", "");

                if (string.IsNullOrWhiteSpace(ext))
                    return isvalid;

                return IsExtensionValid(content, ext, validateContent);
            }
            public static bool IsValidFile(HttpPostedFile postedFile, bool validateContent = true)
            {
                bool isvalid = false;

                var ext = System.IO.Path.GetExtension(postedFile.FileName).Replace(".", "");

                if (string.IsNullOrWhiteSpace(ext))
                    return isvalid;
                var content = Export.GetPostedFileBites(postedFile);

                return IsExtensionValid(content, ext, validateContent);
            }
            public static bool IsValidFile(byte[] content, string extension, bool validateContent = true)
            {
                return IsExtensionValid(content, extension, validateContent);
            }


            private static bool IsExtensionValid(byte[] content, string ext, bool validateContent)
            {
                var isValid = false;

                ext = ext.ToUpper();

                if (AllowedExtensions.ContainsKey(ext))
                {
                    var item = AllowedExtensions[ext];

                    if (validateContent)
                        isValid = content.Take(item.Length).SequenceEqual(item);
                    else
                        isValid = true;
                }

                return isValid;
            }
            public static byte[] GetFileBitesNew(HttpPostedFileBase postedFile)
            {
                return new BinaryReader(postedFile.InputStream).ReadBytes(postedFile.ContentLength);
            }
        }
    }
}