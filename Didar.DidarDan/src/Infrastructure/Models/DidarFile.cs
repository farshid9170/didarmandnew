using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class DidarFile
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = null!;

    public string Extension { get; set; } = null!;

    public Guid BizdomainId { get; set; }
}
