using System;

namespace App.Models;

public class Card {
    public int Id{get;set;}
    public int DeckId{get;set;}
    public string WordPlain{get;set;} = "";
    public string WordHtml{get;set;} = "";
    public string WordTranslation{get;set;} = "";
    public string SentencePlain{get;set;} = "";
    public string SentenceHtml{get;set;} = "";
    public string SentenceTranslation{get;set;} = "";
    public string ContextHint{get;set;} = "";
    public string AudioId{get;set;} = "";
};

//raw_japanese_sentence: わたしは[学校|がっこう]へ{[行|い]きます}
//raw_russian_sentence: Я в школу {иду}
public record CreateCardRequest(int voice_actor_id, string raw_russian_sentence, string raw_japanese_sentence, string context_hint);
public record CardAnswerRequest(ReviewRating rating, TrainingMode mode);