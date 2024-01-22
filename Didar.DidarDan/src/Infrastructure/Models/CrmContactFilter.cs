using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmContactFilter
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public DateTime RegisterTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public string Conditions { get; set; } = null!;
}
