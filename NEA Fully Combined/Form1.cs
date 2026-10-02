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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BackColor = Color.Green;
            WindowState = FormWindowState.Maximized;
            Button Solitaire = new Button();
            Solitaire.Location = new Point(700, 200);
            Solitaire.Size = new Size(500, 500);
            Solitaire.BackColor = Color.Red;
            Solitaire.Click += new EventHandler(SolitaireBTN_Click);
            Solitaire.Text = "Golf Solitaire";
            Controls.Add(Solitaire);
            Button Multiplayer = new Button();
            Multiplayer.Location = new Point(200,200);
            Multiplayer.Size = new Size(500, 500);
            Multiplayer.BackColor = Color.Aqua;
            Multiplayer.Click += new EventHandler(MultiplayerBTN_Click);
            Multiplayer.Text = "Golf Multiplayer";
            Controls.Add(Multiplayer);
        }
        private void SolitaireBTN_Click(object sender, EventArgs e)
        { //Loads Solitaire form
            Solitaire solitaire = new Solitaire();
            solitaire.Show();
        }
        private void MultiplayerBTN_Click(object sender, EventArgs e)
        { //Loads Multiplayer form
            Multiplayer multiplayer = new Multiplayer();
            multiplayer.Show();
        }
    }
}
