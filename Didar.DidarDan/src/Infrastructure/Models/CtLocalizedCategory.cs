using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CtLocalizedCategory
{
    public Guid CategoryId { get; set; }

    public string Caption { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Language { get; set; } = null!;
}
