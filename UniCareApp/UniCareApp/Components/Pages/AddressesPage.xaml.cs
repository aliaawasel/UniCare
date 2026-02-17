using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using UniCareApp.Services;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Services;

namespace UniCareApp.Components.Pages;

public partial class AddressesPage : ContentPage
{
    private readonly CustomerAddressApiService _addressService;

    public ObservableCollection<CustomerAddressDto> Addresses { get; set; } = new();

    public AddressesPage(CustomerAddressApiService addressService)
    {
        InitializeComponent();
        _addressService = addressService;

        BindingContext = this;
        FlowDirection = LocalizationService.CurrentFlowDirection;


        LoadAddresses();
    }

    // =========================
    // Load all addresses
    // =========================
    private async void LoadAddresses()
    {
        var list = await _addressService.GetAllAsync();
        Addresses.Clear();
        foreach (var addr in list)
        {
            Addresses.Add(addr);
        }
    }

    // =========================
    // Open add modal
    // =========================
    private void OpenAddModal(object sender, EventArgs e)
    {
        AddModal.IsVisible = true;
    }

    // =========================
    // Close modal
    // =========================
    private void CloseModal(object sender, EventArgs e)
    {
        AddModal.IsVisible = false;

        // Clear entries
        GovernorateEntry.Text = string.Empty;
        CityEntry.Text = string.Empty;
        StreetEntry.Text = string.Empty;
        LocationEntry.Text = string.Empty;
    }

    // =========================
    // Save new address
    // =========================
    private async void SaveAddress_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(GovernorateEntry.Text) ||
            string.IsNullOrWhiteSpace(CityEntry.Text) ||
            string.IsNullOrWhiteSpace(StreetEntry.Text))
        {
            await DisplayAlert("Validation", "Please fill all required fields.", "OK");
            return;
        }

        var dto = new CustomerAddressDto
        {
            Governorate = GovernorateEntry.Text,
            City = CityEntry.Text,
            Street = StreetEntry.Text,
            Location = LocationEntry.Text
        };

        var added = await _addressService.AddAsync(dto);
        if (added != null)
        {
            Addresses.Add(added);
            await DisplayAlert("Success", "Address added successfully.", "OK");
            CloseModal(sender, e);
        }
        else
        {
            await DisplayAlert("Error", "Failed to add address.", "OK");
        }
    }
}
