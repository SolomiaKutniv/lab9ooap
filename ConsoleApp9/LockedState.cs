using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    class LockedState : IState
    {
        private Player context;

        public void setContext(Player context)
        {
            this.context = context;
        }

        public void doThis()
        {
            Console.WriteLine("Плеєр заблоковано! Розблокуйте.");
        }

        public void doThat()
        {
            Console.WriteLine("Плеєр заблоковано!");
        }
    }
}
