using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmLabel
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public string Title { get; set; } = null!;

    public int Code { get; set; }

    public DateTime RegisterTime { get; set; }

    public byte Type { get; set; }
}
