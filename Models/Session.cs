using System;

namespace App.Models;

public class Session {
    public int Id{get;set;}
    public int UserId{get;set;}
    public string TokenHash{get;set;} = "";
    public DateTimeOffset ExpiresAt{get;set;}
}