using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class GalLocalizedAlbome
{
    public Guid Id { get; set; }

    public byte Language { get; set; }

    public string? Temp1 { get; set; }

    public string? Temp2 { get; set; }

    public string? Temp3 { get; set; }

    public string? Temp4 { get; set; }

    public string Temp5 { get; set; } = null!;

    public virtual GalAlbome IdNavigation { get; set; } = null!;
}
