using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Entities.Models;

public partial class EpaInfo
{
    [Key]
    public int EpaInfoId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? EpaPrefix { get; set; }

    public int? EpaId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EpaDescription { get; set; }

    public int? UniverisityId { get; set; }

    public bool? IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedOn { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedOn { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ModifiedBy { get; set; }

    [ForeignKey("UniverisityId")]
    [InverseProperty("EpaInfo")]
    public virtual UniversityInfo? Univerisity { get; set; }
}
