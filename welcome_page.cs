using Microsoft.Maui.Controls;

namespace taxi_app
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        // Log In Button Click Event
        private async void btnLogIn_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MainPage()); // Navigate to the Login Page
        }

        // Create Account Button Click Event
        private async void btnCreateAccount_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CreateAccountPage()); // Navigate to the Create Account Page
        }
    }
}