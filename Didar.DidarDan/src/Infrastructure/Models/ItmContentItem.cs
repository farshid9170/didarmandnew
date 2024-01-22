using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmContentItem
{
    public Guid Id { get; set; }

    public byte PublishStatus { get; set; }

    public DateTime PublishDate { get; set; }

    public DateTime ExpirationDate { get; set; }

    public bool HasExpirationDate { get; set; }

    public virtual ItmGeneralItem IdNavigation { get; set; } = null!;
}
