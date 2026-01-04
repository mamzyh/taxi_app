using Microsoft.Maui.Controls;

namespace taxi_app
{
    public partial class CreateAccountPage : ContentPage
    {
        public CreateAccountPage()
        {
            InitializeComponent();
        }

        // Create Account Button Click Event
        private async void btnCreateAccount_Clicked(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Add your account creation logic here
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                await DisplayAlert("Error", "Please fill in all fields.", "OK");
                return;
            }

            if (password != confirmPassword)
            {
                await DisplayAlert("Error", "Passwords do not match.", "OK");
                return;
            }

            await DisplayAlert("Success", "Account created successfully!", "OK");
            // Navigate to the login page after successful account creation
            await Navigation.PushAsync(new MainPage());
        }

        // Back Button Click Event
        private async void btnBack_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync(); // Go back to the WelcomePage
        }
    }
}