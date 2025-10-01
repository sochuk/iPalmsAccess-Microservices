using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Entity.FileStorage.Models
{
    public class TGRADINGIMAGE
    {
        public string ID { get; set; }
        public byte QLYCATID { get; set; }
        public decimal? LONGITUDE { get; set; }
        public decimal? LATITUDE { get; set; }
        public string BASE64 { get; set; }
        public DateTime? UPLOADED { get; set; }
    }
}
