using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poker_Game
{
    public class Hand : IComparable<Hand>
    {
        public List<Deck> Cards { get; set; }

        public Hand(List<Deck> Cards) 
        {
            this.Cards = new List<Deck>(Cards);
        }

        public Hand()
        {
            Cards = new List<Deck>();
        }

        public int CompareTo(Hand other)
        {
            if (Game.Hand(this.Cards).CompareTo(Game.Hand(other.Cards)) == 0)
            {
                return Game.CompareKickers(this.Cards, other.Cards);
            }
            else
            {
                return Game.Hand(this.Cards).CompareTo(Game.Hand(other.Cards));
            }
        }
    }
}
