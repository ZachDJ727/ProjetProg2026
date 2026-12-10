using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using TravailSession.Classes;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace TravailSession.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class PageSeance : Page
{
    public PageSeance()
    {
        InitializeComponent();
    }

    private int idActivite;
    private int idSeance;
    private int nombreInscrits;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (!SingletonBD.getInstance().EstAdmin)
            return;
        if (e.Parameter is Activite activite)
        {
            idActivite = activite.Id;
            txtActivite.Text = activite.Nom;
        }
        else if (e.Parameter is Seance seance)
        {
            idSeance = seance.Id;
            idActivite = seance.IdActivite;
            nombreInscrits = seance.NombreInscrits;
            txtTitre.Text = "Modifier une séance";
            txtActivite.Text = seance.NomActivite;
            calDebut.Date = seance.Debut;
            calFin.Date = seance.Fin;
            tpHeureDebut.Time = seance.Debut.TimeOfDay;
            tpHeureFin.Time = seance.Fin.TimeOfDay;
            tbxCapacite.Text = seance.Capacite.ToString();
        }
    }

    private async void btnEnregistrer_Click(object sender, RoutedEventArgs e)
    {
        if (!SingletonBD.getInstance().EstAdmin)
            return;

        txtErreur.Text = "";
        bool valide = true;
        int capacite;
        DateTimeOffset? dateDebut = calDebut.Date;
        DateTimeOffset? dateFin = calFin.Date;
        TimeSpan? heureDebut = tpHeureDebut.SelectedTime;
        TimeSpan? heureFin = tpHeureFin.SelectedTime;

        txtErreurDebut.Text = "";
        if (!dateDebut.HasValue)
        {
            txtErreurDebut.Text = "Choisissez la date de début";
            valide = false;
        }

        txtErreurHeureDebut.Text = "";
        if (!heureDebut.HasValue)
        {
            txtErreurHeureDebut.Text = "Choisissez l'heure de début";
            valide = false;
        }

        txtErreurFin.Text = "";
        if (!dateFin.HasValue)
        {
            txtErreurFin.Text = "Choisissez la date de fin";
            valide = false;
        }

        txtErreurHeureFin.Text = "";
        if (!heureFin.HasValue)
        {
            txtErreurHeureFin.Text = "Choisissez l’heure de fin";
            valide = false;
        }

        txtErreurCapacite.Text = "";
        if (!int.TryParse(tbxCapacite.Text, out capacite) || capacite < 1)
        {
            txtErreurCapacite.Text = "Entrez un nombre entier supérieur à zéro";
            valide = false;
        }
        else if (capacite < nombreInscrits)
        {
            txtErreurCapacite.Text = "Il y a déjà " + nombreInscrits + " personnes inscrites";
            valide = false;
        }

        if (dateDebut.HasValue && heureDebut.HasValue && dateFin.HasValue && heureFin.HasValue)
        {
            DateTime debut = dateDebut.Value.Date + heureDebut.Value;
            DateTime fin = dateFin.Value.Date + heureFin.Value;
            if (fin <= debut)
            {
                txtErreurHeureFin.Text = "La fin doit être après le début";
                valide = false;
            }
            if (idSeance == 0 && debut <= DateTime.Now)
            {
                if (debut.Date == DateTime.Today)
                    txtErreurHeureDebut.Text = "Choisissez une heure à venir";
                else
                    txtErreurDebut.Text = "Choisissez une date à venir";
                valide = false;
            }
        }

        if (!valide)
            return;

        GestionFenetre.FenetrePrincipale.activerNavigation(false);
        try
        {
            Seance seance = new Seance
            {
                Id = idSeance,
                IdActivite = idActivite,
                NomActivite = txtActivite.Text,
                Debut = dateDebut.Value.Date + heureDebut.Value,
                Fin = dateFin.Value.Date + heureFin.Value,
                Capacite = capacite
            };

            bool succes;
            if (idSeance == 0)
                succes = await SingletonBD.getInstance().ajouterSeance(seance);
            else
                succes = await SingletonBD.getInstance().modifierSeance(seance);

            if (!succes)
            {
                txtErreurCapacite.Text = "Vérifiez la capacité et si la séance existe toujours";
                return;
            }
            if (this.Frame.CanGoBack)
                this.Frame.GoBack();
        }
        catch (MySqlException)
        {
            txtErreur.Text = "Impossible d’enregistrer cette séance";
        }
        finally
        {
            GestionFenetre.FenetrePrincipale.activerNavigation(true);
        }
    }

    private void btnAnnuler_Click(object sender, RoutedEventArgs e)
    {
        if (this.Frame.CanGoBack)
            this.Frame.GoBack();
    }
}
