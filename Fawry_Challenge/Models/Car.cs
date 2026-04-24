using Fawry_Challenge.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fawry_Challenge.Models
{
    public class Car
    {
        private IEngine engine;
        private int speed = 0;

        public Car(IEngine engine)
        {
            this.engine = engine;
        }

        public void SetEngine(IEngine newEngine)
        {
            engine = newEngine;
            Console.WriteLine("Engine replaced!");
        }

        public void Start()
        {
            speed = 0;
            Console.WriteLine("Car started");
            engine.UpdateSpeed(speed);
        }

        public void Stop()
        {
            if (speed == 0)
            {
                Console.WriteLine("Car stopped");
            }
            else
            {
                Console.WriteLine("Stop failed! Speed must be 0");
            }
        }

        public void Accelerate()
        {
            if (speed < 200)
            {
                speed += 20;
                Console.WriteLine($"Car speed: {speed}");
                engine.UpdateSpeed(speed);
            }
        }

        public void Brake()
        {
            if (speed > 0)
            {
                speed -= 20;
                if (speed < 0) speed = 0;

                Console.WriteLine($"Car speed: {speed}");
                engine.UpdateSpeed(speed);
            }
        }
    }
}
