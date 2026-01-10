using BlackJack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackJack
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
            foreach (var carte in Mana)
            {
                output += $"   {carte}\n";
            }
            return output;
        }
    }

    internal class JucatorUman : Jucator
    {
        public JucatorUman(string nume) : base(nume) { }
    }

    internal class Dealer : Jucator
    {
        public Dealer() : base("Dealer") { }

        public bool DecizieDealer()
        {
            return CalculeazaScor() < 17;
        }

        public override string AfiseazaMana(bool ascundePrimaCarte = false)
        {
            if (!ascundePrimaCarte)
                return base.AfiseazaMana(false);

            string output = $"{Nume}:\n";
            output += "   [Carte Ascunsă]\n";
            if (Mana.Count > 1)
            {
                output += $"   {Mana[1]}\n";
                output += $"Scor vizibil: {Mana[1].Valoare}\n";
            }
            return output;
        }
    }
}
