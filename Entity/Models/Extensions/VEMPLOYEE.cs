using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class VEMPLOYEE
    {
        [NotMapped]
        public string STATUSTEXT => (STATUS == "A" ? "Active" : (STATUS == "C" ? "Non-Active" : (STATUS == "D" ? "Deleted" : "Unknown")));
        [NotMapped]
        public string GENDERTEXT => (EMPSEX == "P" ? "Perempuan" : (STATUS == "L" ? "Laki-laki" : string.Empty));
        [NotMapped]
        public virtual List<MEMPLOYEEFAMILY> MEMPLOYEEFAMILY { get; set; }
        [NotMapped]
        public virtual List<MEMPLOYEEFILE> MEMPLOYEEFILE { get; set; }

       

        private List<long> _deletedFiles;
        public void SetDeletedFiles (List<long> files)
        {
            _deletedFiles = files;
        }
        public List<long> GetDeletedFiles() => _deletedFiles;
       
        
        


        private List<long> _insertedFiles;
        public void SetInsertedFiles(List<long> files)
        {
            _insertedFiles = files;
        }
        public List<long> GetInsertedFiles() => _insertedFiles;

        [NotMapped()]
        public bool ALLOWEDIT { get; set; }
        [NotMapped()]
        public bool ALLOWEDITBANK { get; set; }
        [NotMapped()]
        public bool ALLOWEDITBPJS { get; set; }
        [NotMapped()]
        public bool ALLOWEDITABSENSI { get; set; }

        public VEMPLOYEE()
        {
            MEMPLOYEEFAMILY = new List<MEMPLOYEEFAMILY>();
            MEMPLOYEEFILE = new List<MEMPLOYEEFILE>();
            _deletedFiles = new List<long> { };
            _insertedFiles = new List<long> { };
        }
    }
}
