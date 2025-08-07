using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class DualPrevElegibility
    {
        public DualPrevElegibility()
        {

        }
        public DualPrevElegibility(int prevQual, int prevPer, int prevPCM, string prevText)
        {
            PrevQual = prevQual;
            PrevPer = prevPer;
            PrevPCM = prevPCM;
            PrevText = prevText;
        }

        public int PrevQual { get; set; }
        public int PrevPer { get; set; }
        public int PrevPCM { get; set; }
        public string PrevText { get; set; }
    }
    public class Counselling
    {
        public string Course { get; set; }
        public string Name { get; set; }
        public string Year { get; set; }
        public string Id { get; set; }
        public string Status { get; set; }
        public string Adate { get; set; }
        public string Address { get; set; }
        public string Review { get; set; }
        public string On { get; set; }
        public string Aname { get; set; }
        public string Venue { get; set; }
        public string Age { get; set; }
        public string Fname { get; set; }
        public string Fage { get; set; }
        public string Mname { get; set; }
        public string Mage { get; set; }
        public string Moccopation { get; set; }
        public string Foccupation { get; set; }
        public string Sibling { get; set; }
        public string Sdetails { get; set; }
        public string Purpose { get; set; }
        public string Hobby{ get; set; }
        public string Description { get; set; }        
        public string appointmentDate { get; set;}
    }
}