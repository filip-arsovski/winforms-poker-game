using System;
using System.Drawing;

namespace Poker_Game
{
    public class HumanPlayer : Player
    {
        public HumanPlayer(string Name, int Money, PlayerID Id, Image Photo)
            : base(Name, Money, Id, Photo)
        {
            IsHuman = true;
        }

        public override PokerMove Play()
        {
            throw new NotImplementedException(); // this f-n shouldn't ever be called.
        }
    }
}
