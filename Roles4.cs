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
    public partial class Roles4 : Form
    {
        public Roles4()
        {
            InitializeComponent();
        }

        private void Next_Click(object sender, EventArgs e)
        {
            Variables.player1 = new Player1(Player1.Text.ToString(), Player1role.Text.ToString());
            Variables.player2 = new Player2(Player2.Text.ToString(), Player2role.Text.ToString());
            Variables.player3 = new Player3(Player3.Text.ToString(), Player3role.Text.ToString());
            Variables.player4 = new Player4(Player4.Text.ToString(), Player4role.Text.ToString()); 

            Game game = new Game();
            this.Close();
            game.Show();
        }

        private void Player1role_Enter(object sender, EventArgs e)
        {
            Player1role.Items.Clear();
            for (int i = 0; i < 7; i++)
            {
                Player1role.Items.Add(Variables.Rolenames[i]);
            }
            if (Variables.rolecheck2 != null)
            {
                Player1role.Items.Remove(Variables.rolecheck2);
            }
            if (Variables.rolecheck3 != null)
            {
                Player1role.Items.Remove(Variables.rolecheck3);
            }
            if (Variables.rolecheck4 != null)
            {
                Player1role.Items.Remove(Variables.rolecheck4);
            }
        }

        private void Player2role_Enter(object sender, EventArgs e)
        {
            Player2role.Items.Clear();
            for (int i = 0; i < 7; i++)
            {
                Player2role.Items.Add(Variables.Rolenames[i]);
            }
            if (Variables.rolecheck1 != null)
            {
                Player2role.Items.Remove(Variables.rolecheck1);
            }
            if (Variables.rolecheck3 != null)
            {
                Player2role.Items.Remove(Variables.rolecheck3);
            }
            if (Variables.rolecheck4 != null)
            {
                Player2role.Items.Remove(Variables.rolecheck4);
            }
        }

        private void Player3role_Enter(object sender, EventArgs e)
        {
            Player3role.Items.Clear();
            for (int i = 0; i < 7; i++)
            {
                Player3role.Items.Add(Variables.Rolenames[i]);
            }
            if (Variables.rolecheck2 != null)
            {
                Player3role.Items.Remove(Variables.rolecheck2);
            }
            if (Variables.rolecheck1 != null)
            {
                Player3role.Items.Remove(Variables.rolecheck1);
            }
            if (Variables.rolecheck4 != null)
            {
                Player3role.Items.Remove(Variables.rolecheck4);
            }
        }

        private void Player4role_Enter(object sender, EventArgs e)
        {
            Player4role.Items.Clear();
            for (int i = 0; i < 7; i++)
            {
                Player4role.Items.Add(Variables.Rolenames[i]);
            }
            if (Variables.rolecheck2 != null)
            {
                Player4role.Items.Remove(Variables.rolecheck2);
            }
            if (Variables.rolecheck3 != null)
            {
                Player4role.Items.Remove(Variables.rolecheck3);
            }
            if (Variables.rolecheck1 != null)
            {
                Player4role.Items.Remove(Variables.rolecheck1);
            }
        }

        private void Player1role_Leave(object sender, EventArgs e)
        {
            if (Player1role.SelectedIndex == -1)
            {
                Variables.rolecheck1 = null;
            }
            else
            {
                Variables.rolecheck1 = Player1role.SelectedItem.ToString();
            }
        }

        private void Player2role_Leave(object sender, EventArgs e)
        {
            if (Player2role.SelectedIndex == -1)
            {
                Variables.rolecheck2 = null;
            }
            else
            {
                Variables.rolecheck2 = Player2role.SelectedItem.ToString();
            }
        }

        private void Player3role_Leave(object sender, EventArgs e)
        {
            if (Player3role.SelectedIndex == -1)
            {
                Variables.rolecheck3 = null;
            }
            else
            {
                Variables.rolecheck3 = Player3role.SelectedItem.ToString();
            }
        }

        private void Player4role_Leave(object sender, EventArgs e)
        {
            if (Player4role.SelectedIndex == -1)
            {
                Variables.rolecheck4 = null;
            }
            else
            {
                Variables.rolecheck4 = Player4role.SelectedItem.ToString();
            }
        }
        private void Quit_Click(object sender, EventArgs e)
        {
            Variables.pandemic.Close();
        }
    }
}
