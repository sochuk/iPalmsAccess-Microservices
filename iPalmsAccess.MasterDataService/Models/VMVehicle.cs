using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.MasterDataService.Models
{
    public class VMVehicle
    {
        public string ID { get; set; }
        public string UNITID { get; set; }
        public string TYPEID { get; set; }
        public string TYPENAME { get; set; }
        public string HMKM { get; set; }
        public string CODE { get; set; }
        public string NO { get; set; }
        public string NAME { get; set; }
        public string DRIVERID { get; set; }
        public string HELPERID { get; set; }
        public string DRIVER { get; set; }
        public string SIM { get; set; }
        public bool INTERNAL { get; set; }
        public short ROT { get; set; }
        public bool AVAILABLE { get; set; }
        public bool ACTIVE { get; set; }
        public DateTime UPDATED { get; set; }
    }

    
    
}
