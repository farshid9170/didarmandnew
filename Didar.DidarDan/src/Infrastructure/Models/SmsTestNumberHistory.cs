using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SmsTestNumberHistory
{
    public Guid Id { get; set; }

    public string Number { get; set; } = null!;

    public Guid BizdomainId { get; set; }

    public Guid UserId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }
}
