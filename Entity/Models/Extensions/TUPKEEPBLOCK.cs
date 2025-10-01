using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TUPKEEPBLOCK
    {

        [NotMapped]
        public string ORIGINALID { get; set; }
        [NotMapped]
        public List<TUPKEEPBLOCKIMAGEX> TUPKEEPBLOCKIMAGE { get; set; }  

        public TUPKEEPBLOCK()
        {
            TUPKEEPBLOCKIMAGE = new List<TUPKEEPBLOCKIMAGEX>();
        }
    }

    public class TUPKEEPBLOCKIMAGEX
    {
        public byte SEQ { get; set; }
        public double? LONGITUDE { get; set; }
        public double? LATITUDE { get; set; }
        public string BASE64 { get; set; }
    }




}
