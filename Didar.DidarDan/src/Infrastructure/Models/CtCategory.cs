using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CtCategory
{
    public Guid CategoryId { get; set; }

    public string HierarchyId { get; set; } = null!;

    public string PictureUrl { get; set; } = null!;

    public int Order { get; set; }

    public string Key { get; set; } = null!;

    public string CustomUrl { get; set; } = null!;
}
