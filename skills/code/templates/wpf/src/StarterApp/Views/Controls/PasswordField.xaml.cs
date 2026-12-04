using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StarterApp.Views.Controls;

/// <summary>
/// كلمة مرور بزرّ إظهار. النص محفوظ في <see cref="PasswordBox"/> ما دام مخفياً، ولا
/// يُنسخ إلى الحقل الظاهر إلا حين يطلب المستخدم رؤيته بنفسه.
/// </summary>
public partial class PasswordField : UserControl
{
    private bool _syncing;

    public PasswordField() => InitializeComponent();

    /// <summary>Enter داخل الحقل — لنافذة الدخول.</summary>
    public event KeyEventHandler? EnterPressed;

    public string Password
    {
        get => Hidden.Password;
        set { Hidden.Password = value; if (Shown.Visibility == Visibility.Visible) Shown.Text = value; }
    }

    public new void Focus()
    {
        if (Shown.Visibility == Visibility.Visible) Shown.Focus();
        else Hidden.Focus();
    }

    public void Clear() => Password = string.Empty;

    private void OnToggle(object sender, RoutedEventArgs e)
    {
        var reveal = Shown.Visibility != Visibility.Visible;
        _syncing = true;
        if (reveal) Shown.Text = Hidden.Password;
        _syncing = false;
        Shown.Visibility = reveal ? Visibility.Visible : Visibility.Collapsed;
        Hidden.Visibility = reveal ? Visibility.Collapsed : Visibility.Visible;
        // العين مفتوحة حين النص مخفيّ (اضغط لتراه)، ومشطوبة حين يظهر.
        EyeGlyph.Text = reveal ? "" : "";
        var tip = (string)(TryFindResource(reveal ? "L_HidePassword" : "L_ShowPassword") ?? "");
        Eye.ToolTip = tip;
        AutomationPropertiesHelper(tip);
        Focus();
        if (reveal) Shown.CaretIndex = Shown.Text.Length;
    }

    private void AutomationPropertiesHelper(string name) =>
        System.Windows.Automation.AutomationProperties.SetName(Eye, name);

    private void OnHiddenChanged(object sender, RoutedEventArgs e)
    {
        if (_syncing || Shown.Visibility != Visibility.Visible) return;
        _syncing = true;
        Shown.Text = Hidden.Password;
        _syncing = false;
    }

    private void OnShownChanged(object sender, TextChangedEventArgs e)
    {
        if (_syncing) return;
        _syncing = true;
        Hidden.Password = Shown.Text;
        _syncing = false;
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) EnterPressed?.Invoke(this, e);
    }
}
