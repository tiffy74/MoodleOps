using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Domain.Entities
{
    public class MoodleConnectionSetting
    {
        public int Id { get; set; }
        public string BaseUrl { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
