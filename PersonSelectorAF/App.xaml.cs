using PersonSelectorAF.Views;
namespace PersonSelectorAF

{
    public partial class App : Application
    {
    
        public App()
        {
            InitializeComponent();
            //MainPage = new AppShell();
            //MainPage = new NavigationPage(new MainPage());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}