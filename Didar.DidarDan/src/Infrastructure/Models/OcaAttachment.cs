using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class OcaAttachment
{
    public Guid Id { get; set; }

    public Guid ContactId { get; set; }

    public DateTime? RegisterDateTime { get; set; }

    public string? Title { get; set; }

    public string? Attachment { get; set; }

    public string? Body { get; set; }
}
