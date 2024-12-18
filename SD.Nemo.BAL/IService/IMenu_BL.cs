using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IMenu_BL
    {

        Task<MenuMasterResponseDto> CreateMenuMaster(MenuMasterDto UserForMenu);

        List<MenuMasterFieldDto> MenuMasterList();

        Task<MenuMasterFieldDto> MenuMasterById(Guid MenubyId);

        Task<MenuMasterResponseDto> MenuMasterUpdate(MenuMasterDto UserForMenuDto);

        Task<bool> DeleteMenuMaster(Guid MenubyId);

    }
}
