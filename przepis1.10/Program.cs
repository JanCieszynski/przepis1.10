class Program
{
	static void Main(string[] args)
	{
		Przepis przepis1 = new Przepis("Szakszuka","Jajka,Pomidor,cebula, kmin rzymski, pieprz","Ugotuj pomidory, wylej je na patelnie, dodaj cebulu, zrob miejsca na jajka, takie wyrwy malutkie, nastepnie w nie wlej surowe jajko, i zakryj patelnie do momentu az sie nie zetna",20,2,"Sniadanie");
		przepis1.DodajDoListyZakupow();
		przepis1.Ugotuj();
		przepis1.Ocen(10);
		przepis1.PodzielSie();
	}
}