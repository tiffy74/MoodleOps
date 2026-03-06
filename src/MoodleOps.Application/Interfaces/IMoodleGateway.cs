using MoodleOps.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Application.Interfaces
{
    public interface IMoodleGateway
    {
        Task<IReadOnlyList<MoodleUserDto>> SearchUsersAsync(string query, CancellationToken cancellationToken);
        Task<MoodleUserDto?> GetUserByIdAsync(int moodleUserId, CancellationToken cancellationToken);
        Task<IReadOnlyList<MoodleUserEnrolmentDto>> GetUserEnrolmentsAsync(int moodleUserId, CancellationToken cancellationToken);
        Task<GatewayResult> UnenrolUserAsync(int moodleUserId, int moodleCourseId, CancellationToken cancellationToken);
        Task<GatewayResult> DisableUserAccessAsync(int moodleUserId, int moodleCourseId, CancellationToken cancellationToken);
    }
}
