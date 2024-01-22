using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmBacklogScore
{
    public Guid Id { get; set; }

    public Guid BacklogId { get; set; }

    public Guid UserId { get; set; }

    public int Score { get; set; }

    public DateTime RegisterTime { get; set; }
}
