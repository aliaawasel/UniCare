
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;

namespace UniCare.Application.Interfaces
{
    public interface ISettingsService
    {
        Task<SettingsDto> GetSettingsAsync();
        Task<SettingsDto> UpdateSettingsAsync(SettingsDto dto);
    }
}
