using System;
using System.Collections.Generic;
using System.Text;

namespace WellnessSzalloda
{
    public class Foglalas
    {
        public string VendegNev {  get; set; }
        public string SzobaTipus { get; set; }
        public int EjszakakSzama { get; set; }
        public int VendegekSzama { get; set; }
        public bool WellenessCsomag { get; set; }


        public Foglalas(string sor)
        {
            string[] darabol = sor.Split(';');
            VendegNev = darabol[0];
            SzobaTipus = darabol[1];
            EjszakakSzama = int.Parse(darabol[2]);
            VendegekSzama = int.Parse((darabol[3]));
            WellenessCsomag = bool.Parse(darabol[4]);
        }

        public int FizetendoOsszeg()
        {
            int szobasz = 0;
            int wellnessnelkul = 0;
            if (SzobaTipus == "STANDARD")
            {
                szobasz = 22000 * EjszakakSzama;
            }
            else if (SzobaTipus == "LAKOSZTALY")
            {
                szobasz = 38000 * EjszakakSzama;
            }
            if (WellenessCsomag == true)
            {
                szobasz += 4500 * (EjszakakSzama * VendegekSzama);
            }
            else if(WellenessCsomag == false)
            {
                wellnessnelkul = szobasz;
            }
            double vegossz = 0;
            if (EjszakakSzama >= 5)
            {
               vegossz=szobasz * 0.90;
            }
            else
            {
                vegossz = szobasz;
            }
            
            return (int)vegossz;
        }
        public override string ToString()
        {
            string ivh = "";
            if (WellenessCsomag == true)
            {
                ivh = "Wellnessel";
            }
            else
            {
                ivh = "Wellness nélkül";
            }
            return $"{VendegNev} ({SzobaTipus}): {EjszakakSzama} éjszaka, {VendegekSzama} fő [{ivh}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }

}
