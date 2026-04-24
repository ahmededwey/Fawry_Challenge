using Fawry_Challenge.Factories;
using Fawry_Challenge.Models;

namespace Fawry_Challenge
{
    class Program
    {
        static void Main(string[] args)
        {
            CarFactory factory = new CarFactory();

            Car car = factory.CreateCar("hybrid"); // i use factory design Pattern to choose which type of Engines i will use

            car.Start();

            car.Accelerate(); // 20
            car.Accelerate(); // 40
            car.Accelerate(); // 60 (switch to gas)

            car.Brake();      // 40 (back to electric)

            car.Stop();      

            car.Brake();
            car.Brake();

            car.Stop();       

          
            car.SetEngine(new GasolineEngine());

            car.Start();
            car.Accelerate();
        }
    }

}
