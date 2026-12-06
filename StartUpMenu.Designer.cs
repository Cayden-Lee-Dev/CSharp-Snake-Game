namespace Snake
{
    partial class StartUpMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.Title = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.InstructionBtn = new System.Windows.Forms.Button();
            this.ScoreboardBtn = new System.Windows.Forms.Button();
            this.StartBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Snake.Properties.Resources.TeddyBearCleaner;
            this.pictureBox2.Location = new System.Drawing.Point(555, 202);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(502, 480);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.Title.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Title.Location = new System.Drawing.Point(33, 55);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(1031, 85);
            this.Title.TabIndex = 2;
            this.Title.Text = "Forest Friend: The Bear Saga";
            //this.Title.Click += new System.EventHandler(this.Title_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(48, 586);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(394, 102);
            this.button1.TabIndex = 3;
            this.button1.Text = "Quit";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // InstructionBtn
            // 
            this.InstructionBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.InstructionBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InstructionBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.InstructionBtn.Location = new System.Drawing.Point(48, 475);
            this.InstructionBtn.Name = "InstructionBtn";
            this.InstructionBtn.Size = new System.Drawing.Size(394, 93);
            this.InstructionBtn.TabIndex = 4;
            this.InstructionBtn.Text = "Instruction";
            this.InstructionBtn.UseVisualStyleBackColor = false;
            this.InstructionBtn.Click += new System.EventHandler(this.InstructionBtn_Click);
            // 
            // ScoreboardBtn
            // 
            this.ScoreboardBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.ScoreboardBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ScoreboardBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ScoreboardBtn.Location = new System.Drawing.Point(48, 347);
            this.ScoreboardBtn.Name = "ScoreboardBtn";
            this.ScoreboardBtn.Size = new System.Drawing.Size(431, 104);
            this.ScoreboardBtn.TabIndex = 5;
            this.ScoreboardBtn.Text = "Scoreboard";
            this.ScoreboardBtn.UseVisualStyleBackColor = false;
            this.ScoreboardBtn.Click += new System.EventHandler(this.ScoreboardBtn_Click);
            // 
            // StartBtn
            // 
            this.StartBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.StartBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.StartBtn.Location = new System.Drawing.Point(48, 221);
            this.StartBtn.Name = "StartBtn";
            this.StartBtn.Size = new System.Drawing.Size(394, 104);
            this.StartBtn.TabIndex = 6;
            this.StartBtn.Text = "Start";
            this.StartBtn.UseVisualStyleBackColor = false;
            this.StartBtn.Click += new System.EventHandler(this.StartBtn_Click);
            // 
            // StartUpMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Snake.Properties.Resources.EnvironmentBckground;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1139, 738);
            this.Controls.Add(this.StartBtn);
            this.Controls.Add(this.ScoreboardBtn);
            this.Controls.Add(this.InstructionBtn);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.pictureBox2);
            this.Name = "StartUpMenu";
            this.Text = "StartUpMenu";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button InstructionBtn;
        private System.Windows.Forms.Button ScoreboardBtn;
        private System.Windows.Forms.Button StartBtn;
    }
}