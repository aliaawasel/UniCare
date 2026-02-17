using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;

namespace UniCare.Application.Interfaces
{
    public interface ICustomerAddressService
    {
        Task<List<CustomerAddressDto>> GetAllAsync(string userId);
        Task<CustomerAddressDto> AddAsync(string userId, CustomerAddressDto dto);
        Task<bool> DeleteAsync(string userId, int addressId);
    }

}
