using MoodleOps.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Application.Interfaces
{
    public interface IAuditService
    {
        Task<long> LogAsync(AuditLogDto dto, CancellationToken cancellationToken);
    }
}
