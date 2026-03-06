namespace ItalAutomata
{
	internal class Cappuccino : Kave
	{
		private bool tejszinhab;

		public Cappuccino(string nev, int ar, int cukor, string tej, bool tejszinhab) : base(nev, ar, cukor, tej)
		{
			this.tejszinhab = tejszinhab;
		}
		public bool Tejszinhab { get => tejszinhab; set => tejszinhab = value; }

		public override string ToString()
		{
			return $"{base.ToString()}{(tejszinhab ?" tejszínhabbal" : " tejszínhab nélkül")}";
		}
	}
}
