using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BlackJack
{

	internal class Imagine
	{
		protected int Width = 90;
		protected int Height = 100;
		protected string imagesPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,@"..\..\Images"));
	}

	internal class CardImage : Imagine
	{
		CardImage(int culoare, int valoare, int numar)
		{
			this.Valoare = valoare;
			this.Numar = numar;
			this.Width = culoare;
		}

		private int Culoare;
		private int Valoare;
		private int Numar;

		protected string AlegeCarteaCorespunzatoare()
		{
			string fileName = $"card_{Culoare}_{Valoare}_{Numar}.png";
			string fullPath = Path.Combine(imagesPath, fileName);

			return fullPath;
		}

	}

}
