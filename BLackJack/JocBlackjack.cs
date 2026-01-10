using BlackJack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLackJack
{
    public class JocBlackjack
    {
        private Pachet PachetulDeCarti { get; set; }
        internal JucatorUman Jucator1 { get; private set; }
        internal JucatorUman Jucator2 { get; private set; }
        internal Dealer Dealerul { get; private set; }

       
        public Jucator JucatorCurent { get; private set; }

        public JocBlackjack(string numeJ1, string numeJ2)
        {
  
            PachetulDeCarti = new Pachet();
            Jucator1 = new JucatorUman(numeJ1);
            Jucator2 = new JucatorUman(numeJ2);
            Dealerul = new Dealer();

         
            JucatorCurent = Jucator1;
        }


        internal JucatorUman IncepeRundaNoua()
        {
           
            Jucator1.ReseteazaMana();
            Jucator2.ReseteazaMana();
            Dealerul.ReseteazaMana();
            PachetulDeCarti.Amesteca();


            Dealerul.AdaugaCarte(PachetulDeCarti.TrageCarte());
            Dealerul.AdaugaCarte(PachetulDeCarti.TrageCarte());


            Jucator1.AdaugaCarte(PachetulDeCarti.TrageCarte());
            Jucator2.AdaugaCarte(PachetulDeCarti.TrageCarte());

      
       
            JucatorCurent = Jucator1;

   
            return null;
        }

        public (bool, Carte) JucatorTrageCarte()
        {
            Carte carteJucator = PachetulDeCarti.TrageCarte();
            var rezultat = (true, carteJucator);

            JucatorCurent.AdaugaCarte(carteJucator);
            int scor = JucatorCurent.CalculeazaScor();

            if (scor >= 21)
            {
                rezultat.Item1 = false;
            }

            return rezultat;
        }


        public bool SchimbaJucatorul()
        {
            if (JucatorCurent == Jucator1)
            {
                JucatorCurent = Jucator2;
                return true;
            }
        
            return false;
        }

  
      
       
        public List<Carte> RundaDealer()
        {
            List<Carte> cartiTraseDeDealer = new List<Carte>();
            while (Dealerul.CalculeazaScor() < 17)
            {
                Carte carteNoua = PachetulDeCarti.TrageCarte();
                Dealerul.AdaugaCarte(carteNoua);
                cartiTraseDeDealer.Add(carteNoua);
            }
            return cartiTraseDeDealer;
        }


        public string[] DeterminaRezultate()
        {
            int scorDealer = Dealerul.CalculeazaScor();
            string rezultatJ1 = DeterminaRezultatJucator(Jucator1, scorDealer);
            string rezultatJ2 = DeterminaRezultatJucator(Jucator2, scorDealer);

            return new string[] { rezultatJ1, rezultatJ2 };
        }


        private string DeterminaRezultatJucator(JucatorUman jucator, int scorDealer)
        {
            int scorJucator = jucator.CalculeazaScor();

            if (scorJucator > 21)
                return $"{jucator.Nume}: Depășire (Bust!)";

            if (scorDealer > 21)
                return $"{jucator.Nume}: Câștigă (Dealer Bust!)";

            if (scorJucator == scorDealer)
                return $"{jucator.Nume}: Egalitate (Push)";

            if (scorJucator == 21 && jucator.Mana.Count == 2)
                return $"{jucator.Nume}: Blackjack! ";

            if (scorJucator > scorDealer)
                return $"{jucator.Nume}: Câștigă";

     
            return $"{jucator.Nume}: Pierde";
        }
    }
}
