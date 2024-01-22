using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BdtLocalizedDataType
{
    public Guid Id { get; set; }

    public short Language { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string LevelTitles { get; set; } = null!;

    public virtual BdtDataType IdNavigation { get; set; } = null!;
}
