using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pandemic
{
    public partial class Player4window : Form
    {
        public Player4window()
        {
            InitializeComponent();
        }

        private void Player4window_Load(object sender, EventArgs e)
        {
            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player4.Hand[0])];
            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player4.Hand[1])];
            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player4.Hand[2])];
            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player4.Hand[3])];
        }
    }
}
