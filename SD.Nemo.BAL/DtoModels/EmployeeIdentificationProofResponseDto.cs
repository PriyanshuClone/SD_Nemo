using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeIdentificationProofResponseDto
    {
        public bool IsSuccessfulEmployeeIdentificationProof { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
