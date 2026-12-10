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
public sealed partial class PageDetailsSeance : Page
{
    public PageDetailsSeance()
    {
        InitializeComponent();
        lvParticipants.ItemsSource = SingletonBD.getInstance().ListeParticipants;
    }
    private Seance seance;
    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (!SingletonBD.getInstance().EstAdmin)
            return;
        lvParticipants.Visibility = Visibility.Collapsed;
        if (e.Parameter is Seance selection)
        {
            txtErreur.Text = "";
            GestionFenetre.FenetrePrincipale.activerNavigation(false);
            try
            {
                await SingletonBD.getInstance().chargerSeances(selection.IdActivite);
                seance = SingletonBD.getInstance().ListeSeances.FirstOrDefault(s => s.Id == selection.Id);
                if (seance == null)
                {
                    txtErreur.Text = "Cette séance est introuvable";
                    return;
                }

                spGestion.Visibility = Visibility.Visible;
                txtTitre.Text = seance.NomActivite;
                txtHoraire.Text = seance.Horaire;
                txtPlaces.Text = seance.TextePlaces;
                await SingletonBD.getInstance().chargerParticipants(seance.Id);
                lvParticipants.Visibility = Visibility.Visible;
                if (SingletonBD.getInstance().ListeParticipants.Count == 0)
                    txtVide.Text = "Aucune inscription";
            }
            catch (MySqlException)
            {
                txtErreur.Text = "Impossible de charger cette séance et ses participants";
            }
            finally
            {
                GestionFenetre.FenetrePrincipale.activerNavigation(true);
            }
        }
    }

    private void btnModifier_Click(object sender, RoutedEventArgs e)
    {
        if (seance != null && SingletonBD.getInstance().EstAdmin)
            this.Frame.Navigate(typeof(PageSeance), seance);
    }

    private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
    {
        if (seance == null || !SingletonBD.getInstance().EstAdmin)
            return;

        ContentDialog dialog = new ContentDialog
        {
            XamlRoot = this.XamlRoot,
            Title = "Confirmer la suppression",
            Content = "Supprimer la séance du " + seance.Horaire + " et ses inscriptions?",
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
            if (await SingletonBD.getInstance().supprimerSeance(seance.Id))
                this.Frame.GoBack();
            else
                txtErreur.Text = "Cet élément a déjà été supprimé";
        }
        catch (MySqlException)
        {
            txtErreur.Text = "Impossible de supprimer cette séance";
        }
        finally
        {
            GestionFenetre.FenetrePrincipale.activerNavigation(true);
        }
    }
}
