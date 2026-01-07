namespace MovieRental.PaymentProviders
{
    public class PayPalPaymentProvider : IPaymentProvider
    {
        private readonly PayPalProvider _payPalProvider;

        public PayPalPaymentProvider(PayPalProvider payPalProvider)
        {
            _payPalProvider = payPalProvider;
        }

        public string ProviderName => "PayPal";

        public async Task<bool> ProcessPaymentAsync(double amount)
        {
            return await _payPalProvider.Pay(amount);
        }
    }
}
