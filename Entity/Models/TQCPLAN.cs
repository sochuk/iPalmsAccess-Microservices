using System;
using System.Collections.Generic;

namespace iPalmsAccess.Entity.Models
{
    public partial class TQCPLAN
    {
        public TQCPLAN()
        {
            TQCPLANDETAIL = new HashSet<TQCPLANDETAIL>();
        }

        public string ID { get; set; }
        public DateTime DATE { get; set; }
        public string MANDORID { get; set; }
        public double? LONGITUDE { get; set; }
        public double? LATITUDE { get; set; }
        public string STATUS {  get; set; }
        public string DEVICEID { get; set; }
        public string CREATEBY { get; set; }
        public DateTime CREATED { get; set; }
        public string UPDATEBY { get; set; }
        public DateTime UPDATED { get; set; }
        public DateTime? UPLOADED { get; set; }
        
        public virtual MEMPLOYEE MANDOR { get; set; }
        public virtual ICollection<TQCPLANDETAIL> TQCPLANDETAIL { get; set; }
    }
}