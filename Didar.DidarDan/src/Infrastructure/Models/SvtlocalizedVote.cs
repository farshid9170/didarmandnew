using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SvtlocalizedVote
{
    public short Language { get; set; }

    public Guid VoteId { get; set; }

    public string? Question { get; set; }

    public string AfterVoteMessage { get; set; } = null!;

    public virtual Svtvote Vote { get; set; } = null!;
}
