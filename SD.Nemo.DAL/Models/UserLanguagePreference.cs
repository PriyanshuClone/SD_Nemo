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
    public class UserLanguagePreference: BaseClass
    {

            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
             [Column("UserLanguagePreferenceId")]
            public Guid UserLanguagePreferenceId { get; set; }
            public Guid? PrimaryLanguageId { get; set; }
            public Guid? SecondaryLanguageId { get; set; }
            public Guid? EmployeeId { get; set; }


             [ForeignKey(nameof(EmployeeId))]
             public virtual EmployeeBasicDetail? Employee { get; set; } 

            [ForeignKey(nameof(PrimaryLanguageId))]
            public virtual Language? PrimaryLanguage { get; set; }

            [ForeignKey(nameof(SecondaryLanguageId))]
            public virtual Language? SecondaryLanguage { get; set; }
        }

}
