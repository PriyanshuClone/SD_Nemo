using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyBrachFildResponseDto
    {
        public Guid Id { get; set; }
        public Guid? AddressId { get; set; }

        public string CompanyBranchName { get; set; }

        public int Status { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? CurrencyId { get; set; }
        public Currency Currency { get; set; }

    }
}
