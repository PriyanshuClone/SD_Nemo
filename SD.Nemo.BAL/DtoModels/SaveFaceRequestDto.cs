using System;
using System.Collections.Generic;

namespace SD.Nemo.BAL.DtoModels
{
    public class SaveFaceRequestDto
    {
        public Guid EmployeeId { get; set; }
        public Guid? EmployeeAttendanceSouceId { get; set; }
        public List<float> FaceDescriptor { get; set; }
    }
}
