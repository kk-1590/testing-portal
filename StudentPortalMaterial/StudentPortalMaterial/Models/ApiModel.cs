using Newtonsoft.Json;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class ApiModel
    {
        
    }
    public class PushLead
    {
        public string Admision_Type { get; set; }
        public string Source_Type { get; set; }
        public string Source_Name { get; set; }
        public string Source_Medium { get; set; }
        public string Course_Name { get; set; }
        public string Application_Number { get; set; }
        public string Session { get; set; }
        public string Study_Mode { get; set; }
        public string Sourse_Course_Code { get; set; }
        public string Name { get; set; }
        public string Father_Name { get; set; }
        public string Mother_Name { get; set; }
        public string Email_1 { get; set; }
        public string Email_2 { get; set; }
        public string Contact_1 { get; set; }
        public string Contact_2 { get; set; }
        public string Address { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Locality { get; set; }
        public string Lead_Source_Type { get; set; }
        public string Lead_Source_Name { get; set; }
        public string DOB { get; set; }
        public string Counseller { get; set; }
        public string Operation { get; set; }
        public string SubmittedByCode { get; set; }
        public string SubmittedByName { get; set; }
        public string IP { get; set; }
        public string LeadComeFrom { get; set; }
        public string Id { get; set; }
        public string GLARegNo { get; set; }
        public string Campus { get; set; }
        public string Campaign { get; set; }
        public string SubSession { get; set; }
    }
    public class PushLeadResponse
    {
        public string Response { get; set; }
        public MessagePushLead Message { get; set; }
    }
   public  class MessagePushLead
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public string Inserted { get; set; }
        public string NotInserted { get; set; }
        public string NotInsertedDetails { get; set; }
    }
    public class TokenRequest
    {
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public Token Token { get; set; } = null;
    }
    public class Token
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string expires_in { get; set; }
    }
}