using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Contracts.Enrolments
{
    public class ManageEnrolmentRequest
    {
        public int MoodleUserId { get; set; }
        public int MoodleCourseId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
