using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TATTENDANCEMOBILE
    {
        [NotMapped]
        public string ComputedId => $"{EMPID}-{DATE:yyyyMMdd}-{DEVICEID}";
    }
}
