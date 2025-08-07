using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace StudentPortalMaterial.MyClass
{
    internal class RazorPayHDFC
    {
        private const string ThisBankName = "HDFCRO";
        string[] PayModeText = { "Credit Card", "Debit Card", "Net Banking", "UPI", "Cash" };
        string[] PayModeCode = { "card", "card", "netbanking", "upi", "cash" };
        public RazorPayHDFC()
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                   | SecurityProtocolType.Tls11
                   | SecurityProtocolType.Tls12
                   | SecurityProtocolType.Ssl3;
        }

        public string GetUrl(string UrlType)
        {
            DataTable dt = MyConnections.Select("SELECT Site FROM gla_student_management.siteurls WHERE Tag='" + ThisBankName + " " + UrlType + "' AND Type='HDFCRO';", "Attendance");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else
            {
                return string.Empty;
            }
        }
        public bool GetRazorKeys(string AccountType, out string KeyId, out string SecretKey, out string MarchentId)
        {
            KeyId = "";
            SecretKey = "";
            MarchentId = "";
            bool Found = false;
            string PaymentGroupNo = "";
            if (AccountType.Contains("$"))
            {
                AccountType = AccountType.Split('$')[0];
                PaymentGroupNo = AccountType.Split('$')[1];
            }

            DataTable D = Export.GetEligibleBanks(0, additionalCondition: "AccountType = '" + AccountType + "' And BankName = '" + ThisBankName + "'" + (PaymentGroupNo != "" ? " And PaymentGroupNo = " + PaymentGroupNo : ""), onlyActive: false);

            if (D.Rows.Count > 0)
            {
                string[] DR = D.Rows[0]["AccountNo"].ToString().Split(',');
                if (DR.Length == 3)
                {
                    KeyId = DR[0];
                    SecretKey = DR[1];
                    MarchentId = DR[2];
                    Found = true;
                }
            }
            return Found;
        }

        public bool GetInitialUrls(out string Reply, out string Init, out string CheckUrl, out string ModeParameter)
        {
            Reply = "";
            Init = "";
            CheckUrl = "";
            ModeParameter = "";
            bool Found = false;
            DataTable D = MyConnections.Select("Select Tag,Site,HomePage from gla_student_management.siteurls where Type='" + ThisBankName + "'", "Attendance");
            if (D.Rows.Count > 0)
            {
                DataRow[] DR = D.Select("Tag='" + ThisBankName + " Transaction Status'");
                if (DR.Length > 0)
                {
                    CheckUrl = DR[0]["Site"].ToString();
                }
                DR = D.Select("Tag='" + ThisBankName + " Init'");
                if (DR.Length > 0)
                {
                    Init = DR[0]["Site"].ToString();
                }
                DR = D.Select("Tag='" + ThisBankName + " Response'");
                if (DR.Length > 0)
                {
                    Reply = DR[0]["Site"].ToString();
                    ModeParameter = DR[0]["HomePage"].ToString();
                }
                Found = true;
            }
            return Found;
        }

        public Dictionary<string, bool> GetPaymentAllowedFor(string feeOff)
        {
            Dictionary<string, bool> paymentAllowed = new Dictionary<string, bool>();
            paymentAllowed.Add("emi", false);
            paymentAllowed.Add("wallet", false);
            DataTable dtAllowPaymentFor = MyConnections.Select("SELECT Cash,DD,Cheque,DC,CC,UPI,NB FROM `client_codes` WHERE BankName='" + ThisBankName + "' AND AccountType='" + feeOff + "' and `Status`='Active';", "Fee");
            if (dtAllowPaymentFor.Rows.Count > 0)
            {
                paymentAllowed.Add("netbanking", Convert.ToInt16(dtAllowPaymentFor.Rows[0]["NB"].ToString()) == 1 ? true : false);
                paymentAllowed.Add("card", Convert.ToInt16(dtAllowPaymentFor.Rows[0]["DC"].ToString()) == 1 ? true : false);
                paymentAllowed.Add("upi", Convert.ToInt16(dtAllowPaymentFor.Rows[0]["UPI"].ToString()) == 1 ? true : false);
                paymentAllowed.Add("cash", Convert.ToInt16(dtAllowPaymentFor.Rows[0]["Cash"].ToString()) == 1 ? true : false);
            }
            else
            {
                paymentAllowed.Add("netbanking", false);
                paymentAllowed.Add("card", false);
                paymentAllowed.Add("upi", false);
                paymentAllowed.Add("cash", false);
            }
            return paymentAllowed;
        }
        public Dictionary<string, bool> GetLivePaymentMethod(string feeOff, string paymentMethod)
        {
            Dictionary<string, bool> keyValuePairs = GetPaymentAllowedFor(feeOff);
            Dictionary<string, bool> method = new Dictionary<string, bool>();
            string pMethod = PayModeCode[Array.IndexOf(PayModeText, paymentMethod)];
            var myKey = keyValuePairs.FirstOrDefault(x => x.Key == pMethod).Value;

            foreach (var item in keyValuePairs)
            {
                string key = ""; bool mode = false;
                if (item.Key == pMethod && item.Value == true)
                {
                    mode = true;
                }
                else
                {
                    mode = false;
                }
                method.Add(item.Key, mode);
            }
            return method;
        }
        public Dictionary<string, string> GetNotes(string refrenceNo, string studentId, string feeOf, string type)
        {
            Dictionary<string, string> notes = new Dictionary<string, string>();
            notes.Add("RefernceNo", refrenceNo);
            notes.Add("StudentId", studentId);
            notes.Add("FeeOff", feeOf);
            notes.Add("Type", type);
            return notes;
        }
        public Dictionary<string, string> GetPrefills(string glaRegNo)
        {
            DataTable dt = MyConnections.Select("SELECT Student_FName,IF(LENGTH(Sub_Category)>0,Sub_Category,'NA') 'Email',Corr_Mob_Student FROM gla_student_management.student_master WHERE Student_ID='" + glaRegNo + "'", "Attendance");
            Dictionary<string, string> prefills = new Dictionary<string, string>();
            if (dt.Rows.Count > 0)
            {
                prefills.Add("name", dt.Rows[0]["Student_FName"].ToString());
                prefills.Add("contact", dt.Rows[0]["Corr_Mob_Student"].ToString());
                prefills.Add("email", dt.Rows[0]["Email"].ToString());
            }
            else
            {
                dt = MyConnections.Select("SELECT Student_FName,Email,Corr_Mob_Student FROM lms.signup_student_master_temp WHERE Mode_GLAU_Rgno='" + glaRegNo + "'", "Attendance");
                if (dt.Rows.Count > 0)
                {
                    prefills.Add("name", dt.Rows[0]["Student_FName"].ToString());
                    prefills.Add("contact", dt.Rows[0]["Corr_Mob_Student"].ToString());
                    prefills.Add("email", dt.Rows[0]["Email"].ToString());
                }
            }
            return prefills;
        }

        public string CreateOrder2(string referenceNo, string feeOff, int amount, string PayMode, Dictionary<string, string> note)
        {
            //try
            //{
            int paymentCapture = 1;
            string _key = string.Empty; string _secret = string.Empty; string _marchentId = string.Empty;
            bool found = GetRazorKeys(feeOff, out _key, out _secret, out _marchentId);
            if (found)
            {

                RazorpayClient client = new RazorpayClient(_key, _secret);
                Dictionary<string, object> options = new Dictionary<string, object>();
                options.Add("amount", amount * 100);
                options.Add("currency", "INR");
                options.Add("payment_capture", paymentCapture);
                options.Add("notes", note);

                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                System.Net.ServicePointManager.Expect100Continue = false;

                Order orderResponse = client.Order.Create(options);
                var orderId = orderResponse.Attributes["id"].ToString();


                return orderId;
            }
            else
            {
                //Handle if bank details not found
                return string.Empty;
            }
            //}
            //catch (Exception ex)
            //{
            //    throw;
            //}
        }

        public string GetHash(string text, string key)
        {
            using (var hmacsha256 = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
            {
                var hash = hmacsha256.ComputeHash(Encoding.UTF8.GetBytes(text));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public bool UpdateRAZORPAYTransaction(string RefNo, string Status, string Code, string Amt, DateTime ProcessOn, DateTime SuccessOn, string AnyRemark, string BankReferenceId, string OrderId, bool IsEntrance, string paymentMethod, string rrn, string transId)
        {
            AnyRemark = (AnyRemark == null ? "" : AnyRemark.Replace("'", "`"));
            if (IsEntrance == false)
            {
                DataTable D = MyConnections.Select("Select * from payment_transactions where Amount='" + Amt + "' And ReferenceNo=" + RefNo, "Fee");
                if (D.Rows.Count > 0 && (D.Rows[0]["Status"].ToString() == "Pending" || D.Rows[0]["Status"].ToString() == "Aborted") && Code == "captured")
                {
                    if (BankReferenceId != null && BankReferenceId != "NA" && BankReferenceId != "Not Generated")
                    {
                        DataTable R = MyConnections.Select("Select * from fee_management.payment_transactions where ReferenceNo!=" + RefNo + " And TransactionID is not NULL And TransactionID='" + BankReferenceId + "'", "Fee");
                        if (R.Rows.Count > 0)
                        {
                            return false;
                        }
                    }

                    MyConnections.DeleteInsertUpdate("update payment_transactions set TransactionID='" + BankReferenceId + "',MyRemarks='" + AnyRemark + "',TransactionStatus='" + Code + "',PaymentMode='" + paymentMethod + "',TransactionServiceTax='" + rrn + "',TransactionProcessingFee='" + transId + "' where ReferenceNo=" + RefNo, "Fee");
                    if (Status == "Success" && Code == "captured")
                    {
                        (new TransferMe()).transfer_fee_razorpay(RefNo, false, ProcessOn.ToString("MM/dd/yyyy HH:mm:ss"), SuccessOn.ToString("MM/dd/yyyy HH:mm:ss"), "GLAMS#AutomaticSystem");
                        return true;
                    }
                    //if (Status == "Aborted")
                    //{
                    //    (new TransferMe()).rejected_fee(RefNo, true, ProcessOn.ToString("MM/dd/yyyy HH:mm:ss"), SuccessOn.ToString("MM/dd/yyyy HH:mm:ss"), "GLAMS#AutomaticSystem");
                    //    return true;
                    //}
                }
                else
                {
                    if (D.Rows.Count > 0 && D.Rows[0]["Status"].ToString() == "In-Process")
                    {
                        MyConnections.DeleteInsertUpdate("update payment_transactions set MyRemarks='" + AnyRemark + "',TransactionStatus='" + Code + "',TransactionID='" + BankReferenceId + "',PaymentMode='" + paymentMethod + "',TransactionServiceTax='" + rrn + "',TransactionProcessingFee='" + transId + "' where ReferenceNo=" + RefNo, "Fee");
                        if (Status == "Success")
                        {
                            (new TransferMe()).transfer_fee_razorpay(RefNo, false, ProcessOn.ToString("MM/dd/yyyy HH:mm:ss"), SuccessOn.ToString("MM/dd/yyyy HH:mm:ss"), "GLAMS#AutomaticSystem");
                        }
                        //if (Status == "Aborted")
                        //{
                        //    (new TransferMe()).rejected_fee(RefNo, true, ProcessOn.ToString("MM/dd/yyyy HH:mm:ss"), SuccessOn.ToString("MM/dd/yyyy HH:mm:ss"), "GLAMS#AutomaticSystem");
                        //}
                    }
                }
            }
            else
            {
                DataTable D = MyConnections.Select("Select * from signup_payment_transactions where ReferenceNo=" + RefNo, "LMS");
                if (D.Rows.Count > 0 && (D.Rows[0]["Status"].ToString() == "Pending" || D.Rows[0]["Status"].ToString() == "Aborted"))
                {
                    if (Status == "Success" && Code == "captured")
                    {
                        MyConnections.DeleteInsertUpdate("update signup_payment_transactions set MyRemarks='" + AnyRemark + "',TransactionStatus='" + Code + "',TransactionID='" + BankReferenceId + "',Status='" + Status + "',ProcessedOn='" + ProcessOn.ToString("yyyy-MM-dd HH:mm:dd") + "',MaturedOn='" + SuccessOn.ToString("yyyy-MM-dd HH:mm:dd") + "',TransactionServiceTax='" + rrn + "',TransactionProcessingFee='" + transId + "' where ReferenceNo=" + RefNo, "LMS");
                    }
                    if (Status == "Aborted")
                    {
                        MyConnections.DeleteInsertUpdate("update signup_payment_transactions set MyRemarks='" + AnyRemark + "',TransactionStatus='" + Code + "',TransactionID='" + BankReferenceId + "',Status='" + Status + "',AbortedOn='" + SuccessOn.ToString("yyyy-MM-dd HH:mm:dd") + "' where ReferenceNo=" + RefNo, "LMS");
                    }
                }
                else
                {
                    if (D.Rows.Count > 0 && D.Rows[0]["Status"].ToString() == "In-Process")
                    {
                        if (Status == "Success")
                        {
                            MyConnections.DeleteInsertUpdate("update signup_payment_transactions set MyRemarks='" + AnyRemark + "',TransactionStatus='" + Code + "',TransactionID='" + BankReferenceId + "',Status='" + Status + "',ProcessedOn='" + ProcessOn.ToString("yyyy-MM-dd HH:mm:dd") + "',MaturedOn='" + SuccessOn.ToString("yyyy-MM-dd HH:mm:dd") + "',TransactionServiceTax='" + rrn + "',TransactionProcessingFee='" + transId + "' where ReferenceNo=" + RefNo, "LMS");
                        }
                        if (Status == "Aborted")
                        {
                            MyConnections.DeleteInsertUpdate("update signup_payment_transactions set MyRemarks='" + AnyRemark + "',TransactionStatus='" + Code + "',TransactionID='" + BankReferenceId + "',Status='" + Status + "',AbortedOn='" + SuccessOn.ToString("yyyy-MM-dd HH:mm:dd") + "' where ReferenceNo=" + RefNo, "LMS");
                        }
                    }
                }
            }
            return false;
        }

        public void CheckTransactionStatus(string key, string secretKey, string referenceNo, string amount, bool timeout, string orderId, string paymentId, out string Log)
        {
            Log = "";
            Razorpay.Api.RazorpayClient client = new Razorpay.Api.RazorpayClient(key, secretKey);

            Razorpay.Api.Payment payment = client.Payment.Fetch(paymentId);

            DateTime UpdDate = DateTime.Now;
            string refno = (string)payment.Attributes["notes"]["RefernceNo"];

            //var generated_signature = GetHash(orderId + "|" + paymentId, secretKey);

            string paymentMethod = string.Empty; ; string _rrn = string.Empty; string _trnsId = string.Empty;
            switch ((string)payment.Attributes["method"])
            {
                case "card":
                    paymentMethod = "Card";
                    break;
                case "netbanking":
                    paymentMethod = "Net Banking";
                    break;
                case "upi":
                    paymentMethod = "UPI";
                    break;
                default:
                    paymentMethod = (string)payment.Attributes["method"];
                    break;
            }

            if ((bool)payment.Attributes["captured"] && (string)payment.Attributes["error_description"] == null && (string)payment.Attributes["id"] != null)
            {
                if (paymentMethod == "Net Banking")
                {
                    _trnsId = (string)payment.Attributes["acquirer_data"]["bank_transaction_id"];
                }
                if (paymentMethod == "UPI")
                {
                    _rrn = (string)payment.Attributes["acquirer_data"]["rrn"];
                    _trnsId = (string)payment.Attributes["acquirer_data"]["upi_transaction_id"];
                }
                if (paymentMethod == "Card")
                {
                    _rrn = (string)payment.Attributes["acquirer_data"]["rrn"];
                }

                UpdateRAZORPAYTransaction((string)payment.Attributes["notes"]["RefernceNo"], "Success", (string)payment.Attributes["status"], ((int)payment.Attributes["amount"] / 100).ToString().Replace(".00", ""), UpdDate, UpdDate, (string)payment.Attributes["error_description"], (string)payment.Attributes["id"], (string)payment.Attributes["order_id"], (refno.StartsWith("99") ? true : false), paymentMethod, _rrn, _trnsId);
            }
            else
            {
                string errorMessage = string.Empty;
                if ((string)payment.Attributes["error_description"] != null)
                {
                    errorMessage = (string)payment.Attributes["error_description"];
                }
                if (referenceNo.StartsWith("99"))
                {
                    MyConnections.DeleteInsertUpdate("update signup_payment_transactions set MyRemarks='" + errorMessage.Replace("'", "") + "',TransactionStatus='failed',Status='Aborted' where ReferenceNo=" + referenceNo, "LMS");
                }
                else
                {
                    MyConnections.DeleteInsertUpdate("update payment_transactions set MyRemarks='" + errorMessage.Replace("'", "") + "',TransactionStatus='failed',Status='Aborted' where ReferenceNo=" + referenceNo, "Fee");
                }
            }
            //else
            //{
            //    UpdateRAZORPAYTransaction((string)payment.Attributes["notes"]["RefernceNo"], "Aborted", (string)payment.Attributes["status"], ((int)payment.Attributes["amount"] / 100).ToString().Replace(".00", ""), UpdDate, UpdDate, (string)payment.Attributes["error_description"], (string)payment.Attributes["id"], (string)payment.Attributes["order_id"], (refno.StartsWith("99") ? true : false), paymentMethod,_rrn,_trnsId);
            //}
        }

        public string SetPaymentId(string key, string secretKey, string orderId, string referenceNo)
        {
            string paymentId = "";
            try
            {
                RazorpayClient client = new RazorpayClient(key, secretKey);
                List<Payment> order = client.Order.Fetch(orderId).Payments();
                if (order != null && order.Count > 0 && order[0].Attributes["id"] != null && order[0].Attributes["id"].ToString() != "")
                {
                    paymentId = order[0].Attributes["id"].ToString();
                    if (referenceNo.StartsWith("99"))
                    {
                        MyConnections.DeleteInsertUpdate("update signup_payment_transactions set TransactionServiceTax='" + paymentId + "' where ReferenceNo=" + referenceNo, "LMS");
                    }
                    else
                    {
                        MyConnections.DeleteInsertUpdate("update payment_transactions set Col2='" + paymentId + "',TransactionID='" + paymentId + "' where ReferenceNo=" + referenceNo, "Fee");
                    }
                }
                else
                {
                    if (referenceNo.StartsWith("99"))
                    {
                        MyConnections.DeleteInsertUpdate("update signup_payment_transactions set MyRemarks='No record fetch from API',TransactionStatus='failed',TransactionID='',Status='Aborted' where ReferenceNo=" + referenceNo, "LMS");
                    }
                    else
                    {
                        MyConnections.DeleteInsertUpdate("update payment_transactions set Col2='',MyRemarks='No record fetch from API',TransactionStatus='failed',TransactionID='' where ReferenceNo=" + referenceNo, "Fee");
                    }
                }
            }
            catch (Exception ex)
            {
                if (referenceNo.StartsWith("99"))
                {
                    MyConnections.DeleteInsertUpdate("update signup_payment_transactions set MyRemarks='No record fetch from API',TransactionStatus='failed',TransactionID='',Status='Aborted' where ReferenceNo=" + referenceNo, "LMS");
                }
                else
                {
                    MyConnections.DeleteInsertUpdate("update payment_transactions set Col2='',MyRemarks='No record fetch from API',TransactionStatus='failed',TransactionID='' where ReferenceNo=" + referenceNo, "Fee");
                }

                string filePath = @"C:\\BankResponseErrors.txt";
                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine("HDFCRO Message :" + ex.Message + "<br/>" + Environment.NewLine + "StackTrace :" + ex.StackTrace + " / Error Log : " +
                       "" + Environment.NewLine + "Date :" + DateTime.Now.ToString());
                    writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                }
            }
            return paymentId;
        }

        public void ProcessHDFCRO(string referenceNo)
        {
            try
            {
                //RazorPayHDFC Obj = new RazorPayHDFC();

                DataTable dtn_ = ExecuteMe.Select("(Select Amount,ReferenceNo,ServiceNo,DATE_FORMAT(DoneOn,'%d %b, %y') 'DoneOn',DATE_FORMAT(DDChequeDate,'%d %b, %y') 'DDDate',DATE_FORMAT(MaturedOn,'%m/%d/%Y') 'MaturedOnSend',DATE_FORMAT(ProcessedOn,'%m/%d/%Y') 'ProcessedOnSend',if(PaymentMode in ('Net Banking','Credit Card','Debit Card','UPI'),'On','Off') 'PayMode',DATE_FORMAT(DoneOn,'%d-%m-%Y') 'TDate',IF(Col3>= DATE_ADD(now(),INTERVAL -15 MINUTE),'Y','N') 'IsToday',DATE_FORMAT(Col3,'%m/%d/%Y %H:%i:%s') 'Col3Send',IF(Col3>= DATE_ADD(now(),INTERVAL -15 MINUTE),'Y','N') 'IniTimeOut',TransactionSubMerchantID 'OrderId',TransactionID 'PaymentId' from lms.signup_payment_transactions where  BankName='HDFCRO' and `Status` in ('Pending','Aborted') And ReferenceNo='" + referenceNo+ "')  UNION (Select Amount,ReferenceNo,ServiceNo,DATE_FORMAT(DoneOn,'%d %b, %y') 'DoneOn',DATE_FORMAT(DDChequeDate,'%d %b, %y') 'DDDate',DATE_FORMAT(MaturedOn,'%m/%d/%Y') 'MaturedOnSend',DATE_FORMAT(ProcessedOn,'%m/%d/%Y') 'ProcessedOnSend',if(PaymentMode in ('Net Banking','Credit Card','Debit Card','UPI'),'On','Off') 'PayMode',DATE_FORMAT(DoneOn,'%d-%m-%Y') 'TDate',IF(Col3>= DATE_ADD(now(),INTERVAL -15 MINUTE),'Y','N') 'IsToday',DATE_FORMAT(Col3,'%m/%d/%Y %H:%i:%s') 'Col3Send',IF(Col3>= DATE_ADD(now(),INTERVAL -15 MINUTE),'Y','N') 'IniTimeOut',TransactionSubMerchantID 'OrderId',TransactionID 'PaymentId' from fee_management.payment_transactions  where BankName='HDFCRO' and `Status` in ('Pending','Aborted') and TransactionSubMerchantID!='NA' and ReferenceNo='" + referenceNo+"' and PaymentMode!='Cash' ORDER BY Col3 DESC)", "Fee");

                if (dtn_.Rows.Count > 0)
                {

                    for (int k = 0; k < dtn_.Rows.Count; k++)
                    {
                        if (dtn_.Rows[k]["ServiceNo"].ToString() != "" && dtn_.Rows[k]["ServiceNo"].ToString().Split(',').Length >= 2)
                        {
                            Console.Write("Doing Work For... " + dtn_.Rows[k]["ReferenceNo"].ToString() + "\n");
                            string Logs = "", paymentId = string.Empty;
                            try
                            {
                                paymentId = dtn_.Rows[k]["PaymentId"].ToString();

                                //Find and update payment id of razorpay if not available in signup_payment_transactions or payment_transactions
                                if (string.IsNullOrEmpty(paymentId))
                                {
                                    paymentId = SetPaymentId(dtn_.Rows[k]["ServiceNo"].ToString().Split(',')[0], dtn_.Rows[k]["ServiceNo"].ToString().Split(',')[1], dtn_.Rows[k]["OrderId"].ToString(), dtn_.Rows[k]["ReferenceNo"].ToString());
                                }
                                if (paymentId.Length > 0)
                                {
                                    CheckTransactionStatus(dtn_.Rows[k]["ServiceNo"].ToString().Split(',')[0], dtn_.Rows[k]["ServiceNo"].ToString().Split(',')[1], dtn_.Rows[k]["ReferenceNo"].ToString(), dtn_.Rows[k]["Amount"].ToString(), (dtn_.Rows[k]["IniTimeOut"].ToString() == "N"), dtn_.Rows[k]["OrderId"].ToString(), paymentId, out Logs);
                                }
                            }
                            catch (Exception ex)
                            {
                                //string filePath = @"C:\\BankResponseErrors.txt";
                                //using (StreamWriter writer = new StreamWriter(filePath, true))
                                //{
                                //    writer.WriteLine("HDFCRO Message :" + ex.Message + "<br/>" + Environment.NewLine + "StackTrace :" + ex.StackTrace + " / Error Log : " + Logs +
                                //       "" + Environment.NewLine + "Date :" + DateTime.Now.ToString());
                                //    writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                                //}
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //string filePath = @"C:\\BankResponseErrors.txt";
                //using (StreamWriter writer = new StreamWriter(filePath, true))
                //{
                //    writer.WriteLine("HDFCRO Message :" + ex.Message + "<br/>" + Environment.NewLine + "StackTrace :" + ex.StackTrace +
                //       "" + Environment.NewLine + "Date :" + DateTime.Now.ToString());
                //    writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                //}
            }
        }
    }

    public class AcquirerData
    {
        public object bank_transaction_id { get; set; }
    }

    public class Notes
    {
        public string RefernceNo { get; set; }
        public string StudentId { get; set; }
        public string FeeOff { get; set; }
        public string Type { get; set; }
    }

    public class Attributes
    {
        public string id { get; set; }
        public string entity { get; set; }
        public int amount { get; set; }
        public string currency { get; set; }
        public string status { get; set; }
        public string order_id { get; set; }
        public object invoice_id { get; set; }
        public bool international { get; set; }
        public string method { get; set; }
        public int amount_refunded { get; set; }
        public object refund_status { get; set; }
        public bool captured { get; set; }
        public object description { get; set; }
        public object card_id { get; set; }
        public string bank { get; set; }
        public object wallet { get; set; }
        public object vpa { get; set; }
        public string email { get; set; }
        public string contact { get; set; }
        public Notes notes { get; set; }
        public object fee { get; set; }
        public object tax { get; set; }
        public string error_code { get; set; }
        public string error_description { get; set; }
        public string error_source { get; set; }
        public string error_step { get; set; }
        public string error_reason { get; set; }
        public AcquirerData acquirer_data { get; set; }
        public long created_at { get; set; }
    }

    public class Root
    {
        public Attributes Attributes { get; set; }
    }
}