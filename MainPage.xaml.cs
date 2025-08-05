using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;
using System.Threading.Tasks;
       

namespace ObligatorioTecnologias
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private async void btnHuella_Clicked(object sender, EventArgs e)
        {
            try
            {
                var request = new AuthenticationRequestConfiguration("Probar huella", "Para probar la huella");

                var result = await CrossFingerprint.Current.AuthenticateAsync(request);

                if (result.Authenticated)
                {
                    btnFotoyVideo.Background = new Color(200, 200, 200);
                }
                else
                {
                    await DisplayAlert("Error", "Error con la huella", "Cerrar");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hacer login", "Activar login", "cerrar");
               
            }

        }

        private async void btnFotoyVideo_Clicked(object sender, EventArgs e)
        {
            Preferences.Set("VerNoticias", false);

            if (DeviceInfo.Current.Platform == DevicePlatform.WinUI)
            {
                try
                {
                    var foto = await MediaPicker.CapturePhotoAsync();
                    if (foto != null)
                    {
                        var stream = await foto.OpenReadAsync();
                        await DisplayAlert("Genial", "Foto sacada correctamente", "OK");
                    }
                }
                catch (Exception ex)
                {
                    DisplayAlert("Error", "Mensaje de error", "Cerrar");
                    throw;
                }
            }
            
        }

        private async void btnGPS_Clicked(object sender, EventArgs e)
        {
            try
            {
                var location = await Geolocation.GetLastKnownLocationAsync();
                if (location != null)
                {
                    await DisplayAlert("Localizacion", "Latitud: " + location.Latitude + " Longitud: " + location.Longitude, "cerrar");
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", "Mensaje de error", "Cerrar");
                throw;
            }
        }
    }

}
