using MoodleOps.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Domain.Entities
{
    public class OperationLog
    {
        public long Id { get; set; }
        public DateTime TimestampUtc { get; set; }
        public string PerformedBy { get; set; } = string.Empty;
        public OperationType OperationType { get; set; }
        public OperationStatus Status { get; set; }
        public string EntityType { get; set; } = string.Empty;
        public string EntityIdentifier { get; set; } = string.Empty;
        public int? MoodleUserId { get; set; }
        public int? MoodleCourseId { get; set; }
        public string RequestJson { get; set; } = string.Empty;
        public string ResponseJson { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
