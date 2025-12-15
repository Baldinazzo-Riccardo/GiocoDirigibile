using GiocoDirigibile;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Inizio gioco dirigibile! Premi un tasto per continuare...");
        Console.ReadKey();

        Gestore gestore = new Gestore();

        gestore.Messaggio += WriteMessaggio;

        gestore.InizioGame();
    }

    private static void WriteMessaggio(object? o, MessaggioEventArgs s)
    {
        Console.WriteLine(s.mes);
    }
}