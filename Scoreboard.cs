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
    public partial class Scoreboard : Form
    {
        public Scoreboard()
        {
            InitializeComponent();
            this.Load += Scoreboard_Load;
        }

        private void Scoreboard_Load(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Name");
            table.Columns.Add("Score");

            List<Points> scores = ScoreManager.LoadScores();
            foreach (Points score in scores)
            {
                table.Rows.Add(score.getName(), score.getPoint());
            }

            dataGridView1.DataSource = table;
        }
    }
}
