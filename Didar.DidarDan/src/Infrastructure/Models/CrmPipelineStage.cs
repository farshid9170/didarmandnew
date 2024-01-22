using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmPipelineStage
{
    public Guid Id { get; set; }

    public Guid PipelineId { get; set; }

    public string Title { get; set; } = null!;

    public string Color { get; set; } = null!;

    public byte Index { get; set; }

    public bool IsDeleted { get; set; }

    public int IdleDay { get; set; }

    public byte Probability { get; set; }

    public bool IdleIsActive { get; set; }
}
