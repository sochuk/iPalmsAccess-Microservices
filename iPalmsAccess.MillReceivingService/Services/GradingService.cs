using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.Models;
using iPalmsAccess.MillReceivingService.Models;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Entity.FileStorage.Context;
using iPalmsAccess.Entity.FileStorage.Models;

namespace iPalmsAccess.MillReceivingService.Services
{
    public class GradingService
    {
        protected readonly PMSContextEstate _pmsContext;
        protected readonly PMSContextHO _pmsContextHO;
        private readonly ILogger<GradingService> _logger;
        private readonly FileStorageContext _fsEstate;

        public GradingService(PMSContextEstate pmsContext, 
            PMSContextHO pmsContextHO, 
            ILogger<GradingService> logger,
            FileStorageContext fsEstate) 
        {
            _pmsContext = pmsContext;
            _pmsContextHO = pmsContextHO;
            _logger = logger;
            _fsEstate = fsEstate;
            
        }

        private PMSContext GetContext(bool useHOServer)
        {
            if (useHOServer)
                return _pmsContextHO;
            return _pmsContext;
        }

        private FileStorageContext GetFsContext(bool useHOServer)
        {
            return _fsEstate;
        }

        public async Task<List<MGradingResponse>> GetMGRADINGQUALITYListAsync(bool useHOServer)
        {
            var result = new List<MGradingResponse>();
            try
            {
                PMSContext context = GetContext(useHOServer);
                var gradingQualityList = await context.MGRADINGQUALITYGROUP
                 .OrderBy(group => group.ORDER)
                 .Select(group => new MGradingResponse
                 {
                     groupId = group.GROUPID,
                     groupName = group.NAME,
                     groupOrder = group.ORDER,
                     gradingQtyList = context.MGRADINGQUALITY
                         .Where(q => q.GROUPID == group.GROUPID).Where(q => q.ACTIVE == true)
                         .OrderBy(q => q.ORDER)
                         .Select(q => new MGradingQualityResponse
                         {
                             id = q.ID,
                             name = q.NAME,
                             prod = q.PROD,
                             maxQty = q.MAXQTY,
                             uom = q.UOM,
                             order = q.ORDER,
                             active = q.ACTIVE
                         }).ToList()
                 }).ToListAsync();

                result = gradingQualityList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetMGRADINGQUALITYListAsync");
                throw new Exception("An error occurred while fetching grading quality list.", ex);
            }
            _logger.LogInformation("GetMGRADINGQUALITYListAsync completed successfully.");
            return result;
        }

        public async Task<BulkUploadResult> BulkUploadGradingAsync(BulkGradingUploadRequest request, bool useHOServer)
        {
            var result = new BulkUploadResult();
            result.total = request.gradingData?.Count ?? 0;

            if (request.gradingData == null || request.gradingData.Count == 0)
            {
                return result;
            }

            PMSContext context = GetContext(useHOServer);
            using var trx = await context.Database.BeginTransactionAsync();
            try
            {
                foreach (var dto in request.gradingData)
                {
                    var itemResult = new BulkUploadItemResult { id = dto.id };
                    try
                    {
                        var grading = await context.TGRADING.Include(g => g.TGRADINGITEMS).FirstOrDefaultAsync(g => g.ID == dto.id);
                        if (grading == null)
                        {
                            grading = new TGRADING
                            {
                                ID = dto.id,
                                SPBNO = dto.spbno,
                                DATE = dto.date ?? DateTime.Now,
                                STATUS = dto.status ?? "D",
                                UPDATED = dto.updated ?? DateTime.Now,
                            };
                            await context.TGRADING.AddAsync(grading);
                            itemResult.action = "insert";
                        }
                        else
                        {
                            grading.SPBNO = string.IsNullOrWhiteSpace(dto.spbno) ? grading.SPBNO : dto.spbno;
                            if (dto.date.HasValue) grading.DATE = dto.date.Value;
                            if (!string.IsNullOrWhiteSpace(dto.status)) grading.STATUS = dto.status!;
                            grading.UPDATED = dto.updated ?? DateTime.Now;
                            context.TGRADING.Update(grading);
                            itemResult.action = "update";
                        }

                        var existingByCat = grading.TGRADINGITEMS.ToDictionary(x => x.QLYCATID, x => x);
                        foreach (var it in dto.itemList)
                        {
                            if (existingByCat.TryGetValue(it.qlyCatId, out var existing))
                            {
                                existing.VALUE = it.value;
                                context.TGRADINGITEM.Update(existing);
                            }
                            else
                            {
                                var newItem = new TGRADINGITEM
                                {
                                    PRODQLYID = grading.ID,
                                    QLYCATID = it.qlyCatId,
                                    VALUE = it.value
                                };
                                await context.TGRADINGITEM.AddAsync(newItem);
                            }
                        }

                        await context.SaveChangesAsync();
                        itemResult.success = true;
                        itemResult.message = "OK";
                    }
                    catch (Exception exItem)
                    {
                        _logger.LogError(exItem, "BulkUploadGradingAsync failed for id {Id}", dto.id);
                        itemResult.success = false;
                        itemResult.message = exItem.Message;
                        result.failed++;
                    }
                    finally
                    {
                        result.results.Add(itemResult);
                        if (itemResult.action == "insert" && itemResult.success) result.inserted++;
                        else if (itemResult.action == "update" && itemResult.success) result.updated++;
                    }
                }

                await trx.CommitAsync();
            }
            catch (Exception ex)
            {
                await trx.RollbackAsync();
                _logger.LogError(ex, "BulkUploadGradingAsync transaction failed");
                throw;
            }

            return result;
        }

        // New: List gradings with optional date range and paging
        public async Task<List<GradingListItemResponse>> GetGradingListAsync(bool useHOServer, DateTime? startDate, DateTime? endDate, string? status, string? spbno, int page = 1, int pageSize = 50)
        {
            PMSContext context = GetContext(useHOServer);

            var query = context.TGRADING.AsNoTracking().Include(g => g.TGRADINGITEMS).AsQueryable();

            if (startDate.HasValue)
            {
                var sd = startDate.Value.Date;
                query = query.Where(g => g.DATE >= sd);
            }
            if (endDate.HasValue)
            {
                var edNext = endDate.Value.Date.AddDays(1);
                query = query.Where(g => g.DATE < edNext);
            }
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(g => g.STATUS == status);
            if (!string.IsNullOrWhiteSpace(spbno))
                query = query.Where(g => g.SPBNO.Contains(spbno));

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;
            if (pageSize > 500) pageSize = 500;

            var skip = (page - 1) * pageSize;

            var list = await query
                .OrderByDescending(g => g.UPDATED)
                .Skip(skip)
                .Take(pageSize)
                .Select(g => new GradingListItemResponse
                {
                    id = g.ID,
                    spbno = g.SPBNO,
                    date = g.DATE,
                    status = g.STATUS,
                    updated = g.UPDATED,
                    uploadedImage = g.UPLOADEDIMAGE,
                    itemCount = g.TGRADINGITEMS.Count
                })
                .ToListAsync();

            return list;
        }

        public async Task<GradingDetailResponse?> GetGradingDetailAsync(bool useHOServer, string id)
        {
            PMSContext context = GetContext(useHOServer);

            var grading = await context.TGRADING
                .AsNoTracking()
                .Include(g => g.TGRADINGITEMS)
                .FirstOrDefaultAsync(g => g.ID == id);

            if (grading == null)
            {
                return null;
            }

            var detail = new GradingDetailResponse
            {
                id = grading.ID,
                spbno = grading.SPBNO,
                date = grading.DATE,
                status = grading.STATUS,
                updated = grading.UPDATED,
                itemList = grading.TGRADINGITEMS.Select(it => new GradingItemDetailResponse
                {
                    prodQlyId = it.PRODQLYID,
                    qlyCatId = (byte)it.QLYCATID,
                    value = it.VALUE
                }).ToList()
            };

            return detail;
        }

        public async Task<BulkImageUploadResult> BulkUploadGradingImagesAsync(BulkImageUploadRequest request, bool useHOServer)
        {
            var result = new BulkImageUploadResult { total = request.images?.Count ?? 0 };
            if (request.images == null || request.images.Count == 0)
            {
                return result;
            }

            var fs = GetFsContext(useHOServer);

            foreach (var img in request.images)
            {
                var item = new BulkImageUploadItemResult { id = img.id, qlyCatId = img.qlyCatId };
                try
                {
                    var entity = await fs.TGRADINGIMAGE.FindAsync(img.id, img.qlyCatId);
                    if (entity == null)
                    {
                        entity = new TGRADINGIMAGE
                        {
                            ID = img.id,
                            QLYCATID = img.qlyCatId,
                            LONGITUDE = img.longitude ?? null,
                            LATITUDE = img.latitude ?? null,
                            BASE64 = img.base64,
                            UPLOADED = DateTime.Now
                        };
                        await fs.TGRADINGIMAGE.AddAsync(entity);
                    }
                    else
                    {
                        entity.LONGITUDE = img.longitude ?? null;
                        entity.LATITUDE = img.latitude ?? null;
                        entity.BASE64 = img.base64;
                        entity.UPLOADED = DateTime.Now;
                        fs.TGRADINGIMAGE.Update(entity);
                    }

                    await fs.SaveChangesAsync();

                    var pms = GetContext(useHOServer);
                    var grading = await pms.TGRADING.FirstOrDefaultAsync(g => g.ID == img.id);
                    if (grading != null)
                    {
                        grading.UPLOADEDIMAGE = DateTime.Now;
                        pms.TGRADING.Update(grading);
                        await pms.SaveChangesAsync();
                    }

                    item.success = true;
                    item.message = "OK";
                    result.uploaded++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "BulkUploadGradingImagesAsync failed for {Id}-{Cat}", img.id, img.qlyCatId);
                    item.success = false;
                    item.message = ex.Message;
                    result.failed++;
                }
                finally
                {
                    result.results.Add(item);
                }
            }

            return result;
        }
        public async Task<GradingImageDetailResponse?> GetGradingImageDetailAsync(bool useHOServer, string id, byte qlyCatId)
        {
            var fs = GetFsContext(useHOServer);
            var entity = await fs.TGRADINGIMAGE.AsNoTracking().FirstOrDefaultAsync(x => x.ID == id && x.QLYCATID == qlyCatId);
            if (entity == null)
                return null;

            return new GradingImageDetailResponse
            {
                id = entity.ID,
                qlyCatId = entity.QLYCATID,
                longitude = entity.LONGITUDE ?? null,
                latitude = entity.LATITUDE ?? null,
                uploaded = entity.UPLOADED,
                base64 = entity.BASE64
            };
        }
    }
}
