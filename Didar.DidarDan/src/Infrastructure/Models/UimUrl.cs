using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class UimUrl
{
    public long Id { get; set; }

    public DateTime CreationTime { get; set; }

    public DateTime LastAccessTime { get; set; }

    public bool IsTemporary { get; set; }

    public string QueryString { get; set; } = null!;

    public long HashCode { get; set; }
}
