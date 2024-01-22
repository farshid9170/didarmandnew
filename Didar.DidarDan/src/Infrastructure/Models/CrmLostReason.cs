using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmLostReason
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public bool IsDisabled { get; set; }

    public DateTime RegisterTime { get; set; }

    public string Color { get; set; } = null!;
}
