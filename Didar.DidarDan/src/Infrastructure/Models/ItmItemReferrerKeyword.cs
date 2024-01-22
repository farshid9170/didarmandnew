using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmItemReferrerKeyword
{
    public Guid KeywordId { get; set; }

    public Guid ItemId { get; set; }

    public int ReferCount { get; set; }
}
