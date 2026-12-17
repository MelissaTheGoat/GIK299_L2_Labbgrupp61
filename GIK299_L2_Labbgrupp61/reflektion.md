
# Reflektion – Labb 2 (Grupp 61)

Melissa skriver här:

1. Vad händer om Disa vill analysera flera månader?
* Eftersom programmet använder en endimensionell array (`int[31]`) 
är den låst till exakt 31 platser och saknar information om vilken månad eller 
vilket år temperaturerna tillhör. Om Disa vill analysera flera månader hade vi behövt 
skapa en separat array för varje månad, använda en tvådimensionell array (t.ex. `int[12, 31]`) eller
byta till en mer flexibel datastruktur som en `List` med objekt som innehåller både datum och temperatur.

2. Vad händer om Disa vill lägga till dagar i efterhand?
* En array i C# har en fast storlek som bestäms när den skapas, 
vilket gör att det inte går att lägga till fler platser i efterhand 
om man vill fylla på med ny data löpande. För att lägga till fler element 
måste man skapa en helt ny, större array och kopiera över alla gamla värden. 
En `List<int>` hade varit smidigare här eftersom den växer automatiskt.

vi använde `int.TryParse` tillsammans med `while` och `if`-satser så att programmet inte kraschar om användaren matar in bokstäver eller dagnummer utanför intervallet 1–31. 
Eftersom arrayen är nollindexerad (`0–30`) medan dagarna är `1–31` räknade jag om inmatad dag med `dag - 1`, och lade in kontroller för dag 1 och dag 31 så att programmet inte försöker läsa utanför arrayens gränser.





3. Vilka begränsningar stöter vi på med en datastruktur av fast storlek?

Vår array majTemp har exakt 31 platser och alla platser har ett värde. 
Storleken av arrayen måste bestämmas när den skapas. En begränsning vi märkte är att det blir svårt att spara 
resultat när man vet inte hur många resultat man får. T.ex vi vet inte hur många dagar som har den högsta temperaturen.
Så vi kunde inte skapa en array med rätt storlek för de. Vi fixa det med HittaDagar.
Och för att inte ändra den originala arrayen så använde vi Clone och en array med dagnummer. 
Möjligtvist så hade en lista varit en annan bra lösning för att fixa det.