using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace PlacementAPI.Services
{
    public class RazorpayService
    {
        private readonly HttpClient _httpClient;
        private readonly string _secret;

        public RazorpayService(IConfiguration config, HttpClient httpClient)
        {
            var key = config["Razorpay:Key"] ?? throw new ArgumentNullException("Razorpay:Key");
            _secret = config["Razorpay:Secret"] ?? throw new ArgumentNullException("Razorpay:Secret");

            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://api.razorpay.com/v1/");
            var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{key}:{_secret}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);
        }

        public async Task<Dictionary<string, object>> CreateOrderAsync(long amountPaisa, string receipt)
        {
            var payload = new
            {
                amount = amountPaisa,
                currency = "INR",
                receipt,
                payment_capture = 1
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("orders", content);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Dictionary<string, object>>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })!;
        }

        public bool VerifySignature(string orderId, string paymentId, string signature)
        {
            var payload = $"{orderId}|{paymentId}";
            using var hmac = new HMACSHA256(Encoding.ASCII.GetBytes(_secret));
            var hash = hmac.ComputeHash(Encoding.ASCII.GetBytes(payload));
            var expected = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            return string.Equals(expected, signature, StringComparison.OrdinalIgnoreCase);
        }

        public bool VerifyWebhookSignature(string payload, string signature)
        {
            using var hmac = new HMACSHA256(Encoding.ASCII.GetBytes(_secret));
            var hash = hmac.ComputeHash(Encoding.ASCII.GetBytes(payload));
            var expected = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            return string.Equals(expected, signature, StringComparison.OrdinalIgnoreCase);
        }
    }
}