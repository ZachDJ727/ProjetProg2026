using System;
using System.Collections.Generic;
using System.Text;

namespace TravailSession.Classes
{
    class Seance
    {
        public int Id { get; set; }
        public int IdActivite { get; set; }
        public string NomActivite { get; set; }
        public DateTime Debut { get; set; }
        public DateTime Fin { get; set; }
        public int Capacite { get; set; }
        public int NombreInscrits { get; set; }
        public int PlacesDisponibles => Capacite - NombreInscrits;
        public string Horaire => $"{Debut:dddd d MMMM yyyy}  de  {Debut:HH:mm} à {Fin:HH:mm}";
        public string TextePlaces => $"{PlacesDisponibles} places libres sur {Capacite}";
    }
}
