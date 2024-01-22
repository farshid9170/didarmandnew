using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class OcaLocalizedGroup
{
    public Guid GroupId { get; set; }

    public string? Title { get; set; }

    public short Language { get; set; }

    public string? FormTitles { get; set; }

    public virtual OcaGroup Group { get; set; } = null!;
}
