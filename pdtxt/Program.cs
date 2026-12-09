using System.Reflection.Metadata.Ecma335;
using static System.Net.Mime.MediaTypeNames;

string path = Path.Combine(AppContext.BaseDirectory, "log.txt");

int infoskaits = 0;
int warningskaits = 0;
int errorskaits = 0;
string garakais = "";
List<string> errorlist = new List<string>();

if (File.Exists(path))
{
    string[] lines = File.ReadAllLines(path);
    for (int i = 0; i < lines.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {lines[i]}");
    }
}

int skaits = File.ReadLines("log.txt").Count();
Console.WriteLine("Līnīju skaits: " + skaits);

foreach (string line in File.ReadLines("log.txt"))
{
    if (line.Contains("INFO"))
    {
        infoskaits++;
    }
    else if (line.Contains("WARNING"))
    {
        warningskaits++;
    }
    else if (line.Contains("ERROR"))
    {
        errorskaits++;
    }


    string[] parts = line.Split(':');

    if (parts.Length > 1)
    {
        string message = parts[1].Trim();


        if (message.Length > garakais.Length)
        {
            garakais = message;
        }
    }
   
    if (line.Contains("ERROR"))
    {
        
        errorlist.Add(line);
        
    }

}
File.WriteAllLines("errors.txt", errorlist);
Console.WriteLine("INFO skaits: " + infoskaits);
Console.WriteLine("ERROR skaits: " + errorskaits);
Console.WriteLine("WARNING skaits: " + warningskaits);


Console.WriteLine("Garākā līnīja: " + garakais);


