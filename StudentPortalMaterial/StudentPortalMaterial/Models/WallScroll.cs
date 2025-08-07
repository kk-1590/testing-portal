using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class WallScroll
    {
        public string Title { get; set; }
        public string Url { get; set; }
    }

    [Serializable]
    public class MyMenu
    {
        public string Heading { get; set; }
        public string MainMenu { get; set; }
        public string SubMenu { get; set; }
        public int MyLevel { get; set; }
        public int MenuOrder { get; set; }
        public bool IsPopUp { get; set; }
        public string PopUpType { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
    }
}