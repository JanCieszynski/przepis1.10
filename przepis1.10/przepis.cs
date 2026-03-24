using System;

class Przepis
{
	public string Nazwa;
	public string Skladniki;
	public string Instrukcje;
	public int Czas_przygotowania; 
	public int Ilosc_porcji;
	public string Kategoria;
	private int Ocena;

	public Przepis(string nazwa, string skladniki, string instrukcje, int czas_przygotowania, int ilosc_porcji, string kategoria)
	{
		this.Nazwa = nazwa;
		this.Skladniki = skladniki;
		this.Instrukcje = instrukcje;
		this.Czas_przygotowania = czas_przygotowania;
		this.Ilosc_porcji = ilosc_porcji;
		this.Kategoria = kategoria;
        Ocena = 0;
	}

	public void DodajDoListyZakupow()
	{
		Console.WriteLine("Dodano" + Nazwa + " do listy zakupow");
	}

	public void Ugotuj()
	{
		Console.WriteLine("Rozpoczeto gotowanie potrawy " + Nazwa);
	}
	public void Ocen(int opinia)
	{
		Ocena = opinia;
		Console.WriteLine("Przepis oceniony na " + Ocena + " gwiazdek");
	}

	public void PodzielSie()
	{
		Console.WriteLine("Udostepniono przepis");
	}
}