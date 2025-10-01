using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;

namespace iPalmsAccess.Entity.Models
{
    public partial class TRKH
    {

        public List<string> GetAllMaterialIDs()
        {
            if (TRKHACTIVITY.Count == 0 && TRKHMATERIAL.Count > 0)
                return TRKHMATERIAL.Select(d => d.MATID).Distinct().ToList();
            return GetAllMaterials().Select(d=>d.MATID).Distinct().ToList();
        }

        public List<string> GetAllBlockIDs()
        {
            if (TRKHACTIVITY.Count==0 && TRKHDETAIL.Count>0)
                return TRKHDETAIL.Select(d => d.BLOCKID).Distinct().ToList();

            return GetAllBlocks().Select(d => d.BLOCKID).Distinct().ToList();
        }
        public List<TRKHACTIVITYBLOCK> GetAllBlocks()
        {
            List<TRKHACTIVITYBLOCK> result = new List<TRKHACTIVITYBLOCK>();

            foreach (var rkhActivity in TRKHACTIVITY)
            {
                result.AddRange(rkhActivity.TRKHACTIVITYBLOCK);
            }
            return result.Distinct().ToList();
        }

        public List<TRKHACTIVITYMATERIAL> GetAllMaterials()
        {
            List<TRKHACTIVITYMATERIAL> result = new List<TRKHACTIVITYMATERIAL>();
            foreach (var rkhActivity in TRKHACTIVITY)
            {
                result.AddRange(rkhActivity.TRKHACTIVITYMATERIAL);
            }
            return result.Distinct().ToList();
            
        }

        public List<TRKHDETAIL> GetAllDetails()
        {
            
            return 
                (
                    (
                        from a in GetAllBlocks()
                        join b in TRKHACTIVITY on a.RKHACTID equals b.RKHACTID
                        select new { a, b}
                    )
                    .GroupBy(d=>new { d.b.RKHID,d.b.ACTID,d.b.SPVID,d.a.BLOCKID})
                    .Select(d => new TRKHDETAIL  {
                            RKHID = d.Key.RKHID,
                            ACTID = d.Key.ACTID,
                            SPVID = d.Key.SPVID,
                            BLOCKID = d.Key.BLOCKID,
                            EMPCOUNT = (short)d.Sum(s=>s.b.EMPCOUNT),
                            VOL =  d.Sum(s=>s.a.PLANAREA)                    
                        }
                    )
                ).ToList();
        }

        public List<TRKHMATERIAL> GetAllMaterials2()
        {
            return (
                   from a in GetAllMaterials()
                   join b in TRKHACTIVITY on a.RKHACTID equals b.RKHACTID
                   select new { detail = a, header = b }
                   ).GroupBy(d => new { d.header.RKHID, d.header.ACTID, d.detail.MATID })
                   .Select(d => new TRKHMATERIAL
                   {
                       RKHID = d.Key.RKHID,
                       MATID = d.Key.MATID,
                       ACTID = d.Key.ACTID,
                       UOM = d.Max(s => s.detail.UOM),
                       QTY = d.Sum(s => s.detail.QTY)
                   }).ToList();
                   
                  

           
        }

        [NotMapped]
        public string UNITCODE { get; set; }


        [NotMapped]
        public string Source => string.IsNullOrWhiteSpace(DEVICEID) ? "Desktop" : (DEVICEID.ToLower().Trim() == "web" ? "Web" : "Mobile");
    }
}
