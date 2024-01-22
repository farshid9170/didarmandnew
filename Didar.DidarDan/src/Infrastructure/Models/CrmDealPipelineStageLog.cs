using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmDealPipelineStageLog
{
    public Guid Id { get; set; }

    public Guid DealId { get; set; }

    public Guid UserId { get; set; }

    public DateTime RegisterDate { get; set; }

    public Guid ExitPipelineStageId { get; set; }

    public Guid EnterPipelineStageId { get; set; }

    public byte[] Rv { get; set; } = null!;

    public int? SourceTypeId { get; set; }
}
