using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poker_Game
{
    public class BotPlayer: Player
    {
        public BotPlayer(string Name, int Money, PlayerID Id, Image Photo)
            :base(Name, Money, Id, Photo)
        {
            IsHuman = false;
        }  

        public override PokerMove Play()
        {
            List<PokerMove> allowedMoves = new List<PokerMove>();

            if (CheckAllowed()) allowedMoves.Add(PokerMove.Check);
            if (CallAllowed())  allowedMoves.Add(PokerMove.Call);
            if (FoldAllowed())  allowedMoves.Add(PokerMove.Fold);
            if (RaiseAllowed()) allowedMoves.Add(PokerMove.Raise);

            int rng = Random.Next(0, allowedMoves.Count);

            if(allowedMoves[rng] == PokerMove.Raise)
            {
                if (Money > HighestPot - Pot + 10)
                {
                    RaiseValue = Random.Next(HighestPot - Pot + 10, Money);
                    RaiseValue -= RaiseValue % 10;
                }    
                else
                    RaiseValue = Money;
            }

            return allowedMoves[rng];
        }
    }
}
