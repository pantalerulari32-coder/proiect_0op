using BlackJack;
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
    public partial class FormJoc : Form
    {
       


        private JocBlackjack joc;
        private GameSetup setup;

       
        private int stareJoc = 0;

       
        public FormJoc(GameSetup setupData)
        {
            InitializeComponent();
            this.setup = setupData;

           
            joc = new JocBlackjack(setup.NumeJucatorPrincipal, setup.NumeJucatorAdversar);

            IncepeRunda();
        }

        private void IncepeRunda()
        {
            stareJoc = 0;
            btnHit.Enabled = true;
            btnStand.Enabled = true;

            
            JucatorUman castigatorImediat = joc.IncepeRundaNoua();

            if (castigatorImediat != null)
            {
                lblMesaj.Text = $"🎉 Blackjack! {castigatorImediat.Nume} a câștigat din prima! 🎉";
                FinalizeazaJocul();
            }
            else
            {
                lblMesaj.Text = $"Rândul lui: {joc.JucatorCurent.Nume} (Hit sau Stand)";
                ActualizeazaAfisaj();
            }
        }

        private void ActualizeazaAfisaj(bool arataDealer = false)
        {
            string afisaj = "--- RUNDA CURENTĂ ---\r\n\r\n";

      
            afisaj += joc.Dealerul.AfiseazaMana(!arataDealer) + "\r\n";

            afisaj += joc.Jucator1.AfiseazaMana(false) + "\r\n";

            afisaj += joc.Jucator2.AfiseazaMana(false) + "\r\n";

            txtAfisaj.Text = afisaj;
        }

      
       

  

        private void GestioneazaStand()
        {
        
            bool existaUrmatorulJucator = joc.SchimbaJucatorul();

            if (existaUrmatorulJucator)
            {

                lblMesaj.Text = $"Rândul lui: {joc.JucatorCurent.Nume}. Ești la mutare!";
                ActualizeazaAfisaj();
            }
            else
            {
       
                btnHit.Enabled = false;
                btnStand.Enabled = false;

                lblMesaj.Text = "Jucătorii au terminat. Dealer-ul joacă...";
                stareJoc = 1; 

      
                ExecutaRundaDealer();
            }   
        }


        private void ExecutaRundaDealer()
        {
           
            joc.RundaDealer();

            ActualizeazaAfisaj(true); 

            
            string[] rezultate = joc.DeterminaRezultate();

            string mesajFinal = "--- REZULTATE FINALE ---\r\n" +
                                $"Dealer Scoru: {joc.Dealerul.CalculeazaScor()}\r\n" +
                                rezultate[0] + "\r\n" +
                                rezultate[1] + "\r\n";

            lblMesaj.Text = "RUNDA S-A ÎNCHEIAT!";
            MessageBox.Show(mesajFinal, "Rezultate Blackjack", MessageBoxButtons.OK, MessageBoxIcon.Information);

            FinalizeazaJocul();
        }

        private void FinalizeazaJocul()
        {
            stareJoc = 2; 
            btnHit.Enabled = false;
            btnStand.Enabled = false;

            
        }

     
     
    public FormJoc()
        {
            InitializeComponent();
        }

        private void btnHit_Click_1(object sender, EventArgs e)
        {
            if (stareJoc != 0) return;

            (bool poateContinua, Carte carteJucator) = joc.JucatorTrageCarte();
            //cartePlayer1.
            txtLog.Text += $"Jucatorul {setup.NumeJucatorPrincipal} a tras cartea: {carteJucator}\r\n";

            ActualizeazaAfisaj();

            if (!poateContinua)
            {
                
                if (joc.JucatorCurent.CalculeazaScor() > 21)
                {
                    lblMesaj.Text = $"{joc.JucatorCurent.Nume} a depășit 21 (Bust!). Rândul s-a terminat.";
                }
                else
                {
                    lblMesaj.Text = $"{joc.JucatorCurent.Nume} a ajuns la 21. Rândul s-a terminat.";
                }

              
                GestioneazaStand();
            }
            else
            {
                lblMesaj.Text = $"Rândul lui: {joc.JucatorCurent.Nume} (Scor: {joc.JucatorCurent.CalculeazaScor()})";
            }
        }

        private void btnStand_Click_1(object sender, EventArgs e)
        {
            txtLog.Text += $"Jucatorul {setup.NumeJucatorPrincipal} a stat o tura \r\n";
            if (stareJoc != 0) return;
            GestioneazaStand();
        }
    }
        
    
}

