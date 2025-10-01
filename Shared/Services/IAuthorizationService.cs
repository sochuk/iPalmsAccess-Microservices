//using iPalmsAccess.Entity.AM.Models;
//using iPalmsAccess.Entity.Models;
//using iPalmsAccess.Shared.Models;
//using iPalmsAccess.Shared.ViewModel;
//using System.Linq.Expressions;

//namespace iPalmsAccess.Shared.Services
//{
//    public interface IAuthorizationService
//    {
//        Task<List<USERACCESS>> GetAuthorizedMenuAsync(string userName, string parentId, string menuId, List<string> menuIds, bool useHOServer);
//        List<USERACCESS> GetAuthorizedMenu(string userName, string parentId, string menuId, List<string> menuIds, bool useHOServer);
//        Task<List<VUNIT>> GetAuthorizedUnitsAsync(string userName, string unitId, bool useHOServer);
//        Task<List<VUNIT>> GetAuthorizedUnitByUserName(string userName, string unitStructureId, string unitId, bool useHOServer);
//        Task<List<VDIVISI>> GetAuthorizedDivisionsAsync(string userName, string unitId, string divisiId, bool useHOServer);
//        Task<List<VDIVISI>> GetAuthorizedDivisiByUserName(string userName, string unitStructureId, string unitId, string divisiId, bool useHOServer);
//        Task<Expression<Func<VDIVISI, bool>>> GetFilterDivisiByUserName(string userName, string unitStructureId, string unitId, string divisiId, bool useHOServer);
//        Task<List<VMUnitStructure>> GetAuthorizedUnitStructuresByUserName(string userName, string unitStructureId, bool useHOServer);
//        List<string> GetLocationId(string userName, bool useHOServer, out bool allLocations);
//        VAMUSER GetUserInfo(string userNameorEmail, bool useHOServer);
//        Task<Dictionary<string, List<string>>> GetPermissionMatrixAsync(string userName, string parentPermission, string permission, List<string> permissions, bool useHOServer);
//        Dictionary<string, List<string>> GetPermissionMatrix(string userName, string parentPermission, string permission, List<string> permissions, bool useHOServer);
//    }
//}