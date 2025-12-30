using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wecker
{
    internal static class MeinWecker
    {
        public static void WeckerStellen()
        {
            Console.WriteLine($"Aktuelle Zeit: {DateTime.Now.TimeOfDay}");
            var weckerKorrekt = false;
            TimeSpan weckerZeit = new TimeSpan(0,0,0);
            do
            {
                Console.Write("Bitte gib den Wcker an in folgenden Format HH:MM:SS : ");
                string eingabe = Console.ReadLine() ?? "00:00:00";
                if(!TimeSpan.TryParse(eingabe, out weckerZeit))
                {
                    Console.WriteLine("Falsches Format, bitte erneut versuchen!");
                    
                }
                else
                {
                    weckerKorrekt = true;
                }

            }
            while (!weckerKorrekt);

            while (true)
            {
                Thread.Sleep(1000);
                Console.Clear();
                Console.WriteLine($"Aktuelle Zeit: {DateTime.Now.TimeOfDay}");
                if (weckerZeit.Hours == DateTime.Now.TimeOfDay.Hours && weckerZeit.Minutes == DateTime.Now.TimeOfDay.Minutes && weckerZeit.Seconds == DateTime.Now.TimeOfDay.Seconds)
                {
                    for (int i = 0; i <= 10; i++)
                    {
                        for(int j = 0; j <= 4; j++)
                        {
                            Console.Beep(500, 100);
                            System.Threading.Thread.Sleep(50);
                        }
                        Thread.Sleep(500);
                    }
                }
            }

        }
    }
}
