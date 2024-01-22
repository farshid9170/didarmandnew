using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CtCategoryMapping
{
    public Guid OldCategoryId { get; set; }

    public Guid NewCategoryId { get; set; }
}
