using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

public partial class EpaGroup
{
    [Key]
    public int EpaGroupId { get; set; }

    public int? EpaInfoId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? EpaGroupName { get; set; }

    public bool? IsActive { get; set; }
}
