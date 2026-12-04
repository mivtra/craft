namespace StarterApp.Views.Dialogs;

/// <summary>سؤال نعم/لا في بطاقة وسط النافذة.</summary>
public partial class ConfirmDialog : DialogBase
{
    public ConfirmDialog(string title, string message)
    {
        InitializeComponent();
        Title = title;
        MessageText.Text = message;
        Hue = (System.Windows.Media.Brush)FindResource("HueAmber");
    }
}
