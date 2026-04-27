using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Interfaces;
using Cryptocop.Software.API.Services.Interfaces;

namespace Cryptocop.Software.API.Services.Implementations;

public class AddressService : IAddressService
{
    private readonly IAddressRepository _addressRepository;

    public AddressService(IAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public async Task<IEnumerable<AddressDto>> GetAllAddressesAsync(string email)
    {
        var addresses = await _addressRepository.GetAllAddressesAsync(email);

        if (addresses == null)
        {
            return null;
        }

        return addresses;
    }

    public async Task<int?> AddAddressAsync(string email, AddressInputModel address)
    {
        var result = await _addressRepository.AddAddressAsync(email, address);

        if (result == null)
        {
            return null;
        }

        return result;
    }

    public async Task<int?> DeleteAddressAsync(string email, int addressId)
    {
        var result = await _addressRepository.DeleteAddressAsync(email, addressId);

        //address or user not found
        if (result == null)
        {
            return null;
        }

        return result;
    }
}