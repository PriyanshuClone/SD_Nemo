using System;
using System.Collections.Generic;

namespace SD.Nemo.BAL.DtoModels
{
    public class SaveFaceRequestDto
    {
        public string EmployeeCode { get; set; }
        public List<float> FaceData { get; set; }
        public string SourceName { get; set; }
    }
}
