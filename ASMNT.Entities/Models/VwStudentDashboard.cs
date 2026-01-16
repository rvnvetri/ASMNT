using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Entities.Models;

[Keyless]
public partial class VwStudentDashboard
{
    public int RequestedAssementCount { get; set; }

    public int FeedbackCount { get; set; }
}
