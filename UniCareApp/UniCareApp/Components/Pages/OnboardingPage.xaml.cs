
using UniCareApp.ViewModels;

namespace UniCareApp.Components.Pages
{
    public partial class OnboardingPage : ContentPage
    {
        public OnboardingPage()
        {
            InitializeComponent();
            NavigationPage.SetHasNavigationBar(this, false);

            BindingContext = new OnboardingViewModel();
        }

    }
}
