using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

public partial class ScheduleInfo
{
    [Key]
    public int ScheduleInfoId { get; set; }

    public int UniverisityId { get; set; }

    public int ScheduleYear { get; set; }

    public int ScheduleTypeId { get; set; }

    public int ClinicalSiteInfoId { get; set; }

    public int SpecialitiesId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int DurationDays { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string BatchName { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedOn { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedOn { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ModifiedBy { get; set; }

    [ForeignKey("ClinicalSiteInfoId")]
    [InverseProperty("ScheduleInfo")]
    public virtual ClinicalSiteInfo ClinicalSiteInfo { get; set; } = null!;

    [ForeignKey("ScheduleTypeId")]
    [InverseProperty("ScheduleInfo")]
    public virtual ScheduleType ScheduleType { get; set; } = null!;

    [ForeignKey("SpecialitiesId")]
    [InverseProperty("ScheduleInfo")]
    public virtual SpecialitiesInfo Specialities { get; set; } = null!;

    [ForeignKey("UniverisityId")]
    [InverseProperty("ScheduleInfo")]
    public virtual UniversityInfo Univerisity { get; set; } = null!;
}
