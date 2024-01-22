using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class DynamicMessage
{
    public long Id { get; set; }

    public string Body { get; set; } = null!;

    public Guid MessageCode { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
