using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Menu_BL : IMenu_BL
    {
        public readonly IMenu_DL _menu_DL;
        public readonly IMapper _mapper;

        public Menu_BL(IMenu_DL menu_DL, IMapper mapper)
        {
            _menu_DL = menu_DL;
            _mapper = mapper;
        }
        public async Task<MenuMasterResponseDto> CreateMenuMaster(MenuMasterDto menuMasterDto)
        {
            var Menu = _mapper.Map<MenuMaster>(menuMasterDto);
            var result = await _menu_DL.CreateMenuMaster(Menu);
            MenuMasterResponseDto menuMasterResponseDto = new MenuMasterResponseDto();
            if (result != null)
            {
                menuMasterResponseDto.IsSuccessfulMenuMaster = true;
            }
            else
            {
                menuMasterResponseDto.Errors = new List<string>();
            }
            return menuMasterResponseDto;
        }

        public List<MenuMasterFieldDto> MenuMasterList()
        {
            List<MenuMaster> menufromdb = _menu_DL.MenuMasterList();
            List<MenuMasterFieldDto> menuMasterFieldDtos = _mapper.Map<List<MenuMasterFieldDto>>(menufromdb);
            return menuMasterFieldDtos;
        }

        public async Task<MenuMasterFieldDto> MenuMasterById(Guid  MenubyId)
        {
            var Menurequest = await _menu_DL.MenuMasterById(MenubyId);
            MenuMasterFieldDto menuMasterFieldDto = _mapper.Map<MenuMasterFieldDto>(Menurequest);
            return menuMasterFieldDto;
        }

        public async Task<MenuMasterResponseDto> MenuMasterUpdate(MenuMasterDto menuMasterDto)
        {
            MenuMaster menuMaster = _mapper.Map<MenuMaster>(menuMasterDto);

            var result = await _menu_DL.MenuMasterUpdate(menuMaster);
            MenuMasterResponseDto menuMasterResponseDto = new MenuMasterResponseDto();
            if (result != null)
            {
                menuMasterResponseDto.IsSuccessfulMenuMaster = true;
            }
            else
            {
                menuMasterResponseDto.Errors = new List<string>();
            }
            return menuMasterResponseDto;
        }

        public async Task<bool> DeleteMenuMaster(Guid MenubyId)
        {
            var MenuToDelete = await _menu_DL.DeleteMenuMaster(MenubyId);
            return MenuToDelete != null;
        }
    }
}
