namespace ConstructorInheritance
{
    public class Car : Vehicle
    {
        public Car(string registerationNumber) : base(registerationNumber)
        {
            Console.WriteLine("Car is being initialized! " + registerationNumber);
        }
    }
}