using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    partial class TFINDING
    {
        [NotMapped]
        public List<TFINDINGHISTORY> FINDINGHISTORYS { get; set; }

        [NotMapped]
        public List<string> FindingImages { get; set; }

        [NotMapped]
        public JObject GeoJsonMap { get; set; }

        public TFINDING()
        {
            FINDINGHISTORYS = new List<TFINDINGHISTORY>();
            FindingImages = new List<string>();
        }
    }
}
