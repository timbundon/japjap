using System;
using App.Models;
namespace App.Services;

public class TTSService(UploadsService uploads) {
    private HttpClient Http = new HttpClient{Timeout = TimeSpan.FromSeconds(120)};
    public async Task<byte[]> TextToSpeech(string input, VoiceActor actor) {
        string url = "http://127.0.0.1:1234/v1/audio/speech";
        string reference_audio_path = uploads.GetFilePath(actor.ReferenceAudioId);
        var payload = new {model = "s2-pro", input = input, response_format = "wav", voice_ref = reference_audio_path, reference_text = actor.ReferenceTranscription};
        using HttpResponseMessage response = await Http.PostAsJsonAsync(url, payload);
        if (!response.IsSuccessStatusCode) {
            return [];
        }
        byte[] sound_bytes = await response.Content.ReadAsByteArrayAsync();
        return sound_bytes;
    }
};