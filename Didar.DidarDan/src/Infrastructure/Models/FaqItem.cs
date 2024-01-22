using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class FaqItem
{
    public Guid Id { get; set; }

    public Guid CreatorId { get; set; }

    public int Type { get; set; }

    public string CreatorEmail { get; set; } = null!;

    public string CreatorName { get; set; } = null!;
}
