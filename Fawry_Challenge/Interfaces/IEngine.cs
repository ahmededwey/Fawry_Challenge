using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fawry_Challenge.Interfaces
{
    public interface IEngine
    {
        void Increase();
        void Decrease();
        void UpdateSpeed(int carSpeed);
    }
}
