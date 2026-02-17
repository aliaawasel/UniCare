using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using UniCareApp.Components.Pages;


namespace UniCareApp.ViewModels
{
    public class OnboardingViewModel : BaseViewModel
    {
        public ObservableCollection<OnboardingSlide> Slides { get; set; }

        private int _position;
        public int Position
        {
            get => _position;
            set
            {
                SetProperty(ref _position, value);
                OnPropertyChanged(nameof(ButtonText));
            }
        }

        public string ButtonText => Position == Slides.Count - 1 ? "Get Started" : "Next";

        public ICommand NextCommand => new Command(() =>
        {
            if (Position < Slides.Count - 1)
            {
                Position++;
            }
            else
            {
                Preferences.Set("HasSeenOnboarding", true);

                // ارجاع المستخدم لأول صفحة زي App.xaml.cs
                var RegisterationPage = App.Services.GetService<RegisterationPage>();
                Application.Current.MainPage = new NavigationPage(RegisterationPage);
            }
        });

        public OnboardingViewModel()
        {
            Slides = new ObservableCollection<OnboardingSlide>
            {
                new OnboardingSlide { Image="on1.png", Title="Welcome", Description="Welcome to the app" },
                new OnboardingSlide { Image="on2.png", Title="Track", Description="Track your stuff" },
                new OnboardingSlide { Image="on3.png", Title="Enjoy", Description="Enjoy using the app" }
            };
        }
    }

    public class OnboardingSlide
    {
        public string Image { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
