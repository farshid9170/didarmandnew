using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ScdScheduleLog
{
    public Guid Id { get; set; }

    public Guid ScheduleInstanceId { get; set; }

    public DateTime ExecutionTime { get; set; }

    public byte AttemptNumber { get; set; }

    public bool IsSuccessful { get; set; }

    public int ReturnCode { get; set; }

    public string Message { get; set; } = null!;

    public virtual ScdScheduleInstance ScheduleInstance { get; set; } = null!;
}
