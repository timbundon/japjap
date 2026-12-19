using System;

namespace App.Models;

public class Deck {
    public int Id{get;set;}
    public int OwnerId{get;set;}
    public string Name{get;set;} = "";
};

public record CreateDeckRequest(string Name);
public record UpdateDeckRequest(string? Name);