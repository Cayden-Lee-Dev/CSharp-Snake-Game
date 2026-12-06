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
    public partial class ScoreboardForm : Form
    {
        public ScoreboardForm()
        {
            InitializeComponent();
            myScoreDGV.ColumnCount = 3;
            myScoreDGV.Columns[0].HeaderText = "Rank";
            myScoreDGV.Columns[1].HeaderText = "Name";
            myScoreDGV.Columns[2].HeaderText = "Score";
            myScoreDGV.AllowUserToAddRows = false;
            myScoreDGV.AllowUserToDeleteRows = false;
            myScoreDGV.MultiSelect = false;
            myScoreDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            myScoreDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            List<Points> scores = ScoreManager.LoadScores();
            int rank = 1;
            foreach (Points score in scores)
            {
                myScoreDGV.Rows.Add(rank, score.getName(), score.getPoint());
                rank++;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BackToMenuBtn_Click(object sender, EventArgs e)
        {
            StartUpMenu gameform = new StartUpMenu();
            gameform.Show();
            this.Hide();
        }
    }
}
