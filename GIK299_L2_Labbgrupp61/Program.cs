namespace GIK299_L2_Labbgrupp61;

class Program
{
    static void Main(string[] args)
    {
        // Skapar objektet och fyller maj-arrayen via konstruktorn
        TemperaturData data = new TemperaturData();

        // Skriver ut alla 31 dagarna från TemperaturData.cs
        data.VisaAllaDagar();  
    }
}