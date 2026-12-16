namespace GIK299_L2_Labbgrupp61;

class Program
{
    static void Main(string[] args)
    {
        // Skapar objektet och fyller maj-arrayen via konstruktorn
        TemperaturData data = new TemperaturData();

        // Skriver ut alla 31 dagarna från TemperaturData.cs
        Console.WriteLine("\n--- Alla dagar i maj ---");
        data.VisaAllaDagar();
        
        data.VisaDagarOverTroskelvarde();
        
        Console.WriteLine("\n--- Sök en dag ---");
        data.SokDagMedGrannar();

        // Skickar med arrayen till TemperaturStatistik och anropar metoden
        TemperaturStatistik stat = new TemperaturStatistik(data.majTemp);
        
        Console.WriteLine("\n--- Sorterade temperaturer ---");
        stat.VisaSorterat(true);
        
        Console.WriteLine("\n--- Vanligaste temperatur ---");
        stat.VisaVanligasteTemperatur();

        Console.WriteLine("\n--- Median ---");
        stat.VisaMedian();

        Console.WriteLine("\n--- Högsta temperatur ---");
        stat.VisaHogstaTemperatur();
        
        Console.WriteLine("\n--- Lägsta temperatur ---");
        stat.VisaLagstaTemperatur();
        
        Console.WriteLine("\n--- Medeltemperatur ---");
        stat.VisaMedeltempertur();
        
        Console.WriteLine("\n--- Lägsta temperatur ---");






    }
}