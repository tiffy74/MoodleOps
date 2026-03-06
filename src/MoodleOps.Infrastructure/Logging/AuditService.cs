using MoodleOps.Application.DTOs;
using MoodleOps.Application.Interfaces;
using MoodleOps.Domain.Entities;
using MoodleOps.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Infrastructure.Logging
{
    public class AuditService : IAuditService
    {
        private readonly MoodleOpsDbContext _dbContext;

        public AuditService(MoodleOpsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<long> LogAsync(AuditLogDto dto, CancellationToken cancellationToken)
        {
            var entity = new OperationLog
            {
                TimestampUtc = DateTime.UtcNow,
                PerformedBy = dto.PerformedBy,
                OperationType = dto.OperationType,
                Status = dto.Status,
                EntityType = dto.EntityType,
                EntityIdentifier = dto.EntityIdentifier,
                MoodleUserId = dto.MoodleUserId,
                MoodleCourseId = dto.MoodleCourseId,
                RequestJson = dto.RequestJson,
                ResponseJson = dto.ResponseJson,
                Message = dto.Message
            };

            _dbContext.OperationLogs.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
