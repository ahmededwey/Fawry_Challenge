using Fawry_Challenge.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fawry_Challenge.Factories
{
    public class CarFactory
    {
        public Car CreateCar(string type)
        {
            switch (type.ToLower())
            {
                case "gas":
                    return new Car(new GasolineEngine());

                case "electric":
                    return new Car(new ElectronicEngine());

                case "hybrid":
                    return new Car(new MixedHybridEngine());

                default:
                    throw new Exception("Invalid engine type");
            }
        }
    }
}
