using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmActivityAttachment
{
    public Guid Id { get; set; }

    public Guid ActivityId { get; set; }

    public string Title { get; set; } = null!;

    public byte[] Rv { get; set; } = null!;

    public long Length { get; set; }

    public bool IsLocal { get; set; }
}
