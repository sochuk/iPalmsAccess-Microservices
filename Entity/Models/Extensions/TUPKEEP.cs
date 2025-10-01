using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TUPKEEP
    {

        private string _typeText = string.Empty;

        [NotMapped]
        public DateTime? ACTDATE
        {
            get;
            set;
        }
        [NotMapped]
        public string UPKEEPTEXT
        {
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    value = value.ToLower().Trim();
                    if (value == "harian")
                    {
                        UPKEEPTYPE = 0;
                        _typeText = "Harian";
                    }
                    else if (value == "borongan")
                    {
                        UPKEEPTYPE = 1;
                        _typeText = "Borongan";
                    }
                    else if (value == "kontanan")
                    {
                        UPKEEPTYPE = 2;
                        _typeText = "Kontanan";
                    }
                    else
                        _typeText = string.Empty;
                }

            }
            get => _typeText;
        }



        [NotMapped]
        public string UPKEEPTYPETEXT
        {
            set
            {
                UPKEEPTEXT = value;

            }
            get => UPKEEPTEXT;
        }

        [NotMapped]
        public string CONTRACTITEMID => $"{CONTID}#{ACTIVITYID}";       


        public decimal TotalOutputBoronganVendor => UPKEEPTYPE != 1 ? 0 : TUPKEEPVENDORBLOCK.Sum(d => d.OUTPUT);
        public decimal TotalOutputBoronganEmployee => UPKEEPTYPE != 1 ? 0 : TUPKEEPCALC.Sum(d => d.OUTPUT);




        [NotMapped()]
        public decimal TOTALOUTPUT
        {
            get
            {
                decimal result = 0;
                if (TUPKEEPEMPLOYEE != null || TUPKEEPEMPLOYEE?.Count > 0)
                    result += TUPKEEPEMPLOYEE.Sum(d => d.OUTPUT);
                if (TUPKEEPVENDORBLOCK != null || TUPKEEPVENDORBLOCK?.Count > 0)
                    result += TUPKEEPVENDORBLOCK.Sum(d => d.OUTPUT);
                else if (TUPKEEPVENDOR != null)
                    result += TUPKEEPVENDOR.OUTPUT;
                return result;
            }
        }

        [NotMapped()]
        public bool HASVENDOROUTPUT => TUPKEEPVENDORBLOCK.Where(d => d.OUTPUT > 0).Count()>0;

        [NotMapped()]
        public bool HASEMPLOYEEOUTPUT => TUPKEEPCALC.Where(d => d.OUTPUT > 0).Count() > 0;

        [NotMapped()]
        public string UNITCODE
        {
            get;
            set;
        }

        [NotMapped()]
        public List<TATTENDANCE> GeneratedAttendanceTransactions
        {
            get;
            set;
        }


        [NotMapped()]
        public TGI GeneratedGITransaction
        {
            get;
            set;
        }


        //private List<TUPKEEPMATERIALSUM> _upkeepMaterialSum;
        //[NotMapped()]
        //public List<TUPKEEPMATERIALSUM> TUPKEEPMATERIALSUM
        //{
        //    get 
        //    {
        //        if (StandardUtility.IsEmptyList(_upkeepMaterialSum))
        //            return TUPKEEPMATERIAL
        //                .GroupBy(d => new { d.UPKEEPCODE, d.MATERIALID })
        //                .Select(d => new TUPKEEPMATERIALSUM
        //                {
        //                    UPKEEPCODE = d.Key.UPKEEPCODE,
        //                    MATERIALID = d.Key.MATERIALID,
        //                    QUANTITY = d.Sum(s => s.QUANTITY),
        //                    BATCHID = d.Max(s => s.BATCHID),
        //                    STOCK = d.Max(s => s.STOCK)
        //                }).ToList();
        //        return _upkeepMaterialSum;
        //    }
        //    set
        //    {
        //        _upkeepMaterialSum = value;
        //    }
        //}
            
       
        [NotMapped()]
        public List<string> BLOCKIDs
        {
            get { return TUPKEEPBLOCK.Select(d => d.BLOCKID).ToList(); }
        }

        [NotMapped()]
        public List<string> MATERIALIDs
        {
            get { return TUPKEEPMATERIAL.Select(d => d.MATERIALID).Distinct().ToList(); }
        }

        [NotMapped()]
        public List<string> EMPIDs
        {
            get { return TUPKEEPEMPLOYEE.Select(d => d.EMPLOYEEID).Distinct().ToList(); }
        }

        [NotMapped()]
        public TUPKEEPVENDOR EditedUpkeepVendor { get; set; }

        [NotMapped()]
        public bool IsNewUpkeepVendor { get; set; }

        public string Source => string.IsNullOrWhiteSpace(DEVICEID) ? "Desktop" : (DEVICEID.ToLower().Trim() == "web" ? "Web" : "Mobile");

    }
}
