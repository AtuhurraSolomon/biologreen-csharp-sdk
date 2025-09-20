using System;
using System.Net;

namespace BioLogreen.Sdk.Exceptions
{
    /// <summary>
    /// Represents a specific error returned from the BioLogreen API.
    /// This exception is thrown when the API returns a non-successful status code (4xx or 5xx).
    /// </summary>
    public class BioLogreenApiException : Exception
    {
        /// <summary>
        /// Gets the HTTP status code returned by the API.
        /// </summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BioLogreenApiException"/> class
        /// with a specified error message and HTTP status code.
        /// </summary>
        /// <param name="message">The error message from the API.</param>
        /// <param name="statusCode">The HTTP status code of the failed response.</param>
        public BioLogreenApiException(string message, HttpStatusCode statusCode)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}