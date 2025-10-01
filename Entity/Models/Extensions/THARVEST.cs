using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace iPalmsAccess.Entity.Models
{


    public partial class THARVEST
    {
        


        [NotMapped()]
        public string UNITCODE
        {
            get;
            set;
        }
        [NotMapped()]
        public List<THARVESTBLOCKAREA> THARVESTBLOCKAREA
        {
            get
            {
                if (THARVESTBLOCK == null || THARVESTBLOCK.Count == 0)
                    return new List<THARVESTBLOCKAREA>();
                return THARVESTBLOCK
                    .GroupBy(d => new { d.HARVESTCODE, d.BLOCKID })
                    .Select(d => new THARVESTBLOCKAREA
                    {
                        HARVESTCODE = d.Key.HARVESTCODE,
                        BLOCKID = d.Key.BLOCKID,
                        HARVESTAREA = d.Max(s => s.HARVESTAREA),
                        KG = d.Max(s=>s.KG)
                    })
                    .ToList();
            }
            
        }


       

        private List<THARVESTBLOCKAREA> _blockHarvestAreaEdit = new List<THARVESTBLOCKAREA>();
        [NotMapped()]
        public List<THARVESTBLOCKAREA> THARVESTBLOCKAREAEDIT
        {
            get
            {
                if (_blockHarvestAreaEdit == null || _blockHarvestAreaEdit.Count == 0)
                    return THARVESTBLOCKAREA;
                return _blockHarvestAreaEdit;
            }
            set
            {
                _blockHarvestAreaEdit = value;
            }
        }
    }

    public class THARVESTBLOCKAREA
    {
        public string HARVESTCODE { get; set; }
        public string BLOCKID { get; set; }
        public decimal HARVESTAREA { get; set; }
        public decimal KG { get; set; }
    }

   


   
}
