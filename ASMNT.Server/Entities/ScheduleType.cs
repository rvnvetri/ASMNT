using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

public partial class ScheduleType
{
    [Key]
    public int ScheduleTypeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SecheduleTypeName { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("ScheduleType")]
    public virtual ICollection<ScheduleInfo> ScheduleInfo { get; set; } = new List<ScheduleInfo>();
}
