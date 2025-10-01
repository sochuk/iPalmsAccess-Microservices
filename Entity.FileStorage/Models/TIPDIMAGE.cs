using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Entity.FileStorage.Models
{
    public partial class TIPDIMAGE
    {
        public string ID { get; set; }
        public int LINENO { get; set; }
        public string PENALTYCODE { get; set; }
        public int PKKNO { get; set; }
        public byte SEQ { get; set; }
        public string IDTEMUAN { get; set; }
        public double? LONGITUDE { get; set; }
        public double? LATITUDE { get; set; }
        public string BASE64 { get; set; }
        public DateTime? UPLOADED { get; set; }
    }
}
