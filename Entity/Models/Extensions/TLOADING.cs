using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Linq;

namespace iPalmsAccess.Entity.Models
{
    public partial class TLOADING
    {
        [NotMapped()]
        public string UNITCODE
        {
            get;
            set;
        }

        [NotMapped()]
        public string DIVCODE { get; set; }
        [NotMapped()]
        public List<TLOADINGBLOCKSUM> TLOADINGBLOCKSUM
        {
            get
            {
                if (TLOADINGBLOCK == null || TLOADINGBLOCK.Count == 0)
                    return new List<TLOADINGBLOCKSUM>();
                return
                (
                    from a in TLOADINGBLOCK
                    join b in TLOADINGCOLLECT.GroupBy(d => new { d.BLOCKID, d.EMPLOYEEID }).Select(d => new
                    {
                        d.Key.EMPLOYEEID,
                        d.Key.BLOCKID,
                        QTY = d.Sum(s => s.QTY),
                        QTYKG = d.Sum(s => s.QTYKG),
                    }) on new { a.BLOCKID, a.EMPLOYEEID } equals new { b.BLOCKID, b.EMPLOYEEID }
                    select new { TLOADINGBLOCK = a, TLOADINGCOLLECT = b}
                ).GroupBy(d => new { d.TLOADINGBLOCK.LOADINGCODE, d.TLOADINGBLOCK.BLOCKID })
                .Select(d => new TLOADINGBLOCKSUM
                {
                    BLOCKID = d.Key.BLOCKID,
                    KG = d.Max(s => s.TLOADINGBLOCK.KG),
                    LOADINGCODE = d.Key.LOADINGCODE,
                    QTY = d.Sum(s=>s.TLOADINGCOLLECT.QTY),
                    QTYKG = d.Sum(s => s.TLOADINGCOLLECT.QTYKG)
                }).ToList();
            }

        }


        private List<TLOADINGBLOCKSUM> _blockSumEdit = new List<TLOADINGBLOCKSUM>();
        [NotMapped()]
        public List<TLOADINGBLOCKSUM> TLOADINGBLOCKSUMEDIT
        {
            get
            {
                if (_blockSumEdit == null || _blockSumEdit.Count == 0)
                    return TLOADINGBLOCKSUM;
                return _blockSumEdit;
            }
            set
            {
                _blockSumEdit = value;
            }
        }
    }


    public class TLOADINGBLOCKSUM
    {
        public string LOADINGCODE { get; set; }
        public string BLOCKID { get; set; }
        public decimal KG { get; set; }
        public decimal QTY { get; set; }
        public decimal QTYKG { get; set; }
    }
}
