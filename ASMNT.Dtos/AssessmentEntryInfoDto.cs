using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASMNT.Dtos
{
    public class AssessmentEntryInfoDto
    {
        public long AssessmentEntryInfoId { get; set; }

        public string? StudentId { get; set; }

        public int? SpecialitiesId { get; set; }

        public int? EpaInfoId { get; set; }

        public int? PerformanceLevelInfoId { get; set; }

        public int? RankInfoId { get; set; }

        public int? FacultyId { get; set; }
        
        public string? FacultyOTP { get; set; }

        public string? FacultyComments { get; set; }


        public DateTime? CreatedOn { get; set; }
    }
}
