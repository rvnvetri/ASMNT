using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Entities.Models;

public partial class RankInfo
{
    [Key]
    public int RankInfoId { get; set; }

    public int? RankLevelId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? RankDesc { get; set; }

    public bool? IsActive { get; set; }
}
