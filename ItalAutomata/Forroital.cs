using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItalAutomata
{
	internal class Forroital
	{
		protected string nev;
		protected int ar;  // nem csak ebben az osztalyban hanem a alreszármaztatott osztályban is elérhető
		protected int cukor;

		public Forroital(string nev, int ar, int cukor)
		{
			this.nev = nev;
			this.ar = ar;
			this.cukor = cukor;
		}

		public string Nev { get => nev; set => nev = value; }
		public int Ar { get => ar; set => ar = value; }
		public int Cukor { get => cukor;}

		
		public virtual void Arnoveles(int osszeg)
		{
			ar += osszeg;
		}

		public virtual void Arnoveles()
		{
			this.ar = (int)(this.ar + this.ar * 0.1);
		}

		public override string ToString()
		{
			return $"{nev} {ar}Ft {cukor}g cukor ";
		}
	}
}
