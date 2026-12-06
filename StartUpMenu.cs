using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    public partial class StartUpMenu : Form
    {
        private System.Media.SoundPlayer player;

        public StartUpMenu()
        {
            InitializeComponent();
            PlayMusic();
        }

        private void PlayMusic()
        {
            try
            {
                if (player == null)
                {
                    player = new System.Media.SoundPlayer(Properties.Resources.WWEWEWWE);
                }
                player.PlayLooping();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error playing music: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ScoreboardBtn_Click(object sender, EventArgs e)
        {
            ScoreboardForm gameform = new ScoreboardForm();
            gameform.Show();
            this.Hide();
        }

        private void InstructionBtn_Click(object sender, EventArgs e)
        { 
            Instructions gameform = new Instructions();
            gameform.Show();
            this.Hide();
        }

        private void Title_Click(object sender, EventArgs e)
        {

        }

        private void StartBtn_Click(object sender, EventArgs e)
        {
            Form1 gameform = new Form1();
            gameform.Show();
            this.Hide();
        }
        


        
    }
}
