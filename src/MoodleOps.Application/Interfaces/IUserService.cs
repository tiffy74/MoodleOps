using MoodleOps.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Application.Interfaces
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserSummaryDto>> SearchUsersAsync(string query, CancellationToken cancellationToken);
        Task<UserDetailDto?> GetUserDetailAsync(int moodleUserId, CancellationToken cancellationToken);
    }
}
