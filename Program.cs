using System.Diagnostics;
namespace Time
{
    public static class Program
    {
        private static Time time = new Time();

        public static void Main()
        {
            time.Start();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Title = "> Time v1.0";
            while (true)
            {
                SendMsgLine(time.OutputTime());
                Thread.Sleep(1000);
            }
        }

        public static void SendMsgLine(string msg)
        {
            Console.Clear();
            Console.WriteLine(msg);
            Console.Write("> ");
        }
    }

    public class Time
    {
        private Stopwatch sw = new Stopwatch();

        public uint seconds;
        public uint minutes;
        public uint hours;

        public void Start()
        {
            sw.Start();
        }

        public string OutputTime()
        {
            if (sw.ElapsedMilliseconds >= 1000)
            {
                sw.Restart();
                AddSeconds();
            }
            return $"| {seconds:D2}:{minutes:D2}:{hours:D2}";
        }

        private void AddSeconds()
        {
            seconds++;
            if (seconds >= 60)
            {
                seconds = 0;
                AddMinutes();
            }
        }

        private void AddMinutes()
        {
            minutes++;
            if (minutes >= 60)
            {
                minutes = 0;
                AddHours();
            }
        }

        private void AddHours()
        {
            hours++;
        }
    }
}
