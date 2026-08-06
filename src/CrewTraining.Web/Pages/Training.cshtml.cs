using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrewTraining.Web.Pages;

public class TrainingModel : PageModel
{
    public Guid? SessionId { get; set; }
    public List<ChatMessage> Messages { get; set; } = new();
    public bool ShowNewSessionForm { get; set; } = true;
    public bool IsGenerating { get; set; }
    public bool IsThinking { get; set; }

    public async Task<IActionResult> OnPostGenerateAsync(string topic, int difficulty)
    {
        try
        {
            using var client = new HttpClient();
            var response = await client.PostAsJsonAsync("https://localhost:7238/api/training/generate-scenario", new
            {
                UserId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Topic = topic ?? "общение с пассажирами",
                Difficulty = difficulty
            });

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<JsonElement>();
                SessionId = Guid.Parse(result.GetProperty("sessionId").GetString()!);
                var phrase = result.GetProperty("passengerFirstPhrase").GetString()!;

                Messages.Add(new ChatMessage { Role = "passenger", Content = phrase });
                ShowNewSessionForm = false;
            }
        }
        catch { }

        return Page();
    }

    public async Task<IActionResult> OnPostSubmitAsync(Guid sessionId, string userResponse)
    {
        SessionId = sessionId;
        IsThinking = true;

        Messages.Add(new ChatMessage { Role = "crew", Content = userResponse });

        try
        {
            using var client = new HttpClient();
            var response = await client.PostAsJsonAsync("https://localhost:7238/api/training/submit-response", new
            {
                SessionId = sessionId,
                UserResponse = userResponse
            });

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<JsonElement>();
                var eval = result.GetProperty("evaluation");

                var score = eval.GetProperty("total_score").GetInt32();
                var criteria = eval.GetProperty("criteria");
                var violations = new List<string>();
                if (eval.TryGetProperty("rules_violated", out var v))
                    violations = v.EnumerateArray().Select(x => x.GetString()!).ToList();

                Messages.Add(new ChatMessage
                {
                    Role = "evaluation",
                    Content = eval.GetProperty("strengths")[0].GetString() ?? "",
                    Score = score,
                    Empathy = criteria.GetProperty("empathy").GetInt32(),
                    ProblemSolving = criteria.GetProperty("problem_solving").GetInt32(),
                    RulesCompliance = criteria.GetProperty("rules_compliance").GetInt32(),
                    Clarity = criteria.GetProperty("clarity").GetInt32(),
                    Violations = violations
                });

                var nextPhrase = result.GetProperty("nextPassengerPhrase").GetString();
                if (!string.IsNullOrEmpty(nextPhrase))
                {
                    Messages.Add(new ChatMessage { Role = "passenger", Content = nextPhrase });
                }
            }
        }
        catch { }
        finally { IsThinking = false; }

        return Page();
    }

    public class ChatMessage
    {
        public string Role { get; set; } = "";
        public string Content { get; set; } = "";
        public int? Score { get; set; }
        public int? Empathy { get; set; }
        public int? ProblemSolving { get; set; }
        public int? RulesCompliance { get; set; }
        public int? Clarity { get; set; }
        public List<string>? Violations { get; set; }
    }
}
