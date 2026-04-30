namespace WinFormsApp4
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        public static string SelectedLanguage = "Arabic"; // اللغة الافتراضية
        [STAThread]

        
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // تشغيل شاشة الترحيب أولاً
            SplashForm splash = new SplashForm();
            splash.ShowDialog();

            // بعد ما تتقفل، يشغل الفورم الأولى (تسجيل البيانات)
            Application.Run(new Form5());
        }
    }
}