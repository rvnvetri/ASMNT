using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

public partial class PerformanceLevelInfo
{
    [Key]
    public int PerformanceLevelInfoId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PerformenceLevelDescription { get; set; }

    public bool? IsActive { get; set; }
}
