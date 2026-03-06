using Microsoft.AspNetCore.Mvc;
using MoodleOps.Application.Interfaces;
using MoodleOps.Contracts.Common;
using MoodleOps.Contracts.Enrolments;

namespace MoodleOps.Api.Controllers
{
    [ApiController]
    [Route("api/enrolments")]
    public class EnrolmentsController : ControllerBase
    {
        private readonly IEnrolmentService _enrolmentService;

        public EnrolmentsController(IEnrolmentService enrolmentService)
        {
            _enrolmentService = enrolmentService;
        }

        [HttpPost("manage")]
        public async Task<ActionResult<ApiResultResponse>> Manage(
            [FromBody] ManageEnrolmentRequest request,
            CancellationToken cancellationToken)
        {
            var performedBy = User.Identity?.Name ?? "Unknown";

            var result = await _enrolmentService.ManageEnrolmentAsync(
                request.MoodleUserId,
                request.MoodleCourseId,
                request.Action,
                performedBy,
                request.Notes,
                cancellationToken);

            return Ok(new ApiResultResponse
            {
                Success = result.Success,
                Message = result.Message
            });
        }
    }
}
