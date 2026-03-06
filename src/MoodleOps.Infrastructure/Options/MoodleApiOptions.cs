using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Infrastructure.Options
{
    public class MoodleApiOptions
    {
        public const string SectionName = "MoodleApi";
        public string BaseUrl { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
