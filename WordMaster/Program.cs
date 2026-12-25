using System;
using System.Threading;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.UI;

namespace WordMaster
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası. Yakalanmayan hatalar loglanır ve kullanıcıya anlaşılır şekilde gösterilir.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Theme.InitializeScale();
            Log.Info("Uygulama başlatıldı");
            Application.Run(new ShellForm(AppServices.CreateDefault()));
            Log.Info("Uygulama kapatıldı");
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            Log.Error("Yakalanmayan arayüz hatası", e.Exception);
            MessageBox.Show("Beklenmeyen bir hata oluştu. İşleme devam edebilirsin.\n\n" + e.Exception.Message,
                "WordMaster", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Log.Error("Kritik hata, uygulama kapanıyor", e.ExceptionObject as Exception);
        }
    }
}
