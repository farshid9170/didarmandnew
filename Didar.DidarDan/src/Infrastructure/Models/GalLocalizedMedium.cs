using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class GalLocalizedMedium
{
    public Guid Id { get; set; }

    public byte Language { get; set; }

    public string? Temp1 { get; set; }

    public string? Temp2 { get; set; }

    public string? Temp3 { get; set; }

    public string? Temp4 { get; set; }

    public string? SourceTitle { get; set; }

    public virtual GalMedium IdNavigation { get; set; } = null!;
}
