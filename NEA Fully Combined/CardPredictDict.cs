using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA_Fully_Combined
{
    internal class CardPredictDict
    {
        private Dictionary<int, string> CardDict = new Dictionary<int, string>
        {
            { 1, "Ace" }, {2, "Two"}, {3, "Three"}, {4, "Four"}, {5, "Five"}, {6, "Six"}, {7, "Seven"}, {8, "Eight"}, {9, "Nine"}, {10, "Ten"}, {11, "Jack"}, {12, "Queen"}, {13, "King"}
        };
        private Dictionary<string, int> WordToNum = new Dictionary<string, int>
        {
            { "Ace" , 1}, {"Two" , 2 }, {"Three" , 3}, {"Four" , 4}, {"Five" , 5}, {"Six" , 6}, {"Seven" , 7}, {"Eight" , 8}, {"Nine" , 9}, {"Ten" , 10}, {"Jack" , 11}, {"Queen" , 12}, {"King" , 13}
        };
        private Matrix AverageProbMatrixP1 = new Matrix();
        private Matrix AverageProbMatrixP2 = new Matrix();
        private Matrix AverageProbMatrixP3 = new Matrix();
        private Matrix AverageProbMatrixP4 = new Matrix();
        private Matrix NullMatrix = new Matrix();
        private Dictionary<string, Matrix> CardMatrix1 = new Dictionary<string, Matrix>();
        private Dictionary<string, Matrix> CardMatrix2 = new Dictionary<string, Matrix>();
        private Dictionary<string, Matrix> CardMatrix3 = new Dictionary<string, Matrix>();
        private Dictionary<string, Matrix> CardMatrix4 = new Dictionary<string, Matrix>();
        private int Player;
        private int CardsSeen = 0;
        private Random rng = new Random();

        public void Set3DMatrix(int player, string CardSeen1, string CardSeen2)
        {
            Player = player;
            List<string> Suits = new List<string>() { "H", "D", "S", "C" };
            List<string> Number = new List<string>() { "Ace", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Jack", "Queen", "King" };
            //Sets up the dictionaries
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 13; j++)
                {

                    if (Player == 2)
                    {
                        AverageProbMatrixP2.SetMatrix(0, 0, 1f / 50, 1f / 50);
                        CardMatrix2.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP2);
                    }
                    else if (Player == 3)
                    {
                        AverageProbMatrixP3.SetMatrix(0, 0, 1f / 50, 1f / 50);
                        CardMatrix3.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP3);
                    }
                    else if (Player == 4)
                    {
                        AverageProbMatrixP4.SetMatrix(0, 0, 1f / 50, 1f / 50);
                        CardMatrix4.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP4);
                    }
                }
            }
            //Gives the two cards the AI starts with knowing
            Matrix TopLeftCardSeen = new Matrix();
            TopLeftCardSeen.SetMatrix(1, 0, 0, 0);
            Matrix TopRightCardSeen = new Matrix();
            TopRightCardSeen.SetMatrix(0, 1, 0, 0);
            if (Player == 2)
            {
                CardMatrix2[CardSeen1] = TopLeftCardSeen;
                CardMatrix2[CardSeen2] = TopRightCardSeen;
                AverageProbMatrixP3.SetMatrix(1f / 50, 1f / 50, 1f / 50, 1f / 50);
                AverageProbMatrixP4.SetMatrix(1f / 50, 1f / 50, 1f / 50, 1f / 50);
            }
            else if (Player == 3)
            {
                CardMatrix3[CardSeen1] = TopLeftCardSeen;
                CardMatrix3[CardSeen2] = TopRightCardSeen;
                AverageProbMatrixP2.SetMatrix(1f / 50, 1f / 50, 1f / 50, 1f / 50);
                AverageProbMatrixP4.SetMatrix(1f / 50, 1f / 50, 1f / 50, 1f / 50);
            }
            else if (Player == 4)
            {
                CardMatrix4[CardSeen1] = TopLeftCardSeen;
                CardMatrix4[CardSeen2] = TopRightCardSeen;
                AverageProbMatrixP2.SetMatrix(1f / 50, 1f / 50, 1f / 50, 1f / 50);
                AverageProbMatrixP3.SetMatrix(1f / 50, 1f / 50, 1f / 50, 1f / 50);
            }
            AverageProbMatrixP1.SetMatrix(1f / 50, 1f / 50, 1f / 50, 1f / 50);

            for (int i = 0; i < 4; i++)
            { //Populates rest of the dictionaries
                for (int j = 0; j < 13; j++)
                {

                    if (Player == 2)
                    {
                        CardMatrix1.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP1);
                        CardMatrix3.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP3);
                        CardMatrix4.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP4);
                    }
                    else if (Player == 3)
                    {
                        CardMatrix2.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP2);
                        CardMatrix1.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP1);
                        CardMatrix4.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP4);
                    }
                    else if (Player == 4)
                    {
                        CardMatrix2.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP2);
                        CardMatrix3.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP3);
                        CardMatrix1.Add($"{Number[j]}{Suits[i]}", AverageProbMatrixP1);
                    }
                }
            }
            NullMatrix.SetMatrix(0, 0, 0, 0);
            // The matrices have to be null if the card known in someone elses hand
            if (Player == 2)
            {
                CardMatrix1[CardSeen1] = NullMatrix;
                CardMatrix1[CardSeen2] = NullMatrix;
                CardMatrix3[CardSeen1] = NullMatrix;
                CardMatrix3[CardSeen2] = NullMatrix;
                CardMatrix4[CardSeen1] = NullMatrix;
                CardMatrix4[CardSeen2] = NullMatrix;
            }
            else if (Player == 3)
            {
                CardMatrix1[CardSeen1] = NullMatrix;
                CardMatrix1[CardSeen2] = NullMatrix;
                CardMatrix2[CardSeen1] = NullMatrix;
                CardMatrix2[CardSeen2] = NullMatrix;
                CardMatrix4[CardSeen1] = NullMatrix;
                CardMatrix4[CardSeen2] = NullMatrix;
            }
            else if (Player == 4)
            {
                CardMatrix1[CardSeen1] = NullMatrix;
                CardMatrix1[CardSeen2] = NullMatrix;
                CardMatrix2[CardSeen1] = NullMatrix;
                CardMatrix2[CardSeen2] = NullMatrix;
                CardMatrix3[CardSeen1] = NullMatrix;
                CardMatrix3[CardSeen2] = NullMatrix;
            }
            //Start of the game everyone sees two of their own cards.
            CardsSeen += 2;
        }
        public void CardOnDiscardPile(string card)
        {
            if (CardMatrix1[card].GetMaxVal().Item2 == 1 || CardMatrix2[card].GetMaxVal().Item2 == 1 || CardMatrix3[card].GetMaxVal().Item2 == 1 || CardMatrix4[card].GetMaxVal().Item2 == 1)
            {
                //CardSeen shouldn't be updated if they already know the card
            }
            else
            {
                CardsSeen++;
            } //Card on the discard pile is known but not owned by anyone 
            CardMatrix1[card] = NullMatrix;
            CardMatrix2[card] = NullMatrix;
            CardMatrix3[card] = NullMatrix;
            CardMatrix4[card] = NullMatrix;
            string CardPos = "";
            AverageProbMatrixP1.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));
            AverageProbMatrixP2.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));
            AverageProbMatrixP3.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));
            AverageProbMatrixP4.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));
        }
        public void AITakesDrawPile(int AITurn, string CardPos, string CardSeen)
        {
            if (AITurn == Player)
            { //Will only be updated if it is the player who drew the card
                CardsSeen++;
                Matrix NewFoundCard = new Matrix();
                NewFoundCard.SetMatrix(0, 0, 0, 0);
                NewFoundCard.UpdateSingleElement(CardPos, 1);
                if (Player == 2)
                { //Only the player who picked up the card knows what the card is
                    CardMatrix2[CardSeen] = NewFoundCard;

                    CardMatrix1[CardSeen] = NullMatrix;
                    CardMatrix3[CardSeen] = NullMatrix;
                    CardMatrix4[CardSeen] = NullMatrix;

                    AverageProbMatrixP2.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));

                    AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
                else if (Player == 3)
                {
                    CardMatrix3[CardSeen] = NewFoundCard;

                    CardMatrix1[CardSeen] = NullMatrix;
                    CardMatrix2[CardSeen] = NullMatrix;
                    CardMatrix4[CardSeen] = NullMatrix;

                    AverageProbMatrixP3.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));

                    AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
                else if (Player == 4)
                {
                    CardMatrix4[CardSeen] = NewFoundCard;

                    CardMatrix1[CardSeen] = NullMatrix;
                    CardMatrix2[CardSeen] = NullMatrix;
                    CardMatrix3[CardSeen] = NullMatrix;

                    AverageProbMatrixP4.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));

                    AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
            }
        }
        public void DiscardPileFromMatch(string GiverOfCardPos, int GiverOfCard, string RecieverOfCardPos, int RecieverOfCard)
        {
            //Figures out if it knows the card that is being given or being recieved
            (string, string) CardBeingGiven = ("", GiverOfCardPos);
            (string, string) CardBeingGot = ("", RecieverOfCardPos);
            if (GiverOfCard == 1)
            {
                foreach (var card in CardMatrix1)
                {
                    Tuple<List<string>, float> BestValPlayer = new Tuple<List<string>, float>(card.Value.GetMaxVal().Item1, card.Value.GetMaxVal().Item2);
                    if (BestValPlayer.Item2 == 1 && BestValPlayer.Item1[0] == GiverOfCardPos)
                    {
                        CardBeingGiven.Item1 = card.Key;
                    }
                }
            }
            else if (GiverOfCard == 2)
            {
                foreach (var card in CardMatrix2)
                {
                    Tuple<List<string>, float> BestValPlayer = new Tuple<List<string>, float>(card.Value.GetMaxVal().Item1, card.Value.GetMaxVal().Item2);
                    if (BestValPlayer.Item2 == 1 && BestValPlayer.Item1[0] == GiverOfCardPos)
                    {
                        CardBeingGiven.Item1 = card.Key;
                    }
                }
            }
            else if (GiverOfCard == 3)
            {
                foreach (var card in CardMatrix3)
                {
                    Tuple<List<string>, float> BestValPlayer = new Tuple<List<string>, float>(card.Value.GetMaxVal().Item1, card.Value.GetMaxVal().Item2);
                    if (BestValPlayer.Item2 == 1 && BestValPlayer.Item1[0] == GiverOfCardPos)
                    {
                        CardBeingGiven.Item1 = card.Key;
                    }
                }
            }
            else if (GiverOfCard == 4)
            {
                foreach (var card in CardMatrix4)
                {
                    Tuple<List<string>, float> BestValPlayer = new Tuple<List<string>, float>(card.Value.GetMaxVal().Item1, card.Value.GetMaxVal().Item2);
                    if (BestValPlayer.Item2 == 1 && BestValPlayer.Item1[0] == GiverOfCardPos)
                    {
                        CardBeingGiven.Item1 = card.Key;
                    }
                }
            }
            //Switches the matrices of the two cards
            CardBeingGot.Item1 = CardBeingGiven.Item1;
            if (CardBeingGiven.Item1 != "")
            {
                Matrix CardIsKnown = new Matrix();
                CardIsKnown.SetMatrix(0, 0, 0, 0);
                CardIsKnown.UpdateSingleElement(CardBeingGot.Item2, 1);
                if (RecieverOfCard == 1)
                {
                    CardMatrix1[CardBeingGiven.Item1] = CardIsKnown;
                    AverageProbMatrixP1.UpdateSingleElement(CardBeingGot.Item2, 0);
                }
                else if (RecieverOfCard == 2)
                {
                    CardMatrix2[CardBeingGiven.Item1] = CardIsKnown;
                    AverageProbMatrixP2.UpdateSingleElement(CardBeingGot.Item2, 0);
                }
                else if (RecieverOfCard == 3)
                {
                    CardMatrix3[CardBeingGiven.Item1] = CardIsKnown;
                    AverageProbMatrixP3.UpdateSingleElement(CardBeingGot.Item2, 0);
                }
                else if (RecieverOfCard == 4)
                {
                    CardMatrix4[CardBeingGiven.Item1] = CardIsKnown;
                    AverageProbMatrixP4.UpdateSingleElement(CardBeingGot.Item2, 0);
                }
            }
            if (GiverOfCard == 1)
            {
                AverageProbMatrixP1.UpdateSingleElement(CardBeingGiven.Item2, 0);
            }
            else if (GiverOfCard == 2)
            {
                AverageProbMatrixP2.UpdateSingleElement(CardBeingGiven.Item2, 0);
            }
            else if (GiverOfCard == 3)
            {
                AverageProbMatrixP3.UpdateSingleElement(CardBeingGiven.Item2, 0);
            }
            else if (GiverOfCard == 4)
            {
                AverageProbMatrixP4.UpdateSingleElement(CardBeingGiven.Item2, 0);
            }
        }
        public List<string> CheckIfMatch(PictureCard DiscardPile)
        {
            //Goes through every dictionary to find the cards it knows
            List<string> AllCardMatches = new List<string>();
            List<Tuple<string, string>> KnownCards = new List<Tuple<string, string>>();
            foreach (var card in CardMatrix1)
            {
                Tuple<List<string>, float> BestValPlayer1 = new Tuple<List<string>, float>(card.Value.GetMaxVal().Item1, card.Value.GetMaxVal().Item2);
                if (BestValPlayer1.Item2 == 1)
                {
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(card.Key, BestValPlayer1.Item1[0]);
                    KnownCards.Add(CardAndPos);
                }
            }
            foreach (var card in CardMatrix2)
            {
                Tuple<List<string>, float> BestValPlayer2 = new Tuple<List<string>, float>(card.Value.GetMaxVal().Item1, card.Value.GetMaxVal().Item2);
                if (BestValPlayer2.Item2 == 1)
                {
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(card.Key, BestValPlayer2.Item1[0]);
                    KnownCards.Add(CardAndPos);
                }
            }
            foreach (var card in CardMatrix3)
            {
                Tuple<List<string>, float> BestValPlayer3 = new Tuple<List<string>, float>(card.Value.GetMaxVal().Item1, card.Value.GetMaxVal().Item2);
                if (BestValPlayer3.Item2 == 1)
                {
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(card.Key, BestValPlayer3.Item1[0]);
                    KnownCards.Add(CardAndPos);
                }
            }
            foreach (var card in CardMatrix4)
            {
                Tuple<List<string>, float> BestValPlayer4 = new Tuple<List<string>, float>(card.Value.GetMaxVal().Item1, card.Value.GetMaxVal().Item2);
                if (BestValPlayer4.Item2 == 1)
                {
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(card.Key, BestValPlayer4.Item1[0]);
                    KnownCards.Add(CardAndPos);
                }
            }
            // Checks if any of the cards the AI knows has the same value as the discard pile card
            string Number = CardDict[LetterToNum(DiscardPile.GetCard().GetNum())];
            foreach (var tuple in KnownCards)
            {
                string tupleNumber = tuple.Item1.Substring(0, tuple.Item1.Length - 1);
                if (tupleNumber == Number)
                {
                    AllCardMatches.Add(tuple.Item1);
                }
            }
            return AllCardMatches;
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
        public int WhatCardToGive(int Player)
        {
            List<Tuple<string, string>> KnownCards = new List<Tuple<string, string>>();
            List<Tuple<string, string>> PossibleCards = new List<Tuple<string, string>>();
            if (Player == 2)
            { //Finds the known and highly likely cards
                foreach (var Cards in CardMatrix2)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                    else if (ValAndPos.Item2 > 0.7)
                    {
                        PossibleCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                (int, string) BestScoreAndPos = (0, "");
                foreach (var Known in KnownCards)
                { //Finds the highest score of that card
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                if (BestScoreAndPos.Item1 > 5)
                {
                    return P2PosToNum(BestScoreAndPos.Item2);
                }
                foreach (var Possible in PossibleCards)
                {
                    int Score = ToCardScore(Possible.Item1.Last().ToString(), Possible.Item1.Substring(0, Possible.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Possible.Item2);
                        PreviousScore = Score;
                    }
                } //Returns the highest found score and its card
                return P2PosToNum(BestScoreAndPos.Item2);
            }
            if (Player == 3)
            {
                foreach (var Cards in CardMatrix3)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                    else if (ValAndPos.Item2 > 0.7)
                    {
                        PossibleCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                (int, string) BestScoreAndPos = (0, "");
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                if (BestScoreAndPos.Item1 > 5)
                {
                    return P3PosToNum(BestScoreAndPos.Item2);
                }
                foreach (var Possible in PossibleCards)
                {
                    int Score = ToCardScore(Possible.Item1.Last().ToString(), Possible.Item1.Substring(0, Possible.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Possible.Item2);
                        PreviousScore = Score;
                    }
                }
                return P3PosToNum(BestScoreAndPos.Item2);
            }
            if (Player == 4)
            {
                foreach (var Cards in CardMatrix4)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                    else if (ValAndPos.Item2 > 0.7)
                    {
                        PossibleCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                (int, string) BestScoreAndPos = (0, "");
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                if (BestScoreAndPos.Item1 > 5)
                {
                    return P4PosToNum(BestScoreAndPos.Item2);
                }
                foreach (var Possible in PossibleCards)
                {
                    int Score = ToCardScore(Possible.Item1.Last().ToString(), Possible.Item1.Substring(0, Possible.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Possible.Item2);
                        PreviousScore = Score;
                    }
                }
                return P4PosToNum(BestScoreAndPos.Item2);
            }
            return 1;
        }
        private int ToCardScore(string suit, string Num)
        {
            int CardScore = 0;
            int num = WordToNum[Num];
            if (num <= 10)
            {
                CardScore = num;
            }
            else if (num == 11 || num == 12)
            {
                CardScore = 10;
            }
            else if (num == 13 && (suit == "S" || suit == "C"))
            {
                CardScore = 10;
            }
            else
            {
                CardScore = -2;
            }
            return CardScore;
        }
        public int P1PosToNum(string Pos)
        {
            if (Pos == "TopLeft")
            {
                return 0;
            }
            else if (Pos == "TopRight")
            {
                return 1;
            }
            else if (Pos == "BottomLeft")
            {
                return 2;
            }
            else if (Pos == "BottomRight")
            {
                return 3;
            }
            return 0;
        }
        public int P2PosToNum(string Pos)
        {
            if (Pos == "TopLeft")
            {
                return 5;
            }
            else if (Pos == "TopRight")
            {
                return 7;
            }
            else if (Pos == "BottomLeft")
            {
                return 4;
            }
            else if (Pos == "BottomRight")
            {
                return 6;
            }
            return 0;
        }
        public int P3PosToNum(string Pos)
        {
            if (Pos == "TopLeft")
            {
                return 10;
            }
            else if (Pos == "TopRight")
            {
                return 11;
            }
            else if (Pos == "BottomLeft")
            {
                return 8;
            }
            else if (Pos == "BottomRight")
            {
                return 9;
            }
            return 0;
        }
        public int P4PosToNum(string Pos)
        {
            if (Pos == "TopLeft")
            {
                return 12;
            }
            else if (Pos == "TopRight")
            {
                return 14;
            }
            else if (Pos == "BottomLeft")
            {
                return 13;
            }
            else if (Pos == "BottomRight")
            {
                return 15;
            }
            return 0;
        }
        public (string, string) BestMoveUsingMatrix(PictureCard DiscardPile, Card DrawPile)
        {
            List<Tuple<string, string>> KnownCards = new List<Tuple<string, string>>();
            List<string> UnKnownPos = new List<string>();
            float APMHighestProb = 0;
            (int, string) HighestScoreAndPos = (0, "");
            if (Player == 2)
            { //Finds highest known cards and then which cards it does not know
                foreach (var Cards in CardMatrix2)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        HighestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                UnKnownPos = AverageProbMatrixP2.GetMaxVal().Item1;
                APMHighestProb = AverageProbMatrixP2.GetMaxVal().Item2;
            }
            if (Player == 3)
            {
                foreach (var Cards in CardMatrix3)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        HighestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                UnKnownPos = AverageProbMatrixP3.GetMaxVal().Item1;
                APMHighestProb = AverageProbMatrixP3.GetMaxVal().Item2;
            }
            if (Player == 4)
            {
                foreach (var Cards in CardMatrix4)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        HighestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                UnKnownPos = AverageProbMatrixP4.GetMaxVal().Item1;
                APMHighestProb = AverageProbMatrixP4.GetMaxVal().Item2;
            }
            if (ToCardScore(DiscardPile.GetCard().GetSuit(), CardDict[LetterToNum(DiscardPile.GetCard().GetNum())]) < HighestScoreAndPos.Item1 || (APMHighestProb != 0 && ToCardScore(DiscardPile.GetCard().GetSuit(), CardDict[LetterToNum(DiscardPile.GetCard().GetNum())]) < 5))
            { //If the discard pile card score is lower then the highest known score or if the discard pile is worth less then 5 points and you don't know all your cards
                if (ToCardScore(DiscardPile.GetCard().GetSuit(), CardDict[LetterToNum(DiscardPile.GetCard().GetNum())]) < HighestScoreAndPos.Item1)
                {
                    return ("Take Discard Pile", HighestScoreAndPos.Item2);
                }
                else
                {
                    return ("Take Discard Pile", UnKnownPos[0]);
                }
            }
            else if (ToCardScore(DrawPile.GetSuit(), CardDict[LetterToNum(DrawPile.GetNum())]) > 6 || (ToCardScore(DrawPile.GetSuit(), CardDict[LetterToNum(DrawPile.GetNum())]) > HighestScoreAndPos.Item1))
            { //If the draw pile is worth more then 6 points or its greater then your highest known card
                return ("Take Draw Pile and Discard", "");
            }
            else
            {
                return ("Take Draw Pile and replace", HighestScoreAndPos.Item2);
            }
        }
        public int CheckOwnCard(List<PictureCard> BoardCards)
        {
            List<string> UnKnownPos = new List<string>();
            int PosInList = 0;
            Matrix NewFoundCard = new Matrix();
            string CardSeen = "";
            NewFoundCard.SetMatrix(0, 0, 0, 0);

            if (Player == 2)
            { //Find what card is not known in own hand and then look at it
                UnKnownPos = AverageProbMatrixP2.GetMaxVal().Item1;
                if (UnKnownPos.Count == 0)
                {
                    return 0;
                }
                PosInList = P2PosToNum(UnKnownPos[0]);
                CardsSeen++;
                CardSeen = $"{CardDict[LetterToNum(BoardCards[PosInList].GetCard().GetNum())]}{BoardCards[PosInList].GetCard().GetSuit()}";
                NewFoundCard.UpdateSingleElement(UnKnownPos[0], 1);

                //Update matrices
                CardMatrix2[CardSeen] = NewFoundCard;

                CardMatrix1[CardSeen] = NullMatrix;
                CardMatrix3[CardSeen] = NullMatrix;
                CardMatrix4[CardSeen] = NullMatrix;

                AverageProbMatrixP2.UpdateAllElements(UnKnownPos[0], 1f / (52 - CardsSeen));

                AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
            }
            else if (Player == 3)
            {
                UnKnownPos = AverageProbMatrixP3.GetMaxVal().Item1;
                if (UnKnownPos.Count == 0)
                {
                    return 0;
                }
                PosInList = P3PosToNum(UnKnownPos[0]);
                CardsSeen++;
                CardSeen = $"{CardDict[LetterToNum(BoardCards[PosInList].GetCard().GetNum())]}{BoardCards[PosInList].GetCard().GetSuit()}";
                NewFoundCard.UpdateSingleElement(UnKnownPos[0], 1);

                CardMatrix3[CardSeen] = NewFoundCard;

                CardMatrix1[CardSeen] = NullMatrix;
                CardMatrix2[CardSeen] = NullMatrix;
                CardMatrix4[CardSeen] = NullMatrix;

                AverageProbMatrixP3.UpdateAllElements(UnKnownPos[0], 1f / (52 - CardsSeen));

                AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
            }
            else if (Player == 4)
            {
                UnKnownPos = AverageProbMatrixP4.GetMaxVal().Item1;
                if (UnKnownPos.Count == 0)
                {
                    return 0;
                }
                PosInList = P4PosToNum(UnKnownPos[0]);
                CardsSeen++;
                CardSeen = $"{CardDict[LetterToNum(BoardCards[PosInList].GetCard().GetNum())]}{BoardCards[PosInList].GetCard().GetSuit()}";
                NewFoundCard.UpdateSingleElement(UnKnownPos[0], 1);

                CardMatrix4[CardSeen] = NewFoundCard;

                CardMatrix1[CardSeen] = NullMatrix;
                CardMatrix2[CardSeen] = NullMatrix;
                CardMatrix3[CardSeen] = NullMatrix;

                AverageProbMatrixP4.UpdateAllElements(UnKnownPos[0], 1f / (52 - CardsSeen));

                AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
            }
            return PosInList;
        }
        public int CheckOpponentsCard(List<PictureCard> BoardCards)
        {
            List<Tuple<List<string>, int>> AllUnKnownCards = new List<Tuple<List<string>, int>>();
            Tuple<List<string>, int> P1UnKnown = new Tuple<List<string>, int>(AverageProbMatrixP1.GetMaxVal().Item1, 1);
            Tuple<List<string>, int> P2UnKnown = new Tuple<List<string>, int>(AverageProbMatrixP2.GetMaxVal().Item1, 1);
            Tuple<List<string>, int> P3UnKnown = new Tuple<List<string>, int>(AverageProbMatrixP3.GetMaxVal().Item1, 1);
            Tuple<List<string>, int> P4UnKnown = new Tuple<List<string>, int>(AverageProbMatrixP4.GetMaxVal().Item1, 1);
            Matrix NewFoundCard = new Matrix();
            string CardSeen = "";
            NewFoundCard.SetMatrix(0, 0, 0, 0);
            int PosInList = 0;
            //Find all unknown cards but don't add your own
            if (P1UnKnown.Item1.Count != 0)
            {
                AllUnKnownCards.Add(P1UnKnown);
            }
            if (Player != 2 && P2UnKnown.Item1.Count != 0)
            {
                AllUnKnownCards.Add(P2UnKnown);
            }
            if (Player != 3 && P3UnKnown.Item1.Count != 0)
            {
                AllUnKnownCards.Add(P3UnKnown);
            }
            if (Player != 4 && P4UnKnown.Item1.Count != 0)
            {
                AllUnKnownCards.Add(P4UnKnown);
            }
            if (AllUnKnownCards[0].Item2 == 1)
            { //Get position in list for the first unknown card
                PosInList = P1PosToNum(AllUnKnownCards[0].Item1[0]);
            }
            else if (AllUnKnownCards[0].Item2 == 2)
            {
                PosInList = P2PosToNum(AllUnKnownCards[0].Item1[0]);
            }
            else if (AllUnKnownCards[0].Item2 == 3)
            {
                PosInList = P3PosToNum(AllUnKnownCards[0].Item1[0]);
            }
            else if (AllUnKnownCards[0].Item2 == 4)
            {
                PosInList = P4PosToNum(AllUnKnownCards[0].Item1[0]);
            }

            CardsSeen++;
            CardSeen = $"{CardDict[LetterToNum(BoardCards[PosInList].GetCard().GetNum())]}{BoardCards[PosInList].GetCard().GetSuit()}";
            NewFoundCard.UpdateSingleElement(AllUnKnownCards[0].Item1[0], 1);
            if (Player == 2)
            { //Update matrices
                CardMatrix2[CardSeen] = NullMatrix;
                AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                if (AllUnKnownCards[0].Item2 == 1)
                {
                    CardMatrix1[CardSeen] = NewFoundCard;
                    CardMatrix3[CardSeen] = NullMatrix;
                    CardMatrix4[CardSeen] = NullMatrix;

                    AverageProbMatrixP1.UpdateAllElements(AllUnKnownCards[0].Item1[0], 1f / (52 - CardsSeen));
                    AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
                else if (AllUnKnownCards[0].Item2 == 3)
                {
                    CardMatrix3[CardSeen] = NewFoundCard;
                    CardMatrix1[CardSeen] = NullMatrix;
                    CardMatrix4[CardSeen] = NullMatrix;

                    AverageProbMatrixP3.UpdateAllElements(AllUnKnownCards[0].Item1[0], 1f / (52 - CardsSeen));
                    AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
                else if (AllUnKnownCards[0].Item2 == 4)
                {
                    CardMatrix4[CardSeen] = NewFoundCard;
                    CardMatrix3[CardSeen] = NullMatrix;
                    CardMatrix1[CardSeen] = NullMatrix;

                    AverageProbMatrixP4.UpdateAllElements(AllUnKnownCards[0].Item1[0], 1f / (52 - CardsSeen));
                    AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
            }
            else if (Player == 3)
            {
                CardMatrix3[CardSeen] = NullMatrix;
                AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                if (AllUnKnownCards[0].Item2 == 1)
                {
                    CardMatrix1[CardSeen] = NewFoundCard;
                    CardMatrix2[CardSeen] = NullMatrix;
                    CardMatrix4[CardSeen] = NullMatrix;

                    AverageProbMatrixP1.UpdateAllElements(AllUnKnownCards[0].Item1[0], 1f / (52 - CardsSeen));
                    AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
                else if (AllUnKnownCards[0].Item2 == 2)
                {
                    CardMatrix2[CardSeen] = NewFoundCard;
                    CardMatrix1[CardSeen] = NullMatrix;
                    CardMatrix4[CardSeen] = NullMatrix;

                    AverageProbMatrixP2.UpdateAllElements(AllUnKnownCards[0].Item1[0], 1f / (52 - CardsSeen));
                    AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
                else if (AllUnKnownCards[0].Item2 == 4)
                {
                    CardMatrix4[CardSeen] = NewFoundCard;
                    CardMatrix2[CardSeen] = NullMatrix;
                    CardMatrix1[CardSeen] = NullMatrix;

                    AverageProbMatrixP4.UpdateAllElements(AllUnKnownCards[0].Item1[0], 1f / (52 - CardsSeen));
                    AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
            }
            else if (Player == 4)
            {
                CardMatrix4[CardSeen] = NullMatrix;
                AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
                if (AllUnKnownCards[0].Item2 == 1)
                {
                    CardMatrix1[CardSeen] = NewFoundCard;
                    CardMatrix3[CardSeen] = NullMatrix;
                    CardMatrix2[CardSeen] = NullMatrix;

                    AverageProbMatrixP1.UpdateAllElements(AllUnKnownCards[0].Item1[0], 1f / (52 - CardsSeen));
                    AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
                else if (AllUnKnownCards[0].Item2 == 3)
                {
                    CardMatrix3[CardSeen] = NewFoundCard;
                    CardMatrix1[CardSeen] = NullMatrix;
                    CardMatrix2[CardSeen] = NullMatrix;

                    AverageProbMatrixP3.UpdateAllElements(AllUnKnownCards[0].Item1[0], 1f / (52 - CardsSeen));
                    AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
                else if (AllUnKnownCards[0].Item2 == 2)
                {
                    CardMatrix2[CardSeen] = NewFoundCard;
                    CardMatrix3[CardSeen] = NullMatrix;
                    CardMatrix1[CardSeen] = NullMatrix;

                    AverageProbMatrixP2.UpdateAllElements(AllUnKnownCards[0].Item1[0], 1f / (52 - CardsSeen));
                    AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                    AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                }
            }
            return PosInList;
        }
        public void CardsSwapped(int GiverOfCard, string GivenCardPos, int RecieverOfCard, string RecievedCardPos, string GivenCard, string RecievedCard)
        {
            //Finds if the cards being swapped are known then swicthes the matrices
            Matrix GivenCardSwap = new Matrix();
            GivenCardSwap.SetMatrix(0, 0, 0, 0);
            if (GiverOfCard == 1)
            { //Seeing if the given card is known
                if (CardMatrix1[GivenCard].GetMaxVal().Item2 == 1)
                {
                    GivenCardSwap.UpdateSingleElement(RecievedCardPos, 1);
                    if (RecieverOfCard == 2)
                    {
                        CardMatrix2[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP2.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    else if (RecieverOfCard == 3)
                    {
                        CardMatrix3[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP3.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    else if (RecieverOfCard == 4)
                    {
                        CardMatrix4[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP4.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    CardMatrix1[GivenCard] = NullMatrix;
                }
                else
                {
                    if (RecieverOfCard == 2)
                    {
                        CardMatrix2[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP1.GetMaxVal().Item2);
                    }
                    else if (RecieverOfCard == 3)
                    {
                        CardMatrix3[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP1.GetMaxVal().Item2);
                    }
                    else if (RecieverOfCard == 4)
                    {
                        CardMatrix4[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP1.GetMaxVal().Item2);
                    }
                }
            }
            else if (GiverOfCard == 2)
            {
                if (CardMatrix2[GivenCard].GetMaxVal().Item2 == 1)
                {
                    GivenCardSwap.UpdateSingleElement(RecievedCardPos, 1);
                    if (RecieverOfCard == 1)
                    {
                        CardMatrix1[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP1.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    else if (RecieverOfCard == 3)
                    {
                        CardMatrix3[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP3.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    else if (RecieverOfCard == 4)
                    {
                        CardMatrix4[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP4.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    CardMatrix2[GivenCard] = NullMatrix;
                }
                else
                {
                    if (RecieverOfCard == 1)
                    {
                        CardMatrix1[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP2.GetMaxVal().Item2);
                    }
                    else if (RecieverOfCard == 3)
                    {
                        CardMatrix3[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP2.GetMaxVal().Item2);
                    }
                    else if (RecieverOfCard == 4)
                    {
                        CardMatrix4[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP2.GetMaxVal().Item2);
                    }
                }
            }
            else if (GiverOfCard == 3)
            {
                if (CardMatrix3[GivenCard].GetMaxVal().Item2 == 1)
                {
                    GivenCardSwap.UpdateSingleElement(RecievedCardPos, 1);
                    if (RecieverOfCard == 2)
                    {
                        CardMatrix2[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP2.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    else if (RecieverOfCard == 1)
                    {
                        CardMatrix1[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP1.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    else if (RecieverOfCard == 4)
                    {
                        CardMatrix4[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP4.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    CardMatrix3[GivenCard] = NullMatrix;
                }
                else
                {
                    if (RecieverOfCard == 2)
                    {
                        CardMatrix2[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP3.GetMaxVal().Item2);
                    }
                    else if (RecieverOfCard == 1)
                    {
                        CardMatrix1[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP3.GetMaxVal().Item2);
                    }
                    else if (RecieverOfCard == 4)
                    {
                        CardMatrix4[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP3.GetMaxVal().Item2);
                    }
                }
            }
            else if (GiverOfCard == 4)
            {
                if (CardMatrix4[GivenCard].GetMaxVal().Item2 == 1)
                {
                    GivenCardSwap.UpdateSingleElement(RecievedCardPos, 1);
                    if (RecieverOfCard == 2)
                    {
                        CardMatrix2[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP2.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    else if (RecieverOfCard == 3)
                    {
                        CardMatrix3[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP3.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    else if (RecieverOfCard == 1)
                    {
                        CardMatrix1[GivenCard] = GivenCardSwap;
                        AverageProbMatrixP1.UpdateSingleElement(RecievedCardPos, 0);
                    }
                    CardMatrix4[GivenCard] = NullMatrix;
                }
                else
                {
                    if (RecieverOfCard == 2)
                    {
                        CardMatrix2[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP4.GetMaxVal().Item2);
                    }
                    else if (RecieverOfCard == 3)
                    {
                        CardMatrix3[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP4.GetMaxVal().Item2);
                    }
                    else if (RecieverOfCard == 1)
                    {
                        CardMatrix1[GivenCard].UpdateSingleElement(RecievedCardPos, AverageProbMatrixP4.GetMaxVal().Item2);
                    }
                }
            }
            if (RecieverOfCard == 1)
            { //Seeing if recieved card is known
                if (CardMatrix1[RecievedCard].GetMaxVal().Item2 == 1)
                {
                    GivenCardSwap.UpdateSingleElement(GivenCardPos, 1);
                    if (GiverOfCard == 2)
                    {
                        CardMatrix2[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP2.UpdateSingleElement(GivenCardPos, 0);
                    }
                    else if (GiverOfCard == 3)
                    {
                        CardMatrix3[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP3.UpdateSingleElement(GivenCardPos, 0);
                    }
                    else if (GiverOfCard == 4)
                    {
                        CardMatrix4[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP4.UpdateSingleElement(GivenCardPos, 0);
                    }
                    CardMatrix1[RecievedCard] = NullMatrix;
                }
                else
                {
                    if (GiverOfCard == 2)
                    {
                        CardMatrix2[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP1.GetMaxVal().Item2);
                    }
                    else if (GiverOfCard == 3)
                    {
                        CardMatrix3[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP1.GetMaxVal().Item2);
                    }
                    else if (GiverOfCard == 4)
                    {
                        CardMatrix4[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP1.GetMaxVal().Item2);
                    }
                }
            }
            else if (RecieverOfCard == 2)
            {
                if (CardMatrix2[RecievedCard].GetMaxVal().Item2 == 1)
                {
                    GivenCardSwap.UpdateSingleElement(GivenCardPos, 1);
                    if (GiverOfCard == 1)
                    {
                        CardMatrix1[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP1.UpdateSingleElement(GivenCardPos, 0);
                    }
                    else if (GiverOfCard == 3)
                    {
                        CardMatrix3[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP3.UpdateSingleElement(GivenCardPos, 0);
                    }
                    else if (GiverOfCard == 4)
                    {
                        CardMatrix4[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP4.UpdateSingleElement(GivenCardPos, 0);
                    }
                    CardMatrix2[RecievedCard] = NullMatrix;
                }
                else
                {
                    if (GiverOfCard == 1)
                    {
                        CardMatrix1[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP2.GetMaxVal().Item2);
                    }
                    else if (GiverOfCard == 3)
                    {
                        CardMatrix3[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP2.GetMaxVal().Item2);
                    }
                    else if (GiverOfCard == 4)
                    {
                        CardMatrix4[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP2.GetMaxVal().Item2);
                    }
                }
            }
            else if (RecieverOfCard == 3)
            {
                if (CardMatrix3[RecievedCard].GetMaxVal().Item2 == 1)
                {
                    GivenCardSwap.UpdateSingleElement(GivenCardPos, 1);
                    if (GiverOfCard == 2)
                    {
                        CardMatrix2[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP2.UpdateSingleElement(GivenCardPos, 0);
                    }
                    else if (GiverOfCard == 1)
                    {
                        CardMatrix1[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP1.UpdateSingleElement(GivenCardPos, 0);
                    }
                    else if (GiverOfCard == 4)
                    {
                        CardMatrix4[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP4.UpdateSingleElement(GivenCardPos, 0);
                    }
                    CardMatrix3[RecievedCard] = NullMatrix;
                }
                else
                {
                    if (GiverOfCard == 2)
                    {
                        CardMatrix2[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP3.GetMaxVal().Item2);
                    }
                    else if (GiverOfCard == 1)
                    {
                        CardMatrix1[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP3.GetMaxVal().Item2);
                    }
                    else if (GiverOfCard == 4)
                    {
                        CardMatrix4[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP3.GetMaxVal().Item2);
                    }
                }
            }
            else if (RecieverOfCard == 4)
            {
                if (CardMatrix4[RecievedCard].GetMaxVal().Item2 == 1)
                {
                    GivenCardSwap.UpdateSingleElement(GivenCardPos, 1);
                    if (GiverOfCard == 2)
                    {
                        CardMatrix2[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP2.UpdateSingleElement(GivenCardPos, 0);
                    }
                    else if (GiverOfCard == 3)
                    {
                        CardMatrix3[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP3.UpdateSingleElement(GivenCardPos, 0);
                    }
                    else if (GiverOfCard == 1)
                    {
                        CardMatrix1[RecievedCard] = GivenCardSwap;
                        AverageProbMatrixP1.UpdateSingleElement(GivenCardPos, 0);
                    }
                    CardMatrix4[RecievedCard] = NullMatrix;
                }
                else
                {
                    if (GiverOfCard == 2)
                    {
                        CardMatrix2[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP4.GetMaxVal().Item2);
                    }
                    else if (GiverOfCard == 3)
                    {
                        CardMatrix3[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP4.GetMaxVal().Item2);
                    }
                    else if (GiverOfCard == 1)
                    {
                        CardMatrix1[RecievedCard].UpdateSingleElement(GivenCardPos, AverageProbMatrixP4.GetMaxVal().Item2);
                    }
                }
            }
        }
        public (int, int) BlindSwap()
        {
            (int, int) CardSwap = (0, 0);
            List<Tuple<string, string>> KnownCards = new List<Tuple<string, string>>();
            if (Player == 2)
            { //Finds out if any of their own known cards are > 9
                foreach (var Cards in CardMatrix2)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                (int, string) BestScoreAndPos = (0, "");
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                if (BestScoreAndPos.Item1 > 9)
                {
                    CardSwap.Item1 = P2PosToNum(BestScoreAndPos.Item2);
                }
                int player = rng.Next(2, 5);
                int pos = rng.Next(1, 5);
                string stringPos = "";
                if (pos == 1)
                {
                    stringPos = "TopLeft";
                }
                else if (pos == 2)
                {
                    stringPos = "TopRight";
                }
                else if (pos == 3)
                {
                    stringPos = "BottomLeft";
                }
                else if (pos == 4)
                {
                    stringPos = "BottomRight";
                }
                if (player == 2)
                {
                    CardSwap.Item2 = P1PosToNum(stringPos);
                    if (CardSwap.Item1 == 0)
                    { //If own card wasn't great enough then swap two opponents cards
                        CardSwap.Item1 = rng.Next(8, 16);
                    }
                }
                else if (player == 3)
                {
                    CardSwap.Item2 = P3PosToNum(stringPos);
                    if (CardSwap.Item1 == 0)
                    {
                        CardSwap.Item1 = rng.Next(0, 4);
                    }
                }
                else if (player == 4)
                {
                    CardSwap.Item2 = P4PosToNum(stringPos);
                    if (CardSwap.Item1 == 0)
                    {
                        CardSwap.Item1 = rng.Next(8, 12);
                    }
                }
            }

            else if (Player == 3)
            {
                foreach (var Cards in CardMatrix3)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                (int, string) BestScoreAndPos = (0, "");
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                if (BestScoreAndPos.Item1 > 9)
                {
                    CardSwap.Item1 = P3PosToNum(BestScoreAndPos.Item2);
                }
                int player = rng.Next(1, 4);
                int pos = rng.Next(1, 5);
                string stringPos = "";
                if (pos == 1)
                {
                    stringPos = "TopLeft";
                }
                else if (pos == 2)
                {
                    stringPos = "TopRight";
                }
                else if (pos == 3)
                {
                    stringPos = "BottomLeft";
                }
                else if (pos == 4)
                {
                    stringPos = "BottomRight";
                }
                if (player == 1)
                {
                    CardSwap.Item2 = P1PosToNum(stringPos);
                    if (CardSwap.Item1 == 0)
                    {
                        CardSwap.Item1 = rng.Next(4, 8);
                    }
                }
                else if (player == 2)
                {
                    CardSwap.Item2 = P2PosToNum(stringPos);
                    if (CardSwap.Item1 == 0)
                    {
                        CardSwap.Item1 = rng.Next(12, 16);
                    }
                }
                else if (player == 3)
                {
                    CardSwap.Item2 = P4PosToNum(stringPos);
                    if (CardSwap.Item1 == 0)
                    {
                        CardSwap.Item1 = rng.Next(0, 8);
                    }
                }
            }
            else if (Player == 4)
            {
                foreach (var Cards in CardMatrix4)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                (int, string) BestScoreAndPos = (0, "");
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                if (BestScoreAndPos.Item1 > 9)
                {
                    CardSwap.Item1 = P4PosToNum(BestScoreAndPos.Item2);
                }
                int player = rng.Next(1, 4);
                int pos = rng.Next(1, 5);
                string stringPos = "";
                if (pos == 1)
                {
                    stringPos = "TopLeft";
                }
                else if (pos == 2)
                {
                    stringPos = "TopRight";
                }
                else if (pos == 3)
                {
                    stringPos = "BottomLeft";
                }
                else if (pos == 4)
                {
                    stringPos = "BottomRight";
                }
                if (player == 1)
                {
                    CardSwap.Item2 = P1PosToNum(stringPos);
                    if (CardSwap.Item1 == 0)
                    {
                        CardSwap.Item1 = rng.Next(4, 12);
                    }
                }
                else if (player == 2)
                {
                    CardSwap.Item2 = P2PosToNum(stringPos);
                    if (CardSwap.Item1 == 0)
                    {
                        CardSwap.Item1 = rng.Next(8, 12);
                    }
                }
                else if (player == 3)
                {
                    CardSwap.Item2 = P3PosToNum(stringPos);
                    if (CardSwap.Item1 == 0)
                    {
                        CardSwap.Item1 = rng.Next(0, 8);
                    }
                }
            }
            return CardSwap;
        }
        public (int, int) SeenSwap(List<PictureCard> BoardCards)
        {
            (int, int) CardSwap = (0, 0);
            List<Tuple<string, string>> KnownCards = new List<Tuple<string, string>>();
            string CardSeen1 = "";
            string CardSeen2 = "";
            Matrix NewFoundCard1 = new Matrix();
            NewFoundCard1.SetMatrix(0, 0, 0, 0);
            Matrix NewFoundCard2 = new Matrix();
            NewFoundCard2.SetMatrix(0, 0, 0, 0);
            int player = rng.Next(2, 5);
            int pos = rng.Next(1, 5);
            string stringPos = "";
            int BoardPos = 0;
            int SeenScore = 100;
            int OtherSwap = 0;
            string OtherSwapPos = "";
            if (Player == 2)
            { //Randomly chooses an unknown opponents card
                if (pos == 1)
                {
                    stringPos = "TopLeft";
                }
                else if (pos == 2)
                {
                    stringPos = "TopRight";
                }
                else if (pos == 3)
                {
                    stringPos = "BottomLeft";
                }
                else if (pos == 4)
                {
                    stringPos = "BottomRight";
                }
                if (player == 2)
                { //Updates matrix based off the information just gathered
                    BoardPos = P1PosToNum(stringPos);
                    SeenScore = BoardCards[BoardPos].GetCard().GetCardScore();
                    OtherSwap = rng.Next(8, 16);
                    NewFoundCard1.UpdateSingleElement(stringPos, 1);
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[BoardPos].GetCard().GetNum())]}{BoardCards[BoardPos].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[OtherSwap].GetCard().GetNum())]}{BoardCards[OtherSwap].GetCard().GetSuit()}";
                    CardMatrix1[CardSeen1] = NewFoundCard1;
                    CardMatrix2[CardSeen1] = NullMatrix;
                    CardMatrix3[CardSeen1] = NullMatrix;
                    CardMatrix4[CardSeen1] = NullMatrix;
                    CardsSeen++;
                    AverageProbMatrixP1.UpdateSingleElement(stringPos, 0);
                }
                else if (player == 3)
                {
                    BoardPos = P3PosToNum(stringPos);
                    SeenScore = BoardCards[BoardPos].GetCard().GetCardScore();
                    OtherSwap = rng.Next(0, 4);
                    NewFoundCard1.UpdateSingleElement(stringPos, 1);
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[BoardPos].GetCard().GetNum())]}{BoardCards[BoardPos].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[OtherSwap].GetCard().GetNum())]}{BoardCards[OtherSwap].GetCard().GetSuit()}";
                    CardMatrix3[CardSeen1] = NewFoundCard1;
                    CardMatrix2[CardSeen1] = NullMatrix;
                    CardMatrix1[CardSeen1] = NullMatrix;
                    CardMatrix4[CardSeen1] = NullMatrix;
                    CardsSeen++;
                    AverageProbMatrixP3.UpdateSingleElement(stringPos, 0);
                }
                else if (player == 4)
                {
                    BoardPos = P4PosToNum(stringPos);
                    SeenScore = BoardCards[BoardPos].GetCard().GetCardScore();
                    OtherSwap = rng.Next(8, 12);
                    NewFoundCard1.UpdateSingleElement(stringPos, 1);
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[BoardPos].GetCard().GetNum())]}{BoardCards[BoardPos].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[OtherSwap].GetCard().GetNum())]}{BoardCards[OtherSwap].GetCard().GetSuit()}";
                    CardMatrix4[CardSeen1] = NewFoundCard1;
                    CardMatrix2[CardSeen1] = NullMatrix;
                    CardMatrix3[CardSeen1] = NullMatrix;
                    CardMatrix1[CardSeen1] = NullMatrix;
                    CardsSeen++;
                    AverageProbMatrixP4.UpdateSingleElement(stringPos, 0);
                }
                CardSwap.Item1 = BoardPos;
                CardSwap.Item2 = OtherSwap;
                foreach (var Cards in CardMatrix2)
                { 
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                (int, string) BestScoreAndPos = (0, "");
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                if (SeenScore < BestScoreAndPos.Item1)
                { //If the card just seen has a lower(better) value then one of their own known cards
                    CardSwap = (BoardPos, P2PosToNum(BestScoreAndPos.Item2));
                }
                else
                { //Otherwise blind swap them updating the matrix with the new info from the other card
                    CardsSeen++;
                    OtherSwapPos = NumToPos(OtherSwap);
                    NewFoundCard2.UpdateSingleElement(OtherSwapPos, 1);
                    if (OtherSwap < 4)
                    {
                        CardMatrix1[CardSeen2] = NewFoundCard2;
                        CardMatrix2[CardSeen2] = NullMatrix;
                        CardMatrix3[CardSeen2] = NullMatrix;
                        CardMatrix4[CardSeen2] = NullMatrix;
                        AverageProbMatrixP1.UpdateSingleElement(OtherSwapPos, 0);
                    }
                    else if (OtherSwap < 12)
                    {
                        CardMatrix3[CardSeen2] = NewFoundCard2;
                        CardMatrix2[CardSeen2] = NullMatrix;
                        CardMatrix1[CardSeen2] = NullMatrix;
                        CardMatrix4[CardSeen2] = NullMatrix;
                        AverageProbMatrixP3.UpdateSingleElement(OtherSwapPos, 0);
                    }
                    else if (OtherSwap < 16)
                    {
                        CardMatrix4[CardSeen2] = NewFoundCard2;
                        CardMatrix2[CardSeen2] = NullMatrix;
                        CardMatrix3[CardSeen2] = NullMatrix;
                        CardMatrix1[CardSeen2] = NullMatrix;
                        AverageProbMatrixP4.UpdateSingleElement(OtherSwapPos, 0);
                    }
                }
                AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
            }
            else if (Player == 3)
            {
                if (pos == 1)
                {
                    stringPos = "TopLeft";
                }
                else if (pos == 2)
                {
                    stringPos = "TopRight";
                }
                else if (pos == 3)
                {
                    stringPos = "BottomLeft";
                }
                else if (pos == 4)
                {
                    stringPos = "BottomRight";
                }
                if (player == 2)
                {
                    BoardPos = P1PosToNum(stringPos);
                    SeenScore = BoardCards[BoardPos].GetCard().GetCardScore();
                    OtherSwap = rng.Next(4, 8);
                    NewFoundCard1.UpdateSingleElement(stringPos, 1);
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[BoardPos].GetCard().GetNum())]}{BoardCards[BoardPos].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[OtherSwap].GetCard().GetNum())]}{BoardCards[OtherSwap].GetCard().GetSuit()}";
                    CardMatrix1[CardSeen1] = NewFoundCard1;
                    CardMatrix2[CardSeen1] = NullMatrix;
                    CardMatrix3[CardSeen1] = NullMatrix;
                    CardMatrix4[CardSeen1] = NullMatrix;
                    CardsSeen++;
                    AverageProbMatrixP1.UpdateSingleElement(stringPos, 0);
                }
                else if (player == 3)
                {
                    BoardPos = P2PosToNum(stringPos);
                    SeenScore = BoardCards[BoardPos].GetCard().GetCardScore();
                    OtherSwap = rng.Next(12, 16);
                    NewFoundCard1.UpdateSingleElement(stringPos, 1);
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[BoardPos].GetCard().GetNum())]}{BoardCards[BoardPos].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[OtherSwap].GetCard().GetNum())]}{BoardCards[OtherSwap].GetCard().GetSuit()}";
                    CardMatrix2[CardSeen1] = NewFoundCard1;
                    CardMatrix4[CardSeen1] = NullMatrix;
                    CardMatrix3[CardSeen1] = NullMatrix;
                    CardMatrix1[CardSeen1] = NullMatrix;
                    CardsSeen++;
                    AverageProbMatrixP2.UpdateSingleElement(stringPos, 0);
                }
                else if (player == 4)
                {
                    BoardPos = P4PosToNum(stringPos);
                    SeenScore = BoardCards[BoardPos].GetCard().GetCardScore();
                    OtherSwap = rng.Next(0, 8);
                    NewFoundCard1.UpdateSingleElement(stringPos, 1);
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[BoardPos].GetCard().GetNum())]}{BoardCards[BoardPos].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[OtherSwap].GetCard().GetNum())]}{BoardCards[OtherSwap].GetCard().GetSuit()}";
                    CardMatrix4[CardSeen1] = NewFoundCard1;
                    CardMatrix2[CardSeen1] = NullMatrix;
                    CardMatrix3[CardSeen1] = NullMatrix;
                    CardMatrix1[CardSeen1] = NullMatrix;
                    CardsSeen++;
                    AverageProbMatrixP4.UpdateSingleElement(stringPos, 0);
                }
                CardSwap.Item1 = BoardPos;
                CardSwap.Item2 = OtherSwap;
                foreach (var Cards in CardMatrix3)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                (int, string) BestScoreAndPos = (0, "");
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                if (SeenScore < BestScoreAndPos.Item1)
                {
                    CardSwap = (BoardPos, P3PosToNum(BestScoreAndPos.Item2));
                }
                else
                {
                    CardsSeen++;
                    OtherSwapPos = NumToPos(OtherSwap);
                    NewFoundCard2.UpdateSingleElement(OtherSwapPos, 1);
                    if (OtherSwap < 4)
                    {
                        CardMatrix1[CardSeen2] = NewFoundCard2;
                        CardMatrix2[CardSeen2] = NullMatrix;
                        CardMatrix3[CardSeen2] = NullMatrix;
                        CardMatrix4[CardSeen2] = NullMatrix;
                        AverageProbMatrixP1.UpdateSingleElement(OtherSwapPos, 0);
                    }
                    else if (OtherSwap < 8)
                    {
                        CardMatrix2[CardSeen2] = NewFoundCard2;
                        CardMatrix1[CardSeen2] = NullMatrix;
                        CardMatrix3[CardSeen2] = NullMatrix;
                        CardMatrix4[CardSeen2] = NullMatrix;
                        AverageProbMatrixP2.UpdateSingleElement(OtherSwapPos, 0);
                    }
                    else if (OtherSwap < 16)
                    {
                        CardMatrix4[CardSeen2] = NewFoundCard2;
                        CardMatrix2[CardSeen2] = NullMatrix;
                        CardMatrix3[CardSeen2] = NullMatrix;
                        CardMatrix1[CardSeen2] = NullMatrix;
                        AverageProbMatrixP4.UpdateSingleElement(OtherSwapPos, 0);
                    }
                }
                AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
            }
            else if (Player == 4)
            {
                if (pos == 1)
                {
                    stringPos = "TopLeft";
                }
                else if (pos == 2)
                {
                    stringPos = "TopRight";
                }
                else if (pos == 3)
                {
                    stringPos = "BottomLeft";
                }
                else if (pos == 4)
                {
                    stringPos = "BottomRight";
                }
                if (player == 2)
                {
                    BoardPos = P1PosToNum(stringPos);
                    SeenScore = BoardCards[BoardPos].GetCard().GetCardScore();
                    OtherSwap = rng.Next(4, 12);
                    NewFoundCard1.UpdateSingleElement(stringPos, 1);
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[BoardPos].GetCard().GetNum())]}{BoardCards[BoardPos].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[OtherSwap].GetCard().GetNum())]}{BoardCards[OtherSwap].GetCard().GetSuit()}";
                    CardMatrix1[CardSeen1] = NewFoundCard1;
                    CardMatrix2[CardSeen1] = NullMatrix;
                    CardMatrix3[CardSeen1] = NullMatrix;
                    CardMatrix4[CardSeen1] = NullMatrix;
                    CardsSeen++;
                    AverageProbMatrixP1.UpdateSingleElement(stringPos, 0);
                }
                else if (player == 3)
                {
                    BoardPos = P2PosToNum(stringPos);
                    SeenScore = BoardCards[BoardPos].GetCard().GetCardScore();
                    OtherSwap = rng.Next(8, 12);
                    NewFoundCard1.UpdateSingleElement(stringPos, 1);
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[BoardPos].GetCard().GetNum())]}{BoardCards[BoardPos].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[OtherSwap].GetCard().GetNum())]}{BoardCards[OtherSwap].GetCard().GetSuit()}";
                    CardMatrix2[CardSeen1] = NewFoundCard1;
                    CardMatrix4[CardSeen1] = NullMatrix;
                    CardMatrix3[CardSeen1] = NullMatrix;
                    CardMatrix1[CardSeen1] = NullMatrix;
                    CardsSeen++;
                    AverageProbMatrixP2.UpdateSingleElement(stringPos, 0);
                }
                else if (player == 4)
                {
                    BoardPos = P3PosToNum(stringPos);
                    SeenScore = BoardCards[BoardPos].GetCard().GetCardScore();
                    OtherSwap = rng.Next(0, 8);
                    NewFoundCard1.UpdateSingleElement(stringPos, 1);
                    CardSeen1 = $"{CardDict[LetterToNum(BoardCards[BoardPos].GetCard().GetNum())]}{BoardCards[BoardPos].GetCard().GetSuit()}";
                    CardSeen2 = $"{CardDict[LetterToNum(BoardCards[OtherSwap].GetCard().GetNum())]}{BoardCards[OtherSwap].GetCard().GetSuit()}";
                    CardMatrix3[CardSeen1] = NewFoundCard1;
                    CardMatrix2[CardSeen1] = NullMatrix;
                    CardMatrix4[CardSeen1] = NullMatrix;
                    CardMatrix1[CardSeen1] = NullMatrix;
                    CardsSeen++;
                    AverageProbMatrixP3.UpdateSingleElement(stringPos, 0);
                }
                CardSwap.Item1 = BoardPos;
                CardSwap.Item2 = OtherSwap;
                foreach (var Cards in CardMatrix4)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int PreviousScore = 0;
                (int, string) BestScoreAndPos = (0, "");
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    if (Score > PreviousScore)
                    {
                        BestScoreAndPos = (Score, Known.Item2);
                        PreviousScore = Score;
                    }
                }
                if (SeenScore < BestScoreAndPos.Item1)
                {
                    CardSwap = (BoardPos, P4PosToNum(BestScoreAndPos.Item2));
                }
                else
                {
                    OtherSwapPos = NumToPos(OtherSwap);
                    NewFoundCard2.UpdateSingleElement(OtherSwapPos, 1);
                    if (OtherSwap < 4)
                    {
                        CardMatrix1[CardSeen2] = NewFoundCard2;
                        CardMatrix2[CardSeen2] = NullMatrix;
                        CardMatrix3[CardSeen2] = NullMatrix;
                        CardMatrix4[CardSeen2] = NullMatrix;
                        AverageProbMatrixP1.UpdateSingleElement(OtherSwapPos, 0);
                    }
                    else if (OtherSwap < 8)
                    {
                        CardMatrix2[CardSeen2] = NewFoundCard2;
                        CardMatrix4[CardSeen2] = NullMatrix;
                        CardMatrix3[CardSeen2] = NullMatrix;
                        CardMatrix1[CardSeen2] = NullMatrix;
                        AverageProbMatrixP2.UpdateSingleElement(OtherSwapPos, 0);
                    }
                    else if (OtherSwap < 12)
                    {
                        CardMatrix3[CardSeen2] = NewFoundCard2;
                        CardMatrix2[CardSeen2] = NullMatrix;
                        CardMatrix4[CardSeen2] = NullMatrix;
                        CardMatrix1[CardSeen2] = NullMatrix;
                        AverageProbMatrixP3.UpdateSingleElement(OtherSwapPos, 0);
                    }
                }
                AverageProbMatrixP1.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP2.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP3.UpdateAllElements("", 1f / (52 - CardsSeen));
                AverageProbMatrixP4.UpdateAllElements("", 1f / (52 - CardsSeen));
            }
            return CardSwap;
        }
        public bool CheckKnock()
        {
            List<Tuple<string, string>> KnownCards = new List<Tuple<string, string>>();
            if (Player == 2)
            { //Finds own known cards and works out total score of them
                foreach (var Cards in CardMatrix2)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int totalScore = 0;
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    totalScore += Score;
                }
                if (totalScore < 10 && AverageProbMatrixP2.GetMaxVal().Item2 == 0)
                { //If all their cards are known and the score is less then 10 then knock
                    return true;
                }
            }
            else if (Player == 3)
            {
                foreach (var Cards in CardMatrix3)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int totalScore = 0;
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    totalScore += Score;
                }
                if (totalScore < 10 && AverageProbMatrixP3.GetMaxVal().Item2 == 0)
                {
                    return true;
                }
            }
            else if (Player == 4)
            {
                foreach (var Cards in CardMatrix4)
                {
                    Tuple<List<string>, float> ValAndPos = Cards.Value.GetMaxVal();
                    Tuple<string, string> CardAndPos = new Tuple<string, string>(Cards.Key, ValAndPos.Item1[0]);
                    if (ValAndPos.Item2 == 1)
                    {
                        KnownCards.Add(CardAndPos);
                    }
                }
                int totalScore = 0;
                foreach (var Known in KnownCards)
                {
                    int Score = ToCardScore(Known.Item1.Last().ToString(), Known.Item1.Substring(0, Known.Item1.Length - 1));
                    totalScore += Score;
                }
                if (totalScore < 10 && AverageProbMatrixP4.GetMaxVal().Item2 == 0)
                {
                    return true;
                }
            }
            return false;
        }
        public string NumToPos(int Pos)
        {
            if (Pos == 0)
            {
                return "TopLeft";
            }
            else if (Pos == 1)
            {
                return "TopRight";
            }
            else if (Pos == 2)
            {
                return "BottomLeft";
            }
            else if (Pos == 3)
            {
                return "BottomRight";
            }
            else if (Pos == 5)
            {
                return "TopLeft";
            }
            else if (Pos == 7)
            {
                return "TopRight";
            }
            else if (Pos == 4)
            {
                return "BottomLeft";
            }
            else if (Pos == 6)
            {
                return "BottomRight";
            }
            else if (Pos == 10)
            {
                return "TopLeft";
            }
            else if (Pos == 11)
            {
                return "TopRight";
            }
            else if (Pos == 8)
            {
                return "BottomLeft";
            }
            else if (Pos == 9)
            {
                return "BottomRight";
            }
            else if (Pos == 12)
            {
                return "TopLeft";
            }
            else if (Pos == 14)
            {
                return "TopRight";
            }
            else if (Pos == 13)
            {
                return "BottomLeft";
            }
            else if (Pos == 15)
            {
                return "BottomRight";
            }
            return "";
        }
        public void UpdateMatrixDiscardPile(int Player, string card, string CardPos)
        {
            Matrix NewFoundCard = new Matrix();
            NewFoundCard.SetMatrix(0, 0, 0, 0);
            NewFoundCard.UpdateSingleElement(CardPos, 1);
            if (Player == 1)
            { //Card is known as discard pile is visible
                CardMatrix1[card] = NewFoundCard;
                AverageProbMatrixP1.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));
                CardMatrix2[card] = NullMatrix;
                CardMatrix3[card] = NullMatrix;
                CardMatrix4[card] = NullMatrix;
            }
            else if (Player == 2)
            {
                CardMatrix2[card] = NewFoundCard;
                AverageProbMatrixP2.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));
                CardMatrix1[card] = NullMatrix;
                CardMatrix3[card] = NullMatrix;
                CardMatrix4[card] = NullMatrix;
            }
            else if (Player == 3)
            {
                CardMatrix3[card] = NewFoundCard;
                AverageProbMatrixP3.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));
                CardMatrix1[card] = NullMatrix;
                CardMatrix2[card] = NullMatrix;
                CardMatrix4[card] = NullMatrix;
            }
            else if (Player == 4)
            {
                CardMatrix4[card] = NewFoundCard;
                AverageProbMatrixP4.UpdateAllElements(CardPos, 1f / (52 - CardsSeen));
                CardMatrix1[card] = NullMatrix;
                CardMatrix2[card] = NullMatrix;
                CardMatrix3[card] = NullMatrix;
            }
        }
    }
}
