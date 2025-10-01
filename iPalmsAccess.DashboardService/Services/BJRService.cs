using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.FileStorage.Context;
using iPalmsAccess.Entity.EHPDW.Context;
using iPalmsAccess.Entity.EHPDW.Models;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.DashboardService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using iPalmsAccess.Shared.Services;
using Microsoft.AspNetCore.Authorization;

namespace iPalmsAccess.DashboardService.Services
{
    public class BJRService
    {
        protected readonly EHPDWContext _ehpdwContext;
        protected readonly PMSContextEstate _pmsContext;
        protected readonly PMSContextHO _pmsContextHO;
        protected readonly AuthorizationService _authorizationService;
        private readonly ILogger<BJRService> _logger;


        public BJRService(
            EHPDWContext ehpdwContext,
            PMSContextEstate pmsContext,
            PMSContextHO pmsContextHO,
            ILogger<BJRService> logger,
            AuthorizationService authorizationService
            )
        {
            _pmsContext = pmsContext;
            _pmsContextHO = pmsContextHO;
            _logger = logger;
            _ehpdwContext = ehpdwContext;
            _authorizationService = authorizationService;
        }

        private PMSContext GetContext(bool useHOServer)
        {
            if (useHOServer)
                return _pmsContextHO;
            return _pmsContext;
        }

        public async Task<List<BJRModel>> GetFactBlockBjrSumAsync(string? unitId, DateTime? date, string userName)
        {
            if(date == null || date == new DateTime())
                date = DateTime.Today;
            if (string.IsNullOrWhiteSpace(unitId))
                unitId = "";

            var pUnit = new SqlParameter("@UnitId", (object?)unitId ?? DBNull.Value);
            var pDate = new SqlParameter("@Date",
                (object?)(date ?? DateTime.Today).ToString("yyyyMMdd") ?? DBNull.Value);

            if (string.IsNullOrWhiteSpace(unitId))
            {
                var authIds = _authorizationService.GetAuthorizedUnitStructuresByUserNameAsync(userName, "");
                pUnit.Value = authIds.Result[0].Id;
            }
            else
            {
                
            }
            var sql = "EXEC dbo.ds_FactBlockBjrSum @UnitId, @Date";

            var list = await _ehpdwContext.Database
                .SqlQueryRaw<BJRModel>(sql, pUnit, pDate)
                .ToListAsync();

            return list;
        }
    }
}
