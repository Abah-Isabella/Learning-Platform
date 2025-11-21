using System.Text;
using System.Text.Json;

namespace LearningPlatform.Services
{
    public class AIService
    {
        private readonly HttpClient _httpClient;

        private const string HUGGINGFACE_API_KEY = "YOUR_NEW_API_KEY_HERE";


        public AIService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {HUGGINGFACE_API_KEY}");
            _httpClient.Timeout = TimeSpan.FromSeconds(120);
        }

        public async Task<string> SummarizeText(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text) || text.Length < 50)
                {
                    return "Error: Please provide at least 50 characters of text.";
                }

                // Truncate if too long
                if (text.Length > 2000)
                {
                    text = text.Substring(0, 2000);
                }

                // Try different models that are more stable
                var modelsToTry = new[]
                {
                    "Falconsai/text_summarization",
                    "facebook/bart-large-cnn",
                    "sshleifer/distilbart-cnn-12-6",
                    "t5-small",
                    "google/pegasus-xsum"
                };

                string lastError = "";

                foreach (var model in modelsToTry)
                {
                    try
                    {
                        Console.WriteLine($"\n=== Trying model: {model} ===");
                        var url = $"https://api-inference.huggingface.co/models/{model}";

                        var payload = new
                        {
                            inputs = text,
                            parameters = new Dictionary<string, object>
                            {
                                { "max_length", 130 },
                                { "min_length", 30 },
                                { "do_sample", false }
                            },
                            options = new Dictionary<string, object>
                            {
                                { "wait_for_model", true },
                                { "use_cache", true }
                            }
                        };

                        var jsonContent = JsonSerializer.Serialize(payload);
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        var response = await _httpClient.PostAsync(url, content);
                        var responseText = await response.Content.ReadAsStringAsync();

                        Console.WriteLine($"Status: {response.StatusCode}");
                        Console.WriteLine($"Response preview: {responseText.Substring(0, Math.Min(300, responseText.Length))}");

                        // Skip if it's an HTML error page
                        if (responseText.Contains("<!doctype") || responseText.Contains("<html"))
                        {
                            Console.WriteLine("Skipping - HTML error page received");
                            lastError = $"Model {model}: HTML error page (possibly deprecated endpoint)";
                            continue;
                        }

                        // Handle 503 - model loading
                        if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
                        {
                            Console.WriteLine("Model is loading, waiting 15 seconds...");
                            await Task.Delay(15000);

                            // Retry once
                            response = await _httpClient.PostAsync(url, content);
                            responseText = await response.Content.ReadAsStringAsync();
                            Console.WriteLine($"Retry Status: {response.StatusCode}");
                        }

                        // Check for success
                        if (response.IsSuccessStatusCode)
                        {
                            try
                            {
                                using (JsonDocument doc = JsonDocument.Parse(responseText))
                                {
                                    string summary = null;

                                    // Array response
                                    if (doc.RootElement.ValueKind == JsonValueKind.Array && doc.RootElement.GetArrayLength() > 0)
                                    {
                                        var firstElement = doc.RootElement[0];

                                        // Try summary_text
                                        if (firstElement.TryGetProperty("summary_text", out JsonElement summaryElement))
                                        {
                                            summary = summaryElement.GetString();
                                        }
                                        // Try generated_text (for T5 models)
                                        else if (firstElement.TryGetProperty("generated_text", out JsonElement generatedElement))
                                        {
                                            summary = generatedElement.GetString();
                                        }
                                    }
                                    // Object response
                                    else if (doc.RootElement.TryGetProperty("summary_text", out JsonElement summaryProp))
                                    {
                                        summary = summaryProp.GetString();
                                    }
                                    else if (doc.RootElement.TryGetProperty("generated_text", out JsonElement genProp))
                                    {
                                        summary = genProp.GetString();
                                    }

                                    // Validate summary
                                    if (!string.IsNullOrEmpty(summary) &&
                                        !summary.Contains("<svg") &&
                                        !summary.Contains("<?xml") &&
                                        !summary.Contains("<html") &&
                                        summary.Length > 15)
                                    {
                                        Console.WriteLine($"✓ Success with model: {model}");
                                        return summary;
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Invalid summary from {model}");
                                        lastError = $"Model {model}: Invalid summary format";
                                    }
                                }
                            }
                            catch (JsonException ex)
                            {
                                Console.WriteLine($"JSON error: {ex.Message}");
                                lastError = $"Model {model}: JSON parsing error";
                                continue;
                            }
                        }
                        else
                        {
                            lastError = $"Model {model}: HTTP {response.StatusCode}";
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error with {model}: {ex.Message}");
                        lastError = $"Model {model}: {ex.Message}";
                        continue;
                    }
                }

                // All models failed
                return $"❌ Unable to generate summary. Last error: {lastError}\n\nPlease check:\n1. Your API key is valid at https://huggingface.co/settings/tokens\n2. You have a stable internet connection\n3. The Hugging Face service is operational";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fatal error: {ex.Message}");
                return $"❌ Error: {ex.Message}";
            }
        }

        public async Task<string> SpinText(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    return "Error: Please provide text to paraphrase.";
                }

                if (text.Length > 1000)
                {
                    text = text.Substring(0, 1000);
                }

                var url = "https://api-inference.huggingface.co/models/tuner007/pegasus_paraphrase";

                var payload = new { inputs = text };
                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode && !responseText.Contains("<!doctype"))
                {
                    using (JsonDocument doc = JsonDocument.Parse(responseText))
                    {
                        if (doc.RootElement.ValueKind == JsonValueKind.Array && doc.RootElement.GetArrayLength() > 0)
                        {
                            var firstElement = doc.RootElement[0];
                            if (firstElement.TryGetProperty("generated_text", out JsonElement genText))
                            {
                                return genText.GetString() ?? "Could not generate paraphrase.";
                            }
                        }
                    }
                }

                return "Text paraphrasing is currently unavailable.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public async Task<List<string>> GenerateQuestions(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    return new List<string> { "Please provide text to generate questions from." };
                }

                var questions = new List<string>();
                var sentences = text.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
                               .Select(s => s.Trim())
                               .Where(s => !string.IsNullOrEmpty(s) && s.Length > 20)
                               .ToList();

                foreach (var sentence in sentences.Take(3))
                {
                    if (sentence.Length > 50)
                    {
                        var preview = sentence.Substring(0, Math.Min(60, sentence.Length));
                        questions.Add($"What can you tell me about: {preview}...?");
                    }
                }

                if (questions.Count < 3) questions.Add("What is the main idea of this text?");
                if (questions.Count < 4) questions.Add("Can you explain the key concepts mentioned?");
                if (questions.Count < 5) questions.Add("What are the important points in this content?");

                return questions.Take(5).ToList();
            }
            catch (Exception ex)
            {
                return new List<string> { $"Error: {ex.Message}" };
            }
        }
    }
}