using System;
namespace App.Services;

public class TTSService {
    private string AudiosPath = "Audios";
    private string SampleText = "Teto word of the day! Baguette! It's French for bread. Miku, have you seen mine? Oh, wait. I ate it.";
    private string st = "Oh hello everyone! I try singing new song today, but English words still little difficult for me. But I practice very hard! Maybe you can help teaching me? I want become better singer for all my friends who supporting me!";
    private HttpClient Http = new HttpClient{Timeout = TimeSpan.FromSeconds(120)};
    public TTSService() {
        if (!Directory.Exists(AudiosPath)) {
            Directory.CreateDirectory(AudiosPath);
        }
    }
    public async Task<string?> TextToSpeech(string input) {
        string url = "http://127.0.0.1:1234/v1/audio/speech";
        var payload = new {model = "s2-pro", input = input, response_format = "wav", voice_ref = "/external/Programs/japjap/sample_teto.wav", reference_text = SampleText};
        using HttpResponseMessage response = await Http.PostAsJsonAsync(url, payload);
        if (!response.IsSuccessStatusCode) {
            return null;
        }
        byte[] sound_bytes = await response.Content.ReadAsByteArrayAsync();
        string id = Guid.NewGuid().ToString();
        await File.WriteAllBytesAsync($"{AudiosPath}/{id}.wav", sound_bytes);
        return id;
    }
    public async Task<byte[]> GetSound(string audio_id) {
        string path = $"{AudiosPath}/{audio_id}.wav";
        byte[] bytes = await File.ReadAllBytesAsync(path);
        return bytes;
    }
    public void DeleteSound(string audio_id) {
        string path = $"{AudiosPath}/{audio_id}.wav";
        if (File.Exists(path)) {
            File.Delete(path);
        }
    }
};