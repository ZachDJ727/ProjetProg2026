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

namespace TravailSession;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class DialogueConnexion : Page
{
    public DialogueConnexion()
    {
        InitializeComponent();
        cmbxRole.SelectedIndex = 0;
    }

    private void cmbxRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        bool admin = cmbxRole.SelectedIndex == 1;
        tbxNumero.Visibility = admin ? Visibility.Collapsed : Visibility.Visible;
        spAdmin.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
        txtErreurNumero.Text = "";
        txtErreurUtilisateur.Text = "";
        txtErreurMotDePasse.Text = "";
        txtErreur.Text = "";
    }

    public async Task<bool> connecter()
    {
        txtErreur.Text = "";
        txtErreurNumero.Text = "";
        txtErreurUtilisateur.Text = "";
        txtErreurMotDePasse.Text = "";
        try
        {
            if (cmbxRole.SelectedIndex == 1)
            {
                string nom = tbxUtilisateur.Text.Trim();
                string motDePasse = pwdbxMotDePasse.Password;
                if (string.IsNullOrWhiteSpace(nom))
                    txtErreurUtilisateur.Text = "Entrez le nom d’utilisateur.";
                if (string.IsNullOrWhiteSpace(motDePasse))
                    txtErreurMotDePasse.Text = "Entrez le mot de passe.";
                if (txtErreurUtilisateur.Text != "" || txtErreurMotDePasse.Text != "")
                    return false;

                if (await SingletonBD.getInstance().connecterAdmin(nom, motDePasse))
                    return true;
                pwdbxMotDePasse.Password = "";
                txtErreur.Text = "Le nom d’utilisateur ou le mot de passe est incorrect.";
            }
            else
            {
                string numero = tbxNumero.Text.Trim();
                if (string.IsNullOrWhiteSpace(numero))
                    txtErreurNumero.Text = "Entrez votre numéro d’identification.";
                else if (await SingletonBD.getInstance().connecterAdherent(numero))
                    return true;
                else
                    txtErreurNumero.Text = "Numéro d’identification inconnu.";
            }
        }
        catch (Exception ex)
        {
            txtErreur.Text = ex.Message;
        }
        return false;
    }
}
