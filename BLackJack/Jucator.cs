using BlackJack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLackJack
{
    
        public class Jucator
        {
            public string Nume { get; private set; }
            public List<Carte> Mana { get; private set; } = new List<Carte>();

            public Jucator(string nume)
            {
                Nume = nume;
            }

            public void AdaugaCarte(Carte carte)
            {
                Mana.Add(carte);
            }

            public void ReseteazaMana()
            {
                Mana.Clear();
            }

            public int CalculeazaScor()
            {
                int scor = 0;
                int asi = 0;

                foreach (var carte in Mana)
                {
                    if (carte.Nume == "A") asi++; 
                    scor += carte.Valoare;
                }

                
                while (scor > 21 && asi > 0)
                {
                    scor -= 10;
                    asi--;
                }

                return scor;
            }

 
        
            public virtual string AfiseazaMana(bool ascundePrimaCarte = false)
            {
                string output = $"{Nume} (Scor: {CalculeazaScor()}):\n";
                for (int i = 0; i < Mana.Count; i++)
                {
                    if (ascundePrimaCarte && i == 0)
                    {
                        output += "   [Carte Ascunsă]\n";
                    }
                    else
                    {
                        output += $"   {Mana[i].ToString()}\n";
                    }
                }
                return output;
            }
        }

        
        public class JucatorUman : Jucator
        {
          
            public JucatorUman(string nume) : base(nume) { }

       
        }

     
        public class Dealer : Jucator
        {
            public Dealer() : base("Dealer") { }

           
            public bool DecizieDealer()
            {
                return CalculeazaScor() < 17;
            }

          
            public override string AfiseazaMana(bool ascundePrimaCarte = false)
            {
                string output = $"{Nume}:\n";
                if (ascundePrimaCarte && Mana.Count > 0)
                {
                    output += "   [Carte Ascunsă]\n";
                    if (Mana.Count > 1)
                    {
                        output += $"   {Mana[1].ToString()}\n";
                        output += $"Scor vizibil: {Mana[1].Valoare}\n";
                    }
                }
                else
                {
                 
                    output += base.AfiseazaMana(false);
                }
                return output;
            }
        }
    
}
