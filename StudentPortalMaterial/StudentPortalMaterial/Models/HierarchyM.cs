using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial.Models
{
    public class HierarchyM
    {
        public int id { get; set; }
        public int pid { get; set; }
        public string name { get; set; }
        public string title { get; set; }
        public string email { get; set; }
        public string img { get; set; }
        public int forlevel { get; set; }

        public HierarchyRelation relationship { get; set; }
        

    }

    public class HierarchyRelation
    {
        public int children_num { get; set; }
        public int parent_num { get; set; }
        public int sibling_num { get; set; }        
    }
}