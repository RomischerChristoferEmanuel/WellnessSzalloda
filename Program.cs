using WellnessSzalloda;
List<Foglalas>adatok=new List<Foglalas>();
Console.WriteLine("Rögzített szállodai foglalások:");
foreach(string sor in File.ReadAllLines("foglalasok.txt").Skip(1))
{
    adatok.Add(new Foglalas(sor));
}
foreach(Foglalas aktualis in adatok)
{
    Console.WriteLine(aktualis);
}