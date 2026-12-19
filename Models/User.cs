using System;
using System.Text.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Models;

public class User {
    public static readonly double[] DefaultWeights = [0.4872, 1.4003, 3.7145, 13.8206, 5.1618, 1.2298, 0.8975, 0.031, 1.6474, 0.1367, 1.0461, 2.1072, 0.0793, 0.3246, 1.587, 0.2272, 2.8755];
    public int Id{get;set;}
    public string Pseudonym{get;set;} = "";
    public string PasswordHash{get;set;} = "";
    public string WeightsJson{get;set;} = JsonSerializer.Serialize(DefaultWeights);

    [NotMapped]
    public double[] Weights{
        get => JsonSerializer.Deserialize<double[]>(WeightsJson) ?? (double[])DefaultWeights.Clone();
        set => WeightsJson = JsonSerializer.Serialize(value);
    }
};

public record RegisterUserRequest(string Pseudonym, string Password);
public record LoginUserRequest(string Pseudonym, string Password);
public record UpdateUserRequest(string? Pseudonym, string? Password);