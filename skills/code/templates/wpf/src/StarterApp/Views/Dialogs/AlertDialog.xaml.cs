namespace StarterApp.Views.Dialogs;

/// <summary>رسالة بزرّ واحد في بطاقة وسط النافذة.</summary>
public partial class AlertDialog : DialogBase
{
    public AlertDialog(string title, string message)
    {
        InitializeComponent();
        Title = title;
        MessageText.Text = message;
    }
}
