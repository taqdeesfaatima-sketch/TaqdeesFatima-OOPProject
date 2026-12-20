
using System;
using System.Windows.Forms;

namespace gameProject
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            picLoading.Visible = false;
            picGameStarted.Visible = false;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
      
            picLogo.Visible = false;
            btnstart.Visible = false;

    
            picLoading.Visible = true;

            timerLoading.Start();
        }

        private void timerLoading_Tick(object sender, EventArgs e)
        {
            timerLoading.Stop();

          
            picLoading.Visible = false;

          
            picGameStarted.Visible = true;

            timerGameStarted.Start();
        }

        private void timerGameStarted_Tick(object sender, EventArgs e)
        {
            timerGameStarted.Stop();

       
            picGameStarted.Visible = false;

         
            Form1 game = new Form1();
            game.Show();

            this.Hide();
        }
    }
}
