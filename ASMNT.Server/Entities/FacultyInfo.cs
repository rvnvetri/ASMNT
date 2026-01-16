using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

public partial class FacultyInfo
{
    [Key]
    public int FacultyId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? FacultyName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhoneNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? OTPNumner { get; set; }

    public bool? IsActive { get; set; }
}
