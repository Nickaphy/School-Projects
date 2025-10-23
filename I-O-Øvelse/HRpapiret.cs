using System.IO;
class Program
{
    static void Main()
    {
        string filepath = Path.Combine(Directory.GetCurrentDirectory(), "MedarbejderData");
        //Modtager og retur arrayet, og kalder MedArbejderData metoden
        Medarbejder[] alleMedArbejdere = Medarbejder.MedarbejderData(filepath);
        string filsti = SlutFil();
        Udregner(alleMedArbejdere, filsti);
    }

    static string SlutFil()
    {
        return Path.Combine(Directory.GetCurrentDirectory(), "LønUdregning");
    }

    static void Udregner(Medarbejder[] alleMedArbejdere, string filsti)
    {
        //Tømmer filen, fordi vi appender og ikke writer, ville genkørsel af programmet ellers give dubletter
        File.WriteAllText(filsti, "");

        foreach (Medarbejder medarbejder in alleMedArbejdere)
        {
            double løn = medarbejder.antalTimer * medarbejder.timeLøn;
            File.AppendAllText(filsti, medarbejder.medarbejderNavn + " har en løn på: " + løn + " kr." + "\n");
        }

    }
}

public class Medarbejder
{
    public string medarbejderNavn;
    public double antalTimer;
    public double timeLøn;


    public static Medarbejder[] MedarbejderData(string filepath)
    {
        //En ny medarbejder for hver linje i filen
        string[] linjer = File.ReadAllLines(filepath);
        //Nyt array med samme længde som linjer i filen
        Medarbejder[] medarbejdere = new Medarbejder[linjer.Length];
        for (int i = 0; i < linjer.Length; i++)
        {
            //Splitter hver linje ved komma
            string[] dele = linjer[i].Split(',');
            //Laver nyt medarbejder objekt
            Medarbejder medarbejder = new Medarbejder();
            //MedarbejderNavn = splittet linje index 0 (Trim fjerner mellemrum)
            medarbejder.medarbejderNavn = dele[0].Trim();
            //AntalTimer = splitter linje index 1 parser fra string til double og fjerner mellemrum
            medarbejder.antalTimer = double.Parse(dele[1].Trim());
            //Timeløn = splitter linje index 2 parser fra string til double og fjerner mellemrum
            medarbejder.timeLøn = double.Parse(dele[2].Trim());
            //Gemmer medarbejder objekt i array
            medarbejdere[i] = medarbejder;
        }
        return medarbejdere;
    }
}





