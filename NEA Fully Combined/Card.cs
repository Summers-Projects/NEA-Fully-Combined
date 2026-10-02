using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA_Fully_Combined
{
    internal class Card
    {
        private string suit;
        private string num;
        private int position;
        private int CardScore;
        Dictionary<int, string> CardPowers = new Dictionary<int, string>
        {
            {1,null},{2,null},{3,null},{4,null},{5,null},{6,null},{7,"Look at one of your cards"},{8,"Look at one of your cards"},{9,"Look at opponents card"},{10,"Look at opponents card"},{11, "Blind swap any two cards of players"},{12, "Look at any two cards and swap them"}, {13, null}
        };
        string Power;
        public string GetPower()
        {
            return Power;
        }
        public void SetCard(string givenSuit, int givenNum)
        {
            Power = CardPowers[givenNum];

            suit = givenSuit;
            if (givenNum == 1) { num = "A"; }
            else if (givenNum < 11) { num = Convert.ToString(givenNum); }
            else if (givenNum == 11) { num = "J"; }
            else if (givenNum == 12) { num = "Q"; }
            else if (givenNum == 13) { num = "K"; }
            if (givenNum <= 10)
            {
                CardScore = givenNum;
            }
            else if (givenNum == 11 || givenNum == 12)
            {
                CardScore = 10;
            }
            else if (givenNum == 13 && (suit == "S" || suit == "C"))
            {
                CardScore = 10;
            }
            else
            {
                CardScore = -2;
            }
        }
        public int GetCardScore()
        {
            return CardScore;
        }
        public string GetSuit()
        {
            return suit;
        }
        public string GetNum()
        {
            return num;
        }
        public void SetPosition(int givenPosition)
        {
            position = givenPosition;
        }
        public int GetPosition()
        {
            return position;
        }
    }
}
