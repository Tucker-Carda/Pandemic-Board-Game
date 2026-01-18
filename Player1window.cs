using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup.Localizer;

namespace Pandemic
{
    public partial class Player1window : Form
    {
        public Player1window()
        {
            InitializeComponent();
        }

        public static int blackcount = 0;
        public static int bluecount = 0;
        public static int redcount = 0;
        public static int yellowcount = 0;


        private void Player1window_Load(object sender, EventArgs e)
        {
            ActAmount.Text = Variables.player1.Actions.ToString();
            Locations.Text = Variables.player1.Location;
            CurrentStations.Items.Clear();
            for (int i = 0; i < 12; i++)
            {
                if (PlayerDeck.Blackstation[i])
                {
                    CurrentStations.Items.Add(PlayerDeck.Black[i]);
                }
                if (PlayerDeck.Bluestation[i])
                {
                    CurrentStations.Items.Add(PlayerDeck.Blue[i]);
                }
                if (PlayerDeck.Redstation[i])
                {
                    CurrentStations.Items.Add(PlayerDeck.Red[i]);
                }
                if (PlayerDeck.Yellowstation[i])
                {
                    CurrentStations.Items.Add(PlayerDeck.Yellow[i]);
                }
            }
            Card1.Image = null;
            if (Variables.player1.Hand.Count >= 1)
            {
                Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[0])];
                if (Variables.player1.Hand.Count >= 2)
                {
                    Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                    if (Variables.player1.Hand.Count >= 3)
                    {
                        Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                        if (Variables.player1.Hand.Count >= 4)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            if (Variables.player1.Hand.Count() >= 5)
                            {
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                if (Variables.player1.Hand.Count() >= 6)
                                {
                                    Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                    if (Variables.player1.Hand.Count() == 7)
                                    {
                                        Card7.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void Actions_Enter(object sender, EventArgs e)
        {
            Actions.Items.Clear();
            Variables.player1.connected();
            //bool sure = false;

            //for (int i = 0; i < Variables.player1.Hand.Count(); i++)
            //{
            //    for (int j = 0; j < 5; j++)
            //    {
            //        if (Variables.player1.Hand[i] == PlayerDeck.Events[j])
            //        {
            //            sure = true;
            //            break;
            //        }
            //        else
            //        {
            //            break;
            //        }
            //    }
            //}
            //if (sure)
            //{
            //    Actions.Items.Add("Play Event Card");
            //}
            if (Variables.player1.Actions > 0 && Variables.player1turn)
            {
                Actions.Items.Add(Variables.Actions[0]);
                if (Variables.player1.Hand.Any())
                {
                    Actions.Items.Add(Variables.Actions[1]);
                }
                for (int i = 0; i < 12; i++)
                {
                    if (Variables.player1.Location == PlayerDeck.Black[i] && PlayerDeck.Blackstation[i])
                    {
                        for(int j = 0; j < 12; j++)
                        {
                            if (PlayerDeck.Blackstation[j] && Variables.player1.Location != PlayerDeck.Black[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Bluestation[j] && Variables.player1.Location != PlayerDeck.Blue[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Redstation[j] && Variables.player1.Location != PlayerDeck.Red[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Yellowstation[j] && Variables.player1.Location != PlayerDeck.Yellow[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                        }
                    }
                    if (Variables.player1.Location == PlayerDeck.Blue[i] && PlayerDeck.Bluestation[i])
                    {
                        for (int j = 0; j < 12; j++)
                        {
                            if (PlayerDeck.Blackstation[j] && Variables.player1.Location != PlayerDeck.Black[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Bluestation[j] && Variables.player1.Location != PlayerDeck.Blue[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Redstation[j] && Variables.player1.Location != PlayerDeck.Red[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Yellowstation[j] && Variables.player1.Location != PlayerDeck.Yellow[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                        }
                    }
                    if (Variables.player1.Location == PlayerDeck.Red[i] && PlayerDeck.Redstation[i])
                    {
                        for (int j = 0; j < 12; j++)
                        {
                            if (PlayerDeck.Blackstation[j] && Variables.player1.Location != PlayerDeck.Black[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Bluestation[j] && Variables.player1.Location != PlayerDeck.Blue[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Redstation[j] && Variables.player1.Location != PlayerDeck.Red[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Yellowstation[j] && Variables.player1.Location != PlayerDeck.Yellow[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                        }
                    }
                    if (Variables.player1.Location == PlayerDeck.Yellow[i] && PlayerDeck.Yellowstation[i])
                    {
                        for (int j = 0; j < 12; j++)
                        {
                            if (PlayerDeck.Blackstation[j] && Variables.player1.Location != PlayerDeck.Black[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Bluestation[j] && Variables.player1.Location != PlayerDeck.Blue[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Redstation[j] && Variables.player1.Location != PlayerDeck.Red[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                            if (PlayerDeck.Yellowstation[j] && Variables.player1.Location != PlayerDeck.Yellow[j])
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Shuttle Flight")]);
                            }
                        }
                    }
                }
                for (int i = 0; i < Variables.player1.Hand.Count(); i++)
                {
                    if (Variables.player1.Hand[i] == Variables.player1.Location)
                    {
                        Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Charter Flight")]);
                        for (int j = 0; j < 12; j++)
                        {
                            if (Variables.player1.Location == PlayerDeck.Black[j] && PlayerDeck.Blackstation[j] == false)
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Build Research Station")]);
                            }
                            if (Variables.player1.Location == PlayerDeck.Blue[j] && PlayerDeck.Bluestation[j] == false)
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Build Research Station")]);
                            }
                            if (Variables.player1.Location == PlayerDeck.Red[j] && PlayerDeck.Redstation[j] == false)
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Build Research Station")]);
                            }
                            if (Variables.player1.Location == PlayerDeck.Yellow[j] && PlayerDeck.Yellowstation[j] == false)
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Build Research Station")]);
                            }
                        }
                    }
                }
                for (int i = 0; i < 12; i++)
                {
                    if (Variables.player1.Location == PlayerDeck.Black[i] && PlayerDeck.Blackplaced[i][0] > 0 || Variables.player1.Location == PlayerDeck.Black[i] && PlayerDeck.Blackplaced[i][1] > 0 || Variables.player1.Location == PlayerDeck.Black[i] && PlayerDeck.Blackplaced[i][2] > 0 || Variables.player1.Location == PlayerDeck.Black[i] && PlayerDeck.Blackplaced[i][3] > 0)
                    {
                        Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Treat Disease")]);
                        break;
                    }
                    else if (Variables.player1.Location == PlayerDeck.Blue[i] && PlayerDeck.Blueplaced[i][0] > 0 || Variables.player1.Location == PlayerDeck.Blue[i] && PlayerDeck.Blueplaced[i][1] > 0 || Variables.player1.Location == PlayerDeck.Blue[i] && PlayerDeck.Blueplaced[i][2] > 0 || Variables.player1.Location == PlayerDeck.Blue[i] && PlayerDeck.Blueplaced[i][3] > 0)
                    {
                        Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Treat Disease")]);
                        break;
                    }
                    else if (Variables.player1.Location == PlayerDeck.Red[i] && PlayerDeck.Redplaced[i][0] > 0 || Variables.player1.Location == PlayerDeck.Red[i] && PlayerDeck.Redplaced[i][1] > 0 || Variables.player1.Location == PlayerDeck.Red[i] && PlayerDeck.Redplaced[i][2] > 0 || Variables.player1.Location == PlayerDeck.Red[i] && PlayerDeck.Redplaced[i][3] > 0)
                    {
                        Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Treat Disease")]);
                        break;
                    }
                    else if (Variables.player1.Location == PlayerDeck.Yellow[i] && PlayerDeck.Yellowplaced[i][0] > 0 || Variables.player1.Location == PlayerDeck.Yellow[i] && PlayerDeck.Yellowplaced[i][1] > 0 || Variables.player1.Location == PlayerDeck.Yellow[i] && PlayerDeck.Yellowplaced[i][2] > 0 || Variables.player1.Location == PlayerDeck.Yellow[i] && PlayerDeck.Yellowplaced[i][3] > 0)
                    {
                        Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Treat Disease")]);
                        break;
                    }
                }
                if (Variables.Players >= 2)
                {
                    if (Variables.player1.Location == Variables.player2.Location)
                    {
                        for (int i = 0; i < Variables.player1.Hand.Count(); i++)
                        {
                            if (Variables.player1.Hand[i] == Variables.player2.Location)
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Share Knowledge")]);
                            }
                        }
                        for (int i = 0; i < Variables.player2.Hand.Count(); i++)
                        {
                            if (Variables.player2.Hand[i] == Variables.player1.Location)
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Share Knowledge")]);
                            }

                        }
                    }
                    if (Variables.Players >= 3)
                    {
                        if (Variables.player1.Location == Variables.player3.Location)
                        {
                            Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Share Knowledge")]);
                        }
                        if (Variables.Players == 4)
                        {
                            if (Variables.player1.Location == Variables.player4.Location)
                            {
                                Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Share Knowledge")]);
                            }
                        }
                    }
                }

                blackcount = 0;
                bluecount = 0;
                redcount = 0;
                yellowcount = 0;

                for (int i = 0; i < Variables.player1.Hand.Count(); i++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        if (Variables.player1.Hand[i] == PlayerDeck.Black[j])
                        {
                            blackcount++;

                            if (blackcount >= 4 && Variables.player1.Role == "Scientist")
                            {
                                for (int k = 0; k < 12; k++)
                                {
                                    if (Variables.player1.Location == PlayerDeck.Black[k])
                                    {
                                        if (PlayerDeck.Blackstation[k])
                                        {
                                            Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Discover Cure")]);
                                        }
                                    }
                                }
                            }
                            if (blackcount >= 5)
                            {
                                for (int k = 0; k < 12; k++)
                                {
                                    if (Variables.player1.Location == PlayerDeck.Black[k])
                                    {
                                        if (PlayerDeck.Blackstation[k])
                                        {
                                            Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Discover Cure")]);
                                        }
                                    }
                                }
                            }


                        }
                        if (Variables.player1.Hand[i] == PlayerDeck.Blue[j])
                        {
                            bluecount++;
                            if (bluecount >= 4 && Variables.player1.Role == "Scientist")
                            {
                                for (int k = 0; k < 12; k++)
                                {
                                    if (Variables.player1.Location == PlayerDeck.Blue[k])
                                    {
                                        if (PlayerDeck.Bluestation[k])
                                        {
                                            Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Discover Cure")]);
                                        }
                                    }
                                }
                            }
                            if (bluecount >= 5)
                            {
                                for (int k = 0; k < 12; k++)
                                {
                                    if (Variables.player1.Location == PlayerDeck.Blue[k])
                                    {
                                        if (PlayerDeck.Bluestation[k])
                                        {
                                            Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Discover Cure")]);
                                        }
                                    }
                                }
                            }
                        }
                        if (Variables.player1.Hand[i] == PlayerDeck.Red[j])
                        {
                            redcount++;
                            if (redcount >= 4 && Variables.player1.Role == "Scientist")
                            {
                                for (int k = 0; k < 12; k++)
                                {
                                    if (Variables.player1.Location == PlayerDeck.Red[k])
                                    {
                                        if (PlayerDeck.Redstation[k])
                                        {
                                            Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Discover Cure")]);
                                        }
                                    }
                                }
                            }
                            if (redcount >= 5)
                            {
                                for (int k = 0; k < 12; k++)
                                {
                                    if (Variables.player1.Location == PlayerDeck.Red[k])
                                    {
                                        if (PlayerDeck.Redstation[k])
                                        {
                                            Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Discover Cure")]);
                                        }
                                    }
                                }
                            }
                        }
                        if (Variables.player1.Hand[i] == PlayerDeck.Yellow[j])
                        {
                            yellowcount++;
                            if (yellowcount >= 4 && Variables.player1.Role == "Scientist")
                            {
                                for (int k = 0; k < 12; k++)
                                {
                                    if (Variables.player1.Location == PlayerDeck.Yellow[k])
                                    {
                                        if (PlayerDeck.Yellowstation[k])
                                        {
                                            Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Discover Cure")]);
                                        }
                                    }
                                }
                            }
                            if (yellowcount >= 5)
                            {
                                for (int k = 0; k < 12; k++)
                                {
                                    if (Variables.player1.Location == PlayerDeck.Yellow[k])
                                    {
                                        if (PlayerDeck.Yellowstation[k])
                                        {
                                            Actions.Items.Add(Variables.Actions[Variables.Actions.IndexOf("Discover Cure")]);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void Doaction_Click(object sender, EventArgs e)
        {
            //if (Actions.Text == "Play Event Card")
            //{

            //}
            if (Variables.player1.Actions > 0)
            {
                if (Actions.Text == "Treat Disease")
                {
                    for (int i = 0; i < 12; i++)
                    {
                        if (Variables.player1.Location == PlayerDeck.Black[i])
                        {
                            if (Go.Text == "Black")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Blackcured)
                                {
                                    PlayerDeck.Blackcubes += PlayerDeck.Blackplaced[i][0];
                                    PlayerDeck.Blackplaced[i][0] = 0;
                                    break;
                                }
                                PlayerDeck.Blackplaced[i][0]--;
                                PlayerDeck.Blackcubes++;
                            }
                            else if (Go.Text == "Blue")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Blackcured)
                                {
                                    PlayerDeck.Bluecubes += PlayerDeck.Blackplaced[i][1];
                                    PlayerDeck.Blackplaced[i][1] = 0;
                                    break;
                                }
                                PlayerDeck.Blackplaced[i][1]--;
                                PlayerDeck.Bluecubes++;
                            }
                            else if (Go.Text == "Red")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Blackcured)
                                {
                                    PlayerDeck.Redcubes += PlayerDeck.Blackplaced[i][2];
                                    PlayerDeck.Blackplaced[i][2] = 0;
                                    break;
                                }
                                PlayerDeck.Blackplaced[i][2]--;
                                PlayerDeck.Redcubes++;
                            }
                            else if (Go.Text == "Yellow")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Blackcured)
                                {
                                    PlayerDeck.Yellowcubes += PlayerDeck.Blackplaced[i][3];
                                    PlayerDeck.Blackplaced[i][3] = 0;
                                    break;
                                }
                                PlayerDeck.Blackplaced[i][3]--;
                                PlayerDeck.Yellowcubes++;
                            }
                            Variables.player1.Actions--;
                            ActAmount.Text = Variables.player1.Actions.ToString();
                            break;
                        }
                        if (Variables.player1.Location == PlayerDeck.Blue[i])
                        {
                            if (Go.Text == "Black")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Bluecured)
                                {
                                    PlayerDeck.Blackcubes += PlayerDeck.Blueplaced[i][0];
                                    PlayerDeck.Blueplaced[i][0] = 0;
                                    break;
                                }
                                PlayerDeck.Blueplaced[i][0]--;
                                PlayerDeck.Blackcubes++;
                            }
                            else if (Go.Text == "Blue")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Bluecured)
                                {
                                    PlayerDeck.Bluecubes += PlayerDeck.Blueplaced[i][1];
                                    PlayerDeck.Blueplaced[i][1] = 0;
                                    break;
                                }
                                PlayerDeck.Blueplaced[i][1]--;
                                PlayerDeck.Bluecubes++;
                            }
                            else if (Go.Text == "Red")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Bluecured)
                                {
                                    PlayerDeck.Redcubes += PlayerDeck.Blueplaced[i][2];
                                    PlayerDeck.Blueplaced[i][2] = 0;
                                    break;
                                }
                                PlayerDeck.Blueplaced[i][2]--;
                                PlayerDeck.Redcubes++;
                            }
                            else if (Go.Text == "Yellow")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Bluecured)
                                {
                                    PlayerDeck.Yellowcubes += PlayerDeck.Blueplaced[i][3];
                                    PlayerDeck.Blueplaced[i][3] = 0;
                                    break;
                                }
                                PlayerDeck.Blueplaced[i][3]--;
                                PlayerDeck.Yellowcubes++;
                            }
                            Variables.player1.Actions--;
                            ActAmount.Text = Variables.player1.Actions.ToString();
                            break;
                        }
                        if (Variables.player1.Location == PlayerDeck.Red[i])
                        {
                            if (Go.Text == "Black")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Redcured)
                                {
                                    PlayerDeck.Blackcubes += PlayerDeck.Redplaced[i][0];
                                    PlayerDeck.Redplaced[i][0] = 0;
                                    break;
                                }
                                PlayerDeck.Redplaced[i][0]--;
                                PlayerDeck.Blackcubes++;
                            }
                            else if (Go.Text == "Blue")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Redcured)
                                {
                                    PlayerDeck.Bluecubes += PlayerDeck.Redplaced[i][1];
                                    PlayerDeck.Redplaced[i][1] = 0;
                                    break;
                                }
                                PlayerDeck.Redplaced[i][1]--;
                                PlayerDeck.Bluecubes++;
                            }
                            else if (Go.Text == "Red")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Redcured)
                                {
                                    PlayerDeck.Redcubes += PlayerDeck.Redplaced[i][2];
                                    PlayerDeck.Redplaced[i][2] = 0;
                                    break;
                                }
                                PlayerDeck.Redplaced[i][2]--;
                                PlayerDeck.Redcubes++;
                            }
                            else if (Go.Text == "Yellow")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Redcured)
                                {
                                    PlayerDeck.Yellowcubes += PlayerDeck.Redplaced[i][3];
                                    PlayerDeck.Redplaced[i][3] = 0;
                                    break;
                                }
                                PlayerDeck.Redplaced[i][3]--;
                                PlayerDeck.Yellowcubes++;
                            }
                            Variables.player1.Actions--;
                            ActAmount.Text = Variables.player1.Actions.ToString();
                            break;
                        }
                        if (Variables.player1.Location == PlayerDeck.Yellow[i])
                        {
                            if (Go.Text == "Black")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Yellowcured)
                                {
                                    PlayerDeck.Blackcubes += PlayerDeck.Yellowplaced[i][0];
                                    PlayerDeck.Yellowplaced[i][0] = 0;
                                    break;
                                }
                                PlayerDeck.Yellowplaced[i][0]--;
                                PlayerDeck.Blackcubes++;
                            }
                            else if (Go.Text == "Blue")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Yellowcured)
                                {
                                    PlayerDeck.Bluecubes += PlayerDeck.Yellowplaced[i][1];
                                    PlayerDeck.Yellowplaced[i][1] = 0;
                                    break;
                                }
                                PlayerDeck.Yellowplaced[i][1]--;
                                PlayerDeck.Bluecubes++;
                            }
                            else if (Go.Text == "Red")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Yellowcured)
                                {
                                    PlayerDeck.Redcubes += PlayerDeck.Yellowplaced[i][2];
                                    PlayerDeck.Yellowplaced[i][2] = 0;
                                    break;
                                }
                                PlayerDeck.Yellowplaced[i][2]--;
                                PlayerDeck.Redcubes++;
                            }
                            else if (Go.Text == "Yellow")
                            {
                                if (Variables.player1.Role == "Medic" || PlayerDeck.Yellowcured)
                                {
                                    PlayerDeck.Yellowcubes += PlayerDeck.Yellowplaced[i][3];
                                    PlayerDeck.Yellowplaced[i][3] = 0;
                                    break;
                                }
                                PlayerDeck.Yellowplaced[i][3]--;
                                PlayerDeck.Yellowcubes++;
                            }
                            Variables.player1.Actions--;
                            ActAmount.Text = Variables.player1.Actions.ToString();
                            break;
                        }
                    }
                }

                if (Actions.Text == "Share Knowledge")
                {
                    if (Go.Text == "Give")
                    {
                        Variables.player2.Hand.Add(Variables.player1.Hand[Variables.player1.Hand.IndexOf(Variables.player1.Location)]);
                        Variables.player1.Hand.Remove(Variables.player1.Hand[Variables.player1.Hand.IndexOf(Variables.player1.Location)]);
                        if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 0)
                        {
                            if (Variables.player1.Hand.Count == 7)
                            {
                                Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                                Card7.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 6)
                            {
                                Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 5)
                            {
                                Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 4)
                            {
                                Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 3)
                            {
                                Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 2)
                            {
                                Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                                Card2.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 1)
                            {
                                Card1.Image = null;
                            }
                        }
                        if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 1)
                        {
                            if (Variables.player1.Hand.Count == 7)
                            {
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                                Card7.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 6)
                            {
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 5)
                            {
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 4)
                            {
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 3)
                            {
                                Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                                Card3.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 2)
                            {
                                Card2.Image = null;
                            }
                        }
                        if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 2)
                        {
                            if (Variables.player1.Hand.Count == 7)
                            {
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                                Card7.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 6)
                            {
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 5)
                            {
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 4)
                            {
                                Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                                Card4.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 3)
                            {
                                Card3.Image = null;
                            }
                        }
                        if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 3)
                        {
                            if (Variables.player1.Hand.Count == 7)
                            {
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                                Card7.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 6)
                            {
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 5)
                            {
                                Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                                Card5.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 4)
                            {
                                Card4.Image = null;
                            }
                        }
                        if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 4)
                        {
                            if (Variables.player1.Hand.Count == 7)
                            {
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                                Card7.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 6)
                            {
                                Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                                Card6.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 5)
                            {
                                Card5.Image = null;
                            }
                        }
                        if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 5)
                        {
                            if (Variables.player1.Hand.Count == 7)
                            {
                                Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                                Card7.Image = null;
                            }
                            if (Variables.player1.Hand.Count == 6)
                            {
                                Card6.Image = null;
                            }
                        }
                        if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 6)
                        {
                            Card7.Image = null;
                        }
                    }
                    if (Go.Text == "Take")
                    {
                        Variables.player1.Hand.Add(Variables.player2.Hand[Variables.player2.Hand.IndexOf(Variables.player2.Location)]);
                        Variables.player2.Hand.Remove(Variables.player2.Hand[Variables.player2.Hand.IndexOf(Variables.player2.Location)]);
                        if (Variables.player1.Hand.Count == 1)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[0])];
                        }
                        if (Variables.player1.Hand.Count == 2)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                        }
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card7.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                        }
                        if (Variables.player1.Hand.Count == 8)
                        {
                            Variables.player1.Calldiscard(Variables.player1.Hand[7]);
                        }
                    }
                }

                if (Actions.Text == "Shuttle Flight" || Actions.Text == "Drive/Ferry")
                {
                    Variables.player1.Location = Go.Text;
                    Variables.player1.Actions--;
                    ActAmount.Text = Variables.player1.Actions.ToString();
                    Locations.Text = Variables.player1.Location;
                }

                if (Actions.Text == "Build Research Station")
                {
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 0)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 2)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 1)
                        {
                            Card1.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 1)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 2)
                        {
                            Card2.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 2)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card3.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 3)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card4.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 4)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card5.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 5)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card6.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 6)
                    {
                        Card7.Image = null;
                    }
                    Variables.player1.Hand.RemoveAt(Variables.player1.Hand.IndexOf(Variables.player1.Location));
                    for (int i = 0; i < 12; i++)
                    {
                        if (Variables.player1.Location == PlayerDeck.Black[i])
                        {
                            PlayerDeck.Blackstation[i] = true;
                            break;
                        }
                        if (Variables.player1.Location == PlayerDeck.Blue[i])
                        {
                            PlayerDeck.Bluestation[i] = true;
                            break;
                        }
                        if (Variables.player1.Location == PlayerDeck.Red[i])
                        {
                            PlayerDeck.Redstation[i] = true;
                            break;
                        }
                        if (Variables.player1.Location == PlayerDeck.Yellow[i])
                        {
                            PlayerDeck.Yellowstation[i] = true;
                            break;
                        }
                    }
                    Variables.player1.Actions--;
                    ActAmount.Text = Variables.player1.Actions.ToString();
                }

                if (Actions.Text == "Charter Flight")
                {
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 0)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 2)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 1)
                        {
                            Card1.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 1)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 2)
                        {
                            Card2.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 2)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card3.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 3)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card4.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 4)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card5.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 5)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card6.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Variables.player1.Location) == 6)
                    {
                        Card7.Image = null;
                    }
                    Variables.player1.Hand.RemoveAt(Variables.player1.Hand.IndexOf(Variables.player1.Location));
                    Variables.player1.Location = Go.Text;
                    Variables.player1.Actions--;
                    ActAmount.Text = Variables.player1.Actions.ToString();
                    Locations.Text = Variables.player1.Location;
                }

                if (Actions.Text == "Direct Flight")
                {
                    if (Variables.player1.Hand.IndexOf(Go.Text) == 0)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 2)
                        {
                            Card1.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[1])];
                            Card2.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 1)
                        {
                            Card1.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Go.Text) == 1)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card2.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[2])];
                            Card3.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 2)
                        {
                            Card2.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Go.Text) == 2)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card3.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[3])];
                            Card4.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 3)
                        {
                            Card3.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Go.Text) == 3)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card4.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[4])];
                            Card5.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 4)
                        {
                            Card4.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Go.Text) == 4)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card5.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[5])];
                            Card6.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 5)
                        {
                            Card5.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Go.Text) == 5)
                    {
                        if (Variables.player1.Hand.Count == 7)
                        {
                            Card6.Image = Deck.Images[Deck.Images.IndexOfKey(Variables.player1.Hand[6])];
                            Card7.Image = null;
                        }
                        if (Variables.player1.Hand.Count == 6)
                        {
                            Card6.Image = null;
                        }
                    }
                    if (Variables.player1.Hand.IndexOf(Go.Text) == 6)
                    {
                        Card7.Image = null;
                    }
                    Variables.player1.Hand.RemoveAt(Variables.player1.Hand.IndexOf(Go.Text));
                    Variables.player1.Location = Go.Text;
                    Variables.player1.Actions--;
                    ActAmount.Text = Variables.player1.Actions.ToString();
                    Locations.Text = Variables.player1.Location;
                }
                if (Actions.Text == "Discover Cure")
                {
                    List<string> templist = new List<string>();
                    templist.AddRange(Variables.player1.Hand);
                    if (Go.Text == "Black")
                    {
                        blackcount = 0;
                        for (int i = 0; i < Variables.player1.Hand.Count; i++)
                        {
                            for (int j = 0; j < 12; j++)
                            {
                                if (Variables.player1.Hand[i] == PlayerDeck.Black[j])
                                {
                                    if (blackcount == 5)
                                    {
                                        break;
                                    }
                                    blackcount++;
                                    templist.RemoveAt(i);
                                }
                            }
                        }
                        PlayerDeck.Blackcured = true;
                        Game.Blackcure.Visible = true;
                    }
                    if (Go.Text == "Blue")
                    {
                        bluecount = 0;
                        for (int i = 0; i < Variables.player1.Hand.Count; i++)
                        {
                            for (int j = 0; j < 12; j++)
                            {
                                if (Variables.player1.Hand[i] == PlayerDeck.Blue[j])
                                {
                                    if (bluecount == 5)
                                    {
                                        break;
                                    }
                                    bluecount++;
                                    templist.RemoveAt(i);
                                }
                            }
                        }
                        PlayerDeck.Bluecured = true;
                        Game.Bluecure.Visible = true;
                    }
                    if (Go.Text == "Red")
                    {
                        redcount = 0;
                        for (int i = 0; i < Variables.player1.Hand.Count; i++)
                        {
                            for (int j = 0; j < 12; j++)
                            {
                                if (Variables.player1.Hand[i] == PlayerDeck.Red[j])
                                {
                                    if (redcount == 5)
                                    {
                                        break;
                                    }
                                    redcount++;
                                    templist.RemoveAt(i);
                                }
                            }
                        }
                        PlayerDeck.Redcured = true;
                        Game.Redcure.Visible = true;
                    }
                    if (Go.Text == "Yellow")
                    {
                        yellowcount = 0;
                        for (int i = 0; i < Variables.player1.Hand.Count; i++)
                        {
                            for (int j = 0; j < 12; j++)
                            {
                                if (Variables.player1.Hand[i] == PlayerDeck.Yellow[j])
                                {
                                    if (yellowcount == 5)
                                    {
                                        break;
                                    }
                                    yellowcount++;
                                    templist.RemoveAt(i);
                                }
                            }
                        }
                        PlayerDeck.Yellowcured = true;
                        Game.Yellowcure.Visible = true;
                    }
                    if (PlayerDeck.Blackcured && PlayerDeck.Bluecured && PlayerDeck.Redcured && PlayerDeck.Yellowcured)
                    {
                        MessageBox.Show("You Have Cured All 4 Diseases Without Losing You WIN!!!");
                        Variables.pandemic.Close();
                    }
                    Variables.player1.Hand.Clear();
                    Variables.player1.Hand.AddRange(templist);
                }
            }
            if (Variables.player1.Actions == 0)
            {
                Variables.player1.Endturn();
            }
            Actions.Items.Clear();
            Go.Items.Clear();
        }

        private void Go_Enter(object sender, EventArgs e)
        {
            Go.Items.Clear();
            if (Actions.Text == "Drive/Ferry")
            {
                Variables.player1.connected();
                for (int i = 0; i < Variables.player1.Connected.Length; i++)
                {
                    if (Variables.player1.Connected[i] == null)
                    {
                        break;
                    }
                    Go.Items.Add(Variables.player1.Connected[i]);
                }
            }
            if (Actions.Text == "Shuttle Flight")
            {
                for (int i = 0; i < 12; i++)
                {
                    if (PlayerDeck.Blackstation[i] && Variables.player1.Location != PlayerDeck.Black[i])
                    {
                        Go.Items.Add(PlayerDeck.Black[i]);
                    }
                    if (PlayerDeck.Bluestation[i] && Variables.player1.Location != PlayerDeck.Blue[i])
                    {
                        Go.Items.Add(PlayerDeck.Blue[i]);
                    }
                    if (PlayerDeck.Redstation[i] && Variables.player1.Location != PlayerDeck.Red[i])
                    {
                        Go.Items.Add(PlayerDeck.Red[i]);
                    }
                    if (PlayerDeck.Yellowstation[i] && Variables.player1.Location != PlayerDeck.Yellow[i])
                    {
                        Go.Items.Add(PlayerDeck.Yellow[i]);
                    }
                }
            }
            if (Actions.Text == "Direct Flight")
            {
                //bool[] makesure = new bool[Variables.player1.Hand.Count()];
                for (int i = 0; i < Variables.player1.Hand.Count(); i++)
                {
                    //for (int j = 0; j < 5; j++)
                    //{
                    //    if (Variables.player1.Hand[i] == PlayerDeck.Events[j])
                    //    {
                    //        makesure[i] = false;
                    //        break;
                    //    }
                    //    else
                    //    {
                    //        makesure[i] = true;
                    //    }
                    //}
                    //if (makesure[i])
                    //{
                    //    if (Variables.player1.Hand[i] == null || Variables.player1.Location == Variables.player1.Hand[i])
                    //    {
                    //        break;
                    //    }
                    //    Go.Items.Add(Variables.player1.Hand[i]);
                    //}
                    if (Variables.player1.Location != Variables.player1.Hand[i])
                    {
                        Go.Items.Add(Variables.player1.Hand[i]);
                    }
                }
            }
            //if (Actions.Text == "Play Event Card")
            //{
            //    bool[] makesure = new bool[Variables.player1.Hand.Count()];
            //    for (int i = 0; i < Variables.player1.Hand.Count(); i++)
            //    {
            //        for (int j = 0; j < 5; j++)
            //        {
            //            if (Variables.player1.Hand[i] == PlayerDeck.Events[j])
            //            {
            //                makesure[i] = true;
            //                break;
            //            }
            //            else
            //            {
            //                makesure[i] = false; ;
            //            }
            //        }
            //        if (makesure[i])
            //        {
            //            if (Variables.player1.Hand[i] == null)
            //            {
            //                break;
            //            }
            //            Go.Items.Add(Variables.player1.Hand[i]);
            //        }
            //    }
            //}

            if (Actions.Text == "Charter Flight")
            {
                for (int i = 0; i < 12; i++)
                {
                    if (Variables.player1.Location != PlayerDeck.Black[i])
                    {
                        Go.Items.Add(PlayerDeck.Black[i]);
                    }
                    if (Variables.player1.Location != PlayerDeck.Blue[i])
                    {
                        Go.Items.Add(PlayerDeck.Blue[i]);
                    }
                    if (Variables.player1.Location != PlayerDeck.Red[i])
                    {
                        Go.Items.Add(PlayerDeck.Red[i]);
                    }
                    if (Variables.player1.Location != PlayerDeck.Yellow[i])
                    {
                        Go.Items.Add(PlayerDeck.Yellow[i]);
                    }
                }
            }
            if (Actions.Text == "Treat Disease")
            {
                for (int j = 0; j < 12; j++)
                {
                    if (Variables.player1.Location == PlayerDeck.Black[j])
                    {
                        if (PlayerDeck.Blackplaced[j][0] > 0)
                        {
                            Go.Items.Add("Black");
                            break;
                        }
                        if (PlayerDeck.Blackplaced[j][1] > 0)
                        {
                            Go.Items.Add("Blue");
                            break;
                        }
                        if (PlayerDeck.Blackplaced[j][2] > 0)
                        {
                            Go.Items.Add("Red");
                            break;
                        }
                        if (PlayerDeck.Blackplaced[j][3] > 0)
                        {
                            Go.Items.Add("Yellow");
                            break;
                        }
                    }
                    if (Variables.player1.Location == PlayerDeck.Blue[j])
                    {
                        if (PlayerDeck.Blueplaced[j][0] > 0)
                        {
                            Go.Items.Add("Black");
                            break;
                        }
                        if (PlayerDeck.Blueplaced[j][1] > 0)
                        {
                            Go.Items.Add("Blue");
                            break;
                        }
                        if (PlayerDeck.Blueplaced[j][2] > 0)
                        {
                            Go.Items.Add("Red");
                            break;
                        }
                        if (PlayerDeck.Blueplaced[j][3] > 0)
                        {
                            Go.Items.Add("Yellow");
                            break;
                        }
                    }
                    if (Variables.player1.Location == PlayerDeck.Red[j])
                    {
                        if (PlayerDeck.Blueplaced[j][0] > 0)
                        {
                            Go.Items.Add("Black");
                            break;
                        }
                        if (PlayerDeck.Blueplaced[j][1] > 0)
                        {
                            Go.Items.Add("Blue");
                            break;
                        }
                        if (PlayerDeck.Blueplaced[j][2] > 0)
                        {
                            Go.Items.Add("Red");
                            break;
                        }
                        if (PlayerDeck.Blueplaced[j][3] > 0)
                        {
                            Go.Items.Add("Yellow");
                            break;
                        }
                    }
                    if (Variables.player1.Location == PlayerDeck.Yellow[j])
                    {
                        if (PlayerDeck.Yellowplaced[j][0] > 0)
                        {
                            Go.Items.Add("Black");
                            break;
                        }
                        if (PlayerDeck.Yellowplaced[j][1] > 0)
                        {
                            Go.Items.Add("Blue");
                            break;
                        }
                        if (PlayerDeck.Yellowplaced[j][2] > 0)
                        {
                            Go.Items.Add("Red");
                            break;
                        }
                        if (PlayerDeck.Yellowplaced[j][3] > 0)
                        {
                            Go.Items.Add("Yellow");
                            break;
                        }
                    }
                }
            }

            if (Actions.Text == "Build Research Station")
            {
                Go.Items.Add(Variables.player1.Location);
            }

            if (Actions.Text == "Share Knowledge")
            {
                for (int i = 0; i < Variables.player1.Hand.Count; i++)
                {
                    if (Variables.player1.Location == Variables.player1.Hand[i])
                    {
                        Go.Items.Add("Give");
                    }
                    if (Variables.player1.Location == Variables.player2.Hand[i])
                    {
                        Go.Items.Add("Take");
                    }
                }
            }
            if (Actions.Text == "Discover Cure")
            {
                if (Variables.player1.Role == "Scientist" && blackcount >= 4)
                {
                    Go.Items.Add("Black");
                }
                else if (blackcount > 4)
                {
                    Go.Items.Add("Black");
                }
                if (Variables.player1.Role == "Scientist" && bluecount >= 4)
                {
                    Go.Items.Add("Blue");
                }
                else if (bluecount > 4)
                {
                    Go.Items.Add("Blue");
                }
                if (Variables.player1.Role == "Scientist" && redcount >= 4)
                {
                    Go.Items.Add("Red");
                }
                else if (redcount > 4)
                {
                    Go.Items.Add("Red");
                }
                if (Variables.player1.Role == "Scientist" && yellowcount >= 4)
                {
                    Go.Items.Add("Yellow");
                }
                else if (yellowcount > 4)
                {
                    Go.Items.Add("Yellow");
                }
            }
        }
    }
}
