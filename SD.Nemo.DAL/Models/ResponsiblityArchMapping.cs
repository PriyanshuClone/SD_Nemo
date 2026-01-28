using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class ResponsiblityArchMapping : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ResponsiblityArchMappingID")]
        public Guid ResponsiblityArchMappingID { get; set; }

        [NotMapped]
        public List<string> BranchNames { get; set; } = new List<string>();

        [Column("BranchName")]
        public string BranchName
        {
            get => JsonSerializer.Serialize(BranchNames);
            set => BranchNames = string.IsNullOrEmpty(value)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(value);
        }

        // ====== Department Name ======
        [NotMapped]
        public List<string> DepartmentNames { get; set; } = new List<string>();

        [Column("DepartmentName")]
        public string DepartmentName
        {
            get => JsonSerializer.Serialize(DepartmentNames);
            set => DepartmentNames = string.IsNullOrEmpty(value)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(value);
        }

        // ====== Designation Name ======
        [NotMapped]
        public List<string> DesignationNames { get; set; } = new List<string>();

        [Column("DesignationName")]
        public string DesignationName
        {
            get => JsonSerializer.Serialize(DesignationNames);
            set => DesignationNames = string.IsNullOrEmpty(value)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(value);
        }

        public Guid? ResponsiblityMasterID { get; set; }
        [ForeignKey(nameof(ResponsiblityMasterID))]
        public ResponsiblityMaster ResponsiblityMasters { get; set; }

        public int Status { get; set; }

        [NotMapped]
        public string? BranchNamesStr { get; set; }
        [NotMapped]
        public string? DepartmentNamesStr { get; set; }
        [NotMapped]
        public string? DesignationNamesStr { get; set; }

        [NotMapped]
        public string? ResponsibilityName { get; set; }
        [NotMapped]
        public string? EmployeeName { get; set; }
    }
}
