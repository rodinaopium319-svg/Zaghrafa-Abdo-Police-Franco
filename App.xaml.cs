using System.Threading;
using System.Windows;

namespace AbDoFranco
{
    public partial class App : Application
    {
        private static Mutex _mutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            bool created;
            _mutex = new Mutex(true, "AbDoFrancoConverter_SingleInstance", out created);
            if (!created)
            {
                Shutdown();
                return;
            }
            base.OnStartup(e);
        }
    }
}
