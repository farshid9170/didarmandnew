using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmActivityContact
{
    public Guid Id { get; set; }

    public Guid ActivityId { get; set; }

    public Guid ContactId { get; set; }

    public byte Status { get; set; }

    public string Message { get; set; } = null!;

    public DateTime RegisterTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public byte[] Rv { get; set; } = null!;
}
