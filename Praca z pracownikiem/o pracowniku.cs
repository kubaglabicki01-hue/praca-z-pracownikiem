using System;
using System.Collections.Generic;
using System.Text;

namespace praca_z_pracownikiem
{
    internal class Pracownik
    {
        public Pracownik(string imie, string nazwisko, int wiek, double wzrost)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Wiek = wiek;
            Wzrost = wzrost;
        }

        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public int Wiek { get; set; }
        public double Wzrost { get; set; }
    }
}
