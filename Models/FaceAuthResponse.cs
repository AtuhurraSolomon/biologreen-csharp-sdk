using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BioLogreen.Sdk.Models
{
    /// <summary>
    /// Represents the successful JSON response from the BioLogreen API.
    /// </summary>
    public class FaceAuthResponse
    {
        /// <summary>
        /// The unique ID of the end-user in the BioLogreen system.
        /// </summary>
        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        /// <summary>
        /// Indicates if the user was newly created during this API call.
        /// </summary>
        [JsonPropertyName("is_new_user")]
        public bool IsNewUser { get; set; }

        /// <summary>
        /// A dictionary of any custom fields associated with the user.
        /// </summary>
        [JsonPropertyName("custom_fields")]
        public Dictionary<string, object>? CustomFields { get; set; }
    }
}