using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Entities.Models;

public partial class InstituteInfo
{
    [Key]
    public int InstituteInfoId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? InstituteName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? InstituteAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InstituteContactNo { get; set; }

    public int? UniverisityId { get; set; }

    public bool? IsActive { get; set; }
}
