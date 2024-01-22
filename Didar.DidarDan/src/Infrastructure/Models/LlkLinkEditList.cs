using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LlkLinkEditList
{
    public string EditorName { get; set; } = null!;

    public string EditorEmail { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Keywords { get; set; } = null!;

    public int LinkCode { get; set; }

    public DateTime RegisterDateTime { get; set; }

    public Guid Id { get; set; }
}
