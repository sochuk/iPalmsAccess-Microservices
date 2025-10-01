using iPalmsAccess.MillReceivingService.Models;
using iPalmsAccess.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using iPalmsAccess.Entity.FileStorage.Context;

namespace iPalmsAccess.MillReceivingService.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/millreceiving/[controller]")]
    public class GradingController : ControllerBase
    {
        private readonly iPalmsAccess.MillReceivingService.Services.GradingService _gradingService;
        private readonly ILogger<GradingController> _logger;
        private bool _useHOServer = false;

        public GradingController(
          iPalmsAccess.MillReceivingService.Services.GradingService gradingService,
          ILogger<GradingController> logger)
        {
            _gradingService = gradingService;
            _logger = logger;
        }

        [HttpGet("getMgradingQty")]
        public async Task<ActionResult<ApiResponse<List<MGradingResponse>>>> GetMgradingQty()
        {
            try
            {
                var response = await _gradingService.GetMGRADINGQUALITYListAsync(_useHOServer);

                return Ok(new ApiResponse<List<MGradingResponse>>
                {
                    Success = true,
                    Message = "Success",
                    Data = response
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "getMgradingQty failed fetch");
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }

        // New: GET grading list online
        [HttpGet("list")]
        public async Task<ActionResult<ApiResponse<List<GradingListItemResponse>>>> GetGradingList(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? status,
            [FromQuery] string? spbno,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var data = await _gradingService.GetGradingListAsync(_useHOServer, startDate, endDate, status, spbno, page, pageSize);
                return Ok(new ApiResponse<List<GradingListItemResponse>>
                {
                    Success = true,
                    Message = "Success",
                    Data = data
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetGradingList failed");
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }

        [HttpGet("detail/{id}")]
        public async Task<ActionResult<ApiResponse<GradingDetailResponse>>> GetGradingDetail([FromRoute] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Id is required" });
            }

            try
            {
                var detail = await _gradingService.GetGradingDetailAsync(_useHOServer, id);
                if (detail == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Grading not found" });
                }

                return Ok(new ApiResponse<GradingDetailResponse>
                {
                    Success = true,
                    Message = "Success",
                    Data = detail
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetGradingDetail failed");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }

        [HttpGet("image/{id}/{qlyCatId}")]
        public async Task<ActionResult<ApiResponse<GradingImageDetailResponse>>> GetGradingImageDetail([FromRoute] string id, [FromRoute] byte qlyCatId)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Id is required" });
            }

            try
            {
                var detail = await _gradingService.GetGradingImageDetailAsync(_useHOServer, id, qlyCatId);
                if (detail == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Image not found" });
                }

                return Ok(new ApiResponse<GradingImageDetailResponse>
                {
                    Success = true,
                    Message = "Success",
                    Data = detail
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetGradingImageDetail failed");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }
        [HttpPost("uploadalldata")]
        public async Task<ActionResult<ApiResponse<BulkUploadResult>>> UploadAllData([FromBody] BulkGradingUploadRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Request body is required" });
            }

            try
            {
                var result = await _gradingService.BulkUploadGradingAsync(request, _useHOServer);
                return Ok(new ApiResponse<BulkUploadResult>
                {
                    Success = true,
                    Message = "Bulk upload processed",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UploadAllData failed");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }
        [HttpPost("uploadimages")]
        public async Task<ActionResult<ApiResponse<BulkImageUploadResult>>> UploadImages([FromBody] BulkImageUploadRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Request body is required" });
            }

            try
            {
                var result = await _gradingService.BulkUploadGradingImagesAsync(request, _useHOServer);
                return Ok(new ApiResponse<BulkImageUploadResult>
                {
                    Success = true,
                    Message = "Bulk image upload processed",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UploadImages failed");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }
    }
}
