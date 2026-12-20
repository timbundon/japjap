using App.Data;
using App.Models;
using Microsoft.EntityFrameworkCore;

namespace App.Services;

public class CardAnswerService(AppDbContext db) {
    private readonly double desired_retention = 0.90;
    public async Task<bool> Answer(CardAnswerRequest request, int card_id, int user_id) {
        CardStatistics? statistics = await db.CardsStatistics.FirstOrDefaultAsync(s => s.CardId == card_id && s.Mode == request.mode && s.UserId == user_id);
        if (statistics is null) {
            statistics = new CardStatistics {CardId = card_id, UserId = user_id, Difficulty = 0, Due = DateTime.UtcNow, LastReview = null, Mode = request.mode, Stability = 0, State = CardState.New};
            db.CardsStatistics.Add(statistics);
        }
        User? user = await db.Users.FindAsync(user_id);
        if (user is null) {
            return false;
        }
        double factor = Math.Pow(0.9, -1.0 / user.Weights[20]) - 1.0;
        DateTime nowUtc = DateTime.UtcNow;
        int g = (int)request.rating;

        if (statistics.LastReview == null || statistics.Stability <= 0) {
            statistics.Stability = user.Weights[g - 1];
            statistics.Difficulty = Math.Clamp(user.Weights[4] - Math.Exp(user.Weights[5] * (g - 1)) + 1.0, 1.0, 10.0);
            statistics.LastReview = nowUtc;
            if (request.rating == ReviewRating.Again) {
                statistics.State = CardState.Learning;
                statistics.Due = nowUtc.AddMinutes(10);
            } else {
                statistics.State = CardState.Review;
                double interval = Math.Max(1.0, Math.Round(statistics.Stability / factor * (Math.Pow(desired_retention, -1.0 / user.Weights[20]) - 1.0)));
                statistics.Due = nowUtc.AddDays(interval);
            }
        } else {
            double days = Math.Max(0.0, (nowUtc - statistics.LastReview.Value).TotalDays);
            double s_before = statistics.Stability;
            double d_before = statistics.Difficulty;
            double R = Math.Pow(1.0 + factor * (days / s_before), -user.Weights[20]);
            double d_good = Math.Clamp(user.Weights[4] - Math.Exp(user.Weights[5] * (3 - 1)) + 1.0, 1.0, 10.0);
            double step = d_before - user.Weights[6] * (g - 3);
            statistics.Difficulty = Math.Clamp(user.Weights[7] * d_good + (1.0 - user.Weights[7]) * step, 1.0, 10.0);

            if (days < 1.0) {
                double s_same = s_before * Math.Exp(user.Weights[17] * (g - 3 + user.Weights[18])) * Math.Pow(s_before, -user.Weights[19]);
                statistics.Stability = Math.Max(0.01, request.rating == ReviewRating.Again ? Math.Min(s_same, s_before) : Math.Max(s_same, s_before));
            } else if (request.rating == ReviewRating.Good) {
                double growth = Math.Exp(user.Weights[8]) * (11.0 - d_before) * Math.Pow(s_before, -user.Weights[9]) * (Math.Exp(user.Weights[10] * (1.0 - R)) - 1.0);
                statistics.Stability = Math.Max(0.01, s_before * (1.0 + growth));
            } else {
                double lapse = user.Weights[11] * Math.Pow(d_before, -user.Weights[12]) * (Math.Pow(s_before + 1.0, user.Weights[13]) - 1.0) * Math.Exp(user.Weights[14] * (1.0 - R));
                statistics.Stability = Math.Max(0.01, Math.Min(lapse, s_before));
            }

            statistics.LastReview = nowUtc;
            if (request.rating == ReviewRating.Again) {
                statistics.State = CardState.Relearning;
                statistics.Due = nowUtc.AddMinutes(10);
            } else {
                statistics.State = CardState.Review;
                double interval = Math.Max(1.0, Math.Round(statistics.Stability / factor * (Math.Pow(desired_retention, -1.0 / user.Weights[20]) - 1.0)));
                statistics.Due = nowUtc.AddDays(interval);
            }
        }
        await db.SaveChangesAsync();
        return true;
    }
};