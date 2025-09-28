using System;
using System.Collections.Generic;
using System.Drawing;

namespace Poker_Game
{
    public abstract class Player : IComparable<Player>
    { 
        public PlayerID Id { get; set; }
        public string Name { get; set; }
        public bool IsHuman { get; set; }
        public int Money { get; set; }
        public Image Photo { get; set; }
        public List<Deck> Cards { get; set; }
        public Hand Hand { get; set; }
        public string Blind { get; set; }
        public int Pot { get; set; }
        public static int HighestPot { get; set; }
        public int RaiseValue { get; set; }
        public bool Checked { get; set; }
        public Random Random { get; set; } = new Random();

        public Player(string Name, int Money, PlayerID Id, Image Photo) 
        { 
            this.Name = Name;
            this.Money = Money;
            this.Id = Id;
            this.Photo = Photo;
            Checked = false;
            Cards = new List<Deck>(2);
            Hand = new Hand();
        }

        public abstract PokerMove Play();

        public void SortCards()
        {
            for(int i = 0; i < 4; i++)
            {
                for(int j = i + 1; j < 5; j++)
                {
                    if ((int)Hand.Cards[i] % 13 < (int)Hand.Cards[j] % 13)
                    {
                        Deck tmp = Hand.Cards[i];
                        Hand.Cards[i] = Hand.Cards[j];
                        Hand.Cards[j] = tmp;
                    }
                }
            }
        }

        public bool ShowCards()
        { return Random.Next(2) == 1 ? true : false; }

        public bool CheckAllowed()
        {
            return Pot == HighestPot || Money == 0;
        }

        public bool RaiseAllowed()
        {
            return Money + Pot > HighestPot && Money != 0;
        }

        public bool CallAllowed()
        {
            return Money != 0 && Pot < HighestPot;
        }

        public bool FoldAllowed()
        {
            // technically you can fold any time, but folding when all in 
            // is just ridiculous.
            return Money != 0 && Pot != HighestPot;
        }

         public int CompareTo(Player other)
         {
             if(Game.Hand(this.Hand.Cards).CompareTo(Game.Hand(other.Hand.Cards)) == 0)
             {
                return Game.CompareKickers(this.Hand.Cards, other.Hand.Cards);

             } else
             {
                 return Game.Hand(this.Hand.Cards).CompareTo(Game.Hand(other.Hand.Cards));
             }
         }

        /*public int CompareTo(Player other)
        {
            return Game.Hand(this.Hand).CompareTo(Game.Hand(other.Hand));
        }*/
    }
}
