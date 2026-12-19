using System;
using Microsoft.EntityFrameworkCore;
using App.Data;
using App.Models;
using App.Services;

namespace App;

public class CurrentUser {
    public int UserId{get;}
    public CurrentUser(int user_id) {
        UserId = user_id;
    }
    public static async ValueTask<CurrentUser?> BindAsync(HttpContext context) {
        string? token = context.Request.Cookies["session_token"];
        if (token is null) return null;
        var auth = context.RequestServices.GetRequiredService<AuthService>();
        int? user_id = await auth.TokenToUserId(token);
        if (user_id is null) return null;
        return new CurrentUser(user_id.Value);
    }
}

public record SentenceParseResult(string SentencePlain, string SentenceHtml, string WordPlain, string WordHtml);

class Program {
    private static SentenceParseResult ParseRawSentence(string raw_sentence) {
        string sentence_plain = "";
        string sentence_html = "";
        string word_plain = "";
        string word_html = "";
        bool is_reading = false;
        bool is_word = false;
        foreach (char c in raw_sentence) {
            //わたしは[学校|がっこう]へ{[行|い]きます}
            if (c == '[') {
                sentence_html += "<ruby>";
                if (is_word) {
                    word_html += "<ruby>";
                }
            } else if (c == '|') {
                is_reading = true;
                sentence_html += "<rt>";
                if (is_word) {
                    word_html += "<rt>";
                }
            } else if (c == ']') {
                is_reading = false;
                sentence_html += "</rt></ruby>";
                if (is_word) {
                    word_html += "</rt></ruby>";
                }
            } else if (c == '{') {
                is_word = true;  
            } else if (c == '}') {
                is_word = false;  
            } else {
                if (!is_reading) {
                    sentence_plain += c;
                    if (is_word) {
                        word_plain += c;
                    }
                }
                sentence_html += c;
                if (is_word) {
                    word_html += c;
                }
            }
        }
        return new SentenceParseResult(sentence_plain, sentence_html, word_plain, word_html);
    }
    public static void Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);
        var connection_string = builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection_string));
        builder.Services.AddScoped<AuthService>();
        builder.Services.AddScoped<TTSService>();
        var app = builder.Build();
        app.UseDefaultFiles();
        app.UseStaticFiles();

        using (var scope = app.Services.CreateScope()) {
            AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        }

        var users_api = app.MapGroup("/api/users");
        var decks_api = app.MapGroup("/api/decks");
        var audio_api = app.MapGroup("/api/audio");

        app.MapGet("/health", async () => {
            return Results.Ok(new {message = "running"});
        });

        users_api.MapGet("/", async (AppDbContext db) => {
            List<User> users = await db.Users.OrderBy(user => user.Id).ToListAsync();
            return Results.Ok(users);
        });

        users_api.MapGet("/{id:int}", async (AppDbContext db, int user_id) => {
            User? user = db.Users.Find(user_id);
            if (user is null) {
                return Results.NotFound(new {message = "user not found", id = user_id});
            }
            return Results.Ok(user);
        });

        users_api.MapPost("/register", async (AuthService auth, RegisterUserRequest request) => {
            string sanitized_pseudonym = (request.Pseudonym ?? "").Trim();
            string sanitized_password = (request.Password ?? "").Trim();
            
            User? user = await auth.Register(sanitized_pseudonym, sanitized_password);
            if (user is null) {
                return Results.BadRequest(new {message = "something went wrong while registration process"});
            }

            return Results.Created($"/api/users/{user.Id}", user);
        });

        users_api.MapPost("/login", async (AppDbContext db, AuthService auth, HttpContext http_context, LoginUserRequest request) => {
            string sanitized_pseudonym = (request.Pseudonym ?? "").Trim();
            string sanitized_password = (request.Password ?? "").Trim();
            
            string? raw_token = await auth.Login(sanitized_pseudonym, sanitized_password);
            if (raw_token is null) {
                return Results.BadRequest(new {message = "pseudonym or password is incorrect"});
            }

            http_context.Response.Cookies.Append("session_token", raw_token, new CookieOptions {HttpOnly = true, Secure = false, SameSite = SameSiteMode.Lax, Expires = DateTimeOffset.UtcNow.AddDays(30)});

            return Results.Ok(new {message = "success"});
        });

        users_api.MapPost("/logout", async (HttpContext http_context) => {
            http_context.Response.Cookies.Delete("session_token");
            return Results.NoContent(); 
        });

        decks_api.MapGet("/", async (AppDbContext db) => {
            List<Deck> decks = await db.Decks.OrderBy(d => d.Id).ToListAsync();
            return Results.Ok(decks);
        });

        decks_api.MapGet("/{deck_id:int}", async (AppDbContext db, int deck_id) => {
            Deck? deck = await db.Decks.FindAsync(deck_id); 
            if (deck is null) {
                return Results.NotFound(new {message = "deck not found", id = deck_id});
            }
            return Results.Ok(deck);
        });

        decks_api.MapPost("/", async (AppDbContext db, CreateDeckRequest request, CurrentUser current_user) => {
            bool taken = await db.Decks.AnyAsync(d => d.Name == request.Name);
            if (taken) {
                return Results.Conflict(new {message = "name is already taken"});
            }
            Deck new_deck = new Deck {OwnerId = current_user.UserId, Name = request.Name};
            db.Decks.Add(new_deck);
            await db.SaveChangesAsync();
            return Results.Created($"/api/decks/{new_deck.Id}", new_deck);
        });

        decks_api.MapPatch("/{deck_id:int}", async (AppDbContext db, UpdateDeckRequest request, int deck_id, CurrentUser current_user) => {
            Deck? deck = await db.Decks.FindAsync(deck_id);
            if (deck is null) {
                return Results.NotFound(new {message = "deck is not found"});
            }
            if (deck.OwnerId != current_user.UserId) {
                return Results.Unauthorized();
            }
            if (request.Name is not null) {
                bool taken = await db.Decks.AnyAsync(d => d.Name == request.Name);
                if (taken) {
                    return Results.Conflict(new {message = "name is already taken"});
                }
                deck.Name = request.Name;
            }
            await db.SaveChangesAsync();
            return Results.Ok(new {message = "changes has been aplied"});
        });

        decks_api.MapDelete("/{deck_id:int}", async (AppDbContext db, TTSService tts, int deck_id, CurrentUser current_user) => {
            Deck? deck = await db.Decks.FindAsync(deck_id);
            if (deck is null) {
                return Results.NotFound(new {message = "deck not found", id = deck_id});
            }
            else if (deck.OwnerId != current_user.UserId) {
                return Results.Unauthorized();
            }
            List<string> doomed_files = await db.Cards.Where(card => card.DeckId == deck.Id).Select(card => card.AudioId).ToListAsync();
            foreach (string file_id in doomed_files) {
                tts.DeleteSound(file_id);
            }
            db.Decks.Remove(deck);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        decks_api.MapGet("/{deck_id:int}/cards", async (AppDbContext db, int deck_id) => {
            List<Card> cards = await db.Cards.Where(card => card.DeckId == deck_id).OrderBy(card => card.Id).ToListAsync();
            return Results.Ok(cards);
        });

        decks_api.MapGet("/{deck_id:int}/cards/{card_id:int}", async (AppDbContext db, int deck_id, int card_id) => {
            Card? card = await db.Cards.FindAsync(card_id);
            if (card is null) {
                return Results.NotFound(new {message = "card not found", id = card_id});
            }
            return Results.Ok(card);
        });

        decks_api.MapPost("/{deck_id:int}/cards", async (AppDbContext db, TTSService tts, CreateCardRequest request, int deck_id, CurrentUser current_user) => {
            Deck? deck = await db.Decks.FindAsync(deck_id);
            if (deck is null) {
                return Results.NotFound(new {message = "deck not found", id = deck_id});
            } else if (deck.OwnerId != current_user.UserId) {
                return Results.Unauthorized();
            }
            SentenceParseResult jap_parse_result = ParseRawSentence(request.raw_japanese_sentence);
            SentenceParseResult rus_parse_result = ParseRawSentence(request.raw_russian_sentence);
            string? audio_id = await tts.TextToSpeech(jap_parse_result.SentencePlain);
            if (audio_id is null) {
                return Results.InternalServerError();
            }
            Card card = new Card {ContextHint = request.context_hint, DeckId = deck_id, AudioId = audio_id, SentenceHtml = jap_parse_result.SentenceHtml, SentencePlain = jap_parse_result.SentencePlain, SentenceTranslation = rus_parse_result.SentencePlain, WordTranslation = rus_parse_result.WordPlain, WordHtml = jap_parse_result.WordHtml, WordPlain = jap_parse_result.WordPlain};
            db.Cards.Add(card);
            await db.SaveChangesAsync();
            return Results.Created($"/decks/{deck_id}/cards/{card.Id}", card);
        });

        audio_api.MapGet("/{audio_id}", async (TTSService tts, string audio_id) => {
            byte[] audio = await tts.GetSound(audio_id);
            if (audio.Length == 0) {
                return Results.NotFound(new {message = "audio not found", id = audio_id});
            }
            return Results.Bytes(contents: audio, contentType: "audio/mpeg");
        });

        app.MapGet("/secret", async (CurrentUser? current_user) => {
            if (current_user is null) {
                return Results.NotFound(new {message = "nothing is here"});
            }
            return Results.Ok(new {message = "welcome master"});
        });

        app.MapGet("/test", async () => { 
            string input = "わたしは[学校|がっこう]へ{[行|い]きます}";
            SentenceParseResult result = ParseRawSentence(input);
            return Results.Ok(new {sentence_plain = result.SentencePlain, sentence_html = result.SentenceHtml, word_plain = result.WordPlain, word_html = result.WordHtml});  
        });

        app.Run();

    }
}
