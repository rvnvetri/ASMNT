using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASMNT.Dtos
{
    public class UniversityInfoDto
    {
        
        public int UniversityId { get; set; }
        
        public string? UniversityName { get; set; }

        public int? StateId { get; set; }
        
    }
}
