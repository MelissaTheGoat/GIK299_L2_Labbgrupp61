namespace GIK299_L2_Labbgrupp61;

public class TemperaturData

{
    public int[] majTemp = new int[31];
    
    //Låda 1: Konstruktion (fyller arrayen)
    public TemperaturData()
    {
        Random slump = new Random();

        for (int i = 0; i < majTemp.Length; i++)
        {
            majTemp[i] = slump.Next(8, 25); // Slumpar 8–24 grader
        }
    }
    
    // Låda 2: nya metod (skriver ut alla dagar)
    public void VisaAllaDagar()
    {
        for (int i = 0; i < majTemp.Length; i++)
        {
            Console.WriteLine($"Dag {i + 1}: {majTemp[i]}°C");
        }
    }
}