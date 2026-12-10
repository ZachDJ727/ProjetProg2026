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
        private ObservableCollection<Activite> listeActivites;
        private ObservableCollection<Seance> listeSeances;
        private ObservableCollection<string> listeParticipants;

        private static SingletonBD instance = null;

        public string Administrateur { get; private set; }
        public Adherent AdherentConnecte { get; private set; }
        public bool EstAdmin => Administrateur != null;
        public bool EstConnecte => EstAdmin || AdherentConnecte != null;

        private SingletonBD()
        {
            connectionString = "Server=cours.cegep3r.info;Port=3306;Database=a2026_420335-345ri_eq17;Uid=2189750;Pwd=2189750;";
            listeCategories = new ObservableCollection<Categorie>();
            listeActivites = new ObservableCollection<Activite>();
            listeSeances = new ObservableCollection<Seance>();
            listeParticipants = new ObservableCollection<string>();
        }

        public static SingletonBD getInstance()
        {
            if (instance == null)
                instance = new SingletonBD();
            return instance;
        }

        public ObservableCollection<Categorie> ListeCategories => listeCategories;
        public ObservableCollection<Activite> ListeActivites => listeActivites;
        public ObservableCollection<Seance> ListeSeances => listeSeances;
        public ObservableCollection<string> ListeParticipants => listeParticipants;

        public void deconnecter()
        {
            Administrateur = null;
            AdherentConnecte = null;
        }

        public async Task<bool> connecterAdmin(string nom, string motDePasse)
        {
            if (EstConnecte)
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
            if (!await r.ReadAsync())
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


        // Activités
        public async Task chargerActivites()
        {
            List<Activite> tempListe = new List<Activite>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"SELECT a.*, c.nom AS categorie,
                                   ROUND(AVG(i.note_appreciation), 2) AS moyenne
                                   FROM activite a
                                   JOIN categorie c ON a.id_categorie = c.id_categorie
                                   LEFT JOIN seance s ON s.id_activite = a.id_activite
                                   LEFT JOIN inscription i ON i.id_seance = s.id_seance
                                   GROUP BY a.id_activite, a.id_categorie, a.nom, a.url_image, a.cout_organisation_par_client, a.prix_vente_par_client, c.nom
                                   ORDER BY a.nom";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Activite activite = new Activite
                {
                    Id = r.GetInt32("id_activite"),
                    IdCategorie = r.GetInt32("id_categorie"),
                    Nom = r.GetString("nom"),
                    Categorie = r.GetString("categorie"),
                    UrlImage = r.GetString("url_image"),
                    Cout = (decimal)r["cout_organisation_par_client"],
                    Prix = (decimal)r["prix_vente_par_client"],
                    Moyenne = r["moyenne"].ToString()
                };
                tempListe.Add(activite);
            }

            listeActivites.Clear();
            foreach (Activite activite in tempListe)
            {
                listeActivites.Add(activite);
            }
        }

        public async Task<bool> ajouterActivite(Activite activite)
        {
            if (!EstAdmin)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"INSERT INTO activite (id_categorie, nom, url_image,
                            cout_organisation_par_client, prix_vente_par_client)
                            VALUES (@categorie, @nom, @image, @cout, @prix)";
            commande.Parameters.AddWithValue("@categorie", activite.IdCategorie);
            commande.Parameters.AddWithValue("@nom", activite.Nom);
            commande.Parameters.AddWithValue("@image", activite.UrlImage);
            commande.Parameters.AddWithValue("@cout", activite.Cout);
            commande.Parameters.AddWithValue("@prix", activite.Prix);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                activite.Id = Convert.ToInt32(commande.LastInsertedId);
                listeActivites.Add(activite);
            }
            return i > 0;
        }

        public async Task<bool> modifierActivite(Activite activite)
        {
            if (!EstAdmin)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"UPDATE activite SET id_categorie = @categorie, nom = @nom,
                            url_image = @image, cout_organisation_par_client = @cout,
                            prix_vente_par_client = @prix WHERE id_activite = @id";
            commande.Parameters.AddWithValue("@categorie", activite.IdCategorie);
            commande.Parameters.AddWithValue("@nom", activite.Nom);
            commande.Parameters.AddWithValue("@image", activite.UrlImage);
            commande.Parameters.AddWithValue("@cout", activite.Cout);
            commande.Parameters.AddWithValue("@prix", activite.Prix);
            commande.Parameters.AddWithValue("@id", activite.Id);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Activite ancien = listeActivites.FirstOrDefault(x => x.Id == activite.Id);
                if (ancien != null)
                {
                    int index = listeActivites.IndexOf(ancien);
                    activite.Moyenne = ancien.Moyenne;
                    listeActivites[index] = activite;
                }
            }
            return i > 0;
        }

        public async Task<bool> supprimerActivite(int id)
        {
            if (!EstAdmin)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "DELETE FROM activite WHERE id_activite = @id";
            commande.Parameters.AddWithValue("@id", id);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Activite activite = listeActivites.FirstOrDefault(x => x.Id == id);
                if (activite != null)
                {
                    listeActivites.Remove(activite);
                }
            }
            return i > 0;
        }


        // Séances
        public async Task chargerSeances(int idActivite)
        {
            List<Seance> tempListe = new List<Seance>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"SELECT s.*, a.nom, COUNT(i.id_adherent) AS inscrits
                                     FROM seance s
                                     JOIN activite a ON a.id_activite = s.id_activite
                                     LEFT JOIN inscription i ON i.id_seance = s.id_seance
                                     WHERE s.id_activite = @idActivite
                                     GROUP BY s.id_seance, s.id_activite, s.date_heure_debut, s.date_heure_fin, s.capacite, a.nom
                                     ORDER BY s.date_heure_debut";
            commande.Parameters.AddWithValue("@idActivite", idActivite);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Seance seance = new Seance
                {
                    Id = r.GetInt32("id_seance"),
                    IdActivite = r.GetInt32("id_activite"),
                    NomActivite = r.GetString("nom"),
                    Debut = r.GetDateTime("date_heure_debut"),
                    Fin = r.GetDateTime("date_heure_fin"),
                    Capacite = r.GetInt32("capacite"),
                    NombreInscrits = r.GetInt32("inscrits")
                };
                tempListe.Add(seance);
            }

            listeSeances.Clear();
            foreach (Seance seance in tempListe)
            {
                listeSeances.Add(seance);
            }
        }

        public async Task chargerParticipants(int idSeance)
        {
            if (!EstAdmin)
                return;

            List<string> tempListe = new List<string>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"SELECT a.prenom, a.nom, a.numero_identification
                                     FROM adherent a JOIN inscription i ON i.id_adherent = a.id_adherent
                                     WHERE i.id_seance = @idSeance
                                     ORDER BY a.nom, a.prenom";
            commande.Parameters.AddWithValue("@idSeance", idSeance);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                tempListe.Add(r.GetString("prenom") + " " + r.GetString("nom"));
            }

            listeParticipants.Clear();
            foreach (string ligne in tempListe)
            {
                listeParticipants.Add(ligne);
            }
        }

        public async Task<bool> ajouterSeance(Seance seance)
        {
            if (!EstAdmin)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"INSERT INTO seance (id_activite, date_heure_debut, date_heure_fin, capacite)
                             VALUES (@activite, @debut, @fin, @capacite)";
            commande.Parameters.AddWithValue("@debut", seance.Debut);
            commande.Parameters.AddWithValue("@fin", seance.Fin);
            commande.Parameters.AddWithValue("@capacite", seance.Capacite);
            commande.Parameters.AddWithValue("@activite", seance.IdActivite);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                seance.Id = Convert.ToInt32(commande.LastInsertedId);
                listeSeances.Add(seance);
            }
            return i > 0;
        }

        public async Task<bool> modifierSeance(Seance seance)
        {
            if (!EstAdmin)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"UPDATE seance SET date_heure_debut = @debut, date_heure_fin = @fin, capacite = @capacite
                            WHERE id_seance = @id AND @capacite >= (SELECT COUNT(*) FROM inscription WHERE id_seance = @id)";
            commande.Parameters.AddWithValue("@debut", seance.Debut);
            commande.Parameters.AddWithValue("@fin", seance.Fin);
            commande.Parameters.AddWithValue("@capacite", seance.Capacite);
            commande.Parameters.AddWithValue("@id", seance.Id);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Seance ancien = listeSeances.FirstOrDefault(x => x.Id == seance.Id);
                if (ancien != null)
                {
                    int index = listeSeances.IndexOf(ancien);
                    seance.NombreInscrits = ancien.NombreInscrits;
                    listeSeances[index] = seance;
                }
            }
            return i > 0;
        }

        public async Task<bool> supprimerSeance(int id)
        {
            if (!EstAdmin)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "DELETE FROM seance WHERE id_seance = @id";
            commande.Parameters.AddWithValue("@id", id);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Seance seance = listeSeances.FirstOrDefault(x => x.Id == id);
                if (seance != null)
                {
                    listeSeances.Remove(seance);
                }
            }
            return i > 0;
        }


        // Inscriptions et évaluations
        public async Task<int> chercherInscription(int idActivite)
        {
            if (AdherentConnecte == null)
                return 0;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"SELECT i.id_seance FROM inscription i
                                     JOIN seance s ON s.id_seance = i.id_seance
                                     WHERE s.id_activite = @idActivite AND i.id_adherent = @id";
            commande.Parameters.AddWithValue("@idActivite", idActivite);
            commande.Parameters.AddWithValue("@id", AdherentConnecte.Id);
            await con.OpenAsync();
            var resultat = await commande.ExecuteScalarAsync();

            if (resultat is not null)
                return Convert.ToInt32(resultat);
            else
                return 0;
        }

        public async Task<int> chercherNote(int idSeance)
        {
            if (AdherentConnecte == null)
                return 0;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"SELECT COALESCE(note_appreciation, 0) FROM inscription
                                     WHERE id_seance = @idSeance AND id_adherent = @id";
            commande.Parameters.AddWithValue("@idSeance", idSeance);
            commande.Parameters.AddWithValue("@id", AdherentConnecte.Id);
            await con.OpenAsync();
            var resultat = await commande.ExecuteScalarAsync();

            if (resultat is not null)
                return Convert.ToInt32(resultat);
            else
                return 0;
        }

        public async Task<bool> inscrire(int idSeance)
        {
            if (AdherentConnecte == null)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"INSERT INTO inscription (id_adherent, id_seance)
                                     SELECT @id, s.id_seance
                                     FROM seance s
                                     JOIN seance autre ON autre.id_activite = s.id_activite
                                     LEFT JOIN inscription i ON i.id_seance = autre.id_seance
                                     WHERE s.id_seance = @idSeance AND s.date_heure_debut > @maintenant
                                     GROUP BY s.id_seance, s.capacite
                                     HAVING COUNT(CASE WHEN i.id_adherent = @id THEN 1 END) = 0
                                     AND COUNT(CASE WHEN i.id_seance = s.id_seance THEN 1 END) < s.capacite";
            commande.Parameters.AddWithValue("@id", AdherentConnecte.Id);
            commande.Parameters.AddWithValue("@idSeance", idSeance);
            commande.Parameters.AddWithValue("@maintenant", DateTime.Now);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            return i > 0;
        }

        public async Task<bool> noter(int idSeance, int note)
        {
            if (AdherentConnecte == null || note < 1 || note > 5)
                return false;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"UPDATE inscription SET note_appreciation = @note
                                     WHERE id_adherent = @id AND id_seance = @idSeance";
            commande.Parameters.AddWithValue("@note", note);
            commande.Parameters.AddWithValue("@id", AdherentConnecte.Id);
            commande.Parameters.AddWithValue("@idSeance", idSeance);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            return i > 0;
        }

        // CSV
        public async Task<bool> exporterActivitesCSV()
        {
            await chargerActivites();

            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "Activites";
            picker.FileTypeChoices.Add("Fichier CSV", new List<string>() { ".csv" });

            Windows.Storage.StorageFile monFichier = await picker.PickSaveFileAsync();

            if (monFichier == null)
                return false;

            string texteAEcrire = "ID;Nom;ID catégorie;Catégorie;URL image;Coût par personne;Prix par personne;Moyenne sur 5";

            foreach (Activite activite in listeActivites)
            {
                texteAEcrire += $"\n{activite.Id};{activite.Nom};{activite.IdCategorie};" + $"{activite.Categorie};{activite.UrlImage};" + $"{activite.Cout:0.00};{activite.Prix:0.00};{activite.Moyenne}";
            }

            await Windows.Storage.FileIO.WriteTextAsync(monFichier, texteAEcrire, Windows.Storage.Streams.UnicodeEncoding.Utf8);

            return true;
        }
    }
}
