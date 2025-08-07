using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class SearchEmp
    {
        public string EmpCode { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string RommNo { get; set; }
        public String Email { get; set; }
    }
    public class EmployeeCampusMapping
    {
        public int CourseCode { get; set; }
        public string EmployeeCode { get; set; }
        public int CampusCode { get; set; }
    }
}