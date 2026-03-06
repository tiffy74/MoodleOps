using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Contracts.Common
{
    public class ApiResultResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
