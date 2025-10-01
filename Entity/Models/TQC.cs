using System;
using System.Collections.Generic;

namespace iPalmsAccess.Entity.Models
{
    public partial class TQC
    {
        public string ID { get; set; }
        public DateTime DATE { get; set; }
        public string DIVID { get; set; }
        public string BLOCKID { get; set; }
        public DateTime? STARTTIME { get; set; }
        public DateTime? ENDTIME { get; set; }
        public double? STARTLONG { get; set; }
        public double? STARTLAT { get; set; }
        public double? ENDLONG { get; set; }
        public double? ENDLAT { get; set; }
        public string STATUS {  get; set; }
        public string ORIGINALID { get; set; }
        public string DEVICEID { get; set; }
        public string CREATEBY { get; set; }
        public DateTime CREATED { get; set; }
        public string UPDATEBY { get; set; }
        public DateTime UPDATED { get; set; }
        public DateTime? UPLOADED { get; set; }
        //public virtual MBLOCK BLOCK { get; set; }
        //public virtual MDIVISI DIV { get; set; }
        public virtual ICollection<TQCDETAIL> TQCDETAIL { get; set; }
    }
}