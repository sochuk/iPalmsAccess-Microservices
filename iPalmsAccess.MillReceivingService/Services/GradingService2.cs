using AutoMapper;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.FileStorage.Context;
using iPalmsAccess.Entity.FileStorage.Models;
using iPalmsAccess.Entity.Models;
using iPalmsAccess.Shared.Base;
using iPalmsAccess.Shared.Models;
using iPalmsAccess.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace iPalmsAccess.MillReceivingService.Services
{
    public class GradingService2 : BaseService<TGRADING, PMSContextEstate>
    {

        private readonly FileStorageContext _fileStorageContext;


        public GradingService2(PMSContextEstate ctx, AuditContext auditContext, FileStorageContext fileStorageContext, AuthorizationService authorizationService, IMapper mapper) : base(ctx, auditContext, authorizationService, mapper)
        {
            _fileStorageContext = fileStorageContext;
        }
        public FileStorageContext FileStorageContext { get => _fileStorageContext; }
        public override BulkUploadResponse Upload(List<TGRADING> entities, string userName, string deviceId)
        {
            
            var result = base.Upload(entities, userName, deviceId);
            foreach (var grading in entities)
            {
                foreach(var item in grading.TGRADINGITEMS)
                {
                    item.PRODQLYID = grading.ID;
                }
                try
                {
                    var checkIfExist = _context.TGRADING.Where(d=>d.ID == grading.ID).Count() > 0;
                    if (checkIfExist)
                    {
                        Insert(grading, true, userName, out _);
                    }
                    else
                    {
                        Update(grading, true, userName);
                    }
                    result.Success.Add(new UploadSuccessResponse { Id = grading.ID,NewId=grading.ID });
                }
                catch (Exception ex)
                {
                    result.Errors.Add(new UploadErrorResponse { Id = grading.ID, Message = ex.Message });
                }
            }
            return result;
        }

        public override TGRADING GetEntityById(string userName, string Id)
        {
            return _context.TGRADING.Include(d => d.TGRADINGITEMS).FirstOrDefault(d => d.ID.Equals(Id));
        }

        public UploadSuccessResponse UploadImage(TGRADINGIMAGE image, string userName, string deviceId)
        {
            try
            {
                image.UPLOADED = DateTime.Now;

                var isExists = _fileStorageContext.TGRADINGIMAGE.Where(d => d.ID.Equals(image.ID) && d.QLYCATID.Equals(image.QLYCATID)).Any();
                if (isExists)
                {
                    _fileStorageContext.Update(image);
                }
                else
                {
                    _fileStorageContext.Add(image);
                }
                _fileStorageContext.SaveChanges();
                return new UploadSuccessResponse { Id = $"{image.ID}-{image.QLYCATID}",NewId = $"{image.ID}-{image.QLYCATID}" };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public BulkUploadResponse UploadImages(List<TGRADINGIMAGE> images, string userName, string deviceId)
        {
            var response = new BulkUploadResponse();
            try
            {

                foreach (var image in images)
                {
                    try
                    {
                        response.Success.Add(UploadImage(image, userName, deviceId));
                    }
                    catch (Exception ex)
                    {
                        response.Errors.Add(new UploadErrorResponse { Id = $"{image.ID}-{image.QLYCATID}", Message = ex.Message });
                    }
                }
                return response;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }
    }
}
