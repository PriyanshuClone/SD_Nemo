using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IEsirule_DL
    {

        Task<Esirule> CreateEsirule(Esirule esirule);
        List<Esirule> EsiruleList();
        Task<Esirule> EsiruleById(Guid GuidEsiruleById);

        Task<Esirule> EsiruleByUpdate(Esirule esirule);

        Task<bool> DeleteEsirule(Guid GuidEsiruleById);

    }
}
