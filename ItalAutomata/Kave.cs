using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItalAutomata
{
	internal class Kave : Forroital
	{
		private string tej;

		public Kave(string nev, int ar, int cukor, string tej) : base(nev, ar, cukor)
		{
			this.tej = tej;
		}

		public string Tej { get => tej; set => tej = value; }

		public override void Arnoveles()
		{
			this.ar = (int)(this.ar + this.ar * 0.20);
		}

		public override string ToString()
		{
			return $"{base.ToString()}{tej}";
		}
	}
}
