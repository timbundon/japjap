using System;

namespace App.Models;

public enum CardState: byte {
    New = 0,
    Learning = 1,
    Review = 2,
    Relearning = 3
}

public enum ReviewRating: byte {
    Again = 1,
    Good = 3
}

public enum TrainingMode: byte {
    AudioToRussian,
    FuriganaToRussian,
    RussianToJapaneseType,
    RussianToJapaneseDraw
}

public class CardStatistics {
    public int Id{get;set;}
    public int UserId{get;set;}
    public int CardId{get;set;}
    public TrainingMode Mode{get;set;}
    public CardState State{get;set;} = CardState.New;
    public double Stability{get;set;}
    public double Difficulty{get;set;}
    public DateTime Due{get;set;}
    public DateTime? LastReview{get;set;}
}

public class ReviewLog {
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CardId { get; set; }
    public TrainingMode Mode { get; set; }
    public ReviewRating Rating { get; set; }
    public DateTime ReviewedAt { get; set; }
}