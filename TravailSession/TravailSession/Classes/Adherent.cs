using System;
using System.Collections.Generic;
using System.Text;

namespace TravailSession.Classes
{
    class Adherent
    {
        public int Id { get; set; }
        public string Numero { get; set; }
        public string Prenom { get; set; }
        public string Nom { get; set; }
        public string Adresse { get; set; }
        public DateTime DateNaissance { get; set; }

        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - DateNaissance.Year;
                if (DateNaissance.AddYears(age) > DateTime.Today)
                    age--;
                return age;
            }
        }

        public string NomComplet => Prenom + " " + Nom;
    }
}
