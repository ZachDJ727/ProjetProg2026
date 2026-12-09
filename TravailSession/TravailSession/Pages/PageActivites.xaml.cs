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
public sealed partial class PageActivites : Page
{
    public PageActivites()
    {
        InitializeComponent();
        gvActivites.ItemsSource = SingletonBD.getInstance().ListeActivites;
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (SingletonBD.getInstance().EstAdmin)
            btnAjouter.Visibility = Visibility.Visible;

        prChargement.Visibility = Visibility.Visible;
        prChargement.IsActive = true;
        GestionFenetre.FenetrePrincipale.activerNavigation(false);
        try
        {
            await SingletonBD.getInstance().chargerActivites();
            if (SingletonBD.getInstance().ListeActivites.Count == 0)
                txtVide.Text = "Aucune activité pour le moment";
        }
        catch (MySqlException)
        {
            txtErreur.Text = "Impossible de charger les activités";
        }
        finally
        {
            prChargement.IsActive = false;
            prChargement.Visibility = Visibility.Collapsed;
            GestionFenetre.FenetrePrincipale.activerNavigation(true);
        }
    }

    private void btnAjouter_Click(object sender, RoutedEventArgs e)
    {
        if (SingletonBD.getInstance().EstAdmin)
            this.Frame.Navigate(typeof(PageActivite));
    }

    private void gvActivites_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (gvActivites.SelectedIndex > -1)
        {
            Activite element = gvActivites.SelectedItem as Activite;
            if (element != null)
                this.Frame.Navigate(typeof(PageDetailsActivite), element);
        }
    }
}
