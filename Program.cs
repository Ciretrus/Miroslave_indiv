namespace Miroslave_indiv
{
    // 1. Точка входа в программу (обычно лежит в Program.cs)
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Возвращаем старое поведение Npgsql для DateTime (отключаем DateOnly)
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Запускаем нашу главную форму
            Application.Run(new MainForm());
        }
    }
}