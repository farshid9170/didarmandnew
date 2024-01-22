using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class StcLocalizedStaticContentField
{
    public Guid StaticContentId { get; set; }

    public string Lang { get; set; } = null!;

    public string? HtmlCode { get; set; }
}
