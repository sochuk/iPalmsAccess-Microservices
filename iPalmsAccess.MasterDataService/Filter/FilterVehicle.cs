using iPalmsAccess.Entity.Models;
using iPalmsAccess.Shared;
using iPalmsAccess.Shared.Base;
using iPalmsAccess.Shared.EFCoreUtilities;
using iPalmsAccess.Shared.Utilities;
using System.Linq.Expressions;

namespace iPalmsAccess.MasterDataService.Filter
{
    public class FilterVehicle: BaseFilter<MVEHICLE>
    {
        public string Id { get; set; } = string.Empty;
        public List<string> Ids { get; set; } = new List<string>();

        public string Active { get; set; } = string.Empty;
        

        public string UnitID { get; set; } = string.Empty;
        public DateTime? ModifiedAfter { get; set; }

        public override Expression<Func<MVEHICLE, bool>> BuildEntityPredicate()
        {
            var criteria = base.BuildEntityPredicate();
            if (!string.IsNullOrWhiteSpace(SearchTerm))
                criteria = criteria.And(p =>
                    p.CODE.ToLower().Contains(LowerCasedSearchTerm) ||
                    p.NAME.ToLower().Contains(LowerCasedSearchTerm));

            bool isActive = false;
            if (string.IsNullOrWhiteSpace(Active))
                Active = string.Empty;
            if (bool.TryParse(Active, out isActive))
                criteria = criteria.And(d => d.ACTIVE == isActive);
            else
            {
                if (!ModifiedAfter.HasValue && !Active.Trim().Equals("*"))
                    criteria = criteria.And(d => d.ACTIVE == true);
            }

            if (ModifiedAfter.HasValue)
                criteria = criteria.And(d => d.UPDATED >= ModifiedAfter.Value);

            if (!string.IsNullOrWhiteSpace(Id))
                criteria = criteria.And(p => p.ID.Equals(Id));

            
            if (Ids.Any())
                criteria = criteria.And(p => Ids.Contains(p.ID));
            
            if (!string.IsNullOrWhiteSpace(UnitID))
                criteria = criteria.And(p => p.UNITID.StartsWith(UnitID));

            return criteria;
        }
    }
}
