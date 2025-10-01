using Microsoft.EntityFrameworkCore;

namespace iPalmsAccess.DashboardService.Models
{
    [Keyless]
    public class BJRModel
    {
        //public string? DivId { get; set; }
        //public string? Code { get; set; }
        //public string? Flag { get; set; }
        //public string? FlagGroup { get; set; }
        //public string? Period { get; set; }
        //public string? Count { get; set; }

        public string Code { get; set; }
        public string Note { get; set; }
    }
}
