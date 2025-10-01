
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TDOKET
    {
        [NotMapped]
        public List<string> DoketImages { get; set; }
        [NotMapped]
        public string DATE_IN_TEXT { get { return DATE.ToString("dd-MMM-yyyy"); } }
        [NotMapped]
        public string ORIGINALID { get; set; }
        [NotMapped]
        public string UPDATED_IN_TEXT { get { return UPDATEDDATE.ToString("dd-MMM-yyyy HH:mm:ss"); } }
        [NotMapped]
        public string STATUS_IN_TEXT
        {
            get
            {
                switch (STATUS)
                {
                    case "A":
                        return "Approved";
                    case "C":
                        return "Canceled";
                    case "P":
                        return "Proces";
                    case "D":
                        return "Deleted";
                    default:
                        return string.Empty;
                }
            }
        }
    }
}
