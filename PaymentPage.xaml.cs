using Microsoft.Maui.Controls;

namespace taxi_app
{
    public partial class PaymentPage : ContentPage
    {
        private double _cost;

        public PaymentPage(double cost)
        {
            InitializeComponent();
            _cost = cost;
            txtAmount.Text = _cost.ToString("C"); // Display cost in currency format
        }

        // Pay Button Click Event (Simulate Payment)
        private async void btnPay_Clicked(object sender, EventArgs e)
        {
            // Simulate payment processing
            bool paymentSuccess = true; // Always true for visual purposes

            if (paymentSuccess)
            {
                lblPaymentStatus.Text = "Payment Successful!";
                await DisplayAlert("Success", "Payment was successful!", "OK");
            }
            else
            {
                lblPaymentStatus.Text = "Payment Failed.";
                await DisplayAlert("Error", "Payment failed. Please try again.", "OK");
            }
        }

        // Back Button Click Event
        private async void btnBack_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync(); // Go back to the previous page
        }
    }
}