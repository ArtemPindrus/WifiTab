using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.Input;
using ManagedNativeWifi;
using System.Linq;
using WifiTab.ViewModels;
using WifiTab.Views;

namespace WifiTab {
    public partial class App : Application {
        private MainWindow mainWindow;

        public override void Initialize() {
            AvaloniaXamlLoader.Load(this);

            DataContext = this;
        }

        public override void OnFrameworkInitializationCompleted() {
            MainWindowViewModel mainWindowVm = new();
            mainWindow = new MainWindow {
                DataContext = mainWindowVm,
            };

            _ = mainWindowVm.UpdateDataAsync();

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) {
                // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
                // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
                DisableAvaloniaDataAnnotationValidation();
                desktop.MainWindow = mainWindow;
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void DisableAvaloniaDataAnnotationValidation() {
            // Get an array of plugins to remove
            var dataValidationPluginsToRemove =
                BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

            // remove each entry found
            foreach (var plugin in dataValidationPluginsToRemove) {
                BindingPlugins.DataValidators.Remove(plugin);
            }
        }

        [RelayCommand]
        private void ShowMainWindow() {
            mainWindow.Show();
        }

        [RelayCommand]
        private void CloseApp() {
            ((IClassicDesktopStyleApplicationLifetime)ApplicationLifetime).Shutdown();
        }
    }
}