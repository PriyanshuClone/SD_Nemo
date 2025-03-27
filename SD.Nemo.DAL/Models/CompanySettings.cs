using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class CompanySettings: BaseClass
    {
        [Key]
        public Guid CompanySettingsId { get; set; }

        public Guid CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }

        [MaxLength(20)]
        public string DateFormat { get; set; }

        [MaxLength(5)]
        public string DateSeparator { get; set; }

        [MaxLength(10)]
        public string TimeFormat { get; set; }

        [MaxLength(20)]
        public string TimeDisplayFormat { get; set; }

        [MaxLength(100)]
        public string Timezone { get; set; }

        public bool AdjustForDST { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
