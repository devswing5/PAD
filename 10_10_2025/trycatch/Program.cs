using System;

class Program
{
    static void Main()
    {
        try
        {
            int x = 10;
            int y = 0;
            int result = x / y;
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Błąd próba dzielenia przez zero!");
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.Source);
            Console.WriteLine(ex.StackTrace);
        }

}