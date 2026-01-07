using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.PaymentProviders;

namespace MovieRental.Rental
{
	public class RentalFeatures : IRentalFeatures
	{
		private readonly MovieRentalDbContext _movieRentalDb;
        private readonly PaymentProviderFactory _paymentFactory;

        public RentalFeatures(MovieRentalDbContext movieRentalDb, PaymentProviderFactory paymentFactory)
        {
            _movieRentalDb = movieRentalDb;
            _paymentFactory = paymentFactory;
        }

        //TODO: make me async :(
        public async Task<Rental> Save(Rental rental)
        {
            var provider = _paymentFactory.GetProvider(rental.PaymentMethod);
            var paymentSuccess = await provider.ProcessPaymentAsync(rental.CalculateTotalPrice());

            if (!paymentSuccess)
            {
                throw new InvalidOperationException("Payment processing failed. Rental was not created.");
            }

            _movieRentalDb.Rentals.Add(rental);
            await _movieRentalDb.SaveChangesAsync();
            return rental;
        }

        //TODO: finish this method and create an endpoint for it
        public async Task<IEnumerable<Rental>> GetRentalsByCustomerName(string customerName)
        {
            return await _movieRentalDb.Rentals
                .Include(r => r.Movie)
                .Include(r => r.Customer)
                .Where(r => r.Customer != null && r.Customer.Name.Contains(customerName))
                .AsNoTracking()
                .ToListAsync();
        }

    }
}
