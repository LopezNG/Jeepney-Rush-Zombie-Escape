using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace IT111L_Game
{
    public class MainForm : Form
    {
        GamePanel gamePanel = new GamePanel();
        GameLogic gameLogic = new GameLogic();
        public static Label txtScore;
        public static Label txtHighestScore;
        public static Button bttnStart;

        public MainForm()
        {
            DoubleBuffered = true;
            Text = "Jeepney Rush: Zombie Escape";
            ClientSize = new Size(640, 689);
            BackColor = Color.FromArgb(64, 64, 64);          
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedSingle;

            gamePanel.LoadGame();
            Controls.Add(GamePanel.game_Panel);
            GamePanel.game_Panel.Visible = false;

            bttnStart = new Button();
            bttnStart.Font = new Font("Stencil", 18F);
            bttnStart.Location = new Point(25, 614);
            bttnStart.Text = "START";
            bttnStart.Size = new Size(111, 42);
            bttnStart.BackColor = Color.White;
            Controls.Add(bttnStart);
            bttnStart.Click += gamePanel.start_bttnClicked;
           
            txtScore = new Label();
            Controls.Add(txtScore);
            txtScore.Font = new Font("Stencil", 18F);
            txtScore.ForeColor = SystemColors.ControlLightLight;
            txtScore.AutoSize = true;
            txtScore.Location = new Point(150, 620);
            txtScore.Text = "Level 1: 0";
            txtScore.Size = new Size(129, 29);

            txtHighestScore = new Label();
            Controls.Add(txtHighestScore);
            txtHighestScore.Font = new Font("Stencil", 14F);
            txtHighestScore.ForeColor = SystemColors.ControlLightLight;
            txtHighestScore.AutoSize = true;
            txtHighestScore.Location = new Point(410, 615);
            txtHighestScore.Text = "Highest\nScore: ";
            txtHighestScore.Size = new Size(129, 29);
        }

        public void DisableStartButton()
        {
            bttnStart.Enabled = false;
        }

        public void EnableStartButton()
        {
            bttnStart.Enabled = true;
        }

    }
}
