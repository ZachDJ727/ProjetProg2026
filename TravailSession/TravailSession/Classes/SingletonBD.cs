using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Text;

namespace TravailSession.Classes
{
    class SingletonBD
    {
        private string connectionString;
        private ObservableCollection<Categorie> listeCategories;

        private static SingletonBD instance = null;

        public string Administrateur { get; private set; }
        public Adherent AdherentConnecte { get; private set; }
        public bool EstAdmin => Administrateur != null;
        public bool EstConnecte => EstAdmin || AdherentConnecte != null;

        private SingletonBD()
        {
            connectionString = "Server=cours.cegep3r.info;Port=3306;Database=a2026_420335-345ri_eq17;Uid=2189750;Pwd=2189750;";
            listeCategories = new ObservableCollection<Categorie>();
        }

        public static SingletonBD getInstance()
        {
            if (instance == null)
                instance = new SingletonBD();
            return instance;
        }

        public ObservableCollection<Categorie> ListeCategories => listeCategories;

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

        // Catégories
        public async Task chargerCategories()
        {
            if (!EstAdmin)
                return;

            List<Categorie> tempListe = new List<Categorie>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM categorie ORDER BY nom";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Categorie categorie = new Categorie
                {
                    Id = r.GetInt32("id_categorie"),
                    Nom = r.GetString("nom")
                };
                tempListe.Add(categorie);
            }

            listeCategories.Clear();
            foreach (Categorie categorie in tempListe)
            {
                listeCategories.Add(categorie);
            }
        }

        public async Task<int> verifierDoublonCategorie(string nom, int id)
        {
            if (!EstAdmin)
                return 0;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT COUNT(*) FROM categorie WHERE nom = @nom AND id_categorie <> @id";
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@id", id);

            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();

            if (res is not null)
                return Convert.ToInt32(res);
            else
                return 0;
        }

        public async Task<int> verifierUtilisationCategorie(int id)
        {
            if (!EstAdmin)
                return 0;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT COUNT(*) FROM activite WHERE id_categorie = @id";
            commande.Parameters.AddWithValue("@id", id);

            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();

            if (res is not null)
                return Convert.ToInt32(res);
            else
                return 0;
        }

        public async Task<bool> ajouterCategorie(string nom)
        {
            if (!EstAdmin)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "INSERT INTO categorie (nom) VALUES (@nom)";
            commande.Parameters.AddWithValue("@nom", nom);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                int id = Convert.ToInt32(commande.LastInsertedId);
                Categorie categorie = new Categorie { Id = id, Nom = nom };
                listeCategories.Add(categorie);
            }
            return i > 0;
        }

        public async Task<bool> modifierCategorie(int id, string nom)
        {
            if (!EstAdmin)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "UPDATE categorie SET nom = @nom WHERE id_categorie = @id";
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@id", id);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Categorie categorie = listeCategories.FirstOrDefault(x => x.Id == id);
                if (categorie != null)
                {
                    int index = listeCategories.IndexOf(categorie);
                    listeCategories[index] = new Categorie { Id = id, Nom = nom };
                }
            }
            return i > 0;
        }

        public async Task<bool> supprimerCategorie(int id)
        {
            if (!EstAdmin)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "DELETE FROM categorie WHERE id_categorie = @id";
            commande.Parameters.AddWithValue("@id", id);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Categorie categorie = listeCategories.FirstOrDefault(x => x.Id == id);
                if (categorie != null)
                {
                    listeCategories.Remove(categorie);
                }
            }
            return i > 0;
        }






    }
}
