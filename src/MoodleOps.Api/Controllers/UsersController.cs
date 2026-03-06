using Microsoft.AspNetCore.Mvc;
using MoodleOps.Application.Interfaces;
using MoodleOps.Contracts.Users;

namespace MoodleOps.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<UserSummaryResponse>>> Search([FromQuery] string query, CancellationToken cancellationToken)
        {
            var result = await _userService.SearchUsersAsync(query, cancellationToken);

            return Ok(result.Select(x => new UserSummaryResponse
            {
                MoodleUserId = x.MoodleUserId,
                Username = x.Username,
                FullName = x.FullName,
                Email = x.Email,
                IsSuspended = x.IsSuspended
            }).ToList());
        }

        [HttpGet("{moodleUserId:int}")]
        public async Task<ActionResult<UserDetailResponse>> Get(int moodleUserId, CancellationToken cancellationToken)
        {
            var result = await _userService.GetUserDetailAsync(moodleUserId, cancellationToken);
            if (result is null)
                return NotFound();

            return Ok(new UserDetailResponse
            {
                MoodleUserId = result.MoodleUserId,
                Username = result.Username,
                FullName = result.FullName,
                Email = result.Email,
                IsSuspended = result.IsSuspended,
                Enrolments = result.Enrolments.Select(e => new UserEnrolmentResponse
                {
                    MoodleCourseId = e.MoodleCourseId,
                    CourseFullName = e.CourseFullName,
                    CourseShortName = e.CourseShortName,
                    EnrolmentMethod = e.EnrolmentMethod,
                    RoleName = e.RoleName,
                    IsActive = e.IsActive
                }).ToList()
            });
        }
    }
}
