using Microsoft.EntityFrameworkCore;

namespace apigyaki2
{
    public class Bicycle
    {
        public int Id { get; set; }
        public string Nev { get; set; }
        public string Azonosito { get; set; }
        public int Kora { get; set; }
        public int Kperc { get; set; }
        public int Vora { get; set; }
        public int Vperc { get; set; }
        public double bevetelszamolas()
        {
            TimeOnly kezdes = new TimeOnly(Kora, Kperc);
            TimeOnly vegzes = new TimeOnly(Vora, Vperc);
            var fizetseg = (vegzes - kezdes).TotalMinutes/30;
            double penz = Math.Round(fizetseg)*1000;
            return penz;
        }
    }
}
