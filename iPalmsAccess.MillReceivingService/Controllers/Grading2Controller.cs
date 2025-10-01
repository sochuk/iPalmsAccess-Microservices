using AutoMapper;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.FileStorage.Context;
using iPalmsAccess.Entity.FileStorage.Models;
using iPalmsAccess.Entity.Models;
using iPalmsAccess.MillReceivingService.Filter;
using iPalmsAccess.MillReceivingService.Mapper;
using iPalmsAccess.MillReceivingService.Models;
using iPalmsAccess.MillReceivingService.Services;
using iPalmsAccess.Shared.Base;
using iPalmsAccess.Shared.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace iPalmsAccess.MillReceivingService.Controllers
{
    [Route("api/millreceiving/[controller]")]
    [ApiController]
    public class Grading2Controller : ViewModelController<TGRADING, VMGrading, MapperGrading, PMSContextEstate, FilterGrading, GradingService2>
    {
       
        public Grading2Controller(PMSContextEstate context, AuditContext auditContext,FileStorageContext fileStorageContext, GradingService2 service, IMapper mapper, AuthorizationService authorizationService) : base(context, auditContext, service, mapper, authorizationService)
        {
            
        }

        protected override void SetEntityMapper()
        {
            _entityMapper = new MapperGrading(_mapper, _context,_service.FileStorageContext);
        }


        [HttpPost("UploadImage")]
        public IActionResult UploadImage([FromBody]TGRADINGIMAGE image)
        {
            try 
            {
                var token = DecodeToken();
                return Ok(_service.UploadImage(image, token.UserName, token.DeviceID));
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpPost("UploadImages")]
        public IActionResult UploadImages([FromBody] List<TGRADINGIMAGE> images)
        {
            try
            {
                var token = DecodeToken();
                return Ok(_service.UploadImages(images, token.UserName, token.DeviceID));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
