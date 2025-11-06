namespace AppHotel;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

        // Register routes for navigation
        // This allows you to navigate from anywhere in the app using a string name.

        // Example routes for a hotel app:
        // Routing.RegisterRoute("LoginPage", typeof(Views.LoginPage));
        // Routing.RegisterRoute("MainPage", typeof(Views.MainPage));
        // Routing.RegisterRoute("BookingDetailsPage", typeof(Views.BookingDetailsPage));
        // Routing.RegisterRoute("RoomSearchPage", typeof(Views.RoomSearchPage));
	}
}