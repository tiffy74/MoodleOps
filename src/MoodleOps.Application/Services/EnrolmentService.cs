using MoodleOps.Application.DTOs;
using MoodleOps.Application.Interfaces;
using MoodleOps.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MoodleOps.Application.Services
{
    public class EnrolmentService : IEnrolmentService
    {
        private readonly IMoodleGateway _moodleGateway;
        private readonly IAuditService _auditService;

        public EnrolmentService(IMoodleGateway moodleGateway, IAuditService auditService)
        {
            _moodleGateway = moodleGateway;
            _auditService = auditService;
        }

        public async Task<OperationResultDto> ManageEnrolmentAsync(
            int moodleUserId,
            int moodleCourseId,
            string action,
            string performedBy,
            string notes,
            CancellationToken cancellationToken)
        {
            GatewayResult gatewayResult;
            OperationType operationType;

            var requestJson = JsonSerializer.Serialize(new
            {
                moodleUserId,
                moodleCourseId,
                action,
                notes
            });

            switch (action.Trim().ToLowerInvariant())
            {
                case "unenrol":
                    operationType = OperationType.UnenrolUser;
                    gatewayResult = await _moodleGateway.UnenrolUserAsync(moodleUserId, moodleCourseId, cancellationToken);
                    break;

                case "disable":
                    operationType = OperationType.DisableAccess;
                    gatewayResult = await _moodleGateway.DisableUserAccessAsync(moodleUserId, moodleCourseId, cancellationToken);
                    break;

                default:
                    return new OperationResultDto
                    {
                        Success = false,
                        Message = $"Unsupported action '{action}'."
                    };
            }

            await _auditService.LogAsync(new AuditLogDto
            {
                PerformedBy = performedBy,
                OperationType = operationType,
                Status = gatewayResult.Success ? OperationStatus.Success : OperationStatus.Failed,
                EntityType = "Enrolment",
                EntityIdentifier = $"{moodleUserId}:{moodleCourseId}",
                MoodleUserId = moodleUserId,
                MoodleCourseId = moodleCourseId,
                RequestJson = requestJson,
                ResponseJson = gatewayResult.RawResponse,
                Message = gatewayResult.Message
            }, cancellationToken);

            return new OperationResultDto
            {
                Success = gatewayResult.Success,
                Message = gatewayResult.Message
            };
        }
    }
}
