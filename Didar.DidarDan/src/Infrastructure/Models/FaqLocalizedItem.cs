using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class FaqLocalizedItem
{
    public Guid Id { get; set; }

    public string Language { get; set; } = null!;

    public string Keywords { get; set; } = null!;

    public string Question { get; set; } = null!;

    public string Answer { get; set; } = null!;
}
