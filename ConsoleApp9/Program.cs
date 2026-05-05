using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player(new UnlockedState());

            player.doThis(); // грає
            player.doThat(); // пауза

            Console.WriteLine("\nБлокуємо");
            player.changeState(new LockedState());

            player.doThis();
            player.doThat();

            Console.WriteLine("\nРозряджено");
            player.changeState(new LowBatteryState());

            player.doThis();
            player.doThat();

            Console.ReadKey();
        }
    }
}
