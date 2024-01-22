using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmBacklogComment
{
    public Guid Id { get; set; }

    public Guid BacklogId { get; set; }

    public Guid UserId { get; set; }

    public Guid RemoverUserId { get; set; }

    public string Comment { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public DateTime RegisterTime { get; set; }
}
