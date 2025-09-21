using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeArrearDetailResponseDto
    {
        public Guid EmployeeArrearDetailId { get; set; }
        public Guid PayheadID { get; set; }
        public string PayHeadName { get; set; }

        public Guid EmployeeArrearId { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal CurrentCTCValue { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal PreviousCTCValue { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal CurrentValue { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal PreviousValue { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal DifferenceSalaryAmount { get; set; }
    }
}
