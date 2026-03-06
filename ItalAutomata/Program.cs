namespace ItalAutomata
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Forroital f1 = new Forroital("forrócsoki",150, 3);
			Console.WriteLine(f1);
            Tea t1 = new Tea("zöld tea", 180, 0, true);
            Tea t2 = new Tea("barackos tea", 190, 2, false);
			Console.WriteLine(t1);
            Console.WriteLine(t2);
			//Console.WriteLine(t1.Nev);

            Kave k1 = new Kave("espresso", 220, 3, "tej nélkül");
            Kave k2 = new Kave("hosszú kávé", 250, 2, "mandulatejjel");
            Kave k3 = new Kave("ristretto", 200, 0, "sok tejjel");

			Console.WriteLine(k1);
			Console.WriteLine(k2);
			Console.WriteLine(k3);
			Console.WriteLine("Áremelés után ---------------------");
            f1.Arnoveles(50);
			Console.WriteLine(f1);
            t1.Arnoveles(50);
            t2.Arnoveles(50);
			Console.WriteLine(t1);
			Console.WriteLine(t2);

            k1.Arnoveles(50);
            k2 .Arnoveles(50);
            k3.Arnoveles(50);
			Console.WriteLine(k1);
            Console.WriteLine(k2);
            Console.WriteLine(k3);

			Console.WriteLine("Áremelés után ---------------------");
			f1.Arnoveles();
			Console.WriteLine(f1);
			t1.Arnoveles();
			t2.Arnoveles();
			Console.WriteLine(t1);
			Console.WriteLine(t2);

            Cappuccino c1 = new Cappuccino("mogyoros", 350, 4, "sok tejjel", true);
			Console.WriteLine(c1);

			c1.Arnoveles(50);
			Console.WriteLine(c1);
			c1.Arnoveles();
			Console.WriteLine(c1);
		}
    }
}
