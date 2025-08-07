using iTextSharp.text.pdf.parser.clipper;
using StudentPortalMaterial.Models;
using StudentPortalMaterial.MyClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace StudentPortalMaterial.WebApi
{
    public class UserMasterRepository : IDisposable
    {
        public UserMaster ValidateUser(string username, string password,string loginType)
        {
            UserMaster userMaster = new UserMaster();
            if (username.ToUpper().Contains("GLA") && username.Contains("-"))
            {
                //New Student
                userMaster = Export.NewAdmissionStudentLogin(username, password, loginType);
            }
            else if (username.ToUpper().Contains("GLA") || username.Contains("GAL") || username.ToUpper().Contains("RES"))
            {
                //Employee
                userMaster = Export.EmployeeLogin(username, password);
            }
            else
            {
                //Regular Student
                userMaster = Export.RegularStudentLogin(username, password);
            }
            return userMaster;
        }
        public void Dispose()
        {
            //this.Dispose();
        }

    }
}