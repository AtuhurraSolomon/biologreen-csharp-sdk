using BioLogreen.Sdk.Exceptions;
using BioLogreen.Sdk.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace BioLogreen.Sdk
{
    /// <summary>
    /// The main client for interacting with the BioLogreen API.
    /// This class is the primary entry point for the SDK and is designed to be thread-safe.
    /// It is recommended to create a single instance of this client and reuse it throughout your application's lifecycle.
    /// </summary>
    public class BioLogreenClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private static readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="BioLogreenClient"/> class.
        /// </summary>
        /// <param name="apiKey">Your secret API key for authentication.</param>
        /// <param name="baseUrl">The base URL for the BioLogreen API. Defaults to the production URL if null or empty.</param>
        public BioLogreenClient(string apiKey, string? baseUrl = null)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("API key cannot be null or empty.", nameof(apiKey));
            }

            _httpClient = new HttpClient();

            string finalBaseUrl = string.IsNullOrWhiteSpace(baseUrl) ? "https://api.biologreen.com/v1/" : baseUrl;
            if (!finalBaseUrl.EndsWith("/"))
            {
                finalBaseUrl += "/";
            }

            _httpClient.BaseAddress = new Uri(finalBaseUrl);
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("BioLogreen-CSharp-Sdk/0.1.0");
            _httpClient.DefaultRequestHeaders.Add("X-API-KEY", apiKey);
        }

        /// <summary>
        /// Asynchronously registers a new user by their face.
        /// </summary>
        /// <param name="imageBytes">The raw byte array of the user's face image.</param>
        /// <param name="customFields">An optional dictionary of custom data to store with the user.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>A Task that represents the asynchronous operation. The task result contains the <see cref="FaceAuthResponse"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown if imageBytes is null.</exception>
        /// <exception cref="BioLogreenApiException">Thrown if the API returns a non-successful status code.</exception>
        /// <exception cref="HttpRequestException">Thrown if a network error occurs.</exception>
        public async Task<FaceAuthResponse> SignupWithFaceAsync(byte[] imageBytes, Dictionary<string, object>? customFields = null, CancellationToken cancellationToken = default)
        {
            if (imageBytes == null) throw new ArgumentNullException(nameof(imageBytes));

            var imageBase64 = Convert.ToBase64String(imageBytes);
            var requestPayload = new SignupRequest(imageBase64, customFields);
            var jsonContent = JsonSerializer.Serialize(requestPayload, _jsonSerializerOptions);

            return await _postAsync<FaceAuthResponse>("auth/signup-face", jsonContent, cancellationToken);
        }

        /// <summary>
        /// Asynchronously authenticates an existing user by their face.
        // </summary>
        /// <param name="imageBytes">The raw byte array of the user's face image.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>A Task that represents the asynchronous operation. The task result contains the <see cref="FaceAuthResponse"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown if imageBytes is null.</exception>
        /// <exception cref="BioLogreenApiException">Thrown if the API returns a non-successful status code (e.g., face not found).</exception>
        /// <exception cref="HttpRequestException">Thrown if a network error occurs.</exception>
        public async Task<FaceAuthResponse> LoginWithFaceAsync(byte[] imageBytes, CancellationToken cancellationToken = default)
        {
            if (imageBytes == null) throw new ArgumentNullException(nameof(imageBytes));

            var imageBase64 = Convert.ToBase64String(imageBytes);
            var requestPayload = new LoginRequest(imageBase64);
            var jsonContent = JsonSerializer.Serialize(requestPayload, _jsonSerializerOptions);

            // --- MODIFICATION 3: Remove the leading slash from the endpoint. ---
            return await _postAsync<FaceAuthResponse>("auth/login-face", jsonContent, cancellationToken);
        }

        private async Task<T> _postAsync<T>(string endpoint, string jsonContent, CancellationToken cancellationToken)
        {
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);

            var responseStream = await response.Content.ReadAsStreamAsync();

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(responseStream, _jsonSerializerOptions, cancellationToken);
                var detail = errorContent != null && errorContent.ContainsKey("detail") ? errorContent["detail"] : "An unknown API error occurred.";
                throw new BioLogreenApiException(detail, response.StatusCode);
            }

            var result = await JsonSerializer.DeserializeAsync<T>(responseStream, _jsonSerializerOptions, cancellationToken);
            if (result == null)
            {
                throw new BioLogreenApiException("Failed to deserialize the API response.", response.StatusCode);
            }
            return result;
        }

        /// <summary>
        /// Releases the unmanaged resources used by the <see cref="BioLogreenClient"/> and optionally disposes of the managed resources.
        /// </summary>
        public void Dispose()
        {
            _httpClient?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}

