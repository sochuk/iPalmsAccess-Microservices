using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    partial class TCROSSBLOCK
    {
       

        [NotMapped]
        public List<TCROSSBLOCKCOMMENT> CROSSBLOCKCOMMENTS
        { get; set; }

        [NotMapped]
        public List<string> BASE64IMAGES
        { get; set; }

        [NotMapped]
        public JObject GeoJsonMap { get; set; }
        public TCROSSBLOCK()
        {
            CROSSBLOCKCOMMENTS = new List<TCROSSBLOCKCOMMENT>();
            BASE64IMAGES = new List<string>();
        }

        [NotMapped]
        public string STATUSTEXT
        {
            get
            {
                switch (STATUS)
                {
                    case "A":
                        return "Approved";
                    case "P":
                        return "Processed";
                    case "C":
                        return "Canceled";
                    case "D":
                        return "Deleted";
                    default:
                        return STATUS;
                }

            }
        }

        [NotMapped]
        public string ACTIONTEXT
        {
            get
            {
                switch (ACTION)
                {
                    case 0:
                        return "Open";
                    case 1:
                        return "Follow Up";
                    case 2:
                        return "Ignore";
                    default:
                        return ACTION.ToString();
                }

            }
        }

    }
}
