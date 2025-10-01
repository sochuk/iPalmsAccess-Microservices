using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public class VUNITPOSITION
    {
        public string POSITIONID { get; set; }
        public string POSITIONNAME { get; set; }
        public short? GROUPID { get; set; }

        public string GROUPNAME { get; set; }
        public short POSFLAG { get; set; }
        public string GENDERFLAG { get; set; }
        public bool ACTIVE { get; set; }
        public string CREATEBY { get; set; }
        public DateTime CREATED { get; set; }
        public string UPDATEBY { get; set; }
        public DateTime UPDATED { get; set; }

        public string UNITID { get; set; }
       
        public bool ALLOWOVERTIME { get; set; }
        public bool ALLOWBORONG { get; set; }
        public bool ALLOWSCHEDULE { get; set; }
        public short MAXEMP { get; set; }
        public bool UPKEEP { get; set; }
        public bool HARVEST { get; set; }


    }
}
