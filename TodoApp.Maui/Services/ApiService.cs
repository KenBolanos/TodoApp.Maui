using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using TodoApp.Maui.DTOs;
using TodoApp.Maui.Models;

namespace TodoApp.Maui.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        #if ANDROID
                // Android emulator maps 10.0.2.2 to the host machine's localhost
                private const string BaseUrl = "http://10.0.2.2:5150/api";
        #else
            // iOS simulator / Windows can use localhost directly
            private const string BaseUrl = "http://localhost:5150/api";
        #endif

        public ApiService()
        {
            _http = new HttpClient();
        }

        public async Task<LoginResponse?> LoginAsync(string username, string password)
        {
            var resp = await _http.PostAsJsonAsync($"{BaseUrl}/auth/login",
                new LoginRequest { Username = username, Password = password });

            if (!resp.IsSuccessStatusCode) return null;
            return await resp.Content.ReadFromJsonAsync<LoginResponse>();
        }

        public async Task<List<TodoTask>> GetTasksAsync(int userId, string? search = null)
        {
            var url = $"{BaseUrl}/tasks?userId={userId}";
            if (!string.IsNullOrWhiteSpace(search))
                url += $"&search={Uri.EscapeDataString(search)}";

            var result = await _http.GetFromJsonAsync<List<TodoTask>>(url);
            return result ?? new List<TodoTask>();
        }

        public async Task<(bool Success, string Message)> RegisterAsync(RegisterRequest req)
        {
            var resp = await _http.PostAsJsonAsync($"{BaseUrl}/auth/register", req);
            var message = await resp.Content.ReadAsStringAsync();
            return (resp.IsSuccessStatusCode, message);
        }

        public Task AddTaskAsync(int userId, TodoTask task) =>
            _http.PostAsJsonAsync($"{BaseUrl}/tasks?userId={userId}", task);

        public Task UpdateTaskAsync(int userId, TodoTask task) =>
            _http.PutAsJsonAsync($"{BaseUrl}/tasks/{task.TaskID}?userId={userId}", task);

        public Task ToggleTaskAsync(int userId, int taskId) =>
            _http.PatchAsync($"{BaseUrl}/tasks/{taskId}/toggle?userId={userId}", null);

        public Task DeleteTaskAsync(int userId, int taskId) =>
            _http.DeleteAsync($"{BaseUrl}/tasks/{taskId}?userId={userId}");
    }
}
