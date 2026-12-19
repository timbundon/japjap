using System;

namespace App.Models;

public enum TrainingMode {
    AudioToRussian,
    FuriganaToRussian,
    RussianToJapaneseType,
    RussianToJapaneseDraw
}

public class CardStatistics {
    public int Id{get;set;}
    public int UserId{get;set;}
    public int CardId{get;set;}
    public double Stability{get;set;}
    public double Difficulty{get;set;}
    public DateTime Due{get;set;}
    public DateTime? LastReview{get;set;}
    public TrainingMode Mode{get;set;}
};