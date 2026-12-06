using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    public partial class Form1 : Form
    {

        Snake mySnake;
        Board mainBoard;
        Rewards apples;
        Enemy enemy;

        string mode;
        Timer clock;
        int duration; //How long the game has been running
        int speed = 500; //500ms
        int score;
        int level;

        public Form1()
        {
            InitializeComponent();

            //You don't have to worry about the auto-size
            this.AutoSize = true;       //The size of the Form will autoadjust.
            boardPanel.AutoSize = true; //The size of the panel grouping all the squares will auto-adjust

            //Set up the main board
            mainBoard = new Board(this);

            //Set up the game timer at the given speed
            clock = new Timer();
            clock.Interval = speed; //Set the clock to tick every 500ms
            clock.Tick += new EventHandler(refresh); //Call the refresh method at every tick to redraw the board and snake.

            duration = 0;
            score = 0;
            level = 1;
            modeLBL.Text = mode;

            gotoNextLevel(level);

        }

        private void gotoNextLevel(int nextLevel)
        {
            mode = "REST";
            mySnake = new Snake(mainBoard); //Brand new snake with length 1
            apples = new Rewards(5, mainBoard); //<--- Generate 5 apples
            enemy = new Enemy(nextLevel, mainBoard);

            // Increase speed with each level (minimum 100ms)
            int newSpeed = Math.Max(100, 500 - (nextLevel - 1) * 50);
            if (clock != null)
            {
                clock.Interval = newSpeed;
            }
        }

        private void upBTN_Click(object sender, EventArgs e)
        {
            mode = "UP";  //Just record the mode. The moving will be done in refresh method
        }

        private void downBTN_Click(object sender, EventArgs e)
        {
            mode = "DOWN";
        }

        private void leftBTN_Click(object sender, EventArgs e)
        {
            mode = "LEFT";
        }

        private void rightBTN_Click(object sender, EventArgs e)
        {
            mode = "RIGHT";
        }

        private void refresh(Object myObject, EventArgs myEventArgs)
        {
            mySnake.move(mode); //Move the snake based on mode
            modeLBL.Text = mode;

            mainBoard.draw();
            apples.draw();  //<----- draw apples
            enemy.draw();
            mySnake.draw();

            //increment the duration by amount of time that has passed
            //this method is called every speed millisecond
            duration += speed;
            timerLBL.Text = Convert.ToString(duration / 1000); //Show time passed

            // Check if snake hit the enemy or its own body
            bool hitWall = false;
            Position currentHead = mySnake.getHeadPosition();
            
            // Wall collision detection logic (if mode is set but snake didn't move)
            if (mode != "REST")
            {
                if (mode == "UP" && currentHead.getRowNo() == mainBoard.getMinRowNo()) hitWall = true;
                if (mode == "DOWN" && currentHead.getRowNo() == mainBoard.getMaxRowNo()) hitWall = true;
                if (mode == "LEFT" && currentHead.getColNo() == mainBoard.getMinColNo()) hitWall = true;
                if (mode == "RIGHT" && currentHead.getColNo() == mainBoard.getMaxColNo()) hitWall = true;
            }

            if (enemy.CheckHitsEnemy(mySnake.getHeadPosition()) == true || mySnake.checkEatItself() == true || hitWall)
            {
                clock.Stop();
                string reason = hitWall ? "You hit the wall!" : (mySnake.checkEatItself() ? "You ate yourself!" : "The enemy caught you!");
                MessageBox.Show(reason, "Game Over");
                AddScoreForm gameform = new AddScoreForm(score);
                gameform.Show();
                this.Hide();
            }
            else if (apples.checkIFSnakeHeadEatApple( mySnake.getHeadPosition()) == true)
            {
                score += apples.eatAppleAtPostion(mySnake.getHeadPosition());

                scoreLBL.Text = Convert.ToString(score);


                if (apples.noMoreApples() == true)
                {
                    clock.Stop();
                    level++;
                    levelLBL.Text = Convert.ToString(level);
                    gotoNextLevel(level);
                    MessageBox.Show("Press the continue button to go to Level " + level, "Congrats");
                }
                else
                {
                    //Length the snake and continue with the Game
                    mySnake.extendBody();
                }
            }
        }

        private void startBTN_Click(object sender, EventArgs e)
        {
            clock.Start();
        }

        private void pauseBTN_Click(object sender, EventArgs e)
        {
            clock.Stop();
        }

        private void GameOver()
        {
            clock.Stop();
            MessageBox.Show("Your time taken is " + duration/1000 + " seconds. PLease go back to the main menu to enter your score.", "Game Over");
            StartUpMenu gameform = new StartUpMenu();
            gameform.Show();
            this.Hide();
        }

        private void ContinueBtn_Click(object sender, EventArgs e)
        {
            clock.Start();
        }

        private void BackToMenuBtn_Click(object sender, EventArgs e)
        {
            StartUpMenu gameform = new StartUpMenu();
            gameform.Show();
            this.Hide(); 
        }

        private void controlPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void scoreLBL_Click(object sender, EventArgs e)
        {

        }
        private void PlayMusic()
        {
            try
            {
                System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.WWEWEWWE);
                player.PlayLooping();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error playing music: " + ex.Message);
            }
        }
    }
}
