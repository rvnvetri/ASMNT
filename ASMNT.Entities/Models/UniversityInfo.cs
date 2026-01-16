using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Entities.Models;

public partial class UniversityInfo
{
    [Key]
    public int UniverisityId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UniversityName { get; set; }

    public int? StateId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ZipCode { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ContactNo { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("Univerisity")]
    public virtual ICollection<EpaInfo> EpaInfo { get; set; } = new List<EpaInfo>();

    [InverseProperty("Univerisity")]
    public virtual ICollection<ScheduleInfo> ScheduleInfo { get; set; } = new List<ScheduleInfo>();
}
