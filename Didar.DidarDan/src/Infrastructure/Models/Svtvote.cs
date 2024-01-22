using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Svtvote
{
    public Guid Id { get; set; }

    public bool? DateBoundLimit { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? UserType { get; set; }

    public string? AllowedIps { get; set; }

    public string? BlockedIps { get; set; }

    public string? AllowedUser { get; set; }

    public string? BlockedUser { get; set; }

    public bool? OnlyOnce { get; set; }

    public int? Type { get; set; }

    public int? ChoiceNumber { get; set; }

    public bool? ShowResult { get; set; }

    public virtual ICollection<SvtResult> SvtResults { get; set; } = new List<SvtResult>();

    public virtual ICollection<SvtlocalizedChoice> SvtlocalizedChoices { get; set; } = new List<SvtlocalizedChoice>();

    public virtual ICollection<SvtlocalizedVote> SvtlocalizedVotes { get; set; } = new List<SvtlocalizedVote>();
}
