using System;
using System.Collections.Generic;
using System.Text;

namespace TemperatureArray
{
    internal class TemperatureArray
    {
        private decimal[] _temperatures = new decimal[7];

        public decimal Monday { get => _temperatures[0]; set => _temperatures[0] = value; }
        public decimal Tuesday { get => _temperatures[1]; set => _temperatures[1] = value; }
        public decimal Wednesday { get => _temperatures[2]; set => _temperatures[2] = value; }
        public decimal Thursday { get => _temperatures[3]; set => _temperatures[3] = value; }
        public decimal Friday { get => _temperatures[4]; set => _temperatures[4] = value; }
        public decimal Saturday { get => _temperatures[5]; set => _temperatures[5] = value; }
        public decimal Sunday { get => _temperatures[6]; set => _temperatures[6] = value; }

        public decimal this[int index]
        {
            get => _temperatures[index];
            set => _temperatures[index] = value;
        }

        public decimal AverageTemperature()
        {
            return _temperatures.Average();
        }
    }
}
