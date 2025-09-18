using Education_Platform.AI_Models;
using Microsoft.Extensions.Configuration; // Required for IConfiguration
using System;
using System.Collections.Generic;
using System.IO; // Required for File, Path, etc.
using System.Net.Http;
using System.Net.Http.Headers; // Required for HttpContent headers
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes; // Required for JsonNode
using System.Threading.Tasks;


namespace Education_Platform.Services.Ai_services
{
    // The class 'ChatPdfService' must implement ALL methods from 'IChatPdfService'
    public class ChatPdfService : IChatPdfService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        // In Services/ChatPdfService.cs

        // --- REPLACE THE OLD SummarizePdfAsync METHOD WITH THIS ---

        public async Task<string> SummarizePdfAsync(string sourceId, int wordCount)
        {
            // The correct approach is to use the standard chat message endpoint
            var requestUrl = "https://api.chatpdf.com/v1/chats/message";

            // We create a chat message that specifically asks the AI to summarize
            var summarizationPrompt = new List<ChatMessage>
    {
        new ChatMessage
        {
            Role = "user",
            Content = $"Please provide a concise summary of this document in approximately {wordCount} words."
        }
    };

            var requestData = new
            {
                sourceId = sourceId,
                messages = summarizationPrompt // Send our specific "summarize" question
            };

            var jsonContent = JsonSerializer.Serialize(requestData);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUrl)
            {
                Headers = { { "x-api-key", _apiKey } },
                Content = httpContent
            };

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                // The API returns a standard chat message object like: {"content": "This is the summary..."}
                var responseStream = await response.Content.ReadAsStreamAsync();
                var summaryMessage = await JsonSerializer.DeserializeAsync<ChatMessage>(responseStream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // Return the content of the message, which is our summary
                return summaryMessage?.Content ?? "The API returned an empty summary.";
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API call failed to summarize PDF. Status: {response.StatusCode}, Content: {errorContent}");
            }
        }
        public ChatPdfService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["ChatPdf:ApiKey"];
        }

        // --- THIS IS THE METHOD IMPLEMENTATION THAT WAS MISSING ---
        // It uploads the specified file to the ChatPDF API and returns the sourceId.
        public async Task<string> UploadPdfAndGetSourceIdAsync(string filePath)
        {
            var requestUrl = "https://api.chatpdf.com/v1/sources/add-file";

            using var fileStream = File.OpenRead(filePath);
            using var fileContent = new StreamContent(fileStream);
            using var formData = new MultipartFormDataContent();

            // The API documentation requires the file to be in a form field named "file"
            formData.Add(fileContent, "file", Path.GetFileName(filePath));

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUrl)
            {
                Headers = { { "x-api-key", _apiKey } },
                Content = formData
            };

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var jsonNode = JsonNode.Parse(jsonResponse);
                string sourceId = jsonNode["sourceId"].GetValue<string>();
                return sourceId;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API call failed to upload PDF. Status: {response.StatusCode}, Content: {errorContent}");
            }
        }
        // This is the prompt we will send to the AI
        private const string QuizGenerationPrompt = @"
Generate a quiz based on the content of the provided document. The quiz must contain exactly 5 multiple-choice questions and 5 true/false questions.
The target audience is children, so make the questions clear and straightforward.
You MUST return the quiz in a single, minified JSON object and nothing else. Do not include any text, explanation, or markdown formatting before or after the JSON object.

The JSON object must have this exact structure:
{
  ""mcq_questions"": [
    {
      ""question"": ""(The question text)"",
      ""options"": [""(Option A)"", ""(Option B)"", ""(Option C)"", ""(Option D)""],
      ""correct_answer"": ""(The text of the correct option)""
    }
  ],
  ""true_false_questions"": [
    {
      ""question"": ""(The question text)"",
      ""correct_answer"": true
    }
  ]
}
"; // (Copy the full prompt from Step 1 here)

        // --- ADD THIS ENTIRE METHOD ---
        public async Task<string> GenerateQuizJsonAsync(string sourceId)
        {
            var requestUrl = "https://api.chatpdf.com/v1/chats/message";

            var quizPrompt = new List<ChatMessage>
        {
            new ChatMessage { Role = "user", Content = QuizGenerationPrompt }
        };

            var requestData = new
            {
                sourceId = sourceId,
                messages = quizPrompt
            };

            var jsonContent = JsonSerializer.Serialize(requestData);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUrl)
            {
                Headers = { { "x-api-key", _apiKey } },
                Content = httpContent
            };

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var responseStream = await response.Content.ReadAsStreamAsync();
                var quizMessage = await JsonSerializer.DeserializeAsync<ChatMessage>(responseStream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return quizMessage?.Content ?? "{}"; // Return the JSON string or an empty object
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API call failed to generate quiz. Status: {response.StatusCode}, Content: {errorContent}");
            }
        }

        // --- THIS METHOD WAS ALREADY HERE, BUT MUST BE INCLUDED ---
        // It sends a new message to the API using an existing sourceId.
        public async Task<ChatMessage> SendMessageAsync(string sourceId, List<ChatMessage> history)
        {
            var requestUrl = "https://api.chatpdf.com/v1/chats/message";

            var requestData = new
            {
                sourceId = sourceId,
                messages = history
            };

            var jsonContent = JsonSerializer.Serialize(requestData);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, requestUrl)
            {
                Headers = { { "x-api-key", _apiKey } },
                Content = httpContent
            };

            //try
            //{
                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var responseStream = await response.Content.ReadAsStreamAsync();
                    var botMessage = await JsonSerializer.DeserializeAsync<ChatMessage>(responseStream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    botMessage.Role = "bot";
                    return botMessage;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new ChatMessage { Role = "bot", Content = $"Error: {response.StatusCode} - {errorContent}" };
                }
        //    }
        //    catch (Exception ex)
        //    {
        //        return new ChatMessage { Role = "bot", Content = $"Network or parsing error: {ex.Message}" };
        //    }
        }
    }
}