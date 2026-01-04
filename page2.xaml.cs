using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using System;

namespace taxi_app
{
    public partial class page2 : ContentPage
    {
        private double _distance = 0;
        private double _cost = 0;
        private string _selectedRideType = "Standard";

        public page2()
        {
            InitializeComponent();
        }

        // Event handler for "Get Current Location" button
        private async void btnGetLocation_Clicked(object sender, EventArgs e)
        {
            try
            {
                var location = await Geolocation.GetLocationAsync();
                if (location != null)
                {
                    txtStartLocation.Text = $"Lat: {location.Latitude}, Long: {location.Longitude}";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        // Event handler for "Calculate Distance and Cost" button
        private void btnCalculateDistanceCost_Clicked(object sender, EventArgs e)
        {
            // Simulate distance and cost calculation
            _distance = 10.5; // Example distance in km
            _cost = _distance * 2.5; // Example cost calculation

            lblDistance.Text = $"Distance: {_distance} km";
            lblCost.Text = $"Cost: £{_cost:F2}";

            // Update ride costs based on selected ride type
            lblVipCost.Text = $"VIP Cost: £{_cost * 1.5:F2}";
            lblStandardCost.Text = $"Standard Cost: £{_cost:F2}";
        }

        // Event handler for "VIP Ride" button
        private void btnVipRide_Clicked(object sender, EventArgs e)
        {
            _selectedRideType = "VIP";
            lblCost.Text = $"Cost: £{_cost * 1.5:F2}";
        }

        // Event handler for "Standard Ride" button
        private void btnStandardRide_Clicked(object sender, EventArgs e)
        {
            _selectedRideType = "Standard";
            lblCost.Text = $"Cost: £{_cost:F2}";
        }

        // Event handler for "Pay Now" button
        private async void btnPayNow_Clicked(object sender, EventArgs e)
        {
            if (_distance == 0 || _cost == 0)
            {
                await DisplayAlert("Error", "Please calculate the distance and cost first.", "OK");
                return;
            }

            // Save the ride to the database
            var ride = new Ride
            {
                StartLocation = txtStartLocation.Text,
                EndLocation = txtEndLocation.Text,
                Distance = _distance,
                Cost = _cost,
                RideType = _selectedRideType
            };

            await App.Database.SaveRideAsync(ride);

            // Navigate to the Payment Page
            await Navigation.PushAsync(new PaymentPage(_cost)); // Pass the cost to PaymentPage
        }

        // Event handler for "Back to Main Page" button
        private async void btnPreviousPage_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync(); // Go back to the previous page
        }
    }
}