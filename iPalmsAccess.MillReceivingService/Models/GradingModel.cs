namespace iPalmsAccess.MillReceivingService.Models
{

    public class MGradingResponse
    {
        public string? groupId { get; set; }
        public string? groupName { get; set; }
        public int? groupOrder { get; set; }
        public virtual List<MGradingQualityResponse> gradingQtyList { get; set; } = new List<MGradingQualityResponse>();
    }

    public class MGradingQualityResponse
    {
        public int? id { get; set; }
        public string? name { get; set; }
        public string? prod { get; set; }
        public decimal? maxQty { get; set; }
        public string? uom { get; set; }
        public int? order { get; set; }
        public bool? active { get; set; }
    }

    // Bulk upload DTOs
    public class BulkGradingUploadRequest
    {
        public List<GradingUploadDto> gradingData { get; set; } = new();
    }

    public class GradingUploadDto
    {
        public string id { get; set; } = string.Empty;
        public string spbno { get; set; } = string.Empty;
        public DateTime? date { get; set; }
        public string? status { get; set; }
        public DateTime? updated { get; set; }
        public List<GradingUploadItemDto> itemList { get; set; } = new();
    }

    public class GradingUploadItemDto
    {
        public byte qlyCatId { get; set; }
        public double value { get; set; }
    }

    public class BulkUploadResult
    {
        public int total { get; set; }
        public int updated { get; set; }
        public int inserted { get; set; }
        public int failed { get; set; }
        public List<BulkUploadItemResult> results { get; set; } = new();
    }

    public class BulkUploadItemResult
    {
        public string id { get; set; } = string.Empty;
        public bool success { get; set; }
        public string message { get; set; } = string.Empty;
        public string action { get; set; } = string.Empty; // insert/update
    }

    // New: Grading list response DTO
    public class GradingListItemResponse
    {
        public string id { get; set; } = string.Empty;
        public string spbno { get; set; } = string.Empty;
        public DateTime date { get; set; }
        public string status { get; set; } = string.Empty;
        public DateTime updated { get; set; }
        public DateTime? uploadedImage { get; set; }
        public int itemCount { get; set; }
    }

    // New: Grading detail response DTO - matches TGrading JSON structure
    public class GradingDetailResponse
    {
        public string id { get; set; } = string.Empty;
        public string spbno { get; set; } = string.Empty;
        public DateTime? date { get; set; }
        public string status { get; set; } = string.Empty;
        public DateTime? updated { get; set; }
        public List<GradingItemDetailResponse> itemList { get; set; } = new();
    }

    public class GradingItemDetailResponse
    {
        public string prodQlyId { get; set; } = string.Empty;
        public byte qlyCatId { get; set; }
        public double value { get; set; }
    }

    // Image upload DTOs
    public class BulkImageUploadRequest
    {
        public List<GradingImageUploadDto> images { get; set; } = new();
    }

    public class GradingImageUploadDto
    {
        public string id { get; set; } = string.Empty;
        public byte qlyCatId { get; set; }
        public decimal? longitude { get; set; }
        public decimal? latitude { get; set; }
        public string base64 { get; set; } = string.Empty;
    }

    // New: Image detail response DTO for online grading
    public class GradingImageDetailResponse
    {
        public string id { get; set; } = string.Empty;
        public byte qlyCatId { get; set; }
        public decimal? longitude { get; set; }
        public decimal? latitude { get; set; }
        public DateTime? uploaded { get; set; }
        public string? base64 { get; set; }
    }

    public class BulkImageUploadResult
    {
        public int total { get; set; }
        public int uploaded { get; set; }
        public int failed { get; set; }
        public List<BulkImageUploadItemResult> results { get; set; } = new();
    }
    public class BulkImageUploadItemResult
    {
        public string id { get; set; } = string.Empty;
        public byte qlyCatId { get; set; }
        public bool success { get; set; }
        public string message { get; set; } = string.Empty;
    }
}
