namespace TemperatureArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            TemperatureArray temperatureArray = new TemperatureArray();
            temperatureArray.Monday = 20.5m;
            temperatureArray.Tuesday = 22.0m;
            temperatureArray.Wednesday = 21.5m;
            temperatureArray.Thursday = 23.0m;
            temperatureArray.Friday = 22.5m;
            temperatureArray.Saturday = 24.0m;
            temperatureArray.Sunday = 23.5m;

            Console.WriteLine("Температури за тиждень:");
            Console.WriteLine($"Понеділок: {temperatureArray.Monday}");
            Console.WriteLine($"Вівторок: {temperatureArray.Tuesday}");
            Console.WriteLine($"Середа: {temperatureArray.Wednesday}");
            Console.WriteLine($"Четвер: {temperatureArray.Thursday}");
            Console.WriteLine($"П’ятниця: {temperatureArray.Friday}");
            Console.WriteLine($"Субота: {temperatureArray.Saturday}");
            Console.WriteLine($"Неділя: {temperatureArray.Sunday}");
            Console.WriteLine($"Середня температура: {temperatureArray.AverageTemperature():F1}");
        }
    }
}
