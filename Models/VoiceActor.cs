using System;

namespace App.Models;

public class VoiceActor {
    public int Id{get;set;}
    public string Name{get;set;} = "";
    public string Description{get;set;} = "";
    public string ReferenceAudioId{get;set;} = "";
    public string ReferenceTranscription{get;set;} = "";
};

public record CreateVoiceActorRequest(string Name, string Description, string ReferenceAudioBase64, string ReferenceTranscription); // also audio file