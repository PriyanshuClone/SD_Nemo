using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public  class Translation
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("TranslationId")]
        public Guid TranslationId { get; set; }

        public Guid? TranslationKeyId { get; set; }
        public Guid? LanguageId { get; set; }

        public string TranslatedText { get; set; } 


        [ForeignKey(nameof(TranslationKeyId))]
        public virtual TranslationKey? TranslationKey { get; set; } 

        [ForeignKey(nameof(LanguageId))]
        public virtual Language? Language { get; set; } 
    }


}

