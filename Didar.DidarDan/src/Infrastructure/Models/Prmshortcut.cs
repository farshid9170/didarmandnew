using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Prmshortcut
{
    public Guid OwnerId { get; set; }

    public string Title { get; set; } = null!;

    public string Tooltip { get; set; } = null!;

    public string Icon { get; set; } = null!;

    public string Link { get; set; } = null!;

    public DateTime LastUpdateTime { get; set; }

    public Guid Id { get; set; }

    public int ClickCount { get; set; }
}
