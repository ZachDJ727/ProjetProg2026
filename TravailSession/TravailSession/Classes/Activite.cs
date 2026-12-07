using System;
using System.Collections.Generic;
using System.Text;

namespace TravailSession.Classes
{
    class Activite
    {
        public int Id { get; set; }
        public int IdCategorie { get; set; }
        public string Nom { get; set; }
        public string Categorie { get; set; }
        public string UrlImage { get; set; }
        public decimal Cout { get; set; }
        public decimal Prix { get; set; }
        public string Moyenne { get; set; }

        public string TextePrix => Prix.ToString("0.00") + " $";
        public string TexteMoyenne => Moyenne == "" ? "Aucune évaluation" : Moyenne + " / 5";
    }
}
