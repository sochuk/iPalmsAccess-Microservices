using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.FileStorage.Models
{
    partial class TCROSSBLOCKIMAGE
    {
        //Temporary Until BKM Trial Dropped
        [NotMapped]
        public string Base64Image 
        { 
            get { return BASE64; } 
            set { BASE64 = value; }
        }
        [NotMapped]
        public string DEVICEID
        {
            get;
            set;
        }

        [NotMapped]
        public string USERID
        {
            get;
            set;
        }

        [NotMapped]
        public int FILESIZE => string.IsNullOrWhiteSpace(BASE64) ? 0 : BASE64.Length;
        
    }
}
