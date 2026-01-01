using SD.Nemo.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IFaceRepository_DL
    {
        Task SaveFaceAsync(EmployeeFaceDetail detail);
        Task<List<EmployeeFaceDetail>> GetKioskDataAsync();
    }
}
