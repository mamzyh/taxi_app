using Microsoft.Maui.Controls;

namespace taxi_app
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Log In Button Click Event
        private async void btnLogIn_Clicked(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Validate input
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Please enter both username and password.", "OK");
                return;
            }

            // Simulate login (replace with actual logic)
            if (username == "Admin" && password == "1111111")
            {
                await DisplayAlert("Success", "Login successful!", "OK");
                await Navigation.PushAsync(new page2()); // Navigate to the main functionality page
            }
            else
            {
                await DisplayAlert("Error", "Invalid username or password.", "OK");
            }
        }

        // Forgot Password Button Click Event
        private async void btnForgotPassword_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Forgot Password", "Please contact support to reset your password.", "OK");
        }
    }
}