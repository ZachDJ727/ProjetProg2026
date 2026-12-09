using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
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
public sealed partial class PageDetailsActivite : Page
{
    public PageDetailsActivite()
    {
        InitializeComponent();
        lvSeances.ItemsSource = SingletonBD.getInstance().ListeSeances;
    }
    private Activite activite;
    private int idSeanceInscrite;
    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        lvSeances.Visibility = Visibility.Collapsed;
        if (e.Parameter is Activite selection)
        {
            GestionFenetre.FenetrePrincipale.activerNavigation(false);
            try
            {
                await afficherActivite(selection.Id);
            }
            catch (MySqlException)
            {
                txtErreur.Text = "Impossible de charger l’activité et ses séances";
            }
            finally
            {
                GestionFenetre.FenetrePrincipale.activerNavigation(true);
            }
        }
    }

    private async Task afficherActivite(int id)
    {
        SingletonBD bd = SingletonBD.getInstance();
        activite = bd.ListeActivites.FirstOrDefault(a => a.Id == id);
        if (activite == null)
        {
            txtErreur.Text = "Cette activité est introuvable";
            return;
        }

        txtTitre.Text = activite.Nom;
        txtCategorie.Text = activite.Categorie + ": " + activite.TexteMoyenne;
        txtPrix.Text = "Prix par personne: " + activite.TextePrix;
        if (Uri.IsWellFormedUriString(activite.UrlImage, UriKind.Absolute))
            imgActivite.Source = new BitmapImage(new Uri(activite.UrlImage));

        await bd.chargerSeances(id);
        lvSeances.Visibility = Visibility.Visible;
        var seances = bd.ListeSeances;
        txtInfo.Text = "";
        btnInscrire.Visibility = Visibility.Collapsed;
        spNote.Visibility = Visibility.Collapsed;
        if (bd.EstAdmin)
        {
            txtCout.Text = "Coût par personne: " + activite.Cout.ToString("0.00") + "$";
            txtCout.Visibility = Visibility.Visible;
            spGestion.Visibility = Visibility.Visible;
            txtInfo.Text = "Sélectionnez une séance pour voir les participants";
        }
        else if (bd.AdherentConnecte != null)
        {
            idSeanceInscrite = await bd.chercherInscription(id);
            if (idSeanceInscrite > 0)
            {
                Seance choix = seances.FirstOrDefault(s => s.Id == idSeanceInscrite);
                if (choix != null)
                    txtInfo.Text = "Votre séance: " + choix.Horaire;
                int note = await bd.chercherNote(idSeanceInscrite);
                cmbxNote.SelectedIndex = note - 1;
                spNote.Visibility = Visibility.Visible;
            }
            else if (seances.Count > 0)
            {
                txtInfo.Text = "Choisissez une séance pour pouvoir s'inscrire";
                btnInscrire.Visibility = Visibility.Visible;
            }
        }
        else
            txtInfo.Text = "Connectez-vous pour vous inscrire";

        if (seances.Count == 0)
            txtInfo.Text = "Aucune séance de prévue";
    }

    private void btnModifier_Click(object sender, RoutedEventArgs e)
    {
        if (activite != null && SingletonBD.getInstance().EstAdmin)
            this.Frame.Navigate(typeof(PageActivite), activite);
    }

    private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
    {
        if (activite == null || !SingletonBD.getInstance().EstAdmin)
            return;

        ContentDialog dialog = new ContentDialog
        {
            XamlRoot = this.XamlRoot,
            Title = "Confirmer la suppression",
            Content = "Supprimer « " + activite.Nom + " », ses séances et ses inscriptions?",
            PrimaryButtonText = "Supprimer",
            CloseButtonText = "Annuler",
            DefaultButton = ContentDialogButton.Close
        };
        ContentDialogResult resultat = await dialog.ShowAsync();
        if (resultat != ContentDialogResult.Primary)
            return;

        txtErreur.Text = "";
        GestionFenetre.FenetrePrincipale.activerNavigation(false);
        try
        {
            if (await SingletonBD.getInstance().supprimerActivite(activite.Id))
                this.Frame.GoBack();
            else
                txtErreur.Text = "Cet élément a déjà été supprimé";
        }
        catch (MySqlException)
        {
            txtErreur.Text = "Impossible de supprimer cette activité";
        }
        finally
        {
            GestionFenetre.FenetrePrincipale.activerNavigation(true);
        }
    }

    private void btnAjouterSeance_Click(object sender, RoutedEventArgs e)
    {
        if (activite != null && SingletonBD.getInstance().EstAdmin)
            this.Frame.Navigate(typeof(PageSeance), activite);
    }

    private void lvSeances_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lvSeances.SelectedIndex > -1 && SingletonBD.getInstance().EstAdmin)
        {
            Seance selection = lvSeances.SelectedItem as Seance;
            this.Frame.Navigate(typeof(PageDetailsSeance), selection);
        }
    }

    private async void btnInscrire_Click(object sender, RoutedEventArgs e)
    {
        if (SingletonBD.getInstance().AdherentConnecte == null || activite == null)
            return;

        txtErreur.Text = "";
        txtSucces.Text = "";
        if (lvSeances.SelectedIndex > -1)
        {
            Seance seance = lvSeances.SelectedItem as Seance;
            if (seance.Debut <= DateTime.Now)
            {
                txtErreur.Text = "Cette séance a déjà commencé ou est terminer";
                return;
            }
            if (seance.PlacesDisponibles <= 0)
            {
                txtErreur.Text = "Cette séance est complète";
                return;
            }

            GestionFenetre.FenetrePrincipale.activerNavigation(false);
            try
            {
                if (await SingletonBD.getInstance().inscrire(seance.Id))
                {
                    txtSucces.Text = "Inscription confirmée!";
                    btnInscrire.Visibility = Visibility.Collapsed;
                }
                else
                    txtErreur.Text = "Inscription impossible. Vérifiez les places et vos inscriptions à cette activité";
                await afficherActivite(activite.Id);
            }
            catch (MySqlException)
            {
                txtErreur.Text = "Une erreur est survenue. Rouvrez l’activité pour vérifier votre inscription";
            }
            finally
            {
                GestionFenetre.FenetrePrincipale.activerNavigation(true);
            }
        }
        else
            txtErreur.Text = "Sélectionnez une séance.";
    }

    private async void btnNoter_Click(object sender, RoutedEventArgs e)
    {
        if (SingletonBD.getInstance().AdherentConnecte == null || activite == null)
            return;

        txtErreur.Text = "";
        txtSucces.Text = "";
        txtErreurNote.Text = "";
        if (cmbxNote.SelectedIndex > -1)
        {
            string choix = cmbxNote.SelectedItem as string;
            int note = Convert.ToInt32(choix);
            GestionFenetre.FenetrePrincipale.activerNavigation(false);
            try
            {
                if (await SingletonBD.getInstance().noter(idSeanceInscrite, note))
                {
                    txtSucces.Text = "Évaluation enregistrée";
                    await SingletonBD.getInstance().chargerActivites();
                    await afficherActivite(activite.Id);
                }
                else
                    txtErreurNote.Text = "Inscription introuvable";
            }
            catch (MySqlException)
            {
                txtErreur.Text = "Une erreur est survenue. Rouvrez l’activité pour vérifier votre note.";
            }
            finally
            {
                GestionFenetre.FenetrePrincipale.activerNavigation(true);
            }
        }
        else
            txtErreurNote.Text = "Choisissez une note de 1 à 5";
    }
}
