using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmGeneralItemLocalized
{
    public Guid AutoId { get; set; }

    public Guid Id { get; set; }

    public byte Language { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string ExtraData { get; set; } = null!;

    public string Keywords { get; set; } = null!;

    public virtual ItmGeneralItem IdNavigation { get; set; } = null!;
}
