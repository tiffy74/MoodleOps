using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Application.DTOs
{
    public class GatewayResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string RawResponse { get; set; } = string.Empty;
    }
}
