namespace MovieRental.PaymentProviders
{
    public class MbWayPaymentProvider : IPaymentProvider
    {
        private readonly MbWayProvider _mbWayProvider;

        public MbWayPaymentProvider(MbWayProvider mbWayProvider)
        {
            _mbWayProvider = mbWayProvider;
        }

        public string ProviderName => "MBWay";

        public async Task<bool> ProcessPaymentAsync(double amount)
        {
            return await _mbWayProvider.Pay(amount);
        }
    }
}
