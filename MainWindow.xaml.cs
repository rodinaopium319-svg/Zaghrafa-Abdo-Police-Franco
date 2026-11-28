using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace AbDoFranco
{
    public class MapItem
    {
        public string Letter { get; set; }
        public string Franco
        {
            get { string v; AbDoFranco.Franco.Map.TryGetValue(Letter[0], out v); return v ?? ""; }
            set { AbDoFranco.Franco.Map[Letter[0]] = value ?? ""; }
        }
    }

    public partial class MainWindow : Window
    {
        private readonly KeyHook _hook = new KeyHook();
        private System.Windows.Forms.NotifyIcon _tray;
        private bool _exiting;
        private readonly ObservableCollection<MapItem> _items = new ObservableCollection<MapItem>();

        public MainWindow()
        {
            InitializeComponent();
            Franco.Load();
            foreach (char c in Franco.AllLetters) _items.Add(new MapItem { Letter = c.ToString() });
            MapList.ItemsSource = _items;
            StartupChk.IsChecked = Franco.StartWithWindows;
            SmartChk0.IsChecked = Franco.SmartFranco;
            DictChk.IsChecked = Franco.UseDictionary;
            AutoAChk.IsChecked = Franco.AutoA;
            SmartChk.IsChecked = Franco.SmartVowels;
            RefreshToggle();

            _hook.Converted += (a, f) => Dispatcher.BeginInvoke(new Action(() =>
            {
                LastText.Text = "آخر تحويل: " + a + "  ➜  " + f;
            }));
            _hook.Start();
            BuildTray();
        }

        private void BuildTray()
        {
            _tray = new System.Windows.Forms.NotifyIcon();
            try
            {
                using (System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(Application.GetResourceStream(new Uri("pack://application:,,,/Assets/face.png")).Stream))
                    _tray.Icon = System.Drawing.Icon.FromHandle(bmp.GetHicon());
            }
            catch { _tray.Icon = System.Drawing.SystemIcons.Application; }
            _tray.Text = "Zaghrafa Abdo police";
            _tray.Visible = true;
            System.Windows.Forms.ContextMenuStrip m = new System.Windows.Forms.ContextMenuStrip();
            m.Items.Add("فتح", null, (s, e) => ShowMe());
            m.Items.Add("تشغيل / إيقاف", null, (s, e) => { Franco.Enabled = !Franco.Enabled; Franco.Save(); RefreshToggle(); });
            m.Items.Add("خروج", null, (s, e) => { _exiting = true; Close(); });
            _tray.ContextMenuStrip = m;
            _tray.DoubleClick += (s, e) => ShowMe();
        }

        private void ShowMe()
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
        }

        private void RefreshToggle()
        {
            ToggleBtn.Content = Franco.Enabled ? "شغال ✓  (اضغط للإيقاف)" : "موقوف ✕  (اضغط للتشغيل)";
            ToggleBtn.BorderBrush = Franco.Enabled
                ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x19, 0xE3, 0xC1))
                : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xE3, 0x4B, 0x4B));
        }

        private void ToggleBtn_Click(object sender, RoutedEventArgs e)
        {
            Franco.Enabled = !Franco.Enabled;
            Franco.Save();
            RefreshToggle();
        }

        private void Opt_Click(object sender, RoutedEventArgs e)
        {
            Franco.StartWithWindows = StartupChk.IsChecked == true;
            Franco.SmartFranco = SmartChk0.IsChecked == true;
            Franco.UseDictionary = DictChk.IsChecked == true;
            Franco.AutoA = AutoAChk.IsChecked == true;
            Franco.SmartVowels = SmartChk.IsChecked == true;
            SetStartup(Franco.StartWithWindows);
            Franco.Save();
        }

        private static void SetStartup(bool on)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (on) k.SetValue("AbDoFranco", "\"" + Environment.ProcessPath + "\"");
                    else k.DeleteValue("AbDoFranco", false);
                }
            }
            catch { }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Franco.Save();
            LastText.Text = "تم الحفظ ✓";
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            Franco.ResetMap();
            Franco.Save();
            MapList.ItemsSource = null;
            MapList.ItemsSource = _items;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            Franco.Save();
            if (!_exiting)
            {
                e.Cancel = true;
                Hide();
                return;
            }
            _hook.Dispose();
            _tray.Visible = false;
            _tray.Dispose();
            base.OnClosing(e);
        }
    }
}
