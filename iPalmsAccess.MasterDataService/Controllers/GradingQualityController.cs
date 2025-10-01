using AutoMapper;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.FileStorage.Context;
using iPalmsAccess.Entity.Models;
using iPalmsAccess.masterdataService.Services;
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
    public class GradingQualityController : EntityController<MGRADINGQUALITY, PMSContextEstate, FilterGradingQuality, GradingQualityService>
    {
        public GradingQualityController(PMSContextEstate context, AuditContext auditContext,GradingQualityService service, IMapper mapper, AuthorizationService authorizationService) : base(context, auditContext, service, mapper, authorizationService)
        {
          
        }

       
        [HttpGet("groupedgradingqualities")]
        public IActionResult GetGroupedGradingQualities()
        {
            try
            {
                var token = DecodeToken();
                return Ok(_service.GetListGroupedGradingQuality());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }
    }
}
