using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ScdScheduleInstance
{
    public Guid Id { get; set; }

    public Guid ScheduleTypeId { get; set; }

    public DateTime CreationTime { get; set; }

    public string Title { get; set; } = null!;

    public bool IsActive { get; set; }

    public string Description { get; set; } = null!;

    public string Data { get; set; } = null!;

    public string ScheduleData { get; set; } = null!;

    public byte RetryCount { get; set; }

    public int RetryWaitSeconds { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public DateTime NextExecutionTime { get; set; }

    public bool? IsManual { get; set; }

    public virtual ICollection<ScdScheduleLog> ScdScheduleLogs { get; set; } = new List<ScdScheduleLog>();

    public virtual ScdScheduleType ScheduleType { get; set; } = null!;
}
