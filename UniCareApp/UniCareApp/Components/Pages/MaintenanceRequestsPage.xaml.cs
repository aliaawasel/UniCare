using Plugin.Maui.Audio;
using System;
using System.Collections.ObjectModel;
using UniCareApp.Resources.Strings;
using UniCareApp.Services;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;
using UniCareApp.Shared.Services;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;

namespace UniCareApp.Components.Pages
{
    public partial class MaintenanceRequestsPage : ContentPage
    {
        private readonly MaintenanceRequestApiService _service;
        private readonly ISecureStorageService _secureStorage;
        private readonly SettingsApiService _settingsService;
        private readonly IAudioManager _audioManager;
        private readonly AccountApiService _accountService;
        private readonly CustomerAddressApiService _addressService;

        private List<CustomerAddressDto> _addresses = new();

        public ObservableCollection<MaintenanceRequestDTO> Requests { get; set; } = new();

        public MaintenanceRequestsPage(
            MaintenanceRequestApiService service,
            AccountApiService accountService,
            IAudioManager audioManager,
            SettingsApiService settingsService,
            ISecureStorageService secureStorage,
            CustomerAddressApiService addressService)
        {
            InitializeComponent();

            _service = service;
            _accountService = accountService;
            _audioManager = audioManager;
            _settingsService = settingsService;
            _secureStorage = secureStorage;
            _addressService = addressService;

            RequestsCollection.ItemsSource = Requests;
            FlowDirection = LocalizationService.CurrentFlowDirection;
        }
        private async Task LoadUserAddressesAsync()
        {
            try
            {
                _addresses = await _addressService.GetAllAsync();

                AddressPicker.ItemsSource = _addresses;

                if (_addresses.Any())
                    AddressPicker.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async void GoBack(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private int _maxImages = 5; // القيمة الافتراضية

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                var settings = await _settingsService.GetSettingsAsync();

                if (settings != null)
                    _maxImages = settings.MaintinanceImagesNum;
                else
                    _maxImages = 5;
            }
            catch (Exception ex)
            {
                _maxImages = 5;
                await DisplayAlert("Settings Error", ex.Message, "OK");
            }

            await LoadRequestsSafe();
        }



        private List<MaintenanceRequestDTO> _allRequests = new();

        private async Task LoadRequestsSafe()
        {
            try
            {
                Loader.IsRunning = true;
                Loader.IsVisible = true;

                var data = await _service.GetMyRequestsAsync();

                _allRequests = data ?? new List<MaintenanceRequestDTO>();

                Requests.Clear();
                foreach (var r in _allRequests)
                    Requests.Add(r);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                Loader.IsRunning = false;
                Loader.IsVisible = false;
            }
        }

        private void SearchBySerial_Clicked(object sender, EventArgs e)
        {
            var keyword = SearchSerialEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                DisplayAlert("Error", "Please enter serial or model", "OK");
                return;
            }

            var results = _allRequests
                .Where(x =>
                    (x.Device?.SerialNumber?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false)
                 || (x.Device?.Model?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false)
                )
                .ToList();

            Requests.Clear();

            if (!results.Any())
            {
                DisplayAlert("Not Found", "No requests found", "OK");
                return;
            }

            // ✅ فلترة فقط (حتى لو نتيجة واحدة)
            foreach (var r in results)
                Requests.Add(r);
        }


        private void OpenAddModal(object sender, EventArgs e)
        {
            AddModal.IsVisible = true;

            SerialNumberEntry.Text = "";
            NoteEntry.Text = "";
            //barcodeResult.Text = "";
            LoadUserAddressesAsync();

        }

        private void CloseModal(object sender, EventArgs e)
        {
            AddModal.IsVisible = false;
        }


        // View details
        private async void ViewDetails(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is MaintenanceRequestDTO item)
            {
                if (item.Id.HasValue)
                {
                    // إنشاء الصفحة الجديدة مع تمرير الخدمة والـ ID
                    var page = new MaintenanceDetailsPage(_service, _secureStorage, item.Id.Value);

                    // ضبط الاتجاه حسب اللغة الحالية
                    //page.FlowDirection = LocalizationService.CurrentFlowDirection;

                    // عرض الصفحة
                    await Navigation.PushAsync(page);
                }
                else
                {
                    await DisplayAlert("Error", "Invalid request ID.", "OK");
                }
            }
        }


        // Open Camera

        private CameraBarcodeReaderView _camera;

        private async void OpenScanner(object sender, EventArgs e)
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await DisplayAlert("Permission", "Camera permission denied.", "OK");
                return;
            }

            CameraContainer.IsVisible = true;
            CameraContainer.HeightRequest = 300;

            if (_camera == null)
            {
                _camera = new CameraBarcodeReaderView
                {
                    Options = new BarcodeReaderOptions
                    {
                        Formats = BarcodeFormat.QrCode | BarcodeFormat.Code128 | BarcodeFormat.Ean13 | BarcodeFormat.Ean8,
                        AutoRotate = true,
                        Multiple = false
                    },
                    HeightRequest = 200,
                    WidthRequest = 200
                };

                _camera.BarcodesDetected += Camera_BarcodesDetected;
                CameraContainer.Children.Add(_camera);
            }

            _camera.IsVisible = true;
            _camera.IsDetecting = true;
        }





        private void Camera_BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
        {
            var code = e.Results.FirstOrDefault()?.Value;
            if (code == null) return;

            Dispatcher.Dispatch(async () =>
            {
                SerialNumberEntry.Text = code;

                // 1. تشغيل الصوت
                using var file = await FileSystem.OpenAppPackageFileAsync("camerasound.wav");
                var player = _audioManager.CreatePlayer(file);
                player.Play();


                // 3. إغلاق الكاميرا بعد التأكد من تشغيل الصوت
                _camera.IsDetecting = false;
                _camera.IsVisible = false;
                CameraContainer.IsVisible = false;
                CameraContainer.HeightRequest = 0;
            });
        }

        private async void OpenProfileMenu(object sender, EventArgs e)
        {

            var info = await _secureStorage.GetUserInfoAsync();
            var userName = info.UserName;
            var shopName = info.ShopName;

            string action = await DisplayActionSheet(
                AppResources.Close, // زر الإغلاق
                null,
                null,
                AppResources.AccountInfo,
                AppResources.Language,
                AppResources.ContactInfo,
                AppResources.MyAddresses

            );

            if (action == AppResources.AccountInfo)
            {
                // هنا DisplayAlert لازم يكون await + رسالة صحيحة
                await DisplayAlert(
                    AppResources.Profile,
                    $"{AppResources.Welcome} {userName}\n{shopName}",
                    "OK"
                );
            }
            else if (action == AppResources.Language)
            {
                await OpenLanguageMenuAsync(sender, e); // استدعاء صحيح
            }
            else if (action == AppResources.ContactInfo)
            {
                OpenContactInfo(sender, e);
            }
            else if (action == AppResources.MyAddresses)
            {
                OpenAddresses(sender, e);
            }
        }
        private async void OpenContactInfo(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ContactInfoPage(_accountService, _secureStorage));
        }

        private async void OpenAddresses(object sender, EventArgs e)
        {
            var page = App.Services.GetService<AddressesPage>();

            if (page == null)
            {
                await DisplayAlert("Error", "Failed to open page", "OK");
                return;
            }

            await Navigation.PushAsync(page);
        }
        private async Task OpenLanguageMenuAsync(object sender, EventArgs e)
        {
            string action = await DisplayActionSheet(
                AppResources.ChooseLanguage,
                AppResources.Close,
                null,
                "English",
                "عربي"
            );

            if (action == "English")
                SetEnglish(sender, e);
            else if (action == "عربي")
                SetArabic(sender, e);
        }


        private void SetEnglish(object sender, EventArgs e)
        {
            LocalizationService.SetLanguage("en");
            LoadRequestsSafe();
        }

        private void SetArabic(object sender, EventArgs e)
        {
            LocalizationService.SetLanguage("ar");
            LoadRequestsSafe();
        }
        private List<FileResult> _images = new();

        private async void PickImages(object sender, EventArgs e)
        {
            var result = await FilePicker.PickMultipleAsync(new PickOptions
            {
                PickerTitle = "Select Images",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                // التأكد من عدم تجاوز الحد
                if (_images.Count + result.Count() > _maxImages)  // ✅ استخدام Count() مع الأقواس
                {
                    await DisplayAlert("Limit reached", $"You can only select up to {_maxImages} images.", "OK");
                    return;
                }

                _images.AddRange(result);

                // عرض الصور في الـ CollectionView
                ImagesCollection.ItemsSource = _images.Select(f => ImageSource.FromFile(f.FullPath)).ToList();
                ImagesCollection.IsVisible = _images.Any();
            }
        }

        private async void SaveRequest(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SerialNumberEntry.Text))
            {
                await DisplayAlert("Error", "Serial number is required", "OK");
                return;
            }

            try
            {
                Loader.IsRunning = true;
                Loader.IsVisible = true;
                var selectedAddress = AddressPicker.SelectedItem as CustomerAddressDto;

                if (selectedAddress == null)
                {
                    await DisplayAlert("Error", "Please select address", "OK");
                    return;
                }

                var request = new MaintenanceRequestDTO
                {
                    ProblemDescription = NoteEntry.Text,
                    CustomerAddressId = selectedAddress.Id, // 👈 مهم
                    Device = new DeviceDto
                    {
                        Model = Model.Text,
                        SerialNumber = SerialNumberEntry.Text
                    }
                };


                var response = await _service.SaveRequestAsync(request, _images);

                if (response.IsSuccessStatusCode)
                {
                    CloseModal(sender, e);
                    await DisplayAlert("Success", "Request saved successfully", "OK");

                    _images.Clear();
                    ImagesCollection.IsVisible = false;

                    LoadRequestsSafe();
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    await DisplayAlert("Error", err, "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                Loader.IsRunning = false;
                Loader.IsVisible = false;
            }
        }
    }
}
