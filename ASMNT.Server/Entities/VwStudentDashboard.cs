using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

[Keyless]
public partial class VwStudentDashboard
{
    [StringLength(450)]
    public string? StudentId { get; set; }

    public int? RequestedAssementCount { get; set; }

    public int? FeedbackCount { get; set; }
}
