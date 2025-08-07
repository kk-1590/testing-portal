using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class PlacementRecord
    {
        public string Session { get; set; }
        public string CompanyName { get; set; }
        public string RefNo { get; set; }
        public string CompanyId { get; set; }
        public string RequirementType { get; set; }
        public string RelativePerson { get; set; }
        public string Date { get; set; }
        public string GoRoundName { get; set; }
        public int GoRoundNo { get; set; }
        public string Enc { get; set; }
        public List<PlacementRound> Round { get; set; }
        public List<Alumni> Alumni { get; set; }
    }
    public class EaryData
    {
        public string EID { get; set; }
        public string CourseName { get; set; }
        public string Branch { get; set; }
        public string MobS { get; set; }
        public string ApplyOn { get; set; }
        public string Sem { get; set; }
        public string RollNo { get; set; }
        public string Student_ID { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public string Sourse { get; set; }
        public string CmpName { get; set; }
        public string HrName { get; set; }
        public string HrContact { get; set; }
        public string HrEmail { get; set; }
        public string CmpCountry { get; set; }
        public string CmpState { get; set; }
        public string CmpDistrict { get; set; }
        public string CmpAdd { get; set; }
        public string JoinDate { get; set; }
        public int Id { get; set; }
        public string Status { get; set; }
        public List<AppPerson> AppPerson { get; set; }
    }
    public class AppPerson
    {

        public string AppDesg { get; set; }
        public string AppName { get; set; }
        public string AppStatus { get; set; }
        public string AppOn { get; set; }
        public string AppRemark { get; set; }
        public string Id { get; set; }

    }
}