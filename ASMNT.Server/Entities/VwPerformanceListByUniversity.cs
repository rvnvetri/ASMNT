using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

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

    public int? UniversityId { get; set; }

    public int EpaInfoId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? EpaPrefix { get; set; }

    public int? EpaId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EpaDescription { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? EpaGroupName { get; set; }
}
