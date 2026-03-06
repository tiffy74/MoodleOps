using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Contracts.Users
{
    public class UserDetailResponse
    {
        public int MoodleUserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsSuspended { get; set; }
        public List<UserEnrolmentResponse> Enrolments { get; set; } = [];
    }
}
