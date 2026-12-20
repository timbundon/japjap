using System;
using System.Text.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Models;

public class User {
    public static readonly double[] DefaultWeights = [0.212, 1.2931, 2.3065, 8.2956, 6.4133, 0.8334, 3.0194, 0.001, 1.8722, 0.1666, 0.796, 1.4835, 0.0614, 0.2629, 1.6483, 0.6014, 1.8729, 0.5425, 0.0912, 0.0658, 0.1542];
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