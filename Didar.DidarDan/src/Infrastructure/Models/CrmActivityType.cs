using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmActivityType
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public string Title { get; set; } = null!;

    public DateTime RegisterDate { get; set; }

    public bool IsDisabled { get; set; }

    public bool ShowInAddTask { get; set; }

    public bool IsRecurrable { get; set; }

    public string Icon { get; set; } = null!;

    public int Duration { get; set; }

    public int Index { get; set; }

    public bool IsConnection { get; set; }

    public byte[] Rv { get; set; } = null!;
}
