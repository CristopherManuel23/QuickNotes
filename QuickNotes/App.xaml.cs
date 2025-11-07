namespace QuickNotes
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        // .NET 9: crea la ventana raíz aquí (en lugar de setear MainPage)
        protected override Window CreateWindow(IActivationState? activationState)
            => new Window(new AppShell());
    }
}