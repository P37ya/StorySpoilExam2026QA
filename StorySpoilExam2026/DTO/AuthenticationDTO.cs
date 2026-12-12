using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace StorySpoilExam2026.DTO
{
    internal class AuthenticationDTO
    {
        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
    }
}
