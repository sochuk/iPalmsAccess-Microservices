using AutoMapper;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.Models;
using iPalmsAccess.Shared.Base;
using iPalmsAccess.Shared.EFCoreUtilities;
using iPalmsAccess.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace iPalmsAccess.MasterDataService.Services
{
    public class VehicleService : BaseService<MVEHICLE, PMSContextEstate>
    {
        public VehicleService(PMSContextEstate ctx, AuditContext auditContext, AuthorizationService authorizationService, IMapper mapper) : base(ctx, auditContext, authorizationService, mapper)
        {
            _auditLogKey = "Vehicle Service";
        }

        public List<MVEHICLE> DownloadForMobile(string userName, string deviceID, DateTime? ModifiedAfter, string unitId, int version, bool initial)
        {
            var predicate = PredicateBuilder.True<MVEHICLE>();
            string sourceType = _auditLogKey;

            var unitIDs = _authorizationService.GetAuthorizedUnitByUserName(userName, string.Empty, string.Empty).Select(d => d.UNITCODE).ToList();

            TDOWNLOADHISTORY lastDownloadHistory = _context.TDOWNLOADHISTORY.AsNoTracking().Where(d => d.DEVICEID.Equals(deviceID) && d.USERID.Equals(userName) && d.SOURCE.Equals(sourceType)).FirstOrDefault();

            DateTime lastDownload = new DateTime(2000, 1, 1);
            if (initial)
            {
                predicate = predicate.And(d => d.ACTIVE);
            }
            else if (ModifiedAfter != null && ModifiedAfter.HasValue)
                lastDownload = ModifiedAfter.Value;
            else
                predicate = predicate.And(d => d.ACTIVE);

            if (!string.IsNullOrWhiteSpace(unitId))
                predicate = predicate.And(d => unitId.Contains(d.UNITID) && d.UPDATED > lastDownload);
            else
                predicate = predicate.And(d => unitIDs.Contains(d.UNITID) && d.UPDATED > lastDownload);

            var list = _context.MVEHICLE.Where(predicate).OrderBy(d => d.UPDATED).ToList();
            if (list.Count > 0)
            {
                lastDownload = list.Max(d => d.UPDATED);
                if (lastDownloadHistory == null)
                {
                    lastDownloadHistory = new TDOWNLOADHISTORY { DEVICEID = deviceID, LASTDOWNLOAD = lastDownload, SOURCE = sourceType, USERID = userName };
                    _context.TDOWNLOADHISTORY.Add(lastDownloadHistory);
                }
                else
                {
                    lastDownloadHistory.LASTDOWNLOAD = lastDownload;
                    _context.TDOWNLOADHISTORY.Update(lastDownloadHistory);
                }
                _context.SaveChanges();
            }
            return list;
        }
    }
}
