using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IExternalApiConfigRepository_DL
    {
        Task<ExternalApiConfig?> GetByNameAsync(int name);
        Task InsertAsync(ExternalApiConfig config);

        Task UpdateAsync(ExternalApiConfig entity);
        Task DeleteAsync(Guid id);
        Task<ExternalApiConfig?> GetByIdAsync(Guid id);
    }
}
