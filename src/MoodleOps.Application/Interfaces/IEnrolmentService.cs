using MoodleOps.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Application.Interfaces
{
    public interface IEnrolmentService
    {
        Task<OperationResultDto> ManageEnrolmentAsync(
            int moodleUserId,
            int moodleCourseId,
            string action,
            string performedBy,
            string notes,
            CancellationToken cancellationToken);
    }
}
