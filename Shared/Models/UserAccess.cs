using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Shared.Models
{
    public class USERACCESS
    {
        public string USERNAME { get; set; }
        public string MENUCODE { get; set; }
        public bool AllowAdd { get; set; }
        public bool AllowDelete { get; set; }
        public bool AllowEdit { get; set; }
        public bool AllowApprove { get; set; }
        public bool AllowCancel { get; set; }
        public bool ACTIVE { get; set; }

        [NotMapped()]
        public List<string> AllPermissions { get; set; }


        [NotMapped()]
        public List<string> CustomPermissions { get; set; }

        public USERACCESS()
        {
            AllPermissions = new List<string>();
            CustomPermissions = new List<string>();
        }
    }
}
