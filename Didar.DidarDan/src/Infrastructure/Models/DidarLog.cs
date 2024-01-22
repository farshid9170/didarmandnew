using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class DidarLog
{
    public int Id { get; set; }

    public Guid BizdomainId { get; set; }

    public string? LogContent { get; set; }

    public DateTime RegisterDate { get; set; }
}
