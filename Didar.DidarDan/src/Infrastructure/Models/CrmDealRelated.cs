using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmDealRelated
{
    public Guid Id { get; set; }

    public Guid DealId { get; set; }

    public Guid RelatedDealId { get; set; }
}
