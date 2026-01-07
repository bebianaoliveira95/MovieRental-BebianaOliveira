using Microsoft.EntityFrameworkCore;
using MovieRental.Data;

namespace MovieRental.Customer
{
    public class CustomerFeatures : ICustomerFeatures
    {
        private readonly MovieRentalDbContext _movieRentalDb;

        public CustomerFeatures(MovieRentalDbContext movieRentalDb)
        {
            _movieRentalDb = movieRentalDb;
        }

        public async Task<Customers> Save(Customers customer)
        {
            _movieRentalDb.Customers.Add(customer);
            await _movieRentalDb.SaveChangesAsync();
            return customer;
        }

        public async Task<List<Customers>> GetAll()
        {
            return await _movieRentalDb.Customers
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Customers?> GetById(int id)
        {
            return await _movieRentalDb.Customers
                .Include(c => c.Rentals)
                .ThenInclude(r => r.Movie)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
