using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class TranslationKey
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("TranslationKeyId")]
        public Guid TranslationKeyId { get; set; }

        public string KeyName { get; set; } = null!;

        public string? Category { get; set; }

        public string? Description { get; set; }

    }
}
