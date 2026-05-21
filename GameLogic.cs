using Game__11_14_23_;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace IT111L_Game
{
    internal class GameLogic
    {
        int score;
        private int bonusPointsTimer, levelValue, immunityTimer, zomCounter;   
        PictureBox boom = new PictureBox();
        public Panel ThisPanel = GamePanel.game_Panel;    
        public Player GetPlayer { get { return GamePanel.player; } }
        int playerSpeed = 12, roadSpeed = 12, trafficSpeed = 15, carImage, zombImage;
        bool isImmune;


        Random carPosition = new Random();
        Random rand = new Random();
        public System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        
        public void StartGame()
        {
            MainForm.bttnStart.Enabled = false;            
            gameTimer.Enabled = true;
            gameTimer.Interval = 20;
            gameTimer.Tick += GameTimerEvent;
            gameTimer.Start();
        }

        private int highestScore = 0;
        public int HighestScore
        {
            get { return highestScore; }
            set { highestScore = value; }
        }

        public void GameTimerEvent(object sender, EventArgs e)
        {
            levelValue++;
            MainForm.txtScore.Text = "LEVEL 1: " + score;
            if (bonusPointsTimer > 0)
            {
                score += 2;
            }
            else
            {
                score++;
            }
            if (score > highestScore)
            {
                highestScore = score;
                MainForm.txtHighestScore.Text = "Highest\nScore: " + highestScore;
            }

            if (GetPlayer.PlayerLeft && GetPlayer.Avatar.Left > 76)
            {
                GetPlayer.Avatar.Left -= playerSpeed;
            }

            if (GetPlayer.PlayerRight && GetPlayer.Avatar.Right < 530)
            {
                GetPlayer.Avatar.Left += playerSpeed;
            }

            foreach (PictureBox item in ThisPanel.Controls)
            {
                if (item is PictureBox) 
                {
                    if ((string)item.Tag == "roadTrack1")
                    {
                        item.Top += roadSpeed;
                        if (item.Top > 525)
                        {
                            item.Top = -525;
                        }
                    }
                    if ((string)item.Tag == "roadTrack2")
                    {
                        item.Top += roadSpeed;
                        if (item.Top > 525)
                        {
                            item.Top = -525;
                        }
                    }

                    if ((string)item.Name == "NPC1")
                    {
                        item.Top += trafficSpeed;
                        if (item.Top > 525)
                        {
                            changeNPCcars(item);
                        }
                        if (GetPlayer.Avatar.Bounds.IntersectsWith(item.Bounds) && !isImmune)
                        {
                            gameOver();
                        }
                    }
                    if ((string)item.Name == "NPC2")
                    {
                        item.Top += trafficSpeed;
                        if (item.Top > 525)
                        {
                            changeNPCcars(item);
                        }
                        if (GetPlayer.Avatar.Bounds.IntersectsWith(item.Bounds) && !isImmune)
                        {
                            gameOver();
                        }
                    }
                    if ((string)item.Tag == "zombie")
                    {
                        item.Top += trafficSpeed;
                        if (item.Top > 525)
                        {
                            changeZombie(item);
                        }
                        if (GetPlayer.Avatar.Bounds.IntersectsWith(item.Bounds))
                        {
                            zombSound();
                            zomCounter++;
                            if (zomCounter == 40)
                            {
                                zomCounter = 0;                                
                                Random random = new Random();
                                int randomNumber = random.Next(1, 3);
                                if (randomNumber == 1)
                                {
                                    isImmune = true;
                                    immunityTimer = 350;
                                    GamePanel.shielD.Image = Resources.shield;
                                    GamePanel.shielD.Visible = true;
                                    GamePanel.shielD.BringToFront();                                  
                                }
                                else
                                {
                                    bonusPointsTimer = 350;
                                    GamePanel.multiPlier.Image = Resources.multiplier;
                                    GamePanel.multiPlier.Visible = true;
                                    GamePanel.multiPlier.BringToFront();
                                }
                            }
                        }

                        if (isImmune)
                        {
                            immunityTimer--;

                            if (immunityTimer <= 0)
                            {
                                isImmune = false;
                                GamePanel.shielD.Visible = false;
                            }
                        }

                        if (bonusPointsTimer > 0)
                        {
                            bonusPointsTimer--;

                            if (bonusPointsTimer <= 0)
                            {
                                GamePanel.multiPlier.Visible = false;
                            }
                        }
                    }
                   
                }
            }
            
            //GamePanel.RoadTrack1.Top += roadSpeed;
            //GamePanel.RoadTrack2.Top += roadSpeed;

            //if (GamePanel.RoadTrack2.Top > 525)
            //{
            //    GamePanel.RoadTrack2.Top = -525;
            //}
            //if (GamePanel.RoadTrack1.Top > 525)
            //{
            //    GamePanel.RoadTrack1.Top = -525;
            //}

            //GamePanel.NPC1.Top += trafficSpeed;
            //GamePanel.NPC2.Top += trafficSpeed;
            //GamePanel.Zombie.Top += trafficSpeed;

            //if (GamePanel.NPC1.Top > 525)
            //{
            //    changeNPCcars(GamePanel.NPC1);
            //}
            //if (GamePanel.NPC2.Top > 525)
            //{
            //    changeNPCcars(GamePanel.NPC2);
            //}
            //if (GamePanel.Zombie.Top > 525)
            //{
            //    changeZombie(GamePanel.Zombie);
            //}

            //if (GetPlayer.Avatar.Bounds.IntersectsWith(GamePanel.NPC1.Bounds) || GetPlayer.Avatar.Bounds.IntersectsWith(GamePanel.NPC2.Bounds))
            //{
            //    gameOver();
            //}
            immunityTimer--;
            bonusPointsTimer--;

            if (immunityTimer <= 0)
            {
                isImmune = false;
            }
            if (levelValue > 0 && levelValue < 500)
            {
                MainForm.txtScore.Text = "LEVEL 1: " + score;
                score++;
                GamePanel.award.Image = Resources.Bronze1;
                roadSpeed = 15;
                trafficSpeed = 17;
            }

            if (levelValue > 500 && levelValue < 1999)
            {
                MainForm.txtScore.Text = "LEVEL 2: " + score;
                score++;
                GamePanel.award.Image = Resources.Bronze1;
                roadSpeed = 17;
                trafficSpeed = 19;
            }

            if (levelValue > 2000 && levelValue < 3999)
            {
                MainForm.txtScore.Text = "LEVEL 3: " + score;
                score++;
                GamePanel.award.Image = Resources.Silver1;
                trafficSpeed = 23;
                roadSpeed = 21;
            }

            if (levelValue > 4000 && levelValue < 6000)
            {
                MainForm.txtScore.Text = "LEVEL 4: " + score;
                score++;
                GamePanel.award.Image = Resources.Silver1;
                trafficSpeed = 27;
                roadSpeed = 25;
            }

            if (levelValue > 6001 && levelValue < 10000)
            {
                MainForm.txtScore.Text = "LEVEL 5: " + score;
                score++;
                GamePanel.award.Image = Resources.Gold1;
                trafficSpeed = 30;
                roadSpeed = 27;
            }
        }

        public void resetGame()
        {
            ThisPanel = GamePanel.game_Panel;
            gameTimer.Stop();
            gameTimer.Tick -= GameTimerEvent;
            //GamePanel.Visible = true;
            MainForm.bttnStart.Enabled = true;
            GetPlayer.ResetCrash();
            GetPlayer.PlayerLeft = false;
            GetPlayer.PlayerRight = false;
            boom.Visible = false;
            GamePanel.award.Visible = false;
            GamePanel.shielD.Visible = false;
            GamePanel.multiPlier.Visible = false;

            GetPlayer.Avatar.Location = new Point(276, 447);
            roadSpeed = 12;
            trafficSpeed = 15;

            foreach (PictureBox item in ThisPanel.Controls)
            {
                if (item.Name == "NPC1")
                {
                    item.Top = carPosition.Next(200, 500) * -1;
                }
                if (item.Name == "NPC2")
                {
                    item.Top = carPosition.Next(200, 500) * -1;
                }
                if ((string)item.Tag == "zombie")
                {
                    item.Top = carPosition.Next(200, 500) * -1;
                }
            }
            //GamePanel.NPC1.Top = carPosition.Next(200, 500) * -1;
            //GamePanel.NPC1.Left = carPosition.Next(76, 280);

            //GamePanel.NPC2.Top = carPosition.Next(200, 500) * -1;
            //GamePanel.NPC2.Left = carPosition.Next(330, 500);

            //GamePanel.Zombie.Top = carPosition.Next(200, 500) * -1;
            //GamePanel.Zombie.Left = carPosition.Next(76, 500);

            isImmune = false;
            immunityTimer = 0;
            bonusPointsTimer = 0;
            zomCounter = 0;
            score = 0;
            levelValue = 0;
            StartGame();
            
        }
        //public void restartGame(object sender, EventArgs e)
        //{
        //    resetGame();

        //}
        private List<int> carPositions = new List<int>(); 
        private void changeNPCcars(PictureBox tempCar)
        {
            carImage = rand.Next(1, 17);

            switch (carImage)
            {
                case 1: tempCar.Image = Resources.car1; break;
                case 2: tempCar.Image = Resources.car2; break;
                case 3: tempCar.Image = Resources.car3; break;
                case 4: tempCar.Image = Resources.car4; break;
                case 5: tempCar.Image = Resources.car5; break;
                case 6: tempCar.Image = Resources.car6; break;
                case 7: tempCar.Image = Resources.car7; break;
                case 8: tempCar.Image = Resources.ambulance; break;
                case 9: tempCar.Image = Resources.TruckBlue; break;
                case 10: tempCar.Image = Resources.TruckWhite; break;
                case 11: tempCar.Image = Resources.carGrey; break;
                case 12: tempCar.Image = Resources.CarRed; break;
                case 13: tempCar.Image = Resources.carOrange; break;
                case 14: tempCar.Image = Resources.carPink; break;
                case 15: tempCar.Image = Resources.carYellow; break;
                case 16: tempCar.Image = Resources.jeep_removebg_preview; break;

            }
            tempCar.Top = carPosition.Next(100, 400) * -1;

            if ((string)tempCar.Tag == "carLeft")
            {
                tempCar.Left = carPosition.Next(76, 270);
            }
            if ((string)tempCar.Tag == "carRight")
            {
                tempCar.Left = carPosition.Next(330, 500);
            }
            carPositions.Add(tempCar.Top);
        }

        private void changeZombie(PictureBox tempZombie)
        {
            zombImage = rand.Next(1, 4);

            switch (zombImage)
            {
                case 1: tempZombie.Image = Resources.zombie1; break;
                case 2: tempZombie.Image = Resources.zombie2; break;
                case 3: tempZombie.Image = Resources.zombie3; break;
            }
            int zombieTop = carPosition.Next(100, 400) * -1;
            int zombieLeft = carPosition.Next(80, 490);

            while (carPositions.Contains(zombieTop))
            {
                
                zombieTop = carPosition.Next(100, 400) * -1;
                zombieLeft = carPosition.Next(80, 490);
            }

            tempZombie.Top = zombieTop;
            tempZombie.Left = zombieLeft;
            carPositions.Clear();
        }

        private void gameOver()
        {           
            hitSound();
            boom.Visible = false;
            GamePanel.award.Visible = true;
            GamePanel.award.BringToFront();
            GetPlayer.PlayerCrash();
            gameTimer.Stop();
            MainForm.bttnStart.Enabled = true;
            
        }

        private void hitSound()
        {
            System.Media.SoundPlayer playCrash = new System.Media.SoundPlayer(Resources.hit);
            playCrash.Play();
        }

        private void zombSound()
        {
            System.Media.SoundPlayer playCrash = new System.Media.SoundPlayer(Resources.Zombie_sound_effect);
            playCrash.Play();
        }
    }
}
