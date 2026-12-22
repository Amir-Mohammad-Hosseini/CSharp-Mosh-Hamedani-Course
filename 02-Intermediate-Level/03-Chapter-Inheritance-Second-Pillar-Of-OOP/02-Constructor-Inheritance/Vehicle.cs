namespace ConstructorInheritance
{
    public class Vehicle
    {
        private readonly string _registerationNumber;

        //public Vehicle()
        //{
            //Console.WriteLine("Vehicle is being initialized!");
        //}
        public Vehicle(string registerationNumber)
        {
            _registerationNumber = registerationNumber;
            Console.WriteLine("Vehicle is being initialized! " + _registerationNumber);
        }
    }
}