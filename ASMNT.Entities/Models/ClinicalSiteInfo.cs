using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Entities.Models;

public partial class ClinicalSiteInfo
{
    [Key]
    public int ClinicalSiteInfoId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ClinicalSiteName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ClinicalSiteAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ClinicalContactNo { get; set; }

    public int? StateId { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("ClinicalSiteInfo")]
    public virtual ICollection<ScheduleInfo> ScheduleInfo { get; set; } = new List<ScheduleInfo>();
}
