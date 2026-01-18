using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace Pandemic
{
    public class Player2
    {
        public string Name;
        public string Role;
        public List<string> Hand = new List<string>();
        public string Location = "Atlanta";
        public string[] Connected = new string[6];
        public int Actions = 0;
        public string[] temphand = new string[2];
        public string[] Contingency = new string[1];

        public Player2(string name, string role)
        {
            this.Name = name;
            this.Role = role;
        }

        public void connected()
        {
            // Based on the location find the connected cities

            for (int i = 0; i < 12; i++)
            {
                if (this.Location == PlayerDeck.Red[i])
                {
                    for (int j = 0; j < PlayerDeck.RedConnect[i].Count; j++)
                    {
                        Connected[j] = PlayerDeck.RedConnect[i][j].ToString();
                    }
                }
                if (this.Location == PlayerDeck.Blue[i])
                {
                    for (int j = 0; j < PlayerDeck.BlueConnect[i].Count; j++)
                    {
                        Connected[j] = PlayerDeck.BlueConnect[i][j].ToString();
                    }
                }
                if (this.Location == PlayerDeck.Black[i])
                {
                    for (int j = 0; j < PlayerDeck.BlackConnect[i].Count; j++)
                    {
                        Connected[j] = PlayerDeck.BlackConnect[i][j].ToString();
                    }
                }
                if (this.Location == PlayerDeck.Yellow[i])
                {
                    for (int j = 0; j < PlayerDeck.YellowConnect[i].Count; j++)
                    {
                        Connected[j] = PlayerDeck.YellowConnect[i][j].ToString();
                    }
                }
            }
        }

        public void Calldiscard(string card1)
        {
            MessageBox.Show("You have more then 7 Cards", "Please remove 1 card... Just a Placeholder");
        }
        public void Calldiscard(string card1, string card2)
        {
            MessageBox.Show("You have more then 7 Cards", "Please remove 2 card... Just a Placeholder");
        }

        public void Endturn()
        {
            Variables.player1turn = true;
            Variables.player2turn = false;
            int[] check = new int[2];

            if (Variables.playerdeck.Count() < 2)
            {
                MessageBox.Show("There is not enough cards to draw you LOSE!!");
                Variables.pandemic.Close();
            }    

            if (Variables.player2.Hand.Count() == 7)
            {
                if (Variables.playerdeck[0] == "Epidemic")
                {
                    check[0] = 1;
                    Variables.player2.temphand[0] = Variables.playerdeck[1];
                    Calldiscard(Variables.player2.temphand[0]);
                }
                else if (Variables.playerdeck[1] == "Epidemic")
                {
                    Variables.player2.temphand[0] = Variables.playerdeck[0];
                    check[1] = 2;
                    Calldiscard(Variables.player2.temphand[0]);
                }
                else if (Variables.playerdeck[0] == "Epidemic" && Variables.playerdeck[1] == "Epidemic")
                {
                    check[0] = 1;
                    check[1] = 2;
                }
                else
                {
                    Variables.player2.temphand[0] = Variables.playerdeck[0];
                    Variables.player2.temphand[1] = Variables.playerdeck[1];
                    Calldiscard(Variables.player2.temphand[0]);
                    Calldiscard(Variables.player2.temphand[1]);
                }
            }
            else if (Variables.player2.Hand.Count() == 6)
            {
                if (Variables.playerdeck[0] == "Epidemic")
                {
                    check[0] = 1;
                    Variables.player2.Hand.Add(Variables.playerdeck[1]);
                }
                else if (Variables.playerdeck[1] == "Epidemic")
                {
                    check[1] = 2;
                    Variables.player2.Hand.Add(Variables.playerdeck[0]);
                }
                else if (Variables.playerdeck[0] == "Epidemic" && Variables.playerdeck[1] == "Epidemic")
                {
                    check[0] = 1;
                    check[1] = 2;
                }
                else
                {
                    Variables.player2.temphand[0] = Variables.playerdeck[0];
                    Variables.player2.Hand.Add(Variables.playerdeck[1]);
                    Calldiscard(Variables.player2.temphand[0]);
                }
            }
            else
            {
                if (Variables.playerdeck[0] == "Epidemic" && Variables.playerdeck[1] != "Epidemic")
                {
                    check[0] = 1;
                    Variables.player2.Hand.Add(Variables.playerdeck[1]);
                }
                else if (Variables.playerdeck[0] != "Epidemic" && Variables.playerdeck[1] == "Epidemic")
                {
                    Variables.player2.Hand.Add(Variables.playerdeck[0]);
                    check[1] = 2;
                }
                else if (Variables.playerdeck[0] == "Epidemic" && Variables.playerdeck[1] == "Epidemic")
                {
                    check[0] = 1;
                    check[1] = 2;
                }
                else
                {
                    Variables.player2.Hand.Add(Variables.playerdeck[0]);
                    Variables.player2.Hand.Add(Variables.playerdeck[1]);
                }
            }
            Variables.playerdeck.RemoveRange(0, 2);

            if (check[0] == 1 && check[1] != 2)
            {
                MessageBox.Show("EPIDEMIC");
                if (Variables.TotalEpidemics >= 6)
                {
                    Variables.Epidemics--;
                    if (Variables.Epidemics <= 3)
                    {
                        if (Variables.Epidemics <= 1)
                        {
                            if (Variables.Epidemics == 0)
                            {
                                Game.Epidemic(check);
                            }
                            Variables.InfectionRate++;
                        }
                        Variables.InfectionRate++;
                    }
                }
                else if (Variables.TotalEpidemics == 5)
                {
                    Variables.Epidemics--;
                    if (Variables.Epidemics <= 2)
                    {
                        if (Variables.Epidemics == 1)
                        {
                            Variables.InfectionRate++;
                        }
                        Variables.InfectionRate++;
                    }
                }
                else if (Variables.TotalEpidemics == 4)
                {
                    Variables.Epidemics--;
                    if (Variables.Epidemics == 1)
                    {
                        Variables.InfectionRate++;
                    }
                }
                Game.Epidemic(check);
            }
            else if (check[1] == 2 && check[0] != 1)
            {
                MessageBox.Show("EPIDEMIC");
                if (Variables.TotalEpidemics >= 6)
                {
                    Variables.Epidemics--;
                    if (Variables.Epidemics <= 3)
                    {
                        if (Variables.Epidemics <= 1)
                        {
                            if (Variables.Epidemics == 0)
                            {
                                Game.Epidemic(check);
                            }
                            Variables.InfectionRate++;
                        }
                        Variables.InfectionRate++;
                    }
                }
                else if (Variables.TotalEpidemics == 5)
                {
                    Variables.Epidemics--;
                    if (Variables.Epidemics <= 2)
                    {
                        if (Variables.Epidemics == 1)
                        {
                            Variables.InfectionRate++;
                        }
                        Variables.InfectionRate++;
                    }
                }
                else if (Variables.TotalEpidemics == 4)
                {
                    Variables.Epidemics--;
                    if (Variables.Epidemics == 1)
                    {
                        Variables.InfectionRate++;
                    }
                }
                Game.Epidemic(check);
            }
            else if (check[0] == 1 && check[1] == 2)
            {
                MessageBox.Show("2 EPIDEMICS");
                for (int i = 0; i < 2; i++)
                {
                    if (Variables.TotalEpidemics >= 6)
                    {
                        Variables.Epidemics--;
                        if (Variables.Epidemics <= 3)
                        {
                            if (Variables.Epidemics <= 1)
                            {
                                if (Variables.Epidemics == 0)
                                {
                                    break;
                                }
                                Variables.InfectionRate++;
                            }
                            Variables.InfectionRate++;
                        }
                    }
                    else if (Variables.TotalEpidemics == 5)
                    {
                        Variables.Epidemics--;
                        if (Variables.Epidemics <= 2)
                        {
                            if (Variables.Epidemics == 1)
                            {
                                Variables.InfectionRate++;
                            }
                            Variables.InfectionRate++;
                        }
                    }
                    else if (Variables.TotalEpidemics == 4)
                    {
                        Variables.Epidemics--;
                        if (Variables.Epidemics == 1)
                        {
                            Variables.InfectionRate++;
                        }
                    }
                }
                Game.Epidemic(check);
            }
            else
            {
                Game.Infect();
            }

            MessageBox.Show("It is Player 1's turn");
            Game.player2win.Close();
            Variables.player1.Actions = 4;
        }
    }
}
