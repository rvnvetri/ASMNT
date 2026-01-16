using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

public partial class EpaPerformanceInfo
{
    [Key]
    public int EpaPerformanceInfoId { get; set; }

    public int? EpaInfoId { get; set; }

    public int? PerformanceLevelInfoId { get; set; }

    public int? RankInfoId { get; set; }

    public int? NextLevelDueInDays { get; set; }

    public int? EpaGroupId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BackColor { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FontColor { get; set; }

    public int? OrderIndex { get; set; }

    public bool? IsActive { get; set; }
}
