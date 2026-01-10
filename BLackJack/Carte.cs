using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BlackJack
{

    public class Carte
    {
        public string Simbol { get; private set; }
        public string Nume { get; private set; }
        public int Valoare { get; private set; }

        public Carte(string simbol, string nume, int valoare)
        {
            Simbol = simbol;
            Nume = nume;
            Valoare = valoare;
        }

        public void afisareImagineCarte() { }

        public override string ToString()
        {

            string simbolUnicode = GetUnicodeSimbol(Simbol);
            return $"{Nume} {simbolUnicode} ({Simbol}, Valoare: {Valoare})";
        }


        private string GetUnicodeSimbol(string simbol)
        {
            switch (simbol)
            {
                case "Inimă":
                    return "♥️";
                case "Caro":
                    return "♦️";
                case "Treflă":
                    return "♣️";
                case "Pică":
                    return "♠️";
                default:
                    return "";
            }
        }
    }

}
