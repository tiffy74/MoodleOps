using MoodleOps.Application.DTOs;
using MoodleOps.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IMoodleGateway _moodleGateway;

        public UserService(IMoodleGateway moodleGateway)
        {
            _moodleGateway = moodleGateway;
        }

        public async Task<IReadOnlyList<UserSummaryDto>> SearchUsersAsync(string query, CancellationToken cancellationToken)
        {
            var users = await _moodleGateway.SearchUsersAsync(query, cancellationToken);

            return users.Select(x => new UserSummaryDto
            {
                MoodleUserId = x.MoodleUserId,
                Username = x.Username,
                FullName = x.FullName,
                Email = x.Email,
                IsSuspended = x.IsSuspended
            }).ToList();
        }

        public async Task<UserDetailDto?> GetUserDetailAsync(int moodleUserId, CancellationToken cancellationToken)
        {
            var user = await _moodleGateway.GetUserByIdAsync(moodleUserId, cancellationToken);
            if (user is null)
                return null;

            var enrolments = await _moodleGateway.GetUserEnrolmentsAsync(moodleUserId, cancellationToken);

            return new UserDetailDto
            {
                MoodleUserId = user.MoodleUserId,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                IsSuspended = user.IsSuspended,
                Enrolments = enrolments.Select(e => new UserEnrolmentDto
                {
                    MoodleCourseId = e.MoodleCourseId,
                    CourseFullName = e.CourseFullName,
                    CourseShortName = e.CourseShortName,
                    EnrolmentMethod = e.EnrolmentMethod,
                    RoleName = e.RoleName,
                    IsActive = e.IsActive
                }).ToList()
            };
        }
    }
}
