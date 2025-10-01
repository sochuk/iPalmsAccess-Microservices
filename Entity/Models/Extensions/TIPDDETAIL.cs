using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TIPDDETAIL
    {
        [NotMapped]
        public List<string> DetailImages
        { get; set; }

        [NotMapped]
        public List<string> BASE64IMAGES
        { get; set; }

        [NotMapped]
        public List<string> M1IMAGE
        { get; set; }

        [NotMapped]
        public List<string> M2IMAGE
        { get; set; }

        [NotMapped]
        public List<string> PSIMAGE
        { get; set; }

        [NotMapped]
        public List<string> OPIMAGE
        { get; set; }

        [NotMapped]
        public List<string> PTSIMAGE
        { get; set; }

        [NotMapped]
        public List<string> BTKIMAGE
        { get; set; }

        [NotMapped]
        public List<string> BBPIMAGE
        { get; set; }

        public TIPDDETAIL()
        {
            BASE64IMAGES = new List<string>();
            M1IMAGE = new List<string>();
            M2IMAGE = new List<string>();
            PSIMAGE = new List<string>();
            OPIMAGE = new List<string>();
            PTSIMAGE = new List<string>();
            BTKIMAGE = new List<string>();
            BBPIMAGE = new List<string>();
            DetailImages = new List<string>();
        }
    }
}
