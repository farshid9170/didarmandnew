using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CtObjectCategory
{
    public Guid CategoryId { get; set; }

    public Guid ItemId { get; set; }

    public string TypeId { get; set; } = null!;
}
