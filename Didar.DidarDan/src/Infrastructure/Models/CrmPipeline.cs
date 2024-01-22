using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmPipeline
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public string Title { get; set; } = null!;

    public Guid CreatorId { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime RegisterTime { get; set; }

    public byte Index { get; set; }

    public string Options { get; set; } = null!;

    public byte Type { get; set; }

    public bool CanChangeDealsProbability { get; set; }

    public int RottenDay { get; set; }

    public bool RottenIsActive { get; set; }
}
