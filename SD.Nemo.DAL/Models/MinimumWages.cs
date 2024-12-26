using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class MinimumWages
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MinimumWagesId")]
        public Guid Id { get; set; }

        [Required]
        //[MaxLength(100, ErrorMessage = "Length must be less then 100 characters")]
        public string MinWages { get; set; }

        public string EffectiveDate { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch companyBranch { get; set; }
        public Guid BranchAddressDetailId { get; set; }

        [ForeignKey(nameof(BranchAddressDetailId))]
        public BranchAddressDetail branchAddressDetail { get; set; }

        public Guid MinimumWagesCategoryId { get; set; }

        [ForeignKey(nameof(MinimumWagesCategoryId))]
        public MinimumWagesCategory minimumWagesCategory { get; set; }

        public int Status { get; set; }

    }
}
