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
using System.Text.RegularExpressions;
using TravailSession.Classes;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace TravailSession.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class PageActivite : Page
{
    public PageActivite()
    {
        InitializeComponent();
        cmbxCategorie.ItemsSource = SingletonBD.getInstance().ListeCategories;
    }

    private int idActivite;

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (!SingletonBD.getInstance().EstAdmin)
            return;
        txtErreur.Text = "";
        GestionFenetre.FenetrePrincipale.activerNavigation(false);
        try
        {
            Activite activite = e.Parameter as Activite;
            if (activite != null)
            {
                idActivite = activite.Id;
                txtTitre.Text = "Modifier une activité";
                tbxNom.Text = activite.Nom;
                tbxImage.Text = activite.UrlImage;
                nbrCout.Value = (double)activite.Cout;
                nbrPrix.Value = (double)activite.Prix;
            }

            await SingletonBD.getInstance().chargerCategories();
            var categories = SingletonBD.getInstance().ListeCategories;
            if (categories.Count == 0)
                txtErreurCategorie.Text = "Ajoutez une catégorie ddans les catégories";
            else if (activite != null)
                cmbxCategorie.SelectedItem = categories.FirstOrDefault(c => c.Id == activite.IdCategorie);
        }
        catch (MySqlException)
        {
            txtErreur.Text = "Impossible de charger les catégories";
        }
        finally
        {
            GestionFenetre.FenetrePrincipale.activerNavigation(true);
        }
    }

    private async void btnEnregistrer_Click(object sender, RoutedEventArgs e)
    {
        if (!SingletonBD.getInstance().EstAdmin)
            return;

        txtErreur.Text = "";
        bool valide = true;
        string nom = tbxNom.Text;
        string image = tbxImage.Text;
        string texteCout = nbrCout.Value.ToString();
        string textePrix = nbrPrix.Value.ToString();
        string formatMontant = @"^[0-9]{1,8}([,.][0-9]{1,2})?$";
        decimal cout;
        decimal prix;
        Categorie categorie = null;
        if (cmbxCategorie.SelectedIndex > -1)
            categorie = cmbxCategorie.SelectedItem as Categorie;

        txtErreurNom.Text = "";
        if (string.IsNullOrWhiteSpace(nom))
        {
            txtErreurNom.Text = "Entrez un nom d’activité";
            valide = false;
        }

        txtErreurCategorie.Text = "";
        if (categorie == null)
        {
            txtErreurCategorie.Text = "Choisissez une catégorie";
            valide = false;
        }

        txtErreurImage.Text = "";
        if (!Uri.IsWellFormedUriString(image, UriKind.Absolute) || !Regex.IsMatch(image, "^https?://"))
        {
            txtErreurImage.Text = "Entrez une adresse d’image valide";
            valide = false;
        }

        txtErreurCout.Text = "";
        if (!decimal.TryParse(texteCout, out cout) || !Regex.IsMatch(texteCout, formatMontant))
        {
            txtErreurCout.Text = "Entrez un coût valide (0 ou plus)";
            valide = false;
        }

        txtErreurPrix.Text = "";
        if (!decimal.TryParse(textePrix, out prix) || !Regex.IsMatch(textePrix, formatMontant))
        {
            txtErreurPrix.Text = "Entrez un prix valide (0 ou plus)";
            valide = false;
        }

        if (!valide)
            return;

        GestionFenetre.FenetrePrincipale.activerNavigation(false);
        try
        {
            Activite activite = new Activite
            {
                Id = idActivite,
                Nom = nom,
                IdCategorie = categorie.Id,
                Categorie = categorie.Nom,
                Moyenne = "",
                UrlImage = image,
                Cout = cout,
                Prix = prix
            };

            bool succes;
            if (idActivite == 0)
                succes = await SingletonBD.getInstance().ajouterActivite(activite);
            else
                succes = await SingletonBD.getInstance().modifierActivite(activite);

            if (!succes)
            {
                txtErreur.Text = "Impossible d’enregistrer l’activité";
                return;
            }
            if (this.Frame.CanGoBack)
                this.Frame.GoBack();
        }
        catch (MySqlException)
        {
            txtErreur.Text = "Impossible d’enregistrer l’activité";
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
