using UA3_ProgrammationBureau.Views;

namespace UA3_ProgrammationBureau
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            //return new Window(new AppShell());
            var window = new Window(new AppShell());

            window.Width = 900;
            window.Height = 650;

            return window;
        }

        
    }
}