using Fawry_Challenge.Interfaces;

namespace Fawry_Challenge.Models
{
    public class ElectronicEngine : IEngine
    {
        private int speed = 0;

        public void Increase()
        {
            speed++;
            Console.WriteLine($"Electric Engine Speed: {speed}");
        }

        public void Decrease()
        {
            if (speed > 0)
                speed--;

            Console.WriteLine($"Electric Engine Speed: {speed}");
        }

        public void UpdateSpeed(int carSpeed)
        {
            Console.WriteLine($"Electric Engine running at car speed {carSpeed}");
        }
    }
}
