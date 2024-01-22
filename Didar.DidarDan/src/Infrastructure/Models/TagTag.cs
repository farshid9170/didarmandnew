using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class TagTag
{
    public Guid TagId { get; set; }

    public string TagName { get; set; } = null!;

    public int? ItemsCount { get; set; }
}
