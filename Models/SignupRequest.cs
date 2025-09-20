using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BioLogreen.Sdk.Models
{
    /// <summary>
    /// Represents the JSON payload for a face signup request.
    /// This object will be serialized and sent as the body of the POST request.
    /// </summary>
    public class SignupRequest
    {
        /// <summary>
        /// The Base64 encoded string of the user's image.
        /// </summary>
        [JsonPropertyName("image_base64")]
        public string ImageBase64 { get; }

        /// <summary>
        /// An optional dictionary of custom data to store with the user.
        /// </summary>
        [JsonPropertyName("custom_fields")]
        public Dictionary<string, object>? CustomFields { get; }

        /// <summary>
        /// Creates a new instance of the SignupRequest.
        /// </summary>
        /// <param name="imageBase64">The Base64 encoded image string.</param>
        /// <param name="customFields">Optional custom data for the user.</param>
        public SignupRequest(string imageBase64, Dictionary<string, object>? customFields)
        {
            ImageBase64 = imageBase64;
            CustomFields = customFields;
        }
    }
}