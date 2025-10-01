using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class MEMPLOYEE
    {
        [NotMapped]
        public string BANKID { get; set; }
        [NotMapped]
        public string BANKNO { get; set; }

        [NotMapped]
        public string BANKFULLNAME { get; set; }
        [NotMapped]
        public bool? BPJSJKK { get; set; }
        [NotMapped]
        public bool? BPJSJHT { get; set; }
        [NotMapped]
        public bool? BPJSJP { get; set; }
        [NotMapped]
        public string BPJSKESEHATANNO { get; set; }
        [NotMapped]
        public string BPJSKESEHATANET { get; set; }
        [NotMapped]
        public string BPJSKETENAGAKERJAANNO { get; set; }
        [NotMapped]
        public string BPJSKETENAGAKERJAANNPP { get; set; }
        [NotMapped]
        public decimal? BPJSBASE { get; set; }
        [NotMapped]
        public decimal? BPJSKESEHATANBASE { get; set; }

        [NotMapped]
        public string POSITIONNAME { get; set; }
        [NotMapped]
        public string TYPENAME { get; set; }
        [NotMapped]
        public string DIVNAME { get; set; }
        [NotMapped]
        public string UNITNAME { get; set; }
        [NotMapped]
        public string BANKNAME { get; set; }

        [NotMapped]
        public List<long> DeletedFiles { get; set; }
        [NotMapped]
        public List<long> InsertedFiles { get; set; }

    }
}
