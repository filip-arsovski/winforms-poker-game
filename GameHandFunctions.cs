using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Poker_Game
{
    public partial class Game: Form
    {
        public static bool Straight(List<Deck> hand)
        {
            List<int> tmp = new List<int>();
            foreach(Deck card in hand)
            {
                if ((int)card % 13 > 1)
                    tmp.Add((int)card % 13);
                else
                    tmp.Add((int)card % 13 + 13);
            }

            tmp.Sort();

            List<int> aceLow = new List<int> { 2, 3, 4, 5, 14 };

            if (tmp.Equals(aceLow))
            {
                return true;
            }
            else
            {
                for (int i = 0; i < tmp.Count - 1; i++)
                {
                    if (tmp[i] + 1 != tmp[i + 1])
                    {
                        return false;
                    }
                }

                return true;
            }

        }

        public static bool Flush(List<Deck> hand)
        {
            for (int i = 0; i < 4; i++)
            {
                if (hand.All(p => (int)p >= 13 * i + 1 && (int)p <= 13 * i + 13))
                    return true;
            }

            return false;

        }

        public static bool Pair(List<Deck> hand)
        {
            List<int> tmp = new List<int>();
            hand.ForEach(i => tmp.Add((int)i % 13));
            tmp.Sort();

            bool pred1 = tmp[0] == tmp[1] && tmp[1] != tmp[2] && tmp[2] != tmp[3] && tmp[3] != tmp[4] && tmp[4] != tmp[2];
            bool pred2 = tmp[1] == tmp[2] && tmp[1] != tmp[0] && tmp[1] != tmp[3] && tmp[0] != tmp[3] && tmp[3] != tmp[4] && tmp[4] != tmp[0];
            bool pred3 = tmp[2] == tmp[3] && tmp[2] != tmp[1] && tmp[2] != tmp[4] && tmp[0] != tmp[1] && tmp[1] != tmp[4] && tmp[4] != tmp[0];
            bool pred4 = tmp[3] == tmp[4] && tmp[2] != tmp[3] && tmp[0] != tmp[1] && tmp[1] != tmp[2] && tmp[2] != tmp[0];

            if (pred1 || pred2 || pred3 || pred4)
                return true;
            else return false;

        }

        public static bool TwoPair(List<Deck> hand)
        {
            List<int> tmp = new List<int>();
            hand.ForEach(i => tmp.Add((int)i % 13));
            tmp.Sort();
            // a a b b c
            // a a b c c
            // a b b c c

            bool pred1 = tmp[0] == tmp[1] && tmp[2] == tmp[3] && tmp[0] != tmp[2] && tmp[2] != tmp[4];
            bool pred2 = tmp[0] == tmp[1] && tmp[3] == tmp[4] && tmp[0] != tmp[2] && tmp[2] != tmp[4];
            bool pred3 = tmp[1] == tmp[2] && tmp[3] == tmp[4] && tmp[0] != tmp[2] && tmp[2] != tmp[4];

            if (pred1 || pred2 || pred3)
                return true;
            else return false;
        }

        public static bool ThreeOfAKind(List<Deck> hand)
        {
            List<int> tmp = new List<int>();
            hand.ForEach(i => tmp.Add((int)i % 13));
            tmp.Sort();
            // a a a b c
            // a b b b c
            // a b c c c

            bool pred1 = tmp[0] == tmp[1] && tmp[1] == tmp[2] && tmp[2] != tmp[3] && tmp[3] != tmp[4];
            bool pred2 = tmp[1] == tmp[2] && tmp[2] == tmp[3] && tmp[0] != tmp[1] && tmp[1] != tmp[4];
            bool pred3 = tmp[2] == tmp[3] && tmp[3] == tmp[4] && tmp[2] != tmp[1] && tmp[1] != tmp[0];

            if (pred1 || pred2 || pred3)
                return true;
            else return false;
        }

        public static bool FourOfAKind(List<Deck> hand)
        {
            List<int> tmp = new List<int>();
            hand.ForEach(i => tmp.Add((int)i % 13));
            tmp.Sort();
            // a a a a b
            // a b b b b

            bool pred1 = tmp[0] == tmp[1] && tmp[1] == tmp[2] && tmp[2] == tmp[3] && tmp[3] != tmp[4];
            bool pred2 = tmp[1] == tmp[2] && tmp[2] == tmp[3] && tmp[3] == tmp[4] && tmp[0] != tmp[1];

            if (pred1 || pred2)
                return true;
            else return false;
        }

        public static bool HighCard(List<Deck> hand)
        {
            return !Straight(hand) && !Flush(hand) && !Pair(hand) &&
                    !TwoPair(hand) && !ThreeOfAKind(hand) &&
                    !FourOfAKind(hand) && !StraightFlush(hand) && !FullHouse(hand);
        }

        public static bool StraightFlush(List<Deck> hand)
        {
            return Straight(hand) && Flush(hand);
        }

        public static bool FullHouse(List<Deck> hand)
        {
            List<int> tmp = new List<int>();
            hand.ForEach(i => tmp.Add((int)i % 13));
            tmp.Sort();
            // a a b b b
            // a a a b b

            bool pred1 = tmp[0] == tmp[1] && tmp[1] != tmp[2] && tmp[2] == tmp[3] && tmp[3] == tmp[4];
            bool pred2 = tmp[0] == tmp[1] && tmp[1] == tmp[2] && tmp[2] != tmp[3] && tmp[3] == tmp[4];

            if (pred1 || pred2)
                return true;
            else return false;
        }

        public static Hands Hand(List<Deck> hand)
        {
            if (HighCard(hand))
            { return Hands.HighCard; }

            else if (Pair(hand))
            { return Hands.Pair; }

            else if (TwoPair(hand))
            { return Hands.TwoPair; }

            else if (ThreeOfAKind(hand))
            { return Hands.ThreeOfAKind; }

            else if (StraightFlush(hand))
            { return Hands.StraightFlush; }

            else if (Straight(hand))
            { return Hands.Straight; }

            else if (Flush(hand))
            { return Hands.Flush; }

            else if (FullHouse(hand))
            { return Hands.FullHouse; }

            else if (FourOfAKind(hand))
            { return Hands.FourOfAKind; } // i can turn this to else

            else return Hands.HighCard; //dummy value
        }

        public static int CompareKickers(List<Deck> hand1, List<Deck> hand2)
        {
            List<int> tmpHand1 = new List<int>();
            List<int> tmpHand2 = new List<int>();
            List<int> aceLowStraight = new List<int>() { 14, 5, 4, 3, 2 };           

            foreach (Deck element in hand1)
            {
                if ((int)element % 13 <= 1) // check if element is king or ace
                    tmpHand1.Add((int)element % 13 + 13);
                else
                    tmpHand1.Add((int)element % 13);
            }

            tmpHand1.Sort((a, b) => b.CompareTo(a));
            if (tmpHand1.SequenceEqual(aceLowStraight))
            {
                tmpHand1[0] = 1;
                tmpHand1.Sort((a, b) => b.CompareTo(a));
            }
                
            foreach (Deck element in hand2)
            {
                if ((int)element % 13 <= 1) // check if element is king or ace
                    tmpHand2.Add((int)element % 13 + 13);
                else
                    tmpHand2.Add((int)element % 13);
            }

            tmpHand2.Sort((a, b) => b.CompareTo(a));
            if (tmpHand2.SequenceEqual(aceLowStraight))
            {
                tmpHand2[0] = 1;
                tmpHand2.Sort((a, b) => b.CompareTo(a));
            }

            for(int i = 0; i < tmpHand1.Count; i++)
            {
                if (tmpHand1[i] > tmpHand2[i])
                    return 1;
                if (tmpHand1[i] < tmpHand2[i])
                    return -1;
            }

            return 0;
        }
    }
}
