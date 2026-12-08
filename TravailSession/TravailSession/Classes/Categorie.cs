using System;
using System.Collections.Generic;
using System.Text;

namespace TravailSession.Classes
{
    class Categorie
    {
        public int Id { get; set; }
        public string Nom { get; set; }

        public override string ToString()
        {
            return Nom;
        }
    }
}
