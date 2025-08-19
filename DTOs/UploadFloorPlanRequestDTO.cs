using Microsoft.AspNetCore.Http;

namespace HygieneMonitoringApi.DTOs
{
    public class UploadFloorPlanRequestDTO
    {
        public IFormFile File { get; set; } =default!;
    }
}