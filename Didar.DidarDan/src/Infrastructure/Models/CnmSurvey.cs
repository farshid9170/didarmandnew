using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CnmSurvey
{
    public Guid Id { get; set; }

    public long Code { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Province { get; set; } = null!;

    public int Score { get; set; }

    public string DoYouKnowTakhfifan { get; set; } = null!;

    public string FriendEmail1 { get; set; } = null!;

    public string FriendEmail2 { get; set; } = null!;

    public string FriendEmail3 { get; set; } = null!;

    public string FriendEmail4 { get; set; } = null!;

    public string FriendEmail5 { get; set; } = null!;

    public DateTime RegisterTime { get; set; }
}
