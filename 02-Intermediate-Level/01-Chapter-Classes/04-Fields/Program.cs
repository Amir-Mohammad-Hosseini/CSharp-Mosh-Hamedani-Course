namespace Fields
{
    class Program
    {
        static void Main(string[] args)
        {
            var customer = new Customer(15);
            customer.Orders.Add(new Order());
            customer.Orders.Add(new Order());

            Console.WriteLine("Customer Orders Count: " + customer.Orders.Count);
        }
    }
}