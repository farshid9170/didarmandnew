using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class UpmTemplateType
{
    public Guid? ContentId { get; set; }

    public Guid? SubsystemId { get; set; }

    public string? TemplateType { get; set; }

    public string? FilesPath { get; set; }

    public string Id { get; set; } = null!;

    public DateTime RegisterTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public virtual ICollection<UpmTemplate> UpmTemplates { get; set; } = new List<UpmTemplate>();
}
