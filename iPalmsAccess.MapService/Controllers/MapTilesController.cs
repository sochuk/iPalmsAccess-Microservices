using iPalmsAccess.MapService.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace iPalmsAccess.MapService.Controllers
{
    [Route("api/map")]
    [ApiController]
    public class MapTilesController : ControllerBase
    {
        private readonly MapTilesService _maptilesService;

        public MapTilesController(MapTilesService mbtilesService)
        {
            _maptilesService = mbtilesService;
        }

        [HttpGet("estates")]
        public IActionResult GetAvailableEstates()
        {
            try
            {
                var estates = _maptilesService.GetAvailableEstates();
                return Ok(estates);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet("{estate}/metadata")]
        public IActionResult GetMetadata(string estate)
        {
            try
            {
                var metadata = _maptilesService.GetMetadata(estate);
                return Ok(metadata);
            }
            catch (FileNotFoundException)
            {
                return NotFound($"Map of '{estate}' not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet("{estate}/tiles/{z}/{x}/{y}.png")]
        public IActionResult GetTile(string estate, int z, int x, int y)
        {
            try
            {
                var tileData = _maptilesService.GetTile(estate, z, x, y);
                if (tileData == null)
                {
                    return NotFound();
                }
                return File(tileData, "image/png");
            }
            catch (FileNotFoundException)
            {
                return NotFound($"Map of '{estate}' not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
