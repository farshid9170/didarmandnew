using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmUserFeedBack
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid UserId { get; set; }

    public DateTime RegisterTime { get; set; }

    public bool IsSatisfied { get; set; }
}
