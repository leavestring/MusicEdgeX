using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using MusicEdge.Helpers;
using MusicEdge.Models;
using MusicEdge.Services;

namespace MusicEdge;

public partial class SettingsWindow : Window
{
    private AppSettings _draft;
    private bool _loading;

    public AppSettings? ResultSettings { get; private set; }

    public SettingsWindow(AppSettings settings)
    {
        _draft = settings.Clone();
        InitializeComponent();
        MaxHeight = Math.Max(0, SystemParameters.WorkArea.Height - 24);
        SourceInitialized += (_, _) => FitWorkArea();
        DpiChanged += (_, _) => Dispatcher.InvokeAsync(FitWorkArea);

        SliderSize.ValueChanged += (_, _) => UpdateValueLabels();
        CbTranslation.Checked += (_, _) => UpdateValueLabels();
        CbTranslation.Unchecked += (_, _) => UpdateValueLabels();
        TxtCapHost.TextChanged += (_, _) => TxtError.Visibility = Visibility.Collapsed;
        CbPlayerCap.Unchecked += (_, _) => TxtError.Visibility = Visibility.Collapsed;
        SliderHover.ValueChanged += (_, _) => UpdateValueLabels();
        SliderCollapse.ValueChanged += (_, _) => UpdateValueLabels();
        SliderHide.ValueChanged += (_, _) => UpdateValueLabels();
        SliderLyricOffset.Minimum = AppSettings.MinLyricOffsetMs;
        SliderLyricOffset.Maximum = AppSettings.MaxLyricOffsetMs;
        SliderLyricOffset.TickFrequency = AppSettings.LyricOffsetStepMs;
        SliderLyricOffset.ValueChanged += (_, _) => UpdateValueLabels();

        LoadSettings();
    }

    private void FitWorkArea()
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (handle == IntPtr.Zero) return;
        var monitor = Win32Interop.MonitorFromWindow(handle, Win32Interop.MONITOR_DEFAULTTONEAREST);
        var info = new Win32Interop.MONITORINFO { cbSize = Marshal.SizeOf<Win32Interop.MONITORINFO>() };
        if (!Win32Interop.GetMonitorInfo(monitor, ref info)) return;
        var dpi = VisualTreeHelper.GetDpi(this);
        MaxHeight = Math.Max(0, info.rcWork.Height / dpi.DpiScaleY - 24);
        MaxWidth = Math.Max(0, info.rcWork.Width / dpi.DpiScaleX - 24);
    }

    private void LoadSettings()
    {
        _loading = true;

        TxtError.Visibility = Visibility.Collapsed;
        SliderSize.Value = _draft.LyricFontSize;
        CbTranslation.IsChecked = _draft.ShowTranslation;
        RbLeft.IsChecked = _draft.EdgeSide == "Left";
        RbRight.IsChecked = _draft.EdgeSide != "Left";

        SliderHover.Value = _draft.HoverDelayMs;
        SliderCollapse.Value = _draft.CollapseDelayMs;
        SliderHide.Value = _draft.HideDelayMs;

        CbFullscreen.IsChecked = _draft.DisableInFullscreen;
        CbAutoStart.IsChecked = _draft.AutoStart;
        CbStartPinned.IsChecked = _draft.StartPinned;
        CbPlayerCap.IsChecked = _draft.UsePlayerCap;
        TxtCapHost.Text = _draft.PlayerCapHost;
        TxtCapPlayer.Text = _draft.PlayerCapPlayer;
        SliderLyricOffset.Value = _draft.LyricOffsetMs;

        _loading = false;
        UpdateValueLabels();
    }

    private void UpdateValueLabels()
    {
        if (_loading) return;

        TxtSize.Text = $"{SliderSize.Value:0}";
        PreviewLine.FontSize = SliderSize.Value;
        PreviewTranslation.Visibility = CbTranslation.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        TxtHoverValue.Text = $"{SliderHover.Value:0} ms";
        TxtCollapseValue.Text = $"{SliderCollapse.Value:0} ms";
        TxtHideValue.Text = $"{SliderHide.Value:0} ms";
        TxtLyricOffset.Text = $"{SliderLyricOffset.Value:+0;−0;0} ms";
    }

    private void ApplyToDraft()
    {
        _draft.LyricFontSize = (int)SliderSize.Value;
        _draft.ShowTranslation = CbTranslation.IsChecked == true;
        _draft.EdgeSide = RbLeft.IsChecked == true ? "Left" : "Right";
        _draft.HoverDelayMs = (int)Math.Round(SliderHover.Value);
        _draft.CollapseDelayMs = (int)Math.Round(SliderCollapse.Value);
        _draft.HideDelayMs = (int)Math.Round(SliderHide.Value);
        _draft.DisableInFullscreen = CbFullscreen.IsChecked == true;
        _draft.AutoStart = CbAutoStart.IsChecked == true;
        _draft.StartPinned = CbStartPinned.IsChecked == true;
        _draft.UsePlayerCap = CbPlayerCap.IsChecked == true;
        _draft.PlayerCapHost = string.IsNullOrWhiteSpace(TxtCapHost.Text)
            ? "127.0.0.1:8765"
            : TxtCapHost.Text.Trim();
        _draft.PlayerCapPlayer = TxtCapPlayer.Text.Trim();
        _draft.LyricOffsetMs = (int)SliderLyricOffset.Value;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        ApplyToDraft();
        if (_draft.UsePlayerCap && !PlayerCapService.IsValidHost(_draft.PlayerCapHost))
        {
            Pages.SelectedIndex = 2;
            TxtError.Text = "请输入主机名或地址和端口，例如 127.0.0.1:8765";
            TxtError.Visibility = Visibility.Visible;
            Pages.UpdateLayout();
            TxtCapHost.Focus();
            TxtCapHost.SelectAll();
            TxtError.BringIntoView();
            return;
        }
        ResultSettings = _draft.Clone();
        DialogResult = true;
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void BtnReset_Click(object sender, RoutedEventArgs e)
    {
        _draft = new AppSettings();
        LoadSettings();
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }
}
