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
    public partial class SelectScreen : Form
    {
        public SelectScreen()
        {
            InitializeComponent();
        }

        private void Next_Click(object sender, EventArgs e)
        {
            Variables.Players = int.Parse(players.Text);
            Variables.Epidemics = int.Parse(epidemics.Text);
            this.Close();
            if(Variables.Players == 2)
            {
                Roles2 roles2 = new Roles2();
                roles2.Show();
            }
            if(Variables.Players == 3)
            {
                Roles3 roles3 = new Roles3();
                roles3.Show();
            }
            if (Variables.Players == 4)
            {
                Roles4 roles4 = new Roles4();
                roles4.Show();
            }
        }

        private void Quit_Click(object sender, EventArgs e)
        {
            Variables.pandemic.Close();
        }
    }
}
