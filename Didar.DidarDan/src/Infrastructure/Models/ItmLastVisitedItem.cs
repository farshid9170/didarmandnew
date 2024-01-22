using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmLastVisitedItem
{
    public Guid ItemId { get; set; }

    public Guid OwnerId { get; set; }

    public DateTime VisitTime { get; set; }
}
