using DefTBTG.Helpers;

namespace DefTBTG
{
    public partial class App : Application
    {
        private static DBHelper _db;

        public static DBHelper DB
        {
            get
            {
                if (_db == null)
                {
                    string path = Path.Combine(
                                  Environment.GetFolderPath(
                                  Environment.SpecialFolder.LocalApplicationData),
                                  "cliente_db1.db3");

                    _db = new DBHelper(path);
                }

                return _db;
            }
        }

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}