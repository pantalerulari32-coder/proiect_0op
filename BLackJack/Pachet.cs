using BlackJack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLackJack
{
    

        public class Pachet
        {
            private List<Carte> Carti { get; set; } = new List<Carte>();
            private Random Rnd = new Random();
           

        public Pachet()
            {
                InitializeazaPachet();
            }

            private void InitializeazaPachet()
            {
                string[] simboluri = { "Inimă", "Caro", "Treflă", "Pică" };
                string[] numeCarti = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
                string[] culori = { "rosu", "negru" };
                int[] valori = { 11, 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 10, 10 };


                Carti.Clear();
                foreach (var simbol in simboluri)
                {
                    for (int i = 0; i < numeCarti.Length; i++)
                    {
                        Carti.Add(new Carte(simbol, numeCarti[i], valori[i]));
                    }
                }
                Amesteca();
            }

            public void Amesteca()
            {

                int n = Carti.Count;
                while (n > 1)
                {
                    n--;
                    int k = Rnd.Next(n + 1);
                    Carte value = Carti[k];
                    Carti[k] = Carti[n];
                    Carti[n] = value;
                }
            }

            public Carte TrageCarte()
            {
                if (Carti.Count == 0)
                {

                    InitializeazaPachet();
                    Console.WriteLine("Pachetul s-a terminat. Reinițializare.");
                }
                Carte carteTrasa = Carti[0];
                Carti.RemoveAt(0);
                return carteTrasa;
            }
        }
    
}
