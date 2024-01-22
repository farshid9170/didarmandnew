using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LblUserLabelSetting
{
    public Guid LabelId { get; set; }

    public Guid OwnerId { get; set; }

    public bool IsVisible { get; set; }

    public virtual LblLabel Label { get; set; } = null!;
}
