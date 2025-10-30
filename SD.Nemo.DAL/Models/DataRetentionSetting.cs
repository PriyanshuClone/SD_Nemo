using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class DataRetentionSetting
    {
        [Key]
        public Guid  DataRetentionId { get; set; }

        public string TableName { get; set; }

        public int RetentionYears { get; set; }

        public DateTime UpdatedOn { get; set; } = DateTime.UtcNow;
    }
}
