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

    private void btnEnregistrer_Click(object sender, RoutedEventArgs e)
    {

    }

    private void btnAnnuler_Click(object sender, RoutedEventArgs e)
    {

    }
}
