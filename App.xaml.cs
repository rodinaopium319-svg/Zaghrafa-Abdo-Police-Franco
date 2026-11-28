using System;
using System.IO;
using System.Threading;
using System.Windows;

namespace AbDoFranco
{
    public partial class App : Application
    {
        private static Mutex _mutex;

        private static void LogCrash(string what, Exception ex)
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AbDoFranco");
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, "crash.log"), DateTime.Now + " " + what + "\r\n" + ex + "\r\n\r\n");
            }
            catch { }
        }

        public App()
        {
            DispatcherUnhandledException += (s, e) =>
            {
                LogCrash("UI", e.Exception);
                MessageBox.Show(e.Exception.ToString(), "Zaghrafa Abdo police - error");
                e.Handled = true;
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                LogCrash("Domain", e.ExceptionObject as Exception);
                try { MessageBox.Show(e.ExceptionObject.ToString(), "Zaghrafa Abdo police - error"); } catch { }
            };
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            bool created;
            _mutex = new Mutex(true, "AbDoFrancoConverter_SingleInstance", out created);
            if (!created)
            {
                MessageBox.Show("البرنامج شغال بالفعل (شوفه جنب الساعة).", "Zaghrafa Abdo police");
                Shutdown();
                return;
            }
            base.OnStartup(e);
        }
    }
}
