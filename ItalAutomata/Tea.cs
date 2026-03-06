using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItalAutomata
{
	internal class Tea : Forroital
	{
		private bool citrommal;
		//base(nev, ar, cukor): meghívom az ősosztály konstruktorát, és átadom neki az adatagok értékét
		public Tea(string nev, int ar, int cukor, bool citrommal) : base(nev, ar, cukor)
		{
			this.citrommal = citrommal;
		}

		public bool Citrommal { get => citrommal; set => citrommal = value; }

		public override void Arnoveles()
		{
			this.ar = (int)(this.ar + this.ar * 0.15);
		}


		public override string ToString()
		{
			return $"{base.ToString()} {(citrommal ? "citrommal" : "citrom nélkül")}";
		}
	}
}
