using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class NwsLocalizedItem
{
    public Guid ItemId { get; set; }

    public short Language { get; set; }

    public string Surtitre { get; set; } = null!;

    public string Soutitre { get; set; } = null!;

    public string Subhead { get; set; } = null!;

    public string Body { get; set; } = null!;

    public string FootNote { get; set; } = null!;

    public string SourceTitle { get; set; } = null!;

    public string PictureDescription { get; set; } = null!;

    public string AttachmentDescription { get; set; } = null!;

    public string GeneralField1 { get; set; } = null!;

    public string GeneralField2 { get; set; } = null!;

    public string GeneralField3 { get; set; } = null!;

    public string GeneralField4 { get; set; } = null!;

    public virtual NwsItem Item { get; set; } = null!;
}
