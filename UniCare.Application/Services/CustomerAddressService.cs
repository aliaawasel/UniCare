using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;
using UniCare.Domain.Entities;
using UniCare.Domain.Interfaces;

namespace UniCare.Application.Services
{
    public class CustomerAddressService : ICustomerAddressService
    {
        private readonly IGenericRepository<CustomerAddress> _repo;
        private readonly IMapper _mapper;

        public CustomerAddressService(IGenericRepository<CustomerAddress> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<CustomerAddressDto>> GetAllAsync(string userId)
        {
            var addresses = await _repo.GetAllAsync(a => a.CustomerId == userId && a.IsDeleted == false);
            return _mapper.Map<List<CustomerAddressDto>>(addresses);
        }

        public async Task<CustomerAddressDto> AddAsync(string userId, CustomerAddressDto dto)
        {
            var address = _mapper.Map<CustomerAddress>(dto);
            address.CustomerId = userId;

            await _repo.AddAsync(address);
            return _mapper.Map<CustomerAddressDto>(address);
        }

        public async Task<bool> DeleteAsync(string userId, int addressId)
        {
            var address = await _repo.SearchAsync(a => a.Id == addressId && a.CustomerId == userId);

            if (address == null)
                return false;
            address.IsDeleted = true;
            await _repo.UpdateAsync(address);
            return true;
        }
    }
}
