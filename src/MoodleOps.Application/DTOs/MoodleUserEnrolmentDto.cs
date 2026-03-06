using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Application.DTOs
{
    public class MoodleUserEnrolmentDto
    {
        public int MoodleCourseId { get; set; }
        public string CourseFullName { get; set; } = string.Empty;
        public string CourseShortName { get; set; } = string.Empty;
        public string EnrolmentMethod { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
