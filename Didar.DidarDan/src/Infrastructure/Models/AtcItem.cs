using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AtcItem
{
    public Guid Id { get; set; }

    public string SourceUrl { get; set; } = null!;

    public bool HasFirstAttachment { get; set; }

    public bool? HasSecondAttachment { get; set; }

    public string FirstAttachmentFilename { get; set; } = null!;

    public string? SecondAttachmentFilename { get; set; }

    public virtual ICollection<AtcLocalizedItem> AtcLocalizedItems { get; set; } = new List<AtcLocalizedItem>();
}
