using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Target
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string? Title { get; set; }

    public int? AttendingType { get; set; }

    public int? TargetType { get; set; }

    public Guid? UserId { get; set; }

    public Guid? TeamId { get; set; }

    public Guid? PipelineId { get; set; }

    public Guid? PipelineStageId { get; set; }

    public Guid? ActivityTypeId { get; set; }

    public int? PeriodType { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? ValueType { get; set; }

    public int? Count { get; set; }

    public decimal? Amount { get; set; }

    public DateTime? RegisterTime { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public Guid? OwnerId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual Prmuser? User { get; set; }
}
