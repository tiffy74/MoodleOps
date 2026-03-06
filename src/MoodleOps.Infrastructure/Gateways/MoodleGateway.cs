using MoodleOps.Application.DTOs;
using MoodleOps.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Infrastructure.Gateways
{
    public class MoodleGateway : IMoodleGateway
    {
        public Task<IReadOnlyList<MoodleUserDto>> SearchUsersAsync(string query, CancellationToken cancellationToken)
        {
            IReadOnlyList<MoodleUserDto> results =
            [
                new MoodleUserDto
            {
                MoodleUserId = 1,
                Username = "demo.student",
                FullName = "Demo Student",
                Email = "demo.student@example.com",
                IsSuspended = false
            }
            ];

            return Task.FromResult(results);
        }

        public Task<MoodleUserDto?> GetUserByIdAsync(int moodleUserId, CancellationToken cancellationToken)
        {
            MoodleUserDto result = new()
            {
                MoodleUserId = moodleUserId,
                Username = "demo.student",
                FullName = "Demo Student",
                Email = "demo.student@example.com",
                IsSuspended = false
            };

            return Task.FromResult<MoodleUserDto?>(result);
        }

        public Task<IReadOnlyList<MoodleUserEnrolmentDto>> GetUserEnrolmentsAsync(int moodleUserId, CancellationToken cancellationToken)
        {
            IReadOnlyList<MoodleUserEnrolmentDto> results =
            [
                new MoodleUserEnrolmentDto
            {
                MoodleCourseId = 101,
                CourseFullName = "Example Course",
                CourseShortName = "EX101",
                EnrolmentMethod = "manual",
                RoleName = "student",
                IsActive = true
            }
            ];

            return Task.FromResult(results);
        }

        public Task<GatewayResult> UnenrolUserAsync(int moodleUserId, int moodleCourseId, CancellationToken cancellationToken)
        {
            return Task.FromResult(new GatewayResult
            {
                Success = true,
                Message = $"User {moodleUserId} unenrolled from course {moodleCourseId}.",
                RawResponse = "{}"
            });
        }

        public Task<GatewayResult> DisableUserAccessAsync(int moodleUserId, int moodleCourseId, CancellationToken cancellationToken)
        {
            return Task.FromResult(new GatewayResult
            {
                Success = true,
                Message = $"User {moodleUserId} disabled for course {moodleCourseId}.",
                RawResponse = "{}"
            });
        }
    }
}
