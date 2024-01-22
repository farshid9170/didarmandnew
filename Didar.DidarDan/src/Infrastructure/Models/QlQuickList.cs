using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class QlQuickList
{
    public Guid Id { get; set; }

    public Guid? ContentId { get; set; }

    public Guid? SubsystemId { get; set; }

    public string? Name { get; set; }

    public int? ListCount { get; set; }

    public int? DeletionPolicy { get; set; }

    public int? ListType { get; set; }

    public string? Parameters { get; set; }

    public string? Langs { get; set; }

    public virtual ICollection<QlQitem> QlQitems { get; set; } = new List<QlQitem>();
}
