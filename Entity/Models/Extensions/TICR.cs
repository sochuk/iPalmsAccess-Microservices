using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TICR
    {
        [NotMapped]
        public List<string> APPS { get; set; } = new List<string>();
    }
}
