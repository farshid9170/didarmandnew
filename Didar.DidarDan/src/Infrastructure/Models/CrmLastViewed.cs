using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmLastViewed
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid UserId { get; set; }

    public Guid RelatedItemId { get; set; }

    public byte Type { get; set; }

    public DateTime TimeStamp { get; set; }
}
