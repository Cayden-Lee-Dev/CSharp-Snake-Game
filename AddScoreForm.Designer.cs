namespace Snake
{
    partial class AddScoreForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.NameTextbox = new System.Windows.Forms.TextBox();
            this.SaveScoreBtn = new System.Windows.Forms.Button();
            this.ReturnToMenuBtn = new System.Windows.Forms.Button();
            this.Score = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(94, 194);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(94, 298);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "Score:";
            // 
            // NameTextbox
            // 
            this.NameTextbox.Location = new System.Drawing.Point(233, 200);
            this.NameTextbox.Name = "NameTextbox";
            this.NameTextbox.Size = new System.Drawing.Size(200, 31);
            this.NameTextbox.TabIndex = 2;
            //this.NameTextbox.TextChanged += new System.EventHandler(this.NameTextbox_TextChanged);
            // 
            // SaveScoreBtn
            // 
            this.SaveScoreBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SaveScoreBtn.Location = new System.Drawing.Point(494, 183);
            this.SaveScoreBtn.Name = "SaveScoreBtn";
            this.SaveScoreBtn.Size = new System.Drawing.Size(419, 70);
            this.SaveScoreBtn.TabIndex = 4;
            this.SaveScoreBtn.Text = "Save your score";
            this.SaveScoreBtn.UseVisualStyleBackColor = true;
            this.SaveScoreBtn.Click += new System.EventHandler(this.SaveScoreBtn_Click);
            // 
            // ReturnToMenuBtn
            // 
            this.ReturnToMenuBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnToMenuBtn.Location = new System.Drawing.Point(494, 284);
            this.ReturnToMenuBtn.Name = "ReturnToMenuBtn";
            this.ReturnToMenuBtn.Size = new System.Drawing.Size(376, 70);
            this.ReturnToMenuBtn.TabIndex = 5;
            this.ReturnToMenuBtn.Text = "Back to menu";
            this.ReturnToMenuBtn.UseVisualStyleBackColor = true;
            this.ReturnToMenuBtn.Click += new System.EventHandler(this.ReturnToMenuBtn_Click);
            // 
            // Score
            // 
            this.Score.AutoSize = true;
            this.Score.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Score.Location = new System.Drawing.Point(233, 298);
            this.Score.Name = "Score";
            this.Score.Size = new System.Drawing.Size(108, 37);
            this.Score.TabIndex = 6;
            this.Score.Text = "label3";
            this.Score.Click += new System.EventHandler(this.Score_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(170, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(597, 124);
            this.label3.TabIndex = 7;
            this.label3.Text = "Game Over!";
            // 
            // AddScoreForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Snake.Properties.Resources.EnvironmentBckground;
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Score);
            this.Controls.Add(this.ReturnToMenuBtn);
            this.Controls.Add(this.SaveScoreBtn);
            this.Controls.Add(this.NameTextbox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "AddScoreForm";
            this.Text = "AddScoreForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox NameTextbox;
        private System.Windows.Forms.Button SaveScoreBtn;
        private System.Windows.Forms.Button ReturnToMenuBtn;
        private System.Windows.Forms.Label Score;
        private System.Windows.Forms.Label label3;
    }
}