using MySql.Data.MySqlClient;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using static StudentPortalMaterial.MyClass.Export;

namespace StudentPortalMaterial
{
    public class TransferMe
    {
        MySqlConnection conLinq;

        private string rollno_generator(string coursecode, string semester, out string myid, out string courses, out string libcode, string ses)
        {
            try
            {
                string clos = "";
                if (semester == "I")
                {
                    clos = "Org";
                }
                else
                {
                    clos = "Lat";
                }
                string sessioncd = ses;
                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
                string q = "Select Type,Course_Name,Branch," + clos + " from course where Code=" + coursecode;
                MySqlCommand cmd = new MySqlCommand(q, conLinq);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                courses = "'" + dt.Rows[0][0].ToString() + "','" + dt.Rows[0][1].ToString() + "','" + dt.Rows[0][2].ToString() + "'";

                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                {
                    q = "select IFNULL(max(Student_ID)+1," + coursecode + ses.Substring(2, 2).ToString() + "0001) from student_master where Student_ID like '" + coursecode + ses.Substring(2, 2).ToString() + "%' And LENGTH(Student_ID)=10";
                    cmd = new MySqlCommand("", conLinq);
                    MySqlDataAdapter da2 = new MySqlDataAdapter(q, conLinq);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    myid = dt2.Rows[0][0].ToString().Trim();
                }
                {
                    var taglength = dt.Rows[0][3].ToString().Length + 2;
                    var libtaglength = taglength + 1;

                    q = "select if(max(SUBSTR(Lib_Code FROM " + libtaglength + " FOR 4)) is NULL,1,max(CAST(SUBSTR(Lib_Code FROM " + libtaglength + " FOR 4) as UNSIGNED))+1) from student_master where Lib_Code like '" + ses.Substring(2, 2) + "" + dt.Rows[0][3].ToString() + "%' And LENGTH(Lib_Code)-" + taglength + " = 4";
                    cmd = new MySqlCommand("", conLinq);
                    MySqlDataAdapter da2 = new MySqlDataAdapter(q, conLinq);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    libcode = ses.Substring(2, 2) + dt.Rows[0][3].ToString() + dt2.Rows[0][0].ToString().Trim().PadLeft(4, '0'); ;
                }
                return "Success";
            }
            catch
            {
                myid = "";
                courses = "'','',''";
                libcode = "";
                return "Error";
            }
        }

        protected string setup_master(string stuid, string atchid, string coursecode, string sem, string temp_query, string temp_query2, string add_type, string sess, string transferby, string paytype)
        {
            DataTable LMSTemp = ExecuteMe.Select("Select CampusCode,AdmitSemMode from lms.student_master_temp  where Mode_GLAU_Rgno='" + atchid + "'", "Attendance");

            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            string q = "insert into student_master_temp values " + temp_query;
            MySqlDataAdapter darckins3 = new MySqlDataAdapter(q, conLinq);
            DataSet dtrckins3 = new DataSet();
            darckins3.Fill(dtrckins3);

            {
                q = "insert into student_admission_extra_details (Student_ID,Admission_type,Admission_Office,Col1,Col2,Col3,Col4,Col5) values " + temp_query2.Substring(0, temp_query2.Length - 1) + ")";
                MySqlDataAdapter darckins31 = new MySqlDataAdapter(q, conLinq);
                DataSet dtrckins31 = new DataSet();
                darckins31.Fill(dtrckins31);
            }
            string type = "Regular";
            if (sem != "I")
                type = "Lateral";
            {
                q = "update student_admission_extra_details set Admission_type='Regular',Col1='" + type + "' where Student_ID='" + stuid + "'";
                MySqlDataAdapter darckins31 = new MySqlDataAdapter(q, conLinq);
                DataSet dtrckins31 = new DataSet();
                darckins31.Fill(dtrckins31);
            }

            q = "insert into student_master select Student_ID,Session,Nature_Prog,Course,Branch,TRIM(CONCAT(TRIM(CONCAT(Student_FName,' ',Student_MName)),' ',Student_LName)),'','',Gender,DOB,Category,Sub_Category,Father_Name,Father_Qualification,Father_Occupation,Mother_Name,Mother_Qualification,Mother_Occupation,Corr_HNO,Corr_Area,Corr_Post,Corr_District,Corr_State,Corr_Pin,Corr_Country,Corr_Phno,Corr_Mob_Student,Corr_Mob_Father,Per_HNO,Per_Area,Per_Post,Per_District,Per_State,Per_Pin,Per_Country,Per_Phno,Emergency_Person_Name,Emergency_Person_City,Emergency_Person_Relationship,Emergency_Person_Mbno,High_Stream,High_Board,High_Year,High_Subjects,High_Max_Marks,High_Marks_Obt,High_Per,Inter_Stream,Inter_Board,Inter_Year,Inter_Subjects,Inter_Max_Marks,Inter_Marks_Obt,Inter_Per,Grad_Stream,Grad_Board,Grad_Year,Grad_Subjects,Grad_Max_Marks,Grad_Marks_obt,Grad_Per,PG_Stream,PG_Board,PG_Year,PG_Subjects,PG_Max_Marks,PG_Marks_Obt,PG_Per,For_Btech_Physics_Marks,For_Btech_Chemistry_Marks,For_Btech_Maths_Marks,For_Btech_English_Marks,For_Btech_Other_Marks,For_Btech_PCM_Per,For_Btech_Over_Per,Mode_GLAU_Test,Mode_GLAU_Rgno,Mode_GLAU_Marks_Obt,Mode_GLAU_Per_Obt,Photo,Hostel_Required,Blood_Group,Email,Lib_Code,Mode_GLAU_Phy,Mode_GLAU_Maths,Mode_GLAU_Chem,Mode_GLAU_Eng,High_School,High_City,Inter_School,Inter_City,Grad_School,Grad_City,PG_School,PG_City,Father_Email,Mother_Email,File_No,Religion,High_RNo,Inter_RNo,Grad_RNo,PG_RNo from student_master_temp where Student_ID = '" + stuid + "' And Mode_GLAU_Rgno = '" + atchid + "' And Session='" + sess + "'";
            MySqlDataAdapter darckins = new MySqlDataAdapter(q, conLinq);
            DataSet dtrckins = new DataSet();
            darckins.Fill(dtrckins);

            q = "insert into student_other_details(Student_ID,Personal_Mail_ID,Status,Blood_Group,High_Eng,Inter_Eng,Gap_Inter_UG,Gap_UG_PG,Tot_Backs,Update_Date) select '" + stuid + "',Email,NULL,Blood_Group,NULL,NULL,NULL,NULL,NULL,NULL from student_master_temp where Student_ID = '" + stuid + "' And Mode_GLAU_Rgno = '" + atchid + "' And Session='" + sess + "'";
            MySqlDataAdapter darckinso = new MySqlDataAdapter(q, conLinq);
            DataSet dtrckinso = new DataSet();
            darckinso.Fill(dtrckinso);

            q = "insert into student_semester (Student_ID,Course_Code,Semester,Status,MySes,MyPromotionOn,CampusCode,AdmissionSubSession) values ('" + stuid + "','" + coursecode + "','" + sem + "','N','" + sess + "',now()," + LMSTemp.Rows[0]["CampusCode"].ToString() + ",'" + LMSTemp.Rows[0]["AdmitSemMode"].ToString() + "')";
            MySqlDataAdapter darckins2 = new MySqlDataAdapter(q, conLinq);
            DataSet dtrckins2 = new DataSet();
            darckins2.Fill(dtrckins2);


            //Create Academic Fee Account
            Export.SetStudentFeeStructure(FeeStructureOperation.Create, FeeHead.Academic, paytype, stuid, sess, sem);

            return "Success";
        }

        public string import_details(string aptchid, string coursecode, string sess, string trasnferby, string paytype, out string newid)
        {
            newid = "";
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
            MySqlDataAdapter da2file3 = new MySqlDataAdapter("select Student_ID,Session,Nature_Prog,Course,Branch,Student_FName,if(Student_MName is NULL,'',Student_MName) 'Student_MName',if(Student_LName is NULL,'',Student_LName) 'Student_LName',Gender,CAST(DATE_FORMAT(DOB,'%m/%d/%Y') As CHAR) 'MyDOB',Category,Sub_Category,Father_Name,Father_Qualification,Father_Occupation,Mother_Name,Mother_Qualification,Mother_Occupation,Corr_HNO,Corr_Area,Corr_Post,Corr_District,Corr_State,Corr_Pin,Corr_Country,Corr_Phno,Corr_Mob_Student,Corr_Mob_Father,Per_HNO,Per_Area,Per_Post,Per_District,Per_State,Per_Pin,Per_Country,Per_Phno,Emergency_Person_Name,Emergency_Person_City,Emergency_Person_Relationship,Emergency_Person_Mbno,High_Stream,High_Board,High_Year,High_Subjects,High_Max_Marks,High_Marks_Obt,High_Per,Inter_Stream,Inter_Board,Inter_Year,Inter_Subjects,Inter_Max_Marks,Inter_Marks_Obt,Inter_Per,Grad_Stream,Grad_Board,Grad_Year,Grad_Subjects,Grad_Max_Marks,Grad_Marks_obt,Grad_Per,PG_Stream,PG_Board,PG_Year,PG_Subjects,PG_Max_Marks,PG_Marks_Obt,PG_Per,For_Btech_Physics_Marks,For_Btech_Chemistry_Marks,For_Btech_Maths_Marks,For_Btech_English_Marks,For_Btech_Other_Marks,For_Btech_PCM_Per,For_Btech_Over_Per,Mode_GLAU_Test,Mode_GLAU_Rgno,Mode_GLAU_Marks_Obt,Mode_GLAU_Per_Obt,Photo,Hostel_Required,Blood_Group,Email,Lib_Code,Mode_GLAU_Phy,Mode_GLAU_Maths,Mode_GLAU_Chem,Mode_GLAU_Eng,High_School,High_City,Inter_School,Inter_City,Grad_School,Grad_City,PG_School,PG_City,Semester,Father_Email,Mother_Email,File_No,Religion,High_RNo,Inter_RNo,Grad_RNo,PG_RNo,Employee_Login,'Y' as Status,Entry_Date,New_Student_ID,Admission_Type,Admission_Office,Col1,Col2,Col3,Col4,Col5 from student_master_temp where Mode_GLAU_Rgno='" + aptchid + "' And Session='" + sess + "'", conLinq);
            DataTable dt2file3 = new DataTable();
            da2file3.Fill(dt2file3);

            int mytype = 1;
            string tempquery = "";
            string tempquery2 = "";
            string myid = "", crs = "", libc = "";
            string add_type = "";
            string cast_cert = "N";
            string castcount = "TOT+1,AVAIL,NOTAVAIL+1";
            if (rollno_generator(coursecode, dt2file3.Rows[0]["Semester"].ToString(), out myid, out crs, out libc, sess) != "Error")
            {
                if (dt2file3.Rows[0]["Category"].ToString() == "GEN" || dt2file3.Rows[0]["Category"].ToString() == "JAIN")
                {
                    cast_cert = "NA";
                    castcount = "TOT+1,AVAIL+1,NOTAVAIL";
                }
                tempquery = "('" + myid + "','" + sess + "'," + crs + ",";
                tempquery2 = "('" + myid + "',";
                for (int k = 5; k < dt2file3.Columns.Count; k++)
                {
                    if (mytype == 1)
                    {
                        if (dt2file3.Columns[k].ColumnName != "Admission_Type")
                        {
                            if (dt2file3.Columns[k].ColumnName != "Employee_Login")
                            {
                                if (k >= 5 && dt2file3.Columns[k].ColumnName != "Lib_Code")
                                {
                                    if (k >= 5 && dt2file3.Columns[k].ColumnName != "File_No")
                                    {
                                        if (k >= 5 && dt2file3.Columns[k].ColumnName != "MyDOB")
                                        {
                                            tempquery = tempquery + "'" + dt2file3.Rows[0][k].ToString() + "',";
                                        }
                                        else
                                        {
                                            DateTime mydob;
                                            bool B = DateTime.TryParse(dt2file3.Rows[0][k].ToString(), out mydob);
                                            if (B == false)
                                                tempquery = tempquery + "NULL,";
                                            else
                                            {
                                                tempquery = tempquery + "'" + mydob.Year + "-" + mydob.Month.ToString().PadLeft(2, '0') + "-" + mydob.Day.ToString().PadLeft(2, '0') + "',";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        string file = myid.Substring(4, 2) + "-" + myid.Substring(0, 4) + myid.Substring(6, 3);
                                        if (myid.ToString().Length > 9)
                                        {
                                            file = myid.Substring(4, 2) + "-" + myid.Substring(0, 4) + myid.Substring(6, 4);
                                        }
                                        tempquery = tempquery + "'" + file + "',";
                                    }
                                }
                                else
                                {
                                    tempquery = tempquery + "'" + libc + "',";
                                }
                            }
                            else
                            {
                                tempquery = tempquery + "'" + trasnferby + "','Y',now(),'" + myid + "')";
                                k += 4;
                                mytype++;
                            }
                        }
                        else
                        {
                            mytype++;
                        }
                    }
                    if (mytype > 1)
                    {
                        tempquery2 = tempquery2 + "'" + dt2file3.Rows[0][k].ToString() + "',";
                        if (dt2file3.Columns[k].ColumnName == "Admission_Type")
                        {
                            add_type = dt2file3.Rows[0][k].ToString();
                        }
                    }
                }

                string msg = setup_master(myid, aptchid, coursecode, dt2file3.Rows[0]["Semester"].ToString(), tempquery, tempquery2, add_type, sess, trasnferby, paytype);
                if (msg == "Success")
                {
                    newid = myid;
                    {
                        conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
                        MySqlDataAdapter da2file31 = new MySqlDataAdapter("update student_master_temp set LockMe='Yes',Status='Transfered',TransferToFMS=now(),New_Student_ID='" + myid + "'  where Mode_GLAU_Rgno='" + aptchid + "' And Session='" + sess + "'", conLinq);
                        DataTable dt2file311 = new DataTable();
                        da2file31.Fill(dt2file311);
                    }
                    {
                        conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
                        MySqlDataAdapter da2file31 = new MySqlDataAdapter("update student_master_temp A, gla_student_management.student_admission_extra_details B set B.Col4=A.Corr_Mob_Mother,B.Col5=A.Other_Category,B.UUIDNo=A.MyUUIDNo where A.New_Student_ID='" + myid + "' And Mode_GLAU_Rgno='" + aptchid + "' And Session='" + sess + "' And A.New_Student_ID=B.Student_ID", conLinq);
                        DataTable dt2file311 = new DataTable();
                        da2file31.Fill(dt2file311);

                    }
                }
                if (msg == "Success")
                {
                    conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
                    {
                        MySqlDataAdapter da2file31 = new MySqlDataAdapter("insert into student_documents (Student_ID,HIGHM,HIGHC,INTERM,INTERC,GRAD,POST_GRAD,TC,CHAR_CERT,AFF_A,AFF_B,UNDERTAKING,MED_CERT,GAP_CERT,OTHER,PHOTO,FORM,CAST_CERT,TOT,AVAIL,NOTAVAIL,SESSION,UUID) select " + myid + ",HIGHM,HIGHC,INTERM,INTERC,GRAD,POST_GRAD,TC,CHAR_CERT,AFF_A,AFF_B,UNDERTAKING,MED_CERT,GAP_CERT,OTHER,PHOTO,FORM,'" + cast_cert + "'," + castcount + ",'" + sess + "',UUID from documents_required where `Code`=" + coursecode, conLinq);
                        DataTable dt2file311 = new DataTable();
                        da2file31.Fill(dt2file311);

                        Graducation_Marksheet(myid, coursecode, sess, aptchid);
                    }

                }

                return msg;
            }
            else
            {
                return "Error";
            }
        }

        public void Graducation_Marksheet(string id, string ccode, string ses, string atechid)
        {
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString);
            {
                MySqlDataAdapter da2file31 = new MySqlDataAdapter("Select * from gla_student_management.course where `Code`=" + ccode + " And MinQual=3", conLinq);
                DataTable dt2file311 = new DataTable();
                da2file31.Fill(dt2file311);

                if (dt2file311.Rows.Count > 0)
                {
                    MySqlDataAdapter da2file31_1 = new MySqlDataAdapter("insert into gla_student_management.student_extra_documents (Student_ID,`Session`) VALUES ('" + id + "','" + ses + "')", conLinq);
                    DataTable dt2file311_1 = new DataTable();
                    da2file31_1.Fill(dt2file311_1);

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

        public string find_and_import(string glaid, string paytype, string transby)
        {
            conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString);
            MySqlDataAdapter da2file3 = new MySqlDataAdapter("Select Mode_GLAU_Rgno,`Code`,`Session` from student_master_temp A, gla_student_management.course B where A.Nature_Prog=B.Type And A.Course=B.Course_Name And A.Branch=B.Branch And Mode_GLAU_Rgno='" + glaid + "'", conLinq);
            DataTable dt2file3 = new DataTable();
            da2file3.Fill(dt2file3);
            if (dt2file3.Rows.Count > 0)
            {
                string myout = "";
                string ret = import_details(glaid, dt2file3.Rows[0][1].ToString(), dt2file3.Rows[0][2].ToString(), transby, paytype, out myout);
                if (ret == "Success")
                {
                    return myout;
                }
                else
                {
                    return "";
                }
            }
            return "";
        }

        public string transfer_fee(string referenceno, bool inprocess, string processon, string clearon, string transby)
        {
            int cnt = 0;
            string datecondition = "";

            DataTable Already = ExecuteMe.Select("SELECT * from fee_management.fee_stored_transaction where  ReferenceNo is not NULL And ReferenceNo='" + referenceno + "'", "Fee");
            if (Already.Rows.Count > 0)
            {
                return "Invalid";
            }

            DataTable dt = ExecuteMe.Select("Select '' as 'SNO',ChallanFor,Student_ID,`Session`,IFNULL(File_No,'---') 'FileNo',Course,`Name`,Father_Name,BankName 'Bank',PaymentMode,if(PaymentMode='Cheque' or PaymentMode='DD',CONCAT(DDChequeByBank,' - ',DDChequeByBranch,'( ',DDChequeNo,' )'),'---') 'Cheque',Tution,`Security`,Misc,Amount,if(TransferStatus is NULL,`Status`,TransferStatus) 'Status',ReferenceNo,CONCAT(UPPER(BankName),' - ',UPPER(PaymentMode)) as 'Banks',DDChequeNo as 'Cheques',Remark,if(ChallanFor='Academic',CONCAT(LEFT(FeeCategory,3),' - ',IF(FeeType='Partial','Half',FeeType),' - Reg'),'Gen - Full - Reg') as 'NewFeeType',FeeType,FeeCategory 'Seater',DATE_FORMAT(TransferOn,'%m/%d/%Y') 'TRANSON',if(ChallanFor='Academic',IF(FeeType='Partial','Half',FeeType),'Half') 'SendFeeType',Alumni,Extra1,Extra2,Col1 as 'NewSem',ReferColumn,HostelId,HostelBookingId,OtherLinkedMode,OtherUniqueNo,OtherSubUniqueNo,OtherUniqueNoText from payment_transactions  where  ReferenceNo=" + referenceno + " And (TransferStatus is NULL or TransferStatus ='In-Process') And (`Status`='Pending' or `Status`='In-Process')", "Fee");
            if (dt.Rows.Count <= 0)
            {
                return "Invalid";
            }
            else
            {
                long tryme = 0;
                bool chk = Int64.TryParse(dt.Rows[0]["Student_ID"].ToString(), out tryme);
                if (chk == false)
                {
                    DataTable dt_1 = ExecuteMe.Select("Select Student_ID from gla_student_management.student_master where Mode_GLAU_Rgno='" + dt.Rows[0]["Student_ID"].ToString() + "'", "Fee");
                    if (dt_1.Rows.Count > 0)
                    {
                        dt.Rows[0]["Student_ID"] = dt_1.Rows[0][0].ToString();
                    }
                    else
                    {
                        string sidss = find_and_import(dt.Rows[0]["Student_ID"].ToString(), dt.Rows[0]["SendFeeType"].ToString(), transby);
                        if (sidss == "")
                        {
                            return "Invalid";
                        }
                        else
                        {
                            dt.Rows[0]["Student_ID"] = sidss;
                        }
                    }
                }
            }

            if (inprocess)
            {
                DateTime dt1 = Convert.ToDateTime(processon);
                string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');
                ExecuteMe.DeleteInsertUpdate("update payment_transactions set Status='In-Process',ProcessedOn='" + procs + "',TransferStatus='In-Process',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + referenceno + "'", "Fee");
                return "Success";
            }

            {
                DateTime dt1 = Convert.ToDateTime(clearon);
                datecondition = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');
            }
            {
                {
                    string TranID = dt.Rows[0]["ReferenceNo"].ToString();
                    string SID = dt.Rows[0]["Student_ID"].ToString();
                    string Banks = dt.Rows[0]["Banks"].ToString();
                    string Cheques = dt.Rows[0]["Cheques"].ToString();
                    string Remarks = dt.Rows[0]["Remark"].ToString();
                    string FeeType = dt.Rows[0]["FeeType"].ToString();
                    string NewFeeType = dt.Rows[0]["NewFeeType"].ToString();
                    string FeeCateogry = dt.Rows[0]["Seater"].ToString();
                    string Sess = dt.Rows[0]["Session"].ToString();
                    string ChallanFor = dt.Rows[0]["ChallanFor"].ToString();
                    string Tut = dt.Rows[0]["Tution"].ToString();
                    string Secur = dt.Rows[0]["Security"].ToString();
                    string Mis = dt.Rows[0]["Misc"].ToString();
                    string Tot = dt.Rows[0]["Amount"].ToString();

                    string Alumni = dt.Rows[0]["Alumni"].ToString();
                    string Extra1 = dt.Rows[0]["Extra1"].ToString();
                    string Extra2 = dt.Rows[0]["Extra2"].ToString();

                    string T1 = processon;
                    string T2 = clearon;
                    if (T2.Length > 0)
                    {
                        string addon = "";
                        if (ChallanFor == "Academic")
                        {
                            if (dt.Rows[0]["ReferColumn"].ToString().Length <= 0)
                            {
                                addon = "Type=CAST(REPLACE(Type,MID(Type,7,4),'" + FeeType + "') as CHAR),";
                            }
                            else
                            {
                                addon = "Type=Type,";
                            }
                        }
                        else
                        {
                            addon = "Type=CAST(REPLACE(Type,MID(Type,7,4),'Full') as CHAR),";
                        }

                        DateTime dt1 = Convert.ToDateTime(T1);
                        string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');
                        dt1 = Convert.ToDateTime(T2);
                        string clr = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');

                        {
                            //Chec Existing Structure
                            DataTable dt11_org = ExecuteMe.Select("Select *,DATE_FORMAT(Paid_On,'%m/%d/%Y') as 'PaidOn' from fee_management.fee_stored Where Student_ID='" + SID + "' And Session='" + Sess + "' And FeeOf='" + ChallanFor + "'", "Fee");

                            if (dt11_org.Rows.Count > 0)
                            {
                                if (ChallanFor != "Exam")
                                {
                                    string rmk = "";
                                    if ((ChallanFor == "Bus" || ChallanFor == "Hostel") && (dt11_org.Rows[0]["Remarks"].ToString().Trim() == "" || dt11_org.Rows[0]["Remarks"].ToString().Trim() == "No"))
                                        rmk = ",Remarks='" + FeeCateogry + "'";

                                    //Update Existing Structure
                                    ExecuteMe.DeleteInsertUpdate("update fee_management.fee_stored set " + addon + "Paid=Paid+" + Tut + ",Security=Security+" + Secur + ",Miss=Miss+" + Mis + ",Alumni=Alumni+" + Alumni + ",Extra1=Extra1+" + Extra1 + ",Extra2=Extra2+" + Extra2 + ",Extra1R=Extra1R+" + (ChallanFor != "Academic" ? Extra1 : "0") + ",Extra2R=Extra2R+" + (ChallanFor != "Academic" ? Extra2 : "0") + ",Stored_On=now(),Stored_By='" + transby + "'" + rmk + " Where Student_ID='" + SID + "' And Session='" + Sess + "' And FeeOf='" + ChallanFor + "'", "Fee");
                                }
                                else
                                {
                                    string rmk = "";
                                    if ((ChallanFor == "Bus" || ChallanFor == "Hostel") && (dt11_org.Rows[0]["Remarks"].ToString().Trim() == "" || dt11_org.Rows[0]["Remarks"].ToString().Trim() == "No"))
                                        rmk = ",Remarks='" + FeeCateogry + "'";

                                    string qq = "update fee_management.fee_stored set " + addon + "Full=Full+" + Tut + ",Paid=Paid+" + Tut + ",Security=Security+" + Secur + ",Miss=Miss+" + Mis + ",Alumni=Alumni+" + Alumni + ",Extra1=Extra1+" + Extra1 + ",Extra2=Extra2+" + Extra2 + ",Extra1R=Extra1R+" + (ChallanFor != "Academic" ? Extra1 : "0") + ",Extra2R=Extra2R+" + (ChallanFor != "Academic" ? Extra2 : "0") + ",Stored_On=now(),Stored_By='" + transby + "'" + rmk + " Where Student_ID='" + SID + "' And Session='" + Sess + "' And FeeOf='" + ChallanFor + "'";
                                    if (Mis == Tot) qq = "update fee_management.fee_stored set " + addon + "Paid=Paid+" + Tut + ",Security=Security+" + Secur + ",Miss=Miss+" + Mis + ",Alumni=Alumni+" + Alumni + ",Extra1=Extra1+" + Extra1 + ",Extra2=Extra2+" + Extra2 + ",Extra1R=Extra1R+" + (ChallanFor != "Academic" ? Extra1 : "0") + ",Extra2R=Extra2R+" + (ChallanFor != "Academic" ? Extra2 : "0") + ",Stored_On=now(),Stored_By='" + transby + "'" + rmk + " Where Student_ID='" + SID + "' And Session='" + Sess + "' And FeeOf='" + ChallanFor + "'";

                                    //Update Existing Structure With Fee Increase In Exam
                                    ExecuteMe.DeleteInsertUpdate(qq, "Fee");
                                }
                            }
                            else
                            {
                                //Get Semester
                                DataTable dt11_org1 = ExecuteMe.Select("Select * from gla_student_management.student_semester where Student_ID='" + SID + "' ", "Attendance");

                                //If Passout/LT/Exam Challan
                                if (dt11_org1.Rows[0]["Semester"].ToString() == "PO" || dt11_org1.Rows[0]["Status"].ToString() == "LT" || ChallanFor == "Exam")
                                {
                                    ExecuteMe.DeleteInsertUpdate("insert into fee_management.fee_stored (Student_ID,Session,FeeOf,Type,Full,Half,FeeSemester,SecurityAmount,ExtraRequired,CarryForward,BroughtDown,Paid,Rebate,Paid_On,Remarks,Stored_On,Stored_By,Security,Miss,Col3,Exam,Excess,Alumni,Extra1,Extra2,AlumniR,Extra1R,Extra2R) values ('" + SID + "','" + Sess + "','" + ChallanFor + "','Gen - Full - Reg'," + (Convert.ToInt32(Tot) - Convert.ToInt32(Mis)) + ",0,'" + dt11_org1.Rows[0]["Semester"].ToString() + "',0,0,0,0," + Tut + ",NULL,'" + clr + "','" + Remarks + "',now(),'" + transby + "'," + Secur + "," + Mis + ",NULL,0,0," + Alumni + "," + Extra1 + "," + Extra2 + "," + Alumni + "," + Extra1 + "," + Extra2 + ")", "Fee");
                                }
                                else
                                {
                                    int ful = 0, half = 0, sec = 0, ext = 0, alu = 0, ex1 = 0, ex2 = 0;
                                    string myremarks = "";

                                    FeeStructure F = null;

                                    if (ChallanFor == "Bus" || ChallanFor == "Hostel")
                                    {
                                        myremarks = FeeCateogry;
                                    }

                                    switch (ChallanFor)
                                    {
                                        case "Academic":
                                            F = Export.GetAcademicFeeStructureForGivenSem(SID, Sess, dt11_org1.Rows[0]["Semester"].ToString());
                                            break;

                                        case "Hostel":
                                            F = Export.GetHostelSeaterBasedFeeForGivenSem(SID, Sess, myremarks, dt.Rows[0]["NewSem"].ToString());
                                            break;

                                        case "Mess":
                                            F = Export.GetMessFeeStructureForGivenSem(SID, Sess, dt11_org1.Rows[0]["Semester"].ToString());
                                            break;

                                        case "Bus":
                                            F = Export.GetBusFeeStructureForGivenSem(SID, Sess, myremarks, dt11_org1.Rows[0]["Semester"].ToString());
                                            break;
                                    }

                                    if (F != null)
                                    {
                                        ful = Convert.ToInt32(F.Full);
                                        half = Convert.ToInt32(F.Half);
                                        sec = Convert.ToInt32(F.SecurityAmount);
                                        ext = Convert.ToInt32(F.PartPayment);
                                        alu = Convert.ToInt32(F.AlumniR);
                                        ex1 = Convert.ToInt32(F.Extra1R);
                                        ex2 = Convert.ToInt32(F.Extra2R);
                                    }

                                    //Add Extra Fine/Summer Fee If Paid
                                    if (ChallanFor != "Academic")
                                    {
                                        ex1 = ex1 + Convert.ToInt32(Extra1);
                                        ex2 = ex2 + Convert.ToInt32(Extra2);
                                    }

                                    //Store Fee Structure
                                    ExecuteMe.DeleteInsertUpdate("insert into fee_management.fee_stored (Student_ID,Session,FeeOf,Type,Full,Half,FeeSemester,SecurityAmount,ExtraRequired,CarryForward,BroughtDown,Paid,Rebate,Paid_On,Remarks,Stored_On,Stored_By,Security,Miss,Col3,Exam,Excess,Alumni,Extra1,Extra2,AlumniR,Extra1R,Extra2R) values ('" + SID + "','" + Sess + "','" + ChallanFor + "','" + NewFeeType + "'," + ful + "," + half + ",'" + dt11_org1.Rows[0]["Semester"].ToString() + "'," + sec + "," + ext + ",0,0," + Tut + ",NULL,'" + clr + "','" + myremarks + "',now(),'" + transby + "'," + Secur + "," + Mis + ",NULL,0,0," + Alumni + "," + Extra1 + "," + Extra2 + "," + alu + "," + ex1 + "," + ex2 + ")", "Fee");
                                }
                            }

                            //Store Transaction
                            ExecuteMe.DeleteInsertUpdate("insert into fee_stored_transaction (Student_ID,Session,FeeOf,Amount,Paid_On,Stored_On,Stored_By,Seq,Col2,Col3,Tution,Security,Exam,Excess,Misc,Remark,ReferenceNo,Alumni,Extra1,Extra2) values ('" + SID + "','" + dt.Rows[0]["Session"].ToString() + "','" + dt.Rows[0]["ChallanFor"].ToString() + "','" + dt.Rows[0]["Amount"].ToString() + "','" + clr + "',now(),'" + transby + "',(Select A.Seq from (Select IFNULL(max(seq)+1,1) 'Seq' from fee_stored_transaction where Paid_On='" + clr + "') A),'" + Banks + "','" + Cheques + "','" + dt.Rows[0]["Tution"].ToString() + "','" + dt.Rows[0]["Security"].ToString() + "',0,0,'" + dt.Rows[0]["Misc"].ToString() + "','" + Remarks + "','" + TranID + "','" + Alumni + "','" + Extra1 + "','" + Extra2 + "')", "Fee");

                            //Update UniqueGroupNoText
                            if (dt.Rows[0]["OtherLinkedMode"].ToString() == "Unique Grouping")
                            {
                                ExecuteMe.DeleteInsertUpdate("update fee_stored set AdditionalHead='" + dt.Rows[0]["OtherUniqueNoText"].ToString() + "',AnyGroupNo='" + dt.Rows[0]["OtherUniqueNo"].ToString() + "' where Student_ID='" + SID + "' And FeeOf='" + dt.Rows[0]["ChallanFor"].ToString() + "' And `Session`='" + dt.Rows[0]["Session"].ToString() + "'", "Fee");
                            }

                            //Update Transaction Status
                            ExecuteMe.DeleteInsertUpdate("update payment_transactions set Status='Success',ProcessedOn=IFNULL(ProcessedOn,'" + procs + "'),MaturedOn='" + clr + "',TransferStatus='Transfer',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + TranID + "'", "Fee");

                            //ForHostelAutoBookingOnly
                            if (dt.Rows[0]["HostelId"].ToString() != "" && dt.Rows[0]["HostelBookingId"].ToString() != "" && dt.Rows[0]["HostelId"].ToString() != "0" && dt.Rows[0]["HostelBookingId"].ToString() != "0")
                            {
                                HostelBookingIfOnlinePaid(referenceno, dt.Rows[0]["Session"].ToString(), dt.Rows[0]["HostelId"].ToString(), dt.Rows[0]["HostelBookingId"].ToString(), dt.Rows[0]["Student_ID"].ToString(), "Success");
                            }

                            //For External/Other Payments
                            if (dt.Rows[0]["OtherLinkedMode"].ToString().ToUpper() != "NO" && dt.Rows[0]["OtherUniqueNo"].ToString().ToUpper() != "" && dt.Rows[0]["OtherUniqueNo"].ToString().ToUpper() != "-1")
                            {
                                ManageOtherLinkedMode(referenceno, "Success", dt.Rows[0]["OtherLinkedMode"].ToString(), dt.Rows[0]["OtherUniqueNo"].ToString(), dt.Rows[0]["OtherSubUniqueNo"].ToString(), transby, dt.Rows[0]["Amount"].ToString());
                            }

                        }
                        cnt++;
                    }
                    else
                    {
                        //If Only In-Process
                        if (T1.Length > 0)
                        {
                            DateTime dt1 = Convert.ToDateTime(T1);
                            string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');
                            ExecuteMe.DeleteInsertUpdate("update payment_transactions set Status='In-Process',ProcessedOn='" + procs + "',TransferStatus='In-Process',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + TranID + "'", "Fee");
                            DataSet dtn_ = new DataSet();
                        }
                    }
                }
            }

            return "Success";
        }

        public string rejected_fee(string referenceno, bool isrejected, string processon, string clearon, string transby)
        {
            DataTable Already = ExecuteMe.Select("SELECT * from fee_management.fee_stored_transaction where  ReferenceNo is not NULL And ReferenceNo='" + referenceno + "'", "Fee");
            if (Already.Rows.Count > 0)
            {
                return "Invalid";
            }
            DataTable dt = ExecuteMe.Select("Select '' as 'SNO',ChallanFor,Student_ID,`Session`,IFNULL(File_No,'---') 'FileNo',Course,`Name`,Father_Name,BankName 'Bank',PaymentMode,if(PaymentMode='Cheque' or PaymentMode='DD',CONCAT(DDChequeByBank,' - ',DDChequeByBranch,'( ',DDChequeNo,' )'),'---') 'Cheque',Tution,`Security`,Misc,Amount,if(TransferStatus is NULL,`Status`,TransferStatus) 'Status',ReferenceNo,CONCAT(UPPER(BankName),' - ',UPPER(PaymentMode)) as 'Banks',DDChequeNo as 'Cheques',if(Misc!=0,Remark,'') 'Remark',if(ChallanFor='Academic',CONCAT(LEFT(FeeCategory,3),' - ',IF(FeeType='Partial','Half',FeeType),' - Reg'),'Gen - Full - Reg') as 'NewFeeType',FeeType,FeeCategory 'Seater',DATE_FORMAT(TransferOn,'%m/%d/%Y') 'TRANSON',if(ChallanFor='Academic',IF(FeeType='Partial','Half',FeeType),'Half') 'SendFeeType',Alumni,Extra1,Extra2,Col1 as 'NewSem',HostelId,HostelBookingId,OtherLinkedMode,OtherUniqueNo,OtherSubUniqueNo from payment_transactions  where  ReferenceNo='" + referenceno + "' And (TransferStatus is NULL or TransferStatus ='In-Process') And (`Status`='Pending' or `Status`='In-Process')", "Fee");
            if (dt.Rows.Count <= 0)
            {
                return "Invalid";
            }
            else
            {
                long tryme = 0;
                bool chk = Int64.TryParse(dt.Rows[0]["Student_ID"].ToString(), out tryme);
                if (chk == false)
                {
                    DataTable dt_1 = ExecuteMe.Select("Select Student_ID from gla_student_management.student_master where Mode_GLAU_Rgno='" + dt.Rows[0]["Student_ID"].ToString() + "'", "Fee");
                    if (dt_1.Rows.Count > 0)
                    {
                        dt.Rows[0]["Student_ID"] = dt_1.Rows[0][0].ToString();
                    }
                    else
                    {
                        string sidss = find_and_import(dt.Rows[0]["Student_ID"].ToString(), dt.Rows[0]["SendFeeType"].ToString(), transby);
                        if (sidss == "")
                        {
                            return "Invalid";
                        }
                        else
                        {
                            dt.Rows[0]["Student_ID"] = sidss;
                        }
                    }
                }
            }

            if (isrejected)
            {
                DateTime dt1 = Convert.ToDateTime(processon);
                string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');

                ExecuteMe.DeleteInsertUpdate("update payment_transactions set Status='Aborted',AbortedOn=now(),TransferStatus='Aborted',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + referenceno + "'", "Fee");


                //ForHostelAutoBookingOnly Rejected
                if (dt.Rows[0]["HostelId"].ToString() != "" && dt.Rows[0]["HostelBookingId"].ToString() != "" && dt.Rows[0]["HostelId"].ToString() != "0" && dt.Rows[0]["HostelBookingId"].ToString() != "0")
                {
                    HostelBookingIfOnlinePaid(referenceno, dt.Rows[0]["Session"].ToString(), dt.Rows[0]["HostelId"].ToString(), dt.Rows[0]["HostelBookingId"].ToString(), dt.Rows[0]["Student_ID"].ToString(), "Failed");
                }

                //For External/Other Payments
                if (dt.Rows[0]["OtherLinkedMode"].ToString().ToUpper() != "NO" && dt.Rows[0]["OtherUniqueNo"].ToString().ToUpper() != "" && dt.Rows[0]["OtherUniqueNo"].ToString().ToUpper() != "-1")
                {
                    ManageOtherLinkedMode(referenceno, "Rejected", dt.Rows[0]["OtherLinkedMode"].ToString(), dt.Rows[0]["OtherUniqueNo"].ToString(), dt.Rows[0]["OtherSubUniqueNo"].ToString(), transby, dt.Rows[0]["Amount"].ToString());
                }

                return "Success";
            }
            return "Success";
        }

        public string EntranceSet_Ok(string referenceno, bool inprocess, string processon, string clearon, string transby, string actualprocesson11, string actualclearon11)
        {
            if (inprocess)
            {
                DateTime dt1 = Convert.ToDateTime(processon);
                string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');

                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Fee"].ConnectionString);
                MySqlDataAdapter dan_ = new MySqlDataAdapter("update lms.signup_payment_transactions set Status='In-Process',ProcessedOn=now(),TransferStatus='In-Process',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + referenceno + "'", conLinq);
                DataSet dtn_ = new DataSet();
                dan_.Fill(dtn_);

                return "Success";
            }
            string T1 = processon;
            string T2 = clearon;
            if (T2.Length > 0)
            {
                DateTime dt1 = Convert.ToDateTime(T1);
                string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');
                dt1 = Convert.ToDateTime(T2);
                string clr = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');

                {
                    conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Fee"].ConnectionString);
                    //MySqlDataAdapter dan_ = new MySqlDataAdapter("update payment_transactions set Status='Success',ProcessedOn='" + actualprocesson + "',MaturedOn='" + actualclearon + "',TransferStatus='Transfer',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + TranID + "'", conLinq);
                    MySqlDataAdapter dan_ = new MySqlDataAdapter("update lms.signup_payment_transactions set Status='Success',ProcessedOn=IFNULL(ProcessedOn,now()),MaturedOn=now(),TransferStatus='Transfer',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + referenceno + "'", conLinq);
                    DataSet dtn_ = new DataSet();
                    dan_.Fill(dtn_);
                }
                return "Success";
            }
            else
            {
                if (T1.Length > 0)
                {
                    DateTime dt1 = Convert.ToDateTime(T1);
                    string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');

                    conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Fee"].ConnectionString);
                    MySqlDataAdapter dan_ = new MySqlDataAdapter("update lms.signup_payment_transactions set Status='In-Process',ProcessedOn='" + procs + "',TransferStatus='In-Process',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + referenceno + "'", conLinq);
                    DataSet dtn_ = new DataSet();
                    dan_.Fill(dtn_);
                    return "Success";
                }

            }
            return "Success";
        }

        public string EntranceSet_NOK(string referenceno, bool isrejected, string processon, string clearon, string transby, string actualprocesson1, string actualclearon1)
        {
            if (isrejected)
            {
                DateTime dt1 = Convert.ToDateTime(processon);
                string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');

                conLinq = new MySqlConnection(ConfigurationManager.ConnectionStrings["Fee"].ConnectionString);
                MySqlDataAdapter dan_ = new MySqlDataAdapter("update lms.signup_payment_transactions  set Status='Aborted',AbortedOn=now(),TransferStatus='Aborted',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + referenceno + "'", conLinq);
                DataSet dtn_ = new DataSet();
                dan_.Fill(dtn_);

                return "Success";
            }
            return "Success";
        }

        protected void UpdateHostelSetting(string Hostel, string Course, string Branch, string GenderType, string Year, string PlusOrMinus)
        {
            if (PlusOrMinus == "+")
            {
                ExecuteMe.DeleteInsertUpdate("update (Select A.hname,GroupNo from (Select A.hname,A.GroupNo,MAX(Seat) 'Seat',SUM(occupied) 'Occupied' from hostel.hostelmaster_setting A,(Select DISTINCT hname,GroupNo from hostel.hostelmaster_setting where ((course='" + Course + "' or course='All') And (branch='" + Branch + "' or branch='All') And (`year`='" + Year + "' or `year`='All')) And htype='" + GenderType + "' GROUP BY hname,GroupNo ) B where A.hname=B.hname And A.GroupNo=B.GroupNo And A.hname='" + Hostel + "' GROUP BY A.hname,A.GroupNo HAVING  MAX(Seat)>SUM(occupied)) A ORDER BY A.GroupNo DESC LIMIT 1) A,hostel.hostelmaster_setting B set occupied=occupied" + PlusOrMinus + "1 where A.hname=B.hname And A.GroupNo=B.GroupNo And ((course='" + Course + "' or course='All') And (branch='" + Branch + "' or branch='All') And (`year`='" + Year + "' or `year`='All')) And htype='" + GenderType + "';", "Attendance");
            }
            if (PlusOrMinus == "-")
            {
                ExecuteMe.DeleteInsertUpdate("update (Select DISTINCT id,hname,GroupNo from hostel.hostelmaster_setting where ((course='" + Course + "' or course='All') And (branch='" + Branch + "' or branch='All') And (`year`='" + Year + "' or `year`='All')) And htype='" + GenderType + "' And hname='" + Hostel + "' And occupied>0 ORDER BY GroupNo LIMIT 1) A, hostel.hostelmaster_setting B set occupied=occupied-1 where A.id=B.id;", "Attendance");
            }
        }


        public void HostelBookingIfOnlinePaid(string RefNo, string Sess, string HostelId, string BookingId, string StudentId, string Status)
        {
            DataTable D = ExecuteMe.Select("Select Hid,Id,Univ_Roll,Student_ID,Name,HostCourse,HostBranch,HostYear,HostSem,HostGender,HostGenderType,HostCourseCode,HostSeater,HostSes from hostel.hostelmaster_temp where TransactionRefNo = " + RefNo, "Attendance");
            if (D.Rows.Count > 0)
            {
                string MisError = "";
                bool AnyError = false;

                if (Status == "Failed")
                {
                    MisError = "Mapped Transaction Failed, ";
                    AnyError = true;
                }

                if (D.Rows[0]["Hid"].ToString() != HostelId)
                {
                    MisError = "Hostel Id Mismatch, ";
                    AnyError = true;
                }
                if (D.Rows[0]["Id"].ToString() != BookingId)
                {
                    MisError = MisError + "Booking Id Mismatch, ";
                    AnyError = true;
                }
                if (D.Rows[0]["Student_ID"].ToString() != StudentId)
                {
                    MisError = MisError + "Student Id Mismatch, ";
                    AnyError = true;
                }

                if (AnyError == false)
                {
                    DataTable HS = ExecuteMe.Select("Select `Status`,regno,hname from hostel.hostelmaster where hid = " + HostelId + " And `session`='" + Sess + "'", "Attendance");
                    if (HS.Rows.Count > 0)
                    {
                        if (HS.Rows[0]["Status"].ToString() == "Vacant")
                        {
                            DataTable HSB = ExecuteMe.Select("Select hname,roomno from hostel.hostelmaster where regno = '" + D.Rows[0]["Univ_Roll"].ToString() + "' And `session`='" + Sess + "' And `Status` in ('Booked','Reported')", "Attendance");
                            if (HSB.Rows.Count > 0)
                            {
                                MisError = MisError + "Already Booked Another Room `" + HSB.Rows[0]["hname"].ToString() + " @ " + HSB.Rows[0]["roomno"].ToString() + "` At This Time, ";
                                AnyError = true;
                            }
                            else
                            {
                                //Hostel Seat Limit Check
                                DataTable HostelSetting = ExecuteMe.Select("Select GROUP_CONCAT(DISTINCT CHAR(39),hname,CHAR(39)) 'Hostel',MAX(Seat) 'Seat',MAX(occupied) 'Booked' from (Select A.hname,A.GroupNo,MAX(Seat) 'Seat',SUM(occupied) 'Occupied' from hostel.hostelmaster_setting A,(Select DISTINCT hname,GroupNo from hostel.hostelmaster_setting where ((course='" + D.Rows[0]["HostCourse"].ToString() + "' or course='All') And (branch='" + D.Rows[0]["HostBranch"].ToString() + "' or branch='All') And (`year`='" + D.Rows[0]["HostYear"].ToString() + "' or `year`='All')) And htype='" + D.Rows[0]["HostGenderType"].ToString() + "' GROUP BY hname,GroupNo ) B where A.hname=B.hname And A.GroupNo=B.GroupNo And A.hname='" + HS.Rows[0]["hname"].ToString() + "' GROUP BY A.hname,A.GroupNo HAVING  MAX(Seat)>SUM(occupied)) A ", "Attendance");
                                if (HostelSetting.Rows.Count > 0 && HostelSetting.Rows[0][0].ToString().Length > 0)
                                {
                                    MisError = MisError + "Auto Booking Done";
                                    AnyError = true;
                                    UpdateHostelSetting(HS.Rows[0]["hname"].ToString(), D.Rows[0]["HostCourse"].ToString(), D.Rows[0]["HostBranch"].ToString(), D.Rows[0]["HostGenderType"].ToString(), D.Rows[0]["HostYear"].ToString(), "+");
                                    ExecuteMe.DeleteInsertUpdate("update hostel.hostelmaster set b_date=now(),MyRemarks='Auto Booking Done',BookingPortal='Auto Booking',`Status`='Booked',regno='" + D.Rows[0]["Univ_Roll"].ToString() + "',userid='" + D.Rows[0]["Univ_Roll"].ToString() + "',username='" + D.Rows[0]["Name"].ToString() + "#" + HttpContext.Current.Request.UserHostAddress + "',office='Student' where hid = " + HostelId + " And `session`='" + Sess + "'", "Attendance");
                                    ExecuteMe.DeleteInsertUpdate("update hostel.hostelmaster A, gla_student_management.registrations B set A.barcode=B.MyLibCode,A.district=B.MDistrict,A.univno=B.RNo,A.regno='" + D.Rows[0]["Univ_Roll"].ToString() + "',A.`Name`=B.`Name`,A.fname=B.FatherName,A.studenttype='Old',A.`year`='" + D.Rows[0]["HostYear"].ToString() + "',A.Branch=TRIM(IF(B.Course like '%-%',SUBSTRING_INDEX(B.Course,'-',-1),B.Course)),A.Course=TRIM(IF(B.Course like '%-%',SUBSTRING_INDEX(B.Course,'-',1),B.Course)),A.gender=B.Gender,A.mbnoh=B.MobF,A.mbnos=B.MobS,A.glaregno=B.GLARegNo,A.code=B.MyCourseCode,A.tag=B.Course,A.glaregupdatestatus=1 where A.hid = " + HostelId + " And A.`session`='" + Sess + "' And B.ID=" + StudentId + ";", "Attendance");
                                    ExecuteMe.DeleteInsertUpdate("insert into hostel.hostel_book_cancel (hid,hname, htype, floor, roomno, seatno, roomtype, Status, regno, Name, year, Branch, course, b_date, district, userid, username, office,event_userid,event_username,event_office,event_date,utype,cancel_remark,`session`,MyRemarks,BookingPortal,code,tag) select '0',hname, htype, floor, roomno, seatno, roomtype, Status, regno, Name, year, Branch, course, b_date, district, userid, username, office,'Auto Booking','Auto Booking','Employee',now(),'Employee','Booking From Management Seat Booking in ip " + HttpContext.Current.Request.UserHostAddress + " ',`session`,MyRemarks,BookingPortal,code,tag from hostel.hostelmaster where hid=" + HostelId + ";", "Attendance");


                                    //Fee Update As Per Seater
                                    Export.SetStudentFeeStructure(FeeStructureOperation.Upsert, FeeHead.Hostel, D.Rows[0]["HostSeater"].ToString(), D.Rows[0]["Student_ID"].ToString(), D.Rows[0]["HostSes"].ToString(), D.Rows[0]["HostSem"].ToString());
                                }
                                else
                                {
                                    MisError = MisError + "Seat Limit For Your Course/Year Is Already Finished For Selected Hostel";
                                    AnyError = true;
                                }
                            }
                        }
                        else
                        {
                            MisError = MisError + "Hostel Id Not Vacant (`" + HS.Rows[0]["Status"].ToString() + "` Against `" + HS.Rows[0]["regno"].ToString() + "`) At This Time, ";
                            AnyError = true;
                        }
                    }
                    else
                    {
                        MisError = MisError + "Hostel Id Not Found In Master With Same Session, ";
                        AnyError = true;
                    }
                }

                if (AnyError)
                {
                    ExecuteMe.DeleteInsertUpdate("insert into hostel.hostelmaster_temp_backup Select *,'" + MisError + "',now(),'" + HttpContext.Current.Request.UserHostAddress + "','AutoBooking' from hostel.hostelmaster_temp where TransactionRefNo = " + RefNo, "Attendance");
                    ExecuteMe.DeleteInsertUpdate("delete from hostel.hostelmaster_temp where Id = " + BookingId, "Attendance");
                }
            }
        }

        //For External/Other Payments
        public void ManageOtherLinkedMode(string ReferenceNo, string Status, string OtherLinkedMode, string OtherUniqueNo, string OtherSubUniqueNo, string transby, string Amt)
        {
            if (Status == "Success")
            {
                MySqlCommand mc = new MySqlCommand("OtherFeePaymentHandle", ExecuteMe.MyConnectionString("Fee"));
                mc.CommandTimeout = 12000;
                mc.CommandType = CommandType.StoredProcedure;
                mc.Parameters.AddWithValue("MyType", OtherLinkedMode);
                mc.Parameters.AddWithValue("EmpCode", transby);
                mc.Parameters.AddWithValue("PaidRefNo", ReferenceNo);
                mc.Parameters.AddWithValue("Amt", Amt);
                mc.Parameters.AddWithValue("OthUniqNo", OtherUniqueNo);
                mc.Parameters.AddWithValue("OthUniqSubNo", OtherSubUniqueNo);
                mc.Parameters.AddWithValue("TranStatus", Status);
                MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
                DataSet dtuu1 = new DataSet();
                dauu1.Fill(dtuu1);
            }
        }

        public string transfer_fee_razorpay(string referenceno, bool inprocess, string processon, string clearon, string transby)
        {
            int cnt = 0;
            string datecondition = "";

            DataTable Already = MyConnections.Select("SELECT * from fee_management.fee_stored_transaction where  ReferenceNo is not NULL And ReferenceNo='" + referenceno + "'", "Fee");
            if (Already.Rows.Count > 0)
            {
                return "Invalid";
            }

            DataTable dt = MyConnections.Select("Select '' as 'SNO',ChallanFor,Student_ID,`Session`,IFNULL(File_No,'---') 'FileNo',Course,`Name`,Father_Name,BankName 'Bank',PaymentMode,if(PaymentMode='Cheque' or PaymentMode='DD',CONCAT(DDChequeByBank,' - ',DDChequeByBranch,'( ',DDChequeNo,' )'),'---') 'Cheque',Tution,`Security`,Misc,Amount,if(TransferStatus is NULL,`Status`,TransferStatus) 'Status',ReferenceNo,CONCAT(UPPER(BankName),' - ',UPPER(PaymentMode)) as 'Banks',DDChequeNo as 'Cheques',Remark,if(ChallanFor='Academic',CONCAT(LEFT(FeeCategory,3),' - ',IF(FeeType='Partial','Half',FeeType),' - Reg'),'Gen - Full - Reg') as 'NewFeeType',FeeType,FeeCategory 'Seater',DATE_FORMAT(TransferOn,'%m/%d/%Y') 'TRANSON',if(ChallanFor='Academic',IF(FeeType='Partial','Half',FeeType),'Half') 'SendFeeType',Alumni,Extra1,Extra2,Col1 as 'NewSem',ReferColumn,HostelId,HostelBookingId,OtherLinkedMode,OtherUniqueNo,OtherSubUniqueNo,OtherUniqueNoText from payment_transactions  where  ReferenceNo='" + referenceno + "' And (TransferStatus is NULL or TransferStatus ='In-Process' OR TransferStatus='Aborted') And (`Status`='Pending' or `Status`='In-Process' OR `Status`='Aborted') and TransactionStatus='captured'", "Fee");
            if (dt.Rows.Count <= 0)
            {
                return "Invalid";
            }
            else
            {
                long tryme = 0;
                bool chk = Int64.TryParse(dt.Rows[0]["Student_ID"].ToString(), out tryme);
                if (chk == false)
                {
                    DataTable dt_1 = MyConnections.Select("Select Student_ID from gla_student_management.student_master where Mode_GLAU_Rgno='" + dt.Rows[0]["Student_ID"].ToString() + "'", "Fee");
                    if (dt_1.Rows.Count > 0)
                    {
                        dt.Rows[0]["Student_ID"] = dt_1.Rows[0][0].ToString();
                    }
                    else
                    {
                        string sidss = find_and_import(dt.Rows[0]["Student_ID"].ToString(), dt.Rows[0]["SendFeeType"].ToString(), transby);
                        if (sidss == "")
                        {
                            return "Invalid";
                        }
                        else
                        {
                            dt.Rows[0]["Student_ID"] = sidss;
                        }
                    }
                }
            }

            if (inprocess)
            {
                DateTime dt1 = Convert.ToDateTime(processon);
                string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');
                MyConnections.DeleteInsertUpdate("update payment_transactions set Status='In-Process',ProcessedOn='" + procs + "',TransferStatus='In-Process',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + referenceno + "'", "Fee");
                return "Success";
            }

            {
                DateTime dt1 = Convert.ToDateTime(clearon);
                datecondition = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');
            }
            {
                {
                    string TranID = dt.Rows[0]["ReferenceNo"].ToString();
                    string SID = dt.Rows[0]["Student_ID"].ToString();
                    string Banks = dt.Rows[0]["Banks"].ToString();
                    string Cheques = dt.Rows[0]["Cheques"].ToString();
                    string Remarks = dt.Rows[0]["Remark"].ToString();
                    string FeeType = dt.Rows[0]["FeeType"].ToString();
                    string NewFeeType = dt.Rows[0]["NewFeeType"].ToString();
                    string FeeCateogry = dt.Rows[0]["Seater"].ToString();
                    string Sess = dt.Rows[0]["Session"].ToString();
                    string ChallanFor = dt.Rows[0]["ChallanFor"].ToString();
                    string Tut = dt.Rows[0]["Tution"].ToString();
                    string Secur = dt.Rows[0]["Security"].ToString();
                    string Mis = dt.Rows[0]["Misc"].ToString();
                    string Tot = dt.Rows[0]["Amount"].ToString();

                    string Alumni = dt.Rows[0]["Alumni"].ToString();
                    string Extra1 = dt.Rows[0]["Extra1"].ToString();
                    string Extra2 = dt.Rows[0]["Extra2"].ToString();

                    string T1 = processon;
                    string T2 = clearon;
                    if (T2.Length > 0)
                    {
                        string addon = "";
                        if (ChallanFor == "Academic")
                        {
                            if (dt.Rows[0]["ReferColumn"].ToString().Length <= 0)
                            {
                                addon = "Type=CAST(REPLACE(Type,MID(Type,7,4),'" + FeeType + "') as CHAR),";
                            }
                            else
                            {
                                addon = "Type=Type,";
                            }
                        }
                        else
                        {
                            addon = "Type=CAST(REPLACE(Type,MID(Type,7,4),'Full') as CHAR),";
                        }

                        DateTime dt1 = Convert.ToDateTime(T1);
                        string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');
                        dt1 = Convert.ToDateTime(T2);
                        string clr = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');

                        {
                            //Chec Existing Structure
                            DataTable dt11_org = MyConnections.Select("Select *,DATE_FORMAT(Paid_On,'%m/%d/%Y') as 'PaidOn' from fee_management.fee_stored Where Student_ID='" + SID + "' And Session='" + Sess + "' And FeeOf='" + ChallanFor + "'", "Fee");

                            if (dt11_org.Rows.Count > 0)
                            {
                                if (ChallanFor != "Exam")
                                {
                                    string rmk = "";
                                    if ((ChallanFor == "Bus" || ChallanFor == "Hostel") && (dt11_org.Rows[0]["Remarks"].ToString().Trim() == "" || dt11_org.Rows[0]["Remarks"].ToString().Trim() == "No"))
                                        rmk = ",Remarks='" + FeeCateogry + "'";

                                    //Update Existing Structure
                                    MyConnections.DeleteInsertUpdate("update fee_management.fee_stored set " + addon + "Paid=Paid+" + Tut + ",Security=Security+" + Secur + ",Miss=Miss+" + Mis + ",Alumni=Alumni+" + Alumni + ",Extra1=Extra1+" + Extra1 + ",Extra2=Extra2+" + Extra2 + ",Extra1R=Extra1R+" + (ChallanFor != "Academic" ? Extra1 : "0") + ",Extra2R=Extra2R+" + (ChallanFor != "Academic" ? Extra2 : "0") + ",Stored_On=now(),Stored_By='" + transby + "'" + rmk + " Where Student_ID='" + SID + "' And Session='" + Sess + "' And FeeOf='" + ChallanFor + "'", "Fee");
                                }
                                else
                                {
                                    string rmk = "";
                                    if ((ChallanFor == "Bus" || ChallanFor == "Hostel") && (dt11_org.Rows[0]["Remarks"].ToString().Trim() == "" || dt11_org.Rows[0]["Remarks"].ToString().Trim() == "No"))
                                        rmk = ",Remarks='" + FeeCateogry + "'";

                                    string qq = "update fee_management.fee_stored set " + addon + "Full=Full+" + Tut + ",Paid=Paid+" + Tut + ",Security=Security+" + Secur + ",Miss=Miss+" + Mis + ",Alumni=Alumni+" + Alumni + ",Extra1=Extra1+" + Extra1 + ",Extra2=Extra2+" + Extra2 + ",Extra1R=Extra1R+" + (ChallanFor != "Academic" ? Extra1 : "0") + ",Extra2R=Extra2R+" + (ChallanFor != "Academic" ? Extra2 : "0") + ",Stored_On=now(),Stored_By='" + transby + "'" + rmk + " Where Student_ID='" + SID + "' And Session='" + Sess + "' And FeeOf='" + ChallanFor + "'";
                                    if (Mis == Tot) qq = "update fee_management.fee_stored set " + addon + "Paid=Paid+" + Tut + ",Security=Security+" + Secur + ",Miss=Miss+" + Mis + ",Alumni=Alumni+" + Alumni + ",Extra1=Extra1+" + Extra1 + ",Extra2=Extra2+" + Extra2 + ",Extra1R=Extra1R+" + (ChallanFor != "Academic" ? Extra1 : "0") + ",Extra2R=Extra2R+" + (ChallanFor != "Academic" ? Extra2 : "0") + ",Stored_On=now(),Stored_By='" + transby + "'" + rmk + " Where Student_ID='" + SID + "' And Session='" + Sess + "' And FeeOf='" + ChallanFor + "'";

                                    //Update Existing Structure With Fee Increase In Exam
                                    MyConnections.DeleteInsertUpdate(qq, "Fee");
                                }
                            }
                            else
                            {
                                //Get Semester
                                DataTable dt11_org1 = MyConnections.Select("Select * from gla_student_management.student_semester where Student_ID='" + SID + "' ", "Attendance");

                                //If Passout/LT/Exam Challan
                                if (dt11_org1.Rows[0]["Semester"].ToString() == "PO" || dt11_org1.Rows[0]["Status"].ToString() == "LT" || ChallanFor == "Exam")
                                {
                                    MyConnections.DeleteInsertUpdate("insert into fee_management.fee_stored (Student_ID,Session,FeeOf,Type,Full,Half,FeeSemester,SecurityAmount,ExtraRequired,CarryForward,BroughtDown,Paid,Rebate,Paid_On,Remarks,Stored_On,Stored_By,Security,Miss,Col3,Exam,Excess,Alumni,Extra1,Extra2,AlumniR,Extra1R,Extra2R) values ('" + SID + "','" + Sess + "','" + ChallanFor + "','Gen - Full - Reg'," + (Convert.ToInt32(Tot) - Convert.ToInt32(Mis)) + ",0,'" + dt11_org1.Rows[0]["Semester"].ToString() + "',0,0,0,0," + Tut + ",NULL,'" + clr + "','" + Remarks + "',now(),'" + transby + "'," + Secur + "," + Mis + ",NULL,0,0," + Alumni + "," + Extra1 + "," + Extra2 + "," + Alumni + "," + Extra1 + "," + Extra2 + ")", "Fee");
                                }
                                else
                                {
                                    int ful = 0, half = 0, sec = 0, ext = 0, alu = 0, ex1 = 0, ex2 = 0;
                                    string myremarks = "";

                                    Export.FeeStructure F = null;

                                    if (ChallanFor == "Bus" || ChallanFor == "Hostel")
                                    {
                                        myremarks = FeeCateogry;
                                    }

                                    switch (ChallanFor)
                                    {
                                        case "Academic":
                                            F = Export.GetAcademicFeeStructureForGivenSem(SID, Sess, dt11_org1.Rows[0]["Semester"].ToString());
                                            break;

                                        case "Hostel":
                                            F = Export.GetHostelSeaterBasedFeeForGivenSem(SID, Sess, myremarks, dt.Rows[0]["NewSem"].ToString());
                                            break;

                                        case "Mess":
                                            F = Export.GetMessFeeStructureForGivenSem(SID, Sess, dt11_org1.Rows[0]["Semester"].ToString());
                                            break;

                                        case "Bus":
                                            F = Export.GetBusFeeStructureForGivenSem(SID, Sess, myremarks, dt11_org1.Rows[0]["Semester"].ToString());
                                            break;
                                    }

                                    if (F != null)
                                    {
                                        ful = Convert.ToInt32(F.Full);
                                        half = Convert.ToInt32(F.Half);
                                        sec = Convert.ToInt32(F.SecurityAmount);
                                        ext = Convert.ToInt32(F.PartPayment);
                                        alu = Convert.ToInt32(F.AlumniR);
                                        ex1 = Convert.ToInt32(F.Extra1R);
                                        ex2 = Convert.ToInt32(F.Extra2R);
                                    }

                                    //Add Extra Fine/Summer Fee If Paid
                                    if (ChallanFor != "Academic")
                                    {
                                        ex1 = ex1 + Convert.ToInt32(Extra1);
                                        ex2 = ex2 + Convert.ToInt32(Extra2);
                                    }

                                    //Store Fee Structure
                                    MyConnections.DeleteInsertUpdate("insert into fee_management.fee_stored (Student_ID,Session,FeeOf,Type,Full,Half,FeeSemester,SecurityAmount,ExtraRequired,CarryForward,BroughtDown,Paid,Rebate,Paid_On,Remarks,Stored_On,Stored_By,Security,Miss,Col3,Exam,Excess,Alumni,Extra1,Extra2,AlumniR,Extra1R,Extra2R) values ('" + SID + "','" + Sess + "','" + ChallanFor + "','" + NewFeeType + "'," + ful + "," + half + ",'" + dt11_org1.Rows[0]["Semester"].ToString() + "'," + sec + "," + ext + ",0,0," + Tut + ",NULL,'" + clr + "','" + myremarks + "',now(),'" + transby + "'," + Secur + "," + Mis + ",NULL,0,0," + Alumni + "," + Extra1 + "," + Extra2 + "," + alu + "," + ex1 + "," + ex2 + ")", "Fee");
                                }
                            }

                            //Store Transaction
                            MyConnections.DeleteInsertUpdate("insert into fee_stored_transaction (Student_ID,Session,FeeOf,Amount,Paid_On,Stored_On,Stored_By,Seq,Col2,Col3,Tution,Security,Exam,Excess,Misc,Remark,ReferenceNo,Alumni,Extra1,Extra2) values ('" + SID + "','" + dt.Rows[0]["Session"].ToString() + "','" + dt.Rows[0]["ChallanFor"].ToString() + "','" + dt.Rows[0]["Amount"].ToString() + "','" + clr + "',now(),'" + transby + "',(Select A.Seq from (Select IFNULL(max(seq)+1,1) 'Seq' from fee_stored_transaction where Paid_On='" + clr + "') A),'" + Banks + "','" + Cheques + "','" + dt.Rows[0]["Tution"].ToString() + "','" + dt.Rows[0]["Security"].ToString() + "',0,0,'" + dt.Rows[0]["Misc"].ToString() + "','" + Remarks + "','" + TranID + "','" + Alumni + "','" + Extra1 + "','" + Extra2 + "')", "Fee");

                            //Update UniqueGroupNoText
                            if (dt.Rows[0]["OtherLinkedMode"].ToString() == "Unique Grouping")
                            {
                                MyConnections.DeleteInsertUpdate("update fee_stored set AdditionalHead='" + dt.Rows[0]["OtherUniqueNoText"].ToString() + "',AnyGroupNo='" + dt.Rows[0]["OtherUniqueNo"].ToString() + "' where Student_ID='" + SID + "' And FeeOf='" + dt.Rows[0]["ChallanFor"].ToString() + "' And `Session`='" + dt.Rows[0]["Session"].ToString() + "'", "Fee");
                            }

                            //Update Transaction Status
                            MyConnections.DeleteInsertUpdate("update payment_transactions set Status='Success',ProcessedOn=IFNULL(ProcessedOn,'" + procs + "'),MaturedOn='" + clr + "',TransferStatus='Transfer',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + TranID + "'", "Fee");

                            //ForHostelAutoBookingOnly
                            if (dt.Rows[0]["HostelId"].ToString() != "" && dt.Rows[0]["HostelBookingId"].ToString() != "" && dt.Rows[0]["HostelId"].ToString() != "0" && dt.Rows[0]["HostelBookingId"].ToString() != "0")
                            {
                                HostelBookingIfOnlinePaid(referenceno, dt.Rows[0]["Session"].ToString(), dt.Rows[0]["HostelId"].ToString(), dt.Rows[0]["HostelBookingId"].ToString(), dt.Rows[0]["Student_ID"].ToString(), "Success");
                            }

                            //For External/Other Payments
                            if (dt.Rows[0]["OtherLinkedMode"].ToString().ToUpper() != "NO" && dt.Rows[0]["OtherUniqueNo"].ToString().ToUpper() != "" && dt.Rows[0]["OtherUniqueNo"].ToString().ToUpper() != "-1")
                            {
                                ManageOtherLinkedMode(referenceno, "Success", dt.Rows[0]["OtherLinkedMode"].ToString(), dt.Rows[0]["OtherUniqueNo"].ToString(), dt.Rows[0]["OtherSubUniqueNo"].ToString(), transby, dt.Rows[0]["Amount"].ToString());
                            }
                        }

                        cnt++;
                    }
                    else
                    {
                        //If Only In-Process
                        if (T1.Length > 0)
                        {
                            DateTime dt1 = Convert.ToDateTime(T1);
                            string procs = dt1.Year.ToString() + "-" + dt1.Month.ToString().PadLeft(2, '0') + "-" + dt1.Day.ToString().PadLeft(2, '0');
                            MyConnections.DeleteInsertUpdate("update payment_transactions set Status='In-Process',ProcessedOn='" + procs + "',TransferStatus='In-Process',TransferOn=now(),TransferBy='" + transby + "' where ReferenceNo ='" + TranID + "'", "Fee");
                            DataSet dtn_ = new DataSet();
                        }
                    }
                }
            }

            return "Success";
        }
    }
}