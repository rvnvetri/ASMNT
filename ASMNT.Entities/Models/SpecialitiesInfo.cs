using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Entities.Models;

public partial class SpecialitiesInfo
{
    [Key]
    public int SpecialitiesId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SpecialitiesName { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("Specialities")]
    public virtual ICollection<ScheduleInfo> ScheduleInfo { get; set; } = new List<ScheduleInfo>();
}
