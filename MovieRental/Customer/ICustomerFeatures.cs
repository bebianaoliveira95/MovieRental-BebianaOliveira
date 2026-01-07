namespace MovieRental.Customer
{
    public interface ICustomerFeatures
    {
        Task<Customers> Save(Customers customer);
        Task<List<Customers>> GetAll();
        Task<Customers?> GetById(int id);
    }
}
