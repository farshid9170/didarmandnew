using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BdtLocalizedDataValue
{
    public Guid Id { get; set; }

    public short Language { get; set; }

    public string Title { get; set; } = null!;

    public virtual BdtDataValue IdNavigation { get; set; } = null!;
}
