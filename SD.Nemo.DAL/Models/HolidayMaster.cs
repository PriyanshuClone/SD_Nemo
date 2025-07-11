using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class HolidayMaster : BaseClass 
    {
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid HolidayId { get; set; }
        [Required]
        [MaxLength(100)] 
        public string HolidayName { get; set; }
        //[Required]
        //public DateTime Date { get; set; }
        [Required]
        public long Date { get; set; }

        [NotMapped]
        public DateTime DateTimeValue
        {
            get => DateTimeOffset.FromUnixTimeSeconds(Date).UtcDateTime;
            set => Date = new DateTimeOffset(value).ToUnixTimeSeconds();
        }


        [Required]
        [MaxLength(50)]
        public string HolidayType { get; set; }


        [MaxLength(10)]
        public string HolidayYear { get; set; }

        public int status { get; set; }


        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }


    }
}
