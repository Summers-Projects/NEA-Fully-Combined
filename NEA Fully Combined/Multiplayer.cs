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
            InitialiseAI();
        }
        private void TurnChange()
        {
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
        private void EndGame()
        {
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
            MessageBox.Show($"Player 1  {totalScoreP1}  {P1Pos}" +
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
            if (Turn != 1) return;
            if (BeingMoved == false)
            {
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
                            if (CardDict[LetterToNum(PlayerCard.GetCard().GetNum())] == P2KnownCards[0].Substring(0, P2KnownCards[0].Length - 1) && PlayerCard.GetCard().GetSuit() == P2KnownCards[0].Last().ToString())
                            {
                                if (PlayerCard.GetCard().GetNum() == DiscardPilePic.GetCard().GetNum())
                                {
                                    //Updates the discard pile adding the card to it
                                    DiscardPilePic.SetPic(CardDict[LetterToNum(PlayerCard.GetCard().GetNum())], PlayerCard.GetCard().GetSuit());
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
                                        int BoardCardPos = matrixP2.WhatCardToGive(2);
                                        BoardCards[BoardCardPos].SetExist(false);
                                        Card CopyCard = new Card();
                                        CopyCard = BoardCards[BoardCardPos].GetCard();
                                        BoardCards[j].SetCard(CopyCard);
                                        BoardCards[j].SetExist(true);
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
                            if (CardDict[LetterToNum(PlayerCard.GetCard().GetNum())] == P3KnownCards[0].Substring(0, P3KnownCards[0].Length - 1) && PlayerCard.GetCard().GetSuit() == P3KnownCards[0].Last().ToString())
                            {
                                if (PlayerCard.GetCard().GetNum() == DiscardPilePic.GetCard().GetNum())
                                {

                                    DiscardPilePic.SetPic(CardDict[LetterToNum(PlayerCard.GetCard().GetNum())], PlayerCard.GetCard().GetSuit());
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
                                        int BoardCardPos = matrixP3.WhatCardToGive(3);
                                        BoardCards[BoardCardPos].SetExist(false);
                                        Card CopyCard = new Card();
                                        CopyCard = BoardCards[BoardCardPos].GetCard();
                                        BoardCards[j].SetCard(CopyCard);
                                        BoardCards[j].SetExist(true);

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
                            if (CardDict[LetterToNum(PlayerCard.GetCard().GetNum())] == P4KnownCards[0].Substring(0, P4KnownCards[0].Length - 1) && PlayerCard.GetCard().GetSuit() == P4KnownCards[0].Last().ToString())
                            {
                                if (PlayerCard.GetCard().GetNum() == DiscardPilePic.GetCard().GetNum())
                                {

                                    DiscardPilePic.SetPic(CardDict[LetterToNum(PlayerCard.GetCard().GetNum())], PlayerCard.GetCard().GetSuit());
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
                                        int BoardCardPos = matrixP4.WhatCardToGive(4);
                                        BoardCards[BoardCardPos].SetExist(false);
                                        Card CopyCard = new Card();
                                        CopyCard = BoardCards[BoardCardPos].GetCard();
                                        BoardCards[j].SetCard(CopyCard);
                                        BoardCards[j].SetExist(true);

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
        private void DrawPile_Click(object sender, EventArgs e)
        {
            if (Turn != 1) return;
            //Can't use the draw pile if it is not your turn or you have a go to miss
            if (MissGoes > 0)
            {
                MissGoes--;
                TurnChange();
                return;
            }
            if (BeingMoved == false && BetweenClickEvents.Item1 == "")
            { //If it is the first choice on your go then see what card in on the pile
                ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(testDeck.GetCardNum(cardPos))]}Of{testDeck.GetCardSuit(cardPos)}.png");
                cardPos++;
                ChosenCard.Show();
                BeingMoved = true;
                CardBeingMoved = "DrawPile";
            }
        }
        private void DiscardPile_Click(object sender, EventArgs e)
        {
            if (Turn != 1) return;
            //Can't use the discard pile if it is not your turn or you have a go to miss
            if (MissGoes > 0)
            {
                MissGoes--;
                TurnChange();
                return;
            }
            if (BeingMoved == true && CardBeingMoved == "DrawPile")
            { //If you have drawn a card and decide to discard it
                DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(testDeck.GetCardNum(cardPos - 1))], testDeck.GetCardSuit(cardPos - 1));
                DiscardPilePic.SetCard(testDeck.GetCard(cardPos - 1));
                ChosenCard.Hide();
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
                }
            }
            else if (BetweenClickEvents.Item1 == "")
            { //If discard pile is the card you want to take
                ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(DiscardPilePic.GetCard().GetNum())]}Of{DiscardPilePic.GetCard().GetSuit()}.png");
                ChosenCard.Show();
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
                        DiscardPilePic.SetPic(CardDict[LetterToNum(PC.GetCard().GetNum())], PC.GetCard().GetSuit());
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
                    await Task.Delay(2000); //The card will appear on the screen for 2 seconds before going
                    ChosenCard.Hide();
                    BetweenClickEvents.Item1 = "";
                    TurnChange();
                }
                else if (BetweenClickEvents.Item1 == "Look at opponents card" && PC.GetPlayer() != 1)
                { //Same as above just with an opponents card instead of own
                    ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(PC.GetCard().GetNum())]}Of{PC.GetCard().GetSuit()}.png");
                    ChosenCard.Show();
                    await Task.Delay(2000);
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
                }
                else if (BetweenClickEvents.Item1 == "Blind swap any two cards of players 2")
                { // Second stage of swapping cards by choosing the second card
                    PC.GetPicture().BorderStyle = BorderStyle.Fixed3D;
                    await Task.Delay(2000);
                    PC.GetPicture().BorderStyle = BorderStyle.None;
                    BoardCards[BetweenClickEvents.Item2].GetPicture().BorderStyle = BorderStyle.None;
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
                }
                else if (BetweenClickEvents.Item1 == "Look at any two cards and swap them 2")
                {
                    PC.GetPicture().BorderStyle = BorderStyle.Fixed3D;
                    ChosenCard.Image = Image.FromFile($"{CardDict[LetterToNum(PC.GetCard().GetNum())]}Of{PC.GetCard().GetSuit()}.png");
                    await Task.Delay(2000);
                    ChosenCard.Hide();
                    PC.GetPicture().BorderStyle = BorderStyle.None;
                    BoardCards[BetweenClickEvents.Item2].GetPicture().BorderStyle = BorderStyle.None;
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
                        DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(PC.GetCard().GetNum())], PC.GetCard().GetSuit());
                        DiscardPilePic.SetCard(PC.GetCard());
                        BoardCards[PlaceInList.Item1].SetCard(CopyCard);
                        ChosenCard.Hide();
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
                if (CardBeingMoved == "DrawPile")
                { //If you are taking the draw pile card
                    DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(PC.GetCard().GetNum())], PC.GetCard().GetSuit());
                    DiscardPilePic.SetCard(PC.GetCard());
                    Card CopyCard = new Card();
                    CopyCard = testDeck.GetCard(cardPos - 1);
                    BoardCards[PlaceInList.Item1].SetCard(CopyCard);
                    ChosenCard.Hide();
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
        private async void AITurn()
        {
            await Task.Delay(3000); //Delay so player can try matching first
            Matching();
            bool TurnKnock = false;
            TurnKnock = CheckKnock();
            await Task.Delay(2000); //Delay to update the turns left if neccesary
            if (TurnKnock == false) //If it hasn't knocked it can have a turn
            {
                BestMoveAI();
            }
            await Task.Delay(2000); //Updates the board before moving to next player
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
        private async void BestMoveAI()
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
                DiscardPilePic.GetPicture().BorderStyle = BorderStyle.Fixed3D;
                BoardCards[BoardCardNum].GetPicture().BorderStyle = BorderStyle.Fixed3D;
                await Task.Delay(2000);
                Card CopyCard = new Card();
                CopyCard = DiscardPilePic.GetCard();
                DiscardPilePic.GetPicture().BorderStyle = BorderStyle.None;
                BoardCards[BoardCardNum].GetPicture().BorderStyle = BorderStyle.None;
                DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(BoardCards[BoardCardNum].GetCard().GetNum())], BoardCards[BoardCardNum].GetCard().GetSuit());
                DiscardPilePic.SetCard(BoardCards[BoardCardNum].GetCard());
                BoardCards[BoardCardNum].SetCard(CopyCard);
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
                AIDrawPileDiscard();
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
                DrawPilePic.BorderStyle = BorderStyle.Fixed3D;
                BoardCards[BoardCardNum].GetPicture().BorderStyle = BorderStyle.Fixed3D;
                await Task.Delay(2000);
                DrawPilePic.BorderStyle = BorderStyle.None;
                BoardCards[BoardCardNum].GetPicture().BorderStyle = BorderStyle.None;
                DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(BoardCards[BoardCardNum].GetCard().GetNum())], BoardCards[BoardCardNum].GetCard().GetSuit());
                DiscardPilePic.SetCard(BoardCards[BoardCardNum].GetCard());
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
        private async void AIDrawPileDiscard()
        { //Updates discard pile with the draw pile card
            DrawPilePic.BorderStyle = BorderStyle.Fixed3D;
            DiscardPilePic.GetPicture().BorderStyle = BorderStyle.Fixed3D;
            await Task.Delay(3000);
            DiscardPilePic.SetPicture(500, 365, CardDict[LetterToNum(testDeck.GetCardNum(cardPos))], testDeck.GetCardSuit(cardPos));
            DiscardPilePic.SetCard(testDeck.GetCard(cardPos));
            DrawPilePic.BorderStyle = BorderStyle.None;
            DiscardPilePic.GetPicture().BorderStyle = BorderStyle.None;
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
                if (CardToHighlight != 0)
                { //So the player knows which card they checked
                    BoardCards[CardToHighlight].GetPicture().BorderStyle = BorderStyle.Fixed3D;
                    await Task.Delay(5000);
                    BoardCards[CardToHighlight].GetPicture().BorderStyle = BorderStyle.None;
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
                BoardCards[CardToHighlight].GetPicture().BorderStyle = BorderStyle.Fixed3D;
                await Task.Delay(5000);
                BoardCards[CardToHighlight].GetPicture().BorderStyle = BorderStyle.None;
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
                BoardCards[SwapPos.Item1].GetPicture().BorderStyle = BorderStyle.Fixed3D;
                BoardCards[SwapPos.Item2].GetPicture().BorderStyle = BorderStyle.Fixed3D;
                await Task.Delay(2000); //Player can see what card has been swapped
                BoardCards[SwapPos.Item1].GetPicture().BorderStyle = BorderStyle.None;
                BoardCards[SwapPos.Item2].GetPicture().BorderStyle = BorderStyle.None;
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
                BoardCards[SwapPos.Item1].GetPicture().BorderStyle = BorderStyle.Fixed3D;
                BoardCards[SwapPos.Item2].GetPicture().BorderStyle = BorderStyle.Fixed3D;
                await Task.Delay(2000);
                BoardCards[SwapPos.Item1].GetPicture().BorderStyle = BorderStyle.None;
                BoardCards[SwapPos.Item2].GetPicture().BorderStyle = BorderStyle.None;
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
            await Task.Delay(2000); //Allows player to take in the changes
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
