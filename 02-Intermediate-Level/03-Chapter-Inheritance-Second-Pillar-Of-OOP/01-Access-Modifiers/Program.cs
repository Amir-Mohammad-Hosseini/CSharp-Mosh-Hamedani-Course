using Amazon;
namespace AccessModifiers
{
    class GoldCustomer : Customer
    {
        public void OfferVoucher()
        {
            var calculator = new RateCalculate();
            var rating = calculator.Calculate(this);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            var customer = new Customer();
        }
    }
}