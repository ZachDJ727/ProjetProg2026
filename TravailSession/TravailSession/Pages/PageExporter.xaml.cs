using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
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
public sealed partial class PageExporter : Page
{
    public PageExporter()
    {
        InitializeComponent();
    }

    private void btnAdherents_Click(object sender, RoutedEventArgs e)
    {

    }

    private async void btnActivites_Click(object sender, RoutedEventArgs e)
    {
        txtErreur.Text = "";
        txtSucces.Text = "";
        btnActivites.IsEnabled = false;
        GestionFenetre.FenetrePrincipale.activerNavigation(false);

        try
        {
            if (await SingletonBD.getInstance().exporterActivitesCSV())
                txtSucces.Text = "Les activités ont été exportées";
        }
        catch (Exception)
        {
            txtErreur.Text = "Impossible d’exporter les activités";
        }
        finally
        {
            btnActivites.IsEnabled = true;
            GestionFenetre.FenetrePrincipale.activerNavigation(true);
        }
    }
}
