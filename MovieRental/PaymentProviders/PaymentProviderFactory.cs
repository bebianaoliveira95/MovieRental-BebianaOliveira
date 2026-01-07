namespace MovieRental.PaymentProviders
{
    public class PaymentProviderFactory
    {
        private readonly IEnumerable<IPaymentProvider> _providers;

        public PaymentProviderFactory(IEnumerable<IPaymentProvider> providers)
        {
            _providers = providers;
        }

        public IPaymentProvider GetProvider(string paymentMethod)
        {
            var provider = _providers.FirstOrDefault(p =>
                p.ProviderName.Equals(paymentMethod, StringComparison.OrdinalIgnoreCase));

            if (provider == null)
                throw new ArgumentException($"Payment provider '{paymentMethod}' not supported");

            return provider;
        }
    }
}
