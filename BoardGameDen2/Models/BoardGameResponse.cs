using System.Text.Json.Serialization;

namespace BoardGameDen2.Models
{
    public class BoardGameResponse
    {
        [JsonPropertyName("Sheet1")]
        public List<BoardGame> Sheet1 { get; set; }
    }

}
