using System.Collections.Generic;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
    if(string.IsNullOrWhiteSpace(line))
    {
        continue;
    }
    string[] parts = line.Split(':', 2);
    string type = parts[0].Trim();

    if (type == "INFO")
    {
        infoskaits++;
        
    }


    else if (type == "WARNING")
    {
        warningskaits++;
    }
    else if (type == "ERROR")
    {
        errorskaits++;
        errorlist.Add(line);
    }

    if(parts.Length > 1)
    {
        string message = parts[1].Trim();
        if (message.Length > garakais.Length)
        {
            garakais = message;
        }

    }

}
File.WriteAllLines("errors.txt", errorlist);
Console.WriteLine("INFO skaits: " + infoskaits);
Console.WriteLine("ERROR skaits: " + errorskaits);
Console.WriteLine("WARNING skaits: " + warningskaits);


Console.WriteLine("Garākā līnīja: " + garakais);


