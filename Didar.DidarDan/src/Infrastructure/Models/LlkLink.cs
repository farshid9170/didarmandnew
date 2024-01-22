using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LlkLink
{
    public string OwnerName { get; set; } = null!;

    public string OwnerEmail { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string Keywords { get; set; } = null!;

    public int Code { get; set; }

    public int PublishStatus { get; set; }

    public int ClickCount { get; set; }

    public int Type { get; set; }

    public int Rank { get; set; }

    public DateTime RegisterDateTime { get; set; }

    public Guid Id { get; set; }
}
