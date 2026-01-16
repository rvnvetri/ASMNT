using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

[Keyless]
public partial class VwSecheduleInfo
{
    [StringLength(450)]
    public string? StudentId { get; set; }

    [StringLength(256)]
    public string? Email { get; set; }

    public int UniverisityId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UniversityName { get; set; }

    public int ScheduleYear { get; set; }

    public int ScheduleTypeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SecheduleTypeName { get; set; }

    public int ClinicalSiteInfoId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ClinicalSiteName { get; set; }

    public int SpecialitiesId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SpecialitiesName { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int DurationDays { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string BatchName { get; set; } = null!;

    [StringLength(10)]
    public string? ScheduleInfoId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Status { get; set; }
}
