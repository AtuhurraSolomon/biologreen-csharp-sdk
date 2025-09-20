using System.Text.Json.Serialization;

namespace BioLogreen.Sdk.Models
{
    /// <summary>
    /// Represents the JSON payload for a face login request.
    /// </summary>
    internal class LoginRequest
    {
        /// <summary>
        /// The Base64 encoded string of the user's image.
        /// </summary>
        [JsonPropertyName("image_base64")]
        public string ImageBase64 { get; }

        /// <summary>
        /// Creates a new instance of the LoginRequest.
        /// </summary>
        /// <param name="imageBase64">The Base64 encoded image string.</param>
        public LoginRequest(string imageBase64)
        {
            ImageBase64 = imageBase64;
        }
    }
}