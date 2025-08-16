using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;

public class SpeechService
{
    private SpeechRecognizer _recognizer;
    private bool _isRecognizing;

    public event Action<string> OnRecognized;

    public async Task InitializeAsync()
    {
        var config = SpeechConfig.FromSubscription("TU_KEY_AZURE", "REGION"); // Reemplaza con tu key
        config.SpeechRecognitionLanguage = "es-ES"; // Español

        var audioConfig = AudioConfig.FromDefaultMicrophoneInput();
        _recognizer = new SpeechRecognizer(config, audioConfig);

        _recognizer.Recognized += (s, e) =>
        {
            if (e.Result.Reason == ResultReason.RecognizedSpeech)
            {
                OnRecognized?.Invoke(e.Result.Text);
            }
        };
    }

    public async Task StartListening()
    {
        if (!_isRecognizing)
        {
            _isRecognizing = true;
            await _recognizer.StartContinuousRecognitionAsync();
        }
    }

    public async Task StopListening()
    {
        if (_isRecognizing)
        {
            _isRecognizing = false;
            await _recognizer.StopContinuousRecognitionAsync();
        }
    }
}
