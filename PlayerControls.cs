using System.Collections.Generic;
using System.Windows.Forms;

namespace Poker_Game
{
    internal class PlayerControls
    {
        public PictureBox Photo { get; set; }
        public Label Name { get; set; }
        public PictureBox LeftCard { get; set; }
        public PictureBox RightCard { get; set; }
        public Label MoneyAmount { get; set; }
        public Label BetAmount { get; set; }
        public PictureBox Blind { get; set; }
        public List<Control> Controls { get; set; }

        public PlayerControls(PictureBox Photo, Label Name, PictureBox LeftCard,
                                PictureBox RightCard, Label MoneyAmount,
                                Label BetAmount, PictureBox Blind)
        {
            this.Photo = Photo;
            this.Name = Name;
            this.LeftCard = LeftCard;
            this.RightCard = RightCard;
            this.MoneyAmount = MoneyAmount;
            this.BetAmount = BetAmount;
            this.Blind = Blind;

            Controls = new List<Control>
            {
                this.Photo,
                this.Name,
                this.LeftCard,
                this.RightCard,
                this.MoneyAmount,
                this.BetAmount,
                this.Blind
            };
        }
    }
}
