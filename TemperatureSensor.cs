using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonitoramentoTemperatura
{
    internal class TemperatureSensor
    {
        public event Action<double>? TemperatureExceeded;

        private const double SafeLimit = 100.0;

        public void AddReading(double temperature)
        {
            if (temperature > SafeLimit)
            {
                TemperatureExceeded?.Invoke(temperature);
            }
        }
    }
}
