using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ManagedNativeWifi;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace WifiTab.ViewModels {
    public partial class MainWindowViewModel : ViewModelBase {
        [ObservableProperty]
        private IEnumerable<InterfaceInfo>? interfaces;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(UpdateAvailableNetworksCommand))]
        private InterfaceInfo? selectedInterface;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(UpdateAvailableNetworksCommand))]
        private bool isUpdatingNetworks;

        public ObservableCollection<AvailableWifiViewModel> AvailableWifis { get; }

        public MainWindowViewModel() {
            AvailableWifis = [];
        }

        [RelayCommand]
        public async Task UpdateDataAsync() {
            Interfaces = NativeWifi.EnumerateInterfaces();

            if (!Interfaces.Any()) return;

            await UpdateAvailableNetworks();
        }

        [RelayCommand(CanExecute = nameof(CanUpdateAvailableNetworks))]
        private async Task UpdateAvailableNetworks() {
            AvailableWifis.Clear();

            if (SelectedInterface == null) return;

            IsUpdatingNetworks = true;

            await NativeWifi.ScanNetworksAsync(ScanMode.OnlySpecified, 
                [SelectedInterface.Id], 
                TimeSpan.FromSeconds(10), 
                default);

            (ActionResult result, IEnumerable<AvailableNetworkInfo> networks) =
                NativeWifi.EnumerateAvailableNetworks(SelectedInterface.Id);


            if (result != ActionResult.Success) return;

            foreach (var n in networks.Where(x => !string.IsNullOrEmpty(x.ProfileName))) {
                AvailableWifiViewModel vm = new(n, SelectedInterface.Id);
                AvailableWifis.Add(vm);
            }

            IsUpdatingNetworks = false;
        }

        partial void OnSelectedInterfaceChanged(InterfaceInfo? value) {
            UpdateAvailableNetworks();
        }

        private bool CanUpdateAvailableNetworks() => SelectedInterface is not null &&
                                                     !IsUpdatingNetworks;
    }
}
