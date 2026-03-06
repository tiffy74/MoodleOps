using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Domain.Enums
{
    public enum OperationType
    {
        Unknown = 0,
        SearchUsers = 1,
        GetUserDetails = 2,
        GetCourseDetails = 3,
        EnrolUser = 4,
        UnenrolUser = 5,
        DisableAccess = 6,
        EnableAccess = 7,
        SyncUser = 8,
        SyncCourse = 9
    }
}
