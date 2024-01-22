using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class QlQitem
{
    public string Lang { get; set; } = null!;

    public Guid ItemId { get; set; }

    public Guid QuickListId { get; set; }

    public virtual QlQuickList QuickList { get; set; } = null!;
}
