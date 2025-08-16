using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.ApplicationModel;

namespace ContadorVoz
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        bool escuchando = false;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            IncrementarContador();
        }

        private async void OnStartVoiceAgent(object sender, EventArgs e)
        {
            // Pedir permisos (NET 8 necesita ambos)
            var micStatus = await Permissions.RequestAsync<Permissions.Microphone>();
            var speechStatus = await Permissions.RequestAsync<Permissions.Speech>();

            if (micStatus != PermissionStatus.Granted || speechStatus != PermissionStatus.Granted)
            {
                await DisplayAlert("Permiso denegado",
                    "No se puede usar el reconocimiento de voz si no se aceptan los permisos.", "OK");
                return;
            }

            // Inicializar el servicio de reconocimiento de voz
            var config = SpeechConfig.FromSubscription("YOUR_SUBSCRIPTION_KEY", "YOUR_REGION");
            var recognizer = new SpeechRecognizer(config);

            escuchando = true;
            await DisplayAlert(
                "Agente de voz",
                "Diga 'incrementar', 'aumentar' o 'sube' para aumentar el contador.",
                "OK"
            );

            // Ciclo que escucha constantemente
            while (escuchando)
            {
                var result = await recognizer.RecognizeOnceAsync();

                if (result.Reason == ResultReason.RecognizedSpeech && !string.IsNullOrWhiteSpace(result.Text))
                {
                    var comando = result.Text.ToLower();

                    if (comando.Contains("incrementar") ||
                        comando.Contains("aumentar") ||
                        comando.Contains("sube") ||
                        comando.Contains("incrementa"))
                    {
                        IncrementarContador();
                    }
                }
            }
        }

        private void IncrementarContador()
        {
            count++;
            CounterLabel.Text = $"Contador: {count}";
        }
    }
}
