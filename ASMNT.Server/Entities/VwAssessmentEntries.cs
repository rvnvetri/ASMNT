using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

[Keyless]
public partial class VwAssessmentEntries
{
    public int PerformanceLevelInfoId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PerformenceLevelDescription { get; set; }

    public int? RankLevelId { get; set; }

    public int? NextLevelDueInDays { get; set; }

    public int EpaInfoId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? EpaPrefix { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EpaDescription { get; set; }

    [StringLength(450)]
    public string? StudentId { get; set; }

    [StringLength(256)]
    public string? email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UniversityName { get; set; }

    public int? ScheduleYear { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SecheduleTypeName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ClinicalSiteName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SpecialitiesName { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? DurationDays { get; set; }

    public long? AssessmentEntryInfoId { get; set; }

    public int? rankInfoId { get; set; }

    public int? FacultyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FacultyOTP { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RankUpdatedOn { get; set; }
}
