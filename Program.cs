using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;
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

Console.WriteLine("\nÖsszesített statisztika:");
int telj = adatok.Sum(x => x.FizetendoOsszeg());
Console.WriteLine($"Szálloda teljes bevétele: {telj} Ft");
int mini = adatok.Min(x => x.EjszakakSzama);
int maxi = adatok.Max(x => x.EjszakakSzama);
Console.WriteLine($"Legrövidebb tartózkodás: {mini} éjszaka, leghosszabb tartózkodás: {maxi} éjszaka");
double avg = adatok.Average(x => x.EjszakakSzama);
Console.WriteLine($"Átlagos tartózkodási idő: {avg:F1} éjszaka");
Foglalas leg = adatok.MaxBy(x => x.FizetendoOsszeg());
Console.WriteLine($"Legtöbbet fizető vendég: {leg.VendegNev} ({leg.FizetendoOsszeg()} Ft)");
int well = adatok.Count(x => x.WellenessCsomag == true);
Console.WriteLine($"Wellness csomagos foglalások száma: {well} db");
Console.WriteLine("\nLAKOSZTALY foglalások:");
var fog = adatok.Where(x => x.SzobaTipus == "LAKOSZTALY");
foreach(Foglalas sz in fog)
{
    Console.WriteLine($"{sz.VendegNev} ({sz.EjszakakSzama} éjszaka)");
}

Console.WriteLine("\nEldöntés:");
int nagy = adatok.Count(x => x.FizetendoOsszeg() >= 200000);
if (nagy > 0)
{
    Console.WriteLine($"Volt 200 000 Ft feletti foglalás: Igen");

}
else
{
    Console.WriteLine($"Volt 200 000 Ft feletti foglalás: Nem");
}
Console.WriteLine($"Volt 200 000 Ft feletti foglalás: {(adatok.Max(a=>a.FizetendoOsszeg()>=200000) ? "igen" : "nem" )}");