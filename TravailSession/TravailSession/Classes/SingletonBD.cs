using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace TravailSession.Classes
{
    class SingletonBD
    {
        private string connectionString;
        private static SingletonBD instance = null;

        public string Administrateur { get; private set; }
        public Adherent AdherentConnecte { get; private set; }
        public bool EstAdmin => Administrateur != null;
        public bool EstConnecte => EstAdmin || AdherentConnecte != null;

        private SingletonBD()
        {
            connectionString = "Server=cours.cegep3r.info;Port=3306;Database=a2026_420335-345ri_eq17;Uid=2189750;Pwd=2189750;";
        }

        public static SingletonBD getInstance()
        {
            if (instance == null)
                instance = new SingletonBD();
            return instance;
        }

        public void deconnecter()
        {
            Administrateur = null;
            AdherentConnecte = null;
        }

        public async Task<bool> connecterAdmin(string nom, string motDePasse)
        {
            if (EstConnecte || System.Text.Encoding.UTF8.GetByteCount(motDePasse) > 72)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT mot_de_passe_hache FROM administrateur WHERE nom_utilisateur = @nom";
            commande.Parameters.AddWithValue("@nom", nom);
            await con.OpenAsync();
            var resultat = await commande.ExecuteScalarAsync();
            if (resultat == null || !BCrypt.Net.BCrypt.Verify(motDePasse, resultat.ToString()) || EstConnecte)
                return false;

            Administrateur = nom;
            return true;
        }

        public async Task<bool> connecterAdherent(string numero)
        {
            if (EstConnecte)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM adherent WHERE numero_identification = @numero";
            commande.Parameters.AddWithValue("@numero", numero);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            if (!await r.ReadAsync() || EstConnecte)
                return false;

            AdherentConnecte = new Adherent
            {
                Id = r.GetInt32("id_adherent"),
                Prenom = r.GetString("prenom"),
                Nom = r.GetString("nom"),
                Numero = r.GetString("numero_identification")
            };
            return true;
        }








    }
}
