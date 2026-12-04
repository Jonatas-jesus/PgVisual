using atv_final.View;

namespace atv_final
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new FrmLogin());
        }
    }
}