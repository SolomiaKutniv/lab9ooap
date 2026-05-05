using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    class Player
    {
        private IState state;

        public Player(IState state)
        {
            this.state = state;
            this.state.setContext(this);
        }

        public void changeState(IState state)
        {
            this.state = state;
            this.state.setContext(this);
        }

        public void doThis()
        {
            state.doThis();
        }

        public void doThat()
        {
            state.doThat();
        }
    }
}
