using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class MACTIVITY
    {
        [NotMapped]
        public List<TACTIVITYMATERIALMAP> DeletedMaterials { get; set; }
        [NotMapped]
        public bool CAPPINGRKH { get; set; }
        [NotMapped]
        public bool DOCBKU { get; set; }
        [NotMapped]
        public bool DOCBKM { get; set; }
        [NotMapped]
        public bool DOCBKMBORONG { get; set; }
        [NotMapped]
        public bool DOCBKP { get; set; }
        [NotMapped]
        public bool DOCSENSUS { get; set; }

        [NotMapped]
        public string PARENTCOSTELM { get; set; }

    }
}
