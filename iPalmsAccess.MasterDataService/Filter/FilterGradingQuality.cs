using iPalmsAccess.Entity.Models;
using iPalmsAccess.Shared;
using iPalmsAccess.Shared.Base;
using iPalmsAccess.Shared.EFCoreUtilities;
using iPalmsAccess.Shared.Utilities;
using System.Linq.Expressions;

namespace iPalmsAccess.MasterDataService.Filter
{
    public class FilterGradingQuality : BaseFilter<MGRADINGQUALITY>
    {
        public short? Id { get; set; }
        public List<short> Ids { get; set; } = new List<short>();

        public string Active { get; set; } = string.Empty;
        

        
        public override Expression<Func<MGRADINGQUALITY, bool>> BuildEntityPredicate()
        {
            var criteria = base.BuildEntityPredicate();
            if (!string.IsNullOrWhiteSpace(SearchTerm))
                criteria = criteria.And(p =>                   
                    p.NAME.ToLower().Contains(LowerCasedSearchTerm));

            bool isActive = false;
            if (string.IsNullOrWhiteSpace(Active))
                Active = string.Empty;
            if (bool.TryParse(Active, out isActive))
                criteria = criteria.And(d => d.ACTIVE == isActive);
            

            if (Id.HasValue)
                criteria = criteria.And(p => p.ID.Equals(Id));

            
            if (Ids.Any())
                criteria = criteria.And(p => Ids.Contains(p.ID));
            

            return criteria;
        }
    }
}
