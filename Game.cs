using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Poker_Game
{
    public partial class Game : Form
    {
        private Timer Timer;
        private HumanPlayer HumanPlayer;
        private Dictionary<PlayerID, Player> Players;
        private Dictionary<PlayerID, Player> ActivePlayers;
        private Dictionary<PlayerID, PlayerControls> PlayerControls = new Dictionary<PlayerID, PlayerControls>();
        private Dictionary<Hands, string> HandStrings;
        private Dictionary<string, Image> Images;
        private List<Image> playerPhotos = new List<Image>();
        private List<PictureBox> CardControls;
        private List<string> playerNames;
        private bool gameOver;
        private bool roundOver = false;
        private bool startTimer = true;
        private bool drawScreen = true;
        private Player currentPlayer;
        private PlayerID lastPlayed;
        public int StartingMoney { get; set; }
        public int First { get; set; }
        public int PlayerTurn { get; set; }
        public List<Deck> CommunityCards { get; set; }
        public Random RNG { get; set; } = new Random();
        public List<Deck> RemainingCards { get; set; } = new List<Deck>(52);
        public Board NextCards { get; set; }

        public Game()
        {
            InitializeComponent();
            Timer = new Timer();
            Timer.Interval = 2000;
            Timer.Tick += PlayGame;
            LoadImages();
            mainMenuPanel.Visible = true;
            mainMenuPanel.Enabled = true;
            gameOverPanel.Visible = false;
            gameOverPanel.Enabled = false;
            gamePanel.Visible = false;
            gamePanel.Enabled = false;
            raiseValueTrackBar.KeyDown += RaiseValueTrackBar_KeyDown;
            raiseValueTrackBar.KeyDown += raiseValueTrackBar_ValueChanged;
            playerNames = new List<string>
            {
                 "James", "John", "Robert", "Michael", "William",
                "David", "Richard", "Joseph", "Thomas", "Charles",
                "Christopher", "Daniel", "Matthew", "Anthony", "Mark",
                "Donald", "Steven", "Paul", "Andrew", "Joshua",
                "Kenneth", "Kevin", "Brian", "George", "Edward",
                "Ronald", "Timothy", "Jason", "Jeffrey", "Ryan",
                "Jacob", "Gary", "Nicholas", "Eric", "Stephen",
                "Jonathan", "Larry", "Justin", "Scott", "Brandon",
                "Benjamin", "Samuel", "Gregory", "Alexander", "Patrick",
                "Frank", "Jack", "Dennis", "Jerry", "Tyler"
            };

            HandStrings = new Dictionary<Hands, string>
            {
                {Hands.HighCard, "high card"},
                {Hands.Pair, "pair"},
                {Hands.TwoPair, "two pair"},
                {Hands.ThreeOfAKind, "three of a kind"},
                {Hands.Straight, "straight"},
                {Hands.Flush, "flush"},
                {Hands.FullHouse, "full house"},
                {Hands.FourOfAKind, "four of a kind"},
                {Hands.StraightFlush, "straight flush"}
            };

            PlayerControls[PlayerID.HumanPlayer] = new PlayerControls(playerPhoto, playerName, playerCard1, 
                playerCard2, playerMoney, playerPot, playerBlind);
            PlayerControls[PlayerID.Bot1] = new BotControls(bot1Photo, bot1Name, bot1Card1,
                bot1Card2, bot1Money, bot1Pot, bot1Blind,lblBot1Action);
            PlayerControls[PlayerID.Bot2] = new BotControls(bot2Photo, bot2Name, bot2Card1,
                bot2Card2, bot2Money, bot2Pot, bot2Blind, lblBot2Action);
            PlayerControls[PlayerID.Bot3] = new BotControls(bot3Photo, bot3Name, bot3Card1,
                bot3Card2, bot3Money, bot3Pot, bot3Blind, lblBot3Action);

            CardControls = new List<PictureBox>
            {
                playerCard1,
                playerCard2,
                bot1Card1,
                bot1Card2,
                bot2Card1,
                bot2Card2,
                bot3Card1,
                bot3Card2,
                comCard1,
                comCard2,
                comCard3,
                comCard4,
                comCard5
            };
        }

        public void InitGame()
        {
            Debug.WriteLine($"InitGame is called.");
            lblPlayerHand.Visible = false;
            lblPlayerHand.Text = "";
            gameOver = false;
            StartingMoney = (int)nudStartingMoney.Value;

            List<int> takenIndices = new List<int>();
            List<string> takenNames = new List<string>();

            Players = new Dictionary<PlayerID, Player>();

            int index = RNG.Next(playerPhotos.Count);
            Image image = playerPhotos[index];
            takenIndices.Add(index);

            HumanPlayer = new HumanPlayer(tbPlayerName.Text, StartingMoney, PlayerID.HumanPlayer, image);

            Players.Add(HumanPlayer.Id, HumanPlayer);

            for (PlayerID ID = PlayerID.Bot1; ID <= (PlayerID) nudNumPlayers.Value; ID++)
            {
                int index1 = RNG.Next(playerNames.Count);
                while (takenNames.Contains(playerNames[index1]))
                {
                    index1 = RNG.Next(playerNames.Count);
                }

                int index2 = RNG.Next(playerPhotos.Count);
                while (takenIndices.Contains(index2))
                {
                    index2 = RNG.Next(playerPhotos.Count);
                }

                Players.Add(ID, new BotPlayer(playerNames[index1], StartingMoney, ID, playerPhotos[index2]));
                takenIndices.Add(index2);
                takenNames.Add(playerNames[index1]);
            }

            ActivePlayers = new Dictionary<PlayerID, Player>(Players);

            First = RNG.Next(0, Players.Count);
            PlayerTurn = First;

            SetBlinds();
            DealCards();
            UpdateForm();

            NextCards = Board.flop;

            CommunityCards = new List<Deck>(5);
            for (int i = 0; i < 5; i++)
            {
                Deck p1 = RemainingCards[RNG.Next(RemainingCards.Count)];
                CommunityCards.Add(p1);
                RemainingCards.Remove(p1);
            }
        }

        public void LoadImages()
        {
            Images = new Dictionary<string, Image>();

            // load card images
            foreach(string card in Enum.GetNames(typeof(Deck)))
            {
                Images[card.ToString()] = Image.FromFile($"..\\..\\Playing Cards\\{card}.png");
            }

            // load blind images
            Images["Small Blind"] = Image.FromFile($"..\\..\\Blinds\\Small blind.png");
            Images["Big Blind"] = Image.FromFile($"..\\..\\Blinds\\Big blind.png");
            Images["Dealer"] = Image.FromFile($"..\\..\\Blinds\\Dealer.png");

            // load eliminated image separately
            Images["eliminated"] = Image.FromFile($"..\\..\\Blinds\\eliminated.jpg");

            Images["back"] = Image.FromFile($"..\\..\\Playing Cards\\back.jpg");

            // load player photos
            List<string> playerImages = Directory.GetFiles(@"..\..\Player Photos").ToList();
            playerImages.ForEach(p => playerPhotos.Add(Image.FromFile(p)));

        }

        public void UpdateForm()
        {
            Debug.WriteLine($"UpdateForm is called.");
            foreach (PlayerID ID in Enum.GetValues(typeof(PlayerID)))
            {
                if (!Players.Keys.Contains(ID))
                {
                    foreach (Control C in PlayerControls[ID].Controls)
                    {
                        C.Visible = (C == PlayerControls[ID].Photo);
                    }

                    PlayerControls[ID].Photo.Image = Images["eliminated"];
                    continue;
                }

                if (!ActivePlayers.Keys.Contains(ID)) 
                {
                    PlayerControls[ID].LeftCard.Image = null;
                    PlayerControls[ID].RightCard.Image = null;
                } else if (ID == PlayerID.HumanPlayer)
                {
                    PlayerControls[ID].LeftCard.Image = Images[ActivePlayers[ID].Cards[0].ToString()];
                    PlayerControls[ID].RightCard.Image = Images[ActivePlayers[ID].Cards[1].ToString()];
                } else
                {
                    PlayerControls[ID].LeftCard.Image = Images["back"];
                    PlayerControls[ID].RightCard.Image = Images["back"];
                }

                PlayerControls[ID].Photo.Image = Players[ID].Photo;
                PlayerControls[ID].Name.Text = Players[ID].Name;
                PlayerControls[ID].MoneyAmount.Text = $"$ {Players[ID].Money}";
                PlayerControls[ID].BetAmount.Text = $"$ {Players[ID].Pot}";
                PlayerControls[ID].Blind.Image = (Players[ID].Blind != "No Blind") ? Images[Players[ID].Blind] : null;
               
            }

            // Track bar
            raiseValueTrackBar.Value = raiseValueTrackBar.Minimum;
            tbValueToRaise.Text = (Player.HighestPot - HumanPlayer.Pot).ToString();
            raiseValueTrackBar.Enabled = (HumanPlayer == ActivePlayers.Values.ElementAt(PlayerTurn));

            // Player buttons
            if (HumanPlayer == ActivePlayers.Values.ElementAt(PlayerTurn))
            {
                btnCall.Enabled = HumanPlayer.CallAllowed();
                btnRaise.Enabled = false;
                btnFold.Enabled = true;
                btnCheck.Enabled = HumanPlayer.CheckAllowed();
            }
            else
            {
                btnCall.Enabled = false;
                btnRaise.Enabled = false;
                btnCheck.Enabled = false;
                btnFold.Enabled = false;
            }

            gamePanel.Invalidate(true);
        }

        public void DealCards()
        {
            Debug.WriteLine($"DealCards is called.");
            RemainingCards.Clear();

            foreach(Deck card in Enum.GetValues(typeof(Deck)))
            {
                RemainingCards.Add(card);
            }

            foreach (PlayerID ID in Players.Keys)
            {
                Players[ID].Cards.Clear();

                Deck card;

                card = RemainingCards[RNG.Next(RemainingCards.Count)];
                RemainingCards.Remove(card);
                Players[ID].Cards.Add(card);
                PlayerControls[ID].LeftCard.Tag = card;

                card = RemainingCards[RNG.Next(RemainingCards.Count)];
                RemainingCards.Remove(card);
                Players[ID].Cards.Add(card);
                PlayerControls[ID].RightCard.Tag = card;
            }
        }

        public void SetBlinds()
        {
            Debug.WriteLine($"SetBlinds is called.");
            Player.HighestPot = 0;

            foreach(Player P in Players.Values)
            {
                if (P == Players.Values.ElementAt(PlayerTurn))
                {
                    P.Blind = "Small Blind";
                    if (P.Money >= StartingMoney / 100)
                        P.Pot = StartingMoney / 100;
                    else
                        P.Pot = P.Money;
                }

                else if (P == Players.Values.ElementAt((PlayerTurn + 1) % Players.Count))
                {
                    P.Blind = "Big Blind";
                    if (P.Money >= StartingMoney / 50)
                    {
                        P.Pot = StartingMoney / 50;
                    } else
                    {
                        P.Pot = P.Money;
                    }
                }

                else
                {
                    P.Blind = "No Blind";
                    P.Pot = 0;
                }

                P.Money -= P.Pot;

                if(Player.HighestPot < P.Pot)
                    Player.HighestPot = P.Pot;
            } 

        }

        public void Call(Player P)
        {
            lastPlayed = P.Id;
            Debug.WriteLine($"Call is called by player: {P.Id}.");
            // Call logic here
            int callAmount = Player.HighestPot - P.Pot;
            if(P.Money < callAmount)
                callAmount = P.Money;
            P.Money -= callAmount;
            P.Pot += callAmount;
            P.Checked = true;

            // update round - after every move
            UpdateRound();
        }

        public void Check(Player P)
        {
            lastPlayed = P.Id;
            Debug.WriteLine($"Check is called by player: {P.Id}.");
            // Check logic here
            P.Checked = true;

            // update round - after every move
            UpdateRound();
        }

        public void Raise(Player P)
        {
            lastPlayed = P.Id;
            Debug.WriteLine($"Raise is called by player: {P.Id}.");
            // Raise logic here
            P.Pot += P.RaiseValue;
            P.Money -= P.RaiseValue;

            foreach(PlayerID ID in ActivePlayers.Keys)
                ActivePlayers[ID].Checked = false;

            if (Player.HighestPot < P.Pot)
                Player.HighestPot = P.Pot;

            // update round - after every move
            UpdateRound();
        }

        public void Fold(Player P)
        {
            lastPlayed = P.Id;
            Debug.WriteLine($"Fold is called by player: {P.Id}.");
            // Fold logic here

            ActivePlayers.Remove(P.Id);
            PlayerTurn = (PlayerTurn - 1) % ActivePlayers.Count;

            // update round - after every move
            UpdateRound();
        }

        private void PlayGame(object sender, EventArgs e)
        {
            Debug.WriteLine("PlayGame is called.");
            lblBot1Action.Text = "";
            lblBot2Action.Text = "";
            lblBot3Action.Text = "";

            if (ActivePlayers.Values.ElementAt(PlayerTurn).IsHuman)
            {
                Timer.Stop();
                Debug.WriteLine("Timer stopped because it's the user's turn (PlayGame).");
                return;
            }

            PokerMove movePlayed = ActivePlayers.Values.ElementAt(PlayerTurn).Play();
            
            (PlayerControls[ActivePlayers.Values.ElementAt(PlayerTurn).Id] as BotControls).Move.Text = $"I {movePlayed}.";
            
            switch (movePlayed)
            {
                case PokerMove.Raise: Raise(ActivePlayers.Values.ElementAt(PlayerTurn)); break;
                case PokerMove.Call: Call(ActivePlayers.Values.ElementAt(PlayerTurn)); break;
                case PokerMove.Check: Check(ActivePlayers.Values.ElementAt(PlayerTurn)); break;
                case PokerMove.Fold: Fold(ActivePlayers.Values.ElementAt(PlayerTurn)); break;
            }
        }

        public Player RoundWinner()
        {
            Debug.WriteLine("RoundWinner is called.");
            if (ActivePlayers.Count == 1) return ActivePlayers.First().Value;

            List<Deck> allCards = new List<Deck>();
            List<Deck> tmp = new List<Deck>();

            foreach(Player P in ActivePlayers.Values)
            {
                List<Hand> allCardCombinations = new List<Hand>();
                allCards.Clear();
                allCards.AddRange(CommunityCards);
                allCards.AddRange(P.Cards);
                for (int k = 0; k < 6; k++)
                {
                    for (int j = k + 1; j < 7; j++)
                    {
                        tmp.Clear();
                        tmp.AddRange(allCards);
                        tmp.Remove(allCards[k]);
                        tmp.Remove(allCards[j]);

                        allCardCombinations.Add(new Hand(tmp));
                    }
                }
                 
                P.Hand = allCardCombinations.Max();
            }

            List<Player> tempList = new List<Player>(ActivePlayers.Values);
            tempList.Sort((a, b) => b.CompareTo(a));

            foreach (Player P in tempList)
            {
                P.SortCards();
            }

            return tempList.First();
        }

        public async Task NewRound()
        {
            Debug.WriteLine("NewRound is called.");
            Timer.Stop();
            lblBot1Action.Text = "";
            lblBot2Action.Text = "";
            lblBot3Action.Text = "";
            btnCall.Enabled = false;
            btnRaise.Enabled = false;
            btnCheck.Enabled = false;
            btnFold.Enabled = false;
            raiseValueTrackBar.Enabled = false;

            // show cards

            drawScreen = false;
            gamePanel.Invalidate(true);
            foreach (PlayerID ID in ActivePlayers.Keys)
            {
                if (ActivePlayers[ID].ShowCards() || NextCards == Board.end)
                {
                    PlayerControls[ID].LeftCard.Image = Images[ActivePlayers[ID].Cards[0].ToString()];
                    PlayerControls[ID].RightCard.Image = Images[ActivePlayers[ID].Cards[1].ToString()];
                }
            }

            await Task.Delay(6000);
            drawScreen = true;

            Player winner = RoundWinner();

            if (ActivePlayers.Count != 1)
            {
                // show each player's hand
                roundOver = true;
                lblPlayerHand.Visible = true;

                foreach (Player P in ActivePlayers.Values)
                {
                    currentPlayer = P;
                    lblPlayerHand.Text = $"{currentPlayer.Name} has a {HandStrings[Hand(currentPlayer.Hand.Cards)]}.";
                    gamePanel.Invalidate(true);
                    await Task.Delay(10000);
                }

                drawScreen = false;
                gamePanel.Invalidate(true);
                lblPlayerHand.Text = $"{winner.Name} wins!";
                await Task.Delay(4000);
                drawScreen = true;

                roundOver = false;
                lblPlayerHand.Visible = false;
            }
            else
            {
                lblPlayerHand.Visible = true;
                lblPlayerHand.Text = $"{winner.Name} wins!";
                await Task.Delay(4000);
                lblPlayerHand.Visible = false;
            }

            

            foreach (Player P in Players.Values)
            {
                if(P.Pot <= winner.Pot)
                    winner.Money += P.Pot;

                if (P.Pot > winner.Pot)
                {
                    winner.Money += winner.Pot;
                    int rest = P.Pot - winner.Pot;
                    P.Money += rest;
                }    
            }

            comCard1.Image = null;
            comCard2.Image = null;
            comCard3.Image = null;
            comCard4.Image = null;
            comCard5.Image = null;
            comCard1.Tag = null;
            comCard2.Tag = null;
            comCard3.Tag = null;
            comCard4.Tag = null;
            comCard5.Tag = null;

            if (HumanPlayer.Money == 0) 
            {
                lblGameOver.Text = "Game Over, You Lose!";
                gamePanel.Visible = false;
                gamePanel.Enabled = false;
                gameOverPanel.Visible = true;
                gameOverPanel.Enabled = true;
                gameOver = true;
                return;
            }

            List<Player> tempList = new List<Player>(Players.Values);
            foreach (Player P in tempList)
            {
                if (P.Money == 0)
                {
                    Players.Remove(P.Id);
                }
            }

            if(Players.Count == 1)
            {
                lblGameOver.Text = "Game Over, You Win!";
                gamePanel.Visible = false;
                gamePanel.Enabled = false;
                gameOverPanel.Visible = true;
                gameOverPanel.Enabled = true;
                gameOver = true;
                return;
            }

            ActivePlayers = new Dictionary<PlayerID, Player>(Players);
            First = (First + 1) % Players.Count;
            PlayerTurn = First;

            SetBlinds();
            DealCards();

            foreach (Player P in ActivePlayers.Values)
            {
                P.Checked = false;
            }

            NextCards = Board.flop;

            CommunityCards.Clear();
            for (int i = 0; i < 5; i++)
            {
                Deck p1 = RemainingCards[RNG.Next(RemainingCards.Count)];
                CommunityCards.Add(p1);
                RemainingCards.Remove(p1);
            }

            roundOver = false;

            Timer.Start();
        }

        public async void UpdateRound()
        {
            Debug.WriteLine("UpdateRound is called.");
            PlayerTurn = (PlayerTurn + 1) % ActivePlayers.Count;

            if (ActivePlayers.Count == 1)
            {
                Debug.WriteLine("Everyone folded, NewRound will be called.");
                startTimer = !(lastPlayed == PlayerID.HumanPlayer);
                await NewRound();
                UpdateForm();
                return;
            }

            if (ActivePlayers.All(p => p.Value.Checked))
            {
                Debug.WriteLine("Everyone checked, update the round state.");
                foreach (Player P in ActivePlayers.Values)
                {
                    P.Checked = false;
                }

                switch (NextCards)
                {
                    case Board.flop:
                        comCard1.Image = Images[CommunityCards[0].ToString()];
                        comCard1.Tag = CommunityCards[0];
                        comCard2.Image = Images[CommunityCards[1].ToString()];
                        comCard2.Tag = CommunityCards[1];
                        comCard3.Image = Images[CommunityCards[2].ToString()];
                        comCard3.Tag = CommunityCards[2];
                        NextCards++;
                        break;
                    case Board.turn:
                        comCard4.Image = Images[CommunityCards[3].ToString()];
                        comCard4.Tag = CommunityCards[3];
                        NextCards++;
                        break;
                    case Board.river:
                        comCard5.Image = Images[CommunityCards[4].ToString()];
                        comCard5.Tag = CommunityCards[4];
                        NextCards++;
                        break;
                    case Board.end:
                        Debug.WriteLine("Reached board end.");
                        startTimer = !(lastPlayed == PlayerID.HumanPlayer);
                        await NewRound(); break;
                }
            }

            UpdateForm();
        }

        private void btnCall_Click(object sender, EventArgs e)
        {
            Call(HumanPlayer);
            if (startTimer == false)
            {
                Debug.WriteLine($"Player did NOT start the timer.");
                startTimer = true;
            }
            else if (!gameOver)
            {
                Debug.WriteLine($"Player DID start the timer.");
                Timer.Start();
            }
        }

        private void btnRaise_Click(object sender, EventArgs e)
        {
            Raise(HumanPlayer);
            if (startTimer == false)
            {
                Debug.WriteLine($"Player did NOT start the timer.");
                startTimer = true;
            }
            else if (!gameOver)
            {
                Debug.WriteLine($"Player DID start the timer.");
                Timer.Start();
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            Check(HumanPlayer);
            if (startTimer == false)
            {
                Debug.WriteLine($"Player did NOT start the timer.");
                startTimer = true;
            }
            else if (!gameOver)
            {
                Debug.WriteLine($"Player DID start the timer.");
                Timer.Start();
            }
        }

        private void raiseValueTrackBar_ValueChanged(object sender, EventArgs e)
        {
            // value 0 -> call (highestPot - Player.Pot)
            // value max -> all in (Player.Money)
            decimal lo = Player.HighestPot - HumanPlayer.Pot;
            decimal hi = HumanPlayer.Money;

            decimal x = (decimal)raiseValueTrackBar.Value / (decimal)raiseValueTrackBar.Maximum;
            int value = (int)(lo + x * (hi - lo));

            if (raiseValueTrackBar.Value != raiseValueTrackBar.Maximum && raiseValueTrackBar.Value != raiseValueTrackBar.Minimum)//?
                value = value - value % 10;

            //initial button configuration
            btnCheck.Enabled = false;

            if (value == 0)
            {
                btnCheck.Enabled = true;
                btnCall.Enabled = false;
                btnRaise.Enabled = false;
            }
            else if (raiseValueTrackBar.Value == raiseValueTrackBar.Minimum)
            {
                btnRaise.Text = "Raise";
                btnCall.Enabled = true;
                btnRaise.Enabled = false;

            }
            else if (raiseValueTrackBar.Value == raiseValueTrackBar.Maximum)
            {
                btnRaise.Text = "All in";
                btnCall.Enabled = false;
                btnRaise.Enabled = true;
            }
            else
            {
                btnRaise.Text = "Raise";
                btnCall.Enabled = false;
                btnRaise.Enabled = true;
            }

            tbValueToRaise.Text = value.ToString();

            HumanPlayer.RaiseValue = value;
        }
        private void RaiseValueTrackBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == (int)Keys.Right)
            {
                if(raiseValueTrackBar.Value != raiseValueTrackBar.Maximum)
                    raiseValueTrackBar.Value++;
            }

            if (e.KeyValue == (int)Keys.Left)
            {
                if (raiseValueTrackBar.Value != raiseValueTrackBar.Minimum)
                    raiseValueTrackBar.Value--;
            }     
        }

        private void btnFold_Click(object sender, EventArgs e)
        {
            Fold(HumanPlayer);
            if (startTimer == false)
            {
                Debug.WriteLine($"Player did NOT start the timer.");
                startTimer = true;
            }
            else if (!gameOver)
            {
                Debug.WriteLine($"Player DID start the timer.");
                Timer.Start();
            }
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            mainMenuPanel.Visible = false;
            mainMenuPanel.Enabled = false;
            gameOverPanel.Visible = false;
            gameOverPanel.Enabled = false;
            InitGame();
            gamePanel.Visible = true;
            gamePanel.Enabled = true;
            Timer.Start();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            mainMenuPanel.Visible = true;
            mainMenuPanel.Enabled = true;
            gameOverPanel.Visible = false;
            gameOverPanel.Enabled = false;
            gamePanel.Visible = false;
            gamePanel.Enabled = false;
        }

        private void Game_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (var item in Controls.OfType<PictureBox>())
            {
                item.Image?.Dispose();
            }

            foreach (Image img in Images.Values)
            { img?.Dispose(); }
        }

        private void DrawOutline(Graphics G, Control C, Color color)
        { 
            int width = 15;
            Pen outline = new Pen(color, width);

            Rectangle controlRect = new Rectangle(C.Location, C.ClientRectangle.Size);
            G.DrawRectangle(outline, controlRect);

            outline.Dispose();
        }

        private void gamePanel_Paint(object sender, PaintEventArgs e)
        {
            if (!drawScreen) return;

            if (roundOver)
            {
                List<PictureBox> pictureBoxes = CardControls
                    .Where(card => card.Tag != null && currentPlayer.Hand.Cards.Contains((Deck)card.Tag))
                    .ToList();

                foreach(PictureBox pictureBox in pictureBoxes)
                {
                    // draw outline over the cards of which the hand consists.
                    DrawOutline(e.Graphics, pictureBox, Color.Red);
                }
            }
            else
            {
                // draw outline over the player who's up next
                DrawOutline(e.Graphics, PlayerControls[ActivePlayers.Values.ElementAt(PlayerTurn).Id].Photo, Color.Blue);
            }
        }
    }
}
