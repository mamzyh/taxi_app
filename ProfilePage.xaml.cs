using Microsoft.Maui.Controls;

namespace taxi_app
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadProfile();
        }

        private void LoadProfile()
        {
            // Fetch user profile from SQLite or a mock object
            var user = new User 
            { 
                Username = "Admin", 
                Password = "1111111", 
                Email = "admin@taxi.com", 
                Phone = "123-456-7890" 
            };

            // Display current user information
            txtUsername.Text = user.Username;
            txtPassword.Text = user.Password;
            txtEmail.Text = user.Email;
            txtPhone.Text = user.Phone;
        }

        private async void btnSave_Clicked(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || 
                string.IsNullOrWhiteSpace(txtPassword.Text) || 
                string.IsNullOrWhiteSpace(txtEmail.Text) || 
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                await DisplayAlert("Error", "Please fill in all fields.", "OK");
                return;
            }

            // Save profile to SQLite
            var updatedUser = new User
            {
                Username = txtUsername.Text,
                Password = txtPassword.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text
            };

            // TODO: Save updatedUser to SQLite
            await DisplayAlert("Success", "Profile updated successfully!", "OK");
        }

        private async void btnBack_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync(); // Go back to the previous page
        }
    }
}