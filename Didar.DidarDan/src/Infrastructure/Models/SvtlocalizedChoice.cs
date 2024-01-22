using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SvtlocalizedChoice
{
    public Guid ChoiceId { get; set; }

    public short Language { get; set; }

    public Guid VoteId { get; set; }

    public int? Order { get; set; }

    public string? Title { get; set; }

    public virtual Svtvote Vote { get; set; } = null!;
}
