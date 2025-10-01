using AutoMapper;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.FileStorage.Context;
using iPalmsAccess.Entity.Models;
using iPalmsAccess.Shared.Base;
using iPalmsAccess.Shared.Services;

namespace iPalmsAccess.masterdataService.Services
{
    public class GradingQualityService:BaseService<MGRADINGQUALITY, PMSContextEstate>
    {
        public GradingQualityService(PMSContextEstate ctx, AuditContext auditContext,  AuthorizationService authorizationService, IMapper mapper) : base(ctx, auditContext, authorizationService, mapper)
        {  
        }

        public List<MGRADINGQUALITYGROUP> GetListGroupedGradingQuality()
        {
            var groups = _context.MGRADINGQUALITYGROUP.OrderBy(d=>d.ORDER).ToList();
            var items = _context.MGRADINGQUALITY.Where(d => d.ACTIVE.HasValue && d.ACTIVE.Value).ToList();
            foreach (var group in groups)
            {
                group.MGRADINGQUALITY.AddRange(items.Where(d=>d.GROUPID == group.GROUPID).OrderBy(d=>d.ORDER).ToList());
            }
            return groups;
        }
    }
}
