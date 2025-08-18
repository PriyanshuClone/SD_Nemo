using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeePersonalDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeePersonalDetailsId")]
        public Guid EmployeePersonalDetailsId { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string? EmployeeDob { get; set; }
        public string GenderId { get; set; }
        public string? MaritalStatus { get; set; }
        public int Status { get; set; }
        public string EmployeeNationality { get; set; } = null!;
        public string? EmployeeBloodGroup { get; set; }
        public string? EmployeePhoto { get; set; }
    }
}
