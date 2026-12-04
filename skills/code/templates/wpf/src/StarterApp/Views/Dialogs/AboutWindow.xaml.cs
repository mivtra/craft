using System;
using System.Diagnostics;

namespace StarterApp.Views.Dialogs;

public partial class AboutWindow : DialogBase
{
    public AboutWindow()
    {
        InitializeComponent();
        VersionText.Text = "v" + AppInfo.VersionText;
        MailText.Text = AppInfo.SupportEmail;
        MailLink.NavigateUri = new Uri("mailto:" + AppInfo.SupportEmail);
    }

    private void Mail_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true }); }
        catch (System.ComponentModel.Win32Exception) { /* no mail client: the address is on the card */ }
        e.Handled = true;
    }
}
