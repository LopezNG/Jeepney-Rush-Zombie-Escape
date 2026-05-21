using Game__11_14_23_;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IT111L_Game
{
    internal class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
        }
    }
    internal class GamePanel
    {  
        public static Panel game_Panel { get; set; }
        public GameLogic play = new GameLogic();

        public static Player player = new Player();
        //public PictureBox RoadTrack1 = new PictureBox();
        //public static PictureBox RoadTrack2 = new PictureBox();
        //public static PictureBox NPC1 = new PictureBox();
        //public static PictureBox NPC2 = new PictureBox();
        //public static PictureBox Zombie = new PictureBox();
        public static PictureBox award = new PictureBox();
        public static PictureBox shielD = new PictureBox();
        public static PictureBox multiPlier = new PictureBox();
            
        public Movement move = new Movement();

        public GamePanel()
        {
            game_Panel = new Panel
            {
                BackgroundImage = Resources.blackBackground,
                Location = new Point(13, 13),
                Size = new Size(613, 577),
            };
        }

        public void LoadGame()
        {
            game_Panel.Controls.Add(player.Avatar);

            NPC npc = new NPC();
            PictureBox NPC1 = npc.SetNPC1();
            game_Panel.Controls.Add(NPC1);

            PictureBox NPC2 = npc.SetNPC2();
            game_Panel.Controls.Add(NPC2);

            PictureBox Zombie = npc.SetZombie();
            game_Panel.Controls.Add(Zombie);

            RoadTrack roadTrack = new RoadTrack();
            PictureBox roadTrack1 = roadTrack.SetRoadTrack1();
            game_Panel.Controls.Add(roadTrack1);
            
            PictureBox roadTrack2 = roadTrack.SetRoadTrack2();
            game_Panel.Controls.Add(roadTrack2);

            award = InitializeAward();  
            game_Panel.Controls.Add(award);

            shielD = InitializeShield();
            game_Panel.Controls.Add(shielD);

            multiPlier = InitializeMultiply();
            game_Panel.Controls.Add(multiPlier);

        }

        private PictureBox InitializeAward()
        {
            PictureBox award = new PictureBox();
            award.BackColor = Color.Transparent;
            award.Location = new Point(185, 240);
            award.SizeMode = PictureBoxSizeMode.StretchImage;
            award.Size = new Size(250, 100);
            award.Visible = false; 
            return award;
        }
        private PictureBox InitializeShield()
        {
            PictureBox shielD = new PictureBox();
            shielD.BackColor = Color.Transparent;
            shielD.BackgroundImage = Resources.blackBackground;
            shielD.Location = new Point(217, 240);
            shielD.SizeMode = PictureBoxSizeMode.AutoSize;
            shielD.Visible = false;

            return shielD;
        }

        private PictureBox InitializeMultiply()
        {
            PictureBox multiPlier = new PictureBox();
            multiPlier.BackColor = Color.Transparent;
            multiPlier.BackgroundImage = Resources.blackBackground;
            multiPlier.Location = new Point(217, 240);
            multiPlier.SizeMode = PictureBoxSizeMode.AutoSize;
            multiPlier.Visible = false;

            return multiPlier;
        }


        public void start_bttnClicked(object sender, EventArgs e)
        {
            play.resetGame();
            game_Panel.Visible = true;
            game_Panel.Focus();
            game_Panel.KeyDown += new KeyEventHandler(move.keyisdown);
            game_Panel.KeyUp += new KeyEventHandler(move.keyisup);
        }
    }
}
