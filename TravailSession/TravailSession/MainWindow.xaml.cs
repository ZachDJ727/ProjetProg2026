using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TravailSession.Classes;
using TravailSession.Pages;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace TravailSession
{
    /// <summary>
    /// The application window. This hosts a Frame that displays pages. Add your
    /// UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
    /// can use Page features such as navigation events and the Loaded lifecycle.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            GestionFenetre.FenetrePrincipale = this;
            afficherAccueil();
        }


        public void activerNavigation(bool actif)
        {
            navView.IsEnabled = actif;
            btnConnexion.IsEnabled = actif;
            btnDeconnexion.IsEnabled = actif;
        }

        private void afficherAccueil()
        {
            SingletonBD bd = SingletonBD.getInstance();
            Visibility acces = bd.EstAdmin ? Visibility.Visible : Visibility.Collapsed;
            iAdherents.Visibility = acces;
            iCategories.Visibility = acces;
            iAdmin.Visibility = acces;
            iStats.Visibility = acces;
            iExporter.Visibility = acces;
            btnConnexion.Visibility = bd.EstConnecte ? Visibility.Collapsed : Visibility.Visible;
            btnDeconnexion.Visibility = bd.EstConnecte ? Visibility.Visible : Visibility.Collapsed;
            txtSession.Text = "";
            if (bd.EstAdmin)
                txtSession.Text = "Administrateur • " + bd.Administrateur;
            else if (bd.AdherentConnecte != null)
                txtSession.Text = bd.AdherentConnecte.NomComplet;

            navView.SelectedItem = iActivites;
            mainFrame.Navigate(typeof(PageActivites));
            mainFrame.BackStack.Clear();
            navView.IsBackEnabled = false;
        }



        private async void btnConnexion_Click(object sender, RoutedEventArgs e)
        {
            if (SingletonBD.getInstance().EstConnecte)
                return;

            DialogueConnexion formulaire = new DialogueConnexion();

            ContentDialog dialog = new ContentDialog();
            dialog.XamlRoot = mainFrame.XamlRoot;
            dialog.Title = "Connexion";
            dialog.PrimaryButtonText = "Se connecter";
            dialog.CloseButtonText = "Annuler";
            dialog.DefaultButton = ContentDialogButton.Primary;
            dialog.Content = formulaire;

            activerNavigation(false);

            try
            {
                ContentDialogResult resultat = await dialog.ShowAsync();

                while (resultat == ContentDialogResult.Primary)
                {
                    if (await formulaire.connecter())
                    {
                        afficherAccueil();
                        return;
                    }

                    resultat = await dialog.ShowAsync();
                }
            }
            finally
            {
                activerNavigation(true);
            }
        }

        private async void btnDeconnexion_Click(object sender, RoutedEventArgs e)
        {
            ContentDialog dialog = new ContentDialog();
            dialog.XamlRoot = mainFrame.XamlRoot;
            dialog.Title = "Déconnexion";
            dialog.Content = "Voulez-vous fermer votre session ?";
            dialog.PrimaryButtonText = "Déconnexion";
            dialog.CloseButtonText = "Annuler";
            dialog.DefaultButton = ContentDialogButton.Close;
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                SingletonBD.getInstance().deconnecter();
                afficherAccueil();
            }
        }

        private void navView_BackRequested(Microsoft.UI.Xaml.Controls.NavigationView sender, Microsoft.UI.Xaml.Controls.NavigationViewBackRequestedEventArgs args)
        {
            if (mainFrame.CanGoBack)
                mainFrame.GoBack();
        }

        private void navView_ItemInvoked(Microsoft.UI.Xaml.Controls.NavigationView sender, Microsoft.UI.Xaml.Controls.NavigationViewItemInvokedEventArgs args)
        {
            if (args.InvokedItemContainer is NavigationViewItem item)
            {
                if (item.Tag.ToString() != "activites" && !SingletonBD.getInstance().EstAdmin)
                    return;

                switch (item.Tag)
                {
                    case "activites":
                        if (mainFrame.CurrentSourcePageType != typeof(PageActivites))
                            mainFrame.Navigate(typeof(PageActivites));
                        break;
                    case "adherents":
                        if (mainFrame.CurrentSourcePageType != typeof(PageAdherents))
                            mainFrame.Navigate(typeof(PageAdherents));
                        break;
                    case "categories":
                        if (mainFrame.CurrentSourcePageType != typeof(PageCategories))
                            mainFrame.Navigate(typeof(PageCategories));
                        break;
                    case "admin":
                        if (mainFrame.CurrentSourcePageType != typeof(PageAjoutAdministrateur))
                            mainFrame.Navigate(typeof(PageAjoutAdministrateur));
                        break;
                    case "stats":
                        if (mainFrame.CurrentSourcePageType != typeof(PageStatistiques))
                            mainFrame.Navigate(typeof(PageStatistiques));
                        break;
                    case "exporter":
                        if (mainFrame.CurrentSourcePageType != typeof(PageExporter))
                            mainFrame.Navigate(typeof(PageExporter));
                        break;
                }
            }
        }

        private void mainFrame_Navigated(object sender, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            navView.IsBackEnabled = mainFrame.CanGoBack;
            if (e.SourcePageType == typeof(PageAdherents) || e.SourcePageType == typeof(PageAdherent)
                || e.SourcePageType == typeof(PageDetailsAdherent))
                navView.SelectedItem = iAdherents;
            else if (e.SourcePageType == typeof(PageCategories))
                navView.SelectedItem = iCategories;
            else if (e.SourcePageType == typeof(PageStatistiques))
                navView.SelectedItem = iStats;
            else if (e.SourcePageType == typeof(PageExporter))
                navView.SelectedItem = iExporter;
            else if (e.SourcePageType == typeof(PageAjoutAdministrateur))
                navView.SelectedItem = iAdmin;
            else
                navView.SelectedItem = iActivites;
        }
    }
}
