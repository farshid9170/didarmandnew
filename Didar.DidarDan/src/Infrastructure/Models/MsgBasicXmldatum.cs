using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class MsgBasicXmldatum
{
    public string? CategoryXml { get; set; }

    public Guid OwnerId { get; set; }
}
