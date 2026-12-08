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
public sealed partial class PageCategories : Page
{
    public PageCategories()
    {
        InitializeComponent();
        lvCategories.ItemsSource = SingletonBD.getInstance().ListeCategories;
    }
    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (!SingletonBD.getInstance().EstAdmin)
            return;

        try
        {
            GestionFenetre.FenetrePrincipale.activerNavigation(false);
            prChargement.Visibility = Visibility.Visible;
            prChargement.IsActive = true;
            await SingletonBD.getInstance().chargerCategories();
        }
        catch (MySqlException)
        {
            txtErreur.Text = "Impossible de charger les catégories";
        }
        finally
        {
            prChargement.IsActive = false;
            prChargement.Visibility = Visibility.Collapsed;
            GestionFenetre.FenetrePrincipale.activerNavigation(true);
        }
    }

    private async void btnAjouter_Click(object sender, RoutedEventArgs e)
    {
        if (!SingletonBD.getInstance().EstAdmin || !validerNom())
            return;

        try
        {
            GestionFenetre.FenetrePrincipale.activerNavigation(false);
            string nom = tbxNom.Text;
            if (await SingletonBD.getInstance().verifierDoublonCategorie(nom, 0) > 0)
            {
                txtErreurNom.Text = "La catégorie existe déjà";
                return;
            }

            if (await SingletonBD.getInstance().ajouterCategorie(nom))
            {
                viderFormulaire();
                txtSucces.Text = "Catégorie ajoutée";
            }
            else
                txtErreur.Text = "L’ajout a échoué";
        }
        catch (MySqlException)
        {
            txtErreur.Text = "Impossible d’ajouter cette catégorie";
        }
        finally
        {
            GestionFenetre.FenetrePrincipale.activerNavigation(true);
        }
    }

    private async void btnModifier_Click(object sender, RoutedEventArgs e)
    {
        if (!SingletonBD.getInstance().EstAdmin)
            return;

        txtErreur.Text = "";
        txtErreurNom.Text = "";
        txtSucces.Text = "";

        if (lvCategories.SelectedIndex > -1)
        {
            Categorie categorie = lvCategories.SelectedItem as Categorie;

            if (!validerNom())
                return;

            try
            {
                GestionFenetre.FenetrePrincipale.activerNavigation(false);
                string nom = tbxNom.Text;
                if (await SingletonBD.getInstance().verifierDoublonCategorie(nom, categorie.Id) > 0)
                {
                    txtErreurNom.Text = "La catégorie existe déjà";
                    return;
                }

                if (await SingletonBD.getInstance().modifierCategorie(categorie.Id, nom))
                {
                    viderFormulaire();
                    txtSucces.Text = "Catégorie modifiée";
                }
                else
                    txtErreur.Text = "La catégorie est introuvable";
            }
            catch (MySqlException)
            {
                txtErreur.Text = "Impossible de modifier la catégorie";
            }
            finally
            {
                GestionFenetre.FenetrePrincipale.activerNavigation(true);
            }
        }
        else
            txtErreur.Text = "Sélectionnez une catégorie à modifier";
    }

    private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
    {
        if (!SingletonBD.getInstance().EstAdmin)
            return;

        txtErreur.Text = "";
        txtErreurNom.Text = "";
        txtSucces.Text = "";

        if (lvCategories.SelectedIndex > -1)
        {
            Categorie categorie = lvCategories.SelectedItem as Categorie;

            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "Supprimer une catégorie",
                Content = "Supprimer la catégorie « " + categorie.Nom + " » ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close
            };

            ContentDialogResult resultat = await dialog.ShowAsync();
            if (resultat != ContentDialogResult.Primary)
                return;

            try
            {
                GestionFenetre.FenetrePrincipale.activerNavigation(false);
                if (await SingletonBD.getInstance().verifierUtilisationCategorie(categorie.Id) > 0)
                {
                    txtErreur.Text = "La catégorie est utilisée. Changez les activitées de la catégorie avant de la supprimer";
                    return;
                }

                if (await SingletonBD.getInstance().supprimerCategorie(categorie.Id))
                {
                    viderFormulaire();
                    txtSucces.Text = "Catégorie supprimée";
                }
                else
                    txtErreur.Text = "La catégorie est introuvable.";
            }
            catch (MySqlException)
            {
                txtErreur.Text = "Impossible de supprimer cette catégorie";
            }
            finally
            {
                GestionFenetre.FenetrePrincipale.activerNavigation(true);
            }
        }
        else
            txtErreur.Text = "Sélectionnez une catégorie à supprimer.";
    }

    private void btnEffacer_Click(object sender, RoutedEventArgs e)
    {
        viderFormulaire();
    }

    private void lvCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lvCategories.SelectedIndex > -1)
        {
            Categorie categorie = lvCategories.SelectedItem as Categorie;
            tbxNom.Text = categorie.Nom;
            txtErreurNom.Text = "";
            txtErreur.Text = "";
            txtSucces.Text = "";
        }
    }

    private void viderFormulaire()
    {
        lvCategories.SelectedIndex = -1;
        tbxNom.Text = "";
        txtErreurNom.Text = "";
        txtErreur.Text = "";
        txtSucces.Text = "";
    }

    private bool validerNom()
    {
        txtErreurNom.Text = "";
        txtErreur.Text = "";
        txtSucces.Text = "";

        if (string.IsNullOrWhiteSpace(tbxNom.Text))
        {
            txtErreurNom.Text = "Entrez un nom de catégorie.";
            return false;
        }
        return true;
    }
}
