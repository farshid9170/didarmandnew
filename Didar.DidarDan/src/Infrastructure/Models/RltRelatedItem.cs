using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class RltRelatedItem
{
    public Guid ItemId { get; set; }

    public Guid RelatedItemId { get; set; }
}
