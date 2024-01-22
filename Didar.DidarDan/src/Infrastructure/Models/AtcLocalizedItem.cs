using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AtcLocalizedItem
{
    public Guid ItemId { get; set; }

    public short Language { get; set; }

    public string Author { get; set; } = null!;

    public string Translator { get; set; } = null!;

    public string AuthorBiography { get; set; } = null!;

    public string Body { get; set; } = null!;

    public string Publisher { get; set; } = null!;

    public string SourceTitle { get; set; } = null!;

    public string PictureDescription { get; set; } = null!;

    public string FirstAttachmentDescription { get; set; } = null!;

    public string? SecondAttachmentDescription { get; set; }

    public string GeneralField1 { get; set; } = null!;

    public string GeneralField2 { get; set; } = null!;

    public string GeneralField3 { get; set; } = null!;

    public string GeneralField4 { get; set; } = null!;

    public virtual AtcItem Item { get; set; } = null!;
}
