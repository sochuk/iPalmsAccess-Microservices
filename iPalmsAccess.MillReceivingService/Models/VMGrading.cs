using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.MillReceivingService.Models
{
    public class VMGrading
    {
        public string ID { get; set; } = string.Empty;

        public string MILLID { get; set; } = string.Empty;
        public string DIVID { get; set; } = string.Empty;
        public string SPBNO { get; set; } = string.Empty;

        public DateTime DATE { get; set; }

        public string STATUS { get; set; } = string.Empty;

        public DateTime UPDATED { get; set; }

        public DateTime? UPLOADEDIMAGE { get; set; }

        public List<VMGradingItem> TGRADINGITEMS { get; set; } = new List<VMGradingItem>();


        //From TSPB

        public DateTime? SPBDATE { get; set; }
        public string KRANIID { get; set; } = string.Empty;

        public string TRANSPORTIRCODE { get; set; } = string.Empty;
        public string VEHICLENO { get; set; } = string.Empty;
        public string VEHICLENOPOL { get; set; } = string.Empty;

        public string DRIVERID { get; set; } = string.Empty;
        public string DRIVERNAME { get; set; } = string.Empty;
        public string OPERATORID { get; set; } = string.Empty;
        public string OPERATORNAME { get; set; } = string.Empty;


        //From VUNIT VDIVISI
        public string MILLNAME { get; set; } = string.Empty;
        public string DIVNAME { get; set; } = string.Empty;
        public string UNITID { get; set; } = string.Empty;
        public string UNITNAME { get; set; } = string.Empty;
    }

    public class VMGradingItem
    {
        public string PRODQLYID { get; set; } = string.Empty;
        public short QLYCATID { get; set; }
        public decimal VALUE { get; set; }

        //From MGRADINGQUALITY
        public string NAME { get; set; } = string.Empty;

        public string PROD { get; set; } = string.Empty;

        public decimal? MAXQTY { get; set; }

        public string UOM { get; set; } = string.Empty;

        public string? GROUPID { get; set; } = string.Empty;

        public int? ORDER { get; set; }

        

        public decimal? IMGLONGITUDE { get; set; }
        public decimal? IMGLATITUDE { get; set; }
        public string BASE64 { get; set; } = string.Empty;
        public DateTime? IMGUPLOADED { get; set; }

    
    }

    
}
