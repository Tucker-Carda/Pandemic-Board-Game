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
    public partial class Pandemic : Form
    {
        public Pandemic()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, EventArgs e)
        {
            SelectScreen Select = new SelectScreen();
            Select.Show();
            this.Hide();
        }

        private void Quit_Click(object sender, EventArgs e)
        {
            Variables.pandemic.Close();
        }

        private void Pandemic_Load(object sender, EventArgs e)
        {
            //this.Hide();
            //Game game = new Game();
            //Variables.Players = 2;
            //Variables.Epidemics = 4;
            //Variables.player1 = new Player1("bob", "Contingency Planner");
            //Variables.player2 = new Player2("Tucker", "Scientist");
            //game.Show();
        }
    }
}
