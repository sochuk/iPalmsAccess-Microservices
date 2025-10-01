using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PMS.Entity.EHPDW.Models
{
    public partial class FactProdTbsEstatePerHour
    {

        [NotMapped]
        public string UNITNAME { get; set; }
    }
}