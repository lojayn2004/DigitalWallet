using System.Text.Json.Serialization;

namespace DigitalWallet.Application.Common.Dtos.Errors
{
    public class ProblemDetailsDto
    {
        public int Status { get; set; }

        public string Code { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string[]>? Errors {get; set;}
    }
}
