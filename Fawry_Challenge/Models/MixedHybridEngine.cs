using Fawry_Challenge.Interfaces;

namespace Fawry_Challenge.Models
{
    public class MixedHybridEngine : IEngine
    {
        private GasolineEngine gasEngine = new GasolineEngine();
        private ElectronicEngine electricEngine = new ElectronicEngine();

        public void Increase()
        {
            Console.WriteLine("Hybrid engine increase...");
        }

        public void Decrease()
        {
            Console.WriteLine("Hybrid engine decrease...");
        }

        public void UpdateSpeed(int carSpeed)
        {
            if (carSpeed < 50)
            {
                Console.WriteLine("Hybrid using Electric Engine");
                electricEngine.UpdateSpeed(carSpeed);
            }
            else
            {
                Console.WriteLine("Hybrid using Gas Engine");
                gasEngine.UpdateSpeed(carSpeed);
            }
        }
    }
}
