using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class NwsItem
{
    public Guid Id { get; set; }

    public string SourceUrl { get; set; } = null!;

    public bool HasAttachment { get; set; }

    public string AttachmentFilename { get; set; } = null!;

    public virtual ICollection<NwsLocalizedItem> NwsLocalizedItems { get; set; } = new List<NwsLocalizedItem>();
}
