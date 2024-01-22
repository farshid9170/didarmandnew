using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BizDomainLog
{
    public long Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid UserId { get; set; }

    public DateTime ChangeDate { get; set; }

    public string Value { get; set; } = null!;
}
