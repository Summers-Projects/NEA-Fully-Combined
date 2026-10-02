using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_Fully_Combined
{
    internal class PictureCard
    {
        public PictureBox pictureBox = new PictureBox();
        private Card card = new Card();
        private int Player;
        private bool Exists = true;
        public void SetPicture(int x, int y, string CardNum, string CardSuit)
        {
            pictureBox.Location = new Point(x, y);
            pictureBox.Size = new Size(75, 100);
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.Image = Image.FromFile($"{CardNum}Of{CardSuit}.png");
        }
        public PictureBox GetPicture()
        {
            return pictureBox;
        }
        public void SetNullPic()
        {
            pictureBox.Image = Image.FromFile("CardBack.png");
        }
        public void SetPic(string CardNum, string CardSuit)
        {
            pictureBox.Image = Image.FromFile($"{CardNum}Of{CardSuit}.png");
        }
        public void SetCard(Card DeckCard)
        {
            card = DeckCard;
        }
        public Card GetCard()
        {
            return card;
        }
        public void SetPlayer(int playerNum)
        {
            Player = playerNum;
        }
        public int GetPlayer()
        {
            return Player;
        }
        public void SetExist(bool exist)
        { // When it doesn't exist it can't be seen on the board
            Exists = exist;
            if (Exists == false)
            {
                pictureBox.Hide();
            }
            else if (Exists == true)
            {
                pictureBox.Show();
            }
        }
        public bool GetExists()
        {
            return Exists;
        }
    }
}
