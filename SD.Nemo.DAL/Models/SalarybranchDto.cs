using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class SalarybranchDto
    {
            public Guid BranchId { get; set; }
           public string BranchName { get; set; }

            public List<Branchdto> Salaries { get; set; }
  }

        public class Branchdto
         {
            public string Month { get; set; }
            public string SalaryYear { get; set; }
        }

    }

