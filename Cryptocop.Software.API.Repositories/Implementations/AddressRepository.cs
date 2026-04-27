using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Models.Entities;
using Cryptocop.Software.API.Models.InputModels;
using Cryptocop.Software.API.Repositories.Contexts;
using Cryptocop.Software.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cryptocop.Software.API.Repositories.Implementations;

public class AddressRepository : IAddressRepository
{
    private readonly CryptoCopDbContext _dbContext;

    public AddressRepository(CryptoCopDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<IEnumerable<AddressDto>> GetAllAddressesAsync(string email)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var addresses = await _dbContext
                        .Addresses
                        .Where(a => a.UserId == userId)
                        .Select(a => new AddressDto
                        {
                            Id = a.Id,
                            StreetName = a.StreetName,
                            HouseNumber = a.HouseNumber,
                            ZipCode = a.ZipCode,
                            Country = a.Country,
                            City = a.City,
                        }).ToListAsync();

        if (addresses.Count() == 0)
        {
            return new List<AddressDto>();
        }

        return addresses;
    }

    public async Task<int?> AddAddressAsync(string email, AddressInputModel address)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var addressEntity = new Address
        {
            StreetName = address.StreetName,
            HouseNumber = address.HouseNumber,
            ZipCode = address.ZipCode,
            Country = address.Country,
            City = address.City,
            UserId = userId
        };

        await _dbContext.Addresses.AddAsync(addressEntity);
        await _dbContext.SaveChangesAsync();

        return addressEntity.Id;
    }

    public async Task<int?> DeleteAddressAsync(string email, int addressId)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        var userId = user.Id;

        var address = await _dbContext.Addresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

        if (address == null)
        {
            return null;
        }

        _dbContext.Addresses.Remove(address);
        await _dbContext.SaveChangesAsync();

        return addressId;
    }
}