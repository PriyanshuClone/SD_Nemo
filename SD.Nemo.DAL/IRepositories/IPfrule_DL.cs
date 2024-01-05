using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPfrule_DL
    {

        Task<Pfrule> CreatePfrule(Pfrule pfrule);
        List<Pfrule> PfruleList();
        Task<Pfrule> PfruleById(Guid GuidPfrule);

        Task<Pfrule> PfruleByUpdate(Pfrule pfrule);

        Task<bool> DeletePfrule(Guid GuidPfrule);


    }
}
