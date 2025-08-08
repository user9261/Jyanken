using System.Windows.Forms;

namespace Jyanken
{
    public partial class FormJynken : Form
    {
        public FormJynken()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBoxMyhand.Image = Jyanken.Properties.Resources.Guu;

            //CPUの手
            Random random = new Random();
            int cpu_hand = random.Next(3);       //0～2の乱数を返します。

            //③ CPUの手にあった画像を取得
            switch (cpu_hand)
            {
                case 0:
                    pictureBoxCPU.Image = Jyanken.Properties.Resources.Guu;    //グーをCPUの手にします。
                    break;
                case 1:
                    pictureBoxCPU.Image = Jyanken.Properties.Resources.Cyoki;    //チョキをCPUの手にします。
                    break;
                case 2:
                    pictureBoxCPU.Image = Jyanken.Properties.Resources.Paa;    //パーをCPUの手にします。
                    break;
                default:
                    pictureBoxCPU.Image = null;
                    break;
            }

            //勝敗判定
            if (cpu_hand == 0)
            {
                ResultTextBox.Text = "引き分け";
            }
            else if (cpu_hand == 1)
            {
                ResultTextBox.Text = "プレイヤーの勝ち！";
            }
            else if (cpu_hand == 2)
            {
                ResultTextBox.Text = "プレイヤーの負け！";
            }
            else
            {
                ResultTextBox.Text = "判定不能";
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            pictureBoxMyhand.Image = Jyanken.Properties.Resources.Cyoki;

            //CPUの手
            Random random = new Random();
            int cpu_hand = random.Next(3);       //0～2の乱数を返します。

            //③ CPUの手にあった画像を取得
            switch (cpu_hand)
            {
                case 0:
                    pictureBoxCPU.Image = Jyanken.Properties.Resources.Guu;    //グーをCPUの手にします。
                    break;
                case 1:
                    pictureBoxCPU.Image = Jyanken.Properties.Resources.Cyoki;    //チョキをCPUの手にします。
                    break;
                case 2:
                    pictureBoxCPU.Image = Jyanken.Properties.Resources.Paa;    //パーをCPUの手にします。
                    break;
                default:
                    pictureBoxCPU.Image = null;
                    break;
            }

            //勝敗判定
            if (cpu_hand == 0)
            {
                ResultTextBox.Text = "プレイヤーの負け！";
            }
            else if (cpu_hand == 1)
            {
                ResultTextBox.Text = "引き分け";
            }
            else if (cpu_hand == 2)
            {
                ResultTextBox.Text = "プレイヤーの勝ち！";
            }
            else
            {
                ResultTextBox.Text = "判定不能";
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            pictureBoxMyhand.Image = Jyanken.Properties.Resources.Paa;

            //CPUの手
            Random random = new Random();
            int cpu_hand = random.Next(3);       //0～2の乱数を返します。

            //③ CPUの手にあった画像を取得
            switch (cpu_hand)
            {
                case 0:
                    pictureBoxCPU.Image = Jyanken.Properties.Resources.Guu;    //グーをCPUの手にします。
                    break;
                case 1:
                    pictureBoxCPU.Image = Jyanken.Properties.Resources.Cyoki;    //チョキをCPUの手にします。
                    break;
                case 2:
                    pictureBoxCPU.Image = Jyanken.Properties.Resources.Paa;    //パーをCPUの手にします。
                    break;
                default:
                    pictureBoxCPU.Image = null;
                    break;
            }

            //勝敗判定
            if (cpu_hand == 0)
            {
                ResultTextBox.Text = "プレイヤーの勝ち！";
            }
            else if (cpu_hand == 1)
            {
                ResultTextBox.Text = "プレイヤーの負け";
            }
            else if (cpu_hand == 2)
            {
                ResultTextBox.Text = "引き分け";
            }
            else
            {
                ResultTextBox.Text = "判定不能";
            }
        }
    }
}


 

        
    


