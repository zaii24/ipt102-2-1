using FrameworkMajani;
using FrameworkMajani.Queries;
using MajaniFramework.Commands;
using MajaniRepository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Configuration;
using System.Data;
using System.Windows;
using WPFMajani.Services;
using WPFMajani.Stores;
using WPFMajani.ViewModels;
using WPFMajani.Views;
using DomainMajani.Queries;
using DomainMajani.Commands;

namespace WPFMajani
{
	///
	/// Interaction logic for App.xaml
	/// This is the application entry point that configures Dependency Injection (DI)
	/// and sets up the entire application structure.
	/// 
	/// FLOW:
	/// 1. Constructor runs → Sets up DI container with all services
	/// 2. OnStartup runs → Initializes the app and shows main window
	/// 3. OnExit runs → Cleans up resources when app closes
	public partial class App : Application
	{
	
		private readonly IHost _host;

		public App()
		{
		
			_host = Host.CreateDefaultBuilder()
			.ConfigureServices((context, services) =>
			{
				
				// Register the Repository - the single point for ALL database access
				// Singleton = Only ONE copy exists throughout the app
				// This Repository handles all connections to SQL Server
				services.AddSingleton<Repository>();

			
				// Register CRUD commands - these contain the business rules
				
				// Create Room Command - adds a new room to the database
				services.AddSingleton<ICreateRoom, CreateRoom>();
				
				// Update Room Command - modifies an existing room
				services.AddSingleton<IUpdateRoom, UpdateRoom>();
				
				// Delete Room Command - removes a room from the database
				services.AddSingleton<IDeleteRoom, DeleteRoom>();
				
				// Get Room By Number Query - searches for a specific room
				services.AddSingleton<IGetRoomByNumber, GetRoomByNumber>();
				
				// Get All Rooms Query - retrieves all rooms (used when ManageRoom screen loads)
				services.AddSingleton<IGetAllRooms, GetAllRooms>();

			
				services.AddSingleton<NavigationStore>();

				services.AddSingleton<INavigationService>(services => CreateDefaultNavigationService(services));

				services.AddSingleton<HomeViewModel>(services => CreateHomeViewModel(services));
				services.AddSingleton<MainViewModel>(services => CreateMainViewModel(services));
				services.AddSingleton<ManageRoomViewModel>(services => CreateManageRoomViewModel(services));

				services.AddTransient<MainView>((services) => new MainView()
				{
					
					DataContext = services.GetRequiredService<MainViewModel>()
				});
			})
		
			.Build();
		}

		
		/// MainViewModel
		private MainViewModel CreateMainViewModel(IServiceProvider services)
		{
			return new MainViewModel(
				store: services.GetRequiredService<NavigationStore>());
		}

		private INavigationService CreateDefaultNavigationService(IServiceProvider services)
		{
			// NavigationService<T> is generic - it can navigate to ANY ViewModel type
			// We pass:
			// 1. The NavigationStore - where the ViewModel gets stored
			// 2. A factory function that creates the HomeViewModel
			return new NavigationService<HomeViewModel>(
				store: services.GetRequiredService<NavigationStore>(),
				// This lambda function is called when NavigationService.Navigate() executes
				// It gets a fresh HomeViewModel from the DI container
				createViewModel: () => services.GetRequiredService<HomeViewModel>());
		}

		private HomeViewModel CreateHomeViewModel(IServiceProvider services)
		{
			return new HomeViewModel(
				addRoomNavigationService: CreateAddRoomNavigationService(services));
		}

		private INavigationService CreateAddRoomNavigationService(IServiceProvider services)
		{
			return new NavigationService<ManageRoomViewModel>(
				store: services.GetRequiredService<NavigationStore>(),
				// When this service navigates, it creates a fresh ManageRoomViewModel
				createViewModel: () => services.GetRequiredService<ManageRoomViewModel>());
		}

		
		private INavigationService CreateBackToHomeNavigationService(IServiceProvider services)
		{
			return new NavigationService<HomeViewModel>(
				store: services.GetRequiredService<NavigationStore>(),
				createViewModel: () => services.GetRequiredService<HomeViewModel>());
		}

		private ManageRoomViewModel CreateManageRoomViewModel(IServiceProvider services)
		{
			return new ManageRoomViewModel(
				// Navigation service to go back to home screen
				navigationService: CreateBackToHomeNavigationService(services),
				
				// Command to create a new room
				createRoom: services.GetRequiredService<ICreateRoom>(),
				
				// Command to update an existing room
				updateRoom: services.GetRequiredService<IUpdateRoom>(),
				
				// Command to delete a room
				deleteRoom: services.GetRequiredService<IDeleteRoom>(),
				
				// Query to find a room by its number
				getRoomByNumber: services.GetRequiredService<IGetRoomByNumber>(),
				
				// Query to get all rooms (used when screen first loads)
				getAllRooms: services.GetRequiredService<IGetAllRooms>());
		}

		
		
		protected override void OnStartup(StartupEventArgs e)
		{
			_host.StartAsync();

			var navigationService = _host.Services.GetRequiredService<INavigationService>();
			
			navigationService.Navigate();

			MainWindow = _host.Services.GetRequiredService<MainView>();
			
			MainWindow.Show();

			base.OnStartup(e);
		}

	
		protected override void OnExit(ExitEventArgs e)
		{
		
			_host.StopAsync();
			_host.Dispose();
			base.OnExit(e);
		}
	}
}

