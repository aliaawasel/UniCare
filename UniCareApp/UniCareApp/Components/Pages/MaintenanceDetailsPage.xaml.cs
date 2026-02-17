using Microsoft.Maui.Controls;
using UniCareApp.Resources.Strings;
using UniCareApp.Services;
using UniCareApp.Shared.Interfaces;
using UniCareApp.Shared.Services;

namespace UniCareApp.Components.Pages
{
    public partial class MaintenanceDetailsPage : ContentPage
    {
        private readonly MaintenanceRequestApiService _service;
        private readonly ISecureStorageService _secureStorage;
        private readonly int _id;

        public MaintenanceDetailsPage(MaintenanceRequestApiService service, ISecureStorageService secureStorage, int id)
        {
            InitializeComponent();
            _service = service;
            _id = id;
            FlowDirection = LocalizationService.CurrentFlowDirection;
            _secureStorage = secureStorage;

            LoadDetails();
        }

        private async void LoadDetails()
        {
            Loader.IsVisible = true;
            Loader.IsRunning = true;
            DetailsLayout.IsVisible = false;

            try
            {
                var request = await _service.GetAsync(_id);
                PhoneLabel.Text = request.Device.Customer.PhoneNumber;
                SerialNumberLabel.Text = request.Device.SerialNumber;
                NoteLabel.Text = request.ProblemDescription;

                // Status badge
                StatusLabel.Text = request.StatusName;

                DetailsLayout.IsVisible = true;

                // ÚÑÖ ÇáÕæÑ
                if (request.Images != null && request.Images.Any())
                {
                    ImagesCollection.ItemsSource = request.Images
                        .Select(img => new UriImageSource
                        {
                            Uri = new Uri("https://resellerapi.runasp.net" + img),
                            CachingEnabled = true,
                            CacheValidity = TimeSpan.FromDays(1)
                        }).ToList();
                }
            }
            catch
            {
                await DisplayAlert("Error", "Failed to load details", "OK");
            }
            finally
            {
                Loader.IsVisible = false;
                Loader.IsRunning = false;
            }
        }

        private async void Back_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void Image_Tapped(object sender, EventArgs e)
        {
            if (sender is Image img && img.Source is UriImageSource uriSource)
            {
                LightboxImage.Source = uriSource.Uri.ToString();
                LightboxOverlay.IsVisible = true;
            }
        }

        private void CloseLightbox(object sender, EventArgs e)
        {
            LightboxOverlay.IsVisible = false;
            LightboxImage.Source = null;
        }

        private async void OpenProfileMenu(object sender, EventArgs e)
        {
            var info = await _secureStorage.GetUserInfoAsync();
            var userName = info.UserName;
            var shopName = info.ShopName;

            string action = await DisplayActionSheet(
                AppResources.Close,
                null,
                null,
                AppResources.AccountInfo,
                AppResources.Language
            );

            if (action == AppResources.AccountInfo)
            {
                await DisplayAlert(
                    AppResources.Profile,
                    $"{AppResources.Welcome} {userName}\n{shopName}",
                    "OK"
                );
            }
            else if (action == AppResources.Language)
            {
                await OpenLanguageMenuAsync(sender, e);
            }
        }

        private async Task OpenLanguageMenuAsync(object sender, EventArgs e)
        {
            string action = await DisplayActionSheet(
                AppResources.ChooseLanguage,
                AppResources.Close,
                null,
                "English",
                "ÚÑÈí"
            );

            if (action == "English")
                SetEnglish(sender, e);
            else if (action == "ÚÑÈí")
                SetArabic(sender, e);
        }

        private void SetEnglish(object sender, EventArgs e)
        {
            LocalizationService.SetLanguage("en");
            LoadDetails();
        }

        private void SetArabic(object sender, EventArgs e)
        {
            LocalizationService.SetLanguage("ar");
            LoadDetails();
        }
    }
}
