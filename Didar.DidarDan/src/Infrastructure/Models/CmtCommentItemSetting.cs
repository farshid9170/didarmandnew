using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CmtCommentItemSetting
{
    public Guid ItemId { get; set; }

    public short CommentingPolicy { get; set; }

    public bool? CommentRequierdToVerify { get; set; }
}
