using System.Collections.Generic;
namespace Fields
{
    public class Customer
    {
        public int Id;
        public string Name;
        public List<Order> Orders = new List<Order>();

        public Customer(int id)
                {
                    this.Id = id;
                }
        public Customer(int id , string name) : this(id) 
                {
                    this.Name = name;
                }

        public override bool Equals(object? obj)
        {
            return obj is Customer customer &&
                   Id == customer.Id;
        }

        public void Promote()
        {
            Orders = new List<Order> ();
            // ...
        }
    }
}