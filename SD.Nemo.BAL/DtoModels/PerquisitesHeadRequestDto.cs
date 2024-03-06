using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PerquisitesHeadRequestDto
    {
        public Guid Id { get; set; }
        public string PerquisitesHeadName { get; set; } = null!;
        public string PerquisitesDisplayName { get; set; }
        public int Status { get; set; }
        //public string RecordUpdatedOn { get; set; }
        //public string RecordInsertedOn { get; set; }
        //public Guid RecordInsertedBy { get; set; }
        //public Guid RecordUpdatedBy { get; set; }
    }
}
