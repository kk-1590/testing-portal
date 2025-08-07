using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class DuesForRegistration
    {
        public string AcaSemWise { get; set; }
        public string AcaDuesSt { get; set; }
        public string AcaPermited { get; set; }
        public string AcaPermitedBy { get; set; }
        public string AcaPermitedUpto { get; set; }

        public string HosteSemWise { get; set; }
        public string HosteDuesSt { get; set; }
        public string HostePermited { get; set; }
        public string HostePermitedBy { get; set; }
        public string HostePermitedUpto { get; set; }

        public string MessSemWise { get; set; }
        public string MessDuesSt { get; set; }
        public string MessPermited { get; set; }
        public string MessPermitedBy { get; set; }
        public string MessPermitedUpto { get; set; }

        public string BusSemWise { get; set; }
        public string BusDuesSt { get; set; }
        public string BusPermited { get; set; }
        public string BusPermitedBy { get; set; }
        public string BusPermitedUpto { get; set; }

        public string AdharNumber { get; set; }
        public string DuesMessage { get; set; }
        public string LockButton { get; set; }
        public string LockPanel { get; set; }
        public string TraningVisible { get; set; }
        public string Specelization { get; set; }
        public string PlacementConsent { get; set; }
        public Int64 ABCID { get; set; }
        public string EFile_No { get; set; }
        public string IsDisability { get; set; }
        public string IsCampusPlacementRequired { get; set; }
        public string AlertMessage { get; set; }
    }
}