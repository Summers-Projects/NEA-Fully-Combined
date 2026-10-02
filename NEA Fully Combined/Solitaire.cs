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
    public partial class Solitaire : Form
    {
        Deck testDeck = new Deck();
        List<Card> DiscardPile = new List<Card>();
        PictureBox DiscardPilePB = new PictureBox();
        PictureBox DrawPilePB = new PictureBox();
        List<PictureBox> pictureBoxes = new List<PictureBox>();
        Card lastCard = new Card();
        Dictionary<int, string> CardDict = new Dictionary<int, string>
            {
                { 1, "Ace" }, {2, "Two"}, {3, "Three"}, {4, "Four"}, {5, "Five"}, {6, "Six"}, {7, "Seven"}, {8, "Eight"}, {9, "Nine"}, {10, "Ten"}, {11, "Jack"}, {12, "Queen"}, {13, "King"}
            };
        int Discarded;
        int score;
        Button Undo = new Button();
        Label ScoreLBL = new Label();
        Label HowToPlayLBL = new Label();
        Button BackBTN = new Button();
        bool animating = false; // True while a card is sliding, so clicks are ignored until it lands
        Image cardBackImg;
        public Solitaire()
        {
            InitializeComponent();
        }

        private void Solitaire_Load(object sender, EventArgs e)
        {
            testDeck.MakeDeck(1); //Makes one deck
            while (true) //While there is not a solvable deck keep shuffling and checking
            {
                testDeck.ShuffleDeck();
                List<Card> passDeck = new List<Card>();
                for (int i = 1; i < 53; i++)
                {
                    testDeck.SetPosition(i);
                    passDeck.Add(testDeck.GetCard((i - 1)));
                } //Gives each card in the deck their 'position' while making a seperate deck which can be passed into the solver
                DiscardPile.Clear();
                DiscardPile.Add(testDeck.GetCard(35));
                if (Solver(passDeck, DiscardPile) == true)
                { //If it is solvable then break out the loop
                    break;
                }
            }
            lastCard = testDeck.GetCard(51);
            DiscardPile.Clear();
            DiscardPile.Add(testDeck.GetCard(35));
            Discarded = DiscardPile.Count(); //Resets the deck from the solver
            SetPictureBoxes();
            BackColor = Color.Green;
            WindowState = FormWindowState.Maximized;
            Undo.Location = new Point(300, 500);
            Undo.Size = new Size(150, 150);
            Undo.BackColor = Color.CadetBlue;
            Undo.Text = "UNDO (+1)";
            Undo.Click += new EventHandler(UndoBTN_Click);
            Controls.Add(Undo);
            ScoreLBL.Location = new Point(800, 10);
            ScoreLBL.Size = new Size(100, 30);
            ScoreLBL.Text = $"Score: {score}";
            Controls.Add(ScoreLBL);
            HowToPlayLBL.Location = new Point(900, 10);
            HowToPlayLBL.Size = new Size(400, 200);
            HowToPlayLBL.Text = "The goal is to get rid of all the cards on the board and getting a score closest to 0. You can only add cards onto the discard pile " +
                "that are 1 above or below the top card on the discard pile. Aces are high and low therefore allowing you to jump from a King to an Ace then a Two." +
                "The undo button will allow you to go back a move if you feel you have made a mistake however it will also increment your score by 1. " +
                "When there are no more avaliable moves the game will end (This includes the draw pile). The number of cards you have left on the board at the end " +
                "is added to your score.";
            Controls.Add(HowToPlayLBL);
            BackBTN.Location = new Point(800, 55);
            BackBTN.Size = new Size(90, 35);
            BackBTN.BackColor = Color.LightGray;
            BackBTN.Text = "Back";
            BackBTN.Click += new EventHandler(BackBTN_Click);
            Controls.Add(BackBTN);
            //FormBorderStyle = FormBorderStyle.None;
        }
        private void BackBTN_Click(object sender, EventArgs e)
        { //Closes this form, the main menu form is shown again when this happens
            Close();
        }
        private void UndoBTN_Click(object sender, EventArgs e)
        {
            if (animating) return; //Wait for the card that is currently moving
            if (DiscardPile.Count() == 1)
            { //If it is the starting discard pile card then it can't be undone so nothing happens
                return;
            }
            else
            {
                Card undone = DiscardPile[DiscardPile.Count() - 1];
                Image undoneImage = DiscardPilePB.Image; //The card that is currently on top of the pile
                bool backToDrawPile = undone.GetPosition() > 35;
                Point destination;
                if (backToDrawPile)
                { //If the 'position' of the card is in the draw pile range then add it back into the deck and take it off the discard pile
                    testDeck.AddCard(36, undone);
                    DiscardPile.RemoveAt(DiscardPile.Count() - 1);
                    DrawPilePB.Show(); //The draw pile is hidden when its last card is taken so it needs to come back
                    destination = DrawPilePB.Location;
                }
                else
                { //If the 'position' of the card is on the board then it shows the PB which means it can be used again (once the card has slid back to it)
                    DiscardPile.RemoveAt(DiscardPile.Count() - 1);
                    destination = pictureBoxes[undone.GetPosition() - 1].Location;
                }
                //The card underneath is now the top of the pile
                DiscardPilePB.Image = Image.FromFile($"{CardDict[LetterToNum(DiscardPile[DiscardPile.Count() - 1].GetNum())]}Of{DiscardPile[DiscardPile.Count() - 1].GetSuit()}.png");
                Discarded--; //One less card has been discarded as it is added back onto the board
                score++;
                ScoreLBL.Text = $"Score: {score}"; //Updates the label with the increased score
                //The card slides back to where it came from (turning face down if it goes back to the draw pile)
                AnimateCard(undoneImage, backToDrawPile ? CardBack() : undoneImage, DiscardPilePB.Location, destination, () =>
                {
                    if (backToDrawPile == false)
                    {
                        pictureBoxes[undone.GetPosition() - 1].Show();
                    }
                });
            }

        }
        private void SetPictureBoxes()
        { //Manually adds the cards onto the board
            int x = 10;
            int y = 10;
            int cardPos = 0;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    PictureBox pictureBox = new PictureBox();
                    pictureBox.Location = new Point(x, y);
                    pictureBox.Size = new Size(100, 150);
                    pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                    pictureBox.Image = Image.FromFile($"{CardDict[LetterToNum(testDeck.GetCardNum(cardPos))]}Of{testDeck.GetCardSuit(cardPos)}.png");
                    pictureBox.Click += new EventHandler(pictureBox_Click);
                    Controls.Add(pictureBox);
                    pictureBox.BringToFront();
                    pictureBoxes.Add(pictureBox);
                    cardPos++;
                    x += 110;
                }
                y += 60;
                x = 10;
            }

            DiscardPilePB.Location = new Point(40, 500);
            DiscardPilePB.Size = new Size(100, 150);
            DiscardPilePB.SizeMode = PictureBoxSizeMode.StretchImage;
            DiscardPilePB.Image = Image.FromFile($"{CardDict[LetterToNum(testDeck.GetCardNum(35))]}Of{testDeck.GetCardSuit(35)}.png");
            Controls.Add(DiscardPilePB);

            DrawPilePB.Location = new Point(150, 500);
            DrawPilePB.Size = new Size(100, 150);
            DrawPilePB.SizeMode = PictureBoxSizeMode.StretchImage;
            DrawPilePB.Image = Image.FromFile("CardBack.png");
            DrawPilePB.Click += new EventHandler(DrawPilePB_Click);
            Controls.Add(DrawPilePB);
        }
        private void pictureBox_Click(object sender, EventArgs e)
        {
            if (animating) return; //Wait for the card that is currently moving
            PictureBox pb = sender as PictureBox;
            Discarded = DiscardPile.Count();
            int x = pb.Left;
            int y = pb.Top;
            int move = (x / 110) + (7 * (y / 60)); // Can find the card position using maths
            // The x position divided by 110 gives a number 1-7 for the columns, the y position divided by 60 gives the row when it is multiplied by 7 it gives the card 'position'
            string Error = ValidMove(move + 1, DiscardPile, testDeck, Discarded); // Needed Move + 1 due to how the list is set up
            if (Error == "Can't Play")
            {
                MessageBox.Show("Not an option!");
            }
            else if (Error == "Above/Below")
            {
                MessageBox.Show("Number can only be one above or below!");
            }
            else if (Error == "CardOnTop")
            {
                MessageBox.Show("This card is not playable as there is one above it!");
            }
            else if (Error == "NoDraw")
            {
                MessageBox.Show("There are no cards left in the draw pile!");
            }
            else if (Error == "CardTaken")
            {
                MessageBox.Show("The card has already been taken!");
            }
            else
            { //If there is no error then the PB is hidden so it cannot be clicked again and it is added to the discard pile
                pb.Hide();
                DiscardPile.Add(testDeck.GetCard(move));
                Discarded++;
                Image playedImage = Image.FromFile($"{CardDict[LetterToNum(testDeck.GetCardNum(move))]}Of{testDeck.GetCardSuit(move)}.png");
                //The card slides from the board onto the discard pile and only becomes the top card when it lands
                AnimateCard(playedImage, playedImage, pb.Location, DiscardPilePB.Location, () =>
                {
                    DiscardPilePB.Image = playedImage;
                    CheckGameOver();
                });
                return;
            }
            CheckGameOver(); //Checks if game is over after every move
        }
        private void DrawPilePB_Click(object sender, EventArgs e)
        {
            if (animating) return; //Wait for the card that is currently moving
            if (testDeck.Count() > 37)
            { //Adds the card in the 36 position in the deck onto the discard pile and removes it from the deck
                testDeck.RemoveCard(35);
                Image drawnImage = Image.FromFile($"{CardDict[LetterToNum(testDeck.GetCardNum(35))]}Of{testDeck.GetCardSuit(35)}.png");
                DiscardPile.Add(testDeck.GetCard(35));
                Discarded++;
                //The card slides from the draw pile to the discard pile, turning face up on the way
                AnimateCard(CardBack(), drawnImage, DrawPilePB.Location, DiscardPilePB.Location, () =>
                {
                    DiscardPilePB.Image = drawnImage;
                    CheckGameOver();
                });
                return;
            }
            else if (testDeck.Count() == 37)
            { //If it is the last card in draw pile then make it the draw pile cannot be seen
                testDeck.RemoveCard(35);
                Image drawnImage = Image.FromFile($"{CardDict[LetterToNum(testDeck.GetCardNum(35))]}Of{testDeck.GetCardSuit(35)}.png");
                DiscardPile.Add(testDeck.GetCard(35));
                testDeck.RemoveCard(35);
                DrawPilePB.Hide();
                Discarded++;
                AnimateCard(CardBack(), drawnImage, DrawPilePB.Location, DiscardPilePB.Location, () =>
                {
                    DiscardPilePB.Image = drawnImage;
                    CheckGameOver();
                });
                return;
            }
            else
            {
                DrawPilePB.Hide();
            }
            CheckGameOver();
        }
        private void CheckGameOver()
        {
            if (GameOver(testDeck, DiscardPile, Discarded, lastCard) == true)
            {
                score += 52 - DiscardPile.Count();
                MessageBox.Show($"GAME OVER Score: {score}");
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
        private void AnimateCard(Image startImage, Image endImage, Point from, Point to, Action onArrive)
        { //Slides a temporary card from one point to another. If endImage is different to startImage the picture changes half way (a flip).
            animating = true;
            PictureBox flying = new PictureBox();
            flying.Size = new Size(100, 150);
            flying.SizeMode = PictureBoxSizeMode.StretchImage;
            flying.Image = startImage;
            flying.Location = from;
            Controls.Add(flying);
            flying.BringToFront();
            const int duration = 300; //Milliseconds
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
                    animating = false;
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
        static bool GameOver(Deck deck, List<Card> DiscardPile, int Discarded, Card lastCard)
        {
            bool movesLeft = false;
            for (int i = 1; i < deck.Count(); i++)
            {
                if (ValidMove(i, DiscardPile, deck, Discarded) == "YAY")
                {
                    movesLeft = true;
                }
            }
            if (DiscardPile.Contains(lastCard) && movesLeft == false)
            { //If the discard pile contains the last card in the deck and there are no other moves the game is over
                return true;
            }
            return false;
        }
        static int LetterToNum(string value)
        { // Letter to number value to be able to be used in comparisons and so it can be used in the CardDict dictionary as the key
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
        static string ValidMove(int move, List<Card> DiscardPile, Deck deck, int Discarded)
        {
            if (move > 36 || move < 1)
            { //If move is not on the board
                if (deck.Count() == 36)
                {
                    return "Can't Play";
                }
                else if (move > deck.GetPosition(36) || move < 1)
                { //Shouldn't be possible so can't be played
                    return "Can't Play";
                }
                else if (move > 34 && move != deck.GetPosition(36))
                { // No cards left on the draw pile
                    return "NoDraw";
                } //Otherwise it works
                return "YAY";
            }
            else
            {
                if (DiscardPile.Contains(deck.GetCard(move - 1)))
                { //Card has already been taken as it is in the discard pile
                    return "CardTaken";
                }
                else if (move + 6 < 35 && DiscardPile.Contains(deck.GetCard(move + 6)) == false)
                {
                    return "CardOnTop";
                }
                int originNum = LetterToNum(DiscardPile[Discarded - 1].GetNum());
                int MoveNum = LetterToNum(deck.GetCardNum(move - 1));
                if ((originNum == 1 && MoveNum == 2) || (originNum == 1 && MoveNum == 13))
                { //Makes Ace high and low
                    return "YAY";
                }
                else if (originNum == 13 && MoveNum == 1)
                { //Makes Ace high and low
                    return "YAY";
                }
                else if (originNum - 1 == MoveNum || originNum + 1 == MoveNum)
                { //Number has to be 1 either side of discard pile number
                    return "YAY";
                }
                //Otherwise the card is not 1 either side
                return "Above/Below";
            }
        }
        static bool Solver(List<Card> passedDeck, List<Card> DiscardPile) //Passed in a seperate deck so getting rid of cards would not affect the actual deck
        {
            Deck solverDeck = new Deck();
            solverDeck.SetDeck(passedDeck);
            MadeStack madeStack = new MadeStack();
            madeStack.SetStack();
            Vertex vertex = new Vertex();
            List<Vertex> vertices = new List<Vertex>(); //A list of every single Vertex made to find if there are exact replicas
            List<int> options = new List<int>();
            int Discarded = DiscardPile.Count();
            vertex = CreateVertex(0, GetOptionsProgram(DiscardPile, solverDeck, Discarded), solverDeck.GetCard(35)); //The original card on the discard pile
            vertices.Add(vertex);
            madeStack.Push(vertex);
            int OptionsTrue = 0;
            while (true)
            {
                List<int> PossibleOptions = madeStack.Peek().GetOptions();
                vertices[vertices.Count() - 1].SetVisited(true); //Sets the latest visited vertex as true
                while (true)
                {
                    if (madeStack.Peek().GetParent() == 0 && OptionsTrue == madeStack.Peek().GetOptions().Count())
                    { //If it is the first card on the discard pile and it has no other unvisited options then end the loop
                        break;
                    }
                    else if (PossibleOptions.Count() == OptionsTrue)
                    {
                        OptionsTrue = 0;
                        vertex = madeStack.Pop();
                        if (vertex.GetCard().GetPosition() > 35)
                        { //Adds draw pile card back onto the draw pile
                            solverDeck.AddCard(36, vertex.GetCard());
                        }
                        DiscardPile.RemoveAt(DiscardPile.Count() - 1);
                        PossibleOptions = madeStack.Peek().GetOptions();
                        foreach (int option in PossibleOptions)
                        { //Creates vertices for every option
                            Vertex vertex1 = new Vertex();
                            if (option > 35)
                            {
                                DiscardPile.Add(solverDeck.GetCard(36));
                                Discarded = DiscardPile.Count();
                                Card VertexCard = solverDeck.GetCard(36);
                                solverDeck.RemoveCard(36);
                                vertex1 = CreateVertex(vertex.GetParent(), GetOptionsProgram(DiscardPile, solverDeck, Discarded), VertexCard);
                                DiscardPile.RemoveAt(DiscardPile.Count() - 1);
                                Discarded = DiscardPile.Count();
                                solverDeck.AddCard(36, vertex1.GetCard());
                            }
                            else
                            {
                                DiscardPile.Add(solverDeck.GetCard(option - 1));
                                Discarded = DiscardPile.Count();
                                vertex1 = CreateVertex(vertex.GetParent(), GetOptionsProgram(DiscardPile, solverDeck, Discarded), solverDeck.GetCard(option - 1));
                                DiscardPile.RemoveAt(DiscardPile.Count() - 1);
                                Discarded = DiscardPile.Count();
                            }
                            vertex1.SetVisited(true);

                            //Sees if the created vertex has already been visited via the same pathway
                            bool invertex = CompareVertex(vertices, vertex1);
                            if (invertex == true)
                            {
                                OptionsTrue++;
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        break;
                    }

                }
                if (madeStack.Peek().GetParent() == 0 && OptionsTrue == madeStack.Peek().GetOptions().Count())
                {
                    break;
                }

                // Adds the next card onto the stack
                int parent = madeStack.Peek().GetCard().GetPosition(); //Stack operation
                Card vertexCard = new Card();
                if (PossibleOptions[OptionsTrue] > 35)
                {
                    vertexCard = solverDeck.GetCard(36);
                    DiscardPile.Add(solverDeck.GetCard(36));
                    solverDeck.RemoveCard(36);
                }
                else
                {
                    vertexCard = solverDeck.GetCard(PossibleOptions[OptionsTrue] - 1);
                    DiscardPile.Add(solverDeck.GetCard(PossibleOptions[OptionsTrue] - 1));
                }
                Discarded = DiscardPile.Count();
                Vertex vertexNew = new Vertex();
                vertexNew = CreateVertex(parent, GetOptionsProgram(DiscardPile, solverDeck, Discarded), vertexCard);
                vertices.Add(vertexNew);
                madeStack.Push(vertexNew); //Stack operation
                if (madeStack.Count() == 52) //If every card has been added to the stack then it is solvable
                {
                    return true;
                }
                OptionsTrue = 0;
            }
            return false;
        }
        static List<int> GetOptionsProgram(List<Card> DiscardPile, Deck deck, int Discarded)
        { //Gets all of the options that the card has avaliable
            List<int> GotOptions = new List<int>();
            for (int i = 1; i < 53; i++) //Loops through every card in the deck to see if it is an option
            {
                if (ValidMove(i, DiscardPile, deck, Discarded) == "YAY")
                {
                    GotOptions.Add(i);
                }
            }
            return GotOptions;
        }
        static Vertex CreateVertex(int Parent, List<int> Options, Card vertexCard)
        { //Sets all of the Vertex attributes
            Vertex vertex = new Vertex();
            vertex.SetVertexCard(vertexCard);
            vertex.SetvertexParent(Parent);
            vertex.SetVertexOptions(Options);
            return vertex;
        }
        static bool CompareVertex(List<Vertex> vertices, Vertex vertex1)
        { //brute force method of checking if there is an exact copy of the new vertex
            foreach (Vertex x in vertices)
            {
                int counter = 0;
                if (x.GetParent() == vertex1.GetParent())
                {
                    counter++;
                }
                if (x.GetCard().GetSuit() == vertex1.GetCard().GetSuit())
                {
                    counter++;
                }
                if (x.GetCard().GetNum() == vertex1.GetCard().GetNum())
                {
                    counter++;
                }
                if (x.GetCard().GetPosition() == vertex1.GetCard().GetPosition())
                {
                    counter++;
                }
                if (x.GetVisited() == vertex1.GetVisited())
                {
                    counter++;
                }
                if (x.GetOptions().Count() == vertex1.GetOptions().Count())
                {
                    int x_options = 0;
                    for (int i = 0; i < x.GetOptions().Count(); i++)
                    {
                        if (x.GetOptions()[i] == vertex1.GetOptions()[i])
                        {
                            x_options++;
                        }
                    }
                    if (x_options == x.GetOptions().Count())
                    {
                        counter++;
                    }
                }
                if (counter == 6)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
