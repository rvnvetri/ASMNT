using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Entities.Models;

[Keyless]
public partial class VwPerformanceListByUniversity
{
    public int PerformanceLevelInfoId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PerformenceLevelDescription { get; set; }

    public int RankInfoId { get; set; }

    public int? RankLevelId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? RankDesc { get; set; }

    public int? NextLevelDueInDays { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BackColor { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FontColor { get; set; }
}
