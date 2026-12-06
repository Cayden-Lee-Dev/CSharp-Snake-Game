using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    public partial class AddScoreForm : Form
    {
        int score;
        public Points result;
        public AddScoreForm(int s)
        {
            InitializeComponent();
            score = s;
            Score.Text = Convert.ToString(score);
        }

        public AddScoreForm()
        {
            InitializeComponent();
        }

        private void Score_Click(object sender, EventArgs e)
        {
            
        }

        private void ReturnToMenuBtn_Click(object sender, EventArgs e)
        {
            StartUpMenu gameform = new StartUpMenu();
            gameform.Show();
            this.Hide();
        }

        private void SaveScoreBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextbox.Text))
            {
                MessageBox.Show("Please enter your name first!");
                return;
            }

            // Save score using ScoreManager
            ScoreManager.SaveScore(NameTextbox.Text, score);

            MessageBox.Show("Score Saved to Scoreboard!");
            
            StartUpMenu gameform = new StartUpMenu();
            gameform.Show();
            this.Hide();
            
        }

    }
}
