using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeNomineeType
    {
        public TblEmployeeNomineeType()
        {
            TblEmployeeNominees = new HashSet<TblEmployeeNominee>();
        }

        [Key]
        public Guid GuidEmployeeNomineeTypeId { get; set; }
        public string TNomineeType { get; set; } = null!;

        public virtual ICollection<TblEmployeeNominee> TblEmployeeNominees { get; set; }
    }
}
