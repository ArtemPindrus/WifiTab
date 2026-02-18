using CommunityToolkit.Mvvm.Input;
using ManagedNativeWifi;
using System;
using System.Threading.Tasks;

namespace WifiTab.ViewModels {
    public partial class AvailableWifiViewModel : ViewModelBase {
        private readonly AvailableNetworkInfo networkInfo;
        private readonly Guid interfaceId;

        public string Name { get; }

        public AvailableWifiViewModel(AvailableNetworkInfo networkInfo, Guid interfaceId) {
            this.networkInfo = networkInfo;

            Name = networkInfo.ProfileName;
            this.interfaceId = interfaceId;
        }

        [RelayCommand]
        private async Task ConnectAsync() {
            var timeout = TimeSpan.FromSeconds(10);

            await NativeWifi.ConnectNetworkAsync(interfaceId, Name, networkInfo.BssType, timeout);
        }
    }
}
