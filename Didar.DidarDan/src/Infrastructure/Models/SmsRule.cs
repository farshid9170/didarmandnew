using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SmsRule
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime RegisterTime { get; set; }

    public Guid CreatorId { get; set; }

    public string Conditions { get; set; } = null!;

    public string Actions { get; set; } = null!;

    public virtual AccBizDomain BizDomain { get; set; } = null!;
}
