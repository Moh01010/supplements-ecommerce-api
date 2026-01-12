using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Supplements.Dtos;
using Supplements.Interface;
using Supplements.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Supplements.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AddressesController : ControllerBase
    {
        private readonly IAddressRepository _addressRepository;

        public AddressesController(IAddressRepository addressRepository)
        {
            _addressRepository = addressRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetMyAddresses()
        {
            var userId=User.FindFirstValue(ClaimTypes.NameIdentifier);
            var addresses=await _addressRepository.GetUserAddressesAsync(userId);
            var response = addresses.Select(a => new AddressResponseDto
            {
                Id = a.Id,
                City = a.City,
                Street = a.Street,
                BuildingNumber = a.BuildingNumber,
                ApartmentNumber = a.ApartmentNumber,
                PhoneNumber = a.PhoneNumber,
                IsDefault = a.IsDefault
            });
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> AddAddress(CreateAddressDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (dto.IsDefault)
            {
                await _addressRepository.RemoveDefaultFromOtherAddressesAsync(userId);
            }

            var address = new Addresses
            {
                UserId = userId,
                City = dto.City,
                Street = dto.Street,
                BuildingNumber = dto.BuildingNumber,
                ApartmentNumber = dto.ApartmentNumber,
                PhoneNumber = dto.PhoneNumber,
                IsDefault = dto.IsDefault
            };
            await _addressRepository.AddAsync(address);
            await _addressRepository.SaveChangesAsync();
            return Ok("Address added successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var address=await _addressRepository.GetByIdAsync(id,userId);
            if (address == null)
                return NotFound();

            await _addressRepository.DeleteAsync(address);
            await _addressRepository.SaveChangesAsync();
            return Ok("Address deleted");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAddress(int id, UpdateAddressDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var address = await _addressRepository.GetByIdAsync(id, userId);
            if (address == null)
                return NotFound();
            if (dto.IsDefault)
            {
                await _addressRepository.RemoveDefaultFromOtherAddressesAsync(userId);
            }
            address.City = dto.City;
            address.Street = dto.Street;
            address.BuildingNumber = dto.BuildingNumber;
            address.ApartmentNumber = dto.ApartmentNumber;
            address.PhoneNumber = dto.PhoneNumber;
            address.IsDefault = dto.IsDefault;

            await _addressRepository.SaveChangesAsync();
            return Ok("Address updated successfully");
        }
    }
}
