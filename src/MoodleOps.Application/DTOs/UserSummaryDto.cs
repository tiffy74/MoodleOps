using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Application.DTOs
{
    public class UserSummaryDto
    {
        public int MoodleUserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsSuspended { get; set; }
    }
}
