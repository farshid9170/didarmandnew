using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class UimShortUrl
{
    public string Id { get; set; } = null!;

    public string Url { get; set; } = null!;

    public DateTime RegisterDate { get; set; }

    public long HashCode { get; set; }
}
