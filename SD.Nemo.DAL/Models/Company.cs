using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class Company
    {
        //public Company()
        //{
        //    TblCompanyStatutoryIdentityNos = new HashSet<TblCompanyStatutoryIdentityNo>();
        //    TblEmployeeBasicDetails = new HashSet<TblEmployeeBasicDetail>();
        //    TblEsirules = new HashSet<TblEsirule>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid guidCompanyId { get; set; }
        public string TCompanyName { get; set; } = null!;
        public string? TIndustry { get; set; }
        public string? TDateFormat { get; set; }
       
        public int NStatus { get; set; }
        public string TDateFieldSeperator { get; set; } = null!;

       
    }
}
