using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TCROSSBLOCKCOMMENT
    {
        [NotMapped]
        public List<string> BASE64IMAGES
        { get; set; }
        public TCROSSBLOCKCOMMENT()
        {
            BASE64IMAGES = new List<string>();
        }

        [NotMapped]
        public string DATE_IN_TEXT { get { return DATE.ToString("dd-MMM-yyyy HH:mm:ss"); } }
        [NotMapped]
        public string UPDATED_IN_TEXT { get { return UPDATED.ToString("dd-MMM-yyyy HH:mm:ss"); } }
    }
}
