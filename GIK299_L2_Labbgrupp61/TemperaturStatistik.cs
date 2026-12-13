namespace GIK299_L2_Labbgrupp61;
public class TemperaturStatistik
{
    private readonly int[] temperaturer;
    public TemperaturStatistik(int[]temperaturer)
    {
        this.temperaturer = temperaturer;
    }
    public void VisaMedeltempertur()
    {
        int summa = 0;
        foreach (int temp in temperaturer)
        {
            summa += temp;
        }
        double medel = (double)summa / temperaturer.Length; //använder double för int delat med int tappar decimaler
        Console.WriteLine($"Medeltemperatur i maj: {medel:F1}C");
        }
        public void VisaLagstaTemperatur()
        {
            int lagsta = HittaLagsta();
            Console.WriteLine($"Lagsta temperatur i maj: {lagsta}C ({HittaDagar(lagsta)}) ");
        }
        public void VisaMedian()
        {
            int[] sorterade = (int[])temperaturer.Clone(); //använder Clone för att inte ändra original arrayen
            Array.Sort(sorterade);

            int mitten = sorterade.Length /2;
            double median;
            if (sorterade.Length % 2 == 1)
            {
                median = sorterade[mitten];
            }
            else
            {
                median = (sorterade[mitten - 1] + sorterade[mitten]) / 2.0;
            }
            Console.WriteLine($"Mediantemperatur i maj: {median:0.#}C");
        }
        public void VisaSorterat(bool stigande)
        {
            int[] sorteradeTemp = (int[])temperaturer.Clone();
            int[] dagar = new int [temperaturer.Length];
            for(int i = 0; i < dagar.Length; i++)
            {
                dagar[i] = i + 1;
            }
            Array.Sort(sorteradeTemp, dagar);
            if(!stigande)
            {
                Array.Reverse(dagar);
            }
            string ordning = stigande ? "stigande" : "fallande";
            Console.WriteLine($"Temperaturer i maj, sorterade i {ordning} ordning");
            foreach (int dag in dagar)
            {
                Console.WriteLine($"Dag {dag}: {temperaturer[dag - 1]}C");
            }
        }
        public void VisaVanligasteTemperatur()
        {
            int flest = 0;
            foreach (int temp in temperaturer)
            {
                int antal = RaknaForekomster(temp);
                if(antal > flest)
                {
                    flest = antal;
                }
            }
            if (flest == 1)
            {
                Console.WriteLine("Ingen temperatur förekommer mer än en gång i maj.");
                return;
            }
            Console.WriteLine($"Vanligast förekommande temperatur i maj (förekommer {flest} gången): ");
            int lagsta = HittaLagsta();
            int hogsta = HittaHogsta();
            for (int temp = lagsta; temp <= hogsta; temp++) //skriver ut de vanligaste temperaturerna
            {
                if(RaknaForekomster(temp) == flest)
                {
                    Console.WriteLine($"{temp}C ({HittaDagar(temp)})");
                }
            }
        }
        private int HittaHogsta() //går igenom alla dagar i maj för att hitta den högsta temperaturen
        {
            int hogsta = temperaturer[0];
            foreach (int temp in temperaturer)
            {
                if (temp > hogsta)
                {
                    hogsta = temp;
                }
            }
            return hogsta;
        }
        private int HittaLagsta() //går igenom alla dagar i maj för att hitta den lägsta temperaturen
        {
            int lagsta = temperaturer [0];
            foreach (int temp in temperaturer)
            {
                if (temp < lagsta)
                {
                    lagsta = temp; 
                }
            }
            return lagsta;
        }
        private int RaknaForekomster(int temperatur)
        {
            int antal = 0;
            foreach (int temp in temperaturer)
            {
                if (temp == temperatur)
                {
                    antal++;
                }
            }
            return antal;
        }
        private string HittaDagar(int temperatur) // ger en sträng med dagarna som har den angivna temperaturen
        {
            string dagar = "";
            for(int i = 0; i < temperaturer.Length; i++)
            {
                if(temperaturer[i] == temperatur)
                {
                    if (dagar != "")
                    {
                        dagar += ", "; // om det finns flera dagar så läggs till en kommatecken för bättre läsbarhet
                    }
                    dagar += $"dag {i + 1}";
                }
            }
            return dagar;
        }
    }




