using System;

namespace MonitoramentoTemperatura
{
    internal class Program
    {
        static void Main()
        {
            var sensor = new TemperatureSensor();
            sensor.TemperatureExceeded += OnTemperatureExceeded;

            Console.WriteLine("Digite leituras de temperatura (°C). Digite 'sair' para encerrar.");

            while (true)
            {
                Console.Write("Temperatura: ");
                string entrada = (Console.ReadLine() ?? "").Trim().ToLower();

                if (entrada == "sair")
                    break;

                if (!double.TryParse(entrada, out double temp))
                {
                    Console.WriteLine("Valor inválido. Digite um número (ex: 95 ou 120.5).");
                    continue;
                }

                sensor.AddReading(temp);
            }
        }

        private static void OnTemperatureExceeded(double temperature)
        {
            Console.WriteLine($"ALERTA! Temperatura excedida: {temperature}°C (limite: 100°C).");
        }
    }
}