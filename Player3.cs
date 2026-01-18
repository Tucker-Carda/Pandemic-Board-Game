using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pandemic
{
    internal class Player3
    {
        public string Name;
        public string Role;
        public string[] Hand = new string[7];
        public string Location = "Atlanta";
        public string[] Connected = new string[6];
        public int Actions = 4;
        public string[] temphand = new string[2];
        public string[] Contingency = new string[1];

        public Player3(string name, string role)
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
                        Connected[j] = PlayerDeck.Red[i][j].ToString();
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

    }
}
