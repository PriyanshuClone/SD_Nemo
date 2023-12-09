using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IDesignation_DL
    {

        Task<Designation> CreateDesignation(Designation designation);
        List<Designation> DesignationList();
        Task<Designation> DesignationById(Guid guidDesignationId);

        Task<Designation> DesignationUpdate(Designation designation);

        Task<bool> DeleteDesignation(Guid guidDesignationId);


    }
}
