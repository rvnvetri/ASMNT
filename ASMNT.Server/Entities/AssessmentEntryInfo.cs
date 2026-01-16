using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

public partial class AssessmentEntryInfo
{
    [Key]
    public long AssessmentEntryInfoId { get; set; }

    [StringLength(450)]
    public string? StudentId { get; set; }

    public int? SpecialitiesId { get; set; }

    public int? EpaInfoId { get; set; }

    public int? PerformanceLevelInfoId { get; set; }

    public int? RankInfoId { get; set; }

    public int? FacultyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FacultyOTP { get; set; }

    [Unicode(false)]
    public string? FacultyComments { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedOn { get; set; }
}
