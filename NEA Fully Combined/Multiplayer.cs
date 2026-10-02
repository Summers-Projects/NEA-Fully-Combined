using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_Fully_Combined
{
    public partial class Multiplayer : Form
    {
        Deck testDeck = new Deck();
        Random random = new Random();
        int cardPos = 0;
        int Turn = 1;
        int NumOfPlayers = 4;
        int TurnsLeft = 0;
        int MissGoes = 0;
        bool BeingMoved = false;
        string CardBeingMoved = "";
        (string, int) BetweenClickEvents = ("", 0);
        PictureBox DrawPilePic = new PictureBox();
        PictureCard DiscardPilePic = new PictureCard();
        PictureBox ChosenCard = new PictureBox();
        List<PictureCard> BoardCards = new List<PictureCard>();
        Button BackBTN = new Button();
        Label ActionLBL = new Label(); // Banner that says what the opponent is doing
        bool GameEnded = false; // Stops the game carrying on after the final scores are shown
        bool PowerBusy = false; // True while a power is being shown so a second click can't run it twice
        int animationsRunning = 0; // Clicks are ignored while a card is sliding
        Image cardBackImg;
        Dictionary<int, string> CardDict = new Dictionary<int, string>
            {
                { 1, "Ace" }, {2, "Two"}, {3, "Three"}, {4, "Four"}, {5, "Five"}, {6, "Six"}, {7, "Seven"}, {8, "Eight"}, {9, "Nine"}, {10, "Ten"}, {11, "Jack"}, {12, "Queen"}, {13, "King"}
            };
        CardPredictDict matrixP2 = new CardPredictDict();
        CardPredictDict matrixP3 = new CardPredictDict();
        CardPredictDict matrixP4 = new CardPredictDict();
        Label TurnsLeftLBL = new Label();
        Label MissGoesLBL = new Label();
        Label P1Turn = new Label();
        Label P2Turn = new Label();
        Label P3Turn = new Label();
        Label P4Turn = new Label();
        public Multiplayer()
        {
            InitializeComponent();
        }

        private void Multiplayer_Load(object sender, EventArgs e)
        {
            testDeck.MakeDeck(1);
            testDeck.ShuffleDeck();
            for (int i = 1; i < 53; i++)
            {
                testDeck.SetPosition(i);
            }
            SetPictureBoxes();
            BackColor = Color.Green;
            WindowState = FormWindowState.Maximized;
            foreach (PictureCard pic in BoardCards)
            {
                pic.SetNullPic();
                //if (pic.GetPlayer() != Turn)
                //{

                //}
                //else
                //{
                //    pic.SetPic(CardDict[LetterToNum(pic.GetCard().GetNum())], pic.GetCard().GetSuit());
                //}
            }
            // The two cards the player is allowed to see at the start
            BoardCards[0].SetPic(CardDict[LetterToNum(BoardCards[0].GetCard().GetNum())], BoardCards[0].GetCard().GetSuit());
            BoardCards[1].SetPic(CardDict[LetterToNum(BoardCards[1].GetCard().GetNum())], BoardCards[1].GetCard().GetSuit());
            ChosenCard.Location = new Point(800, 300);
            ChosenCard.Size = new Size(150, 150);
            ChosenCard.SizeMode = PictureBoxSizeMode.StretchImage;
            Controls.Add(ChosenCard);
            TurnsLeftLBL.Location = new Point(1000, 50);
            TurnsLeftLBL.Size = new Size(100, 30);
            TurnsLeftLBL.Text = $"Turns Left: {TurnsLeft}";
            Controls.Add(TurnsLeftLBL);
            MissGoesLBL.Location = new Point(1000, 80);
            MissGoesLBL.Size = new Size(100, 30);
            MissGoesLBL.Text = $"Goes to miss: {MissGoes}";
            Controls.Add(MissGoesLBL);
            P1Turn.Location = new Point(500, 520);
            P1Turn.Size = new Size(100, 30);
            P1Turn.Text = "Players Turn";
            Controls.Add(P1Turn);
            P2Turn.Location = new Point(10, 270);
            P2Turn.Size = new Size(100, 30);
            P2Turn.Text = "Players Turn";
            Controls.Add(P2Turn);
            P2Turn.Hide();
            P3Turn.Location = new Point(500, 230);
            P3Turn.Size = new Size(100, 30);
            P3Turn.Text = "Players Turn";
            Controls.Add(P3Turn);
            P3Turn.Hide();
            P4Turn.Location = new Point(1000, 270);
            P4Turn.Size = new Size(100, 30);
            P4Turn.Text = "Players Turn";
            Controls.Add(P4Turn);
            P4Turn.Hide();
            BackBTN.Location = new Point(10, 10);
            BackBTN.Size = new Size(90, 35);
            BackBTN.BackColor = Color.LightGray;
            BackBTN.Text = "Back";
            BackBTN.Click += new EventHandler(BackBTN_Click);
            Controls.Add(BackBTN);
            ActionLBL.Location = new Point(180, 262);
            ActionLBL.Size = new Size(810, 50);
            ActionLBL.AutoSize = false;
            ActionLBL.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ActionLBL.TextAlign = ContentAlignment.MiddleCenter;
            ActionLBL.ForeColor = Color.Black;
            Controls.Add(ActionLBL);
            ActionLBL.Hide();
            InitialiseAI();
        }
        private void BackBTN_Click(object sender, EventArgs e)
        { //Closes this form, the main menu form is shown again when this happens
            Close();
        }
        private void TurnChange()
        {
            if (IsDisposed || GameEnded) return; //Stops the AI carrying on if the form was closed or the game is over
            ClearAction();
            if (cardPos >= testDeck.Count())
            { //Every card has been drawn so the draw pile has run out and the game is over
                DrawPilePic.Hide();
                EndGame("The draw pile has run out!\n\n");
                return;
            }
            if (TurnsLeft == 0)
            { // This is done if knock has not been done.
                if (Turn == NumOfPlayers)
                { // This resets the turn from 4 to 1
                    Turn = 1;
                }
                else
                {
                    Turn++;
                }
            }
            else
            {
                if (TurnsLeft == 1)
                {
                    EndGame();
                    return;
                }
                else
                {
                    if (Turn == NumOfPlayers)
                    {
                        Turn = 1;
                    }
                    else
                    {
                        Turn++;
                    }
                    TurnsLeft--;
                }
            }
            foreach (PictureCard pic in BoardCards)
            {
                if (pic.GetPlayer() != Turn)
                {
                    pic.SetNullPic();
                }
                // Was used to check cards were going to the right place and working correctly
                //else
                //{
                //    pic.SetPic(CardDict[LetterToNum(pic.GetCard().GetNum())], pic.GetCard().GetSuit());
                //}
            }
            //Updates labels
            TurnsLeftLBL.Text = $"Turns Left: {TurnsLeft}";
            MissGoesLBL.Text = $"Goes to miss: {MissGoes}";
            if (Turn == 1)
            { //Shows the labels according to whoevers turn it is
                P1Turn.Show();
                P4Turn.Hide();
            }
            else if (Turn == 2)
            {
                P2Turn.Show();
                P1Turn.Hide();
            }
            else if (Turn == 3)
            {
                P3Turn.Show();
                P2Turn.Hide();
            }
            else if (Turn == 4)
            {
                P4Turn.Show();
                P3Turn.Hide();
            }
            if (Turn != 1)
            {
                AITurn();
            }
        }
        private void EndGame(string reason = "")
        {
            if (IsDisposed) return;
            GameEnded = true;
            int totalScoreP1 = 0;
            int totalScoreP2 = 0;
            int totalScoreP3 = 0;
            int totalScoreP4 = 0;
            string P1Pos = "";
            string P2Pos = "";
            string P3Pos = "";
            string P4Pos = "";
            foreach (PictureCard pic in BoardCards)
            { // Tallies scores for each card left on the table
                if (pic.GetPlayer() == 1 && pic.GetExists() == true)
                {
                    totalScoreP1 += pic.GetCard().GetCardScore();
                }
                else if (pic.GetPlayer() == 2 && pic.GetExists() == true)
                {
                    totalScoreP2 += pic.GetCard().GetCardScore();
                }
                else if (pic.GetPlayer() == 3 && pic.GetExists() == true)
                {
                    totalScoreP3 += pic.GetCard().GetCardScore();
                }
                else if (pic.GetPlayer() == 4 && pic.GetExists() == true)
                {
                    totalScoreP4 += pic.GetCard().GetCardScore();
                }
            }
            if (totalScoreP1 < totalScoreP2 && totalScoreP1 < totalScoreP3 && totalScoreP1 < totalScoreP4)
            {
                P1Pos = "WIN";
            }
            else if (totalScoreP2 < totalScoreP1 && totalScoreP2 < totalScoreP3 && totalScoreP2 < totalScoreP4)
            {
                P2Pos = "WIN";
            }
            else if (totalScoreP3 < totalScoreP1 && totalScoreP3 < totalScoreP2 && totalScoreP3 < totalScoreP4)
            {
                P3Pos = "WIN";
            }
            else if (totalScoreP4 < totalScoreP1 && totalScoreP4 < totalScoreP2 && totalScoreP4 < totalScoreP3)
            {
                P4Pos = "WIN";
            }
            MessageBox.Show(reason + $"Player 1  {totalScoreP1}  {P1Pos}" +
                $"  Player 2  {totalScoreP2}  {P2Pos}" +
                $"  Player 3  {totalScoreP3}  {P3Pos}" +
                $"  Player 4  {totalScoreP4}  {P4Pos}");
        }
        private void SetPictureBoxes()
        {
            int x = 500;
            int y = 550;
            //PB for player 1
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    PictureCard pictureCard = new PictureCard();
                    pictureCard.SetPicture(x, y, CardDict[LetterToNum(testDeck.GetCardNum(cardPos))], testDeck.GetCardSuit(cardPos));
                    pictureCard.GetPicture().Click += new EventHandler(PictureCard_Click);
                    Controls.Add(pictureCard.GetPicture());
                    pictureCard.GetPicture().BringToFront();
                    pictureCard.SetCard(testDeck.GetCard(cardPos));
                    pictureCard.SetPlayer(1);
                    BoardCards.Add(pictureCard);
                    cardPos++;
                    x += 80;
                }
                y += 105;
                x = 500;
            }
            x = 10;
            y = 300;
            //PB for player 2
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    PictureCard pictureCard = new PictureCard();
                    pictureCard.SetPicture(x, y, CardDict[LetterToNum(testDeck.GetCardNum(cardPos))], testDeck.GetCardSuit(cardPos));
                    pictureCard.GetPicture().Click += new EventHandler(PictureCard_Click);
                    Controls.Add(pictureCard.GetPicture());
                    pictureCard.GetPicture().BringToFront();
                    pictureCard.SetCard(testDeck.GetCard(cardPos));
                    pictureCard.SetPlayer(2);
                    BoardCards.Add(pictureCard);
                    cardPos++;
                    x += 80;
                }
                y += 105;
                x = 10;
            }
            x = 500;
            y = 10;
            //PB for player 3
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    PictureCard pictureCard = new PictureCard();
                    pictureCard.SetPicture(x, y, CardDict[LetterToNum(testDeck.GetCardNum(cardPos))], testDeck.GetCardSuit(cardPos));
                    pictureCard.GetPicture().Click += new EventHandler(PictureCard_Click);
                    Controls.Add(pictureCard.GetPicture());
                    pictureCard.GetPicture().BringToFront();
                    pictureCard.SetCard(testDeck.GetCard(cardPos));
                    pictureCard.SetPlayer(3);
                    BoardCards.Add(pictureCard);
                    cardPos++;
                    x += 80;
                }
                y += 105;
                x = 500;
            }
            x = 1000;
            y = 300;
            //PB for player 4
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    PictureCard pictureCard = new PictureCard();
                    pictureCard.SetPicture(x, y, CardDict[LetterToNum(testDeck.GetCardNum(cardPos))], testDeck.GetCardSuit(cardPos));
                    pictureCard.GetPicture().Click += new EventHandler(PictureCard_Click);
                    Controls.Add(pictureCard.GetPicture());
                    pictureCard.GetPicture().BringToFront();
                    pictureCard.SetCard(testDeck.GetCard(cardPos));
                    pictureCard.SetPlayer(4);
                    BoardCards.Add(pictureCard);
                    cardPos++;
                    x += 80;
                }
                y += 105;
                x = 1000;
            }
            x = 500;
            y = 365;
            DiscardPilePic.SetPicture(x, y, CardDict[LetterToNum(testDeck.GetCardNum(cardPos))], testDeck.GetCardSuit(cardPos));
            DiscardPilePic.GetPicture().Click += new EventHandler(DiscardPile_Click);
            Controls.Add(DiscardPilePic.GetPicture());
            DiscardPilePic.SetCard(testDeck.GetCard(cardPos));
            DiscardPilePic.SetPlayer(0);
            cardPos++;
            x = 580;
            y = 365;
            DrawPilePic.Location = new Point(x, y);
            DrawPilePic.Size = new Size(75, 100);
            DrawPilePic.SizeMode = PictureBoxSizeMode.StretchImage;
            DrawPilePic.Image = Image.FromFile("CardBack.png");
            DrawPilePic.Click += new EventHandler(DrawPile_Click);
            Controls.Add(DrawPilePic);
            Button Knock = new Button();
            Knock.Location = new Point(700, 550);
            Knock.Size = new Size(100, 100);
            Knock.Image = Image.FromFile("Knock.png");
            // Grows the button when hovered over
            Knock.MouseEnter += new EventHandler(Knock_MouseEnter);
            Knock.MouseLeave += new EventHandler(Knock_MouseLeave);
            Knock.Click += new EventHandler(Knock_Click);
            Controls.Add(Knock);
        }
        private void Knock_Click(object sender, EventArgs e)
        { //Ends your turn and starts the countdown for number of turns left
            if (Turn != 1 || GameEnded) return;
            if (animationsRunning > 0) return;
            if (BeingMoved == false && BetweenClickEvents.Item1 == "" && TurnsLeft == 0)
            { //Can't knock part way through a turn or when someone has already knocked
                TurnsLeft = NumOfPlayers;
                TurnChange();
            }
        }
        private void Matching()
        {
            // Gets if the AI know any cards with the same value as the discard pile card
            List<string> P2KnownCards = matrixP2.CheckIfMatch(DiscardPilePic);
            List<string> P3KnownCards = matrixP3.CheckIfMatch(DiscardPilePic);
            List<string> P4KnownCards = matrixP4.CheckIfMatch(DiscardPilePic);
            if (P2KnownCards.Count > 0 || P3KnownCards.Count > 0 || P4KnownCards.Count > 0)
            { // If any of the AI know a card then there is a chance they will get to match
                int WhoGoesAi = random.Next(2, 5);
                //Randomly decides what AI gets a chance at matching. Might choose and AI that doesn't have a match
                if (WhoGoesAi == 2)
                {
                    for (int i = 0; i < P2KnownCards.Count;)
                    {
                        for (int j = 0; j < BoardCards.Count(); j++)
                        { //Loops through the board cards to find the exact boardcard that the AI knows
                            PictureCard PlayerCard = BoardCards[j];
                            if (CardDict[LetterToNum(PlayerCard.GetCard().GetNum())] == P2KnownCards[0].Substring(0, P2KnownCards[0].Length - 1) && PlayerCard.GetCard().GetSuit() == P2KnownCards[0].Last().ToString() && PlayerCard.GetExists() == true)
                            {
                                if (PlayerCard.GetCard().GetNum() == DiscardPilePic.GetCard().GetNum())
                                {
                                    //Updates the discard pile adding the card to it
                                    ShowAction($"Player 2 matched the discard pile with {CardLabel(j, 2)}!", 2);
                                    Image oldTop = DiscardPilePic.GetPicture().Image;
                                    DiscardPilePic.SetPic(CardDict[LetterToNum(PlayerCard.GetCard().GetNum())], PlayerCard.GetCard().GetSuit());
                                    FlyToDiscard(PlayerCard.GetPicture().Location, CardBack(), oldTop);
                                    DiscardPilePic.SetCard(PlayerCard.GetCard());
                                    string CardOnDiscard = $"{CardDict[LetterToNum(PlayerCard.GetCard().GetNum())]}{PlayerCard.GetCard().GetSuit()}";
                                    matrixP2.CardOnDiscardPile(CardOnDiscard);
                                    matrixP3.CardOnDiscardPile(CardOnDiscard);
                                    matrixP4.CardOnDiscardPile(CardOnDiscard);
                                    int Player = PlayerCard.GetPlayer();
                                    if (Player == 2)
                                    { //As it is mathcing one of its own cards then no need for a swap
                                        PlayerCard.SetExist(false);
                                    }
                                    else
                                    { //Needs to give a card to the player that had the card that matched
                                        PlayerCard.SetExist(false);
                                        int BoardCardPos = ValidOwnSlot(matrixP2.WhatCardToGive(2), 2);
                                        if (BoardCardPos == -1)
                                        { //Has no cards left to give
                                            continue;
                                        }
                                        BoardCards[BoardCardPos].SetExist(false);
                                        Card CopyCard = new Card();
                                        CopyCard = BoardCards[BoardCardPos].GetCard();
                                        BoardCards[j].SetCard(CopyCard);
                                        BoardCards[j].SetExist(true);
                                        FlyBoardCard(BoardCards[BoardCardPos], BoardCards[j]);
                                        //Updates the matrices
                                        matrixP2.DiscardPileFromMatch(GetPlaceInList(BoardCards[BoardCardPos].GetPicture()).Item2, 2, GetPlaceInList(BoardCards[j].GetPicture()).Item2, BoardCards[j].GetPlayer());
                                        matrixP3.DiscardPileFromMatch(GetPlaceInList(BoardCards[BoardCardPos].GetPicture()).Item2, 2, GetPlaceInList(BoardCards[j].GetPicture()).Item2, BoardCards[j].GetPlayer());
                                        matrixP4.DiscardPileFromMatch(GetPlaceInList(BoardCards[BoardCardPos].GetPicture()).Item2, 2, GetPlaceInList(BoardCards[j].GetPicture()).Item2, BoardCards[j].GetPlayer());
                                    }
                                }
                            }
                        } //If it has multiple matches
                        P2KnownCards.RemoveAt(0);
                    }
                }
                else if (WhoGoesAi == 3)
                {
                    for (int i = 0; i < P3KnownCards.Count;)
                    {
                        for (int j = 0; j < BoardCards.Count(); j++)
                        {
                            PictureCard PlayerCard = BoardCards[j];
                            if (CardDict[LetterToNum(PlayerCard.GetCard().GetNum())] == P3KnownCards[0].Substring(0, P3KnownCards[0].Length - 1) && PlayerCard.GetCard().GetSuit() == P3KnownCards[0].Last().ToString() && PlayerCard.GetExists() == true)
                            {
                                if (PlayerCard.GetCard().GetNum() == DiscardPilePic.GetCard().GetNum())
                                {

                                    ShowAction($"Player 3 matched the discard pile with {CardLabel(j, 3)}!", 3);
                                    Image oldTop = DiscardPilePic.GetPicture().Image;
                                    DiscardPilePic.SetPic(CardDict[LetterToNum(PlayerCard.GetCard().GetNum())], PlayerCard.GetCard().GetSuit());
                                    FlyToDiscard(PlayerCard.GetPicture().Location, CardBack(), oldTop);
                                    DiscardPilePic.SetCard(PlayerCard.GetCard());
                                    string CardOnDiscard = $"{CardDict[LetterToNum(PlayerCard.GetCard().GetNum())]}{PlayerCard.GetCard().GetSuit()}";
                                    matrixP2.CardOnDiscardPile(CardOnDiscard);
                                    matrixP3.CardOnDiscardPile(CardOnDiscard);
                                    matrixP4.CardOnDiscardPile(CardOnDiscard);
                                    int Player = PlayerCard.GetPlayer();
                                    if (Player == 3)
                                    {
                                        PlayerCard.SetExist(false);
                                    }
                                    else
                                    {
                                        PlayerCard.SetExist(false);
                                        int BoardCardPos = ValidOwnSlot(matrixP3.WhatCardToGive(3), 3);
                                        if (BoardCardPos == -1)
                                        { //Has no cards left to give
                                            continue;
                                        }
                                        BoardCards[BoardCardPos].SetExist(false);
                                        Card CopyCard = new Card();
                                        CopyCard = BoardCards[BoardCardPos].GetCard();
                                        BoardCards[j].SetCard(CopyCard);
                                        BoardCards[j].SetExist(true);
                                        FlyBoardCard(BoardCards[BoardCardPos], BoardCards[j]);

                                        matrixP2.DiscardPileFromMatch(GetPlaceInList(BoardCards[BoardCardPos].GetPicture()).Item2, 3, GetPlaceInList(BoardCards[j].GetPicture()).Item2, BoardCards[j].GetPlayer());
                                        matrixP3.DiscardPileFromMatch(GetPlaceInList(BoardCards[BoardCardPos].GetPicture()).Item2, 3, GetPlaceInList(BoardCards[j].GetPicture()).Item2, BoardCards[j].GetPlayer());
                                        matrixP4.DiscardPileFromMatch(GetPlaceInList(BoardCards[BoardCardPos].GetPicture()).Item2, 3, GetPlaceInList(BoardCards[j].GetPicture()).Item2, BoardCards[j].GetPlayer());
                                    }

                                }
                            }
                        }
                        P3KnownCards.RemoveAt(0);
                    }
                }
                else if (WhoGoesAi == 4)
                {
                    for (int i = 0; i < P4KnownCards.Count;)
                    {
                        for (int j = 0; j < BoardCards.Count(); j++)
                        {
                            PictureCard PlayerCard = BoardCards[j];
                            if (CardDict[LetterToNum(PlayerCard.GetCard().GetNum())] == P4KnownCards[0].Substring(0, P4KnownCards[0].Length - 1) && PlayerCard.GetCard().GetSuit() == P4KnownCards[0].Last().ToString() && PlayerCard.GetExists() == true)
                            {
                                if (PlayerCard.GetCard().GetNum() == DiscardPilePic.GetCard().GetNum())
                                {

                                    ShowAction($"Player 4 matched the discard pile with {CardLabel(j, 4)}!", 4);
                                    Image oldTop = DiscardPilePic.GetPicture().Image;
                                    DiscardPilePic.SetPic(CardDict[LetterToNum(PlayerCard.GetCard().GetNum())], PlayerCard.GetCard().GetSuit());
                                    FlyToDiscard(PlayerCard.GetPicture().Location, CardBack(), oldTop);
                                    DiscardPilePic.SetCard(PlayerCard.GetCard());
                                    string CardOnDiscard = $"{CardDict[LetterToNum(PlayerCard.GetCard().GetNum())]}{PlayerCard.GetCard().GetSuit()}";
                                    matrixP2.CardOnDiscardPile(CardOnDiscard);
                                    matrixP3.CardOnDiscardPile(CardOnDiscard);
                                    matrixP4.CardOnDiscardPile(CardOnDiscard);
                                    int Player = PlayerCard.GetPlayer();
                                    if (Player == 4)
                                    {
                                        PlayerCard.SetExist(false);
                                    }
                                    else
                                    {
                                        PlayerCard.SetExist(false);
                                        int BoardCardPos = ValidOwnSlot(matrixP4.WhatCardToGive(4), 4);
                                        if (BoardCardPos == -1)
                                        { //Has no cards left to give
                                            continue;
                                        }
                                        BoardCards[BoardCardPos].SetExist(false);
                                        Card CopyCard = new Card();
                                        CopyCard = BoardCards[BoardCardPos].GetCard();
                                        BoardCards[j].SetCard(CopyCard);
                                        BoardCards[j].SetExist(true);
                                        FlyBoardCard(BoardCards[BoardCardPos], BoardCards[j]);

                                        matrixP2.DiscardPileFromMatch(GetPlaceInList(BoardCards[BoardCardPos].GetPicture()).Item2, 4, GetPlaceInList(BoardCards[j].GetPicture()).Item2, BoardCards[j].GetPlayer());
                                        matrixP3.DiscardPileFromMatch(GetPlaceInList(BoardCards[BoardCardPos].GetPicture()).Item2, 4, GetPlaceInList(BoardCards[j].GetPicture()).Item2, BoardCards[j].GetPlayer());
                                        matrixP4.DiscardPileFromMatch(GetPlaceInList(BoardCards[BoardCardPos].GetPicture()).Item2, 4, GetPlaceInList(BoardCards[j].GetPicture()).Item2, BoardCards[j].GetPlayer());
                                    }

                                }
                            }
                        }
                        P4KnownCards.RemoveAt(0);
                    }
                }
            }
        }
        private Image CardBack()
        { //Loads the back of the card once and reuses it
            if (cardBackImg == null)
            {
                cardBackImg = Image.FromFile("CardBack.png");
            }
            return cardBackImg;
        }
        private Point ChosenSpot()
        { //Where a picked up card sits. The sliding card is smaller than ChosenCard so it is centred on it
            return new Point(ChosenCard.Left + 38, ChosenCard.Top + 25);
        }
        private void AnimateCard(Image startImage, Image endImage, Point from, Point to, Action onArrive)
        { //Slides a temporary card from one point to another. If endImage is different to startImage the picture changes half way (a flip).
            //The real board cards are never moved as GetPlaceInList works out which card is which from their position
            animationsRunning++;
            PictureBox flying = new PictureBox();
            flying.Size = new Size(75, 100);
            flying.SizeMode = PictureBoxSizeMode.StretchImage;
            flying.Image = startImage;
            flying.Location = from;
            Controls.Add(flying);
            flying.BringToFront();
            const int duration = 350; //Milliseconds
            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 15;
            timer.Tick += (s, args) =>
            {
                if (IsDisposed)
                { //Form was closed part way through
                    timer.Stop();
                    timer.Dispose();
                    return;
                }
                double progress = Math.Min(1.0, watch.ElapsedMilliseconds / (double)duration);
                double eased = 1 - Math.Pow(1 - progress, 3); //Starts fast and slows down as it lands
                flying.Left = from.X + (int)((to.X - from.X) * eased);
                flying.Top = from.Y + (int)((to.Y - from.Y) * eased);
                if (progress >= 0.5 && flying.Image != endImage)
                {
                    flying.Image = endImage;
                }
                if (progress >= 1.0)
                {
                    timer.Stop();
                    timer.Dispose();
                    animationsRunning--;
                    if (onArrive != null)
                    {
                        onArrive();
                    }
                    Controls.Remove(flying);
                    flying.Dispose();
                }
            };
            timer.Start();
        }
        private void FlyToDiscard(Point from, Image startImage, Image oldTop)
        { //Call after the discard pile has been updated. The pile keeps showing its old top card until the new one lands. startImage null = same picture as the new top card
            PictureBox pile = DiscardPilePic.GetPicture();
            Image newTop = pile.Image;
            pile.Image = oldTop;
            AnimateCard(startImage ?? newTop, newTop, from, pile.Location, () => { pile.Image = newTop; });
        }
        private void FlyBoardCard(PictureCard from, PictureCard to)
        { //A face down card slides from one board spot to another. The destination stays hidden until it lands
            PictureBox destination = to.GetPicture();
            destination.Hide();
            AnimateCard(CardBack(), CardBack(), from.GetPicture().Location, destination.Location, () =>
            {
                if (to.GetExists() == true)
                {
                    destination.Show();
                }
            });
        }
        private void SwapAnimation(PictureBox first, PictureBox second)
        { //Two face down cards pass each other as they swap places
            Point firstPos = first.Location;
            Point secondPos = second.Location;
            AnimateCard(CardBack(), CardBack(), firstPos, secondPos, null);
            AnimateCard(CardBack(), CardBack(), secondPos, firstPos, null);
        }
        private void DrawPile_Click(object sender, EventArgs e)
        {
            if (Turn != 1 || GameEnded) return;
            if (animationsRunning > 0) return;
            //Can't use the draw pile if it is not your turn or you have a go to miss
            if (MissGoes > 0)
            {
                MissGoes--;
                TurnChange();
                return;
            }
            if (BeingMoved == false && BetweenClickEvents.Item1 == "" && cardPos < testDeck.Count())
            { //If it is the first choice on your go then see what card in on the pile
                ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(testDeck.GetCardNum(cardPos))]}Of{testDeck.GetCardSuit(cardPos)}.png");
                cardPos++;
                ChosenCard.Hide();
                AnimateCard(CardBack(), ChosenCard.Image, DrawPilePic.Location, ChosenSpot(), () => { ChosenCard.Show(); });
                BeingMoved = true;
                CardBeingMoved = "DrawPile";
            }
        }
        private void DiscardPile_Click(object sender, EventArgs e)
        {
            if (Turn != 1 || GameEnded) return;
            if (animationsRunning > 0) return;
            //Can't use the discard pile if it is not your turn or you have a go to miss
            if (MissGoes > 0)
            {
                MissGoes--;
                TurnChange();
                return;
            }
            if (BeingMoved == true && CardBeingMoved == "DrawPile")
            { //If you have drawn a card and decide to discard it
                Image oldTop = DiscardPilePic.GetPicture().Image;
                DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(testDeck.GetCardNum(cardPos - 1))], testDeck.GetCardSuit(cardPos - 1));
                DiscardPilePic.SetCard(testDeck.GetCard(cardPos - 1));
                ChosenCard.Hide();
                FlyToDiscard(ChosenSpot(), null, oldTop);
                BeingMoved = false;
                CardBeingMoved = "";
                string OnDiscard = $"{CardDict[LetterToNum(testDeck.GetCardNum(cardPos - 1))]}{testDeck.GetCardSuit(cardPos - 1)}";
                matrixP2.CardOnDiscardPile(OnDiscard);
                matrixP3.CardOnDiscardPile(OnDiscard);
                matrixP4.CardOnDiscardPile(OnDiscard);
                if (testDeck.GetCard(cardPos - 1).GetPower() == null)
                { //If it has no power then it ends your turn
                    TurnChange();
                }
                else
                { //If it has a power then your go continues
                    BetweenClickEvents.Item1 = testDeck.GetCard(cardPos - 1).GetPower();
                    ShowAction(PowerPrompt(BetweenClickEvents.Item1), 0);
                }
            }
            else if (BetweenClickEvents.Item1 == "")
            { //If discard pile is the card you want to take
                ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(DiscardPilePic.GetCard().GetNum())]}Of{DiscardPilePic.GetCard().GetSuit()}.png");
                ChosenCard.Hide();
                AnimateCard(ChosenCard.Image, ChosenCard.Image, DiscardPilePic.GetPicture().Location, ChosenSpot(), () => { ChosenCard.Show(); });
                BeingMoved = true;
                CardBeingMoved = "DiscardPile";
            }
        }
        private (int, int) GetPosInBoard(int BoardCard)
        {
            return (BoardCards[BoardCard].pictureBox.Location.X, BoardCards[BoardCard].pictureBox.Location.Y);
        }
        private async void PictureCard_Click(object sender, EventArgs e)
        {
            if (animationsRunning > 0 || GameEnded || PowerBusy) return;
            if (MissGoes > 0 && Turn == 1)
            { //If it is your turn and you have to miss your go then decrease the amount of goes you miss
                MissGoes--;
                TurnChange();
                return;
            }
            else if (MissGoes > 0 && Turn != 1)
            { //If it is not your turn then you can't do anything
                return;
            }
            PictureBox PB = sender as PictureBox;
            (int, string) PlaceInList = GetPlaceInList(PB);
            PictureCard PC = BoardCards[PlaceInList.Item1];
            if (PC.GetExists() == false) return;
            PictureCard NewBoardCard = new PictureCard();
            if (BeingMoved == false)
            { //Draw Pile or Discard Pile hasn't been clicked
                if (BetweenClickEvents.Item1 == "")
                { //Nothing has been clicked previously
                    if (PC.GetCard().GetNum() == DiscardPilePic.GetCard().GetNum())
                    { //If the card that has been clicked is the same value as the discard pile. Matching.
                        Image oldTop = DiscardPilePic.GetPicture().Image;
                        DiscardPilePic.SetPic(CardDict[LetterToNum(PC.GetCard().GetNum())], PC.GetCard().GetSuit());
                        FlyToDiscard(PB.Location, CardBack(), oldTop);
                        DiscardPilePic.SetCard(PC.GetCard());
                        int Player = PC.GetPlayer();
                        if (Player == 1)
                        {
                            PC.SetExist(false);
                        }
                        else
                        { //If it was a seperate players card then you have to choose a card to give to them
                            PC.SetExist(false);
                            BetweenClickEvents.Item1 = "GiveMatch";
                            BetweenClickEvents.Item2 = PlaceInList.Item1;
                        }
                        string CardOnDiscard = $"{CardDict[LetterToNum(PC.GetCard().GetNum())]}{PC.GetCard().GetSuit()}";
                        matrixP2.CardOnDiscardPile(CardOnDiscard);
                        matrixP3.CardOnDiscardPile(CardOnDiscard);
                        matrixP4.CardOnDiscardPile(CardOnDiscard);
                    }
                    else
                    { //If you clicked on a card that didn't match the discard pile you miss your next turn and are locked out from matching
                        MissGoes++;
                    }
                }
                else if (BetweenClickEvents.Item1 == "GiveMatch" && PC.GetPlayer() == 1)
                { //Switches positions of the cards in the list
                    PC.SetExist(false);
                    Card CopyCard = new Card();
                    CopyCard = PC.GetCard();
                    BoardCards[BetweenClickEvents.Item2].SetCard(CopyCard);
                    BoardCards[BetweenClickEvents.Item2].SetExist(true);
                    FlyBoardCard(PC, BoardCards[BetweenClickEvents.Item2]);
                    matrixP2.DiscardPileFromMatch(PlaceInList.Item2, 1, GetPlaceInList(BoardCards[BetweenClickEvents.Item2].GetPicture()).Item2, BoardCards[BetweenClickEvents.Item2].GetPlayer());
                    matrixP3.DiscardPileFromMatch(PlaceInList.Item2, 1, GetPlaceInList(BoardCards[BetweenClickEvents.Item2].GetPicture()).Item2, BoardCards[BetweenClickEvents.Item2].GetPlayer());
                    matrixP4.DiscardPileFromMatch(PlaceInList.Item2, 1, GetPlaceInList(BoardCards[BetweenClickEvents.Item2].GetPicture()).Item2, BoardCards[BetweenClickEvents.Item2].GetPlayer());
                    BetweenClickEvents.Item1 = "";
                    BetweenClickEvents.Item2 = 0;
                }
                else if (BetweenClickEvents.Item1 == "Look at one of your cards" && PC.GetPlayer() == 1)
                { //If a 7 or 8 was discaded after being drawn
                    ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(PC.GetCard().GetNum())]}Of{PC.GetCard().GetSuit()}.png");
                    ChosenCard.Show();
                    PowerBusy = true;
                    await Task.Delay(2000); //The card will appear on the screen for 2 seconds before going
                    PowerBusy = false;
                    ChosenCard.Hide();
                    BetweenClickEvents.Item1 = "";
                    TurnChange();
                }
                else if (BetweenClickEvents.Item1 == "Look at opponents card" && PC.GetPlayer() != 1)
                { //Same as above just with an opponents card instead of own
                    ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(PC.GetCard().GetNum())]}Of{PC.GetCard().GetSuit()}.png");
                    ChosenCard.Show();
                    PowerBusy = true;
                    await Task.Delay(2000);
                    PowerBusy = false;
                    ChosenCard.Hide();
                    BetweenClickEvents.Item1 = "";
                    TurnChange();
                }
                else if (BetweenClickEvents.Item1 == "Blind swap any two cards of players")
                { //First stage of swapping cards by choosing the first card
                    PC.GetPicture().BorderStyle = BorderStyle.Fixed3D;
                    //Keeps hold of the place the card is in the list
                    BetweenClickEvents.Item2 = GetPlaceInList(PC.GetPicture()).Item1;
                    BetweenClickEvents.Item1 = "Blind swap any two cards of players 2";
                    ShowAction("Now pick a card belonging to a different player", 0);
                }
                else if (BetweenClickEvents.Item1 == "Blind swap any two cards of players 2")
                { // Second stage of swapping cards by choosing the second card
                    if (PC.GetPlayer() == BoardCards[BetweenClickEvents.Item2].GetPlayer())
                    { //Can't swap two cards that belong to the same player
                        ShowAction("You can't swap two cards from the same player - pick a card belonging to a different player", 0);
                        return;
                    }
                    ClearAction();
                    PC.GetPicture().BorderStyle = BorderStyle.Fixed3D;
                    PowerBusy = true;
                    await Task.Delay(2000);
                    PowerBusy = false;
                    PC.GetPicture().BorderStyle = BorderStyle.None;
                    BoardCards[BetweenClickEvents.Item2].GetPicture().BorderStyle = BorderStyle.None;
                    SwapAnimation(BoardCards[BetweenClickEvents.Item2].GetPicture(), PC.GetPicture());
                    int SecondCardPlayer = PC.GetPlayer();
                    int FirstCardPlayer = BoardCards[BetweenClickEvents.Item2].GetPlayer();
                    string GivenCard = $"{CardDict[LetterToNum(BoardCards[BetweenClickEvents.Item2].GetCard().GetNum())]}{BoardCards[BetweenClickEvents.Item2].GetCard().GetSuit()}";
                    string RecievedCard = $"{CardDict[LetterToNum(PC.GetCard().GetNum())]}{PC.GetCard().GetSuit()}";
                    string GivenCardPos = GetPlaceInList(BoardCards[BetweenClickEvents.Item2].GetPicture()).Item2;
                    string RecievedCardPos = GetPlaceInList(PC.GetPicture()).Item2;
                    Card CopyCard = new Card(); //Swaps the card positions in the list
                    CopyCard = BoardCards[BetweenClickEvents.Item2].GetCard();
                    BoardCards[BetweenClickEvents.Item2].SetCard(PC.GetCard());
                    BoardCards[GetPlaceInList(PC.GetPicture()).Item1].SetCard(CopyCard);
                    BetweenClickEvents.Item1 = "";
                    BetweenClickEvents.Item2 = 0;

                    //Updates AI
                    matrixP2.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
                    matrixP3.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
                    matrixP4.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);

                    TurnChange();
                }
                else if (BetweenClickEvents.Item1 == "Look at any two cards and swap them")
                { //Same as above but you are shown the cards
                    PC.GetPicture().BorderStyle = BorderStyle.Fixed3D;
                    ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(PC.GetCard().GetNum())]}Of{PC.GetCard().GetSuit()}.png");
                    ChosenCard.Show();
                    BetweenClickEvents.Item2 = GetPlaceInList(PC.GetPicture()).Item1;
                    BetweenClickEvents.Item1 = "Look at any two cards and swap them 2";
                    ShowAction("Now pick a card belonging to a different player", 0);
                }
                else if (BetweenClickEvents.Item1 == "Look at any two cards and swap them 2")
                {
                    if (PC.GetPlayer() == BoardCards[BetweenClickEvents.Item2].GetPlayer())
                    { //Can't swap two cards that belong to the same player
                        ShowAction("You can't swap two cards from the same player - pick a card belonging to a different player", 0);
                        return;
                    }
                    ClearAction();
                    PC.GetPicture().BorderStyle = BorderStyle.Fixed3D;
                    ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(PC.GetCard().GetNum())]}Of{PC.GetCard().GetSuit()}.png");
                    PowerBusy = true;
                    await Task.Delay(2000);
                    PowerBusy = false;
                    ChosenCard.Hide();
                    PC.GetPicture().BorderStyle = BorderStyle.None;
                    BoardCards[BetweenClickEvents.Item2].GetPicture().BorderStyle = BorderStyle.None;
                    SwapAnimation(BoardCards[BetweenClickEvents.Item2].GetPicture(), PC.GetPicture());
                    int SecondCardPlayer = PC.GetPlayer();
                    int FirstCardPlayer = BoardCards[BetweenClickEvents.Item2].GetPlayer();
                    string GivenCard = $"{CardDict[LetterToNum(BoardCards[BetweenClickEvents.Item2].GetCard().GetNum())]}{BoardCards[BetweenClickEvents.Item2].GetCard().GetSuit()}";
                    string RecievedCard = $"{CardDict[LetterToNum(PC.GetCard().GetNum())]}{PC.GetCard().GetSuit()}";
                    string GivenCardPos = GetPlaceInList(BoardCards[BetweenClickEvents.Item2].GetPicture()).Item2;
                    string RecievedCardPos = GetPlaceInList(PC.GetPicture()).Item2;
                    Card CopyCard = new Card();
                    CopyCard = BoardCards[BetweenClickEvents.Item2].GetCard();
                    BoardCards[BetweenClickEvents.Item2].SetCard(PC.GetCard());
                    BoardCards[GetPlaceInList(PC.GetPicture()).Item1].SetCard(CopyCard);
                    BetweenClickEvents.Item1 = "";
                    BetweenClickEvents.Item2 = 0;

                    //Update AI
                    matrixP2.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
                    matrixP3.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
                    matrixP4.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);

                    TurnChange();
                }
            }
            else if (BeingMoved == true)
            {
                if (CardBeingMoved == "DiscardPile")
                { //If you are taking the discard pile card
                    if (PC.GetPlayer() == Turn)
                    {
                        Card CopyCard = new Card();
                        CopyCard = DiscardPilePic.GetCard();
                        Image oldTop = DiscardPilePic.GetPicture().Image;
                        Image takenFace = ChosenCard.Image;
                        DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(PC.GetCard().GetNum())], PC.GetCard().GetSuit());
                        DiscardPilePic.SetCard(PC.GetCard());
                        BoardCards[PlaceInList.Item1].SetCard(CopyCard);
                        ChosenCard.Hide();
                        //The old board card goes onto the pile while the picked up card slides into its place
                        FlyToDiscard(PB.Location, CardBack(), oldTop);
                        AnimateCard(takenFace, CardBack(), ChosenSpot(), PB.Location, null);
                        BeingMoved = false;
                        CardBeingMoved = "";
                        string WordCard = $"{CardDict[LetterToNum(BoardCards[PlaceInList.Item1].GetCard().GetNum())]}{BoardCards[PlaceInList.Item1].GetCard().GetSuit()}";
                        string NowOnDiscard = $"{CardDict[LetterToNum(PC.GetCard().GetNum())]}{PC.GetCard().GetSuit()}";
                        //Updates AI
                        matrixP2.UpdateMatrixDiscardPile(PC.GetPlayer(), WordCard, PlaceInList.Item2);
                        matrixP2.CardOnDiscardPile(NowOnDiscard);
                        matrixP3.UpdateMatrixDiscardPile(PC.GetPlayer(), WordCard, PlaceInList.Item2);
                        matrixP3.CardOnDiscardPile(NowOnDiscard);
                        matrixP4.UpdateMatrixDiscardPile(PC.GetPlayer(), WordCard, PlaceInList.Item2);
                        matrixP4.CardOnDiscardPile(NowOnDiscard);
                        TurnChange();
                    }
                }
                if (CardBeingMoved == "DrawPile" && PC.GetPlayer() == Turn)
                { //If you are taking the draw pile card (it can only replace one of your own cards)
                    Image oldTop = DiscardPilePic.GetPicture().Image;
                    Image takenFace = ChosenCard.Image;
                    DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(PC.GetCard().GetNum())], PC.GetCard().GetSuit());
                    DiscardPilePic.SetCard(PC.GetCard());
                    Card CopyCard = new Card();
                    CopyCard = testDeck.GetCard(cardPos - 1);
                    BoardCards[PlaceInList.Item1].SetCard(CopyCard);
                    ChosenCard.Hide();
                    //The old board card goes onto the pile while the drawn card slides into its place
                    FlyToDiscard(PB.Location, CardBack(), oldTop);
                    AnimateCard(takenFace, CardBack(), ChosenSpot(), PB.Location, null);
                    BeingMoved = false;
                    CardBeingMoved = "";
                    string OnDiscard = $"{CardDict[LetterToNum(PC.GetCard().GetNum())]}{PC.GetCard().GetSuit()}";
                    //Updates AI
                    matrixP2.CardOnDiscardPile(OnDiscard);
                    matrixP3.CardOnDiscardPile(OnDiscard);
                    matrixP4.CardOnDiscardPile(OnDiscard);
                    TurnChange();
                }
            }
        }
        private void InitialiseAI()
        {
            string CardSeen1 = "";
            string CardSeen2 = "";
            for (int i = 2; i <= NumOfPlayers; i++)
            { //Gives the cards in its top two spots to the players at the start of the game
                if (i == 2)
                {
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[5].GetCard().GetNum())]}{BoardCards[5].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[7].GetCard().GetNum())]}{BoardCards[7].GetCard().GetSuit()}";
                    matrixP2.Set3DMatrix(i, CardSeen1, CardSeen2);
                }
                else if (i == 3)
                {
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[10].GetCard().GetNum())]}{BoardCards[10].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[11].GetCard().GetNum())]}{BoardCards[11].GetCard().GetSuit()}";
                    matrixP3.Set3DMatrix(i, CardSeen1, CardSeen2);
                }
                else if (i == 4)
                {
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[12].GetCard().GetNum())]}{BoardCards[12].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[14].GetCard().GetNum())]}{BoardCards[14].GetCard().GetSuit()}";
                    matrixP4.Set3DMatrix(i, CardSeen1, CardSeen2);
                }
            }
        }
        private int FirstExistingSlot(int player)
        { //First card a player still has on the board, -1 if they have none left
            for (int i = (player - 1) * 4; i < player * 4; i++)
            {
                if (BoardCards[i].GetExists() == true)
                {
                    return i;
                }
            }
            return -1;
        }
        private int ValidOwnSlot(int index, int player)
        { //Makes sure the AI only uses a card that is really its own and still on the board
            if (index >= (player - 1) * 4 && index < player * 4 && BoardCards[index].GetExists() == true)
            {
                return index;
            }
            return FirstExistingSlot(player);
        }
        private bool ValidSwap(int first, int second)
        { //Both cards must still be on the board and belong to different players
            if (first < 0 || second < 0 || first >= BoardCards.Count || second >= BoardCards.Count) return false;
            if (BoardCards[first].GetExists() == false || BoardCards[second].GetExists() == false) return false;
            return BoardCards[first].GetPlayer() != BoardCards[second].GetPlayer();
        }
        private (int, int) SanitiseSwap((int, int) swap)
        { //If the AI picked an illegal pair then a random legal pair is used instead, (-1, -1) if there isn't one
            if (ValidSwap(swap.Item1, swap.Item2) == true)
            {
                return swap;
            }
            List<(int, int)> pairs = new List<(int, int)>();
            for (int i = 0; i < BoardCards.Count; i++)
            {
                for (int j = i + 1; j < BoardCards.Count; j++)
                {
                    if (ValidSwap(i, j) == true)
                    {
                        pairs.Add((i, j));
                    }
                }
            }
            if (pairs.Count == 0)
            {
                return (-1, -1);
            }
            return pairs[random.Next(pairs.Count)];
        }
        private string PowerPrompt(string power)
        { //Tells the player what to do after they discard a card with a power
            if (power == "Look at one of your cards") return "Click one of your own cards to look at it";
            if (power == "Look at opponents card") return "Click an opponent's card to look at it";
            if (power == "Blind swap any two cards of players") return "Pick two cards belonging to different players to swap them";
            if (power == "Look at any two cards and swap them") return "Pick two cards belonging to different players to look at and swap them";
            return "";
        }
        private string Who()
        { //Name of the player whose turn it is
            return $"Player {Turn}";
        }
        private string SlotName(int boardIndex)
        { //Each player has 4 cards made in the order top left, top right, bottom left, bottom right
            switch (boardIndex % 4)
            {
                case 0: return "top-left";
                case 1: return "top-right";
                case 2: return "bottom-left";
                default: return "bottom-right";
            }
        }
        private string CardLabel(int boardIndex, int actingPlayer)
        { //Describes a board card in words from the point of view of the player doing the action
            int owner = boardIndex / 4 + 1;
            string ownerText;
            if (owner == 1) { ownerText = "your"; }
            else if (owner == actingPlayer) { ownerText = "their own"; }
            else { ownerText = $"Player {owner}'s"; }
            return $"{ownerText} {SlotName(boardIndex)} card";
        }
        private string CardText(Card card)
        { //For example Seven of Hearts
            string suit = "";
            switch (card.GetSuit())
            {
                case "S": suit = "Spades"; break;
                case "C": suit = "Clubs"; break;
                case "D": suit = "Diamonds"; break;
                case "H": suit = "Hearts"; break;
            }
            return $"{CardDict[LetterToNum(card.GetNum())]} of {suit}";
        }
        private void ShowAction(string text, int player)
        { //Shows what an opponent is doing in a banner, each opponent has their own colour
            if (IsDisposed) return;
            if (player == 2) { ActionLBL.BackColor = Color.LightSkyBlue; }
            else if (player == 3) { ActionLBL.BackColor = Color.Khaki; }
            else if (player == 4) { ActionLBL.BackColor = Color.LightPink; }
            else { ActionLBL.BackColor = Color.White; }
            ActionLBL.Text = text;
            ActionLBL.Show();
            ActionLBL.BringToFront();
        }
        private void ClearAction()
        {
            if (IsDisposed) return;
            ActionLBL.Hide();
        }
        private async Task Pulse(int milliseconds, params PictureBox[] targets)
        { //Makes the given cards swell and shrink so it is clear which cards are involved. Copies are used so the real cards never move
            List<PictureBox> copies = new List<PictureBox>();
            foreach (PictureBox target in targets)
            {
                PictureBox copy = new PictureBox();
                copy.SizeMode = PictureBoxSizeMode.StretchImage;
                copy.Image = target.Image;
                copy.Size = target.Size;
                copy.Location = target.Location;
                Controls.Add(copy);
                copy.BringToFront();
                copies.Add(copy);
            }
            int pulses = Math.Max(1, milliseconds / 700);
            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
            while (watch.ElapsedMilliseconds < milliseconds)
            {
                if (IsDisposed) return;
                double progress = watch.ElapsedMilliseconds / (double)milliseconds;
                double scale = 1 + 0.3 * Math.Abs(Math.Sin(progress * Math.PI * pulses));
                for (int i = 0; i < copies.Count; i++)
                {
                    int w = (int)(targets[i].Width * scale);
                    int h = (int)(targets[i].Height * scale);
                    copies[i].Size = new Size(w, h);
                    copies[i].Location = new Point(targets[i].Left - (w - targets[i].Width) / 2, targets[i].Top - (h - targets[i].Height) / 2);
                }
                await Task.Delay(15);
            }
            foreach (PictureBox copy in copies)
            {
                Controls.Remove(copy);
                copy.Dispose();
            }
        }
        private async void AITurn()
        {
            ShowAction($"{Who()}'s turn - you can still match the discard pile!", Turn);
            await Task.Delay(3000); //Delay so player can try matching first
            if (IsDisposed || GameEnded) return;
            Matching();
            bool TurnKnock = false;
            TurnKnock = CheckKnock();
            if (TurnKnock == true)
            {
                ShowAction($"{Who()} knocks! Everyone gets one more turn.", Turn);
            }
            await Task.Delay(2000); //Delay to update the turns left if neccesary
            if (IsDisposed || GameEnded) return;
            if (TurnKnock == false) //If it hasn't knocked it can have a turn
            {
                await BestMoveAI(); //Waits for the whole move to finish before the next turn starts
                if (IsDisposed || GameEnded) return;
            }
            await Task.Delay(1500); //Lets the player read what happened
            if (IsDisposed || GameEnded) return;
            ClearAction();
            TurnChange();
        }
        private bool CheckKnock()
        {
            if (TurnsLeft == 0)
            {
                bool Knock = false;
                if (Turn == 2)
                {
                    Knock = matrixP2.CheckKnock();
                }
                else if (Turn == 3)
                {
                    Knock = matrixP3.CheckKnock();
                }
                else if (Turn == 4)
                {
                    Knock = matrixP4.CheckKnock();
                }
                if (Knock == true)
                {
                    TurnsLeft = NumOfPlayers;
                }
                return Knock;
            }
            return false;
        }
        private async Task BestMoveAI()
        {
            (string, string) Move = ("", "");
            int BoardCardNum = 0;
            PictureCard NewBoardCard = new PictureCard();
            if (Turn == 2)
            { //Returns whether it takes the discard or draw pile in first item
                Move = matrixP2.BestMoveUsingMatrix(DiscardPilePic, testDeck.GetCard(cardPos));
            } //Second item is whether is discards the card or replaces its own card
            else if (Turn == 3)
            {
                Move = matrixP3.BestMoveUsingMatrix(DiscardPilePic, testDeck.GetCard(cardPos));
            }
            else if (Turn == 4)
            {
                Move = matrixP4.BestMoveUsingMatrix(DiscardPilePic, testDeck.GetCard(cardPos));
            }
            if (Move.Item1 == "Take Discard Pile")
            { //Same method as player replacing their card
                if (Turn == 2)
                {
                    BoardCardNum = matrixP2.P2PosToNum(Move.Item2);
                }
                else if (Turn == 3)
                {
                    BoardCardNum = matrixP3.P3PosToNum(Move.Item2);
                }
                else if (Turn == 4)
                {
                    BoardCardNum = matrixP4.P4PosToNum(Move.Item2);
                }
                int ownSlot = ValidOwnSlot(BoardCardNum, Turn);
                if (ownSlot == -1)
                { //Has no cards left on the board to swap with
                    await AIDrawPileDiscard();
                    return;
                }
                if (ownSlot != BoardCardNum)
                { //The AI chose a card that isn't its own or that has been matched away so one of its real cards is used instead
                    BoardCardNum = ownSlot;
                    Move.Item2 = GetPlaceInList(BoardCards[BoardCardNum].GetPicture()).Item2;
                }
                ShowAction($"{Who()} takes the {CardText(DiscardPilePic.GetCard())} from the discard pile and swaps it with {CardLabel(BoardCardNum, Turn)}", Turn);
                await Pulse(1400, DiscardPilePic.GetPicture(), BoardCards[BoardCardNum].GetPicture());
                if (IsDisposed) return;
                Card CopyCard = new Card();
                CopyCard = DiscardPilePic.GetCard();
                Image oldTop = DiscardPilePic.GetPicture().Image;
                DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(BoardCards[BoardCardNum].GetCard().GetNum())], BoardCards[BoardCardNum].GetCard().GetSuit());
                DiscardPilePic.SetCard(BoardCards[BoardCardNum].GetCard());
                BoardCards[BoardCardNum].SetCard(CopyCard);
                //The board card goes onto the pile while the old top card slides into its place
                FlyToDiscard(BoardCards[BoardCardNum].GetPicture().Location, CardBack(), oldTop);
                AnimateCard(oldTop, CardBack(), DiscardPilePic.GetPicture().Location, BoardCards[BoardCardNum].GetPicture().Location, null);
                ShowAction($"{Who()} put the {CardText(DiscardPilePic.GetCard())} from {CardLabel(BoardCardNum, Turn)} onto the discard pile", Turn);
                string PrevOnDiscard = $"{CardDict[LetterToNum(BoardCards[BoardCardNum].GetCard().GetNum())]}{BoardCards[BoardCardNum].GetCard().GetSuit()}";
                string NowOnDiscard = $"{CardDict[LetterToNum(DiscardPilePic.GetCard().GetNum())]}{DiscardPilePic.GetCard().GetSuit()}";

                // Updates AI
                matrixP2.UpdateMatrixDiscardPile(Turn, PrevOnDiscard, Move.Item2);
                matrixP3.UpdateMatrixDiscardPile(Turn, PrevOnDiscard, Move.Item2);
                matrixP4.UpdateMatrixDiscardPile(Turn, PrevOnDiscard, Move.Item2);
                matrixP2.CardOnDiscardPile(NowOnDiscard);
                matrixP3.CardOnDiscardPile(NowOnDiscard);
                matrixP4.CardOnDiscardPile(NowOnDiscard);
            }
            else if (Move.Item1 == "Take Draw Pile and Discard")
            { //If it is a special card more is needed
                await AIDrawPileDiscard();
                return;
            }
            else if (Move.Item1 == "Take Draw Pile and replace")
            { //Same method as if player took draw card
                if (Turn == 2)
                {
                    BoardCardNum = matrixP2.P2PosToNum(Move.Item2);
                }
                else if (Turn == 3)
                {
                    BoardCardNum = matrixP3.P3PosToNum(Move.Item2);
                }
                else if (Turn == 4)
                {
                    BoardCardNum = matrixP4.P4PosToNum(Move.Item2);
                }
                int ownSlot = ValidOwnSlot(BoardCardNum, Turn);
                if (ownSlot == -1)
                { //Has no cards left on the board to swap with
                    await AIDrawPileDiscard();
                    return;
                }
                if (ownSlot != BoardCardNum)
                { //The AI chose a card that isn't its own or that has been matched away so one of its real cards is used instead
                    BoardCardNum = ownSlot;
                    Move.Item2 = GetPlaceInList(BoardCards[BoardCardNum].GetPicture()).Item2;
                }
                ShowAction($"{Who()} draws a card from the draw pile and swaps it with {CardLabel(BoardCardNum, Turn)}", Turn);
                await Pulse(1400, DrawPilePic, BoardCards[BoardCardNum].GetPicture());
                if (IsDisposed) return;
                Image oldTop = DiscardPilePic.GetPicture().Image;
                DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(BoardCards[BoardCardNum].GetCard().GetNum())], BoardCards[BoardCardNum].GetCard().GetSuit());
                DiscardPilePic.SetCard(BoardCards[BoardCardNum].GetCard());
                //The board card goes onto the pile while the draw pile card slides into its place
                FlyToDiscard(BoardCards[BoardCardNum].GetPicture().Location, CardBack(), oldTop);
                AnimateCard(CardBack(), CardBack(), DrawPilePic.Location, BoardCards[BoardCardNum].GetPicture().Location, null);
                ShowAction($"{Who()} put the {CardText(DiscardPilePic.GetCard())} from {CardLabel(BoardCardNum, Turn)} onto the discard pile", Turn);
                Card CopyCard = new Card();
                CopyCard = testDeck.GetCard(cardPos);
                BoardCards[BoardCardNum].SetCard(CopyCard);
                cardPos++;
                string OnDiscard = $"{CardDict[LetterToNum(DiscardPilePic.GetCard().GetNum())]}{DiscardPilePic.GetCard().GetSuit()}";
                string CardSeen = $"{CardDict[LetterToNum(BoardCards[BoardCardNum].GetCard().GetNum())]}{BoardCards[BoardCardNum].GetCard().GetSuit()}";

                // Updates AI
                matrixP2.AITakesDrawPile(Turn, Move.Item2, CardSeen);
                matrixP3.AITakesDrawPile(Turn, Move.Item2, CardSeen);
                matrixP4.AITakesDrawPile(Turn, Move.Item2, CardSeen);
                matrixP2.CardOnDiscardPile(OnDiscard);
                matrixP3.CardOnDiscardPile(OnDiscard);
                matrixP4.CardOnDiscardPile(OnDiscard);
            }
        }
        private async Task AIDrawPileDiscard()
        { //Updates discard pile with the draw pile card
            ShowAction($"{Who()} draws a card from the draw pile and puts it on the discard pile", Turn);
            await Pulse(1400, DrawPilePic, DiscardPilePic.GetPicture());
            if (IsDisposed) return;
            Image oldTop = DiscardPilePic.GetPicture().Image;
            DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(testDeck.GetCardNum(cardPos))], testDeck.GetCardSuit(cardPos));
            DiscardPilePic.SetCard(testDeck.GetCard(cardPos));
            FlyToDiscard(DrawPilePic.Location, CardBack(), oldTop);
            ShowAction($"{Who()} discarded the {CardText(DiscardPilePic.GetCard())}", Turn);
            if (testDeck.GetCard(cardPos).GetPower() != null)
            { //Gives the player time to read what was discarded before the power is used
                await Task.Delay(1500);
                if (IsDisposed) return;
            }
            if (testDeck.GetCard(cardPos).GetCardScore() == 7 || testDeck.GetCard(cardPos).GetCardScore() == 8)
            { //If it is a 7 or 8 the AI chooses one of its own cards to check
                int CardToHighlight = 0;
                if (Turn == 2)
                {
                    CardToHighlight = matrixP2.CheckOwnCard(BoardCards);
                }
                else if (Turn == 3)
                {
                    CardToHighlight = matrixP3.CheckOwnCard(BoardCards);
                }
                else if (Turn == 4)
                {
                    CardToHighlight = matrixP4.CheckOwnCard(BoardCards);
                }
                if (CardToHighlight != 0 && BoardCards[CardToHighlight].GetExists() == true)
                { //So the player knows which card they checked
                    ShowAction($"{Who()} looks at {CardLabel(CardToHighlight, Turn)}", Turn);
                    await Pulse(2800, BoardCards[CardToHighlight].GetPicture());
                    if (IsDisposed) return;
                }
            }
            else if (testDeck.GetCard(cardPos).GetCardScore() == 9 || LetterToNum(testDeck.GetCard(cardPos).GetNum()) == 10)
            { //If a 10 or 9 they check an opponents card
                int CardToHighlight = 0;
                if (Turn == 2)
                {
                    CardToHighlight = matrixP2.CheckOpponentsCard(BoardCards);
                }
                else if (Turn == 3)
                {
                    CardToHighlight = matrixP3.CheckOpponentsCard(BoardCards);
                }
                else if (Turn == 4)
                {
                    CardToHighlight = matrixP4.CheckOpponentsCard(BoardCards);
                } //Player can see what card they looked at
                if (BoardCards[CardToHighlight].GetExists() == true)
                {
                    ShowAction($"{Who()} looks at {CardLabel(CardToHighlight, Turn)}", Turn);
                    await Pulse(2800, BoardCards[CardToHighlight].GetPicture());
                    if (IsDisposed) return;
                }
            }
            else if (LetterToNum(testDeck.GetCard(cardPos).GetNum()) == 11)
            { //If its a Jack then the AI can swap any two cards without looking at them
                (int, int) SwapPos = (0, 0);
                if (Turn == 2)
                { //Returns the two positions of the cards that are being swapped
                    SwapPos = matrixP2.BlindSwap();
                }
                else if (Turn == 3)
                {
                    SwapPos = matrixP3.BlindSwap();
                }
                else if (Turn == 4)
                {
                    SwapPos = matrixP4.BlindSwap();
                }
                SwapPos = SanitiseSwap(SwapPos); //Only two different players' cards that are still on the board can be swapped
                bool swapPossible = SwapPos.Item1 != -1;
                if (swapPossible == false)
                {
                    SwapPos = (0, 0);
                    ShowAction($"{Who()} has no two cards they are allowed to swap", Turn);
                    await Task.Delay(1500);
                }
                else
                {
                    ShowAction($"{Who()} swaps {CardLabel(SwapPos.Item1, Turn)} with {CardLabel(SwapPos.Item2, Turn)} without looking at them", Turn);
                    await Pulse(2100, BoardCards[SwapPos.Item1].GetPicture(), BoardCards[SwapPos.Item2].GetPicture()); //Player can see what card has been swapped
                }
                if (IsDisposed) return;
                if (swapPossible == true)
                {
                    SwapAnimation(BoardCards[SwapPos.Item1].GetPicture(), BoardCards[SwapPos.Item2].GetPicture());
                }
                PictureCard FirstCard = BoardCards[SwapPos.Item1];
                int SecondCardPlayer = BoardCards[SwapPos.Item1].GetPlayer();
                int FirstCardPlayer = BoardCards[SwapPos.Item2].GetPlayer();
                string GivenCard = $"{CardDict[LetterToNum(BoardCards[SwapPos.Item2].GetCard().GetNum())]}{BoardCards[SwapPos.Item2].GetCard().GetSuit()}";
                string RecievedCard = $"{CardDict[LetterToNum(BoardCards[SwapPos.Item1].GetCard().GetNum())]}{BoardCards[SwapPos.Item1].GetCard().GetSuit()}";
                string GivenCardPos = GetPlaceInList(BoardCards[SwapPos.Item2].GetPicture()).Item2;
                string RecievedCardPos = GetPlaceInList(BoardCards[SwapPos.Item1].GetPicture()).Item2;
                Card CopyCard = new Card(); //Swaps positions of cards in list
                CopyCard = BoardCards[SwapPos.Item1].GetCard();
                BoardCards[SwapPos.Item1].SetCard(BoardCards[SwapPos.Item2].GetCard());
                BoardCards[SwapPos.Item2].SetCard(CopyCard);
                //Updates AI
                matrixP2.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
                matrixP3.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
                matrixP4.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
            }
            else if (LetterToNum(testDeck.GetCard(cardPos).GetNum()) == 12)
            { //If a Queen then the AI can look at any two cards and swap them
                (int, int) SwapPos = (0, 0);
                //Same method as above just the AI decision is based off different things
                if (Turn == 2)
                {
                    SwapPos = matrixP2.SeenSwap(BoardCards);
                }
                else if (Turn == 3)
                {
                    SwapPos = matrixP3.SeenSwap(BoardCards);
                }
                else if (Turn == 4)
                {
                    SwapPos = matrixP4.SeenSwap(BoardCards);
                }
                SwapPos = SanitiseSwap(SwapPos); //Only two different players' cards that are still on the board can be swapped
                bool swapPossible = SwapPos.Item1 != -1;
                if (swapPossible == false)
                {
                    SwapPos = (0, 0);
                    ShowAction($"{Who()} has no two cards they are allowed to swap", Turn);
                    await Task.Delay(1500);
                }
                else
                {
                    ShowAction($"{Who()} looks at {CardLabel(SwapPos.Item1, Turn)} and {CardLabel(SwapPos.Item2, Turn)}, then swaps them", Turn);
                    await Pulse(2100, BoardCards[SwapPos.Item1].GetPicture(), BoardCards[SwapPos.Item2].GetPicture());
                }
                if (IsDisposed) return;
                if (swapPossible == true)
                {
                    SwapAnimation(BoardCards[SwapPos.Item1].GetPicture(), BoardCards[SwapPos.Item2].GetPicture());
                }
                PictureCard FirstCard = BoardCards[SwapPos.Item1];
                int SecondCardPlayer = BoardCards[SwapPos.Item1].GetPlayer();
                int FirstCardPlayer = BoardCards[SwapPos.Item2].GetPlayer();
                string GivenCard = $"{CardDict[LetterToNum(BoardCards[SwapPos.Item2].GetCard().GetNum())]}{BoardCards[SwapPos.Item2].GetCard().GetSuit()}";
                string RecievedCard = $"{CardDict[LetterToNum(BoardCards[SwapPos.Item1].GetCard().GetNum())]}{BoardCards[SwapPos.Item1].GetCard().GetSuit()}";
                string GivenCardPos = GetPlaceInList(BoardCards[SwapPos.Item2].GetPicture()).Item2;
                string RecievedCardPos = GetPlaceInList(BoardCards[SwapPos.Item1].GetPicture()).Item2;

                Card CopyCard = new Card();
                CopyCard = BoardCards[SwapPos.Item1].GetCard();
                BoardCards[SwapPos.Item1].SetCard(BoardCards[SwapPos.Item2].GetCard());
                BoardCards[SwapPos.Item2].SetCard(CopyCard);
                //Updates matrices
                matrixP2.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
                matrixP3.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
                matrixP4.CardsSwapped(FirstCardPlayer, GivenCardPos, SecondCardPlayer, RecievedCardPos, GivenCard, RecievedCard);
            }
            cardPos++;
            string OnDiscard = $"{CardDict[LetterToNum(DiscardPilePic.GetCard().GetNum())]}{DiscardPilePic.GetCard().GetSuit()}";
            matrixP2.CardOnDiscardPile(OnDiscard);
            matrixP3.CardOnDiscardPile(OnDiscard);
            matrixP4.CardOnDiscardPile(OnDiscard);
            await Task.Delay(500); //Allows player to take in the changes (AITurn adds more time afterwards)
        }
        private (int, string) GetPlaceInList(PictureBox PB)
        {
            if (PB.Left == 500 && PB.Top == 550)
            {
                return (0, "TopLeft");
            }
            else if (PB.Left == 580 && PB.Top == 550)
            {
                return (1, "TopRight");
            }
            else if (PB.Left == 500 && PB.Top == 655)
            {
                return (2, "BottomLeft");
            }
            else if (PB.Left == 580 && PB.Top == 655)
            {
                return (3, "BottomRight");
            }
            else if (PB.Left == 10 && PB.Top == 300)
            {
                return (4, "BottomLeft");
            }
            else if (PB.Left == 90 && PB.Top == 300)
            {
                return (5, "TopLeft");
            }
            else if (PB.Left == 10 && PB.Top == 405)
            {
                return (6, "BottomRight");
            }
            else if (PB.Left == 90 && PB.Top == 405)
            {
                return (7, "TopRight");
            }
            else if (PB.Left == 500 && PB.Top == 10)
            {
                return (8, "BottomLeft");
            }
            else if (PB.Left == 580 && PB.Top == 10)
            {
                return (9, "BottomRight");
            }
            else if (PB.Left == 500 && PB.Top == 115)
            {
                return (10, "TopLeft");
            }
            else if (PB.Left == 580 && PB.Top == 115)
            {
                return (11, "TopRight");
            }
            else if (PB.Left == 1000 && PB.Top == 300)
            {
                return (12, "TopLeft");
            }
            else if (PB.Left == 1080 && PB.Top == 300)
            {
                return (13, "BottomLeft");
            }
            else if (PB.Left == 1000 && PB.Top == 405)
            {
                return (14, "TopRight");
            }
            else if (PB.Left == 1080 && PB.Top == 405)
            {
                return (15, "BottomRight");
            }
            return (100, "NO");
        }
        private void Knock_MouseEnter(object sender, EventArgs e)
        { //Increases size of the button
            Button btn = (Button)sender;
            btn.Size = new Size(120, 120);
        }
        private void Knock_MouseLeave(object sender, EventArgs e)
        { //Decreases size of the button
            Button btn = (Button)sender;
            btn.Size = new Size(100, 100);
        }
        static int LetterToNum(string value)
        {
            if (value == "J")
            {
                return 11;
            }
            else if (value == "Q")
            {
                return 12;
            }
            else if (value == "K")
            {
                return 13;
            }
            else if (value == "A")
            {
                return 1;
            }
            else
            {
                return int.Parse(value);
            }
        }
    }
}
