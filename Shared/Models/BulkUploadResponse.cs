using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iPalmsAccess.Shared.Models
{
    public class BulkUploadResponse
    {
        public string SessionID { get; set; }
        public List<UploadErrorResponse> Errors { get; set; }
        public List<UploadErrorResponse> Warnings { get; set; }
        public List<UploadSuccessResponse> Success { get; set; }

        public BulkUploadResponse()
        {
            Errors = new List<UploadErrorResponse>();
            Warnings = new List<UploadErrorResponse>();
            Success = new List<UploadSuccessResponse>();
        }
    }


    public class UploadSuccessResponse
    {
        public string Id { get; set; } = string.Empty;
        public string NewId { get; set; } = string.Empty;
    }

    public class UploadErrorResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
