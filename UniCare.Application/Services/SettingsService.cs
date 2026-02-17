using AutoMapper;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;
using UniCare.Domain.Entities;

namespace UniCare.Application.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly IMapper _mapper;

        private Setting _setting = new Setting
        {
            MaintinanceImagesNum = 5 // القيمة الافتراضية
        };

        public SettingsService(IMapper mapper)
        {
            _mapper = mapper;
        }

        public Task<SettingsDto> GetSettingsAsync()
        {
            var dto = _mapper.Map<SettingsDto>(_setting);
            return Task.FromResult(dto);
        }

        public Task<SettingsDto> UpdateSettingsAsync(SettingsDto dto)
        {
            // تحويل DTO إلى Entity وتحديث
            _mapper.Map(dto, _setting);
            return Task.FromResult(_mapper.Map<SettingsDto>(_setting));
        }
    }
}
