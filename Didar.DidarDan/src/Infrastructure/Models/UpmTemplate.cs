using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class UpmTemplate
{
    public Guid TemplateId { get; set; }

    public string TemplateTypeId { get; set; } = null!;

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Code { get; set; }

    public string Language { get; set; } = null!;

    public DateTime LastUpdateTime { get; set; }

    public DateTime RegisterTime { get; set; }

    public virtual UpmTemplateType TemplateType { get; set; } = null!;
}
