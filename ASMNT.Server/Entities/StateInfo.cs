using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

public partial class StateInfo
{
    [Key]
    public int StateId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? StateNameAbbr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? StateName { get; set; }

    public int? CountryId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CountryName { get; set; }
}
