using Microsoft.AspNetCore.Identity;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IMenu_DL
    {
        Task<MenuMaster> CreateMenuMaster(MenuMaster menuMaster);

        List<MenuMaster> MenuMasterList();

        Task<MenuMaster> MenuMasterById(Guid MenuById);

        Task<MenuMaster> MenuMasterUpdate(MenuMaster menuMaster);

        Task<bool> DeleteMenuMaster(Guid MenuById);
    }
}
