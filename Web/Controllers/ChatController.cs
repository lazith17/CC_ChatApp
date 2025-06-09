using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using Web.Models;

namespace Web.Controllers
{
    public class ChatController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiBaseUrl = "https://localhost:5001/api/chat/start"; // Update with your API URL

        public ChatController()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri(ApiBaseUrl) };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> StartChat()
        {
            var response = await _httpClient.PostAsync("start", null);
            var result = new StartChatViewModel();

            if (response.IsSuccessStatusCode)
            {
                //var content = await response.Content.ReadFromJsonAsync<dynamic>();
                var content = await response.Content.ReadAsStringAsync();

                //StartChatViewModel data = JsonSerializer.Deserialize<StartChatViewModel>(content);
                //string sessionId2 = data.SessionId;

                var Jsondata = JsonSerializer.Deserialize<JsonElement>(content);
                string sessionId = Jsondata.GetProperty("sessionId").GetString();
               
                result.SessionId = sessionId;
                result.Success = true;

                // Store session ID in TempData (or use session for production)
                TempData["SessionId"] = sessionId.ToString();
                return RedirectToAction("Chat", new { sessionId = result.SessionId });
            }
            else
            {
                result.ErrorMessage = await response.Content.ReadAsStringAsync();
                result.Success = false;
                return View("Index", result);
            }
        }

        public IActionResult Chat(Guid sessionId)
        {
            var model = new ChatViewModel
            {
                SessionId = sessionId,
                Status = "Connected",
                Messages = new List<ChatMessageViewModel>
                {
                    new ChatMessageViewModel
                    {
                        Text = "Welcome to Calamatta Cuschieri support. Please wait while we connect you to an agent.",
                        IsUser = false,
                        Timestamp = DateTime.Now
                    }
                }
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(Guid sessionId, string message)
        {
            // In a real implementation, you would send this to the backend API
            // var response = await _httpClient.PostAsJsonAsync($"message/{sessionId}", new { Message = message });

            var model = new ChatViewModel
            {
                SessionId = sessionId,
                NewMessage = string.Empty,
                Messages = new List<ChatMessageViewModel>
                {
                    new ChatMessageViewModel { Text = message, IsUser = true, Timestamp = DateTime.Now },
                    new ChatMessageViewModel { Text = "Agent is typing...", IsUser = false, Timestamp = DateTime.Now }
                },
                Status = "Active",
                AssignedAgent = "Agent John Doe" // This would come from the API
            };

            return PartialView("_ChatPartial", model);
        }

        [HttpPost]
        public async Task<IActionResult> PollSession(Guid sessionId)
        {
            // In a real implementation, you would poll the backend API
            // var response = await _httpClient.PostAsync($"poll/{sessionId}", null);

            var model = new ChatViewModel
            {
                SessionId = sessionId,
                Status = "Active",
                AssignedAgent = "Agent John Doe" // This would come from the API
            };

            return Json(model);
        }
    }
}