using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BLackJack
{
    public partial class FormStart: Form
    {  
        public GameSetup SetupData { get; private set; }
        public FormStart()
        {
            InitializeComponent();
            rdoPlayer1.Checked = true;
        }   
  
        private void btnStartGame_Click_1(object sender, EventArgs e)
        {
            if (!rdoPlayer1.Checked && !rdoPlayer2.Checked)
            {
                MessageBox.Show("Vă rugăm alegeți un jucător (Player 1 sau Player 2).", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetupData = new GameSetup();

            if (rdoPlayer1.Checked)
            {
                SetupData.NumeJucatorPrincipal = "Player 1";
                SetupData.NumeJucatorAdversar = "Player 2";
                SetupData.IsPlayer1 = true;
            }
            else 
            {
                SetupData.NumeJucatorPrincipal = "Player 2";
                SetupData.NumeJucatorAdversar = "Player 1";
                SetupData.IsPlayer1 = false;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        

  

        private void rdoPlayer2_Click(object sender, EventArgs e)
        {

        }

        private void btnQuitGame_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdoPlayer2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
