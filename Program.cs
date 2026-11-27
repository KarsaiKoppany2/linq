using linq;

List<Auto> autok = new List<Auto>();

if (File.Exists("autok.txt")) 
{
    foreach(string sor in File.ReadLines("autok.txt")) 
    {
        if (!string.IsNullOrWhiteSpace(sor)) 
        {
            Auto auto = new Auto(sor);
            autok.Add(auto);
            Console.WriteLine(auto);
        }
    }
}