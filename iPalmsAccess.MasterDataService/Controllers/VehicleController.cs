using AutoMapper;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.FileStorage.Context;
using iPalmsAccess.Entity.Models;
using iPalmsAccess.masterdataService.Mapper;
using iPalmsAccess.MasterDataService.Filter;
using iPalmsAccess.MasterDataService.Mapper;
using iPalmsAccess.MasterDataService.Models;
using iPalmsAccess.MasterDataService.Services;
using iPalmsAccess.Shared.Base;
using iPalmsAccess.Shared.Models;
using iPalmsAccess.Shared.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace iPalmsAccess.MasterDataService.Controllers
{
    [Route("api/masterdata/[controller]")]
    [ApiController]
    public class VehicleController : ViewModelController<MVEHICLE,VMVehicle,MapperVMVehicle, PMSContextEstate, FilterVehicle, VehicleService>
    {
        public VehicleController(PMSContextEstate context, AuditContext auditContext,VehicleService service, IMapper mapper, AuthorizationService authorizationService) : base(context, auditContext, service, mapper, authorizationService)
        {
          
        }

        protected override void SetEntityMapper()
        {
            _entityMapper = new MapperVMVehicle(_mapper, _context);

        }
        protected override IEnumerable<SelectOptionItem> ConvertEntityToSelectOption(IEnumerable<MVEHICLE> entities)
        {
            return entities == null ? new List<SelectOptionItem>() : entities.Select(d => new SelectOptionItem { Id = d.ID, Text = $"{d.CODE} - {d.NAME}" });
        }

        [HttpGet("download")]
        public IActionResult Download(DateTime? ModifiedAfter, string unitId="", int version=0, bool initial=false)
        {
            try
            {
                var token = DecodeToken();
                return Ok(_service.DownloadForMobile(token.UserName, token.DeviceID, ModifiedAfter, unitId, version, initial));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }
    }
}
