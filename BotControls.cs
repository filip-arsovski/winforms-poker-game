using System.Windows.Forms;

namespace Poker_Game
{
    internal class BotControls : PlayerControls
    {
        public Label Move { get; set; }

        public BotControls(PictureBox Photo, Label Name, PictureBox LeftCard,
            PictureBox RightCard, Label MoneyAmount,
            Label BetAmount, PictureBox Blind, Label Move) : 
            base(Photo, Name, LeftCard,
                 RightCard, MoneyAmount,
                 BetAmount, Blind)
        {
            this.Move = Move;
            Controls.Add(this.Move);
        }
    }
}
