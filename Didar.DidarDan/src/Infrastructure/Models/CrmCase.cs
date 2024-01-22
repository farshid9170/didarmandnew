using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmCase
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid ContactId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime DueDate { get; set; }

    public DateTime CreateTime { get; set; }

    public DateTime InProgressTime { get; set; }

    public DateTime DoneTime { get; set; }

    public Guid OwnerId { get; set; }

    public Guid CreatorId { get; set; }

    public byte Status { get; set; }

    public bool IsDeleted { get; set; }

    public byte CaseType { get; set; }

    public string Color { get; set; } = null!;

    public Guid DealId { get; set; }

    public Guid PipelineStageId { get; set; }

    public Guid PipelineId { get; set; }

    public DateTime PipelineChangeTime { get; set; }

    public Guid CaseCategoryId { get; set; }

    public short Priority { get; set; }

    public int Code { get; set; }

    public string ResultNote { get; set; } = null!;

    public string OtherContactIds { get; set; } = null!;

    public DateTime LastUpdateTime { get; set; }

    public byte VisibilityType { get; set; }

    public DateTime? NextActivityDate { get; set; }

    public DateTime? LastActivityUpdateTime { get; set; }

    public Guid LabelId { get; set; }

    public string Fields { get; set; } = null!;

    public byte[] Rv { get; set; } = null!;

    public Guid PersonId { get; set; }

    public Guid CompanyId { get; set; }

    public short Origination { get; set; }

    public int SourceTypeId { get; set; }

    public virtual CrmSourceType SourceType { get; set; } = null!;
}
