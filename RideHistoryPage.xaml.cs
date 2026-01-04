using Microsoft.Maui.Controls;

namespace taxi_app
{
    public partial class RideHistoryPage : ContentPage
    {
        public RideHistoryPage()
        {
            InitializeComponent();
            LoadRideHistory();
        }

        private void LoadRideHistory()
        {
            // Fetch ride history from SQLite or a mock list
            var rideHistory = new List<Ride>
            {
                new Ride { StartLocation = "Location A", EndLocation = "Location B", Distance = 10.5, Cost = 25.00, RideType = "VIP" },
                new Ride { StartLocation = "Location C", EndLocation = "Location D", Distance = 5.0, Cost = 15.00, RideType = "Standard" }
            };

            lstRideHistory.ItemsSource = rideHistory;
        }

        private async void btnBack_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync(); // Go back to the previous page
        }
    }
}