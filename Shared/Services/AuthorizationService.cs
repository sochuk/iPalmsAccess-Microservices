using iPalmsAccess.Entity.AM.Context;
using iPalmsAccess.Entity.AM.Models;
using iPalmsAccess.Shared.ViewModel;
using iPalmsAccess.Shared.EFCoreUtilities;
using Microsoft.Extensions.Caching.Memory;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.Models;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Shared.Models;
using System.Security;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;

namespace iPalmsAccess.Shared.Services
{
    public class AuthorizationService //: IAuthorizationService
    {
        protected readonly AMContext _context;
        protected readonly PMSContextEstate _pmsContext;
        protected readonly PMSContextHO _pmsContextHO;
        protected string _serviceName = "Authorization";
        protected readonly IMemoryCache _cache;
        protected readonly ILogger<AuthorizationService> _logger;
        protected readonly UnitStructureService _unitStructureService;


        public AuthorizationService(
            AMContext context,
            PMSContextEstate pmsContext,
            PMSContextHO pmsContextHO,
            UnitStructureService unitStructureService,
            IMemoryCache cache,
            ILogger<AuthorizationService> logger)
        {
            _context = context;
          
            _pmsContext = pmsContext;
            _pmsContextHO = pmsContextHO;
            _unitStructureService = unitStructureService;
            _cache = cache;
            _logger = logger;
        }

       

       

        public async Task<List<USERACCESS>> GetAuthorizedMenuAsync(string userName, string parentId, string menuId, List<string> menuIds)
        {
            try
            {
                var allPermissions = await GetPermissionMatrixAsync(userName, parentId, menuId, menuIds);
                List<USERACCESS> userAccesses = new List<USERACCESS>();
                foreach (var id in allPermissions.Keys)
                {
                    var userAccess = new USERACCESS();
                    userAccess.MENUCODE = id;
                    userAccess.ACTIVE = true;
                    allPermissions[id].ForEach(e =>
                    {
                        userAccess.AllPermissions.Add(e);
                        if (e.Equals("Add"))
                            userAccess.AllowAdd = true;
                        else if (e.Equals("Edit"))
                            userAccess.AllowEdit = true;
                        else if (e.Equals("Delete"))
                            userAccess.AllowDelete = true;
                        else if (e.Equals("Approve"))
                            userAccess.AllowApprove = true;
                        else if (e.Equals("Cancel"))
                            userAccess.AllowCancel = true;
                        else
                            userAccess.CustomPermissions.Add(e);
                    });
                    userAccesses.Add(userAccess);

                }

                return userAccesses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get authorized menu for user: {Username}", userName);
                return new List<USERACCESS>();
            }
        }
        public List<USERACCESS> GetAuthorizedMenu(string userName, string parentId, string menuId, List<string> menuIds)
        {
            var result = GetAuthorizedMenuAsync(userName, parentId, menuId,menuIds).GetAwaiter().GetResult();
            return result;

        }
        public async Task<List<VUNIT>> GetAuthorizedUnitsAsync(string userName, string unitId)
        {
            try
            {
                return await GetAuthorizedUnitByUserNameAsync(userName, "", unitId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get authorized units for user: {Username}", userName);
                return new List<VUNIT>();
            }
        }

       
        
        public async Task<List<VUNIT>> GetAuthorizedUnitByUserNameAsync(string userName, string unitStructureId, string unitId)
        {
            var result = new List<VUNIT>();
            try
            {
                bool all = false;
                var criteria = PredicateBuilder.True<VUNIT>();
                criteria = criteria.And(d => d.ACTIVE.HasValue && d.ACTIVE.Value);
                if (!string.IsNullOrWhiteSpace(unitId))
                    criteria = criteria.And(d => d.UNITCODE.Equals(unitId));

                var unitStructures = await GetAuthorizedUnitStructuresByUserNameAsync(userName, unitStructureId);
                List<string> unitIds = new List<string>();
                unitStructures.ForEach(d =>
                {
                    unitIds.AddRange(d.UnitIds);
                });
                if (unitIds.Any())
                {
                    criteria = criteria.And(d => unitIds.Contains(d.UNITCODE));
                    

                    result = await _pmsContext.VUNIT.Where(criteria).ToListAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get authorized divisions for user: {Username}", userName);
                result = new List<VUNIT>();
            }

            return result;
        }


        public List<VUNIT> GetAuthorizedUnitByUserName(string userName, string unitStructureId, string unitId)
        {
            var result = GetAuthorizedUnitByUserNameAsync(userName, unitStructureId, unitId).GetAwaiter().GetResult();
            return result;
        }



        public async Task<List<VDIVISI>> GetAuthorizedDivisionsAsync(string userName, string unitId, string divisiId)
        {
            var result = new List<VDIVISI>();

            try
            {
                var authorizedDivisionByUsername = await GetAuthorizedDivisiByUserName(userName, "", unitId, divisiId);

                result = await GetAuthorizedDivisiByUserName(userName, "", unitId, divisiId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get authorized divisions for user: {Username}", userName);
                result = new List<VDIVISI>();
            }
            return result;
        }
        

        public async Task<List<VDIVISI>> GetAuthorizedDivisiByUserName(string userName, string unitStructureId, string unitId, string divisiId)
        {
            var criteria = await GetFilterDivisiByUserNameAsync(userName, unitStructureId, unitId, divisiId);
            criteria = criteria.And(d => d.ACTIVE.HasValue && d.ACTIVE.Value);
            
            return await _pmsContext.VDIVISI.Where(criteria).ToListAsync();
        }

        public async Task<Expression<Func<VDIVISI, bool>>> GetFilterDivisiByUserNameAsync(string userName, string unitStructureId, string unitId, string divisiId)
        {
            bool all = false;
            var criteria = PredicateBuilder.True<VDIVISI>();
            if (!string.IsNullOrWhiteSpace(unitId))
                criteria = criteria.And(d => d.UNITCODE.Equals(unitId));
            if (!string.IsNullOrWhiteSpace(divisiId))
                criteria = criteria.And(d => d.DIVID.Equals(divisiId));

            var unitStructures = await GetAuthorizedUnitStructuresByUserNameAsync(userName, unitStructureId);
            List<string> divIds = new List<string>();
            unitStructures.ForEach(d =>
            {
                divIds.AddRange(d.DivIds);
            });
            if (divIds.Any())
            {
                return criteria.And(d => divIds.Contains(d.DIVID));
            }
            else
            {
                return PredicateBuilder.False<VDIVISI>();
            }
        }

        public async Task<List<VMUnitStructure>> GetAuthorizedUnitStructuresByUserNameAsync(string userName, string unitStructureId)
        {

            if (string.IsNullOrWhiteSpace(unitStructureId))
            {
                unitStructureId =
                (
                    from a in _context.VAMPROPERTYVALID
                    join b in _context.VAMUSER on a.OBJECTALIAS equals b.ALIAS
                    where a.PROPERTYALIAS.Equals("UNIT") && b.ALIAS.ToLower().Equals(userName.ToLower())
                    select a.VALUE
                ).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(unitStructureId))
                {
                    return new List<VMUnitStructure> { await _unitStructureService.GetUnitStructure(unitStructureId) };
                }
            }

            bool allLocation = false;
            var locationIds = GetLocationId(userName, out allLocation);
            if (allLocation)
            {
                if (string.IsNullOrWhiteSpace(unitStructureId))
                    unitStructureId = "EHP";
                return new List<VMUnitStructure> { await _unitStructureService.GetUnitStructure(unitStructureId) };
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(unitStructureId))
                {
                    locationIds = locationIds.Where(d => d.Equals(unitStructureId)).ToList();
                }
                return await _unitStructureService.GetUnitStructures(locationIds);
            }
        }

        public List<string> GetLocationId(string userName,out bool allLocations)
        {
            List<string> results = new List<string>();
            allLocations = false;

            //Authorized divisi by users
            VAMUSER user = GetUserInfo(userName);

            if (user == null)
                throw new Exception("Invalid username");

            
            string locationId = user.LOCID;
            var locationIds = locationId.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();

            allLocations = locationIds.Contains("0000");

            if (allLocations) return new List<string> { "0000" };

            return locationIds;
        }

        public VAMUSER GetUserInfo(string userNameorEmail)
        {
            
            var user = _context.VAMUSER.FirstOrDefault(d => d.ALIAS.Equals(userNameorEmail) || d.EMAIL.Equals(userNameorEmail));
            return user;
        }

        public async Task<Dictionary<string, List<string>>> GetPermissionMatrixAsync(string userName, string parentPermission, string permission, List<string> permissions)
        {
           
            var criteria = PredicateBuilder.True<VAMPERMISSIONALL>();
            if (!string.IsNullOrWhiteSpace(parentPermission))
                criteria = criteria.And(d => d.PARENTALIAS.ToLower().StartsWith(parentPermission.Equals(string.Empty) || parentPermission.Equals(null) ? "pmsm" : parentPermission.ToLower().Trim()));

            if (!string.IsNullOrWhiteSpace(permission))
                criteria = criteria.And(d => d.PARENTALIAS.Equals(permission));
            if (permissions != null && permissions.Any())
                criteria = criteria.And(d => permissions.Contains(d.PARENTALIAS));

            criteria = criteria.And(d => d.CHILDALIAS.Equals(userName));

            var allPermissions = await _context.VAMPERMISSIONALL.Where(criteria).ToListAsync();
            Dictionary<string, List<string>> result = new Dictionary<string, List<string>>();
            allPermissions.Select(d => d.PARENTALIAS).Distinct().ToList().ForEach(d =>
            {
                result.Add(d, allPermissions.Where(p => p.PARENTALIAS.Equals(d)).Select(e => e.RELATIONALIAS).ToList());
            });

            return result;
        }

        public Dictionary<string, List<string>> GetPermissionMatrix(string userName, string parentPermission, string permission, List<string> permissions)
        {
            var result = GetPermissionMatrixAsync(userName, parentPermission,permission,permissions).GetAwaiter().GetResult();
            return result;
        }

        

        


    }
}