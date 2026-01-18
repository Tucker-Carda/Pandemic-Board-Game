using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Pandemic
{
    public partial class Game : Form
    {
        public Game()
        {
            InitializeComponent();
        }


        public static List<string> playerdeckmatch = new List<string>();
        public static Player1window player1win = new Player1window();
        public static Player2window player2win = new Player2window();
        Player3window player3win = new Player3window();
        Player4window player4win = new Player4window();

        public static bool player1winopen = false;
        public static bool player2winopen = false;
        public static bool player3winopen = false;
        public static bool player4winopen = false;

        public static List<string> temp = new List<string>();

        private void Game_Load(object sender, EventArgs e)
        {
            List<string> pile1 = new List<string>();
            List<string> pile2 = new List<string>();
            List<string> pile3 = new List<string>();
            List<string> pile4 = new List<string>();
            List<string> pile5 = new List<string>();
            List<string> pile6 = new List<string>();
            string[] handtemp = new string[6];
            Variables.playerdeck.AddRange(PlayerDeck.Black);
            Variables.playerdeck.AddRange(PlayerDeck.Blue);
            Variables.playerdeck.AddRange(PlayerDeck.Red);
            Variables.playerdeck.AddRange(PlayerDeck.Yellow);
            Variables.infection.AddRange(Variables.playerdeck);
            //Variables.playerdeck.AddRange(PlayerDeck.Events);

            var rand = new Random();

            List<string> playerdeckhand = new List<string>();
            playerdeckhand.AddRange(Variables.playerdeck.OrderBy(item => rand.Next()));


            Random playerhand = new Random();
            if (Variables.Players == 2)
            {
                for (int i = 0; i < 4; i++)
                {
                    int hand;
                    hand = playerhand.Next(0, 48 - i);
                    Variables.player1.Hand.Add(playerdeckhand[hand]);
                    playerdeckhand.RemoveAt(hand);
                }
                for (int i = 4; i < 8; i++)
                {
                    int hand;
                    hand = playerhand.Next(0, 48 - i);
                    Variables.player2.Hand.Add(playerdeckhand[hand]);
                    playerdeckhand.RemoveAt(hand);
                }
                if (Variables.Epidemics == 4)
                {
                    //Break the playerdeckhand into 4 piles add 1 epidemic to each pile, shuffle them then add them back together
                    for (int i = 0; i < 10; i++)
                    {
                        pile1.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        pile2.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        pile3.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        pile4.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }

                    //Add the epidemics
                    pile1.Add("Epidemic");
                    pile2.Add("Epidemic");
                    pile3.Add("Epidemic");
                    pile4.Add("Epidemic");

                    // Shuffling The piles
                    List<string> temp = new List<string>();
                    temp.AddRange(pile1.OrderBy(item => rand.Next()));
                    pile1.Clear();
                    pile1.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile2.OrderBy(item => rand.Next()));
                    pile2.Clear();
                    pile2.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile3.OrderBy(item => rand.Next()));
                    pile3.Clear();
                    pile3.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile4.OrderBy(item => rand.Next()));
                    pile4.Clear();
                    pile4.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();

                    // add decks back together
                    playerdeckhand.AddRange(pile1);
                    playerdeckhand.AddRange(pile2);
                    playerdeckhand.AddRange(pile3);
                    playerdeckhand.AddRange(pile4);

                    Player3showhide.Visible = false;
                    Player4showhide.Visible = false;
                    Playgame();

                }
                if (Variables.Epidemics == 5)
                {
                    for (int i = 0; i < 12; i++)
                    {
                        pile1.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                        pile2.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                        pile3.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                        pile4.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                        pile5.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    pile1.Add("Epidemic");
                    pile2.Add("Epidemic");
                    pile3.Add("Epidemic");
                    pile4.Add("Epidemic");
                    pile5.Add("Epidemic");

                    List<string> temp = new List<string>();
                    temp.AddRange(pile1.OrderBy(item => rand.Next()));
                    pile1.Clear();
                    pile1.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile2.OrderBy(item => rand.Next()));
                    pile2.Clear();
                    pile2.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile3.OrderBy(item => rand.Next()));
                    pile3.Clear();
                    pile3.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile4.OrderBy(item => rand.Next()));
                    pile4.Clear();
                    pile4.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile5.OrderBy(item => rand.Next()));
                    pile5.Clear();
                    pile5.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();

                    playerdeckhand.AddRange(pile1);
                    playerdeckhand.AddRange(pile2);
                    playerdeckhand.AddRange(pile3);
                    playerdeckhand.AddRange(pile4);
                    playerdeckhand.AddRange(pile5);

                    player1win.Show();
                    player2win.Show();
                }
                if (Variables.Epidemics == 6)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        pile1.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    for (int i = 0; i < 8; i++)
                    {
                        pile2.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    for (int i = 0; i < 8; i++)
                    {
                        pile3.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    for (int i = 0; i < 7; i++)
                    {
                        pile4.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    for (int i = 0; i < 7; i++)
                    {
                        pile5.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    for (int i = 0; i < 7; i++)
                    {
                        pile6.Add(playerdeckhand[0]);
                        playerdeckhand.Remove(playerdeckhand[0]);
                    }
                    pile1.Add("Epidemic");
                    pile2.Add("Epidemic");
                    pile3.Add("Epidemic");
                    pile4.Add("Epidemic");
                    pile5.Add("Epidemic");
                    pile6.Add("Epidemic");

                    List<string> temp = new List<string>();
                    temp.AddRange(pile1.OrderBy(item => rand.Next()));
                    pile1.Clear();
                    pile1.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile2.OrderBy(item => rand.Next()));
                    pile2.Clear();
                    pile2.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile3.OrderBy(item => rand.Next()));
                    pile3.Clear();
                    pile3.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile4.OrderBy(item => rand.Next()));
                    pile4.Clear();
                    pile4.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile5.OrderBy(item => rand.Next()));
                    pile5.Clear();
                    pile5.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();
                    temp.AddRange(pile6.OrderBy(item => rand.Next()));
                    pile6.Clear();
                    pile6.AddRange(temp.OrderBy(item => rand.Next()));
                    temp.Clear();

                    playerdeckhand.AddRange(pile1);
                    playerdeckhand.AddRange(pile2);
                    playerdeckhand.AddRange(pile3);
                    playerdeckhand.AddRange(pile4);
                    playerdeckhand.AddRange(pile5);
                    playerdeckhand.AddRange(pile6);

                    player1win.Show();
                    player2win.Show();
                }
            }
            if (Variables.Players == 3)
            {
                for (int i = 0; i < 3; i++)
                {
                    int hand;
                    hand = playerhand.Next(0, 53 - i);
                    handtemp[i] = playerdeckhand[hand];
                    Variables.playerdeck.RemoveAt(hand);
                }
                for (int i = 3; i < 6; i++)
                {
                    int hand;
                    hand = playerhand.Next(0, 53 - i);
                    handtemp[i - 3] = playerdeckhand[hand];
                    Variables.playerdeck.RemoveAt(hand);
                }
                for (int i = 6; i < 9; i++)
                {
                    int hand;
                    hand = playerhand.Next(0, 53 - i);
                    handtemp[i - 6] = playerdeckhand[hand];
                    Variables.playerdeck.RemoveAt(hand);
                }
            }
            if (Variables.Players == 4)
            {
                for (int i = 0; i < 2; i++)
                {
                    int hand;
                    hand = playerhand.Next(0, 53 - i);
                    handtemp[i] = playerdeckhand[hand];
                    Variables.playerdeck.RemoveAt(hand);
                }
                for (int i = 2; i < 4; i++)
                {
                    int hand;
                    hand = playerhand.Next(0, 53 - i);
                    handtemp[i - 2] = playerdeckhand[hand];
                    Variables.playerdeck.RemoveAt(hand);
                }
                for (int i = 4; i < 6; i++)
                {
                    int hand;
                    hand = playerhand.Next(0, 53 - i);
                    handtemp[i - 4] = playerdeckhand[hand];
                    Variables.playerdeck.RemoveAt(hand);
                }
                for (int i = 6; i < 8; i++)
                {
                    int hand;
                    hand = playerhand.Next(0, 53 - i);
                    handtemp[i - 6] = playerdeckhand[hand];
                    Variables.playerdeck.RemoveAt(hand);
                }
            }
        }

        private void Playgame()
        {
            Random rand = new Random();
            for (int i = 0; i < rand.Next(1, 20); i++)
            {
                temp.AddRange(Variables.infection.OrderBy(item => rand.Next()));
                Variables.infection.Clear();
                Variables.infection.AddRange(temp.OrderBy(item => rand.Next()));
                temp.Clear();
            }
            for (int i = 0; i < 9; i++)
            {
                temp.Add(Variables.infection[i]);
                Variables.infectiondiscard.Add(Variables.infection[i]);
                Variables.infection.Remove(Variables.infection[i]);
            }
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    if (temp[i] == PlayerDeck.Black[j])
                    {
                        if (i < 3)
                        {
                            PlayerDeck.Blackplaced[j][0] = 3;
                            PlayerDeck.Blackcubes -= 3;
                        }
                        else if (i < 6)
                        {
                            PlayerDeck.Blackplaced[j][0] = 2;
                            PlayerDeck.Blackcubes -= 2;
                        }
                        else
                        {
                            PlayerDeck.Blackplaced[j][0] = 1;
                            PlayerDeck.Blackcubes -= 1;
                        }
                    }
                    if (temp[i] == PlayerDeck.Blue[j])
                    {
                        if (i < 3)
                        {
                            PlayerDeck.Blueplaced[j][1] = 3;
                            PlayerDeck.Bluecubes -= 3;
                        }
                        else if (i < 6)
                        {
                            PlayerDeck.Blueplaced[j][1] = 2;
                            PlayerDeck.Bluecubes -= 2;
                        }
                        else
                        {
                            PlayerDeck.Blueplaced[j][1] = 1;
                            PlayerDeck.Bluecubes -= 1;
                        }
                    }
                    if (temp[i] == PlayerDeck.Red[j])
                    {
                        if (i < 3)
                        {
                            PlayerDeck.Redplaced[j][2] = 3;
                            PlayerDeck.Redcubes -= 3;
                        }
                        else if (i < 6)
                        {
                            PlayerDeck.Redplaced[j][2] = 2;
                            PlayerDeck.Redcubes -= 2;
                        }
                        else
                        {
                            PlayerDeck.Redplaced[j][2] = 1;
                            PlayerDeck.Redcubes -= 1;
                        }
                    }
                    if (temp[i] == PlayerDeck.Yellow[j])
                    {
                        if (i < 3)
                        {
                            PlayerDeck.Yellowplaced[j][3] = 3;
                            PlayerDeck.Yellowcubes -= 3;
                        }
                        else if (i < 6)
                        {
                            PlayerDeck.Yellowplaced[j][3] = 2;
                            PlayerDeck.Yellowcubes -= 2;
                        }
                        else
                        {
                            PlayerDeck.Yellowplaced[j][3] = 1;
                            PlayerDeck.Yellowcubes -= 1;
                        }
                    }
                }
            }

            temp.Clear();

            bool player1highest = false;
            bool player2highest = false;
            int highestcard = 0;

            if (Variables.Players == 2)
            {
                int highest = 0;
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        if (Variables.player1.Hand[i] == PlayerDeck.Black[j])
                        {
                            if (highest < PlayerDeck.Blackpop[j])
                            {
                                highest = PlayerDeck.Blackpop[j];
                                player1highest = true;
                                highestcard = i;
                            }
                        }
                        if (Variables.player1.Hand[i] == PlayerDeck.Blue[j])
                        {
                            if (highest < PlayerDeck.Bluepop[j])
                            {
                                highest = PlayerDeck.Bluepop[j];
                                player1highest = true;
                                highestcard = i;
                            }
                        }
                        if (Variables.player1.Hand[i] == PlayerDeck.Red[j])
                        {
                            if (highest < PlayerDeck.Redpop[j])
                            {
                                highest = PlayerDeck.Redpop[j];
                                player1highest = true;
                                highestcard = i;
                            }
                        }
                        if (Variables.player1.Hand[i] == PlayerDeck.Yellow[j])
                        {
                            if (highest < PlayerDeck.Yellowpop[j])
                            {
                                highest = PlayerDeck.Yellowpop[j];
                                player1highest = true;
                                highestcard = i;
                            }
                        }
                        if (Variables.player2.Hand[i] == PlayerDeck.Black[j])
                        {
                            if (highest < PlayerDeck.Blackpop[j])
                            {
                                highest = PlayerDeck.Blackpop[j];
                                player2highest = true;
                                highestcard = i;
                            }
                        }
                        if (Variables.player2.Hand[i] == PlayerDeck.Blue[j])
                        {
                            if (highest < PlayerDeck.Bluepop[j])
                            {
                                highest = PlayerDeck.Bluepop[j];
                                player2highest = true;
                                highestcard = i;
                            }
                        }
                        if (Variables.player2.Hand[i] == PlayerDeck.Red[j])
                        {
                            if (highest < PlayerDeck.Redpop[j])
                            {
                                highest = PlayerDeck.Redpop[j];
                                player2highest = true;
                                highestcard = i;
                            }
                        }
                        if (Variables.player2.Hand[i] == PlayerDeck.Yellow[j])
                        {
                            if (highest < PlayerDeck.Yellowpop[j])
                            {
                                highest = PlayerDeck.Yellowpop[j];
                                player2highest = true;
                                highestcard = i;
                            }
                        }
                    }
                }
                if (player1highest)
                {
                    MessageBox.Show("Player 1 starts with the highest population at: " + highest + "with card : " + Variables.player1.Hand[highestcard]);
                    Variables.player1turn = true;
                    Variables.player1.Actions = 4;
                }
                else if (player2highest)
                {
                    MessageBox.Show("Player 2 starts with the highest population at: " + highest + "with card : " + Variables.player2.Hand[highestcard]);
                    Variables.player2turn = true;
                    Variables.player2.Actions = 4;
                }
            }


        }

        private void Quit_Click(object sender, EventArgs e)
        {
            Variables.pandemic.Close();
        }

        private void Player1showhide_Click(object sender, EventArgs e)
        {
            if (player1winopen)
            {
                player1win.Close();
                player1winopen = false;
            }
            else
            {
                player1win.Show();
                player1winopen = true;
            }
        }

        private void Player2showhide_Click(object sender, EventArgs e)
        {
            if (player2winopen)
            {
                player2win.Close();
                player2winopen = false;
            }
            else
            {
                player2win.Show();
                player2winopen = true;
            }
        }

        private void Player3showhide_Click(object sender, EventArgs e)
        {
            if (player3winopen)
            {
                player3win.Hide();
                player3winopen = false;
            }
            else
            {
                player3win.Show();
                player3winopen = true;
            }

        }

        private void Player4showhide_Click(object sender, EventArgs e)
        {
            if (player4winopen)
            {
                player4win.Hide();
                player4winopen = false;
            }
            else
            {
                player4win.Show();
                player4winopen = true;
            }
        }

        public static void Epidemic(int[] check)
        {
            if (check[0] == 1 && check[1] != 2)
            {
                for (int i = 0; i < 12; i++)
                {
                    if (Variables.infection.Last() == PlayerDeck.Black[i])
                    {
                        if (PlayerDeck.Blackplaced[i][0] > 0)
                        {
                            PlayerDeck.Blackchecked[i] = true;
                            Outbreak("Black",GetConnectedCities(PlayerDeck.Black[i]));
                        }
                        PlayerDeck.Blackplaced[i][0] += 3;
                    }
                    if (Variables.infection.Last() == PlayerDeck.Blue[i])
                    {
                        if (PlayerDeck.Blueplaced[i][1] > 0)
                        {
                            PlayerDeck.Bluechecked[i] = true;
                            Outbreak("Blue", GetConnectedCities(PlayerDeck.Blue[i]));
                        }
                        PlayerDeck.Blackplaced[i][0] += 3;
                    }
                    if (Variables.infection.Last() == PlayerDeck.Red[i])
                    {
                        if (PlayerDeck.Redplaced[i][1] > 0)
                        {
                            PlayerDeck.Redchecked[i] = true;
                            Outbreak("Red", GetConnectedCities(PlayerDeck.Red[i]));
                        }
                        PlayerDeck.Blackplaced[i][0] += 3;
                    }
                    if (Variables.infection.Last() == PlayerDeck.Yellow[i])
                    {
                        if (PlayerDeck.Yellowplaced[i][1] > 0)
                        {
                            PlayerDeck.Yellowchecked[i] = true;
                            Outbreak("Yellow", GetConnectedCities(PlayerDeck.Yellow[i]));
                        }
                        PlayerDeck.Blackplaced[i][0] += 3;
                    }
                }
            }
            if (check[1] == 2 && check[0] != 1)
            {
                for (int i = 0; i < 12; i++)
                {
                    if (Variables.infection.Last() == PlayerDeck.Black[i])
                    {
                        if (PlayerDeck.Blackplaced[i][0] > 0)
                        {
                            PlayerDeck.Blackchecked[i] = true;
                            Outbreak("Black", GetConnectedCities(PlayerDeck.Black[i]));
                        }
                        PlayerDeck.Blackplaced[i][0] += 3;
                    }
                    if (Variables.infection.Last() == PlayerDeck.Blue[i])
                    {
                        if (PlayerDeck.Blueplaced[i][1] > 0)
                        {
                            PlayerDeck.Bluechecked[i] = true;
                            Outbreak("Blue", GetConnectedCities(PlayerDeck.Blue[i]));
                        }
                        PlayerDeck.Blackplaced[i][0] += 3;
                    }
                    if (Variables.infection.Last() == PlayerDeck.Red[i])
                    {
                        if (PlayerDeck.Redplaced[i][1] > 0)
                        {
                            PlayerDeck.Redchecked[i] = true;
                            Outbreak("Red", GetConnectedCities(PlayerDeck.Red[i]));
                        }
                        PlayerDeck.Blackplaced[i][0] += 3;
                    }
                    if (Variables.infection.Last() == PlayerDeck.Yellow[i])
                    {
                        if (PlayerDeck.Yellowplaced[i][1] > 0)
                        {
                            PlayerDeck.Yellowchecked[i] = true;
                            Outbreak("Yellow", GetConnectedCities(PlayerDeck.Yellow[i]));
                        }
                        PlayerDeck.Blackplaced[i][0] += 3;
                    }
                }
            }
            else if (check[0] == 1 && check[1] == 2)
            {
                check[0] = 0;
                Epidemic(check);
                Variables.infectiondiscard.Add(Variables.infection.Last());
                Variables.infection.Remove(Variables.infection.Last());
                Random rands = new Random();
                temp.Clear();
                for (int i = 0; i < rands.Next(1, 20); i++)
                {
                    temp.AddRange(Variables.infectiondiscard.OrderBy(item => rands.Next()));
                    Variables.infectiondiscard.Clear();
                    Variables.infectiondiscard.AddRange(temp.OrderBy(item => rands.Next()));
                    temp.Clear();
                }
                for (int i = 0; i < Variables.infectiondiscard.Count(); i++)
                {
                    Variables.infection.Prepend(Variables.infectiondiscard[i]);
                }
                Variables.infectiondiscard.Clear();
                Infect();
                Epidemic(check);
                Variables.infectiondiscard.Prepend(Variables.infection.Last());
                Variables.infection.Remove(Variables.infection.Last());
                Variables.infection.Prepend(Variables.infectiondiscard[0]);
                Infect();
                return;
            }
            Variables.infectiondiscard.Add(Variables.infection.Last());
            Variables.infection.Remove(Variables.infection.Last());
            Random rand = new Random();
            temp.Clear();
            for (int i = 0; i < rand.Next(1, 20); i++)
            {
                temp.AddRange(Variables.infectiondiscard.OrderBy(item => rand.Next()));
                Variables.infectiondiscard.Clear();
                Variables.infectiondiscard.AddRange(temp.OrderBy(item => rand.Next()));
                temp.Clear();
            }
            for (int i = 0; i < Variables.infectiondiscard.Count(); i++)
            {
                Variables.infection.Prepend(Variables.infectiondiscard[i]);
            }
            Infect();
            return;
        }

        public static void Infect()
        {
            for (int j = 0; j < Variables.InfectionRate; j++)
            {
                for (int i = 0; i < 12; i++)
                {
                    if (Variables.infection.First() == PlayerDeck.Black[i])
                    {
                        if (PlayerDeck.Blackplaced[i][0] == 3)
                        {
                            PlayerDeck.Blackchecked[i] = true;
                            Outbreak("Black", GetConnectedCities(PlayerDeck.Black[i]));
                            break;
                        }
                        if (PlayerDeck.Blackcubes == 0)
                        {
                            MessageBox.Show("There are no more black cubes to place you LOSE!!");
                        }
                        PlayerDeck.Blackplaced[i][0]++;
                        PlayerDeck.Blackcubes--;
                        break;
                    }
                    if (Variables.infection.First() == PlayerDeck.Blue[i])
                    {
                        if (PlayerDeck.Blueplaced[i][1] == 3)
                        {
                            PlayerDeck.Bluechecked[i] = true;
                            Outbreak("Blue", GetConnectedCities(PlayerDeck.Blue[i]));
                            break;
                        }
                        if (PlayerDeck.Bluecubes == 0)
                        {
                            MessageBox.Show("There are no more blue cubes to place you LOSE!!");
                        }
                        PlayerDeck.Blueplaced[i][1]++;
                        PlayerDeck.Bluecubes--;
                        break;
                    }
                    if (Variables.infection.First() == PlayerDeck.Red[i])
                    {
                        if (PlayerDeck.Redplaced[i][0] == 3)
                        {
                            PlayerDeck.Redchecked[i] = true;
                            Outbreak("Red", GetConnectedCities(PlayerDeck.Red[i]));
                            break;
                        }
                        if (PlayerDeck.Redcubes == 0)
                        {
                            MessageBox.Show("There are no more red cubes to place you LOSE!!");
                        }
                        PlayerDeck.Redplaced[i][2]++;
                        PlayerDeck.Redcubes--;
                        break;
                    }
                    if (Variables.infection.First() == PlayerDeck.Yellow[i])
                    {
                        if (PlayerDeck.Yellowplaced[i][3] == 3)
                        {
                            PlayerDeck.Yellowchecked[i] = true;
                            Outbreak("Yellow", GetConnectedCities(PlayerDeck.Yellow[i]));
                            break;
                        }
                        if (PlayerDeck.Yellowcubes == 0)
                        {
                            MessageBox.Show("There are no more yellow cubes to place you LOSE!!");
                        }
                        PlayerDeck.Yellowplaced[i][3]++;
                        PlayerDeck.Yellowcubes--;
                        break;
                    }
                }
                Variables.infectiondiscard.Add(Variables.infection.First());
                Variables.infection.Remove(Variables.infection.First());
            }
            Clearchecked();
        }

        private static void Outbreak(string color, List<string> connected)
        {
            Variables.Outbreaks++;
            if (Variables.Outbreaks >= 8)
            {
                MessageBox.Show("There were 8 Outbreaks you LOSE!!");
                Variables.pandemic.Close();
            }
            for (int j = 0; j < connected.Count; j++)
            {
                for (int k = 0; k < 12; k++)
                {
                    if (color == "Black")
                    {
                        if (connected[j] == PlayerDeck.Black[k])
                        {
                            if (PlayerDeck.Blackplaced[k][0] == 3 && PlayerDeck.Blackchecked[k] == false)
                            {
                                PlayerDeck.Blackchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Black[k]));
                                break;
                            }
                            if (PlayerDeck.Blackcubes == 0)
                            {
                                MessageBox.Show("There are no more black cubes to place you LOSE!!");
                            }
                            PlayerDeck.Blackplaced[k][0]++;
                            PlayerDeck.Blackcubes--;
                        }
                        if (connected[j] == PlayerDeck.Blue[k])
                        {
                            if (PlayerDeck.Blueplaced[k][0] == 3 && PlayerDeck.Bluechecked[k] == false)
                            {
                                PlayerDeck.Bluechecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Blue[k]));
                            }
                            if (PlayerDeck.Blackcubes == 0)
                            {
                                MessageBox.Show("There are no more black cubes to place you LOSE!!");
                            }
                            PlayerDeck.Blueplaced[j][0]++;
                            PlayerDeck.Blackcubes--;
                        }
                        if (connected[j] == PlayerDeck.Red[k])
                        {
                            if (PlayerDeck.Redplaced[k][0] == 3 && PlayerDeck.Redchecked[k] == false)
                            {
                                PlayerDeck.Redchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Red[k]));
                            }
                            if (PlayerDeck.Blackcubes == 0)
                            {
                                MessageBox.Show("There are no more black cubes to place you LOSE!!");
                            }
                            PlayerDeck.Redplaced[k][0]++;
                            PlayerDeck.Blackcubes--;
                        }
                        if (connected[j] == PlayerDeck.Yellow[k])
                        {
                            if (PlayerDeck.Yellowplaced[k][0] == 3 && PlayerDeck.Yellowchecked[k] == false)
                            {
                                PlayerDeck.Yellowchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Yellow[k]));
                            }
                            if (PlayerDeck.Blackcubes == 0)
                            {
                                MessageBox.Show("There are no more black cubes to place you LOSE!!");
                            }
                            PlayerDeck.Yellowplaced[k][0]++;
                            PlayerDeck.Blackcubes--;
                        }
                    }
                    if (color == "Blue")
                    {
                        if (connected[j] == PlayerDeck.Black[k])
                        {
                            if (PlayerDeck.Blackplaced[k][1] == 3 && PlayerDeck.Blackchecked[k] == false)
                            {
                                PlayerDeck.Blackchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Black[k]));
                            }
                            if (PlayerDeck.Blackcubes == 0)
                            {
                                MessageBox.Show("There are no more black cubes to place you LOSE!!");
                            }
                            PlayerDeck.Blackplaced[k][1]++;
                            PlayerDeck.Bluecubes--;
                        }
                        if (connected[j] == PlayerDeck.Blue[k])
                        {
                            if (PlayerDeck.Blueplaced[k][1] == 3 && PlayerDeck.Bluechecked[k] == false)
                            {
                                PlayerDeck.Bluechecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Blue[k]));
                            }
                            if (PlayerDeck.Blackcubes == 0)
                            {
                                MessageBox.Show("There are no more black cubes to place you LOSE!!");
                            }
                            PlayerDeck.Blueplaced[j][1]++;
                            PlayerDeck.Bluecubes--;
                        }
                        if (connected[j] == PlayerDeck.Red[k])
                        {
                            if (PlayerDeck.Redplaced[k][1] == 3 && PlayerDeck.Redchecked[k] == false)
                            {
                                PlayerDeck.Redchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Red[k]));
                            }
                            PlayerDeck.Redplaced[k][1]++;
                            PlayerDeck.Bluecubes--;
                        }
                        if (connected[j] == PlayerDeck.Yellow[k])
                        {
                            if (PlayerDeck.Yellowplaced[k][1] == 3 && PlayerDeck.Yellowchecked[k] == false)
                            {
                                PlayerDeck.Yellowchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Yellow[k]));
                            }
                            PlayerDeck.Yellowplaced[k][1]++;
                            PlayerDeck.Bluecubes--;
                        }
                    }
                    if (color == "Red")
                    {
                        if (connected[j] == PlayerDeck.Black[k])
                        {
                            if (PlayerDeck.Blackplaced[k][2] == 3 && PlayerDeck.Blackchecked[k] == false)
                            {
                                PlayerDeck.Blackchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Black[k]));
                            }
                            PlayerDeck.Blackplaced[k][2]++;
                            PlayerDeck.Redcubes--;
                        }
                        if (connected[j] == PlayerDeck.Blue[k])
                        {
                            if (PlayerDeck.Blueplaced[k][2] == 3 && PlayerDeck.Bluechecked[k] == false)
                            {
                                PlayerDeck.Bluechecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Blue[k]));
                            }
                            PlayerDeck.Blueplaced[j][2]++;
                            PlayerDeck.Redcubes--;
                        }
                        if (connected[j] == PlayerDeck.Red[k])
                        {
                            if (PlayerDeck.Redplaced[k][2] == 3 && PlayerDeck.Redchecked[k] == false)
                            {
                                PlayerDeck.Redchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Red[k]));
                            }
                            PlayerDeck.Redplaced[k][2]++;
                            PlayerDeck.Redcubes--;
                        }
                        if (connected[j] == PlayerDeck.Yellow[k])
                        {
                            if (PlayerDeck.Yellowplaced[k][2] == 3 && PlayerDeck.Yellowchecked[k] == false)
                            {
                                PlayerDeck.Yellowchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Yellow[k]));
                            }
                            PlayerDeck.Yellowplaced[k][2]++;
                            PlayerDeck.Redcubes--;
                        }
                    }
                    if (color == "Yellow")
                    {
                        if (connected[j] == PlayerDeck.Black[k])
                        {
                            if (PlayerDeck.Blackplaced[k][3] == 3 && PlayerDeck.Blackchecked[k] == false)
                            {
                                PlayerDeck.Blackchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Black[k]));
                            }
                            PlayerDeck.Blackplaced[k][3]++;
                            PlayerDeck.Yellowcubes--;
                        }
                        if (connected[j] == PlayerDeck.Blue[k])
                        {
                            if (PlayerDeck.Blueplaced[k][3] == 3 && PlayerDeck.Bluechecked[k] == false)
                            {
                                PlayerDeck.Bluechecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Blue[k]));
                            }
                            PlayerDeck.Blueplaced[j][3]++;
                            PlayerDeck.Yellowcubes--;
                        }
                        if (connected[j] == PlayerDeck.Red[k])
                        {
                            if (PlayerDeck.Redplaced[k][3] == 3 && PlayerDeck.Redchecked[k] == false)
                            {
                                PlayerDeck.Redchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Red[k]));
                            }
                            PlayerDeck.Redplaced[k][3]++;
                            PlayerDeck.Yellowcubes--;
                        }
                        if (connected[j] == PlayerDeck.Yellow[k])
                        {
                            if (PlayerDeck.Yellowplaced[k][3] == 3 && PlayerDeck.Yellowchecked[k] == false)
                            {
                                PlayerDeck.Yellowchecked[k] = true;
                                Outbreak(color, GetConnectedCities(PlayerDeck.Yellow[k]));
                            }
                            PlayerDeck.Yellowplaced[k][3]++;
                            PlayerDeck.Yellowcubes--;
                        }
                    }
                }
            }
            return;
        }

        private static void Clearchecked()
        {
            for (int i = 0; i < 12; i++)
            {
                if (PlayerDeck.Blackchecked[i])
                {
                    PlayerDeck.Blackchecked[i] = false;
                }
                if (PlayerDeck.Bluechecked[i])
                {
                    PlayerDeck.Bluechecked[i] = false;
                }
                if (PlayerDeck.Redchecked[i])
                {
                    PlayerDeck.Redchecked[i] = false;
                }
                if (PlayerDeck.Yellowchecked[i])
                {
                    PlayerDeck.Yellowchecked[i] = false;
                }
            }
            return;
        }

        public static List<string> GetConnectedCities(string location)
        {
            List<string> connectedCities = new List<string>();

            for (int i = 0; i < 12; i++)
            {
                if (location == PlayerDeck.Red[i])
                {
                    for (int j = 0; j < PlayerDeck.RedConnect[i].Count; j++)
                    {
                        connectedCities.Add(PlayerDeck.RedConnect[i][j]);
                    }
                }
                if (location == PlayerDeck.Blue[i])
                {
                    for (int j = 0; j < PlayerDeck.BlueConnect[i].Count; j++)
                    {
                        connectedCities.Add(PlayerDeck.BlueConnect[i][j]);
                    }
                }
                if (location == PlayerDeck.Black[i])
                {
                    for (int j = 0; j < PlayerDeck.BlackConnect[i].Count; j++)
                    {
                        connectedCities.Add(PlayerDeck.BlackConnect[i][j]);
                    }
                }
                if (location == PlayerDeck.Yellow[i])
                {
                    for (int j = 0; j < PlayerDeck.YellowConnect[i].Count; j++)
                    {
                        connectedCities.Add(PlayerDeck.YellowConnect[i][j]);
                    }
                }
            }

            return connectedCities;
        }
        private void Cubes_Click(object sender, EventArgs e)
        {
            if (Cubecount.Visible == false)
            {
                Cubecount.Columns.Clear();
                for (int i = 0; i < 4; i++)
                {
                    DataGridViewTextBoxColumn c1 = new DataGridViewTextBoxColumn();
                    c1.HeaderText = Variables.names[i];
                    Cubecount.Columns.Add(c1);
                }
                Cubecount.Rows.Add(PlayerDeck.Blackcubes, PlayerDeck.Bluecubes, PlayerDeck.Redcubes, PlayerDeck.Yellowcubes);
                for (int i = 0; i < 12; i++)
                {
                    Cubecount.Rows.Add(PlayerDeck.Black[i] + ": " + PlayerDeck.Blackplaced[i][0] + " Blue: " + PlayerDeck.Blackplaced[i][1] + " Red: " + PlayerDeck.Blackplaced[i][2] + " Yellow: " + PlayerDeck.Blackplaced[i][3], PlayerDeck.Blue[i] + ": " + PlayerDeck.Blueplaced[i][1] + " Black: " + PlayerDeck.Blueplaced[i][0] + " Red: " + PlayerDeck.Blueplaced[i][2] + " Yellow: " + PlayerDeck.Blueplaced[i][3], PlayerDeck.Red[i] + ": " + PlayerDeck.Redplaced[i][2] + " Blue: " + PlayerDeck.Redplaced[i][1] + " Black: " + PlayerDeck.Redplaced[i][0] + " Yellow: " + PlayerDeck.Redplaced[i][3], PlayerDeck.Yellow[i] + ": " + PlayerDeck.Yellowplaced[i][3] + " Blue: " + PlayerDeck.Yellowplaced[i][1] + " Red: " + PlayerDeck.Yellowplaced[i][2] + " Black: " + PlayerDeck.Yellowplaced[i][0]);
                }
                Cubecount.AutoSize = true;
                Cubecount.Visible = true;
            }
            else
            {
                Cubecount.Visible = false;
            }

        }
    }
}
