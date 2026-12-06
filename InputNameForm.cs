using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    public partial class InputNameForm : Form
    {
        private int currentScore = 0;

        public InputNameForm()
        {
            InitializeComponent();
        }

        public InputNameForm(int score)
        {
            InitializeComponent();
            currentScore = score;
            lblScore.Text = "Your Score: " + score.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a name.", "Error");
                return;
            }

            ScoreManager.SaveScore(name, currentScore);
            MessageBox.Show("Score Saved!", "Success");
            this.Close(); // Close the form after saving
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
