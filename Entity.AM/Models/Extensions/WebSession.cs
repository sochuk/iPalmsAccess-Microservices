using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.AM.Models
{
    partial class WebSession
    {
        [NotMapped()]
        public DecodedToken DecodedToken { get; set; }
    }
}
