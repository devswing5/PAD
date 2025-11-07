using System;

namespace HelloWorld
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("Hello World!");    

      Console.Write("Podaj swoje imie: ");
      string imie = Console.ReadLine();
      Console.WriteLine($"Witaj, {imie}!");
      Console.WriteLine("Twoje imie to"+ imie);

      Console.WriteLine("Podaj pierwsza liczbe calkowita: ");
      int liczba1 = int.Parse(Cosole.ReadLine());
      
      Console.WriteLine("Podaj druga liczbe calkowita: ");
      int liczba1 = int.Parse(Cosole.ReadLine());

      int suma = liczba1 + liczba2;
      Console.WriteLine($"Suma tych lizb to: {suma}");

    Console.WriteLine("Wybierz dzialanie: 1-mnozenie, 2-dzielenie, 3-odejmowanie");
    string wybor = Console.Readline()
    
    switch (wybor)
    {
        case "1":
        Console.WriteLine($"Wynik mnozenia: {liczba1 * liczba2}");
        break;
        case "2":
        if(liczba2 !=0)
        Console.WriteLine($"Wynik dzielenia to: {(double) liczba1 / liczba 2}");
        break;
        case "3":
        Console.WriteLine($"Wynik odejmowania to: {liczba1 - liczba2}");
        break;
        default:
        Console.WriteLine("Nieprawidlowy wybor");
        break;
    }
      Console.Readkey();
    }
  }
}